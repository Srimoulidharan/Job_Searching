using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JobBoardPlatform.Data;
using JobBoardPlatform.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
namespace JobBoardPlatform.Controllers
{
    public class UsersController : Controller
    {
        private  ApplicationDbContext _context;
        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Register()
        {
            return View();
        }

    }
}
