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
using WebApplication.Models;
using System.Data;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Model.Model.Report;
using ClubsCRM.Utilities;
using System.Configuration;

namespace WebApplication.Controllers
{
    public class ReportController : Controller
    {
        private EventOfferSevices _event_offer_services = new EventOfferSevices();
        private ReportServices _report_services = new ReportServices();
        private PointLogSevices _point_log_service = new PointLogSevices();
        //private DataEncryptionUtil data_encyrption = new DataEncryptionUtil();
        private string enc_key = ConfigurationManager.AppSettings["enc_key"].ToString();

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
        public ActionResult ProductRegistrationReport()
        {
            List<Event> lstEvent = _event_offer_services.GetAllEventList();
            ProductRegistrationReportViewModel model = new ProductRegistrationReportViewModel() { ddlEventList = new List<SelectListItem>() };
            foreach (Event item in lstEvent)
            {
                model.ddlEventList.Add(new SelectListItem() { Text = item.html_tc, Value = item.id.ToString() });
            }

             return View(model);
        }

        //[CustomAttribte("Read")]
        //[HttpGet]
        //public FileContentResult ExportProductRegistrationWithoutOffer(string start_date, string end_date)
        //{
        //    List<rpt_ProductRegistration> data = _report_services.GetProductRegistrationsData(start_date, end_date, 0,0);
        //    IWorkbook workbook = new XSSFWorkbook();
        //    ISheet worksheet = workbook.CreateSheet("Sheet1");

        //    int rowIndex = 0;
        //    IRow headerRow = worksheet.CreateRow(rowIndex++);
        //    headerRow.CreateCell(0).SetCellValue("Product ID");
        //    headerRow.CreateCell(1).SetCellValue("Model Name");
        //    headerRow.CreateCell(2).SetCellValue("Serial Number");
        //    headerRow.CreateCell(3).SetCellValue("Model Code");
        //    headerRow.CreateCell(4).SetCellValue("Purchase Date");
        //    headerRow.CreateCell(5).SetCellValue("Record Date");

        //    if (data != null)
        //    {
        //        foreach (var item in data)
        //        {
        //            IRow dataRow = worksheet.CreateRow(rowIndex++);
        //            dataRow.CreateCell(0).SetCellValue(item.id);
        //            dataRow.CreateCell(1).SetCellValue(item.model_name);
        //            dataRow.CreateCell(2).SetCellValue(item.serial_number);
        //            dataRow.CreateCell(3).SetCellValue(item.model_code);
        //            dataRow.CreateCell(4).SetCellValue(item.purchase_date.ToString("dd/MM/yyyy"));
        //            dataRow.CreateCell(5).SetCellValue(item.record_datetime.ToString("dd/MM/yyyy HH:mm:ss"));                    
        //        }
        //    }

        //    // Prepare the response for downloading the Excel file
        //    MemoryStream stream = new MemoryStream();
        //    workbook.Write(stream);
        //    //stream.Seek(0, SeekOrigin.Begin);

        //    // Return the Excel file as a downloadable attachment
        //    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        //}


        [CustomAttribte("Read")]
        [HttpGet]
        public FileContentResult ExportCouponRecord(string start_date, string end_date, string type)
        {
            start_date = start_date + " 00:00:00";
            end_date = end_date + " 23:59:59";
            List<php_ecoupon_code> data = _report_services.GetCouponRecord(start_date, end_date, type);
            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);
            headerRow.CreateCell(0).SetCellValue("ID");
            headerRow.CreateCell(1).SetCellValue("Code");
            headerRow.CreateCell(2).SetCellValue("Code Start Time");
            headerRow.CreateCell(3).SetCellValue("Code End Time");
            headerRow.CreateCell(4).SetCellValue("Created DateTime");
            headerRow.CreateCell(5).SetCellValue("Redeem ID");
  

