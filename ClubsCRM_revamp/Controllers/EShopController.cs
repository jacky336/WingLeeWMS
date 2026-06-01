using ClubsCRM.Model;
using ClubsCRM.Model.Model;
using ClubsCRM.Services;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using System.Diagnostics;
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
using System.Data;
using System.Reflection;
using System.Threading.Tasks;

namespace WebApplication.Controllers
{
    public class EShopController : Controller
    {


        private ProductMonitorListServices _product_monitor_list_services = new ProductMonitorListServices();
        private BatchJobStatusServices _batch_job_status_services = new BatchJobStatusServices();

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


        public ActionResult ProductMonitorList(int prodcut_id = 1, int nav = 0)
        {
            ProductMonitorListViewModel view_model = new ProductMonitorListViewModel();

            List<ProductMonitorList> _product_monitor_filter_list = _product_monitor_list_services.GetProductMonitorList(prodcut_id);
            List<ProductMonitorWebType> _product_monitor_web_type = _product_monitor_list_services.GetProductMonitorWebType();

            view_model.list_product = _product_monitor_filter_list;

            view_model.list_web_type = _product_monitor_web_type;

            return View("ProductMonitorList", view_model);
        }

        public ActionResult ProductCreate()
        {
            return View("ProductCreate");
        }

        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult ProductCreate(ProductMonitorList product_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            if (ModelState.IsValid)
            {

                List<ProductMonitorWebType> web_type_length = _product_monitor_list_services.GetProductMonitorWebType();

                Console.WriteLine(web_type_length);
                for (var i = 1; i <= web_type_length.Count; i++)
                {
                    Console.WriteLine(i);

                    product_model.WebType = i;
                    product_model.LastUpdateDatetime = DateTime.Now;
                    Console.WriteLine(product_model);
                    int id = _product_monitor_list_services.ProductCreate(product_model);
                    Console.WriteLine(id);
                }
                ViewBag.Error = false;
                ViewBag.Message = "Record created";
                ModelState.Clear();
            }
            else
            {
                var errorMessages = ModelState.Values.SelectMany(v => v.Errors)
                                                    .Select(e => e.ErrorMessage)
                                                    .ToList();
                ViewBag.Message = string.Join("<br />", errorMessages);
            }

            return View();
        }
        public ActionResult ProductUpdate(int id)
        {
            ProductMonitorList _product_monitor = _product_monitor_list_services.GetProductById(id);
            return View("ProductUpdate", _product_monitor);
        }

        [HttpPost]
        public ActionResult ProductUpdate(ProductMonitorList product)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";

            if (ModelState.IsValid)
            {
                ViewBag.Error = false;

                ProductMonitorList module = new ProductMonitorList
                {
                    ProductType = product.ProductType,
                    ProductCategory = product.ProductCategory,
                    ProductCode = product.ProductCode,
                    IsKeyProduct = product.IsKeyProduct,
                    LastUpdateDatetime = DateTime.Now
                };

                ProductMonitorList result = _product_monitor_list_services.UpdateProductById(product);
                ViewBag.Message = "Record updated";
                ModelState.Clear();
            }
            else
            {
                var errorMessages = ModelState.Values.SelectMany(v => v.Errors)
                                     .Select(e => e.ErrorMessage)
                                     .ToList();
                foreach (var errorMessage in errorMessages)
                {
                    ViewBag.Message = ViewBag.Message + errorMessage + "<br />";
                }

            }
            return View(product);

        }

        [HttpPost]
        public ActionResult ProductDelete(ProductMonitorList product)
        {

            ProductMonitorList record = _product_monitor_list_services.GetProductById(product.id);
            systemUser user = (systemUser)HttpContext.Session["User"];
            if (record != null && record != null)
            {
                record.isDeleted = 1;
                record.DeletedBy = user.id;
                record.LastUpdateDatetime = DateTime.Now;
                ProductMonitorList result = _product_monitor_list_services.DeleteProductById(record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        [loginAuthorize(Disable = true)]
        public ActionResult ExportProductData()
        {
            List<ProductMonitorWebType> web_type_length = _product_monitor_list_services.GetProductMonitorWebType();
            IWorkbook workbook = new XSSFWorkbook();

            foreach (ProductMonitorWebType web_type in web_type_length)
            {

                List<ProductMonitorList> _product_monitor_filter_list = _product_monitor_list_services.GetProductMonitorList(web_type.id);

                //work sheet name
                ISheet list_work_sheet = workbook.CreateSheet(web_type.WebType);

                int rowIndex = 0;
                IRow headerRow = list_work_sheet.CreateRow(rowIndex++);

                int fieldCount = typeof(ProductMonitorList)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance).Length;

                string[] fieldNames = typeof(ProductMonitorList)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(prop => prop.Name)
                .ToArray();

                for (int i = 0; i < fieldCount; i++)
                {
                    if (i > 0) headerRow.CreateCell(i - 1).SetCellValue(fieldNames[i]);
                }

                foreach (ProductMonitorList product in _product_monitor_filter_list)
                {
                    IRow dataRow = list_work_sheet.CreateRow(rowIndex++);
                    // Get the properties of the ProductMonitorList class
                    var properties = typeof(ProductMonitorList).GetProperties();

                    for (int x = 0; x < properties.Length; x++)
                    {
                        if (x > 0)
                        {
                            // Get the value of the property
                            var value = properties[x].GetValue(product);
                            // Set the cell value
                            dataRow.CreateCell(x - 1).SetCellValue(value?.ToString());
                        }
                    }
                }
            }
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "product_data" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
        }

        [HttpGet]
        public ActionResult GetBatchJobStatus(int batch_job_id = 3)
        {
            BatchJobStatus _batch_job_status = _batch_job_status_services.GetBatchJobById(batch_job_id);
            Console.WriteLine(_batch_job_status);
            // Check if the status is null or not
            if (_batch_job_status == null)
            {
                return Json(new { success = false, message = "Batch job status not found." }, JsonRequestBehavior.AllowGet);
            }

            // Return the batch job status data
            return Json(new { success = true, data = _batch_job_status }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult RunBatchJob()
        {
            string directoryPath = @"D:\Estore\"; // Change this as needed
            string exeFileName = "EstoreApp.exe"; // Name of the executable file

            string exePath = Path.Combine(directoryPath, exeFileName); // Combine directory and filename for the full path

            if (System.IO.File.Exists(exePath))
            {
                try
                {
                    // Start the executable
                    Process process = new Process
                    {
                        StartInfo = new ProcessStartInfo
                        {
                            FileName = exePath, // Path to the executable
                            UseShellExecute = true, // Set to true to see the window
                            CreateNoWindow = false, // Set to false to create a window
                            Verb = "runas"
                        }
                    };

                    process.Start(); // Start the process
                    return Json(new { success = true, message = "Job is start now.", isEnd = true });
                    // Wait for the process to exit
                    //process.WaitForExit();

                    // Return JSON indicating the job is finished
                   // return Json(new { success = true, message = "Job finished.", isEnd = true });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = $"Error executing file: {ex.Message}" });
                }
            }
            else
            {
                return Json(new { success = false, message = $"{exeFileName} not found in the directory." });
            }
        }
    }
}

   

