using ClubsCRM.Model;
using ClubsCRM.Model.Model;
using ClubsCRM.Services;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using System.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Web;
using System.Web.SessionState;
using WebApplication.Common;
using System.Drawing;
using NPOI.HSSF.UserModel;
using System.Globalization;
using ClubsCRM.Model.Model.Table;
using WebApplication.Models;
using System.Net.Http;
using ClubsAPI.Common;
using Newtonsoft.Json;
using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Utilities;
using System.Configuration;
using NPOI.SS.Util;

namespace WebApplication.Controllers
{
    public class SystemUserController : BaseController
    {

        private List<SelectListItem> lstStatus = new List<SelectListItem> {
            new SelectListItem { Text = "All", Value = "100" },
            new SelectListItem { Text = "Enable", Value = "1" },
            new SelectListItem { Text = "Disable", Value = "0" },
        };
        private List<SelectListItem> lstPublishType = new List<SelectListItem> {
            new SelectListItem { Text = "All", Value = "100" },
            new SelectListItem { Text = "Public", Value = "1" },
            new SelectListItem { Text = "Private", Value = "2" },
            new SelectListItem { Text = "Member", Value = "2" },
        };


        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {

            SystemUserListViewModel model = new SystemUserListViewModel();
            model.lst_role = _system_user_services.GetSystemUserRole();

            if (Session["seach_username"] != null && isBack == 1)
            {

                model.username = Session["seach_username"].ToString();
                model.role_id = Convert.ToInt32(Session["seach_role"]);
                List<systemUserByRole> lstSystemUser = _system_user_services.SearchSystemUser(model.username, model.role_id);
                model.lst_user = lstSystemUser;
            }

            return View(model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(SystemUserListViewModel model)
        {
            model.lst_role = _system_user_services.GetSystemUserRole();

            Session["seach_username"] = model.username != null ? model.username : "";
            Session["seach_role"] = model.role_id != 0 ? model.role_id : 100;
            List<systemUserByRole> lstSystemUser = _system_user_services.SearchSystemUser(model.username, model.role_id);
            model.lst_user = lstSystemUser;

            return View(model);

        }

        [CustomAttribte("Create")]
        public ActionResult SystemUserCreate()
        {

            SystemUserModel model = new SystemUserModel();
            model.lst_role = _system_user_services.GetSystemUserRole();
            return View(model);
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult SystemUserResetPassword(int user_id, int type)
        {
            systemUser system_user = new systemUser();
            system_user.id = user_id;
            system_user.login_fail_counter = 0;

            if (type == 1)
            {
                system_user.password = "6901933ceac755ffbce95b2a71b6bde133dd3447ca96e217880a016a07107c76";
            }

            bool result = _system_user_services.SystemUserResetPassword(system_user);

            return Json(new { success = result, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }


        [CustomAttribte("Create")]
        [HttpPost]
        public ActionResult SystemUserCreate(SystemUserModel view_model)
        {

            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            view_model.lst_role = _system_user_services.GetSystemUserRole();

            if (!String.IsNullOrEmpty(view_model.username))
            {
                if (_system_user_services.CheckDuplicatedSystemUser(view_model.username))
                {
                    ModelState.AddModelError("error", "Duplicated username");
                }
            }

            if (ModelState.IsValid)
            {


                systemUser _system_user = new systemUser();
                _system_user.username = view_model.username;
                _system_user.password = "6901933ceac755ffbce95b2a71b6bde133dd3447ca96e217880a016a07107c76";
                _system_user.status = view_model.Status;
                _system_user.lastModifiedBy = user.id;
                _system_user.lastModifiedTime = DateTime.Now;
                _system_user.login_fail_counter = 0;


                int created_user_id = _system_user_services.SystemUserCreate(_system_user);

                if (created_user_id > 0)
                {
                    systemUserRole user_role = new systemUserRole
                    {
                        system_user_id = created_user_id,
                        role_id = view_model.role_id,
                        lastModifiedBy = user.id,
                        lastModifiedTime = DateTime.Now

                    };

                    int user_id = _system_user_services.SystemUserRoleCreate(user_role);
                }
                ViewBag.Error = false;
                ViewBag.Message = "Record created";
                ModelState.Clear();
            }
            else
            {
                var errorMessages = ModelState.Values.SelectMany(v => v.Errors)
                                     .Select(e => e.ErrorMessage)
                                     .ToList();
                foreach (var errorMessage in errorMessages)
                {
                    ViewBag.Message = ViewBag.Message + errorMessage + "<br />";
                }

            }
            return View(view_model);
        }

        [CustomAttribte("Update")]
        public ActionResult SystemUserUpdate(int id = 0)
        {

            SystemUserModel model = new SystemUserModel();
            model.lst_role = _system_user_services.GetSystemUserRole();
            systemUser system_user = _system_user_services.GetSystemUserById(id);
            model.username = system_user.username;
            model.Status = system_user.status;
            model.role_id = _system_user_services.GetRoleByUserId(id).role_id;
            return View(model);
        }

        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult SystemUserUpdate(SystemUserModel model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            try
            {
                model.lst_role = _system_user_services.GetSystemUserRole();
                systemUserRole user_role = new systemUserRole
                {
                    system_user_id = model.id,
                    role_id = model.role_id,
                    lastModifiedBy = _system_user.id,
                    lastModifiedTime = DateTime.Now

                };

                model.role_id = _system_user_services.SystemUserRoleCreate(user_role);
                systemUser user = _system_user_services.GetSystemUserById(model.id);
                user.status = model.Status;
                bool result = _system_user_services.UpdateSystemUser(user);
                ViewBag.Error = false;
                ViewBag.Message = "Record updated";

                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.ToString();
                return View(model);
            }
        }

        [CustomAttribte("Read")]
        public ActionResult ExportToExcel()
        {
            List<systemUserByRole> lst_system_user = _system_user_services.SearchSystemUser("",100);
            List<systemMenuSection> lst_section = _system_menu_services.GetSystemMenuSection().OrderBy(s => s.id).ToList();
            List<systemMenuModule> lst_module = _system_menu_services.GetSystemMenuModule().OrderBy(m => m.section_id).ThenBy(m => m.id).ToList();

            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);

            for (int col = 0; col < 5; col++)
            {
                worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 1, col, col));
            }

            headerRow.CreateCell(0).SetCellValue("ID");
            headerRow.CreateCell(1).SetCellValue("Username");
            headerRow.CreateCell(2).SetCellValue("Last Login Time");
            headerRow.CreateCell(3).SetCellValue("Status");
            headerRow.CreateCell(4).SetCellValue("Role");

            int sectionCounter = 5;
            int moduleCounter = 5;

            int moduleHeaderIndex = rowIndex;
            IRow moduleHeaderRow = worksheet.CreateRow(moduleHeaderIndex);

            foreach (systemMenuSection section in lst_section)
            {
                List<systemMenuModule> module_by_section = lst_module.Where(m => m.section_id == section.id).OrderBy(m => m.id).ToList();

                if (module_by_section.Count > 1)
                {
                    worksheet.AddMergedRegion(new CellRangeAddress(0, 0, sectionCounter, sectionCounter + module_by_section.Count - 1));
                }
                headerRow.CreateCell(sectionCounter).SetCellValue(section.section_name);
                sectionCounter = sectionCounter + module_by_section.Count;


                foreach (systemMenuModule module in module_by_section)
                {
                    moduleHeaderRow.CreateCell(moduleCounter).SetCellValue(module.module_name);
                    moduleCounter = moduleCounter + 1;

                }
            }


            rowIndex = rowIndex + 1;

            if (lst_system_user != null)
            {
                List<systemAccessRight> lst_access_right = _system_menu_services.GetAllAccessRight();

                foreach (var system_user in lst_system_user)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(system_user.id);
                    dataRow.CreateCell(1).SetCellValue(system_user.username);
                    dataRow.CreateCell(2).SetCellValue(system_user.lastLoginTIme.HasValue ? system_user.lastLoginTIme.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
                    dataRow.CreateCell(3).SetCellValue(system_user.status);
                    dataRow.CreateCell(4).SetCellValue(system_user.role_name);

                     int colCounter = 5;

                    //List<systemAccessRight> lst_access_right = _system_menu_services.GetRoleAccessRight(system_user.role_id);

                    foreach (systemMenuModule module in lst_module)
                    {
                        systemAccessRight access_right = lst_access_right.Where(r => r.module_id == module.id && r.role_id == system_user.role_id).FirstOrDefault();

                        string accessRight = "";

                        if (access_right != null)
                        {
                            if ((access_right.access_type & 1) == 1)
                            {

                                accessRight = "R,";

                            }

                            if ((access_right.access_type & 2) == 2)
                            {

                                accessRight = accessRight + "C,";

                            }

                            if ((access_right.access_type & 4) == 4)
                            {

                                accessRight = accessRight + "U,";

                            }

                            if ((access_right.access_type & 8) == 8)
                            {

                                accessRight = accessRight + "D,";

                            }
                        }

                        dataRow.CreateCell(colCounter).SetCellValue(accessRight);

                        colCounter = colCounter + 1;
                    }

                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        }

    }
}

