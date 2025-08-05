using JobBoardPlatform.Data;
using JobBoardPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace JobBoardPlatform.Controllers
{
    public class JobSeekerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobSeekerController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Home()
        {
            return View();
        }


        public IActionResult JobListings(string searchTitle, string searchLocation)
        {
            var jobs = _context.JobPosts
                .Include(j => j.Employer)
                .Where(j => string.IsNullOrEmpty(searchTitle) || j.Title.Contains(searchTitle))
                .Where(j => string.IsNullOrEmpty(searchLocation) || j.Location.Contains(searchLocation))
                .OrderByDescending(j => j.PostedDate)
                .ToList();

            return View(jobs);
        }

        public IActionResult Apply(int id)
        {
            // You can extend this to open an application form
            return RedirectToAction("ApplyForm", new { jobId = id });
        }
        [HttpGet]
        public IActionResult ApplyForm(int jobId)
        {
            var job = _context.JobPosts.Find(jobId);
            if (job == null)
                return NotFound();

            ViewBag.JobTitle = job.Title;

            var application = new Application
            {
                JobPostId = jobId
            };

            return View(application);
        }

        [HttpPost]
        public IActionResult ApplyForm(Application application, IFormFile resumeFile)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            bool alreadyApplied = _context.Applications
                .Any(a => a.JobPostId == application.JobPostId && a.UserId == userId);

            if (alreadyApplied)
            {
                TempData["Error"] = "You have already applied for this job.";
                return RedirectToAction("JobListings");
            }
            string resumePath = null;
            if (resumeFile != null && resumeFile.Length > 0)
            {
                var extension = Path.GetExtension(resumeFile.FileName);
                var fileName = $"resume_{Guid.NewGuid()}{extension}";
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    resumeFile.CopyTo(stream);
                }

                resumePath = "/uploads/" + fileName;
            }

            application.UserId = userId.Value;
            application.AppliedDate = DateTime.Now;
            application.ResumeFilePath = resumePath;

            _context.Applications.Add(application);
            _context.SaveChanges();

            TempData["Success"] = "Your application has been submitted!";
            return RedirectToAction("JobListings");
        }
        public IActionResult MyApplications()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var applications = _context.Applications
                .Include(a => a.JobPost)
                .Include(a => a.JobPost.Employer)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AppliedDate)
                .ToList();

            return View(applications);
        }
    }
}
