using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace JobBoardPlatform.Models
{
    public class JobPost
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Location { get; set; }

        public DateTime PostedDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        [ForeignKey("Employer")]
        public int EmployerId { get; set; }
        [ValidateNever]
        public User Employer { get; set; }

        public ICollection<Application>? Applications { get; set; }
    }
}
