using System.ComponentModel.DataAnnotations;

namespace devprod.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MinLength(2)]
        public string Name { get; set; } = string.Empty;
    }
}