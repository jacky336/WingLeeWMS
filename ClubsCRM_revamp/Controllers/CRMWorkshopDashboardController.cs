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
    public class CRMWorkshopDashboardController : BaseController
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
            List<CRMWorkshopViewModel> lstWorkshop = _crmworkshop_services.SearchWorkshop("", "", "100", "100");
            CRMWorkshopDashboardViewModel view_model = new CRMWorkshopDashboardViewModel() { ddlWorkshop = new List<SelectListItem>() };
            view_model.ddlWorkshop.Add(new SelectListItem() { Text = " --- Please select workshop --- ", Value = "-1" });
            foreach (CRMWorkshopViewModel item in lstWorkshop)
            {
                view_model.ddlWorkshop.Add(new SelectListItem() { Text = item.title + " (" + item.campaign_code + ")" , Value = item.id.ToString() });
            }
            return View(view_model);
        }


        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult GetCRMWorkshopFullfillment(int id, bool load_session = false,string workshop_date = "*", string workshop_location = "*" )
        {
            try
            {
                List<rpt_CRMWorkshop_fullfillment> model = new List<rpt_CRMWorkshop_fullfillment>();

                if (load_session == false)
                {
                    model = _crmworkshop_services.GetWorkshopfullfillment(id, workshop_date, workshop_location);
                    Session["crm_dashboard_model"] = model;
                }
                else
                {
                    model = (List<rpt_CRMWorkshop_fullfillment>)Session["crm_dashboard_model"];
                }

                List<rpt_CRMWorkshop_fullfillment> fullfillment_model = model.OrderByDescending(x => x.registed).ToList();


                List<object> fullfillment = new List<object>();

                string[] fullfillment_stacked = { "Seat Remain", "Registered" };
                List<object[]> fullfillment_data = new List<object[]>();

                for (int i = 0; i < fullfillment_stacked.Length; i++)
                {
                    List<object> innerItem = new List<object>();

                    foreach (rpt_CRMWorkshop_fullfillment record in fullfillment_model)
                    {
                        decimal value = 0;
                        if (i == 0)
                        {
                            //value = Math.Round((((decimal)record.quota - (decimal)record.registed) / (decimal)record.quota) * 100, 2);
                            value = record.quota - record.registed - record.attended;
                            if(value <= 0)
                            {
                                value = 0;
                            }
                        }
                        else if (i == 1)
                        {
                            //value = Math.Round(((decimal)record.registed / (decimal)record.quota) * 100, 2)
                            value = record.registed + record.attended;
                        }
                        innerItem.Add(new object[] { record.date + " " + record.title_tc + " " + record.timeslot, value });
                    }
                    fullfillment_data.Add(innerItem.ToArray());
                }

                for (int i = 0; i < fullfillment_stacked.Length; i++)
                {
                    fullfillment.Add(new
                    {
                        name = fullfillment_stacked[i],
                        data = fullfillment_data[i]
                    });
                }




                List<rpt_CRMWorkshop_fullfillment> participation_model = model.OrderByDescending(x => x.attended).ToList();


                List<object> participation = new List<object>();

                string[] participation_stacked = { "Register", "Attended", "Walk In" };
                List<object[]> participation_data = new List<object[]>();

                for (int i = 0; i < participation_stacked.Length; i++)
                {
                    List<object> innerItem = new List<object>();
                    //for (int j = 1; j <= 3; j++)
                    //{
                    //    innerItem.Add(new object[] { "session_" + j.ToString(), j * (i + 1) });
                    //}
                    foreach(rpt_CRMWorkshop_fullfillment record in participation_model)
                    {
                        int value = 0;
                        if(i == 0)
                        {
                            value = record.registed + record.attended;
                        }
                        else if (i == 1)
                        {
                            value = record.attended;
                        }
                        else if (i == 2)
                        {
                            value = record.walk_in;
                        }
                        innerItem.Add(new object[] {record.date + " " + record.title_tc + " " + record.timeslot, value});
                    }
                    participation_data.Add(innerItem.ToArray());
                }

                for (int i = 0; i < participation_stacked.Length; i++)
                {
                    participation.Add(new
                    {
                        name = participation_stacked[i],
                        data = participation_data[i]
                    });
                }


                List<object> dataList = new List<object>();
                dataList.Add(fullfillment);
                dataList.Add(participation);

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

