
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Entity đại diện cho sản phẩm tại cửa hàng Sweet Land
    [Table("Products")]
    public class Product
    {
        // Mã sản phẩm - khóa chính, tự tăng
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        // Mã vạch sản phẩm
        [Required(ErrorMessage = "Mã vạch không được để trống!")]
        [StringLength(50)]
        public string Barcode { get; set; } = string.Empty;

        // Tên sản phẩm
        [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        // Mã danh mục - khóa ngoại
        [Required]
        public int CategoryId { get; set; }

        // Giá nhập kho
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0", "9999999999999999",
            ErrorMessage = "Giá nhập phải lớn hơn hoặc bằng 0!")]
        public decimal CostPrice { get; set; }

        // Giá bán lẻ
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0", "9999999999999999",
            ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0!")]
        public decimal SellingPrice { get; set; }

        // Số lượng hàng tồn kho
        [Range(0, int.MaxValue,
            ErrorMessage = "Số lượng tồn kho không được âm!")]
        public int StockQuantity { get; set; }

        // Đơn vị tính: Gói, Hộp, Chai, Lon...
        [Required(ErrorMessage = "Đơn vị tính không được để trống!")]
        [StringLength(20)]
        public string Unit { get; set; } = string.Empty;

        // Xuất xứ sản phẩm nhập khẩu (Nhật Bản, Hàn Quốc, Mỹ, Châu Âu...)
        [StringLength(50)]
        public string Origin { get; set; } = "Nhập khẩu";

        // Hạn sử dụng của lô hàng hiện tại
        public DateTime? ExpiryDate { get; set; }

        // Thông tin danh mục chứa sản phẩm
        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }
    }
}
