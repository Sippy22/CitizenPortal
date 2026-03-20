using MsunduziCitizenPortal.Models;
using System.ComponentModel.DataAnnotations;

namespace MsunduziCitizenPortal.ViewModel
{
    public class BusinessGuidanceViewModel
    {

        [Required(ErrorMessage = "Please select a business category")]
        [Display(Name = "Business Category")]
        public string SelectedCategory { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please describe your business idea")]
        [Display(Name = "Business Idea")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string BusinessDescription { get; set; } = string.Empty;

        public string? AiGuidance { get; set; }
        public bool HasGuidance => !string.IsNullOrEmpty(AiGuidance);

        public List<BusinessCategory>? AvailableCategories { get; set; }
    }
}
