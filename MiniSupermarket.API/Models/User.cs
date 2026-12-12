
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Entity đại diện cho tài khoản nhân viên Sweet Land
    [Table("Users")]
    public class User
    {
        // Mã nhân viên - khóa chính, tự tăng
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        // Tên tài khoản đăng nhập
        [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        // Mật khẩu đã được băm (Hash)
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // Họ tên nhân viên
        [Required(ErrorMessage = "Họ tên nhân viên không được để trống!")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        // Vai trò: Admin, Cashier hoặc Warehouse
        [Required]
        [StringLength(50)]
        public string Role { get; set; } = "Cashier";

        // Trạng thái tài khoản: true = hoạt động
        public bool IsActive { get; set; } = true;
    }
}
