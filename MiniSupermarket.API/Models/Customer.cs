using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Khách hàng thân thiết - ánh xạ bảng Customers trong SQL Server.
    // Vừa có Data Annotations kiểm tra dữ liệu đầu vào (Buổi 2) vừa có ánh xạ cột (Buổi 3).
    [Table("Customers")]
    public class Customer
    {
        // Mã định danh khách hàng (Khóa chính, tự động tăng IDENTITY(1,1))
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        // Họ và tên khách hàng - NVARCHAR(100), bắt buộc, 2-100 ký tự
        [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại - VARCHAR(15), bắt buộc, 10 chữ số bắt đầu bằng 0 (không trùng nhau - xem HasIndex trong DbContext)
        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
        [Column(TypeName = "varchar(15)")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ - NVARCHAR(200), có thể để trống
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự!")]
        public string? Address { get; set; }

        // Điểm tích lũy thành viên - INT, mặc định 0, không âm
        [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải là số nguyên không âm!")]
        public int RewardPoints { get; set; } = 0;

        // Hạng thẻ thành viên (Chuẩn, Bạc, Vàng, Bạch Kim) - NVARCHAR(50), mặc định 'Chuẩn'
        [Required(ErrorMessage = "Hạng thẻ không được để trống!")]
        [StringLength(50, ErrorMessage = "Hạng thẻ không vượt quá 50 ký tự!")]
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
