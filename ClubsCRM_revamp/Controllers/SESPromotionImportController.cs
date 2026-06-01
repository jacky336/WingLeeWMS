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
    public class SESPromotionImportController : BaseController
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
            SESPromotionImportViewModel view_model = new SESPromotionImportViewModel();
            view_model.lst_offer_campaign = _sespromotion_services.GetSESPromotionCampaign();

            return View(view_model);
        }


        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult ImportDeviceModel(HttpPostedFileBase device_model_file, int campaign_id)
        {
            try
            {
                ViewBag.Error = true;
                if (device_model_file != null && device_model_file.ContentLength > 0)
                {
                    // Verify that the file is an Excel file (optional)
                    if (device_model_file.FileName.EndsWith(".xls") || device_model_file.FileName.EndsWith(".xlsx") || device_model_file.FileName.EndsWith(".csv"))
                    {
                        // Read the Excel file
                        using (var stream = device_model_file.InputStream)
                        {
                            IWorkbook workbook;
                            if (device_model_file.FileName.EndsWith(".xls"))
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



                            List<OfferRedemption_deviceModel> lst_device_model = new List<OfferRedemption_deviceModel>();
                            for (int row = 1; row <= worksheet.LastRowNum; row++)
                            {
                                excelRow = worksheet.GetRow(row);
                                if (excelRow != null)
                                {
                                    if (excelRow.GetCell(0) != null)
                                    {
                                        OfferRedemption_deviceModel device_model = new OfferRedemption_deviceModel()
                                        {
                                            campaign_id = campaign_id,
                                            model_code = excelRow.GetCell(0) != null ? excelRow.GetCell(0).ToString() : "",
                                            createdBy = _system_user.id,
                                            status = 1,
                                            createdDateTime = DateTime.Now

                                        };

                                        lst_device_model.Add(device_model);
                                    }

                                }
                            }

                            bool result = _sespromotion_services.InsertDeviceModel(lst_device_model, campaign_id);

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

                SESPromotionImportViewModel view_model = new SESPromotionImportViewModel();
                view_model.lst_offer_campaign = _sespromotion_services.GetSESPromotionCampaign();

                return View("Index", view_model);
            }
            catch (Exception ex)
            {

            }
            return View();
        }



        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult ImportPromoCode(HttpPostedFileBase promo_code_file, int campaign_id)
        {
            try
            {
                ViewBag.Error = true;
                if (promo_code_file != null && promo_code_file.ContentLength > 0)
                {
                    // Verify that the file is an Excel file (optional)
                    if (promo_code_file.FileName.EndsWith(".xls") || promo_code_file.FileName.EndsWith(".xlsx") || promo_code_file.FileName.EndsWith(".csv"))
                    {
                        // Read the Excel file
                        using (var stream = promo_code_file.InputStream)
                        {
                            IWorkbook workbook;
                            if (promo_code_file.FileName.EndsWith(".xls"))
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



                            List<OfferRedemption_PromoCode> lst_promo_code = new List<OfferRedemption_PromoCode>();
                            for (int row = 1; row <= worksheet.LastRowNum; row++)
                            {
                                excelRow = worksheet.GetRow(row);
                                if (excelRow != null)
                                {
                                    if (excelRow.GetCell(0) != null)
                                    {
                                        OfferRedemption_PromoCode promo_code = new OfferRedemption_PromoCode()
                                        {
                                            campaign_id = campaign_id,
                                            code = excelRow.GetCell(0) != null ? excelRow.GetCell(0).ToString() : "",
                                            createdBy = _system_user.id,
                                            status = 1,
                                            createdDateTime = DateTime.Now

                                        };

                                        lst_promo_code.Add(promo_code);
                                    }

                                }
                            }

                            bool result = _sespromotion_services.InsertPromoCode(lst_promo_code);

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

                SESPromotionImportViewModel view_model = new SESPromotionImportViewModel();
                view_model.lst_offer_campaign = _sespromotion_services.GetSESPromotionCampaign();

                return View("Index", view_model);
            }
            catch (Exception ex)
            {

            }
            return View();
        }


    }
}

