using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    /// <summary>HttpClient dùng chung. Đổi BaseUrl cho đúng cổng API của bạn (xem launchSettings.json).</summary>
    public static class ApiClient
    {
        public const string BaseUrl = "https://localhost:7123/api/";

        public static readonly HttpClient Http = new() { BaseAddress = new Uri(BaseUrl) };

        public static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

        /// <summary>
        /// Đọc thông báo lỗi từ API: { "message": "..." } (lỗi nghiệp vụ) hoặc
        /// { "errors": { "Field": ["..."] } } (lỗi Data Annotations); không có thì dùng câu mặc định theo mã HTTP.
        /// </summary>
        public static async Task<string> ReadErrorAsync(HttpResponseMessage res)
        {
            try
            {
                var body = await res.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;

                if (root.TryGetProperty("message", out var msg) && msg.ValueKind == JsonValueKind.String
                    && !string.IsNullOrEmpty(msg.GetString()))
                    return msg.GetString()!;

                if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    var lines = new List<string>();
                    foreach (var field in errors.EnumerateObject())
                        if (field.Value.ValueKind == JsonValueKind.Array)
                            foreach (var e in field.Value.EnumerateArray())
                                lines.Add("- " + e.GetString());
                    if (lines.Count > 0) return string.Join(Environment.NewLine, lines);
                }
            }
            catch { /* phản hồi không phải JSON */ }

            if (res.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại!";
            if (res.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return "Bạn không có quyền thực hiện chức năng này!";
            return $"Lỗi {(int)res.StatusCode} {res.ReasonPhrase}";
        }
    }
}
