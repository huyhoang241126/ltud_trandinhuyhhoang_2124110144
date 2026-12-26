using System.ComponentModel;
using System.Net;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    /// <summary>Màn hình bán hàng POS (Admin, Cashier): quét mã vạch, giỏ hàng, tính tiền thối, thanh toán qua API.</summary>
    public partial class FormPOS : Form
    {
        private readonly BindingList<CartItemDto> _cart = new();
        private readonly BindingSource _bs = new();

        private bool _customerInvalid;   // SĐT đã nhập nhưng không tìm thấy khách hàng

        public FormPOS()
        {
            InitializeComponent();

            _bs.DataSource = _cart;
            dgvCart.DataSource = _bs;
            ActiveControl = txtBarcode;
            BuildProductPicker();   // danh sách sản phẩm để chọn bán (FormPOS.Products.cs)

            // Chỉ cho sửa cột Số lượng
            dgvCart.DataBindingComplete += (_, _) =>
            {
                foreach (DataGridViewColumn c in dgvCart.Columns)
                    c.ReadOnly = c.DataPropertyName != nameof(CartItemDto.Quantity);
                foreach (var name in new[] { nameof(CartItemDto.UnitPrice), nameof(CartItemDto.TotalPrice) })
                    if (dgvCart.Columns[name] is { } col) col.DefaultCellStyle.Format = "N0";
            };
            dgvCart.CellEndEdit += (_, _) => ValidateQuantities();
            dgvCart.DataError += (_, e) => e.ThrowException = false;   // gõ chữ vào ô số lượng => bỏ qua

            txtBarcode.KeyDown += txtBarcode_KeyDown;
            txtCustomerPhone.KeyDown += async (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                await LookupCustomerAsync();
                txtBarcode.Focus();
            };
            txtCustomerPhone.Leave += async (_, _) => await LookupCustomerAsync();
            txtCashReceived.TextChanged += (_, _) => CalculateChange();
            btnCheckout.Click += btnCheckout_Click;
            btnRemoveItem.Click += (_, _) =>
            {
                if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item) { _cart.Remove(item); RefreshTotals(); }
            };
            btnClearCart.Click += (_, _) =>
            {
                if (_cart.Count > 0 &&
                    MessageBox.Show("Hủy toàn bộ giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    ResetSale();
            };
        }

        // ---------- Quét mã vạch ----------
        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || string.IsNullOrWhiteSpace(txtBarcode.Text)) return;
            e.SuppressKeyPress = true;
            var barcode = txtBarcode.Text.Trim();
            txtBarcode.Clear();
            await AddProductToCartByBarcodeAsync(barcode);
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                var res = await ApiClient.Http.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (res.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!res.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var product = await res.Content.ReadFromJsonAsync<ProductDto>(ApiClient.Json);
                if (product == null) return;

                if (product.StockQuantity <= 0)
                {
                    MessageBox.Show($"'{product.ProductName}' đã hết hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existing = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                if (existing != null)
                {
                    if (existing.Quantity + 1 > product.StockQuantity)
                    {
                        MessageBox.Show($"'{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    existing.Quantity++;
                    existing.StockQuantity = product.StockQuantity;
                }
                else
                {
                    _cart.Add(new CartItemDto
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        Unit = product.Unit,
                        UnitPrice = product.Price,
                        Quantity = 1,
                        StockQuantity = product.StockQuantity
                    });
                }
                RefreshTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Giỏ hàng & tiền ----------
        private void ValidateQuantities()
        {
            foreach (var item in _cart)
            {
                if (item.Quantity < 1) item.Quantity = 1;
                if (item.Quantity > item.StockQuantity)
                {
                    MessageBox.Show($"'{item.ProductName}' chỉ còn {item.StockQuantity} trong kho!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    item.Quantity = item.StockQuantity;
                }
            }
            RefreshTotals();
        }

        private decimal CartTotal => _cart.Sum(x => x.TotalPrice);

        private void RefreshTotals()
        {
            _bs.ResetBindings(false);
            lblTotalAmount.Text = $"{CartTotal:N0} đ";
            CalculateChange();
        }

        /// <summary>Đọc số tiền khách đưa (bỏ qua dấu chấm/phẩy ngăn cách).</summary>
        private bool TryGetCash(out decimal cash)
        {
            var digits = new string(txtCashReceived.Text.Where(char.IsDigit).ToArray());
            return decimal.TryParse(digits, out cash);
        }

        private void CalculateChange()
        {
            if (TryGetCash(out var cash))
            {
                var change = cash - CartTotal;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        // ---------- Khách hàng ----------
        private async Task LookupCustomerAsync()
        {
            _customerInvalid = false;
            var phone = txtCustomerPhone.Text.Trim();
            if (phone.Length == 0) { lblCustomerName.Text = "Khách vãng lai"; return; }

            try
            {
                var res = await ApiClient.Http.GetAsync("customers/search?keyword=" + Uri.EscapeDataString(phone));
                if (!res.IsSuccessStatusCode)
                {
                    _customerInvalid = true;
                    lblCustomerName.Text = "Không tra cứu được khách hàng";
                    return;
                }
                var list = await res.Content.ReadFromJsonAsync<List<Customer>>(ApiClient.Json);
                var c = list?.FirstOrDefault(x => x.PhoneNumber == phone);
                if (c == null)
                {
                    _customerInvalid = true;
                    lblCustomerName.Text = "Không tìm thấy khách hàng";
                }
                else lblCustomerName.Text = $"{c.CustomerName} - {c.MembershipRank} ({c.RewardPoints} điểm)";
            }
            catch (Exception ex)
            {
                _customerInvalid = true;
                lblCustomerName.Text = "Lỗi kết nối: " + ex.Message;
            }
        }

        // ---------- Thanh toán ----------
        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LookupCustomerAsync();
            if (_customerInvalid)
            {
                MessageBox.Show("Số điện thoại chưa đăng ký thành viên. Hãy sửa lại hoặc xóa trống để bán cho khách vãng lai!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerPhone.Focus();
                return;
            }

            if (!TryGetCash(out var cash) || cash < CartTotal)
            {
                MessageBox.Show("Tiền khách đưa chưa đủ để thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCashReceived.Focus();
                return;
            }

            // Giá và tên thu ngân do máy chủ tự lấy (từ CSDL và từ token), client chỉ gửi mã SP + số lượng
            var orderRequest = new
            {
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                Items = _cart.Select(i => new { i.ProductId, i.Quantity }).ToList()
            };

            btnCheckout.Enabled = false;
            try
            {
                var res = await ApiClient.Http.PostAsJsonAsync("orders/checkout", orderRequest);
                if (res.IsSuccessStatusCode)
                {
                    var r = await res.Content.ReadFromJsonAsync<CheckoutResult>(ApiClient.Json);
                    MessageBox.Show(
                        $"Thanh toán thành công!\n\nMã hóa đơn: {r?.OrderCode}\nKhách hàng: {r?.CustomerName}\n" +
                        $"Tổng tiền: {r?.FinalAmount:N0} đ\nTiền thối: {cash - (r?.FinalAmount ?? 0):N0} đ\nĐiểm thưởng: +{r?.RewardPoints}",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetSale();
                }
                else
                {
                    MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Thanh toán thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnCheckout.Enabled = true; }
        }

        private void ResetSale()
        {
            _cart.Clear();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            lblCustomerName.Text = "Khách vãng lai";
            _customerInvalid = false;
            RefreshTotals();
            _ = LoadProductsAsync();   // cập nhật lại tồn kho sau khi bán
            txtBarcode.Focus();
        }
    }
}
