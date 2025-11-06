using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebScholarship.Models;

namespace WebScholarship.Controllers
{
    public class StudentController : Controller
    {
        hgscholarshipEntities db = new hgscholarshipEntities();
        ComputeHash ch = new ComputeHash();
        // GET: Student
        public ActionResult Index(int? id = 0)
        {
            if (Session["userid"] != null && Session["userrole"].ToString() == "2")
            {
                int userid = Convert.ToInt32(Session["userid"]);
                var data = db.Students.Where(a => a.ID == userid).FirstOrDefault();
                ViewBag.state = db.MST_State.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.State_Name, Value = x.ID.ToString() }).ToList();
                ViewBag.district = db.MST_District.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.District_Name, Value = x.ID.ToString() }).ToList();
                //ViewBag.college = db.MST_Collage.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.CollageName, Value = x.CollageName.ToString() }).ToList();
                ViewBag.city = db.MST_City.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.City_Name, Value = x.ID.ToString() }).ToList();
                ViewBag.Language = db.MST_Language.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Language, Value = x.ID.ToString() }).ToList();
                ViewBag.Occupation = db.MST_Occupation.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Occupation, Value = x.ID.ToString() }).ToList();
                ViewBag.Religion = db.MST_Religion.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Religion_Name, Value = x.ID.ToString() }).ToList();
                ViewBag.education = db.MST_Education.Where(a => a.StudentID == userid).ToList();
                ViewBag.family = db.MST_Family.Where(a => a.StudentID == userid).ToList();
                ViewBag.course = db.MST_Course.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Course, Value = x.ID.ToString() }).ToList();
                ViewBag.coursep = db.MST_Course.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Course, Value = x.ID.ToString() }).ToList();
                data.Collage_SchoolName_P = db.MST_Collage.Where(a => a.ID == data.Collage).Select(a => a.CollageName).FirstOrDefault();
                ViewBag.documenttype = db.documentTypes.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Title, Value = x.ID.ToString() }).ToList();
                ViewBag.familydetail = db.MST_Family.Where(a => a.StudentID == data.ID).ToList();
                ViewBag.documentdetail = db.documents.Where(a => a.StudentId == data.ID).ToList();
                int isfamilc = db.MST_Family.Where(a => a.StudentID == data.ID).Count();
                int isdocument = db.documents.Where(a => a.StudentId == data.ID).Count();
                ViewBag.sid = id;
              

                int percentage = 20;
                if (data.IsRegistration == true)
                {
                    percentage = percentage + 20;
                }
                if (data.IsEducation == true)
                {
                    percentage = percentage + 20;
                }
                if (data.IsBank == true)
                {
                    percentage = percentage + 10;
                }
                if (isfamilc > 0)
                {
                    percentage = percentage + 10;
                }
                if (isdocument >=9)
                {
                    percentage = percentage + 20;
                    ViewBag.d = isdocument;
                }
                ViewBag.p = percentage;
                ViewBag.f = isfamilc;
             

                return View(data);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
          
        }




        #region Documentmaster
        public ActionResult Document()
        {
            try
            {
                if (Session["userid"] != null && Session["userrole"].ToString() == "1")
                {
                    var data = db.documents.ToList();
                    return View(data);
                }
                else
                {
                    return RedirectToAction("Login", "Auth");
                }
            }
            catch (Exception ex)
            {
                return View();
            }

        }

        public ActionResult AddDocument()
        {
            try
            {
                if (Session["userid"] != null && Session["userrole"].ToString() == "1")
                {
                    ViewBag.Document = db.documentTypes.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Title, Value = x.ID.ToString() }).ToList();
                    return View();
                }
                else
                {
                    return RedirectToAction("Login", "Auth");
                }
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult AddDocument(document model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && Session["userrole"].ToString() == "1")
                {

                    document data = new document();
                    data.StudentId = model.StudentId;
                    data.Did = model.Did;
                    data.IsActive = model.IsActive;
                    data.CraeteBy = 1;
                    data.CreateDate = DateTime.Now;
                    db.documents.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "Document Data Insert.";
                    return RedirectToAction("Document");
                }
                else
                {
                    return RedirectToAction("Login", "Auth");
                }
            }
            catch (Exception ex)
            {
                return View();
            }

        }

        public ActionResult EditDocument(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && Session["userrole"].ToString() == "1")
                {
                    ViewBag.Document = db.documentTypes.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Title, Value = x.ID.ToString() }).ToList();
                    var prd = db.documents.Where(x => x.ID == id).FirstOrDefault();
                    return View(prd);
                }
                else
                {
                    return RedirectToAction("Login", "Auth");
                }
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult EditDocument(document model)
        {
            try
            {
                if (Session["userid"] != null && Session["userrole"].ToString() == "1")
                {
                    var role = db.documents.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;
                    role.StudentId = model.StudentId;
                    role.Did = model.Did;

                    db.SaveChanges();

                    TempData["success"] = "Document has been updated successfully";

                    return RedirectToAction("Document");
                }
                else
                {
                    return RedirectToAction("Login", "Auth");
                }
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        #endregion


        [HttpPost]
        public ActionResult Registration(Student data)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            // model.Password = Convert.FromBase64String(ch.ComputeSha256Hash(model.PwdS));
            var model = db.Students.Where(a => a.ID == data.ID).FirstOrDefault();
            model.Name = data.Name;
            model.StudentID = data.StudentID;
            model.Mobile = data.Mobile;          
            model.Email = data.Email;
            model.State = data.MST_State.ID;
            model.District = data.MST_District.ID;
            model.City = data.MST_City.ID;
            model.Address = data.Address;
            model.Pincode = data.Pincode;
            model.AnnualFamilyIncome = data.AnnualFamilyIncome;
            model.LanguageId = data.MST_Language.ID;
            model.Religion = data.MST_Religion.ID;
            model.Gender = data.Gender;
            model.DOB = data.DOB;
            model.AadharNo=data.AadharNo;
            model.PanNo = data.PanNo;            
            model.IsActive = true;
            model.IsRegistration = true;
            model.UpdateBy = userid;
            model.UpdatedDate = DateTime.Now;                   
            db.SaveChanges();
            TempData["success"] = "Successfully Update.";
            return RedirectToAction("Index", new {id=1});
        }

        [HttpPost]
        public ActionResult education(Student data)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            // model.Password = Convert.FromBase64String(ch.ComputeSha256Hash(model.PwdS));
            var model = db.Students.Where(a => a.ID == data.ID).FirstOrDefault();
            model.Collage_SchoolName_P = data.Collage_SchoolName_P;
            model.Collage_SchoolName = data.Collage_SchoolName;
            model.Class=data.Class;
            model.Class_P = data.Class_P;
            model.Course_P = data.Course_P;
            model.Course = data.Course;
            model.PassingYear = data.PassingYear;
            model.StudyYear = data.StudyYear;
            model.CGPA = data.CGPA;
            model.IsEducation = true;
            db.SaveChanges();
            TempData["success"] = "Successfully Update.";
            return RedirectToAction("Index", new { id = 2 });
        }

        [HttpPost]
        public ActionResult bankdetail(Student data,HttpPostedFileBase bankfile=null)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            // model.Password = Convert.FromBase64String(ch.ComputeSha256Hash(model.PwdS));
            var model = db.Students.Where(a => a.ID == data.ID).FirstOrDefault();
            if (bankfile != null)
            {              
                string Domain = Request.Url.Scheme + System.Uri.SchemeDelimiter + Request.Url.Host + (Request.Url.IsDefaultPort ? "" : ":" + Request.Url.Port);
                string guid = Guid.NewGuid().ToString("N");
                string ActualPathjoing = string.Concat(Domain + "/Document/BankFile/", string.Concat(guid, Path.GetExtension(bankfile.FileName)));
                var ServerPath = Path.Combine(Server.MapPath("~/Document/BankFile"), string.Concat(guid, Path.GetExtension(bankfile.FileName)));
                string extn = Path.GetExtension(ServerPath);
                bankfile.SaveAs(ServerPath);
                if (System.IO.File.Exists(ServerPath))
                {
                    model.BANKDOCUMENT = ActualPathjoing;
                }
            }
            model.BankName=data.BankName;
            model.ACCOUNTNO = data.ACCOUNTNO;
            model.IFSCCODE = data.IFSCCODE;
            model.IsBank = true;
            db.SaveChanges();
            TempData["success"] = "Successfully Update.";
            return RedirectToAction("Index", new { id = 4 });
        }

        [HttpPost]
        public ActionResult updatepwd(Student data)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            // model.Password = Convert.FromBase64String(ch.ComputeSha256Hash(model.PwdS));
            var model = db.Students.Where(a => a.ID == data.ID).FirstOrDefault();
            model.PwdS = data.PwdS;
            model.Password = Convert.FromBase64String(ch.ComputeSha256Hash(data.PwdS));
            db.SaveChanges();
            TempData["success"] = "Successfully Update.";
            return RedirectToAction("Index");
        }


        [HttpPost]
        public ActionResult FamilyInformation(string Name = "", string Email = "", string Mobile = "", int sid = 0, string Relation = "", int Occupation = 0)
        {
            MST_Family medical = new MST_Family();
            medical.Name = Name;
            medical.StudentID = sid;         
            medical.Email = Email;
            medical.MobileNo = Mobile;
            medical.OccupationID = Occupation;
            medical.Relation = Relation;
            medical.CreatedBy = Convert.ToInt32(Session["userid"]);
            medical.CreatedDate = DateTime.Now;
            db.MST_Family.Add(medical);
            db.SaveChanges();

            var st = db.Students.Where(a => a.ID == sid).FirstOrDefault();
            st.IsFamily = true;
            db.SaveChanges();
            return Json(data: new { success = true, msg = "Data Save" });
        }

        [HttpPost]
        public ActionResult FamilyInformationedit(string Name = "", string Email = "", string Mobile = "", int mid = 0, string Relation = "", int Occupation = 0)
        {

            var medical = db.MST_Family.Where(a => a.ID == mid).FirstOrDefault();
            if(medical != null)
            {
                medical.Name = Name;
                medical.Email = Email;
                medical.MobileNo = Mobile;
                medical.OccupationID = Occupation;
                medical.Relation = Relation;
                db.SaveChanges();
            }
           
            return Json(data: new { success = true, msg = "Data Save" });
        }
      
        public JsonResult MedicalInformationDetail(int id = 0)
        {
            var medicallist = db.MST_Family.Where(a => a.ID == id).FirstOrDefault();
            return Json(medicallist, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult DocumentUpdate(HttpPostedFileBase docfile = null,int sid=0,int did=0,int documentid = 0)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null)
                {
                    var chekdoc = db.documents.Where(a => a.StudentId == sid && a.Did==documentid).Count();
                    if (chekdoc > 0)
                    {
                        TempData["error"] = "The document has already been uploaded";
                        return RedirectToAction("Index");
                    }
                    if (did != 0)
                    {
                        var data = db.documents.Where(a => a.ID == did).FirstOrDefault();                     
                        data.Did = documentid;
                        if(docfile!=null)
                        {
                            int userid = Convert.ToInt32(Session["userid"]);
                            string Domain = Request.Url.Scheme + System.Uri.SchemeDelimiter + Request.Url.Host + (Request.Url.IsDefaultPort ? "" : ":" + Request.Url.Port);
                            string guid = Guid.NewGuid().ToString("N");
                            string ActualPathjoing = string.Concat(Domain + "/Document/Otherdoc/", string.Concat(guid, Path.GetExtension(docfile.FileName)));
                            var ServerPath = Path.Combine(Server.MapPath("~/Document/Otherdoc"), string.Concat(guid, Path.GetExtension(docfile.FileName)));
                            string extn = Path.GetExtension(ServerPath);
                            docfile.SaveAs(ServerPath);
                            if (System.IO.File.Exists(ServerPath))
                            {
                                data.DocumentPath = ActualPathjoing;
                            }
                        }                        
                                             
                        db.SaveChanges();
                    }
                    else
                    {
                      
                        document data = new document();
                        data.StudentId = sid;
                        data.Did = documentid;
                        int userid = Convert.ToInt32(Session["userid"]);
                        string Domain = Request.Url.Scheme + System.Uri.SchemeDelimiter + Request.Url.Host + (Request.Url.IsDefaultPort ? "" : ":" + Request.Url.Port);
                        string guid = Guid.NewGuid().ToString("N");
                        string ActualPathjoing = string.Concat(Domain + "/Document/Transaction/", string.Concat(guid, Path.GetExtension(docfile.FileName)));
                        var ServerPath = Path.Combine(Server.MapPath("~/Document/Transaction"), string.Concat(guid, Path.GetExtension(docfile.FileName)));
                        string extn = Path.GetExtension(ServerPath);
                        docfile.SaveAs(ServerPath);
                        if (System.IO.File.Exists(ServerPath))
                        {
                            data.DocumentPath = ActualPathjoing;
                        }
                        data.IsActive = true;
                        data.CraeteBy = 1;
                        data.CreateDate = DateTime.Now;
                        db.documents.Add(data);
                        db.SaveChanges();

                        var isdoc = db.documents.Where(a => a.StudentId == sid).Count();
                        if(isdoc >=9)
                        {
                            var st = db.Students.Where(a => a.ID == sid).FirstOrDefault();
                            st.IsDocument = true;
                            db.SaveChanges();
                        }
                    }
                   
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "Document Data Insert.";
                    return RedirectToAction("Index");
                }
                else
                {                    
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                return View();
            }

        }
    }
}