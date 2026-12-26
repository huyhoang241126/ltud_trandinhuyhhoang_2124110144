namespace MiniSupermarket.WinForms
{
    /// <summary>Lưu thông tin phiên đăng nhập hiện tại của ứng dụng.</summary>
    public static class Session
    {
        public static string Token { get; private set; } = string.Empty;
        public static string Username { get; private set; } = string.Empty;
        public static string FullName { get; private set; } = string.Empty;
        public static string Role { get; private set; } = string.Empty;
        public static bool IsLoggedIn => !string.IsNullOrEmpty(Token);

        public static bool IsAdmin => Role == "Admin";
        public static bool IsCashier => Role == "Cashier";
        public static bool IsWarehouse => Role == "Warehouse";

        // Quyền xem từng phân hệ (khớp với phân quyền ở API)
        public static bool CanManageCategories => IsAdmin || IsCashier || IsWarehouse;
        public static bool CanManageCustomers => IsAdmin || IsCashier;
        public static bool CanManageProducts => IsAdmin || IsCashier || IsWarehouse;
        public static bool CanUsePOS => IsAdmin || IsCashier || IsWarehouse;
        // Chỉ Admin được xem báo cáo, quản trị tài khoản và xóa dữ liệu
        public static bool CanViewReports => IsAdmin;
        public static bool CanManageUsers => IsAdmin;
        public static bool CanDelete => IsAdmin;

        public static void Start(LoginResult r)
        {
            Token = r.Token; Username = r.Username; FullName = r.FullName; Role = r.Role;
            ApiClient.Http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);
        }

        public static void Clear()
        {
            Token = Username = FullName = Role = string.Empty;
            ApiClient.Http.DefaultRequestHeaders.Authorization = null;
        }
    }

    public class LoginResult
    {
        public string Token { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
