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
    public class SystemUserRoleController : BaseController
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
        public ActionResult Index()
        {

            SystemUserRoleViewModel model = new SystemUserRoleViewModel();
            List<Role> lst_role = _system_user_services.GetSystemUserRole();
            model.lst_role = lst_role;
            return View("Index", model);

        }


        [CustomAttribte("Create")]
        public ActionResult RoleCreate()
        {
            RoleViewModel vm = new RoleViewModel();
            vm.role_access = GetRoleAccessModule();
            vm.lst_access_type = _system_menu_services.GetSystemAccessType();
            return View(vm);
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult RoleCreate(string role_name, string role_remark, string role_module)
        {

            RoleViewModel vm = new RoleViewModel();

            vm.role_access = GetRoleAccessModule();
            vm.lst_access_type = _system_menu_services.GetSystemAccessType();

            ViewBag.Error = true;
            ViewBag.Message = "";
            Role role_model = new Role();
            if (ModelState.IsValid)
            {

                role_model.name = role_name;
                role_model.remark = role_remark;
                role_model.lastModifiedBy = _system_user.id;
                role_model.lastModifiedTime = DateTime.Now;
                role_model.status = 1;
                role_model.userlevel = 4;

                ViewBag.Error = false;
                int id = _system_user_services.RoleCreate(role_model);

                string[] arr_role_module = role_module.Replace("module_", "").Split(',');
                List<systemAccessRight> lst_access_right = new List<systemAccessRight>();

                foreach (string item in arr_role_module)
                {
                    systemAccessRight access_right = new systemAccessRight();
                    string[] access = item.Split(':');
                    access_right.role_id = id;
                    access_right.module_id = Convert.ToInt32(access[0]);
                    access_right.access_type = Convert.ToInt32(access[1]);
                    lst_access_right.Add(access_right);
                }

                lst_access_right = lst_access_right.GroupBy(a => a.module_id).Select(g => new systemAccessRight { role_id = g.Select(s => s.role_id).FirstOrDefault(), module_id = g.Key, access_type = g.Sum(s => s.access_type) }).ToList();

                bool access_right_result = _system_user_services.AccessRoleCreate(lst_access_right);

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
            return View(vm);
        }



        public List<RoleAccessSection> GetRoleAccessModule()
        {
            List<RoleAccessSection> lst_access_section = new List<RoleAccessSection>();

            List<systemMenuSection> lst_section = _system_menu_services.GetSystemMenuSection();
            foreach (systemMenuSection section in lst_section)
            {
                RoleAccessSection access_section = new RoleAccessSection();
                access_section.section_id = section.id;
                access_section.section_name = section.section_name;

                List<RoleAccessModule> lst_access_module = new List<RoleAccessModule>();
                List<systemMenuModule> lst_module = _system_menu_services.GetSystemMenuModuleBySectionId(section.id);
                foreach (systemMenuModule module in lst_module)
                {
                    RoleAccessModule access_module = new RoleAccessModule();
                    access_module.module_id = module.id;
                    access_module.module_name = module.module_name;
                    access_module.type = module.type;
                    lst_access_module.Add(access_module);

                }
                access_section.module = lst_access_module;

                lst_access_section.Add(access_section);
            }

            return lst_access_section;
        }


        [CustomAttribte("Update")]
        public ActionResult RoleUpdate(int id = 0)
        {
            RoleViewModel vm = new RoleViewModel();
            vm.role = _system_user_services.GetRoleById(id);
            vm.role_access = GetRoleAccessModule();
            vm.lst_access_type = _system_menu_services.GetSystemAccessType();
            vm.access_right = _system_menu_services.GetRoleAccessRight(id);


            if (vm.role != null)
            {
                return View(vm);
            }
            else
            {
                return RedirectToAction("RoleList");
            }
        }

        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult RoleUpdate(int role_id, string role_name, string role_remark, string role_module)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            Role role = new Role();

            if (ModelState.IsValid)
            {
                ViewBag.Error = false;
                role.lastModifiedBy = _system_user.id;
                role.lastModifiedTime = DateTime.Now;
                role.status = 1;
                role.name = role_name;
                role.remark = role_remark;
                role.id = role_id;
                Role result = _system_user_services.UpdateRoleById(role);

                string[] arr_role_module = role_module.Replace("module_", "").Split(',');
                List<systemAccessRight> lst_access_right = new List<systemAccessRight>();

                foreach (string item in arr_role_module)
                {
                    systemAccessRight access_right = new systemAccessRight();
                    string[] access = item.Split(':');
                    access_right.role_id = role_id;
                    access_right.module_id = Convert.ToInt32(access[0]);
                    access_right.access_type = Convert.ToInt32(access[1]);
                    lst_access_right.Add(access_right);
                }

                lst_access_right = lst_access_right.GroupBy(a => a.module_id).Select(g => new systemAccessRight { role_id = g.Select(s => s.role_id).FirstOrDefault(), module_id = g.Key, access_type = g.Sum(s => s.access_type) }).ToList();

                bool access_right_result = _system_user_services.AccessRoleCreate(lst_access_right);

                ViewBag.Message = "Record updated";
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


            RoleViewModel vm = new RoleViewModel();
            vm.role = _system_user_services.GetRoleById(role_id);
            vm.role_access = GetRoleAccessModule();
            vm.lst_access_type = _system_menu_services.GetSystemAccessType();
            vm.access_right = _system_menu_services.GetRoleAccessRight(role_id);
            return View(vm);
        }


        [CustomAttribte("Delete")]
        [HttpPost]
        public ActionResult RoleDelete(Role role)
        {
            Role record = _system_user_services.GetRoleById(role.id);
            if (record != null && record != null)
            {
                record.status = 0;
                record.lastModifiedBy = _system_user.id;
                record.lastModifiedTime = DateTime.Now;
                Role result = _system_user_services.UpdateRoleById(record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }

    }
}

