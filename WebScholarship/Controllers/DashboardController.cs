using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace WebScholarship.Controllers
{
    public class DashboardController : Controller
    {
        hgscholarshipEntities db = new hgscholarshipEntities();
        // GET: Dashboard
        public ActionResult Dashboard(string sDate = null, string eDate = null)
        {
            if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
            {
                DateTime startDate = ((sDate != "" || sDate != null) ? Convert.ToDateTime(sDate) : DateTime.Now);
                DateTime endDate = ((eDate != "" || eDate != null) ? Convert.ToDateTime(eDate) : DateTime.Now);
                int userid = Convert.ToInt32(Session["userid"]);
                var data = db.Students.ToList();
                if ((sDate != null || sDate != null) && (eDate != "" || eDate != null))
                {
                    data = data.Where(a => a.CreatedDate >= startDate && a.CreatedDate <= endDate).ToList();
                }
                ViewBag.approve = data.Where(a => a.IsApprove == true).Count();
                ViewBag.reject = data.Where(a => a.IsReject == true).Count();
                ViewBag.pending = data.Where(a => a.IsRegistration != true || a.IsBank != true || a.IsEducation != true || a.IsDocument != true || a.IsFamily != true).Count();
                ViewBag.all = data.Count();
                ViewBag.college = db.MST_Collage.Where(a => a.IsActive == true).Count();               
                ViewBag.inquery = db.MST_UserQuery.Where(a => a.IsActive == true).Count();
                ViewBag.topfive = data.OrderByDescending(a => a.CreatedDate).Take(5).ToList();
                ViewBag.transferamount = db.MST_scholarshipsTransation.Where(a => a.IsActive == true).Sum(a => a.Amount);
                ViewBag.benificiar = db.MST_scholarshipsTransation.Where(a => a.IsActive == true).Count();

                ViewBag.collegelist = db.MST_Collage.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.CollageName + ", " + x.Location + ", " + x.Courseoffered, Value = x.ID.ToString() }).ToList();
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Auth");
            }
           
        }



        //public ActionResult GetFilteredData(int collegeF = 0, string sDate = null, string eDate = null)
        //{
        //    try
        //    {
        //        DateTime startDate = ((sDate != "") ? Convert.ToDateTime(sDate) : DateTime.Now);
        //        DateTime endDate = ((eDate != "") ? Convert.ToDateTime(eDate) : DateTime.Now);

        //        int userid = Convert.ToInt32(Session["userid"]);
        //        int role = Convert.ToInt32(Session["userrole"]);
        //        var application = 0;
        //        var pending = 0;
        //        var reject = 0;
        //        var benficary = 0;
        //        //var iqtransfer=new TRN209_EmpTransferLog();
        //        int inquery = 0;
        //        int approve = 0;
        //        int amount = 0;
        //        //var bdata = db.SP_RECENTBIRTHDAY(location).ToList();
        //        if (collegeF == 0 && role == 1)
        //        {
                   

        //            //retirementdata = db.TRN201_EMPLOYEEJOINING.Where(a => a.ISACTIVE == true && a.Is_Approve == 4 && (Convert.ToInt32(DateTime.Now.Year) - Convert.ToInt32(a.DOB.Value.Year)) <= 60).Count();

        //            return Json(data: new { success = true, joining = joining, pending = pendingApproval, transfer = transfer, exit = exit, confirmation = confirmation, retirement = 0, postions = postions }, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            postions = (from pos in db.Mst110_POSITION
        //                        join loc in db.Mst103_LOCATION on pos.LOCATIONID equals loc.ID
        //                        where pos.ISACTIVE == true && loc.ID == location
        //                        select new
        //                        {
        //                            pos.ID
        //                        }).Count();

        //            joining = (from emp in db.TRN201_EMPLOYEEJOINING
        //                       join position in db.Mst110_POSITION on emp.POSITIONCODE equals position.CODE
        //                       where emp.ISACTIVE == true && (role != 1 ? (role == 5 ? position.SiteHrID == userid : role == 6 ? position.RMangrID == userid : emp.CREATEBY != 0) : emp.CREATEBY != 0) && position.LOCATIONID == location && (DepId != 0 ? position.DEPTID == DepId : emp.ISACTIVE == true) && ((sDate != "" && eDate != "") ? (emp.DATEOFJOINING >= startDate || emp.DATEOFJOINING <= endDate) : emp.ISACTIVE == true)
        //                       select new
        //                       {
        //                           emp.ID
        //                       }).Count();

        //            pendingApproval = (from emp in db.TRN201_EMPLOYEEJOINING
        //                               join position in db.Mst110_POSITION on emp.POSITIONCODE equals position.CODE
        //                               where emp.ISACTIVE == true && (role != 1 ? (role == 5 ? position.SiteHrID == userid : role == 6 ? position.RMangrID == userid : emp.CREATEBY != 0) : emp.CREATEBY != 0) && (emp.Is_Approve == 1 || emp.Is_Approve == 2 || emp.Is_Approve == 3) && position.LOCATIONID == location && (DepId != 0 ? position.DEPTID == DepId : emp.ISACTIVE == true) && (sDate != "" && eDate != "" ? emp.DATEOFJOINING >= startDate || emp.DATEOFJOINING <= endDate : emp.ISACTIVE == true)
        //                               select new
        //                               {
        //                                   emp.ID
        //                               }).Count();

        //            var iqtransfer = db.TRN209_EmpTransferLog.Where(x => x.ISACTIVE == true && x.LOCATIONID == location);
        //            if (sDate != "" && eDate != "")
        //                iqtransfer = iqtransfer.Where(x => x.CREATEDATE >= startDate || x.CREATEDATE <= endDate);
        //            if (DepId != 0)
        //                iqtransfer = iqtransfer.Where(x => x.DEPTID == DepId);
        //            transfer = iqtransfer.DistinctBy(x => x.EMPID).Count();

        //            //exit
        //            exit = (from emp in db.TRN201_EMPLOYEEJOINING
        //                    join position in db.Mst110_POSITION on emp.POSITIONCODE equals position.CODE
        //                    where emp.ISACTIVE == true && (role != 1 ? (role == 5 ? position.SiteHrID == userid : role == 6 ? position.RMangrID == userid : emp.CREATEBY != 0) : emp.CREATEBY != 0) && emp.ExitStatus == 1 && position.LOCATIONID == location && (DepId != 0 ? position.DEPTID == DepId : emp.ISACTIVE == true) && (sDate != "" && eDate != "" ? emp.DATEOFJOINING >= startDate || emp.DATEOFJOINING <= endDate : emp.ISACTIVE == true)
        //                    select new
        //                    {
        //                        emp.ID
        //                    }).Count();

        //            confirmation = (from emp in db.TRN201_EMPLOYEEJOINING
        //                            join position in db.Mst110_POSITION on emp.POSITIONCODE equals position.CODE
        //                            where emp.ISACTIVE == true && (role != 1 ? (role == 5 ? position.SiteHrID == userid : role == 6 ? position.RMangrID == userid : emp.CREATEBY != 0) : emp.CREATEBY != 0) && emp.Is_Approve == 4 && position.LOCATIONID == location && (DepId != 0 ? position.DEPTID == DepId : emp.ISACTIVE == true) && (sDate != "" && eDate != "" ? emp.DATEOFJOINING >= startDate || emp.DATEOFJOINING <= endDate : emp.ISACTIVE == true)
        //                            select new
        //                            {
        //                                emp.ID
        //                            }).Count();
        //            //retirementdata = db.TRN201_EMPLOYEEJOINING.Where(a => a.ISACTIVE == true && a.Is_Approve == 4 && (role != 1 ? (role == 5 ? position.SiteHrID == userid : role == 6 ? position.RMangrID == userid : emp.CREATEBY != 0) : emp.CREATEBY != 0) && (Convert.ToInt32(DateTime.Now.Year) - Convert.ToInt32(a.DOB.Value.Year)) <= 60).Count();

        //            return Json(data: new { success = true, joining = joining, pending = pendingApproval, transfer = transfer, exit = exit, confirmation = confirmation, retirement = 0, postions = postions }, JsonRequestBehavior.AllowGet);
        //        }               

        //    }
        //    catch (Exception)
        //    {

        //        return Json(data: new { success = false }, JsonRequestBehavior.AllowGet);
        //    }

        //}


        #region documenttype
        public ActionResult DocumentType()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.documentTypes.ToList();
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

        public ActionResult AddDocumentType()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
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
        public ActionResult AddDocumentType(documentType model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {

                    documentType data = new documentType();
                    data.Title = model.Title;
                    data.IsActive = model.IsActive;
                    data.CreatedBy = 1;
                    data.CreateDate = DateTime.Now;
                    db.documentTypes.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "Document Type Insert.";
                    return RedirectToAction("DocumentType");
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

        public ActionResult EditDocumentType(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var prd = db.documentTypes.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditDocumentType(documentType model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var role = db.documentTypes.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;                  
                    role.Title = model.Title;

                    db.SaveChanges();

                    TempData["success"] = "Document Type has been updated successfully";

                    return RedirectToAction("DocumentType");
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
      

        #region statemaster
        public ActionResult StateMaster()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.MST_State.ToList();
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

        public ActionResult AddState()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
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
        public ActionResult AddState(MST_State model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {

                    MST_State data = new MST_State();
                    data.State_Name = model.State_Name;
                    data.IsActive = model.IsActive;
                    data.CreatedBy = 1;
                    data.CreatedDate = DateTime.Now;
                    db.MST_State.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "State Data Insert.";
                    return RedirectToAction("RoleMaster");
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

        public ActionResult EditState(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var prd = db.MST_State.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditState(MST_State model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var role = db.MST_State.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;
                    role.UpdateBy = model.UpdateBy;
                    role.UpdatedDate = model.UpdatedDate;
                    role.State_Name = model.State_Name;

                    db.SaveChanges();

                    TempData["success"] = "State has been updated successfully";

                    return RedirectToAction("StateMaster");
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

        #region Districtmaster
        public ActionResult DistrictMaster()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.MST_District.ToList();                 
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

        public ActionResult AddDistrict()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    ViewBag.state = db.MST_State.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.State_Name, Value = x.ID.ToString() }).ToList();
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
        public ActionResult AddDistrict(MST_District model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {

                    MST_District data = new MST_District();
                    data.District_Name = model.District_Name;
                    data.StateID = model.StateID;
                    data.IsActive = model.IsActive;
                    data.CreatedBy = 1;
                    data.CreatedDate = DateTime.Now;
                    db.MST_District.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "District Data Insert.";
                    return RedirectToAction("DistrictMaster");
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

        public ActionResult EditDistrict(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    ViewBag.state = db.MST_State.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.State_Name, Value = x.ID.ToString() }).ToList();
                    var prd = db.MST_District.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditDistrict(MST_District model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var role = db.MST_District.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;
                    role.UpdateBy = model.UpdateBy;
                    role.UpdatedDate = model.UpdatedDate;
                    role.StateID = model.StateID;
                    role.District_Name = model.District_Name;

                    db.SaveChanges();

                    TempData["success"] = "District has been updated successfully";

                    return RedirectToAction("DistrictMaster");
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

        #region Citymaster
        public ActionResult CityMaster()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.MST_City.ToList();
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

        public ActionResult AddCity()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    ViewBag.state = db.MST_State.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.State_Name, Value = x.ID.ToString() }).ToList();
                    ViewBag.district = db.MST_District.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.District_Name, Value = x.ID.ToString() }).ToList();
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
        public ActionResult AddCity(MST_City model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {

                    MST_City data = new MST_City();
                    data.City_Name = model.City_Name;
                    data.District_ID = model.District_ID;
                    data.State_ID = model.State_ID;
                    data.IsActive = model.IsActive;
                    data.CreatedBy = 1;
                    data.CreatedDate = DateTime.Now;
                    db.MST_City.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "City Data Insert.";
                    return RedirectToAction("CityMaster");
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

        public ActionResult EditCity(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    ViewBag.state = db.MST_State.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.State_Name, Value = x.ID.ToString() }).ToList();
                    ViewBag.district = db.MST_District.Where(x => x.IsActive == true).Select(x => new SelectListItem { Text = x.District_Name, Value = x.ID.ToString() }).ToList();
                    var prd = db.MST_City.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditCity(MST_City model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var role = db.MST_City.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;
                    role.UpdateBy = model.UpdateBy;
                    role.UpdatedDate = model.UpdatedDate;
                    role.City_Name = model.City_Name;
                    role.District_ID  = model.District_ID;
                    role.State_ID = model.State_ID;


                    db.SaveChanges();

                    TempData["success"] = "City has been updated successfully";

                    return RedirectToAction("CityMaster");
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

        #region rolemaster
        public ActionResult RoleMaster()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.MST_Role.ToList();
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

        public ActionResult AddRole()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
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
        public ActionResult AddRole(MST_Role model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {

                    MST_Role data = new MST_Role();
                    data.Role = model.Role;
                    data.IsActive = model.IsActive;
                    data.CreatedBy = 1;
                    data.CreatedDate = DateTime.Now;                   
                    db.MST_Role.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "Role Data Insert.";
                    return RedirectToAction("RoleMaster");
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

        public ActionResult EditRole(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var prd = db.MST_Role.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditRole(MST_Role model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var role = db.MST_Role.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;
                    role.UpdateBy = model.UpdateBy;
                    role.UpdatedDate = model.UpdatedDate;
                    role.Role = model.Role;
                   
                    db.SaveChanges();

                    TempData["success"] = "Role has been updated successfully";

                    return RedirectToAction("RoleMaster");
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

        #region coursemaster
        public ActionResult CourseMaster()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.MST_Course.ToList();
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

        public ActionResult AddCourse()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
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
        public ActionResult AddCourse(MST_Course model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {

                    MST_Course data = new MST_Course();
                    data.Course = model.Course;
                    data.IsActive = model.IsActive;
                    data.CreatedBy = 1;
                    data.CreatedDate = DateTime.Now;
                    db.MST_Course.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "Course Data Insert.";
                    return RedirectToAction("CourseMaster");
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

        public ActionResult EditCourse(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var prd = db.MST_Course.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditCourse(MST_Course model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var role = db.MST_Course.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;
                    role.UpdateBy = model.UpdateBy;
                    role.UpdatedDate = model.UpdatedDate;
                    role.Course = model.Course;

                    db.SaveChanges();

                    TempData["success"] = "Course has been updated successfully";

                    return RedirectToAction("CourseMaster");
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

        #region languagemaster
        public ActionResult LanguageMaster()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.MST_Language.ToList();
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

        public ActionResult AddLanguage()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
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
        public ActionResult AddLanguage(MST_Language model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {

                    MST_Language data = new MST_Language();
                    data.Language = model.Language;
                    data.IsActive = model.IsActive;
                    data.CreatedBy = 1;
                    data.CreatedDate = DateTime.Now;
                    db.MST_Language.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "Language Data Insert.";
                    return RedirectToAction("LanguageMaster");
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

        public ActionResult EditLanguage(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var prd = db.MST_Language.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditLanguage(MST_Language model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var role = db.MST_Language.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;
                    role.UpdateBy = model.UpdateBy;
                    role.UpdatedDate = model.UpdatedDate;
                    role.Language = model.Language;

                    db.SaveChanges();

                    TempData["success"] = "Language has been updated successfully";

                    return RedirectToAction("LanguageMaster");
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

        #region occupationmaster
        public ActionResult OccupatioMaster()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.MST_Occupation.ToList();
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

        public ActionResult AddOccupatio()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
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
        public ActionResult AddOccupatio(MST_Occupation model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {

                    MST_Occupation data = new MST_Occupation();
                    data.Occupation = model.Occupation;
                    data.IsActive = model.IsActive;
                    data.CreatedBy = 1;
                    data.CreatedDate = DateTime.Now;
                    db.MST_Occupation.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "Occupatio Data Insert.";
                    return RedirectToAction("OccupatioMaster");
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

        public ActionResult EditOccupatio(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var prd = db.MST_Occupation.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditOccupatio(MST_Occupation model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var role = db.MST_Occupation.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;
                    role.UpdateBy = model.UpdateBy;
                    role.UpdatedDate = model.UpdatedDate;
                    role.Occupation = model.Occupation;

                    db.SaveChanges();

                    TempData["success"] = "Occupatio has been updated successfully";

                    return RedirectToAction("OccupatioMaster");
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

        #region religionmaster
        public ActionResult ReligionMaster()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.MST_Religion.ToList();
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

        public ActionResult AddReligion()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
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
        public ActionResult AddReligion(MST_Religion model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {

                    MST_Religion data = new MST_Religion();
                    data.Religion_Name = model.Religion_Name;
                    data.IsActive = model.IsActive;
                    data.CreatedBy = 1;
                    data.CreatedDate = DateTime.Now;
                    db.MST_Religion.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "Religion Data Insert.";
                    return RedirectToAction("ReligionMaster");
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

        public ActionResult EditReligion(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var prd = db.MST_Religion.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditReligion(MST_Religion model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var role = db.MST_Religion.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;
                    role.UpdateBy = model.UpdateBy;
                    role.UpdatedDate = model.UpdatedDate;
                    role.Religion_Name = model.Religion_Name;

                    db.SaveChanges();

                    TempData["success"] = "Religion has been updated successfully";

                    return RedirectToAction("ReligionMaster");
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

        #region querytypemaster
        public ActionResult QueryTypeMaster()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.MST_Query.ToList();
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

        public ActionResult AddQueryType()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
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
        public ActionResult AddQueryType(MST_Query model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {

                    MST_Query data = new MST_Query();
                    data.Query = model.Query;
                    data.IsActive = model.IsActive;
                    data.CreatedBy = 1;
                    data.CreatedDate = DateTime.Now;
                    db.MST_Query.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "QueryType Data Insert.";
                    return RedirectToAction("QueryTypeMaster");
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

        public ActionResult EditQueryType(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var prd = db.MST_Query.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditQueryType(MST_Query model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var role = db.MST_Query.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;
                    role.UpdateBy = model.UpdateBy;
                    role.UpdatedDate = model.UpdatedDate;
                    role.Query = model.Query;

                    db.SaveChanges();

                    TempData["success"] = "Query Type has been updated successfully";

                    return RedirectToAction("QueryTypeMaster");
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

        #region ScholershipData
        public ActionResult ScholarshipsMaster()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.MST_scholarships.ToList();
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

        public ActionResult AddScholarships()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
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
        public ActionResult AddScholarships(MST_scholarships model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {

                    MST_scholarships data = new MST_scholarships();
                    data.scholarship = model.scholarship;
                    data.Description = model.Description;
                    data.Amount = model.Amount;
                    data.Year = model.Year;
                    data.IsActive = model.IsActive;
                    data.CreatedBy = 1;
                    data.CreatedDate = DateTime.Now;
                    db.MST_scholarships.Add(data);
                    db.SaveChanges();
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "Scholarships Data Insert.";
                    return RedirectToAction("ScholarshipsMaster");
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

        public ActionResult EditScholarships(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var prd = db.MST_scholarships.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditScholarships(MST_scholarships model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var role = db.MST_scholarships.Where(x => x.ID == model.ID).FirstOrDefault();
                    role.ID = model.ID;
                    role.IsActive = model.IsActive;
                    role.Amount= model.Amount;
                    role.UpdateBy = model.UpdateBy;
                    role.UpdatedDate = model.UpdatedDate;
                    role.scholarship = model.scholarship;
                    role.Description = model.Description;
                    role.Year = model.Year;

                    db.SaveChanges();

                    TempData["success"] = "Scholarships has been updated successfully";

                    return RedirectToAction("ScholarshipsMaster");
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

        #region CollegeMaster
        public ActionResult CollegeMaster()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var data = db.MST_Collage.ToList();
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

        public ActionResult AddCollege()
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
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
        public ActionResult AddCollege(MST_Collage model)
        {
            //TempData["confirm"] = "true";
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    int userid = Convert.ToInt32(Session["userid"]);
                   db.spMST_Collage(0, model.CollageName, model.Username, model.password.ToString(), model.Location, model.MobileNo, model.EmailID, userid,true,1);                    
                    //TempData["confirm"] = "fasle";
                    TempData["success"] = "College Data Insert.";
                    return RedirectToAction("CollegeMaster");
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

        public ActionResult EditCollege(int id = 0)
        {

            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    var prd = db.MST_Collage.Where(x => x.ID == id).FirstOrDefault();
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
        public ActionResult EditCollege(MST_Collage model)
        {
            try
            {
                if (Session["userid"] != null && (Session["userrole"].ToString() == "1" || Session["userrole"].ToString() == "4"))
                {
                    int userid = Convert.ToInt32(Session["userid"]);
                    var role = db.MST_Collage.Where(x => x.ID == model.ID).FirstOrDefault();                  
                    db.spMST_Collage(role.ID, model.CollageName, model.Username, model.password.ToString(), model.Location, model.MobileNo, model.EmailID, userid, true, 2);

                    TempData["success"] = "College has been updated successfully";

                    return RedirectToAction("CollegeMaster");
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

        #region userInquiry

        public ActionResult UserInquiry()
        {
            var data = db.MST_UserQuery.ToList();
            return View(data);
        }

        #endregion


       

    }
}