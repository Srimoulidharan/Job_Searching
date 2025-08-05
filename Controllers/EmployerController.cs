using JobBoardPlatform.Data;
using JobBoardPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobBoardPlatform.Controllers
{
    public class EmployerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Home()
        {
            var jobs = _context.JobPosts.ToList();
            return View(jobs);
        }

        [HttpGet]
        public IActionResult CreateJob()
        {
            return View();
        }

        [HttpPost]
        [HttpPost]
        public IActionResult CreateJob(JobPost job)
        {
            var employerId = HttpContext.Session.GetInt32("EmployerId");

            if (employerId == null)
            {
                // Not logged in or not an employer
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                job.PostedDate = DateTime.Now;
                job.EmployerId = employerId.Value;

                try
                {
                    _context.JobPosts.Add(job);
                    _context.SaveChanges();
                    return RedirectToAction("Home");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("DB Error: " + ex.Message);
                    ViewBag.Error = "Failed to save job. Please try again.";
                    return View(job);
                }
            }

            return View(job);
        }


        // GET: /Employer/EditJob/5
        [HttpGet]
        public IActionResult EditJob(int id)
        {
            var job = _context.JobPosts.FirstOrDefault(j => j.Id == id);
            if (job == null)
            {
                return NotFound();
            }
            return View(job);
        }

        [HttpPost]
        public IActionResult EditJob(JobPost job)
        {
            if (ModelState.IsValid)
            {
                var existingJob = _context.JobPosts.Find(job.Id);
                if (existingJob == null)
                {
                    return NotFound();
                }

                existingJob.Title = job.Title;
                existingJob.Description = job.Description;
               existingJob.Location = job.Location;
                existingJob.ExpiryDate = job.ExpiryDate;

                _context.SaveChanges();
                return RedirectToAction("Home");
            }
            return View(job);
        }
        [HttpGet]
        public IActionResult DeleteJob(int id)
        {
            var job = _context.JobPosts.FirstOrDefault(j => j.Id == id);
            if (job == null)
            {
                return NotFound();
            }
            _context.JobPosts.Remove(job);
            _context.SaveChanges();
            return RedirectToAction("Home");
        }
        [HttpGet]
        public IActionResult ViewApplicants(int id)
        {
            var job = _context.JobPosts
                .Include(j => j.Applications)
                .ThenInclude(a => a.User)
                .FirstOrDefault(j => j.Id == id);

            if (job == null)
                return NotFound();

            return View(job);
        }

        [HttpPost]
        public IActionResult UpdateApplicationStatus(int applicationId, string status)
        {
            var application = _context.Applications.Find(applicationId);
            if (application == null)
                return NotFound();

            application.Status = status;
            _context.SaveChanges();

            return RedirectToAction("ViewApplicants", new { id = application.JobPostId });
        }

    }
}
