using System.Web.Mvc;

namespace ClotheManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var adminUser = System.Environment.GetEnvironmentVariable("CLOTHING_ADMIN_USERNAME");
            var adminPassword = System.Environment.GetEnvironmentVariable("CLOTHING_ADMIN_PASSWORD");
            if (!string.IsNullOrWhiteSpace(adminUser) && !string.IsNullOrWhiteSpace(adminPassword)
                && username == adminUser && password == adminPassword)
            {
                Session["Admin"] = username;
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Error = "Invalid Username or Password";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}