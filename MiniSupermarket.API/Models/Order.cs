
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderCode { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string CashierUsername { get; set; } = string.Empty;

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int TotalItems { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalAmount { get; set; }

        public int RewardPoints { get; set; } = 0;

        [StringLength(30)]
        public string PaymentMethod { get; set; } = "Tiền mặt";

        [StringLength(30)]
        public string? DiscountCode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0m;

        // Quan hệ với khách hàng
        [ForeignKey(nameof(CustomerId))]
        public Customer? Customer { get; set; }

        // Quan hệ với chi tiết đơn hàng
        public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