            if (data != null)
            {
                foreach (var item in data)
                {

                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(item.id);
                    dataRow.CreateCell(1).SetCellValue(item.code_type == "coupon_pns_100" ? item.code : item.code_key);
                    dataRow.CreateCell(2).SetCellValue(item.code_start_time.ToString("dd/MM/yyyy HH:mm:ss"));
                    dataRow.CreateCell(3).SetCellValue(item.code_end_time.ToString("dd/MM/yyyy HH:mm:ss"));
                    dataRow.CreateCell(4).SetCellValue(item.create_datetime);
                    dataRow.CreateCell(5).SetCellValue(item.event_enroll_id);
                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        }


        [CustomAttribte("Read")]
        [HttpGet]
        public FileContentResult RedeemRecord(string start_date, string end_date)
        {
            start_date = start_date + " 00:00:00";
            end_date = end_date + " 23:59:59";
            List<rpt_RedeemRecord> data = _report_services.GetRedeemRecord(start_date, end_date);
            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);
            headerRow.CreateCell(0).SetCellValue("ID");
            headerRow.CreateCell(1).SetCellValue("Quantity");
            headerRow.CreateCell(2).SetCellValue("Point Used");
            headerRow.CreateCell(3).SetCellValue("Sua ID");
            headerRow.CreateCell(4).SetCellValue("Status");
            headerRow.CreateCell(5).SetCellValue("Item (TC)");
            headerRow.CreateCell(6).SetCellValue("Item (EN)");
            headerRow.CreateCell(7).SetCellValue("Type");
            headerRow.CreateCell(8).SetCellValue("Record Date");
            headerRow.CreateCell(9).SetCellValue("Approve Date");

            if (data != null)
            {
                foreach (var item in data)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(item.id);
                    dataRow.CreateCell(1).SetCellValue(item.quantity);
                    dataRow.CreateCell(2).SetCellValue(item.point_used);
                    dataRow.CreateCell(3).SetCellValue(item.sua_id);
                    dataRow.CreateCell(4).SetCellValue(item.status);
                    dataRow.CreateCell(5).SetCellValue(item.title_tc);
                    dataRow.CreateCell(6).SetCellValue(item.title_en);
                    dataRow.CreateCell(7).SetCellValue(item.code_type);
                    dataRow.CreateCell(8).SetCellValue(item.record_datetime.ToString("dd/MM/yyyy HH:mm:ss"));
                    dataRow.CreateCell(9).SetCellValue(item.approve_datetime == null ? "" : item.approve_datetime.Value.ToString("dd/MM/yyyy HH:mm:ss"));
                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        }


        [CustomAttribte("Read")]
        [HttpGet]
        public FileContentResult PointExpire(string start_date, string end_date)
        {
            start_date = start_date + " 00:00:00";
            end_date = end_date + " 23:59:59";
            List<rpt_oldPointExpire> data = _report_services.GetoldExpirePoint(start_date, end_date);
            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);
            headerRow.CreateCell(0).SetCellValue("Point");
            headerRow.CreateCell(1).SetCellValue("Description");
            headerRow.CreateCell(2).SetCellValue("Related Table");
            headerRow.CreateCell(3).SetCellValue("Record DateTime");
            headerRow.CreateCell(4).SetCellValue("Sua ID");
            headerRow.CreateCell(5).SetCellValue("Point Cycle ID");


            if (data != null)
            {
                foreach (var item in data)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(item.point);
                    dataRow.CreateCell(1).SetCellValue(item.description);
                    dataRow.CreateCell(2).SetCellValue(item.related_table);
                    dataRow.CreateCell(3).SetCellValue(item.record_datetime.ToString("yyyy-MM-dd HH:mm:ss"));
                    dataRow.CreateCell(4).SetCellValue(item.sua_id);
                    dataRow.CreateCell(5).SetCellValue(item.point_cycle_id.HasValue ? item.point_cycle_id.Value.ToString() : "");
                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        }


        [CustomAttribte("Read")]
        [HttpGet]
        public FileContentResult ProductRegistration(string start_date, string end_date)
        {
            start_date = start_date + " 00:00:00";
            end_date = end_date + " 23:59:59";
            List<rpt_ProductRegistration> data = _report_services.GetProductRegistrationsData(start_date, end_date);
            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);
            headerRow.CreateCell(0).SetCellValue("ID");
            headerRow.CreateCell(1).SetCellValue("Sua ID");
            headerRow.CreateCell(2).SetCellValue("Model Name");
            headerRow.CreateCell(3).SetCellValue("Model Code");
            headerRow.CreateCell(4).SetCellValue("Product ID");
            headerRow.CreateCell(5).SetCellValue("Invoice Number");
            headerRow.CreateCell(6).SetCellValue("Purchase Date");
            headerRow.CreateCell(7).SetCellValue("Purchase Price");
            headerRow.CreateCell(8).SetCellValue("Point Gain");
            headerRow.CreateCell(9).SetCellValue("Serial No.");
            headerRow.CreateCell(10).SetCellValue("Channel");
            headerRow.CreateCell(11).SetCellValue("Status");
            headerRow.CreateCell(12).SetCellValue("Record Date");
            headerRow.CreateCell(13).SetCellValue("Approve Date");
            headerRow.CreateCell(14).SetCellValue("Remarks");
            headerRow.CreateCell(15).SetCellValue("From SES");

            if (data != null)
            {
                foreach (var item in data)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(item.id);
                    dataRow.CreateCell(1).SetCellValue(item.sua_id);
                    dataRow.CreateCell(2).SetCellValue(item.model_name);
                    dataRow.CreateCell(3).SetCellValue(item.model_code);
                    dataRow.CreateCell(4).SetCellValue(item.product_id);
                    dataRow.CreateCell(5).SetCellValue(item.invoice_number);
                    dataRow.CreateCell(6).SetCellValue(item.purchase_date.ToString("dd/MM/yyyy"));
                    dataRow.CreateCell(7).SetCellValue(Convert.ToInt32(item.purchase_price));
                    dataRow.CreateCell(8).SetCellValue(item.point_gain);
                    dataRow.CreateCell(9).SetCellValue(item.serial_number);
                    dataRow.CreateCell(10).SetCellValue(item.channel);
                    dataRow.CreateCell(11).SetCellValue(item.status);
                    dataRow.CreateCell(12).SetCellValue(item.record_datetime.ToString("dd/MM/yyyy HH:mm:ss"));
                    dataRow.CreateCell(13).SetCellValue(item.approve_datetime.HasValue ? item.approve_datetime.Value.ToString("dd/MM/yyyy HH:mm:ss") : "");
                    dataRow.CreateCell(14).SetCellValue(item.remarks);
                    dataRow.CreateCell(15).SetCellValue(item.FromSES);
                    //if(item.status == 1 && item.purchase_price > item.point_gain)
                    //{
                    //    List<PointHistory> point_history  = _point_log_service.GetPointCycleByPeriod(item.sua_id,)
                    //}

                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        }



        [CustomAttribte("Read")]
        [HttpGet]
        public ActionResult TestProductRegistration()
        {
            string start_date = "2026-03-01 00:00:00";
            string end_date = "2026-03-24 23:59:59";
            string result = _report_services.TestGetProductRegistrationsData(start_date, end_date);

            return Json(new { success = true, responseText = result }, JsonRequestBehavior.AllowGet);
        }


        [CustomAttribte("Read")]
        [HttpGet]
        public FileContentResult GetDOublePoint2025(string start_date, string end_date)
        {
            start_date = start_date + " 00:00:00";
            end_date = end_date + " 23:59:59";

            List<PointHistory> double_point_gain = _report_services.GetPointHistoryLog("2025-10-01", "2025-12-15").Where(p => p.related_table == "gain_event").ToList();
            List<PointHistory> point_used = _report_services.GetPointHistoryLog(start_date, end_date).Where(p => p.point < 0 && p.related_table != "expire").ToList();
            List<DoublePointReportModel> lst_double_point_used = new List<DoublePointReportModel>();


            foreach (PointHistory item in double_point_gain)
            {
               List<PointHistory> arr_match_record = point_used.Where(p => p.description.Contains(item.id.ToString())).ToList();

                if (arr_match_record != null)
                {
                    foreach (PointHistory match_record in arr_match_record)
                    {
                        string[] arr_point_desc = match_record.description.Split(',');

                        foreach (string point_desc in arr_point_desc)
                        {
                            if (!String.IsNullOrEmpty(point_desc))
                            {
                                string[] point = point_desc.Split(':');

                                if (point.Length == 2)
                                {
                                    if (point[0] == Convert.ToString(item.id))
                                    {
                                        DoublePointReportModel double_point_used = new DoublePointReportModel()
                                        {
                                            redeem_id = match_record.record_id.HasValue ? match_record.record_id.Value : 0,
                                            redeem_date = match_record.record_datetime,
                                            sua_id = match_record.sua_id,
                                            total_point_used = match_record.point,
                                            double_point_id = item.id,
                                            double_point_used = !String.IsNullOrEmpty(point[1]) ? Convert.ToInt32(point[1]) : 0

                                        };

                                        lst_double_point_used.Add(double_point_used);
                                    }
                                }
                            }
                        }
                    }
                }

               //if (match_record != null)
               // {
               //     DoublePointReportModel double_point_used = new DoublePointReportModel()
               //     {
               //         redeem_id = item.id,
               //         redeem_date = item.record_datetime,
               //         sua_id = item.sua_id,
               //         total_point_used = item.point,
               //         double_point_id = match_record.id,

               //     };

               //     lst_double_point_used.Add(double_point_used);
               // }
            }

            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);
            headerRow.CreateCell(0).SetCellValue("Redeem ID");
            headerRow.CreateCell(1).SetCellValue("Total Point Used");
            headerRow.CreateCell(2).SetCellValue("Record Date");
            headerRow.CreateCell(3).SetCellValue("Double Point Record ID");
            headerRow.CreateCell(4).SetCellValue("Double Point Used");

            if (lst_double_point_used != null)
            {
                foreach (var item in lst_double_point_used)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(item.redeem_id);
                    dataRow.CreateCell(1).SetCellValue(item.total_point_used);
                    dataRow.CreateCell(2).SetCellValue(item.redeem_date.ToString("yyyy-MM-dd HH:mm:ss"));
                    dataRow.CreateCell(3).SetCellValue(item.double_point_id);
                    dataRow.CreateCell(4).SetCellValue(item.double_point_used);
                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        }


        //[CustomAttribte("Read")]
        //[HttpGet]
        //public FileContentResult ExportRewardReport(string start_date, string end_date)
        //{
        //    List<rpt_ProductRegistration> data = _report_services.GetProductRegistrationsData(start_date, end_date, 0, 0);
        //    IWorkbook workbook = new XSSFWorkbook();
        //    ISheet worksheet = workbook.CreateSheet("Sheet1");

        //    int rowIndex = 0;
        //    IRow headerRow = worksheet.CreateRow(rowIndex++);
        //    headerRow.CreateCell(0).SetCellValue("Product ID");
        //    headerRow.CreateCell(1).SetCellValue("Model Name");
        //    headerRow.CreateCell(2).SetCellValue("Serial Number");
        //    headerRow.CreateCell(3).SetCellValue("Model Code");
        //    headerRow.CreateCell(4).SetCellValue("Purchase Date");
        //    headerRow.CreateCell(5).SetCellValue("Record Date");

        //    if (data != null)
        //    {
        //        foreach (var item in data)
        //        {
        //            IRow dataRow = worksheet.CreateRow(rowIndex++);
        //            dataRow.CreateCell(0).SetCellValue(item.id);
        //            dataRow.CreateCell(1).SetCellValue(item.model_name);
        //            dataRow.CreateCell(2).SetCellValue(item.serial_number);
        //            dataRow.CreateCell(3).SetCellValue(item.model_code);
        //            dataRow.CreateCell(4).SetCellValue(item.purchase_date.ToString("dd/MM/yyyy"));
        //            dataRow.CreateCell(5).SetCellValue(item.record_datetime.ToString("dd/MM/yyyy HH:mm:ss"));
        //        }
        //    }

        //    // Prepare the response for downloading the Excel file
        //    MemoryStream stream = new MemoryStream();
        //    workbook.Write(stream);
        //    //stream.Seek(0, SeekOrigin.Begin);

        //    // Return the Excel file as a downloadable attachment
        //    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        //}


        [HttpGet]
        [loginAuthorize(Disable = true)]
        public ActionResult ExportDataTest(string start_date, string end_date,int event_id)
        {
            string result = "";
            try
            {
                //start_date = start_date + " 00:00:00";
                //end_date = end_date + " 23:59:59";
                //result = _report_services.GetProductRegistrationsDataTest(start_date, end_date);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, responseText = result + " " + ex.Message }, JsonRequestBehavior.AllowGet);
            }

            // Return the Excel file as a downloadable attachment
            return Json(new { success = false, responseText = result }, JsonRequestBehavior.AllowGet);
        }


        //[CustomAttribte("Read")]
        //[HttpGet]
        //public FileContentResult ExportOfferRegData(int event_id,string start_date, string end_date)
        //{
        //    DataTable data = _report_services.GetOfferRegReportByEventId(event_id, start_date, end_date);
        //    IWorkbook workbook = new XSSFWorkbook();
        //    ISheet full_list_ws = workbook.CreateSheet("Full List");

        //    int rowIndex = 0;
        //    IRow headerRow = full_list_ws.CreateRow(rowIndex++);

        //    for (int i = 0; i < data.Columns.Count; i++)
        //    {
        //        if (i > 0)
        //        {
        //            headerRow.CreateCell(i-1).SetCellValue(data.Columns[i].ColumnName);
        //        }
        //    }

        //    for (int i = 0; i < data.Rows.Count; i++)
        //    {
        //        IRow dataRow = full_list_ws.CreateRow(rowIndex++);
        //        for (int j = 0; j < data.Columns.Count; j++)
        //        {
        //            if (j > 0)
        //            {
        //                if (j == 2 || j == 9)
        //                {
        //                    string str_date = data.Rows[i][j].ToString();
        //                    if (!String.IsNullOrEmpty(str_date))
        //                    {
        //                        DateTime parse_date = DateTime.Parse(data.Rows[i][j].ToString());
        //                        str_date = parse_date.ToString("dd/MM/yyyy HH:mm:ss");
        //                    }
        //                    dataRow.CreateCell(j - 1).SetCellValue(str_date);
        //                }
        //                else
        //                {

        //                    if (data.Columns[j].ColumnName == "name" || data.Columns[j].ColumnName == "email" || data.Columns[j].ColumnName == "phone" || data.Columns[j].ColumnName == "RegistrantSurname" || data.Columns[j].ColumnName == "RegistrantFirstname" || data.Columns[j].ColumnName == "HKID")
        //                    {
        //                        if (data.Rows[i][j] != null)
        //                        {
        //                            data.Rows[i][j] = data_encyrption.Decrypt(data.Rows[i][j].ToString(), enc_key);
        //                        }
        //                    }


        //                    dataRow.CreateCell(j - 1).SetCellValue(data.Rows[i][j].ToString());
        //                }
        //            }

        //        }
        //    }


        //    //Generate Pending worksheet

        //    DataRow[] pending_Rows = data.Select("StatusoftheCase = '0'");

        //    // Create a new DataTable containing only the filtered rows
        //    DataTable pending_dt = data.Clone(); // Create a new DataTable with the same structure
        //    foreach (DataRow row in pending_Rows)
        //    {
        //        pending_dt.ImportRow(row); // Import the filtered rows into the new DataTable
        //    }

        //    ISheet pending_ws = workbook.CreateSheet("Pending");


        //    int rowIndex_pending = 0;

        //    IRow header_pending = pending_ws.CreateRow(rowIndex_pending++);


        //    for (int i = 0; i < pending_dt.Columns.Count; i++)
        //    {
        //        if (i > 0)
        //        {
        //            header_pending.CreateCell(i - 1).SetCellValue(pending_dt.Columns[i].ColumnName);

        //        }
        //    }


        //    for (int i = 0; i < pending_dt.Rows.Count; i++)
        //    {
        //        IRow dataRow = pending_ws.CreateRow(rowIndex_pending++);
        //        for (int j = 0; j < pending_dt.Columns.Count; j++)
        //        {
        //            if (j > 0)
        //            {
        //                if (j == 2 || j == 9)
        //                {
        //                    string str_date = pending_dt.Rows[i][j].ToString();
        //                    if (!String.IsNullOrEmpty(str_date))
        //                    {
        //                        DateTime parse_date = DateTime.Parse(pending_dt.Rows[i][j].ToString());
        //                        str_date = parse_date.ToString("dd/MM/yyyy HH:mm:ss");
        //                    }
        //                    dataRow.CreateCell(j - 1).SetCellValue(str_date);
        //                }
        //                else
        //                {
        //                    if (data.Columns[j].ColumnName == "name" || data.Columns[j].ColumnName == "email" || data.Columns[j].ColumnName == "phone" || data.Columns[j].ColumnName == "RegistrantSurname" || data.Columns[j].ColumnName == "RegistrantFirstname" || data.Columns[j].ColumnName == "HKID")
        //                    {
        //                        if (data.Rows[i][j] != null)
        //                        {
        //                            data.Rows[i][j] = data_encyrption.Decrypt(data.Rows[i][j].ToString(), enc_key);
        //                        }
        //                    }

        //                    dataRow.CreateCell(j - 1).SetCellValue(pending_dt.Rows[i][j].ToString());
        //                }
        //            }
        //        }

        //    }



        //    //Generate Reject Within/Over 14 worksheet

        //    DataRow[] reject_Rows = data.Select("StatusoftheCase = '-1'");

        //    // Create a new DataTable containing only the filtered rows
        //    DataTable reject_dt = data.Clone(); // Create a new DataTable with the same structure
        //    foreach (DataRow row in reject_Rows)
        //    {
        //        reject_dt.ImportRow(row); // Import the filtered rows into the new DataTable
        //    }

        //    ISheet reject_within_14 = workbook.CreateSheet("Reject Within 14");
        //    ISheet reject_over_14 = workbook.CreateSheet("Reject Over 14");

        //    int rowIndex_within_14 = 0;
        //    int rowIndex_over_14 = 0;


        //    IRow header_within_14 = reject_within_14.CreateRow(rowIndex_within_14++);
        //    IRow header_over_14 = reject_over_14.CreateRow(rowIndex_over_14++);



        //    for (int i = 0; i < reject_dt.Columns.Count; i++)
        //    {
        //        if (i > 0)
        //        {
        //            header_within_14.CreateCell(i-1).SetCellValue(reject_dt.Columns[i].ColumnName);
        //            header_over_14.CreateCell(i-1).SetCellValue(reject_dt.Columns[i].ColumnName);
        //        }
        //    }


        //    for (int i = 0; i < reject_dt.Rows.Count; i++)
        //    {
        //        if (!String.IsNullOrEmpty(reject_dt.Rows[i]["ApprovalDate"].ToString()))
        //        {

        //            //string format = "dd/MM/yyyy HH:mm:ss";

        //            //DateTime approve_date = DateTime.ParseExact(reject_dt.Rows[i]["ApprovalDate"].ToString(), format, CultureInfo.InvariantCulture);

        //            DateTime approve_date = DateTime.Parse(reject_dt.Rows[i]["ApprovalDate"].ToString());


        //            TimeSpan difference = DateTime.Today - approve_date;
        //            if (difference.TotalDays <= 14)
        //            {
        //                IRow dataRow = reject_within_14.CreateRow(rowIndex_over_14++);
        //                for (int j = 0; j < reject_dt.Columns.Count; j++)
        //                {
        //                    if (j > 0)
        //                    {
        //                        if (j == 2 || j == 9)
        //                        {
        //                            string str_date = reject_dt.Rows[i][j].ToString();
        //                            if (!String.IsNullOrEmpty(str_date))
        //                            {
        //                                DateTime parse_date = DateTime.Parse(reject_dt.Rows[i][j].ToString());
        //                                str_date = parse_date.ToString("dd/MM/yyyy HH:mm:ss");
        //                            }
        //                            dataRow.CreateCell(j - 1).SetCellValue(str_date);
        //                        }
        //                        else
        //                        {

        //                            if (data.Columns[j].ColumnName == "name" || data.Columns[j].ColumnName == "email" || data.Columns[j].ColumnName == "phone" || data.Columns[j].ColumnName == "RegistrantSurname" || data.Columns[j].ColumnName == "RegistrantFirstname" || data.Columns[j].ColumnName == "HKID")
        //                            {
        //                                if (data.Rows[i][j] != null)
        //                                {
        //                                    data.Rows[i][j] = data_encyrption.Decrypt(data.Rows[i][j].ToString(), enc_key);
        //                                }
        //                            }

        //                            dataRow.CreateCell(j - 1).SetCellValue(reject_dt.Rows[i][j].ToString());
        //                        }
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                IRow dataRow = reject_over_14.CreateRow(rowIndex_within_14++);
        //                for (int j = 0; j < reject_dt.Columns.Count; j++)
        //                {
        //                    if (j > 0)
        //                    {
        //                        if (j == 2 || j == 9)
        //                        {
        //                            string str_date = reject_dt.Rows[i][j].ToString();
        //                            if (!String.IsNullOrEmpty(str_date))
        //                            {
        //                                DateTime parse_date = DateTime.Parse(reject_dt.Rows[i][j].ToString());
        //                                str_date = parse_date.ToString("dd/MM/yyyy HH:mm:ss");
        //                            }
        //                            dataRow.CreateCell(j - 1).SetCellValue(str_date);
        //                        }
        //                        else
        //                        {
        //                            if (data.Columns[j].ColumnName == "name" || data.Columns[j].ColumnName == "email" || data.Columns[j].ColumnName == "phone" || data.Columns[j].ColumnName == "RegistrantSurname" || data.Columns[j].ColumnName == "RegistrantFirstname" || data.Columns[j].ColumnName == "HKID")
        //                            {
        //                                if (data.Rows[i][j] != null)
        //                                {
        //                                    data.Rows[i][j] = data_encyrption.Decrypt(data.Rows[i][j].ToString(), enc_key);
        //                                }
        //                            }

        //                            dataRow.CreateCell(j - 1).SetCellValue(reject_dt.Rows[i][j].ToString());
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }



         


