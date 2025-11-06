using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebScholarship.Controllers
{

    public class AuthController : Controller
    {
        hgscholarshipEntities db = new hgscholarshipEntities();
        // GET: Auth
        [AllowAnonymous]
        public ActionResult Login()
        {
            ViewBag.roles = db.MST_Role.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Role, Value = x.ID.ToString() }).ToList();
            ViewBag.Title = "Login";
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public ActionResult Login(string username = null, string password = null, int RoleId = 0)
        {           
            if (username != null && password != null)
            {
                var auth = db.spAuthenticateUser(username, password, RoleId).FirstOrDefault();
                if (auth != null)
                {
                    Session["userid"] = auth.ID;
                    Session["userrole"] = auth.RoleID;
                    Session["username"] = auth.UserName;
                    Session["loginstatus"] = "1";
                    if (auth.RoleID == 1 || auth.RoleID == 4)
                    {
                        return RedirectToAction("Dashboard", "Dashboard");
                    }
                    if (auth.RoleID == 3)
                    {
                        return RedirectToAction("Dashboard", "College");
                    }

                }
                else
                {
                    TempData["error"] = "Username or Password incorrect!";
                    ViewBag.roles = db.MST_Role.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Role, Value = x.ID.ToString() }).ToList();
                    return View();
                }


            }
            TempData["error"] = "username or password are required";
            ViewBag.roles = db.MST_Role.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Role, Value = x.ID.ToString() }).ToList();

            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            TempData["sweettoaster"] = "";
            return Redirect("Login");
        }

       
    }
}