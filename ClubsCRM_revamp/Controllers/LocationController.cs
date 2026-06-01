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
    public class LocationController : BaseController
    {

        [CustomAttribte("Read")]
        public ActionResult Index()
        {

            LocationViewModel model = new LocationViewModel();

            if (Session["search_status"] != null)
            {

                model.type = Session["search_type"].ToString();
                model.status = Convert.ToInt16(Session["search_status"]);
                model.lst_location = _location_services.SearchLocation(model.type, model.status);
            }

            return View("Index", model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(LocationViewModel model)
        {

            Session["search_type"] = model.type != null ? model.type : "";
            Session["search_status"] = model.status != 0 ? model.status : 100;

            model.lst_location = _location_services.SearchLocation(model.type, model.status);
            return View("Index", model);

        }


        [CustomAttribte("Create")]
        public ActionResult LocationCreate()
        {
            return View();
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult LocationCreate(location model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";

            if (ModelState.IsValid)
            {

                model.lastModifiedBy = _system_user.id;
                model.lastModifiedTime = DateTime.Now;
                model.is_deleted = 0;
                int location_id = _location_services.locationCreate(model);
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
        public ActionResult LocationUpdate(int id = 0)
        {

            location location = _location_services.GetLocationById(id);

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
        public ActionResult LocationUpdate(location model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "Update failure";

       
            if (ModelState.IsValid)
            {
                model.lastModifiedBy = _system_user.id;
                model.lastModifiedTime = DateTime.Now;
                bool result = _location_services.UpdateLocationById(model);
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
        public ActionResult DeleteLocation(int id)
        {
            location location = _location_services.GetLocationById(id);
            location.is_deleted = 1;
            location.deleted_by = _system_user.id;
            location.deleted_datetime = DateTime.Now;
            bool result = _location_services.LocationDelete(location);
            if (result)
            {
                return Json(new { success = true, responseText = "delete record success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, responseText = "delete record failure" }, JsonRequestBehavior.AllowGet);
            }
        }


        [CustomAttribte("Read")]
        public ActionResult ExportToExcel()
        {
            List<location> lst_location = _location_services.GetAllLocation();

            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);


            headerRow.CreateCell(0).SetCellValue("ID");
            headerRow.CreateCell(1).SetCellValue("Type");
            headerRow.CreateCell(2).SetCellValue("Title (TC)");
            headerRow.CreateCell(3).SetCellValue("Title (EN)");
            headerRow.CreateCell(4).SetCellValue("Address (TC)");
            headerRow.CreateCell(5).SetCellValue("Address (EN)");
            headerRow.CreateCell(6).SetCellValue("Phone");
            headerRow.CreateCell(7).SetCellValue("Email");
            headerRow.CreateCell(8).SetCellValue("Remark");
            headerRow.CreateCell(9).SetCellValue("Google Link (TC)");
            headerRow.CreateCell(10).SetCellValue("Google Link (EN)");

      

            if (lst_location != null)
            {
                foreach (var item in lst_location)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(item.id);
                    dataRow.CreateCell(1).SetCellValue(item.type);
                    dataRow.CreateCell(2).SetCellValue(item.title_tc);
                    dataRow.CreateCell(3).SetCellValue(item.title_eng);
                    dataRow.CreateCell(4).SetCellValue(item.address_tc);
                    dataRow.CreateCell(5).SetCellValue(item.address_eng);
                    dataRow.CreateCell(6).SetCellValue(item.phone);
                    dataRow.CreateCell(7).SetCellValue(item.email);
                    dataRow.CreateCell(8).SetCellValue(item.remark);
                    dataRow.CreateCell(9).SetCellValue(item.google_link_tc);
                    dataRow.CreateCell(10).SetCellValue(item.google_link_eng);
                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "location.xlsx");
        }


    }
}

