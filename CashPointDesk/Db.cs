using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace CashPointDesk.Infrastructure
{
    public static class Db
    {
        public static string DbPath { get; private set; } = "";
        private static string _connectionString = "";

        // Соединение текущей транзакции. Все вызовы репозитория внутри RunInTransaction
        // обязаны работать в одном соединении, иначе откат не сработает.
        [ThreadStatic] private static SqliteConnection? _ambient;

        public static void Init()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CashPointDesk");
            Directory.CreateDirectory(folder);
            DbPath = Path.Combine(folder, "cashpoint.db");

            _connectionString = new SqliteConnectionStringBuilder { DataSource = DbPath }.ToString();

            using (SqliteConnection connection = Open())
            {
                Exec(connection, SchemaSql);
                long version = Convert.ToInt64(Scalar(connection, "PRAGMA user_version;"));
                if (version == 0)
                {
                    Seed(connection);
                    Exec(connection, "PRAGMA user_version = 1;");
                }
            }
        }

        public static SqliteConnection Open()
        {
            if (_ambient != null) return _ambient;
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using (SqliteCommand pragma = connection.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys=ON; PRAGMA busy_timeout=5000;";
                pragma.ExecuteNonQuery();
            }
            return connection;
        }

        public static bool IsAmbient => _ambient != null;

        // Атомарное выполнение группы изменений.
        // BEGIN IMMEDIATE берёт блокировку записи сразу — между проверкой остатка
        // и его изменением никто не вклинится.
        public static T RunInTransaction<T>(Func<T> work)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using (SqliteCommand pragma = connection.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys=ON; PRAGMA busy_timeout=5000;";
                pragma.ExecuteNonQuery();
            }

            using var transaction = connection.BeginTransaction(System.Data.IsolationLevel.Serializable);
            _ambient = connection;
            try
            {
                T result = work();
                transaction.Commit();
                return result;
            }
            catch
            {
                try { transaction.Rollback(); } catch { }
                throw;
            }
            finally
            {
                _ambient = null;
            }
        }

        public static void Exec(SqliteConnection connection, string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        public static object? Scalar(SqliteConnection connection, string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            return command.ExecuteScalar();
        }

        public static string Now() => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        private const string SchemaSql = @"
PRAGMA journal_mode = WAL;

CREATE TABLE IF NOT EXISTS users(
  id            INTEGER PRIMARY KEY,
  login         TEXT NOT NULL UNIQUE,
  display_name  TEXT NOT NULL,
  password_hash TEXT NOT NULL,
  role          TEXT NOT NULL CHECK(role IN ('admin','cashier')),
  is_active     INTEGER NOT NULL DEFAULT 1,
  created_at    TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS currencies(
  code        TEXT PRIMARY KEY,
  name        TEXT NOT NULL,
  minor_units INTEGER NOT NULL CHECK(minor_units BETWEEN 0 AND 3),
  is_active   INTEGER NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS rates(
  id            INTEGER PRIMARY KEY,
  currency_code TEXT NOT NULL REFERENCES currencies(code),
  buy_rate      TEXT NOT NULL,
  sell_rate     TEXT NOT NULL,
  valid_from    TEXT NOT NULL,
  valid_to      TEXT,
  author_id     INTEGER NOT NULL REFERENCES users(id),
  CHECK(CAST(buy_rate AS REAL) > 0 AND CAST(buy_rate AS REAL) < CAST(sell_rate AS REAL))
);
CREATE INDEX IF NOT EXISTS ix_rates_active ON rates(currency_code, valid_to);

CREATE TABLE IF NOT EXISTS balances(
  currency_code TEXT PRIMARY KEY REFERENCES currencies(code),
  amount_minor  INTEGER NOT NULL CHECK(amount_minor >= 0),
  updated_at    TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS shifts(
  id           INTEGER PRIMARY KEY,
  user_id      INTEGER NOT NULL REFERENCES users(id),
  opened_at    TEXT NOT NULL,
  closed_at    TEXT,
  status       TEXT NOT NULL CHECK(status IN ('open','closed')),
  opening_json TEXT NOT NULL,
  closing_json TEXT
);

CREATE TABLE IF NOT EXISTS exchange_transactions(
  id               INTEGER PRIMARY KEY,
  public_no        TEXT NOT NULL UNIQUE,
  shift_id         INTEGER NOT NULL REFERENCES shifts(id),
  cashier_id       INTEGER NOT NULL REFERENCES users(id),
  currency_code    TEXT NOT NULL REFERENCES currencies(code),
  direction        TEXT NOT NULL CHECK(direction IN ('buy','sell')),
  foreign_minor    INTEGER NOT NULL,
  rate_snapshot    TEXT NOT NULL,
  rate_id          INTEGER REFERENCES rates(id),
  rub_minor        INTEGER NOT NULL,
  commission_minor INTEGER NOT NULL DEFAULT 0,
  total_minor      INTEGER NOT NULL,
  created_at       TEXT NOT NULL,
  status           TEXT NOT NULL CHECK(status IN ('done','reversed','correction')),
  reversal_of      INTEGER REFERENCES exchange_transactions(id),
  ident_required   INTEGER NOT NULL DEFAULT 0,
  idempotency_key  TEXT NOT NULL UNIQUE
);
CREATE INDEX IF NOT EXISTS ix_tx_shift ON exchange_transactions(shift_id);
CREATE INDEX IF NOT EXISTS ix_tx_created ON exchange_transactions(created_at);

CREATE TABLE IF NOT EXISTS audit_log(
  id         INTEGER PRIMARY KEY,
  user_id    INTEGER REFERENCES users(id),
  action     TEXT NOT NULL,
  entity     TEXT NOT NULL,
  entity_id  TEXT NOT NULL,
  old_value  TEXT,
  new_value  TEXT,
  created_at TEXT NOT NULL
);
";

        private static void Seed(SqliteConnection connection)
        {
            using var transaction = connection.BeginTransaction();

            Exec(connection, @"
INSERT OR IGNORE INTO currencies(code,name,minor_units,is_active) VALUES
 ('RUB','Российский рубль',2,1),
 ('USD','Доллар США',2,1),
 ('EUR','Евро',2,1),
 ('CNY','Юань',2,1),
 ('GBP','Фунт стерлингов',2,1),
 ('JPY','Иена',0,1),
 ('TRY','Турецкая лира',2,1);");

            string adminHash = PasswordHasher.Hash("admin123");
            string cashierHash = PasswordHasher.Hash("cashier123");
            string now = Now();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
INSERT OR IGNORE INTO users(id,login,display_name,password_hash,role,is_active,created_at) VALUES
 (1,'admin','Администратор кассы',$h1,'admin',1,$t),
 (2,'kassir01','Кассир № 1',$h2,'cashier',1,$t);";
                command.Parameters.AddWithValue("$h1", adminHash);
                command.Parameters.AddWithValue("$h2", cashierHash);
                command.Parameters.AddWithValue("$t", now);
                command.ExecuteNonQuery();
            }

            string from = DateTime.Today.AddDays(-3).ToString("yyyy-MM-dd") + " 09:00:00";
            string[][] seedRates =
            {
                new[] { "USD", "91.2000", "94.1000" },
                new[] { "EUR", "99.0000", "102.3000" },
                new[] { "CNY", "12.4000", "12.9500" },
                new[] { "GBP", "115.0000", "119.4000" },
                new[] { "JPY", "0.6050", "0.6320" },
                new[] { "TRY", "2.5500", "2.7200" }
            };

            foreach (string[] row in seedRates)
            {
                using var command = connection.CreateCommand();
                command.CommandText = @"
INSERT INTO rates(currency_code,buy_rate,sell_rate,valid_from,valid_to,author_id)
VALUES($c,$b,$s,$f,NULL,1);";
                command.Parameters.AddWithValue("$c", row[0]);
                command.Parameters.AddWithValue("$b", row[1]);
                command.Parameters.AddWithValue("$s", row[2]);
                command.Parameters.AddWithValue("$f", from);
                command.ExecuteNonQuery();
            }

            Exec(connection, @"
INSERT OR IGNORE INTO balances(currency_code,amount_minor,updated_at) VALUES
 ('RUB',125000000,datetime('now','localtime')),
 ('USD',1850000,datetime('now','localtime')),
 ('EUR',1240000,datetime('now','localtime')),
 ('CNY',9600000,datetime('now','localtime')),
 ('GBP',420000,datetime('now','localtime')),
 ('JPY',350000,datetime('now','localtime')),
 ('TRY',4200000,datetime('now','localtime'));");

            Exec(connection, @"
INSERT INTO audit_log(user_id,action,entity,entity_id,old_value,new_value,created_at)
VALUES(1,'Инициализация базы','database','cashpoint.db','—','Создана схема и справочники',datetime('now','localtime'));");

            transaction.Commit();
        }
    }
}