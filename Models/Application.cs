using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobBoardPlatform.Models;

namespace JobBoardPlatform.Models
{
    public class Application
    {
        internal readonly object JobSeeker;

        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int JobPostId { get; set; }
        public JobPost JobPost { get; set; }

        public string? Message { get; set; }
        public DateTime AppliedDate { get; set; }

        public string? ResumeFilePath { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
