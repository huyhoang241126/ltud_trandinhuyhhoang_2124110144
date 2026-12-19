namespace MiniSupermarket.WinForms
{
    /// <summary>
    /// Tên gọi theo đề Buổi 4 (SessionManager.CurrentRole...). Chỉ là "cửa sổ" nhìn vào lớp Session,
    /// nên toàn ứng dụng chỉ có MỘT nguồn dữ liệu phiên đăng nhập duy nhất.
    /// </summary>
    public static class SessionManager
    {
        public static string JwtToken => Session.Token;
        public static string CurrentUsername => Session.Username;
        public static string CurrentFullName => Session.FullName;
        public static string CurrentRole => Session.Role;
    }

    /// <summary>Tên gọi theo đề Buổi 4 (ApiClientService.Client) - dùng chung HttpClient đã gắn Bearer Token.</summary>
    public static class ApiClientService
    {
        public static HttpClient Client => ApiClient.Http;
    }
}
