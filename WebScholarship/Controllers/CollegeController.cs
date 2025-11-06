using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebScholarship.Models;

namespace WebScholarship.Controllers
{
    public class CollegeController : Controller
    {
        hgscholarshipEntities db = new hgscholarshipEntities();
        ComputeHash ch =new ComputeHash();
        // GET: College
        public ActionResult Dashboard(string sDate = null, string eDate = null)
        {
            if (Session["userid"] != null && Session["userrole"].ToString() == "1")
            {
                DateTime startDate = ((sDate != "" || sDate != null) ? Convert.ToDateTime(sDate) : DateTime.Now);
                DateTime endDate = ((eDate != "" || eDate != null) ? Convert.ToDateTime(eDate) : DateTime.Now);
                int userid = Convert.ToInt32(Session["userid"]);
                var data = db.Students.Where(a => a.Collage == userid).ToList();
                if ((sDate != null || sDate != null) && (eDate != "" || eDate != null))
                {
                    data = data.Where(a => a.CreatedDate >= startDate && a.CreatedDate <= endDate).ToList();
                }
                ViewBag.approve = data.Where(a => a.IsApprove == true).Count();
                ViewBag.reject = data.Where(a => a.IsApprove == false).Count();
                ViewBag.all = data.Count();
                ViewBag.topfive = data.OrderByDescending(a => a.CreatedDate).Take(5).ToList();
                ViewBag.transferamount = db.MST_scholarshipsTransation.Where(a => a.IsActive == true && a.MST_scholarshipsEnroll.Student.Collage == userid).Sum(a => a.Amount);
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Auth");
            }
           
        }