        //    // Prepare the response for downloading the Excel file
        //    MemoryStream stream = new MemoryStream();
        //    workbook.Write(stream);
        //    //stream.Seek(0, SeekOrigin.Begin);
        //    //return new FileStreamResult(new MemoryStream(stream.ToArray()), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        //    //{
        //    //    FileDownloadName = "offer_reg_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx"
        //    //};
        //    // Return the Excel file as a downloadable attachment
        //    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "offer_reg_" + DateTime.Now.ToString("yyyyMMddHHmmss") +".xlsx");
        //}

        //[HttpGet]
        //[CustomAttribte("Read")]
        //public ActionResult ExportClubsPointRecord(string start_date, string end_date)
        //{
        //    List<rpt_ClubsPointProductReg> product_reg_data = _report_services.GetProductRegistrationByApproveDate(start_date, end_date);
        //    List<rpt_PointExpire> point_expire_date = _report_services.G泣P
        //    string date = "";
        //    try
        //    {
        //        IWorkbook workbook = new XSSFWorkbook();
        //        ISheet produ_reg_ws = workbook.CreateSheet("Product Registration");

        //        int rowIndex = 0;
        //        IRow headerRow = produ_reg_ws.CreateRow(rowIndex++);

        //        headerRow.CreateCell(0).SetCellValue("sua_id");
        //        headerRow.CreateCell(1).SetCellValue("model_name");
        //        headerRow.CreateCell(2).SetCellValue("model_code");
        //        headerRow.CreateCell(3).SetCellValue("purchase_date");
        //        headerRow.CreateCell(4).SetCellValue("product_regdate");
        //        headerRow.CreateCell(5).SetCellValue("purchase_price");
        //        headerRow.CreateCell(6).SetCellValue("point_gain");
        //        headerRow.CreateCell(7).SetCellValue("serial_number");
        //        headerRow.CreateCell(8).SetCellValue("title_tc");
        //        headerRow.CreateCell(9).SetCellValue("status");




