using System.ComponentModel.DataAnnotations;

namespace MyStore.Entities
{
    public class User
    {
        public int UserId { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Type { get; set; } = string.Empty;
        public ICollection<Order> Orders { get; set; }
    }
}
