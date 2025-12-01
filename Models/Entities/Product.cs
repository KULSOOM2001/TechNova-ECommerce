using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace technova_ecommerce.Models.Entities
{
    [Table("Product")]
    public class Product
    {

        [Column("product_id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Column("product_name")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Column("product_price")]
        [Display(Name = "Price")]

        public decimal Price { get; set; }

        [Column("product_description")]
        [Display(Name = "Description")]
        public string Description { get; set; }
    }
}
