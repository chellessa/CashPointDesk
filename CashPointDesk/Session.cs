using CashPointDesk.Domain;

namespace CashPointDesk.Infrastructure
{
    // Текущий пользователь сеанса. Заполняется формой входа.
    public static class Session
    {
        public static UserInfo? Current { get; set; }
        public static bool IsAdmin => Current != null && Current.Role == "admin";
        public static long UserId => Current?.Id ?? 0;
        public static string Login => Current?.Login ?? "—";
    }
}