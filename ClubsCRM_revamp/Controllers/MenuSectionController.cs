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
    public class MenuSectionController : Controller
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
        public ActionResult Index(int nav = 0)
        {
            SectionListViewModel model = new SectionListViewModel();
            List<systemMenuSection> lst_section = _system_menu_services.GetSystemMenuSection();
            model.lstMenuSection = lst_section;
            return View("Index", model);
        }


        [CustomAttribte("Create")]
        public ActionResult SectionCreate()
        {
            return View();
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult SectionCreate(systemMenuSection section_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            if (ModelState.IsValid)
            {

                section_model.created_by = user.id;
                section_model.created_datetime = DateTime.Now;
                section_model.is_deleted = 0;

                ViewBag.Error = false;
                int id = _system_menu_services.SectiobCreate(section_model);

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
            return View();
        }


        [CustomAttribte("Update")]
        public ActionResult SectionUpdate(int id = 0)
        {            
             systemMenuSection section = _system_menu_services.GetSectionById(id);

            if (section != null)
            {
                return View(section);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult SectionUpdate(systemMenuSection section)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];

            if (ModelState.IsValid)
            {
                ViewBag.Error = false;
                section.updated_by = user.id;
                section.updated_datetime = DateTime.Now;

                systemMenuSection result = _system_menu_services.UpdateSectionById(section);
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
            return View(section);
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult SectionUpdateDisplayOrder(SwapDisplayOder model)
        {
            systemMenuSection org_record = _system_menu_services.GetSectionById(model.org_id);
            systemMenuSection swap_record = _system_menu_services.GetSectionById(model.swap_id);

            if (org_record != null && swap_record != null)
            {
                int org_sort_order = org_record.display_order;
                org_record.display_order = swap_record.display_order;
                swap_record.display_order = org_sort_order;
                systemMenuSection result1 = _system_menu_services.UpdateSectionById(org_record);
                systemMenuSection result2 = _system_menu_services.UpdateSectionById(swap_record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }

        [CustomAttribte("Delete")]
        [HttpPost]
        public ActionResult SectionDelete(systemMenuSection model)
        {
            systemMenuSection record = _system_menu_services.GetSectionById(model.id);
            systemUser user = (systemUser)HttpContext.Session["User"];
            if (record != null && record != null)
            {
                record.is_deleted = 1;
                record.deleted_by = user.id;
                record.deleted_datetime = DateTime.Now;
                systemMenuSection result = _system_menu_services.UpdateSectionById(record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }

    }
}

