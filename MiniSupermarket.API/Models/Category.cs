
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Nhóm hàng hóa trong siêu thị mini
    [Table("Categories")]
    public class Category
    {
        // Mã định danh nhóm hàng (Khóa chính)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CategoryId { get; set; }

        // Tên nhóm hàng (Bắt buộc, tối đa 100 ký tự)
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        // Mô tả chi tiết (Tối đa 255 ký tự)
        [StringLength(255)]
        public string? Description { get; set; }

        // Một nhóm hàng có thể chứa nhiều sản phẩm
        [JsonIgnore]
        public virtual ICollection<Product>? Products { get; set; }
    }
}
