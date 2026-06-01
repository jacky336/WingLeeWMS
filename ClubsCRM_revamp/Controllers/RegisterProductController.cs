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
using System.Collections.Specialized;
using System.Net;

namespace WebApplication.Controllers
{
    public class RegisterProductController : BaseController
    {   

        [CustomAttribte("Create")]
        public ActionResult Index()
        {

            RegisterProductViewModel model = new RegisterProductViewModel();
            model.lst_channel = _channel_services.GetChannelList();


            return View("Index", model);

        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult Index(RegisterProductViewModel model)
        {

            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser system_user = (systemUser)HttpContext.Session["User"];
            model.lst_channel = _channel_services.GetChannelList();

            if (!String.IsNullOrEmpty(model.imei))
            {
                ProductRegistration check_imei = _product_services.GetDuplicatedProductByImei(model.imei);

                if (check_imei != null)
                {
                    ModelState.AddModelError("imei", "duplicate imei");
                }
            }

            User user = _member_services.GetUserBySuaId(model.sua_id);

            if (user == null)
            {
                ModelState.AddModelError("sua_id", "User does not exist");
            }

            if (ModelState.IsValid)
            {
                ProductRegistration product = new ProductRegistration();

                var strNewName = "";

                if (model.image_1 != null)
                {
                    strNewName = Guid.NewGuid().ToString().ToLower();
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
                    string[] f = model.image_1.FileName.ToLower().Split('.');
                    strNewName = strToken + "." + f[f.Length - 1];

                    if (model.image_1 != null && model.image_1.ContentLength > 0)
                    {
                        // Specify the directory where you want to save the file
                        string uploadDirectory = upload_file_local + @"\NewImg\Clubs\";

                        // Create a unique file name to avoid overwriting
                        string filePath = Path.Combine(uploadDirectory, strNewName);

                        // Save the file
                        model.image_1.SaveAs(filePath);

                        // Optionally return a success message or perform additional actions
                        Console.WriteLine("File uploaded successfully to: " + filePath);
                    }

                    product.invoice_image = @"\NewImg\Clubs\" + strNewName;
                }

                if (model.image_2 != null)
                {
                    strNewName = Guid.NewGuid().ToString().ToLower();
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
                    string[] f = model.image_2.FileName.ToLower().Split('.');
                    strNewName = strToken + "." + f[f.Length - 1];

                    if (model.image_2 != null && model.image_2.ContentLength > 0)
                    {
                        // Specify the directory where you want to save the file
                        string uploadDirectory = upload_file_local + @"\NewImg\Clubs\";

                        // Create a unique file name to avoid overwriting
                        string filePath = Path.Combine(uploadDirectory, strNewName);

                        // Save the file
                        model.image_2.SaveAs(filePath);

                        // Optionally return a success message or perform additional actions
                        Console.WriteLine("File uploaded successfully to: " + filePath);
                    }

                    product.invoice_image2 = @"\NewImg\Clubs\" + strNewName;
                }


                product.sua_id = model.sua_id;
                product.model_code = model.model_code;
                product.product_id = model.product_id;
                product.invoice_number = model.invoice_number;
                product.purchase_date = model.purchase_date;
                product.purchase_price = model.purchase_price;
                product.channel_id = model.channel_id;
                product.status = 0;
                product.model_name = model.model_name;
                product.record_datetime = DateTime.Now;
                product.serial_number = model.imei;


                int product_id = _product_services.ProductRegister(product);

                CMSUpdateLog cms_log = new CMSUpdateLog()
                {
                    username = system_user.username,
                    operation = "Register productt :  " + product_id.ToString(),
                    pid = product_id.ToString(),
                    createTime = DateTime.Now,
                    ip_address = HttpContext.Request.UserHostAddress,
                    type = "product"
                };

                _log_services.InsertCMSUpdateLog(cms_log);

                GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                {
                    Name = "product",
                    DataId = product_id.ToString(),
                    Last_datetime = DateTime.Now,
                    Is_Sub = false
                };

                _gcdm_services.AddGCDMRecord(gcdm_datalog);

                ViewBag.Error = false;
                ViewBag.Message = "Record created";
                ModelState.Clear();
            }

                return View(model);

        }     
    }
}

