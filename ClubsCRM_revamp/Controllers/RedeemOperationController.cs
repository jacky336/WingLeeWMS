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
    public class RedeemOperationController : BaseController
    {

        [CustomAttribte("Read")]
        public ActionResult Index()
        {
            return View();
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

        [CustomAttribte("Read")]
        [HttpGet]
        public FileContentResult RedeemCoupon(string sua_id)
        {
            List<RedeemRecordViewModel> lst_coupon = _redeem_services.GetRedeemCouponBySuaId(sua_id);

            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);
            headerRow.CreateCell(0).SetCellValue("Record ID");
            headerRow.CreateCell(1).SetCellValue("Title");
            headerRow.CreateCell(2).SetCellValue("Qty");
            headerRow.CreateCell(3).SetCellValue("Point Used");
            headerRow.CreateCell(4).SetCellValue("Record Date");
            headerRow.CreateCell(5).SetCellValue("Code");
            headerRow.CreateCell(6).SetCellValue("Code Start Date");
            headerRow.CreateCell(7).SetCellValue("Code End Date");

            if (lst_coupon != null)
            {
                foreach (var item in lst_coupon)
                {


                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(item.id);
                    dataRow.CreateCell(1).SetCellValue(item.title_tc);
                    dataRow.CreateCell(2).SetCellValue(item.quantity);
                    dataRow.CreateCell(3).SetCellValue(item.point_used);
                    dataRow.CreateCell(4).SetCellValue(item.record_datetime.ToString("yyyy-MM-dd HH:mm:ss"));
                    dataRow.CreateCell(5).SetCellValue(item.code_type == "coupon_pns_100" ? item.code : item.code_key);
                    dataRow.CreateCell(6).SetCellValue(item.code_start_time.ToString("yyyy-MM-dd HH:mm:ss"));
                    dataRow.CreateCell(7).SetCellValue(item.code_end_time.ToString("yyyy-MM-dd HH:mm:ss"));
                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        }



        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult RejectRedeemRecord(int record_id)
        {
            try
            {
                RedeemRecord redeem_record = _redeem_services.GetRedeemRecordById(record_id);
                if (redeem_record == null)
                {
                    return Json(new { success = false, responseText = "record does not exist" }, JsonRequestBehavior.AllowGet);
                }

                List<php_ecoupon_code> lst_coupon_code = _redeem_services.GetCouponByRedeemId(redeem_record.id);

                foreach (var coupon in lst_coupon_code)
                {
                    _redeem_services.ReleaseCouponCode(coupon.id);
                }

                RedeemRecord reject_record = new RedeemRecord()
                {
                    id = redeem_record.id,
                    status = -1,
                    lastModifiedBy = _system_user.id,
                    lastModifiedTime = DateTime.Now
                };

                bool result = _redeem_services.UpdateRedeemRecord(reject_record);


                if (result)
                {
                    _redeem_services.UpdateOfferStock(redeem_record.redeem_item_id, (redeem_record.quantity * -1));

                    CMSUpdateLog cms_log = new CMSUpdateLog()
                    {
                        username = _system_user.username,
                        operation = "Update :  " + JsonConvert.SerializeObject(reject_record),
                        pid = reject_record.id.ToString(),
                        createTime = DateTime.Now,
                        ip_address = HttpContext.Request.UserHostAddress,
                        type = "redeem"
                    };
                    _log_services.InsertCMSUpdateLog(cms_log);

                    return Json(new { success = true, responseText = "reject record success" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, responseText = "reject record failure" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch(Exception ex)
            {
                return Json(new { success = false, responseText = "reject record failure" }, JsonRequestBehavior.AllowGet);
            }
        }


     


    }
}