        //        if (product_reg_data != null)
        //        {
        //            foreach (var item in product_reg_data)
        //            {
        //                IRow dataRow = produ_reg_ws.CreateRow(rowIndex++);
        //                dataRow.CreateCell(0).SetCellValue(item.sua_id);
        //                dataRow.CreateCell(1).SetCellValue(item.model_name);
        //                dataRow.CreateCell(2).SetCellValue(item.model_code);
        //                dataRow.CreateCell(3).SetCellValue(item.purchase_date);
        //                dataRow.CreateCell(4).SetCellValue(item.product_regdate);
        //                dataRow.CreateCell(5).SetCellValue(item.purchase_price);
        //                dataRow.CreateCell(6).SetCellValue(item.point_gain);
        //                dataRow.CreateCell(7).SetCellValue(item.serial_number);
        //                dataRow.CreateCell(8).SetCellValue(item.title_tc);
        //                dataRow.CreateCell(9).SetCellValue(item.status);
        //            }
        //        }



        //        ISheet point_expire_ws = workbook.CreateSheet("Point Expire");


        //        rowIndex = 0;
        //        IRow PointExpireheaderRow = produ_reg_ws.CreateRow(rowIndex++);

        //        PointExpireheaderRow.CreateCell(0).SetCellValue("sua_id");
        //        PointExpireheaderRow.CreateCell(1).SetCellValue("model_name");
        //        PointExpireheaderRow.CreateCell(2).SetCellValue("model_code");
        //        PointExpireheaderRow.CreateCell(3).SetCellValue("purchase_date");
        //        PointExpireheaderRow.CreateCell(4).SetCellValue("product_regdate");
        //        PointExpireheaderRow.CreateCell(5).SetCellValue("purchase_price");
        //        PointExpireheaderRow.CreateCell(6).SetCellValue("point_gain");
        //        PointExpireheaderRow.CreateCell(7).SetCellValue("serial_number");
        //        PointExpireheaderRow.CreateCell(8).SetCellValue("title_tc");
        //        PointExpireheaderRow.CreateCell(9).SetCellValue("status");




