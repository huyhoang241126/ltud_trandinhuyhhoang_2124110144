using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    /// <summary>Quản lý Nhóm hàng - gọi API /api/categories (dữ liệu lưu SQL Server).</summary>
    public partial class FormCategoryManagement : Form
    {
        public FormCategoryManagement()
        {
            InitializeComponent();

            Load += async (_, _) => await LoadDataAsync();
            btnLoad.Click += async (_, _) => await LoadDataAsync();
            btnAdd.Click += async (_, _) => await AddAsync();
            btnUpdate.Click += async (_, _) => await UpdateAsync();
            btnDelete.Click += async (_, _) => await DeleteAsync();
            btnSearch.Click += async (_, _) => await SearchAsync();
            dgvCategories.SelectionChanged += (_, _) => ShowSelected();
            btnDelete.Enabled = Session.CanDelete;   // chỉ Admin được xóa
            btnAdd.Enabled = btnUpdate.Enabled = Session.CanManageCategories;
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var list = await ApiClient.Http.GetFromJsonAsync<List<Category>>("categories", ApiClient.Json);
                dgvCategories.DataSource = list;
            }
            catch (Exception ex) { MessageBox.Show("Không kết nối được API: " + ex.Message); }
        }

        private void ShowSelected()
        {
            if (dgvCategories.CurrentRow?.DataBoundItem is Category c)
            {
                txtCategoryId.Text = c.CategoryId.ToString();
                txtCategoryName.Text = c.CategoryName;
                txtDescription.Text = c.Description;
            }
        }

        private Category? ReadForm()
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Tên nhóm hàng không được để trống!");
                return null;
            }
            return new Category { CategoryName = txtCategoryName.Text.Trim(), Description = txtDescription.Text.Trim() };
        }

        private async Task AddAsync()
        {
            var c = ReadForm(); if (c == null) return;
            var res = await ApiClient.Http.PostAsJsonAsync("categories", c);
            if (res.IsSuccessStatusCode) { MessageBox.Show("Thêm thành công!"); await LoadDataAsync(); }
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res));
        }

        private async Task UpdateAsync()
        {
            if (!int.TryParse(txtCategoryId.Text, out var id)) { MessageBox.Show("Hãy chọn một nhóm hàng!"); return; }
            var c = ReadForm(); if (c == null) return;
            var res = await ApiClient.Http.PutAsJsonAsync($"categories/{id}", c);
            if (res.IsSuccessStatusCode) { MessageBox.Show("Cập nhật thành công!"); await LoadDataAsync(); }
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res));
        }

        private async Task DeleteAsync()
        {
            if (!int.TryParse(txtCategoryId.Text, out var id)) { MessageBox.Show("Hãy chọn một nhóm hàng!"); return; }
            if (MessageBox.Show("Xóa nhóm hàng này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var res = await ApiClient.Http.DeleteAsync($"categories/{id}");
            if (res.IsSuccessStatusCode) { MessageBox.Show("Đã xóa!"); await LoadDataAsync(); }
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res));
        }

        private async Task SearchAsync()
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { await LoadDataAsync(); return; }
            var res = await ApiClient.Http.GetAsync("categories/search?keyword=" + Uri.EscapeDataString(txtSearch.Text));
            if (res.IsSuccessStatusCode)
                dgvCategories.DataSource = await res.Content.ReadFromJsonAsync<List<Category>>(ApiClient.Json);
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res));
        }
    }
}
