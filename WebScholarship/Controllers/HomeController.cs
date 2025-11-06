using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebScholarship.Models;

namespace WebScholarship.Controllers
{
    public class HomeController : Controller
    {
        hgscholarshipEntities db = new hgscholarshipEntities();
        EmailTemplate etemp = new EmailTemplate();
        ComputeHash ch = new ComputeHash();

        public ActionResult Index()
        {
            //var msgtemp = etemp.Registration("bharat", "bharattailor1408@gmail.com", "12345");
            //etemp.mailsend("bharattailor1408@gmail.com", msgtemp, "Welcome to the Scholarship Program", true);
            //ch.mailsend();
            ViewBag.query = db.MST_Query.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Query, Value = x.ID.ToString() }).ToList();

            ViewBag.college = db.MST_Collage.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.CollageName+", "+x.Location+", "+x.Courseoffered, Value = x.ID.ToString() }).ToList();
            return View();
        }

       


        [HttpPost]
        public JsonResult Login(string username = null, string password = null)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return Json(new { success = false, message = "Username or password is required." });
            }

            //var auth = db.spAuthenticateStudent(username, password).FirstOrDefault();
            var auth = db.Students.Where(a=>a.Email==username && a.PwdS==password).FirstOrDefault();
            if (auth != null)
            {
                Session["userid"] = auth.ID;
                Session["userrole"] = 2;
                Session["username"] = auth.Name;
                Session["loginstatus"] = "1";
                TempData["success"] = "Login successfully";
                return Json(new { success = true, redirectUrl = Url.Action("Index", "Student"),JsonRequestBehavior.AllowGet });
            }

            return Json(new { success = false, message = "Username or Password incorrect!" });
        }

        
        [HttpPost]
        public JsonResult Signup(int college = 0, string name = null, string email =null, string mobile = null)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(mobile))
            {
                return Json(new { success = false, message = "All fileds are required." });
            }

            var checkemail = db.Students.Where(a => a.Email == email).Count();
            if(checkemail>= 1)
            {
                return Json(new { success = false, message = "Email already registered" });
            }
            var checkmobile = db.Students.Where(a =>a.Mobile == mobile).Count();
            if (checkmobile >= 1)
            {
                return Json(new { success = false, message = "Mobile already registered" });
            }
            //var auth = db.spMST_StudentRegistor(name, pwd, mobile, email, college);
            int uno = db.Students.Count()+1;
            Student model = new Student();
            model.ApplicationID = "HGS-"+name.Substring(0,2)+ uno + "-" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            model.Collage = college;
            model.PwdS = ch.GeneratePassword(8);
            model.Password = Convert.FromBase64String(ch.ComputeSha256Hash(model.PwdS));
            model.Mobile = mobile;
            model.Name = name;
            model.Email = email;
            model.IsActive = true;
            model.IsApprove = false;
            model.CreatedDate = DateTime.Now;
            model.IsRegistration = false;
            db.Students.Add(model);
            db.SaveChanges();
            var msgtemp = etemp.Registration(model.Name, model.Email, model.PwdS);
            etemp.mailsend(model.Email, msgtemp, "Welcome to the Scholarship Program", true);
            TempData["success"] = "Thanks for registration please check mail.";
            return Json(new { success = true, redirectUrl = Url.Action("/") });           
        }


        //[HttpPost]
        //public ActionResult Login(string username = null, string password = null)
        //{
        //    if (username != null && password != null)
        //    {
        //        var auth = db.spAuthenticateUser(username, password, 2).FirstOrDefault();
        //        if (auth != null)
        //        {
        //            Session["userid"] = auth.ID;
        //            Session["userrole"] = auth.RoleID;
        //            Session["username"] = auth.UserName;
        //            Session["loginstatus"] = "1";
        //            if (auth.RoleID == 2)
        //            {
        //                return RedirectToAction("Index", "Student");
        //            }                  

        //        }
        //        else
        //        {
        //            TempData["error"] = "Username or Password incorrect!";                    
        //            return View();
        //        }


        //    }
        //    TempData["error"] = "username or password are required";
        //    ViewBag.roles = db.MST_Role.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Role, Value = x.ID.ToString() }).ToList();

        //    return View();
        //}

        [HttpPost]
        public JsonResult GetTouchForm(int query = 0, string name = null, string email = null, string subject = null, string mobile = null, string message = null)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(message))
            {
                return Json(new { success = false, message = "All fileds are required." });
            }

            //var auth = db.spMST_StudentRegistor(name, pwd, mobile, email, college);
            MST_UserQuery model = new MST_UserQuery();
            model.SelectQuery = query;         
            model.Name = name;
            model.Email = email;
            model.Subject = subject;
            model.MobileNo = mobile;
            model.IsActive = true;         
            model.CreatedDate = DateTime.Now;
            db.MST_UserQuery.Add(model);
            db.SaveChanges();
            TempData["success"] = "Thanks for Inquery";
            return Json(new { success = true, redirectUrl = Url.Action("/") });
        }



    }
}