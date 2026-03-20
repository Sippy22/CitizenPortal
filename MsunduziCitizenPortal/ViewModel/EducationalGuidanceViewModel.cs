using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MsunduziCitizenPortal.ViewModel
{
    public class EducationalGuidanceViewModel
    {
        // Personal Details
        [Required(ErrorMessage = "Age is required")]
        [Range(16, 70, ErrorMessage = "You must be between 16 and 70 years old")]
        [Display(Name = "Your Age")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Current location is required")]
        [Display(Name = "Current Location")]
        public string CurrentLocation { get; set; } = "Pietermaritzburg";

        // Educational Background
        [Required(ErrorMessage = "Please select last completed grade")]
        [Display(Name = "Last Completed School Grade")]
        public int LastCompletedGrade { get; set; }

        [Display(Name = "Matric Results (if applicable)")]
        public string? MatricResults { get; set; }

        [Display(Name = "Tertiary Qualification (if any)")]
        public string? TertiaryQualification { get; set; }

        // Goals
        [Required(ErrorMessage = "Please describe what you want to study/achieve")]
        [Display(Name = "What do you want to study/achieve?")]
        [StringLength(200, ErrorMessage = "Maximum 200 characters")]
        public string StudyGoal { get; set; } = string.Empty;

        [Display(Name = "Your Career/End Goal")]
        [StringLength(500, ErrorMessage = "Maximum 500 characters")]
        public string? CareerGoal { get; set; }

        [Display(Name = "Challenges you're facing")]
        public string? Challenges { get; set; }

        // Results
        public string? AiRecommendations { get; set; }
        public bool HasRecommendations => !string.IsNullOrEmpty(AiRecommendations);

        // Options for dropdowns
        public List<SelectListItem>? GradeOptions { get; set; }
        public List<SelectListItem>? MatricResultOptions { get; set; }
        public List<SelectListItem>? LocationOptions { get; set; }
    }
}

