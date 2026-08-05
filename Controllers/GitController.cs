using System.Web.Mvc;

namespace Presentation_project_week_6.Controllers
{
    public class GitController : Controller
    {
        // GET: Git
        public ActionResult Index()
        {
            ViewBag.Message = "Git is used to track changes in code, manage different versions of a project, and collaborate with other developers.";
            return View();
        }

        // GET: Git/AboutGit
        public ActionResult AboutGit()
        {
            ViewBag.Message = "GitHub is a platform that stores Git repositories online. It allows developers to upload code, share projects, and work together.";
            return View();
        }
    }
}