        //        if (data1 != null)
        //        {
        //            foreach (var item in data1)
        //            {
        //                IRow dataRow = produ_reg_ws.CreateRow(rowIndex++);
        //                dataRow.CreateCell(0).SetCellValue(item.sua_id);
        //                dataRow.CreateCell(1).SetCellValue(item.model_name);
        //                dataRow.CreateCell(2).SetCellValue(item.model_code);
        //                dataRow.CreateCell(3).SetCellValue(item.purchase_date);
        //                dataRow.CreateCell(4).SetCellValue(item.product_regdate);
        //                dataRow.CreateCell(5).SetCellValue(item.purchase_price);
        //                dataRow.CreateCell(6).SetCellValue(item.point_gain);
        //                dataRow.CreateCell(7).SetCellValue(item.serial_number);
        //                dataRow.CreateCell(8).SetCellValue(item.title_tc);
        //                dataRow.CreateCell(9).SetCellValue(item.status);
        //            }
        //        }

        //        ISheet reject_within_14 = workbook.CreateSheet("Reject Within 14");
        //        ISheet reject_over_14 = workbook.CreateSheet("Reject Over 14");

        //        int rowIndex_within_14 = 0;
        //        int rowIndex_over_14 = 0;


        //        IRow header_within_14 = reject_within_14.CreateRow(rowIndex_within_14++);
        //        IRow header_over_14 = reject_over_14.CreateRow(rowIndex_over_14++);



