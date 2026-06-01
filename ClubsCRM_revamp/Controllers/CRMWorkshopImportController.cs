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
    public class CRMWorkshopImportController : BaseController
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
            CRMWorkshopImportViewModel view_model = new CRMWorkshopImportViewModel() { ddlWorkshop = new List<SelectListItem>() };
            foreach (CRMWorkshopViewModel item in lstWorkshop)
            {
                view_model.ddlWorkshop.Add(new SelectListItem() { Text = item.title, Value = item.id.ToString() });
            }
            return View(view_model);
        }


        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(HttpPostedFileBase excelFile)
        {
            systemUser user = (systemUser)HttpContext.Session["User"];
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgWithFileName";
            //string upload_image_api = _upload_image_api + "/UploadImgWithFileName";
            //string upload_image_api = "https://hkclubs.local.opentide.com.cn/offer_reg_api/api/Base/UploadImgWithFileName";

            try
            {
                ViewBag.Error = true;
                if (excelFile != null && excelFile.ContentLength > 0)
                {
                    // Verify that the file is an Excel file (optional)
                    if (excelFile.FileName.EndsWith(".xls") || excelFile.FileName.EndsWith(".xlsx") || excelFile.FileName.EndsWith(".csv"))
                    {
                        // Read the Excel file
                        using (var stream = excelFile.InputStream)
                        {
                            IWorkbook workbook;
                            if (excelFile.FileName.EndsWith(".xls"))
                            {
                                workbook = new HSSFWorkbook(stream); // For Excel 97-2003 format (.xls)
                            }
                            else
                            {
                                workbook = new XSSFWorkbook(stream); // For Excel 2007 and above format (.xlsx)
                            }

                            // Access the worksheet
                            ISheet worksheet = workbook.GetSheetAt(0); // Assuming the first worksheet

                            IRow excelRow = worksheet.GetRow(1);

                            //add workshop
                            CRMWorkshop workshop = new CRMWorkshop();

                            workshop.campaign_code = excelRow.GetCell(0) != null ? excelRow.GetCell(0).ToString() : "";
                            workshop.title_tc = excelRow.GetCell(1) != null ? excelRow.GetCell(1).ToString() : "";
                            workshop.title_eng = excelRow.GetCell(2) != null ? excelRow.GetCell(2).ToString() : "";
                            workshop.html_tc = excelRow.GetCell(3) != null ? excelRow.GetCell(3).ToString() : "";
                            workshop.html_eng = excelRow.GetCell(4) != null ? excelRow.GetCell(4).ToString() : "";
                            workshop.tutor_name = excelRow.GetCell(5) != null ? excelRow.GetCell(5).ToString() : "";
                            workshop.remark = excelRow.GetCell(6) != null ? excelRow.GetCell(6).ToString() : "";
                            workshop.status = Convert.ToInt16(excelRow.GetCell(7).ToString());
                            workshop.waiting_list = Convert.ToInt16(excelRow.GetCell(8).ToString());
                            workshop.publish_type = excelRow.GetCell(9) != null ? excelRow.GetCell(9).ToString() : "";
                            workshop.is_landing = 0;

                            string format = "yyyy-MM-dd HH:mm:ss";
                            //string hello = excelRow.GetCell(10).DateCellValue.ToString("yyyy-MM-dd HH:mm:ss");
                            if (excelRow.GetCell(10) != null)
                            {
                                string hello = excelRow.GetCell(10).ToString();
                                workshop.close_datetime = DateTime.ParseExact(excelRow.GetCell(10).DateCellValue.ToString("yyyy-MM-dd HH:mm:ss"), format, CultureInfo.InvariantCulture);
                            }

                            workshop.lastModifiedTime = DateTime.Now;
                            workshop.lastModifiedBy = user.id;
                            int workshop_id = _crmworkshop_services.AddCRMWorkshop(workshop);

                            //add workshop detail
                            for (int row = 4; row <= worksheet.LastRowNum; row++)
                            {
                                excelRow = worksheet.GetRow(row);
                                if (excelRow != null || workshop_id > 0)
                                {
                                    CRMWorkshopDetail workshop_detail = new CRMWorkshopDetail();
                                    format = "yyyy-MM-dd";

                                    if (!String.IsNullOrEmpty(excelRow.GetCell(0).ToString()))
                                    {
                                        DateTime workshop_date = DateTime.ParseExact(excelRow.GetCell(0).DateCellValue.ToString("yyyy-MM-dd"), format, CultureInfo.InvariantCulture);
                                        workshop_detail.workshop_id = workshop_id;
                                        workshop_detail.date = workshop_date;
                                        workshop_detail.timeslot = excelRow.GetCell(1) != null ? excelRow.GetCell(1).ToString() : "";
                                        workshop_detail.quota = Convert.ToInt32(excelRow.GetCell(2).ToString());
                                        workshop_detail.seat_remain = workshop_detail.quota;
                                        workshop_detail.status = Convert.ToInt16(excelRow.GetCell(3).ToString());
                                        workshop_detail.location_id = Convert.ToInt16(excelRow.GetCell(4).ToString());
                                        workshop_detail.lastModifiedTime = DateTime.Now;
                                        workshop_detail.lastModifiedBy = user.id;

                                        QRCodeHelper _qr_code = new QRCodeHelper();
                                        string qr_code = Guid.NewGuid().ToString().Replace("-", "").ToUpper();
                                        string qr_code_path = System.Configuration.ConfigurationManager.AppSettings["API_SAVEFOLDER_MEDIA"].ToString() + @"/QRcode/";

                                        string qrContent = domian_name + @"/membership/event_form?workshop_code=" + qr_code;

                                        //string qrContent = domian_name + @"/GalaxyEvent?workshop_code=" + qr_code;
                                        int qrWidth = 500;
                                        int qrHeight = 500;
                                        int Margin = 1;


                                        string json = "";
                                        string img_response = "";
                                        FilesHelper _file = new FilesHelper();
                                        UploadImageResponse image_src = new UploadImageResponse();
                                        Bitmap bitmap_code = _qr_code.SaveQRCodeImage(qrContent, qrWidth, qrHeight, Margin);
                                        string base64str_code = _file.BitmapToBase64String(bitmap_code);
                                        json = "{\"base64Str\":\"" + base64str_code + "\", \"path\":\"QRCode\",\"filename\":\"" + qr_code + "\"}";
                                        img_response = _http_request.posturl_with_response(upload_image_api, json);
                                        image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);


                                        if (image_src.status != 200)
                                        {
                                            return Json(new { success = false, responseText = "upload image error" }, JsonRequestBehavior.AllowGet);
                                        }

                                        workshop_detail.workshop_code = qr_code;

                                        int workshop_detail_id = _crmworkshop_services.AddCRMWorkshopDetail(workshop_detail);
                                    }
                                }
                            }

                        }

                        // Return a success message or redirect to another page
                        ViewBag.Message = "File uploaded successfully.";
                        ViewBag.Error = false;
                    }
                    else
                    {
                        ViewBag.Message = "Invalid file format. Please upload an Excel file.";
                    }
                }
                else
                {
                    ViewBag.Message = "Please select a file to upload.";
                }

                List<CRMWorkshopViewModel> lstWorkshop = _crmworkshop_services.SearchWorkshop("", "", "100", "100");
                CRMWorkshopImportViewModel view_model = new CRMWorkshopImportViewModel() { ddlWorkshop = new List<SelectListItem>() };
                foreach (CRMWorkshopViewModel item in lstWorkshop)
                {
                    view_model.ddlWorkshop.Add(new SelectListItem() { Text = item.title, Value = item.id.ToString() });
                }

                return View("Index", view_model);
            }
            catch(Exception ex)
            {

            }
            return View();
        }


        [HttpPost]
        public ActionResult ImportExclusiveEmailList(HttpPostedFileBase exclusive_email_file,string workshop_id)
        {
            systemUser user = (systemUser)HttpContext.Session["User"];
            try
            {
                ViewBag.Error = true;
                if (exclusive_email_file != null && exclusive_email_file.ContentLength > 0)
                {
                    // Verify that the file is an Excel file (optional)
                    if (exclusive_email_file.FileName.EndsWith(".xls") || exclusive_email_file.FileName.EndsWith(".xlsx") || exclusive_email_file.FileName.EndsWith(".csv"))
                    {
                        // Read the Excel file
                        using (var stream = exclusive_email_file.InputStream)
                        {
                            IWorkbook workbook;
                            if (exclusive_email_file.FileName.EndsWith(".xls"))
                            {
                                workbook = new HSSFWorkbook(stream); // For Excel 97-2003 format (.xls)
                            }
                            else
                            {
                                workbook = new XSSFWorkbook(stream); // For Excel 2007 and above format (.xlsx)
                            }

                            //_services.ClearRSVPExclusiveTable();

                            // Access the worksheet
                            ISheet worksheet = workbook.GetSheetAt(0); // Assuming the first worksheet

                            IRow excelRow = worksheet.GetRow(1);

                            //add workshop


                            //add workshop detail
                            for (int row = 1; row <= worksheet.LastRowNum; row++)
                            {
                                excelRow = worksheet.GetRow(row);
                                if (excelRow != null)
                                {
                                    if (excelRow.GetCell(0) != null)
                                    {
                                        RSVP_Exclusive_Email email = _crmworkshop_services.GetRSVPExclusiveEmailByEmail(excelRow.GetCell(0).ToString());
                                        if (email != null)
                                        {
                                            email.remarks = excelRow.GetCell(1) != null ? excelRow.GetCell(1).ToString() : "";
                                            email = _crmworkshop_services.UpdateRSVPExclusiveEmailByEmail(email);
                                        }
                                        else
                                        {
                                            RSVP_Exclusive_Email record = new RSVP_Exclusive_Email();
                                            record.email = excelRow.GetCell(0) != null ? excelRow.GetCell(0).ToString() : "";
                                            record.remarks = excelRow.GetCell(1) != null ? excelRow.GetCell(1).ToString() : "";
                                            int email_id = _crmworkshop_services.AddRSVPExclusiveEmail(record);
                                        }

                                        List<CRMWorkshopEnrollmentViewModel> lst_enrollment = _crmworkshop_services.SearchWorkshopEnrollment(workshop_id, excelRow.GetCell(0).ToString(),"");
                                        if (lst_enrollment != null)
                                        {
                                            foreach (CRMWorkshopEnrollmentViewModel record in lst_enrollment)
                                            {
                                                CRMWorkshopEnrollment enrollment = _crmworkshop_services.GetWorkshopEnrollmentById(record.id);
                                                enrollment.remarks = excelRow.GetCell(1).ToString();
                                                enrollment = _crmworkshop_services.UpdateCRMEnrollmentById(enrollment);
                                            }
                                        }
                                    }

                                }
                            }

                        }

                        // Return a success message or redirect to another page
                        ViewBag.Message = "File uploaded successfully.";
                        ViewBag.Error = false;
                    }
                    else
                    {
                        ViewBag.Message = "Invalid file format. Please upload an Excel file.";
                    }
                }
                else
                {
                    ViewBag.Message = "Please select a file to upload.";
                }

                List<CRMWorkshopViewModel> lstWorkshop = _crmworkshop_services.SearchWorkshop("", "", "100", "100");
                CRMWorkshopImportViewModel view_model = new CRMWorkshopImportViewModel() { ddlWorkshop = new List<SelectListItem>() };
                foreach (CRMWorkshopViewModel item in lstWorkshop)
                {
                    view_model.ddlWorkshop.Add(new SelectListItem() { Text = item.title, Value = item.id.ToString() });
                }

                return View("CRMWorkshopImport",view_model);
            }
            catch (Exception ex)
            {

            }
            return View();
        }





        [HttpPost]
        public ActionResult ClearExclusiveEmailList()
        {
            systemUser user = (systemUser)HttpContext.Session["User"];
            try
            {
                _crmworkshop_services.ClearRSVPExclusiveTable();
                return Json(new { success = true, responseText = false, data = "" }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, responseText = ex.ToString(), data = "" }, JsonRequestBehavior.AllowGet);
            }
        }


    }
}

