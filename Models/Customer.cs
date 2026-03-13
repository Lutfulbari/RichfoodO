using System.ComponentModel.DataAnnotations;

namespace Richfood.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public string ApplicationUserId { get; set; }

        public ApplicationUser ApplicationUser { get; set; }

        public string Phone { get; set; }
        public string Address { get; set; }
    }
}