        //        for (int i = 0; i < reject_dt.Columns.Count; i++)
        //        {
        //            if (i > 0)
        //            {
        //                header_within_14.CreateCell(i - 1).SetCellValue(reject_dt.Columns[i].ColumnName);
        //                header_over_14.CreateCell(i - 1).SetCellValue(reject_dt.Columns[i].ColumnName);
        //            }
        //        }


        //        for (int i = 0; i < reject_dt.Rows.Count; i++)
        //        {
        //            if (!String.IsNullOrEmpty(reject_dt.Rows[i]["ApprovalDate"].ToString()))
        //            {

        //                //string format = "dd/MM/yyyy HH:mm:ss";

        //                //DateTime approve_date = DateTime.ParseExact(reject_dt.Rows[i]["ApprovalDate"].ToString(), format, CultureInfo.InvariantCulture);

        //                DateTime approve_date = DateTime.Parse(reject_dt.Rows[i]["ApprovalDate"].ToString());


        //                TimeSpan difference = DateTime.Today - approve_date;
        //                if (difference.TotalDays <= 14)
        //                {
        //                    IRow dataRow = reject_within_14.CreateRow(rowIndex_over_14++);
        //                    for (int j = 0; j < reject_dt.Columns.Count; j++)
        //                    {
        //                        if (j > 0)
        //                        {
        //                            //if (j == 2 || j == 9)
        //                            //{
        //                            //    DateTime parse_date = DateTime.Parse(reject_dt.Rows[i][j].ToString());
        //                            //    dataRow.CreateCell(j - 1).SetCellValue(parse_date.ToString("dd/MM/yyyy HH:mm:ss"));
        //                            //}
        //                            //else
        //                            //{
        //                            dataRow.CreateCell(j - 1).SetCellValue(reject_dt.Rows[i][j].ToString());
        //                            //}
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    IRow dataRow = reject_over_14.CreateRow(rowIndex_within_14++);
        //                    for (int j = 0; j < reject_dt.Columns.Count; j++)
        //                    {
        //                        if (j > 0)
        //                        {
        //                            //if (j == 2 || j == 9)
        //                            //{
        //                            //    DateTime parse_date = DateTime.Parse(reject_dt.Rows[i][j].ToString());
        //                            //    dataRow.CreateCell(j - 1).SetCellValue(parse_date.ToString("dd/MM/yyyy HH:mm:ss"));
        //                            //}
        //                            //else
        //                            //{
        //                            dataRow.CreateCell(j - 1).SetCellValue(reject_dt.Rows[i][j].ToString());
        //                            //}
        //                        }
        //                    }
        //                }
        //            }
        //        }






        //        // Prepare the response for downloading the Excel file
        //        MemoryStream stream = new MemoryStream();
        //        workbook.Write(stream);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, responseText = date + " " + ex.Message }, JsonRequestBehavior.AllowGet);
        //    }

        //    // Return the Excel file as a downloadable attachment
        //    return Json(new { success = false, responseText = "OK" }, JsonRequestBehavior.AllowGet);
        //}

    }
}

