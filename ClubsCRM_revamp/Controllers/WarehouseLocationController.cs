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
    public class WarehouseLocationController : BaseController
    {

        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {

            ListWarehouseLocationViewModel model = new ListWarehouseLocationViewModel();
            if (Session["search_location_code"] != null && isBack == 1)
            {
                model.location_code = Session["search_location_code"].ToString();
                model.lst_location = _warehouse_location_services.SearchWarehouseLocation(model.location_code);
            }

            return View("Index", model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(ListWarehouseLocationViewModel model)
        {
            Session["search_location_code"] = model.location_code != null? model.location_code : "";
            model.lst_location = _warehouse_location_services.SearchWarehouseLocation(model.location_code);
            return View("Index", model);
        }


        [CustomAttribte("Create")]
        public ActionResult WarehouseLocationCreate()
        {
            return View();
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult WarehouseLocationCreate(WarehouseLocation model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";


            if (ModelState.IsValid)
            {
                model.CreatedBy = _system_user.id;
                model.CreatedDate = DateTime.Now;
                model.isDeleted = 0;
                bool result = _warehouse_location_services.CreateWarehouseLocation(model);
                ViewBag.Error = false;
                ViewBag.Message = "Record created";
                ModelState.Clear();
                return View();
            }
            else
            {
                return View(model);
            }

        }



        [CustomAttribte("Read")]
        public ActionResult WarehouseLocationUpdate(int id = 0)
        {

            WarehouseLocation location = _warehouse_location_services.GetWarehouseLocationById(id);

            if (location != null)
            {
                return View(location);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult WarehouseLocationUpdate(WarehouseLocation model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "Update failure";


            if (ModelState.IsValid)
            {
                model.UpdatedBy = _system_user.id;
                model.UpdatedDate = DateTime.Now;
                bool result = _warehouse_location_services.WarehouseLocationUpdate(model);
                if (result)
                {
                    ViewBag.Error = false;
                    ViewBag.Message = "Record Updated";
                    ModelState.Clear();
                }
            }

            return View(model);
        }



        [HttpPost]
        [CustomAttribte("Delete")]
        public ActionResult WarehouseLocationDelete(int id)
        {
            WarehouseLocation location = _warehouse_location_services.GetWarehouseLocationById(id);
            location.isDeleted = 1;
            location.DeletedBy = _system_user.id;
            location.DeletedDate = DateTime.Now;
            bool result = _warehouse_location_services.WarehouseLocationDelete(location);
            if (result)
            {
                return Json(new { success = true, responseText = "delete record success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, responseText = "delete record failure" }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}

