using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebScholarship.Controllers
{
    public class ReportController : Controller
    {
        hgscholarshipEntities db = new hgscholarshipEntities();
        // GET: Report
        public ActionResult ApprovedList()
        {
          
            var data = db.Students.Where(a=>a.IsApprove == true).ToList();
            return View(data);
        }

        public ActionResult RejectedList()
        {

            var data = db.Students.Where(a => a.IsReject == true).ToList();
            return View(data);
        }

        public ActionResult StudentList()
        {

            var data = db.Students.Where(a => a.IsRegistration == true && a.IsBank == true && a.IsEducation == true && a.IsDocument == true && a.IsFamily == true).ToList();
            return View(data);
        }

        public ActionResult PendingStudent()
        {
            var data = db.Students.Where(a => a.IsRegistration != true || a.IsBank != true || a.IsEducation != true || a.IsDocument != true || a.IsFamily!=true).ToList();
            return View(data);
        }

        public ActionResult StudentVerification(int id=0)
        {
            var data = db.Students.Where(a=>a.ID==id).FirstOrDefault();
            return View(data);
        }
        public ActionResult BankVerification(int id = 0)
        {
            var data = db.Students.Where(a => a.ID == id).FirstOrDefault();
            return View(data);
        }

        public ActionResult DocumentVerification(int id = 0)
        {
            var data = db.documents.Where(a => a.StudentId == id).ToList();
            return View(data);
        }

        public ActionResult Approve(int id = 0)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.Students.Where(a => a.ID == id).FirstOrDefault();
            data.IsApprove = true;
            data.ApproveBy = userid;
            db.SaveChanges();
            TempData["success"] = data.Name.ToString()+" Approve.";
            return RedirectToAction("StudentList");
        }

        public ActionResult Reject(int id = 0)
        {

            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.Students.Where(a => a.ID == id).FirstOrDefault();
            data.IsApprove = false;
            data.IsReject = false;
            data.RejectBy = userid;
            db.SaveChanges();
            TempData["success"] = data.Name.ToString() + " Reject.";
            return RedirectToAction("StudentList");
        }
        public ActionResult FamilyVerification(int id = 0)
        {
            var data = db.MST_Family.Where(a => a.StudentID == id).ToList();
            return View(data);
        }

        public ActionResult EducationVerification(int id=0)
        {
            var data = db.Students.Where(a=>a.ID==id).FirstOrDefault();
            return View(data);
        }


        //public ActionResult InrollScholership()
        //{
        //    var data = db.Students.Where(a => a.IsApprove == id).FirstOrDefault();
        //    return View(data);
        //}


        public JsonResult Test(int id = 0)
        {
            try
            {
                // Check if id is valid
                if (id <= 0)
                {
                    return Json(new { success = false, message = "Invalid ID" }, JsonRequestBehavior.AllowGet);
                }

                // Fetch data from the database
                var sdata = db.Students.Where(a => a.ID == id).FirstOrDefault();

                // Check if data exists
                if (sdata == null)
                {
                    return Json(new { success = false, message = "No data found" }, JsonRequestBehavior.AllowGet);
                }

                // Return valid data
                return Json(new { success = true, data = sdata }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Log the error (optional)
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        public ActionResult SchlershipEnroll()
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.MST_scholarshipsEnroll.Where(a => a.IsActive == true).ToList();
            return View(data);
        }


        public ActionResult EnrollForm()
        {
            int userid = Convert.ToInt32(Session["userid"]);
            ViewBag.scholership = db.MST_scholarships.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.scholarship, Value = x.ID.ToString() }).ToList();
            ViewBag.student = db.Students.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Name, Value = x.ID.ToString() }).ToList();
            return View();
        }

        [HttpPost]
        public ActionResult EnrollForm(MST_scholarshipsEnroll model)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            model.CreatedBy = userid;
            model.CreatedDate = DateTime.Now;
            db.MST_scholarshipsEnroll.Add(model);
            db.SaveChanges();
            TempData["success"] = "Successfully Enroll.";
            return RedirectToAction("SchlershipEnroll");
        }

        public ActionResult EnrollEdit(int id)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            ViewBag.scholership = db.MST_scholarships.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.scholarship, Value = x.ID.ToString() }).ToList();
            ViewBag.student = db.Students.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Name, Value = x.ID.ToString() }).ToList();
            var data = db.MST_scholarshipsEnroll.Where(a => a.ID == id).FirstOrDefault();
            return View(data);
        }

        [HttpPost]
        public ActionResult EnrollEdit(MST_scholarshipsEnroll model)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.MST_scholarshipsEnroll.Where(a => a.ID == model.ID).FirstOrDefault();
            data.Studentid = model.Studentid;
            data.scholarshipID = model.scholarshipID;
            data.UpdateBy = userid;
            data.UpdatedDate = DateTime.Now;
            db.SaveChanges();
            TempData["success"] = "Successfully Enroll.";
            return RedirectToAction("SchlershipEnroll");
        }


        public ActionResult SchlershipTransfer()
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.MST_scholarshipsEnroll.Where(a => a.IsActive == true).ToList();
            return View(data);
        }

        [HttpPost]
        public ActionResult SchlershipTransfer(int eid=0,decimal Amount=0, string TransationID = null, HttpPostedFileBase imgProfileC = null)
        {
            MST_scholarshipsTransation model = new MST_scholarshipsTransation();
            model.Amount = Amount;
            model.TransationID = TransationID;
            model.ScholarshipsEnrollID = eid;
            int userid = Convert.ToInt32(Session["userid"]);
            string Domain = Request.Url.Scheme + System.Uri.SchemeDelimiter + Request.Url.Host + (Request.Url.IsDefaultPort ? "" : ":" + Request.Url.Port);
            string guid = Guid.NewGuid().ToString("N");
            string ActualPathjoing = string.Concat(Domain + "/Document/Transaction/", string.Concat(guid, Path.GetExtension(imgProfileC.FileName)));
            var ServerPath = Path.Combine(Server.MapPath("~/Document/Transaction"), string.Concat(guid, Path.GetExtension(imgProfileC.FileName)));
            string extn = Path.GetExtension(ServerPath);
            imgProfileC.SaveAs(ServerPath);
            if (System.IO.File.Exists(ServerPath))
            {
                model.Attachement = ActualPathjoing;
            }
            model.CreatedBy = userid;
            model.CreatedDate = DateTime.Now;
            db.MST_scholarshipsTransation.Add(model);
            db.SaveChanges();
            TempData["success"] = "Transaction Successfully Save.";
            return RedirectToAction("SchlershipTransfer");
        }





        public ActionResult SchlershipTransaction()
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.MST_scholarshipsTransation.Where(a => a.IsActive == true).ToList();
            return View(data);
        }

        public ActionResult TransactionForm()
        {
            int userid = Convert.ToInt32(Session["userid"]);
            ViewBag.scholership = db.MST_scholarshipsEnroll.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Student.Name, Value = x.ID.ToString() }).ToList();
            return View();
        }

        [HttpPost]
        public ActionResult TransactionForm(MST_scholarshipsTransation model, HttpPostedFileBase imgProfileC = null)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            string Domain = Request.Url.Scheme + System.Uri.SchemeDelimiter + Request.Url.Host + (Request.Url.IsDefaultPort ? "" : ":" + Request.Url.Port);
            string guid = Guid.NewGuid().ToString("N");
            string ActualPathjoing = string.Concat(Domain + "/Document/Transaction/", string.Concat(guid, Path.GetExtension(imgProfileC.FileName)));
            var ServerPath = Path.Combine(Server.MapPath("~/Document/Transaction"), string.Concat(guid, Path.GetExtension(imgProfileC.FileName)));
            string extn = Path.GetExtension(ServerPath);
            imgProfileC.SaveAs(ServerPath);
            if (System.IO.File.Exists(ServerPath))
            {
                model.Attachement = ActualPathjoing;
            }
            model.CreatedBy = userid;
            model.CreatedDate = DateTime.Now;
            db.MST_scholarshipsTransation.Add(model);
            db.SaveChanges();
            TempData["success"] = "Transaction Successfully Save.";
            return RedirectToAction("SchlershipTransaction");
        }

        public ActionResult TransactionEdit(int id)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.MST_scholarshipsTransation.Where(a => a.ID == id).FirstOrDefault();
            ViewBag.scholership = db.MST_scholarshipsEnroll.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Student.Name, Value = x.ID.ToString() }).ToList();
            return View(data);
        }

        [HttpPost]
        public ActionResult TransactionEdit(MST_scholarshipsTransation model, HttpPostedFileBase imgProfileC = null)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.MST_scholarshipsTransation.Where(a => a.ID == model.ID).FirstOrDefault();
            if (imgProfileC != null)
            {
                string Domain = Request.Url.Scheme + System.Uri.SchemeDelimiter + Request.Url.Host + (Request.Url.IsDefaultPort ? "" : ":" + Request.Url.Port);
                string guid = Guid.NewGuid().ToString("N");
                string ActualPathjoing = string.Concat(Domain + "/Document/Transaction/", string.Concat(guid, Path.GetExtension(imgProfileC.FileName)));
                var ServerPath = Path.Combine(Server.MapPath("~/Document/Transaction"), string.Concat(guid, Path.GetExtension(imgProfileC.FileName)));
                string extn = Path.GetExtension(ServerPath);
                imgProfileC.SaveAs(ServerPath);
                if (System.IO.File.Exists(ServerPath))
                {
                    data.Attachement = ActualPathjoing;
                }
            }

            model.UpdateBy = userid;
            model.UpdatedDate = DateTime.Now;
            db.SaveChanges();
            TempData["success"] = "Transaction Successfully Update.";
            return RedirectToAction("SchlershipTransaction");
        }
    }
}