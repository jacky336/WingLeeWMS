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
//using static WebApplication.Models.FilesModels;
using Newtonsoft.Json;
using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Utilities;
using System.Configuration;
using NPOI.SS.Util;

namespace WebApplication.Controllers
{
    public class MenuModuleController : Controller
    {
        private systemMenuSevices _system_menu_services = new systemMenuSevices();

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
        public ActionResult Index(int module_id = 100)
        {

            ModuleListViewModel view_model = new ModuleListViewModel();
            List<systemMenuSection> lst_section = _system_menu_services.GetSystemMenuSection();

            view_model.lstSection = lst_section;

            //if (module_id != 100)
            //{

                view_model.module_id = module_id;
                List<systemMenuModule> lst_module = _system_menu_services.SearchModule(module_id);
                List<ModuleViewModel> lst_module_vm = new List<ModuleViewModel>();
                foreach (systemMenuModule item in lst_module)
                {
                    ModuleViewModel model = new ModuleViewModel
                    {
                        module_name = item.module_name,
                        id = item.id,
                        section_name = lst_section.Where(x => x.id == item.section_id).Select(x => x.section_name).FirstOrDefault(),
                        url = item.url,
                        controller_prefix = item.controller_prefix
                    };

                    lst_module_vm.Add(model);
                }
                view_model.lstModule = lst_module_vm;
            //}

            return View("Index", view_model);
        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(ModuleListViewModel input_model)
        {

            ModuleListViewModel view_model = new ModuleListViewModel();
            List<systemMenuSection> lst_section = _system_menu_services.GetSystemMenuSection();

            view_model.lstSection = lst_section;
            view_model.module_id = input_model.module_id;

            List<systemMenuModule> lst_module = _system_menu_services.SearchModule(input_model.module_id) ;

                List<ModuleViewModel> lst_module_vm = new List<ModuleViewModel>();
                foreach (systemMenuModule item in lst_module)
                {
                    ModuleViewModel model = new ModuleViewModel
                    {
                        module_name = item.module_name,
                        id = item.id,
                        section_name = lst_section.Where(x => x.id == item.section_id).Select(x => x.section_name).FirstOrDefault(),
                        url = item.url,
                        controller_prefix = item.controller_prefix
                    };

                    lst_module_vm.Add(model);
                }
                view_model.lstModule = lst_module_vm;

                return View("Index", view_model);
        }


        [CustomAttribte("Create")]
        public ActionResult ModuleCreate()
        {
            ModuleViewModel view_model = new ModuleViewModel();
            view_model.lstSection = _system_menu_services.GetSystemMenuSection();
            view_model.lstAccessType = _system_menu_services.GetSystemAccessType();
            return View(view_model);
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult ModuleCreate(ModuleViewModel module_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            if (ModelState.IsValid)
            {
                systemMenuModule module = new systemMenuModule
                {
                    module_name = module_model.module_name,
                    section_id = module_model.section_id,
                    controller_prefix = module_model.controller_prefix,
                    url = module_model.url,
                    type = module_model.type.Sum(),
                    created_by = user.id,
                    created_datetime = DateTime.Now,
                    is_deleted = 0
                };

                ViewBag.Error = false;
                int id = _system_menu_services.ModuleCreate(module);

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

            module_model.lstSection = _system_menu_services.GetSystemMenuSection();
            module_model.lstAccessType = _system_menu_services.GetSystemAccessType();

            return View(module_model);
        }


        [CustomAttribte("Update")]
        public ActionResult ModuleUpdate(int id = 0)
        {
            systemMenuModule module = _system_menu_services.GetModuleById(id);
            systemUser user = (systemUser)HttpContext.Session["User"];
            if (module != null)
            {
                ModuleViewModel model = new ModuleViewModel
                {
                    module_name = module.module_name,
                    controller_prefix = module.controller_prefix,
                    section_id = module.section_id,
                    url = module.url,
                    type = new int[] { module.type },
                    id = module.id
                };

                model.lstSection = _system_menu_services.GetSystemMenuSection();
                model.lstAccessType = _system_menu_services.GetSystemAccessType();

                return View(model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult ModuleUpdate(ModuleViewModel model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];

            if (ModelState.IsValid)
            {
                ViewBag.Error = false;

                systemMenuModule module = new systemMenuModule
                {
                    module_name = model.module_name,
                    controller_prefix = model.controller_prefix,
                    section_id = model.section_id,
                    url = model.url,
                    type = model.type.Sum(),
                    id = model.id,
                    updated_by = user.id,
                    updated_datetime = DateTime.Now
            };
                model.type = new int[] { module.type };
                systemMenuModule result = _system_menu_services.UpdateModuleById(module);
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

            model.lstSection = _system_menu_services.GetSystemMenuSection();
            model.lstAccessType = _system_menu_services.GetSystemAccessType();
            return View(model);
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult ModuleUpdateDisplayOrder(SwapDisplayOder model)
        {
            systemMenuModule org_record = _system_menu_services.GetModuleById(model.org_id);
            systemMenuModule swap_record = _system_menu_services.GetModuleById(model.swap_id);

            if (org_record != null && swap_record != null)
            {
                int org_sort_order = org_record.display_order;
                org_record.display_order = swap_record.display_order;
                swap_record.display_order = org_sort_order;
                systemMenuModule result1 = _system_menu_services.UpdateModuleById(org_record);
                systemMenuModule result2 = _system_menu_services.UpdateModuleById(swap_record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }


        [CustomAttribte("Delete")]
        [HttpPost]
        public ActionResult ModuleDelete(systemMenuSection model)
        {
            systemMenuModule record = _system_menu_services.GetModuleById(model.id);
            systemUser user = (systemUser)HttpContext.Session["User"];
            if (record != null && record != null)
            {
                record.is_deleted = 1;
                record.deleted_by = user.id;
                record.deleted_datetime = DateTime.Now;
                systemMenuModule result = _system_menu_services.UpdateModuleById(record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }

    }
}

