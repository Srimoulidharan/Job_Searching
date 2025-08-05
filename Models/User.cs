using System.ComponentModel.DataAnnotations;

namespace JobBoardPlatform.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; } 

        [Required]
        public string Role { get; set; }

        public string? ProfilePicture { get; set; }
        public ICollection<JobPost>? JobPosts { get; set; } // For Employers
        public ICollection<Application>? Applications { get; set; }

    }
}
