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
    public class RejectReasonController : BaseController
    {

        [CustomAttribte("Read")]
        public ActionResult Index()
        {
            RejectReasonViewModel model = new RejectReasonViewModel();

            if (Session["search_name"] != null)
            {

                model.name = Session["search_name"].ToString();
                model.lst_reason = _reject_reason_services.SearchRejectReason(model.name);
            }
            return View("Index", model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(RejectReasonViewModel model)
        {

            Session["search_name"] = !String.IsNullOrEmpty(model.name) ? model.name : "";
            model.lst_reason = _reject_reason_services.SearchRejectReason(model.name);
            return View("Index", model);

        }


        [CustomAttribte("Create")]
        public ActionResult RejectReasonCreate()
        {
            return View();
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult RejectReasonCreate(RejectReason model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";

            if (ModelState.IsValid)
            {
                model.status = 1;
                model.created_by = _system_user.id;
                model.created_datetime = DateTime.Now;
                model.is_deleted = 0;
                int location_id = _reject_reason_services.RejectReasonCreate(model);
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
        public ActionResult RejectReasonUpdate(int id = 0)
        {

            RejectReason reason = _reject_reason_services.GetRejectReasonById(id);

            if (reason != null)
            {
                return View(reason);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult RejectReasonUpdate(RejectReason model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "Update failure";

       
            if (ModelState.IsValid)
            {
                model.updated_by = _system_user.id;
                model.updated_datetime = DateTime.Now;
                bool result = _reject_reason_services.UpdateRejectReasonById(model);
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
        public ActionResult DeleteRejectReason(int id)
        {
            RejectReason reason = _reject_reason_services.GetRejectReasonById(id);
            reason.is_deleted = 1;
            reason.deleted_by = _system_user.id;
            reason.deleted_datetime = DateTime.Now;
            bool result = _reject_reason_services.RejectReasonDelete(reason);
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

