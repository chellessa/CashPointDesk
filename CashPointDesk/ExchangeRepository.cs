using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using CashPointDesk.Domain;

namespace CashPointDesk.Infrastructure
{
    public class ExchangeRepository
    {
        private static SqliteCommand Cmd(string sql, params (string, object?)[] parameters)
        {
            SqliteConnection connection = Db.Open();
            SqliteCommand command = connection.CreateCommand();
            command.CommandText = sql;
            foreach (var pair in parameters)
                command.Parameters.AddWithValue(pair.Item1, pair.Item2 ?? DBNull.Value);
            return command;
        }

        private static void Release(SqliteCommand command)
        {
            SqliteConnection? connection = command.Connection;
            command.Dispose();
            if (!Db.IsAmbient && connection != null) connection.Dispose();
        }

        private static decimal Dec(string text) => decimal.Parse(text, CultureInfo.InvariantCulture);
        private static string Inv(decimal value) => value.ToString(CultureInfo.InvariantCulture);

        // ---------- справочники ----------

        public List<CurrencyInfo> GetCurrencies(bool onlyActive)
        {
            var list = new List<CurrencyInfo>();
            SqliteCommand command = Cmd(onlyActive
                ? "SELECT code,name,minor_units,is_active FROM currencies WHERE is_active=1 ORDER BY code;"
                : "SELECT code,name,minor_units,is_active FROM currencies ORDER BY code;");
            try
            {
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new CurrencyInfo
                    {
                        Code = reader.GetString(0),
                        Name = reader.GetString(1),
                        MinorUnits = reader.GetInt32(2),
                        IsActive = reader.GetInt32(3) == 1
                    });
                }
            }
            finally { Release(command); }
            return list;
        }

        public CurrencyInfo? GetCurrency(string code)
        {
            SqliteCommand command = Cmd(
                "SELECT code,name,minor_units,is_active FROM currencies WHERE code=$c;", ("$c", code));
            try
            {
                using var reader = command.ExecuteReader();
                if (!reader.Read()) return null;
                return new CurrencyInfo
                {
                    Code = reader.GetString(0),
                    Name = reader.GetString(1),
                    MinorUnits = reader.GetInt32(2),
                    IsActive = reader.GetInt32(3) == 1
                };
            }
            finally { Release(command); }
        }

        public RateInfo? GetActiveRate(string code)
        {
            SqliteCommand command = Cmd(@"
SELECT r.id, r.currency_code, r.buy_rate, r.sell_rate, r.valid_from, u.login
FROM rates r JOIN users u ON u.id = r.author_id
WHERE r.currency_code=$c AND r.valid_to IS NULL
ORDER BY r.valid_from DESC LIMIT 1;", ("$c", code));
            try
            {
                using var reader = command.ExecuteReader();
                if (!reader.Read()) return null;
                return new RateInfo
                {
                    Id = reader.GetInt64(0),
                    CurrencyCode = reader.GetString(1),
                    Buy = Dec(reader.GetString(2)),
                    Sell = Dec(reader.GetString(3)),
                    ValidFrom = DateTime.Parse(reader.GetString(4)),
                    Author = reader.GetString(5)
                };
            }
            finally { Release(command); }
        }

        // ---------- остатки ----------

        public long GetBalanceMinor(string code)
        {
            SqliteCommand command = Cmd(
                "SELECT amount_minor FROM balances WHERE currency_code=$c;", ("$c", code));
            try
            {
                object? value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? 0 : Convert.ToInt64(value);
            }
            finally { Release(command); }
        }

        public string GetBalanceUpdated(string code)
        {
            SqliteCommand command = Cmd(
                "SELECT updated_at FROM balances WHERE currency_code=$c;", ("$c", code));
            try
            {
                object? value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? "" : Convert.ToString(value) ?? "";
            }
            finally { Release(command); }
        }

        public void SetBalanceMinor(string code, long minor)
        {
            if (minor < 0) throw new InvalidOperationException("Отрицательный остаток кассы запрещён.");
            SqliteCommand command = Cmd(@"
INSERT INTO balances(currency_code,amount_minor,updated_at) VALUES($c,$a,$t)
ON CONFLICT(currency_code) DO UPDATE SET amount_minor=$a, updated_at=$t;",
                ("$c", code), ("$a", minor), ("$t", Db.Now()));
            try { command.ExecuteNonQuery(); }
            finally { Release(command); }
        }

        // ---------- смены ----------

        public ShiftInfo? GetOpenShift()
        {
            SqliteCommand command = Cmd(@"
SELECT s.id, s.user_id, u.login, s.status, s.opened_at
FROM shifts s JOIN users u ON u.id = s.user_id
WHERE s.status='open' ORDER BY s.id DESC LIMIT 1;");
            try
            {
                using var reader = command.ExecuteReader();
                if (!reader.Read()) return null;
                return ReadShift(reader);
            }
            finally { Release(command); }
        }

        public ShiftInfo? GetShift(long id)
        {
            SqliteCommand command = Cmd(@"
SELECT s.id, s.user_id, u.login, s.status, s.opened_at
FROM shifts s JOIN users u ON u.id = s.user_id WHERE s.id=$i;", ("$i", id));
            try
            {
                using var reader = command.ExecuteReader();
                if (!reader.Read()) return null;
                return ReadShift(reader);
            }
            finally { Release(command); }
        }

        private static ShiftInfo ReadShift(SqliteDataReader reader) => new ShiftInfo
        {
            Id = reader.GetInt64(0),
            UserId = reader.GetInt64(1),
            Login = reader.GetString(2),
            Status = reader.GetString(3),
            OpenedAt = DateTime.Parse(reader.GetString(4))
        };

        public long OpenShift(long userId, string openingJson)
        {
            SqliteCommand command = Cmd(@"
INSERT INTO shifts(user_id,opened_at,status,opening_json) VALUES($u,$t,'open',$j);
SELECT last_insert_rowid();",
                ("$u", userId), ("$t", Db.Now()), ("$j", openingJson));
            try { return Convert.ToInt64(command.ExecuteScalar()); }
            finally { Release(command); }
        }

        public void CloseShift(long id, string closingJson)
        {
            SqliteCommand command = Cmd(
                "UPDATE shifts SET status='closed', closed_at=$t, closing_json=$j WHERE id=$i;",
                ("$t", Db.Now()), ("$j", closingJson), ("$i", id));
            try { command.ExecuteNonQuery(); }
            finally { Release(command); }
        }

        // ---------- операции ----------

        public bool KeyExists(string key)
        {
            SqliteCommand command = Cmd(
                "SELECT COUNT(1) FROM exchange_transactions WHERE idempotency_key=$k;", ("$k", key));
            try { return Convert.ToInt64(command.ExecuteScalar()) > 0; }
            finally { Release(command); }
        }

        public string NextPublicNo()
        {
            SqliteCommand command = Cmd("SELECT COALESCE(MAX(id),1000)+1 FROM exchange_transactions;");
            try { return "CP-" + Convert.ToInt64(command.ExecuteScalar()); }
            finally { Release(command); }
        }

        public void InsertTransaction(string publicNo, long shiftId, long cashierId, ExchangeRequest request, Quote quote)
        {
            SqliteCommand command = Cmd(@"
INSERT INTO exchange_transactions
 (public_no,shift_id,cashier_id,currency_code,direction,foreign_minor,rate_snapshot,rate_id,
  rub_minor,commission_minor,total_minor,created_at,status,ident_required,idempotency_key)
VALUES($n,$s,$u,$c,$d,$f,$r,$rid,$rub,$com,$tot,$t,'done',$ident,$key);",
                ("$n", publicNo), ("$s", shiftId), ("$u", cashierId), ("$c", request.CurrencyCode),
                ("$d", request.Direction == Direction.BuyFromClient ? "buy" : "sell"),
                ("$f", quote.ForeignMinor), ("$r", Inv(quote.Rate)), ("$rid", quote.RateId),
                ("$rub", quote.RubMinor), ("$com", quote.CommissionMinor), ("$tot", quote.TotalMinor),
                ("$t", Db.Now()), ("$ident", quote.IdentificationRequired ? 1 : 0),
                ("$key", request.IdempotencyKey));
            try { command.ExecuteNonQuery(); }
            finally { Release(command); }
        }

        public List<TransactionRow> GetTransactions(string? search, string? currencyCode, int limit)
        {
            var list = new List<TransactionRow>();
            SqliteCommand command = Cmd(@"
SELECT public_no, created_at, currency_code, direction, foreign_minor, rate_snapshot, total_minor, status
FROM exchange_transactions
WHERE ($q='' OR public_no LIKE '%'||$q||'%')
  AND ($c='' OR currency_code=$c)
ORDER BY id DESC LIMIT $lim;",
                ("$q", search ?? ""), ("$c", currencyCode ?? ""), ("$lim", limit));
            try
            {
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new TransactionRow
                    {
                        No = reader.GetString(0),
                        CreatedAt = DateTime.Parse(reader.GetString(1)),
                        CurrencyCode = reader.GetString(2),
                        Direction = reader.GetString(3),
                        ForeignMinor = reader.GetInt64(4),
                        Rate = Dec(reader.GetString(5)),
                        TotalMinor = reader.GetInt64(6),
                        Status = reader.GetString(7)
                    });
                }
            }
            finally { Release(command); }
            return list;
        }

        // ---------- аудит ----------

        public void WriteAudit(long userId, string action, string entity, string entityId, string oldValue, string newValue)
        {
            SqliteCommand command = Cmd(@"
INSERT INTO audit_log(user_id,action,entity,entity_id,old_value,new_value,created_at)
VALUES($u,$a,$e,$id,$o,$n,$t);",
                ("$u", userId), ("$a", action), ("$e", entity), ("$id", entityId),
                ("$o", oldValue), ("$n", newValue), ("$t", Db.Now()));
            try { command.ExecuteNonQuery(); }
            finally { Release(command); }
        }

        // ---------- пользователи ----------

        public UserInfo? GetUserByLogin(string login)
        {
            SqliteCommand command = Cmd(
                "SELECT id,login,display_name,password_hash,role,is_active FROM users WHERE login=$l;",
                ("$l", login));
            try
            {
                using var reader = command.ExecuteReader();
                if (!reader.Read()) return null;
                return new UserInfo
                {
                    Id = reader.GetInt64(0),
                    Login = reader.GetString(1),
                    DisplayName = reader.GetString(2),
                    PasswordHash = reader.GetString(3),
                    Role = reader.GetString(4),
                    IsActive = reader.GetInt32(5) == 1
                };
            }
            finally { Release(command); }
        }

        // ---------- история курсов ----------

        public List<RateHistoryInfo> GetRateHistory(string code)
        {
            var list = new List<RateHistoryInfo>();
            SqliteCommand command = Cmd(@"
SELECT r.id, r.currency_code, r.buy_rate, r.sell_rate, r.valid_from, r.valid_to, u.login
FROM rates r JOIN users u ON u.id = r.author_id
WHERE r.currency_code=$c
ORDER BY r.valid_from DESC, r.id DESC;", ("$c", code));
            try
            {
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new RateHistoryInfo
                    {
                        Id = reader.GetInt64(0),
                        CurrencyCode = reader.GetString(1),
                        Buy = Dec(reader.GetString(2)),
                        Sell = Dec(reader.GetString(3)),
                        ValidFrom = DateTime.Parse(reader.GetString(4)),
                        ValidTo = reader.IsDBNull(5) ? (DateTime?)null : DateTime.Parse(reader.GetString(5)),
                        Author = reader.GetString(6)
                    });
                }
            }
            finally { Release(command); }
            return list;
        }

        // Новый курс не перезаписывает прежний: старая запись закрывается по valid_to,
        // создаётся новая с автором и временем начала. Всё в одной транзакции.
        public void SetNewRate(string code, decimal buy, decimal sell, long authorId)
        {
            if (buy <= 0m) throw new InvalidOperationException("Курс покупки должен быть больше нуля.");
            if (sell <= buy) throw new InvalidOperationException("Курс продажи должен быть выше курса покупки.");

            Db.RunInTransaction(() =>
            {
                RateInfo? old = GetActiveRate(code);
                string oldText = old == null ? "—" : "buy=" + Inv(old.Buy) + "; sell=" + Inv(old.Sell);

                if (old != null)
                {
                    SqliteCommand close = Cmd("UPDATE rates SET valid_to=$t WHERE id=$i;",
                        ("$t", Db.Now()), ("$i", old.Id));
                    try { close.ExecuteNonQuery(); }
                    finally { Release(close); }
                }

                SqliteCommand insert = Cmd(@"
INSERT INTO rates(currency_code,buy_rate,sell_rate,valid_from,valid_to,author_id)
VALUES($c,$b,$s,$f,NULL,$a);",
                    ("$c", code), ("$b", Inv(buy)), ("$s", Inv(sell)), ("$f", Db.Now()), ("$a", authorId));
                try { insert.ExecuteNonQuery(); }
                finally { Release(insert); }

                WriteAudit(authorId, "Изменение курса", "rates", code, oldText,
                    "buy=" + Inv(buy) + "; sell=" + Inv(sell));
                return true;
            });
        }

        // ---------- аудит ----------

        public List<AuditEntry> GetAudit(string search, int limit)
        {
            var list = new List<AuditEntry>();
            SqliteCommand command = Cmd(@"
SELECT a.id, a.created_at, COALESCE(u.login,'—'), a.action, a.entity, a.entity_id,
       COALESCE(a.old_value,''), COALESCE(a.new_value,'')
FROM audit_log a LEFT JOIN users u ON u.id = a.user_id
WHERE $q='' OR a.action LIKE '%'||$q||'%' OR a.entity LIKE '%'||$q||'%'
   OR a.entity_id LIKE '%'||$q||'%' OR COALESCE(u.login,'') LIKE '%'||$q||'%'
ORDER BY a.id DESC LIMIT $lim;", ("$q", search ?? ""), ("$lim", limit));
            try
            {
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new AuditEntry
                    {
                        Id = reader.GetInt64(0),
                        At = DateTime.Parse(reader.GetString(1)),
                        Login = reader.GetString(2),
                        Action = reader.GetString(3),
                        Entity = reader.GetString(4),
                        EntityId = reader.GetString(5),
                        OldValue = reader.GetString(6),
                        NewValue = reader.GetString(7)
                    });
                }
            }
            finally { Release(command); }
            return list;
        }

        // ---------- смены и отчёт ----------

        public List<ShiftListItem> GetShifts()
        {
            var list = new List<ShiftListItem>();
            SqliteCommand command = Cmd(@"
SELECT s.id, u.login, s.status, s.opened_at, s.closed_at, s.opening_json
FROM shifts s JOIN users u ON u.id = s.user_id ORDER BY s.id DESC;");
            try
            {
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    var item = new ShiftListItem
                    {
                        Id = reader.GetInt64(0),
                        Login = reader.GetString(1),
                        Status = reader.GetString(2),
                        OpenedAt = DateTime.Parse(reader.GetString(3)),
                        ClosedAt = reader.IsDBNull(4) ? (DateTime?)null : DateTime.Parse(reader.GetString(4)),
                        OpeningJson = reader.GetString(5)
                    };
                    item.Text = "Смена № " + item.Id + " · " + item.OpenedAt.ToString("dd.MM.yyyy HH:mm")
                              + " · " + (item.Status == "open" ? "открыта" : "закрыта");
                    list.Add(item);
                }
            }
            finally { Release(command); }
            return list;
        }

        public List<OperationInfo> GetShiftOperations(long shiftId)
        {
            var list = new List<OperationInfo>();
            SqliteCommand command = Cmd(@"
SELECT id, public_no, shift_id, currency_code, direction, foreign_minor, rate_snapshot,
       COALESCE(rate_id,0), rub_minor, commission_minor, total_minor, created_at, status
FROM exchange_transactions WHERE shift_id=$s ORDER BY id;", ("$s", shiftId));
            try
            {
                using var reader = command.ExecuteReader();
                while (reader.Read()) list.Add(ReadOperation(reader));
            }
            finally { Release(command); }
            return list;
        }

        public OperationInfo? GetOperationByNo(string no)
        {
            SqliteCommand command = Cmd(@"
SELECT id, public_no, shift_id, currency_code, direction, foreign_minor, rate_snapshot,
       COALESCE(rate_id,0), rub_minor, commission_minor, total_minor, created_at, status
FROM exchange_transactions WHERE public_no=$n;", ("$n", no));
            try
            {
                using var reader = command.ExecuteReader();
                if (!reader.Read()) return null;
                return ReadOperation(reader);
            }
            finally { Release(command); }
        }

        private static OperationInfo ReadOperation(SqliteDataReader reader) => new OperationInfo
        {
            Id = reader.GetInt64(0),
            No = reader.GetString(1),
            ShiftId = reader.GetInt64(2),
            CurrencyCode = reader.GetString(3),
            Direction = reader.GetString(4),
            ForeignMinor = reader.GetInt64(5),
            Rate = Dec(reader.GetString(6)),
            RateId = reader.GetInt64(7),
            RubMinor = reader.GetInt64(8),
            CommissionMinor = reader.GetInt64(9),
            TotalMinor = reader.GetInt64(10),
            CreatedAt = DateTime.Parse(reader.GetString(11)),
            Status = reader.GetString(12)
        };

        public void CloseShiftWithRevision(long shiftId, string closingJson, string revisionJson, long userId)
        {
            Db.RunInTransaction(() =>
            {
                SqliteCommand command = Cmd(@"
UPDATE shifts SET status='closed', closed_at=$t, closing_json=$j, revision_json=$r WHERE id=$i;",
                    ("$t", Db.Now()), ("$j", closingJson), ("$r", revisionJson), ("$i", shiftId));
                try { command.ExecuteNonQuery(); }
                finally { Release(command); }

                WriteAudit(userId, "Закрытие смены", "shifts", "№ " + shiftId,
                    "status=open", "status=closed; акт сверки сохранён");
                return true;
            });
        }

        // ---------- сторно ----------

        // Проведённая операция не удаляется. Создаётся корректирующая запись
        // со знаком «минус» и ссылкой на исходную, остатки возвращаются.
        public string ReverseOperation(string publicNo, long authorId)
        {
            return Db.RunInTransaction(() =>
            {
                OperationInfo? tx = GetOperationByNo(publicNo);
                if (tx == null) throw new InvalidOperationException("Операция не найдена.");
                if (tx.Status != "done")
                    throw new InvalidOperationException("Сторнировать можно только проведённую операцию.");

                ShiftInfo? shift = GetOpenShift();
                if (shift == null)
                    throw new InvalidOperationException("Сторно выполняется только в открытой смене.");

                long rub = GetBalanceMinor("RUB");
                long foreign = GetBalanceMinor(tx.CurrencyCode);
                long newRub, newForeign;

                if (tx.Direction == "buy")
                {
                    newRub = rub + tx.TotalMinor;
                    newForeign = foreign - tx.ForeignMinor;
                }
                else
                {
                    newRub = rub - tx.TotalMinor;
                    newForeign = foreign + tx.ForeignMinor;
                }

                if (newRub < 0 || newForeign < 0)
                    throw new InvalidOperationException("Сторно невозможно: остаток кассы станет отрицательным.");

                SqliteCommand mark = Cmd("UPDATE exchange_transactions SET status='reversed' WHERE id=$i;",
                    ("$i", tx.Id));
                try { mark.ExecuteNonQuery(); }
                finally { Release(mark); }

                string correctionNo = NextPublicNo();
                SqliteCommand insert = Cmd(@"
INSERT INTO exchange_transactions
 (public_no,shift_id,cashier_id,currency_code,direction,foreign_minor,rate_snapshot,rate_id,
  rub_minor,commission_minor,total_minor,created_at,status,reversal_of,ident_required,idempotency_key)
VALUES($n,$s,$u,$c,$d,$f,$r,$rid,$rub,$com,$tot,$t,'correction',$rev,0,$key);",
                    ("$n", correctionNo), ("$s", shift.Id), ("$u", authorId), ("$c", tx.CurrencyCode),
                    ("$d", tx.Direction), ("$f", -tx.ForeignMinor), ("$r", Inv(tx.Rate)), ("$rid", tx.RateId),
                    ("$rub", -tx.RubMinor), ("$com", -tx.CommissionMinor), ("$tot", -tx.TotalMinor),
                    ("$t", Db.Now()), ("$rev", tx.Id), ("$key", "rev|" + tx.Id));
                try { insert.ExecuteNonQuery(); }
                finally { Release(insert); }

                SetBalanceMinor("RUB", newRub);
                SetBalanceMinor(tx.CurrencyCode, newForeign);
                WriteAudit(authorId, "Сторно операции", "exchange_transactions", publicNo,
                    "status=done", "status=reversed; корректирующая запись " + correctionNo);

                return correctionNo;
            });
        }

        // ---------- снятие курса с действия ----------

        public void ExpireRate(string code, long authorId)
        {
            Db.RunInTransaction(() =>
            {
                RateInfo? current = GetActiveRate(code);
                if (current == null) throw new InvalidOperationException("Действующего курса нет.");

                SqliteCommand command = Cmd("UPDATE rates SET valid_to=$t WHERE id=$i;",
                    ("$t", Db.Now()), ("$i", current.Id));
                try { command.ExecuteNonQuery(); }
                finally { Release(command); }

                WriteAudit(authorId, "Снятие курса с действия", "rates", code,
                    "buy=" + Inv(current.Buy) + "; sell=" + Inv(current.Sell), "valid_to=" + Db.Now());
                return true;
            });
        }
    }
}