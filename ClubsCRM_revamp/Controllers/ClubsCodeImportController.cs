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
    public class ClubsCodeImportController : BaseController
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
            return View();
        }


        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult ClubsWelcomeImport(HttpPostedFileBase used_code_file)
        {
            systemUser user = (systemUser)HttpContext.Session["User"];
            try
            {
                ViewBag.Error = true;
                if (used_code_file != null && used_code_file.ContentLength > 0)
                {
                    // Verify that the file is an Excel file (optional)
                    if (used_code_file.FileName.EndsWith(".xls") || used_code_file.FileName.EndsWith(".xlsx") || used_code_file.FileName.EndsWith(".csv"))
                    {
                        // Read the Excel file
                        using (var stream = used_code_file.InputStream)
                        {
                            IWorkbook workbook;
                            if (used_code_file.FileName.EndsWith(".xls"))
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
                                        Clubs_Revamp_usedCode code = new Clubs_Revamp_usedCode()
                                        {
                                            code = excelRow.GetCell(0) != null ? excelRow.GetCell(0).ToString() : ""
                                        };

                                        bool reesult = _clubscode_services.InsertClubsWelcomeUsedCode(code);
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

                return View("Index");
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

