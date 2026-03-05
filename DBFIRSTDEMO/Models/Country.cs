using System.ComponentModel.DataAnnotations;

namespace DBFIRSTDEMO.Models
{
    public class Country
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
    }
}
