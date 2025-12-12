using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarManagementApp.Models
{
    public class Car
    {
        [HiddenInput]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Model is required!")]
        [Display(Name = "Car Model")]
        [StringLength(50, ErrorMessage = "Model cannot exceed 50 characters")]
        public string Model { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Manufacturer is required!")]
        [Display(Name = "Manufacturer")]
        [StringLength(50, ErrorMessage = "Manufacturer cannot exceed 50 characters")]
        public string ManufacturerName { get; set; } = string.Empty;
        
        [Range(0.1, 10.0, ErrorMessage = "Engine capacity must be between 0.1 and 10.0 L")]
        [Required(ErrorMessage = "Engine capacity is required!")]
        [Display(Name = "Engine Capacity (L)")]
        public double EngineCapacity { get; set; }
        
        [Range(1, 2000, ErrorMessage = "Horse power must be between 1 and 2000")]
        [Required(ErrorMessage = "Horse power is required!")]
        [Display(Name = "Horse Power")]
        public int HorsePower { get; set; }
        
        [Required(ErrorMessage = "Engine type is required!")]
        [Display(Name = "Engine Type")]
        public string EngineType { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "License plate is required!")]
        [RegularExpression(@"[A-Z0-9]{6,10}", ErrorMessage = "Invalid license plate format")]
        [Display(Name = "License Plate")]
        public string LicensePlate { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Owner is required!")]
        [Display(Name = "Owner")]
        [StringLength(100, ErrorMessage = "Owner name cannot exceed 100 characters")]
        public string Owner { get; set; } = string.Empty;
        
        [Display(Name = "Priority")]
        public Priority Priority { get; set; }
        
        [HiddenInput]
        [Display(Name = "Created Date")]
        public DateTime Created { get; set; }
        
        public int ManufacturerId { get; set; }
        
        public Manufacturer? Manufacturer { get; set; }
        
        
        [NotMapped]
        public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? Manufacturers { get; set; }
    }
}