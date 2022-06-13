using FCBCPanel.Models;
using SFBCPanel.Context;
using SFBCPanel.Models;
using SIBCPanel.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SFBCPanel.Controllers
{
    public class DepartmentsController : Controller
    {
        DataSource ds = new DataSource();
        // GET: Branchs
        public ActionResult Departments()
        {
            if ((Session["cpanelLogin"] == null) || !Session["cpanelLogin"].ToString().Equals("true"))
            {
                return RedirectToAction("Login", "Login");
            }

            if (Session["userresult"] != null)
            {
                ViewBag.SuccessMessage = Session["userresult"].ToString();
                Session["userresult"] = null;
            }

            List<DepartmentModel> department = ds.GetAllDepartments();
            //List<DepartmentModel> branchs = new List<DepartmentModel>();
            //branchs.Add(new DepartmentModel()
            //{
            //    department_code = "00",
            //    department_name = "test",
            //    department_name_arabic = "تست",
            //    department_status = "Pending"
            //});
            return View(department);
        }

        public ActionResult Authorize()
        {
            if ((Session["cpanelLogin"] == null) || !Session["cpanelLogin"].ToString().Equals("true"))
            {
                return RedirectToAction("Login", "Login");
            }

            if (Session["userresult"] != null)
            {
                ViewBag.SuccessMessage = Session["userresult"].ToString();
                Session["useerresult"] = null;
            }

            List<BranchModel> branchs = ds.GetAllPendingDepartments();
            //List<DepartmentModel> branchs = new List<DepartmentModel>();
            //branchs.Add(new DepartmentModel()
            //{
            //    department_code = "00",
            //    department_name = "test",
            //    department_name_arabic = "تست",
            //    department_status = "0",
            //});
            return View(branchs);
        }

        public ActionResult Details(string epartment_code)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            DepartmentModel branch = ds.getdepartmentdetails(epartment_code);
            return View(branch);
        }

        public ActionResult AuthorizeDepartment(string department_code)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Boolean status = ds.AuthorizeDepartment(department_code);
            if (status)
            {
                TempData["success"] = "Department Authorized.";
            }
            else
            {
                TempData["fail"] = "Department authroization failed.";
            }
            return RedirectToAction("Authorize");
        }

        public ActionResult RejectDepartment(string department_code)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_branch"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            Boolean status = ds.RejectDepartment(department_code);
            if (status)
            {
                TempData["rejectsuccess"] = "Department Rejected.";
            }
            else
            {
                TempData["rejectfail"] = "Department rejection failed.";
            }
            return RedirectToAction("Authorize");
        }

        public ActionResult Add()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["userresult"] != null)
            {
                ViewBag.SuccessMessage = Session["userresult"].ToString();
                Session["userresult"] = null;
            }

            return View();
        }

        [HttpPost]
        public ActionResult Add(DepartmentModel model)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            try
            {
                ModelState.Clear();
                //model.department_status = "p";
                model.department_status = "2";
                //if (ModelState.IsValid)
                //{
                    model.department_code_no = model.department_code;
                    if (ds.checkadmindepartmentnameavailability(model.department_code))
                    {
                        int _records = ds.Insertbranch(model.department_code, model.department_name, model.department_name_arabic, model.department_status, model.department_code_no);
                        if (_records > 0)
                        {
                        // TempData["Success"] = model.department_name + "Department added successfuly";
                        string message = model.department_name + "Department added successfuly";
                        Session["userresult"] = message;

                        return RedirectToAction("Departments");
                        }
                        else
                        {
                            ModelState.AddModelError("", "Can Not Insert");
                        }
                    }
                //}

                else
                {
                    string message = "Department Code already taken ";
                    Session["userresult"] = message;
                    return RedirectToAction("Add");
                    //ModelState.AddModelError("", "Something is missing" + message);
                }
            }
            catch (Exception e)
            {
                string message = "All Fields are required ";
                ModelState.AddModelError("", "Something is missing" + message);
            }
            return View(model);
        }

        [HttpGet]
        public ActionResult Edit(string id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }


            DepartmentModel model;
            model = ds.getdepartment(id);

            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(DepartmentModel updatemodel, string id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            updatemodel.department_code = id;
            updatemodel.department_code_no = id;
            ModelState.Clear();
            if (ModelState.IsValid)
            {
                int _records = ds.Updatedepartment(updatemodel);
                if (_records > 0)
                {
                    TempData["Success"] = updatemodel.department_name + "  department updated successfuly";
                    

                    return RedirectToAction("Departments");
                }
                else
                {
                    ModelState.AddModelError("", "Can Not Update");
                }
            }
            else
            {
                ModelState.AddModelError("", "All Information Required");
            }
            return View(updatemodel);
        }

        public ActionResult Delete(string id)
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            int records = ds.deletedepartment(id);
            if (records > 0)
            {
                TempData["Success"] = "Department deleted successfuly";
                return RedirectToAction("Departments");
            }
            else
            {
                ModelState.AddModelError("", "Can Not Delete");
                return View("Departments");
            }
            // return View("Index");
        }

        public ActionResult managelimits()
        {
            if (Session["user_name"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            if (Session["user_department"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            return View();
        }
    }
}