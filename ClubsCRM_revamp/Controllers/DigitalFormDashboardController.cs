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
    public class DigitalFormDashboardController : BaseController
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
            new SelectListItem { Text = "Member", Value = "3" },
        };


        [CustomAttribte("Read")]
        public ActionResult Index()
        {
            List<DigitalFormCampaign> lstCampaign = _digital_form_services.GetAllDigitalFormCampaignList();
            DigitalFormDashboardViewModel view_model = new DigitalFormDashboardViewModel() { ddlCampaign = new List<SelectListItem>() };
            view_model.ddlCampaign.Add(new SelectListItem() { Text = " --- Please select workshop --- ", Value = "0" });
            foreach (DigitalFormCampaign item in lstCampaign)
            {
                view_model.ddlCampaign.Add(new SelectListItem() { Text = item.campaign_name_tc + " (" + item.campaign_code + ")" , Value = item.id.ToString() });
            }
            return View(view_model);
        }


        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult GetDigitalFormData(int campaign_id, string start_date, string end_date, bool load_session = false)
        {
            try
            {
                List<DigitalFormCustomer> model = new List<DigitalFormCustomer>();

                DateTime? dt_start_date = !String.IsNullOrEmpty(start_date) ? DateTime.ParseExact(start_date + " 00:00:00", "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) : new DateTime(1900, 1, 1);
                DateTime? dt_end_date = !String.IsNullOrEmpty(end_date) ? DateTime.ParseExact(end_date + " 23:59:59", "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) : new DateTime(2050, 12, 31);

                if (load_session == false)
                {
                    model = _digital_form_services.GetDigitalFormDashboard(campaign_id, dt_start_date, dt_end_date);
                    Session["crm_dashboard_model"] = model;
                }
                else
                {
                    model = (List<DigitalFormCustomer>)Session["crm_dashboard_model"];
                }

                //opt in data
                List<object> opt_in = new List<object>();
                opt_in.Add(new
                {
                    name = "Opt In",
                    y = model.Where(m => m.newsletter == 1).Count()
                });

                opt_in.Add(new
                {
                    name = "Opt Out",
                    y = model.Where(m => m.newsletter == 0).Count()
                });


                //join member data
                List<object> join_member = new List<object>();
                join_member.Add(new
                {
                    name = "Join Member",
                    y = model.Where(m => m.sua_id != null && m.sua_id != "").Count()
                });

                join_member.Add(new
                {
                    name = "Guest",
                    y = model.Where(m => m.sua_id == null || m.sua_id == "").Count()
                });


                //interest product
                List<object> interest_product = new List<object>();

                Dictionary<string, string> product_keypair = new Dictionary<string, string>();
                product_keypair.Add("大屏幕型摺疊手機", "fold");
                product_keypair.Add("輕巧型摺疊手機", "flip");
                product_keypair.Add("直式手機", "barphone");
                product_keypair.Add("智能手錶", "smartwatch");
                product_keypair.Add("無線耳機", "earbuds");
                product_keypair.Add("平板電腦", "tablet");
                product_keypair.Add("筆記型電腦", "laptop");
                product_keypair.Add("智能指環", "ring");
                product_keypair.Add("電視", "tv");
                product_keypair.Add("AI 智能家電", "appliance");
                foreach (KeyValuePair<string, string> kvp in product_keypair)
                {
                        interest_product.Add(new
                        {
                            name = kvp.Key,
                            y = model.Where(m => m.interest_product != null && m.interest_product.Contains(kvp.Value)).Count()
                        });
                }


                List<object> telecom = new List<object>();

                Dictionary<string, string> telecom_keypair = new Dictionary<string, string>();
                telecom_keypair.Add("3HK 或 SUPREME", "threehk");
                telecom_keypair.Add("中國移動", "cmhk");
                telecom_keypair.Add("中國聯通", "chinaunicom");
                telecom_keypair.Add("csl", "csl");
                telecom_keypair.Add("1O1O (HKT)", "hkt");
                telecom_keypair.Add("數碼通", "smartone");
                telecom_keypair.Add("電訊數碼", "summobile");
                telecom_keypair.Add("澳門電訊或中國電信", "ctm");

                foreach (KeyValuePair<string, string> kvp in telecom_keypair)
                {
                    telecom.Add(new
                    {
                        name = kvp.Key,
                        y = model.Where(m => m.telecom != null && m.telecom.Contains(kvp.Value)).Count()
                    });
                }




                //join member data
                List<object> country_code = new List<object>();

                int hk_phone = 0;
                int macau_phone = 0;
                int china_phone = 0;

                foreach (DigitalFormCustomer customer in model)
                {
                    string phoneNumber = Enc.Decrypt(customer.phone, enc_key);

                    if(phoneNumber.StartsWith("852"))
                    {
                        hk_phone++;
                    }

                    if(phoneNumber.StartsWith("853"))
                    {
                        macau_phone++;
                    }

                    if (phoneNumber.StartsWith("86"))
                    {
                        china_phone++;
                    }
                }

                country_code.Add(new
                {
                    name = "Hong Kong",
                    y = hk_phone
                });

                country_code.Add(new
                {
                    name = "Macau",
                    y = macau_phone
                });

                country_code.Add(new
                {
                    name = "China",
                    y = china_phone
                });


                List<object> dataList = new List<object>();
                dataList.Add(opt_in);
                dataList.Add(join_member);
                dataList.Add(interest_product);
                dataList.Add(telecom);
                dataList.Add(country_code);

                return Json(new { success = true, responseText = false, data = dataList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }


        //[HttpPost]
        [CustomAttribte("Read")]
        public ActionResult ExportDashBoardToExcel(int id, string workshop_date = "*", string workshop_location = "*", string reg_status = "*")
        {


            try
            {
                List<rpt_CRMWorkshop_fullfillment> model = new List<rpt_CRMWorkshop_fullfillment>();
                model = _crmworkshop_services.GetWorkshopfullfillment(id, workshop_date, workshop_location);


                IWorkbook workbook = new XSSFWorkbook();
                ISheet sheet = workbook.CreateSheet("Sheet1");

                //------------ Header ------------
                List<rpt_CRMWorkshop_fullfillment> distinctDateAndTimeslot = model.GroupBy(p => new { p.date, p.timeslot }).Select(g => g.First()).ToList();

                sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, distinctDateAndTimeslot.Count));




                ICellStyle cellStyle = workbook.CreateCellStyle();
                IFont font = workbook.CreateFont();
                font.Color = IndexedColors.White.Index;
                font.IsBold = true;
                cellStyle.SetFont(font);
                cellStyle.FillForegroundColor = IndexedColors.Orange.Index;
                cellStyle.FillPattern = FillPattern.SolidForeground;
                cellStyle.Alignment = HorizontalAlignment.Center;
                cellStyle.VerticalAlignment = VerticalAlignment.Center;




                CRMWorkshop workshop = _crmworkshop_services.GetCRMWorkshopById(id);

                // Get the cell at (0, 0)
                IRow row = sheet.CreateRow(0);
                ICell cell = row.CreateCell(0);
                cell.SetCellValue(workshop.title_tc);
                cell.CellStyle = cellStyle;


                List<rpt_CRMWorkshop_fullfillment> distinctDate = model.GroupBy(p => p.date).Select(g => g.First()).ToList();


                //------------  Date ------------

                cellStyle = workbook.CreateCellStyle();
                font = workbook.CreateFont();
                font.IsBold = true;
                cellStyle.SetFont(font);


                IRow dataRow = sheet.CreateRow(1);
                cell = dataRow.CreateCell(0);
                cell.SetCellValue("Actual Number (will 1.3x for invitation)");
                cell.CellStyle = cellStyle;

                int merge_count = 1;

                foreach (rpt_CRMWorkshop_fullfillment item in distinctDate)
                {

                    cellStyle = workbook.CreateCellStyle();
                    font = workbook.CreateFont();
                    font.IsBold = true;
                    cellStyle.SetFont(font);
                    cellStyle.FillForegroundColor = IndexedColors.Grey25Percent.Index;
                    cellStyle.FillPattern = FillPattern.SolidForeground;
                    cellStyle.Alignment = HorizontalAlignment.Center;
                    cellStyle.VerticalAlignment = VerticalAlignment.Center;


                    List<rpt_CRMWorkshop_fullfillment> session_by_date = model.Where(x => x.date == item.date).GroupBy(p => p.timeslot).Select(g => g.First()).ToList();
                    if (session_by_date.Count > 1)
                    {
                        sheet.AddMergedRegion(new CellRangeAddress(1, 1, merge_count, merge_count + session_by_date.Count - 1));
                    }
                    cell = dataRow.CreateCell(merge_count);

                    DateTime date = DateTime.ParseExact(item.date, "yyyy-MM-dd", null);
                    string formattedDate = date.ToString("dd MMM (ddd)");

                    cell.SetCellValue(formattedDate);
                    cell.CellStyle = cellStyle;
                    merge_count = merge_count + session_by_date.Count;

                }

                //------------ Session ------------

                dataRow = sheet.CreateRow(2);
                int CellCounter = 1;

                cellStyle = workbook.CreateCellStyle();
                font = workbook.CreateFont();
                font.IsBold = true;
                cellStyle.SetFont(font);




                foreach (rpt_CRMWorkshop_fullfillment item in distinctDate)
                {
                    int SessionCounter = 1;
                    List<rpt_CRMWorkshop_fullfillment> session_by_date = model.Where(x => x.date == item.date).GroupBy(p => p.timeslot).Select(g => g.First()).ToList();


                    foreach (rpt_CRMWorkshop_fullfillment session in session_by_date)
                    {
                        cell = dataRow.CreateCell(CellCounter);
                        cell.SetCellValue("Session" + SessionCounter);
                        cell.CellStyle = cellStyle;
                        SessionCounter++;
                        CellCounter++;
                    }
                }


                //------------ Timeslot ------------

                dataRow = sheet.CreateRow(3);
                CellCounter = 1;
                foreach (rpt_CRMWorkshop_fullfillment item in distinctDate)
                {
                    List<rpt_CRMWorkshop_fullfillment> session_by_date = model.Where(x => x.date == item.date).GroupBy(p => p.timeslot).Select(g => g.First()).ToList();

                    foreach (rpt_CRMWorkshop_fullfillment session in session_by_date)
                    {
                        cell = dataRow.CreateCell(CellCounter);
                        cell.SetCellValue(session.timeslot);
                        cell.CellStyle = cellStyle;
                        CellCounter++;
                    }
                }


                //------------ Data ------------



                List<rpt_CRMWorkshop_fullfillment> distinctLocation = model.GroupBy(p => new { p.location_id }).Select(g => g.First()).ToList();

                int RowCounter = 4;
                foreach (rpt_CRMWorkshop_fullfillment record_by_location in distinctLocation)
                {
                    cellStyle = workbook.CreateCellStyle();
                    cellStyle.FillForegroundColor = IndexedColors.LightGreen.Index;
                    cellStyle.FillPattern = FillPattern.SolidForeground;
                    dataRow = sheet.CreateRow(RowCounter);
                    CellCounter = 0;
                    cell = dataRow.CreateCell(CellCounter);
                    cell.SetCellValue(record_by_location.title_tc);
                    cell.CellStyle = cellStyle;
                    CellCounter = 1;
                    foreach (rpt_CRMWorkshop_fullfillment item in distinctDate)
                    {
                        List<rpt_CRMWorkshop_fullfillment> session_by_date = model.Where(x => x.date == item.date).GroupBy(p => p.timeslot).Select(g => g.First()).ToList();

                        foreach (rpt_CRMWorkshop_fullfillment session in session_by_date)
                        {
                            rpt_CRMWorkshop_fullfillment record_by_timeslot = model.Where(x => x.location_id == record_by_location.location_id && x.timeslot == session.timeslot && x.date == item.date).FirstOrDefault();
                            cell = dataRow.CreateCell(CellCounter);
                            if (record_by_timeslot == null)
                            {
                                cellStyle = workbook.CreateCellStyle();
                                cellStyle.FillForegroundColor = IndexedColors.Grey40Percent.Index;
                                cellStyle.FillPattern = FillPattern.SolidForeground;
                                cell.SetCellValue(0);
                                cell.CellStyle = cellStyle;
                            }
                            else
                            {
                                int total_count = record_by_timeslot.attended + record_by_timeslot.walk_in + record_by_timeslot.cancelled + record_by_timeslot.attended + record_by_timeslot.waiting_list + record_by_timeslot.registed;
                                if (reg_status == "0")
                                {
                                    total_count = record_by_timeslot.registed;
                                }
                                else if(reg_status == "1")
                                {
                                    total_count = record_by_timeslot.attended;
                                }
                                else if (reg_status == "2")
                                {
                                    total_count = record_by_timeslot.walk_in;
                                }
                                else if (reg_status == "10")
                                {
                                    total_count = record_by_timeslot.waiting_list;
                                }
                                else if (reg_status == "-1")
                                {
                                    total_count = record_by_timeslot.cancelled;
                                }

                                cellStyle = workbook.CreateCellStyle();
                                cellStyle.FillForegroundColor = IndexedColors.LightGreen.Index;
                                cellStyle.FillPattern = FillPattern.SolidForeground;
                                cell.SetCellValue(total_count);
                                cell.CellStyle = cellStyle;
                            }
                            CellCounter++;
                        }
                    }

                    RowCounter++;
                }


                //------------ SubTotal ------------

                cellStyle = workbook.CreateCellStyle();
                font = workbook.CreateFont();
                font.IsBold = true;
                cellStyle.SetFont(font);

                dataRow = sheet.CreateRow(RowCounter);
                cell = dataRow.CreateCell(0);
                cell.SetCellValue("Sub Total");
                cell.CellStyle = cellStyle;
                merge_count = 1;
                //foreach (rpt_CRMWorkshop_fullfillment record_by_location in distinctLocation)
                //{

                foreach (rpt_CRMWorkshop_fullfillment item in distinctDate)
                {
                    //int SubTotal = 0;
                    List<rpt_CRMWorkshop_fullfillment> session_by_date = model.Where(x => x.date == item.date).GroupBy(p => p.timeslot).Select(g => g.First()).ToList();
                    //int SubTotal = model.Where(x => x.date == item.date).Sum(x => x.walk_in + x.attended);

                    int SubTotal = model.Where(x => x.date == item.date).Sum(x => x.registed + x.attended + x.walk_in  + x.waiting_list + x.cancelled);
                    if (reg_status == "0")
                    {
                        SubTotal = model.Where(x => x.date == item.date).Sum(x => x.registed);
                    }
                    else if (reg_status == "1")
                    {
                        SubTotal = model.Where(x => x.date == item.date).Sum(x => x.attended);
                    }
                    else if (reg_status == "2")
                    {
                        SubTotal = model.Where(x => x.date == item.date).Sum(x => x.walk_in);
                    }
                    else if (reg_status == "10")
                    {
                        SubTotal = model.Where(x => x.date == item.date).Sum(x => x.waiting_list);
                    }
                    else if (reg_status == "-1")
                    {
                        SubTotal = model.Where(x => x.date == item.date).Sum(x => x.cancelled);
                    }

                    if (session_by_date.Count > 1)
                    {
                        sheet.AddMergedRegion(new CellRangeAddress(RowCounter, RowCounter, merge_count, merge_count + session_by_date.Count - 1));
                    }

                    cell = dataRow.CreateCell(merge_count);
                    cell.SetCellValue(SubTotal);
                    cell.CellStyle = cellStyle;
                    merge_count = merge_count + session_by_date.Count;
                    // }
                }

                int columnCount2 = sheet.GetRow(3).LastCellNum;
                for (int i = 0; i < columnCount2; i++)
                {
                    sheet.AutoSizeColumn(i);
                }

                // Prepare the response for downloading the Excel file
                //MemoryStream stream = new MemoryStream();
                //workbook.Write(stream);
                //stream.Seek(0, SeekOrigin.Begin);

                // Return the Excel file as a downloadable attachment
                //return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "data.xlsx");
                //return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xls");

                using (var ms = new MemoryStream())
                {
                    workbook.Write(ms);
                    return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "data.xlsx");
                }
            }
            catch(Exception ex)
            {
                return Json(new { success = false, responseText = "export failure" }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}

