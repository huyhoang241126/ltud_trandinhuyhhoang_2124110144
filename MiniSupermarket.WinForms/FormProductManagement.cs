using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    /// <summary>Quản lý Sản phẩm & Kho hàng (Admin, Warehouse) - gọi API /api/products.</summary>
    public partial class FormProductManagement : Form
    {
        private List<ProductDto> _all = new();

        public FormProductManagement()
        {
            InitializeComponent();

            Load += async (_, _) => { await LoadCategoriesAsync(); await LoadProductsAsync(); };
            btnLoad.Click += async (_, _) => await LoadProductsAsync();
            btnSearch.Click += (_, _) => ApplyFilter();
            txtSearchBarcode.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ApplyFilter(); } };
            cboFilterCategory.SelectionChangeCommitted += (_, _) => ApplyFilter();
            dgvProducts.SelectionChanged += (_, _) => ShowSelected();
            // Tô đỏ các dòng sắp hết hàng (tồn <= 20)
            dgvProducts.DataBindingComplete += (_, _) =>
            {
                foreach (DataGridViewRow row in dgvProducts.Rows)
                    if (row.DataBoundItem is ProductDto { IsLowStock: true })
                        row.DefaultCellStyle.ForeColor = Color.Firebrick;
                if (dgvProducts.Columns[nameof(ProductDto.Price)] is { } col) col.DefaultCellStyle.Format = "N0";
            };
            btnAdd.Click += async (_, _) => await AddAsync();
            btnUpdate.Click += async (_, _) => await UpdateAsync();
            btnDelete.Click += async (_, _) => await DeleteAsync();
            btnClear.Click += (_, _) => ClearInputs();

            // Phân quyền: Admin/Warehouse thêm sửa, chỉ Admin được xóa
            btnAdd.Enabled = btnUpdate.Enabled = Session.CanManageProducts;
            btnDelete.Enabled = Session.CanDelete;
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await ApiClient.Http.GetFromJsonAsync<List<Category>>("categories", ApiClient.Json) ?? new();

                // Hai ComboBox dùng hai danh sách riêng (chung DataSource sẽ bị đồng bộ vị trí chọn)
                cboCategory.DisplayMember = "CategoryName"; cboCategory.ValueMember = "CategoryId";
                cboCategory.DataSource = new List<Category>(categories);

                var filter = new List<Category> { new() { CategoryId = 0, CategoryName = "-- Tất cả nhóm --" } };
                filter.AddRange(categories);
                cboFilterCategory.DisplayMember = "CategoryName"; cboFilterCategory.ValueMember = "CategoryId";
                cboFilterCategory.DataSource = filter;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                _all = await ApiClient.Http.GetFromJsonAsync<List<ProductDto>>("products/with-category", ApiClient.Json) ?? new();
                ApplyFilter();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ApplyFilter()
        {
            IEnumerable<ProductDto> q = _all;
            var kw = txtSearchBarcode.Text.Trim();
            if (kw.Length > 0)
                q = q.Where(p => p.Barcode.Contains(kw, StringComparison.OrdinalIgnoreCase)
                              || p.ProductName.Contains(kw, StringComparison.OrdinalIgnoreCase));
            if (cboFilterCategory.SelectedValue is int catId && catId > 0)
                q = q.Where(p => p.CategoryId == catId);
            dgvProducts.DataSource = q.ToList();
        }

        private void ShowSelected()
        {
            if (dgvProducts.CurrentRow?.DataBoundItem is not ProductDto p) return;
            txtId.Text = p.ProductId.ToString();
            txtBarcode.Text = p.Barcode;
            txtProductName.Text = p.ProductName;
            txtUnit.Text = p.Unit;
            nudPrice.Value = Math.Min(p.Price, nudPrice.Maximum);
            nudStock.Value = Math.Min(p.StockQuantity, nudStock.Maximum);
            cboCategory.SelectedValue = p.CategoryId;
        }

        private object? ReadForm(int? id = null)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Mã vạch và tên sản phẩm không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (cboCategory.SelectedValue is not int categoryId)
            {
                MessageBox.Show("Hãy chọn nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return new
            {
                ProductId = id ?? 0,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "Khay" : txtUnit.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = categoryId
            };
        }

        private async Task AddAsync()
        {
            var body = ReadForm(); if (body == null) return;
            var res = await ApiClient.Http.PostAsJsonAsync("products", body);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async Task UpdateAsync()
        {
            if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Hãy chọn một sản phẩm!"); return; }
            var body = ReadForm(id); if (body == null) return;
            var res = await ApiClient.Http.PutAsJsonAsync($"products/{id}", body);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
            }
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async Task DeleteAsync()
        {
            if (!int.TryParse(txtId.Text, out var id)) { MessageBox.Show("Hãy chọn một sản phẩm!"); return; }
            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var res = await ApiClient.Http.DeleteAsync($"products/{id}");
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ClearInputs()
        {
            txtId.Clear(); txtBarcode.Clear(); txtProductName.Clear();
            txtUnit.Text = "Khay";
            nudPrice.Value = 0; nudStock.Value = 0;
            txtBarcode.Focus();
        }
    }
}
