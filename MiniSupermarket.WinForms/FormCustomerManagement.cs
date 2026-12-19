using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    /// <summary>Quản lý Khách hàng thân thiết - gọi API /api/customers.</summary>
    public partial class FormCustomerManagement : Form
    {
        public FormCustomerManagement()
        {
            InitializeComponent();
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.SelectedIndex = 0;

            Load += async (_, _) => await LoadDataAsync();
            btnLoad.Click += async (_, _) => await LoadDataAsync();
            btnAdd.Click += async (_, _) => await AddAsync();
            btnUpdate.Click += async (_, _) => await UpdateAsync();
            btnDelete.Click += async (_, _) => await DeleteAsync();
            btnSearch.Click += async (_, _) => await SearchAsync();
            dgvCustomers.SelectionChanged += (_, _) => ShowSelected();
            btnDelete.Enabled = Session.CanDelete;   // chỉ Admin được xóa
            btnAdd.Enabled = btnUpdate.Enabled = Session.CanManageCustomers;
        }

        private async Task LoadDataAsync()
        {
            try
            {
                dgvCustomers.DataSource = await ApiClient.Http.GetFromJsonAsync<List<Customer>>("customers", ApiClient.Json);
            }
            catch (Exception ex) { MessageBox.Show("Không kết nối được API: " + ex.Message); }
        }

        private void ShowSelected()
        {
            if (dgvCustomers.CurrentRow?.DataBoundItem is Customer c)
            {
                txtCustomerId.Text = c.CustomerId.ToString();
                txtCustomerName.Text = c.CustomerName;
                txtPhoneNumber.Text = c.PhoneNumber;
                txtAddress.Text = c.Address;
                txtRewardPoints.Text = c.RewardPoints.ToString();
                cboMembershipRank.SelectedItem = c.MembershipRank;
            }
        }

        private Customer? ReadForm()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Họ tên và số điện thoại không được để trống!");
                return null;
            }
            if (!int.TryParse(txtRewardPoints.Text, out var points) || points < 0)
            {
                MessageBox.Show("Điểm thưởng phải là số nguyên không âm!");
                return null;
            }
            return new Customer
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
            };
        }

        private async Task AddAsync()
        {
            var c = ReadForm(); if (c == null) return;
            var res = await ApiClient.Http.PostAsJsonAsync("customers", c);
            if (res.IsSuccessStatusCode) { MessageBox.Show("Thêm khách hàng thành công!"); await LoadDataAsync(); }
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res));
        }

        private async Task UpdateAsync()
        {
            if (!int.TryParse(txtCustomerId.Text, out var id)) { MessageBox.Show("Hãy chọn một khách hàng!"); return; }
            var c = ReadForm(); if (c == null) return;
            var res = await ApiClient.Http.PutAsJsonAsync($"customers/{id}", c);
            if (res.IsSuccessStatusCode) { MessageBox.Show("Cập nhật thành công!"); await LoadDataAsync(); }
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res));
        }

        private async Task DeleteAsync()
        {
            if (!int.TryParse(txtCustomerId.Text, out var id)) { MessageBox.Show("Hãy chọn một khách hàng!"); return; }
            if (MessageBox.Show("Xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var res = await ApiClient.Http.DeleteAsync($"customers/{id}");
            if (res.IsSuccessStatusCode) { MessageBox.Show("Đã xóa!"); await LoadDataAsync(); }
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res));
        }

        private async Task SearchAsync()
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { await LoadDataAsync(); return; }
            var res = await ApiClient.Http.GetAsync("customers/search?keyword=" + Uri.EscapeDataString(txtSearch.Text));
            if (res.IsSuccessStatusCode)
                dgvCustomers.DataSource = await res.Content.ReadFromJsonAsync<List<Customer>>(ApiClient.Json);
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res));
        }
    }
}
