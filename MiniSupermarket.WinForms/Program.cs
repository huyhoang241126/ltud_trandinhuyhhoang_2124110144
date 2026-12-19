namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Vòng lặp: Đăng nhập -> Màn hình chính -> (Đăng xuất) -> quay lại Đăng nhập
            while (true)
            {
                using var login = new FormLogin();
                if (login.ShowDialog() != DialogResult.OK) break;

                var main = new FormMainShell();
                Application.Run(main);
                if (!main.LoggedOut) break;   // đóng cửa sổ = thoát ứng dụng
            }
        }
    }
}
