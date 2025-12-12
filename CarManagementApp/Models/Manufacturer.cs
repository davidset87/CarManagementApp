using System.ComponentModel.DataAnnotations;

namespace CarManagementApp.Models
{
    public class Manufacturer
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Manufacturer name is required!")]
        [StringLength(100, ErrorMessage = "Manufacturer name cannot exceed 100 characters")]
        [Display(Name = "Manufacturer Name")]
        public string Name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Tax ID is required!")]
        [StringLength(20, ErrorMessage = "Tax ID cannot exceed 20 characters")]
        [Display(Name = "Tax ID")]
        public string TaxId { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Registration number is required!")]
        [StringLength(20, ErrorMessage = "Registration number cannot exceed 20 characters")]
        [Display(Name = "Registration Number")]
        public string RegistrationNumber { get; set; } = string.Empty;
        
        public Address? Address { get; set; }
        public ISet<Car> Cars { get; set; } = new HashSet<Car>();
    }
}