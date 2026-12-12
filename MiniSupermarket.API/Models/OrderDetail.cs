
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    [Table("OrderDetails")]
    public class OrderDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderDetailId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Số lượng sản phẩm phải lớn hơn 0!")]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LineTotal { get; set; }

        // Quan hệ với đơn hàng
        [ForeignKey(nameof(OrderId))]
        public Order? Order { get; set; }

        // Quan hệ với sản phẩm
        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }
    }
}
