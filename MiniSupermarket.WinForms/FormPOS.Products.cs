using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    /// <summary>Danh sách sản phẩm trên màn bán hàng: tìm theo tên / mã vạch / nhóm, nháy đúp để thêm vào giỏ.</summary>
    public partial class FormPOS
    {
        private readonly TextBox txtProductSearch = new();
        private readonly DataGridView dgvProducts = new();
        private List<ProductDto> _products = new();

        private void BuildProductPicker()
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = 300, Padding = new Padding(0, 0, 0, 8) };

            var lblHint = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                Text = "Tìm sản phẩm (tên, mã vạch, nhóm hàng) - nháy đúp hoặc nhấn Enter để thêm vào giỏ:"
            };

            txtProductSearch.Dock = DockStyle.Top;
            txtProductSearch.Font = new Font("Segoe UI", 12F);
            txtProductSearch.TextChanged += (_, _) => FilterProducts();

            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.MultiSelect = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.Font = new Font("Segoe UI", 10F);
            dgvProducts.DataBindingComplete += (_, _) =>
            {
                if (dgvProducts.Columns[nameof(ProductDto.Price)] is { } price) price.DefaultCellStyle.Format = "N0";
                if (dgvProducts.Columns[nameof(ProductDto.ProductName)] is { } name) name.FillWeight = 220;
            };
            dgvProducts.CellDoubleClick += async (_, e) =>
            {
                if (e.RowIndex >= 0) await AddSelectedProductAsync();
            };
            dgvProducts.KeyDown += async (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                await AddSelectedProductAsync();
            };

            // Control Dock = Fill phải thêm trước, các control Dock = Top thêm sau
            panel.Controls.Add(dgvProducts);
            panel.Controls.Add(txtProductSearch);
            panel.Controls.Add(lblHint);

            var host = dgvCart.Parent!;
            host.Controls.Add(panel);
            panel.SendToBack();   // danh sách nằm trên, giỏ hàng chiếm phần còn lại

            Load += async (_, _) => await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var res = await ApiClient.Http.GetAsync("products/with-category");
                if (!res.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _products = await res.Content.ReadFromJsonAsync<List<ProductDto>>(ApiClient.Json) ?? new();
                FilterProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách sản phẩm: " + ex.Message);
            }
        }

        private void FilterProducts()
        {
            var key = txtProductSearch.Text.Trim();
            dgvProducts.DataSource = _products
                .Where(p => key.Length == 0
                    || p.ProductName.Contains(key, StringComparison.CurrentCultureIgnoreCase)
                    || p.CategoryName.Contains(key, StringComparison.CurrentCultureIgnoreCase)
                    || p.Barcode.Contains(key))
                .ToList();
        }

        private async Task AddSelectedProductAsync()
        {
            if (dgvProducts.CurrentRow?.DataBoundItem is ProductDto product)
                await AddProductToCartByBarcodeAsync(product.Barcode);
        }
    }
}