        public ActionResult StudentList(string sDate = null, string eDate = null, int? StatusID = 0)
        {
            DateTime startDate = ((sDate != "" || sDate !=null) ? Convert.ToDateTime(sDate) : DateTime.Now);
            DateTime endDate = ((eDate != "" || eDate != null) ? Convert.ToDateTime(eDate) : DateTime.Now);           
            int userid = Convert.ToInt32(Session["userid"]);
            bool isapprove=StatusID==0?false:StatusID==1?true:false;

            var data = db.Students.Where(a=>a.Collage == userid).ToList();
            if((sDate!=null || sDate!=null)&& (eDate!="" || eDate!=null))
            {
                data = data.Where(a => a.CreatedDate >= startDate && a.CreatedDate <= endDate).ToList();
            }
            bool sid = StatusID == 0 ? false : StatusID == 1 ? true : false;
            if(StatusID!=2)
            {
                data = data.Where(a => a.IsApprove == sid).ToList();
            }
            return View(data);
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
        public ActionResult Registration()
        {
            ViewBag.state = db.MST_State.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.State_Name, Value = x.ID.ToString() }).ToList();
            ViewBag.district = db.MST_District.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.District_Name, Value = x.ID.ToString() }).ToList();
            ViewBag.city = db.MST_City.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.City_Name, Value = x.ID.ToString() }).ToList();
            ViewBag.Language = db.MST_Language.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Language, Value = x.ID.ToString() }).ToList();
            ViewBag.Occupation = db.MST_Occupation.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Occupation, Value = x.ID.ToString() }).ToList();
            ViewBag.Religion = db.MST_Religion.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Religion_Name, Value = x.ID.ToString() }).ToList();
            return View();
        }

        [HttpPost]
        public ActionResult Registration(Student model)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            model.PwdS = ch.GeneratePassword(8);
            model.Password = Convert.FromBase64String(ch.ComputeSha256Hash(model.PwdS));
            model.IsApprove = true;
            model.ApproveBy = userid;
            model.CreatedBy = userid;
            model.IsRegistration = true;
            model.CreatedDate = DateTime.Now;
            model.Collage = userid;
            db.Students.Add(model);
            db.SaveChanges();
            TempData["success"] = "Registration successfully done.";
            return RedirectToAction("StudentList");
        }

        public ActionResult EditRegistration(int id)
        {
            ViewBag.state = db.MST_State.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.State_Name, Value = x.ID.ToString() }).ToList();
            ViewBag.district = db.MST_District.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.District_Name, Value = x.ID.ToString() }).ToList();
            ViewBag.city = db.MST_City.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.City_Name, Value = x.ID.ToString() }).ToList();
            ViewBag.Language = db.MST_Language.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Language, Value = x.ID.ToString() }).ToList();
            ViewBag.Occupation = db.MST_Occupation.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Occupation, Value = x.ID.ToString() }).ToList();
            ViewBag.Religion = db.MST_Religion.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Religion_Name, Value = x.ID.ToString() }).ToList();

            var data = db.Students.Where(a => a.ID == id).FirstOrDefault();
            return View(data);
        }

        [HttpPost]
        public ActionResult EditRegistration(Student data)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            // model.Password = Convert.FromBase64String(ch.ComputeSha256Hash(model.PwdS));
            var model = db.Students.Where(a => a.ID == data.ID).FirstOrDefault();
            model.Name = data.Name;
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
            model.AadharNo = data.AadharNo;
            model.PanNo = data.PanNo;
            model.IsApprove = data.IsApprove;
            model.IsActive = true;
            model.UpdateBy = userid;
            model.UpdatedDate = DateTime.Now;
            db.SaveChanges();
            TempData["success"] = "Successfully Update.";
            return RedirectToAction("StudentList");
        }



        public ActionResult Eduction(int id)
        {
            var data = db.MST_Education.Where(a => a.StudentID == id).ToList();
            ViewBag.sid = id;
            return View(data);
        }

        public ActionResult EductionAdd(int id)
        {
            MST_Education edu = new MST_Education();
            edu.StudentID = id;
            ViewBag.course = db.MST_Course.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Course, Value = x.ID.ToString() }).ToList();
            return View(edu);
        }

        [HttpPost]
        public ActionResult EductionAdd(MST_Education model)
        {
            int userid = Convert.ToInt32(Session["userid"]);           
            model.CreatedBy = userid;
            model.CreatedDate = DateTime.Now;           
            db.MST_Education.Add(model);
            db.SaveChanges();
            TempData["success"] = "Education successfully save.";
            return RedirectToAction("Eduction",new {id=model.StudentID});
        }

        public ActionResult EductionEdit(int id)
        {
          var data=db.MST_Education.Where(a=>a.ID == id).FirstOrDefault();
            ViewBag.course = db.MST_Course.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Course, Value = x.ID.ToString() }).ToList();
            return View(data);
        }

        [HttpPost]
        public ActionResult EductionEdit(MST_Education model)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.MST_Education.Where(x => x.ID == model.ID).FirstOrDefault();
            data.Collage_SchoolName=model.Collage_SchoolName;
            data.Class = model.Class;
            data.Course = model.Course;
            data.StudentID = model.StudentID;
            data.CGPA=model.CGPA;
            data.PassingYear = model.PassingYear;            
            data.UpdateBy = userid;
            data.UpdatedDate = DateTime.Now;         
            db.SaveChanges();
            TempData["success"] = "Education successfully update.";
            return RedirectToAction("Eduction", new { id = model.StudentID });
        }



        public ActionResult FamilyList(int id)
        {
            var data = db.MST_Family.Where(a => a.StudentID == id).ToList();
            ViewBag.sid = id;
            return View(data);
        }

        public ActionResult FamilyAdd(int id)
        {
            MST_Family edu = new MST_Family();
            edu.StudentID = id;
            ViewBag.occupation = db.MST_Occupation.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Occupation, Value = x.ID.ToString() }).ToList();
            return View(edu);
        }

        [HttpPost]
        public ActionResult FamilyAdd(MST_Family model)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            model.CreatedBy = userid;
            model.CreatedDate = DateTime.Now;
            db.MST_Family.Add(model);
            db.SaveChanges();
            TempData["success"] = "Family successfully save.";
            return RedirectToAction("FamilyList", new { id = model.StudentID });
        }

        public ActionResult FamilyEdit(int id)
        {
            var data = db.MST_Family.Where(a => a.ID == id).FirstOrDefault();
            ViewBag.occupation = db.MST_Occupation.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.Occupation, Value = x.ID.ToString() }).ToList();
            return View(data);
        }

        [HttpPost]
        public ActionResult FamilyEdit(MST_Family model)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.MST_Family.Where(x => x.ID == model.ID).FirstOrDefault();
            data.Relation = model.Relation;
            data.Name = model.Name;
            data.OccupationID = model.OccupationID;
            data.Email = model.Email;
            data.MobileNo = model.MobileNo;
            data.AlternateNo = model.AlternateNo;
            data.StudentID = model.StudentID;
            data.UpdateBy = userid;
            data.UpdatedDate = DateTime.Now;
            db.SaveChanges();
            TempData["success"] = "Family successfully update.";
            return RedirectToAction("FamilyList", new { id = model.StudentID });
        }




        public ActionResult SchlershipEnroll()
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.MST_scholarshipsEnroll.Where(a => a.IsActive == true && a.Student.Collage == userid).ToList();
            return View(data);
        }


        public ActionResult EnrollForm()
        {
            int userid = Convert.ToInt32(Session["userid"]);
            ViewBag.scholership = db.MST_scholarships.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.scholarship, Value = x.ID.ToString() }).ToList();
            ViewBag.student = db.Students.Where(x => x.IsActive == true && x.Collage==userid).Select(x => new SelectListItem { Text = x.Name, Value = x.ID.ToString() }).ToList();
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
            ViewBag.student = db.Students.Where(x => x.IsActive == true && x.Collage == userid).Select(x => new SelectListItem { Text = x.Name, Value = x.ID.ToString() }).ToList();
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

        public ActionResult SchlershipTransaction()
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.MST_scholarshipsTransation.Where(a => a.IsActive == true && a.MST_scholarshipsEnroll.Student.Collage == userid).ToList();
            return View(data);
        }

        public ActionResult TransactionForm()
        {
            int userid = Convert.ToInt32(Session["userid"]);
            ViewBag.scholership = db.MST_scholarshipsEnroll.Where(x => x.IsActive == true && x.Student.Collage==userid).Select(x => new SelectListItem { Text = x.Student.Name, Value = x.ID.ToString() }).ToList();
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
            ViewBag.scholership = db.MST_scholarshipsEnroll.Where(x => x.IsActive == true && x.Student.Collage == userid).Select(x => new SelectListItem { Text = x.Student.Name, Value = x.ID.ToString() }).ToList();
            return View(data);
        }

        [HttpPost]
        public ActionResult TransactionEdit(MST_scholarshipsTransation model, HttpPostedFileBase imgProfileC = null)
        {
            int userid = Convert.ToInt32(Session["userid"]);
            var data = db.MST_scholarshipsTransation.Where(a => a.ID == model.ID).FirstOrDefault();
           if(imgProfileC!=null)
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