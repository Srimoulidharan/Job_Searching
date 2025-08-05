using Microsoft.AspNetCore.Mvc;

namespace JobBoardPlatform.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}