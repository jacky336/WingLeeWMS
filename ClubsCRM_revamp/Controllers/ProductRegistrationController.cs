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
    public class ProductRegistrationController : BaseController
    {

        private List<SelectListItem> lstStatus = new List<SelectListItem> {
            new SelectListItem { Text = "All", Value = "100" },
            new SelectListItem { Text = "Pending", Value = "0" },
            new SelectListItem { Text = "Approved", Value = "1" },
            new SelectListItem { Text = "Rejected", Value = "-1" },
        };

        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {

            ProductRegistrationViewModel model = new ProductRegistrationViewModel();
            model.status = 100;
            string enc_email = "";
            if (Session["search_email"] != null && isBack == 1)
            {

                model.email = Session["search_email"].ToString();
                model.product_id = Session["search_product_id"].ToString();
                model.model_name = Session["search_model_name"].ToString();
                model.imei = Session["search_imei"].ToString();
                model.status = Convert.ToInt32(Session["search_status"]);

                if (!String.IsNullOrEmpty(model.email))
                {
                    enc_email = Enc.Encrypt(model.email, enc_key);
                }

                model.lst_product = _product_services.SearchProductRegisration(enc_email, model.product_id, model.model_name, model.imei, model.status);
            }

            model.lst_status = lstStatus;
            return View("Index", model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(ProductRegistrationViewModel model)
        {

            Session["search_email"] = model.email != null ? model.email : "";
            Session["search_product_id"] = model.product_id != null ? model.product_id : "";
            Session["search_model_name"] = model.model_name != null ? model.model_name : "";
            Session["search_imei"] = model.imei != null ? model.imei : "";
            Session["search_status"] = model.status;

            string enc_email = "";

            if(!String.IsNullOrEmpty(model.email))
            {
                enc_email = Enc.Encrypt(model.email, enc_key);
            }

            model.lst_status = lstStatus;
            model.lst_product = _product_services.SearchProductRegisration(enc_email, model.product_id,model.model_name,model.imei, model.status);


            return View("Index", model);
        }

     


        [CustomAttribte("Read")]
        public ActionResult ApproveProductDetail(int id = 0)
        {

            ApproveProductRegistrationModel approve_product = _product_services.GetApproveProductById(id);
            ApproveDetailModel approve_detail = _product_services.GetApproveDetail(id);
            List<ProductRemarksModel> lst_remark = _product_services.GetApproveRemark(id);
            List<RejectReason> lst_reason = _reject_reason_services.GetRejectReasonList();
            ApproveProductRegistrationViewModel view_model = new ApproveProductRegistrationViewModel
            {
                id = approve_product.id,
                sua_id = approve_product.sua_id,
                model_code = approve_product.model_code,
                purchase_date = approve_product.purchase_date,
                purchase_price = approve_product.purchase_price,
                serial_number = approve_product.serial_number,
                point_gain = approve_product.point_gain,
                status = approve_product.status,
                model_name = approve_product.model_name,
                record_datetime = approve_product.record_datetime,
                invoice_number = approve_product.invoice_number,
                email = approve_product.email,
                last_name = approve_product.last_name,
                first_name = approve_product.first_name,
                phoneNumber = approve_product.phoneNumber,
                invoice_image = approve_product.invoice_image,
                invoice_image2 = approve_product.invoice_image2,
                default_language = approve_product.default_language,
                channel_tc = approve_product.title_tc,
                channel_en = approve_product.title_eng,

            };

            if(approve_detail != null)
            {
                view_model.approve_by = approve_detail.approve_by;
                view_model.approve_datetime = approve_detail.approve_datetime;
                view_model.remark = approve_detail.remark;
                view_model.remark_en = approve_detail.remark_en;
            }

            if (lst_remark != null)
            {
                view_model.lst_remarks = lst_remark;
            }

            view_model.lst_reason = lst_reason;

            if (view_model != null)
            {
                return View(view_model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult ApproveProduct(ApproveProductRegistrationViewModel registration_record)
        {
            try
            {
                ProductRegistration product = _product_services.GetProductById(registration_record.id);
                User user = _member_services.GetUserBySuaId(registration_record.sua_id);
                RejectReason reason = _reject_reason_services.GetRejectReasonById(registration_record.reject_reason);


                int point_gain = 0;
                int bday_point_gain = 0;
                int product_point_gain = 0;

                if (registration_record.status == 1)
                {
                    //check clubs point cycle
                    ClubsPointCycle clubs_point_cycle = _point_services.GetValidPointCycleByType(registration_record.sua_id);
                    int point_cycle_id = 0;
                    int total_point_gain = 0;

                    if (clubs_point_cycle == null)
                    {
                        DateTime start_date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
                        DateTime end_date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59).AddDays(365);
                        DateTime lastDay = new DateTime(end_date.Year, end_date.Month, DateTime.DaysInMonth(end_date.Year, end_date.Month));
                        DateTime end_date_with_last_date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, lastDay.Day, 23, 59, 59).AddDays(365);

                        ClubsPointCycle new_point_cycle = new ClubsPointCycle();
                        new_point_cycle.sua_id = registration_record.sua_id;
                        new_point_cycle.start_date = start_date;
                        new_point_cycle.end_date = end_date_with_last_date;
                        new_point_cycle.status = 1;
                        new_point_cycle.type = 1;
                        new_point_cycle.created_datetime = DateTime.Now;

                        new_point_cycle = _point_services.AddPointCycle(new_point_cycle);
                        point_cycle_id = new_point_cycle.id;
                    }
                    else
                    {
                        total_point_gain = _point_services.GetPointGainBySuaId(clubs_point_cycle.id, registration_record.sua_id).Sum(p => p.point);
                        point_cycle_id = clubs_point_cycle.id;
                    }


                    int valid_point_gain = 100000 - total_point_gain;

                    int member_bd_month = Convert.ToInt32(Enc.Decrypt(_member_services.GetUserBySuaId(registration_record.sua_id).date_of_birth, enc_key).Trim().Substring(4, 3).Replace("-", ""));
                    int purchase_month = product.purchase_date.Month;

                    if (member_bd_month == purchase_month)
                    {
                        product_point_gain = Convert.ToInt32(product.purchase_price);
                        bday_point_gain = product_point_gain * 2;
                        point_gain = product_point_gain + bday_point_gain;
                        if (point_gain > valid_point_gain)
                        {
                            product_point_gain = valid_point_gain / 3;
                            bday_point_gain = valid_point_gain - product_point_gain;
                        }
                    }
                    else
                    {
                        product_point_gain = Convert.ToInt32(product.purchase_price);
                        if (product_point_gain > valid_point_gain)
                        {
                            product_point_gain = valid_point_gain;
                        }
                    }


                    //string sql_GetPoinLog = @"SELECT * FROM PointHistory WHERE sua_id = @sua_id";
                    //var @params6 = new[]{
                    //                   new SqlParameter("@sua_id",  objPReg.sua_id),
                    //                };

                    //List<objPointHistory> total_point_log = objEntity.ExecuteStoreQuery<objPointHistory>(sql_GetPoinLog, @params6).ToList();

                    //int new_point_balance = 0;
                    //if (point_cycle != null)
                    //{
                    //    new_point_balance = GetPointWallet(total_point_log, point_cycle.start_date, point_cycle.end_date, point_cycle.id).Sum(p => p.point);
                    //}

                    //int old_point_balance = 0;
                    //old_point_balance = GetOldPointWallet(total_point_log).Sum(p => p.point);

                    //Insert Point History
                    List<PointHistory> lst_add_point_history = new List<PointHistory>();

                    if (product_point_gain > 0)
                    {

                        PointHistory product_point_history = new PointHistory()
                        {
                            point = product_point_gain,
                            description = product.model_name + " , Point Gained :" + product_point_gain,
                            related_table = "gain_product_reg",
                            record_id = product.id,
                            record_datetime = DateTime.Now,
                            sua_id = product.sua_id,
                            point_cycle_id = point_cycle_id
                        };

                        lst_add_point_history.Add(product_point_history);
                    }

                    if (bday_point_gain > 0)
                    {
                        PointHistory bday_point_history = new PointHistory()
                        {
                            point = bday_point_gain,
                            description = "Birthday Point Gained :" + bday_point_gain,
                            related_table = "gain_bday",
                            record_id = product.id,
                            record_datetime = DateTime.Now,
                            sua_id = product.sua_id,
                            point_cycle_id = point_cycle_id
                        };

                        lst_add_point_history.Add(bday_point_history);
                    }

                    List<int> point_history_id = _point_services.AddPointHistory(lst_add_point_history);

                    ProductRegistrationRemarks remark = new ProductRegistrationRemarks()
                    {
                        pro_reg_id = registration_record.id,
                        remarks = "total point gain:" + total_point_gain + ";product gain:" + product_point_gain + ";bday gain:" + bday_point_gain,
                        CreatedBy = _system_user.id,
                        CreatedDate = DateTime.Now
                    };

                    bool remarks_result = _product_services.AddRemark(remark);
                }

                //Insert Approve record
                RegistrationApproveRecord approve_record = new RegistrationApproveRecord
                {
                    product_registration_id = registration_record.id,
                    //remark = registration_record.remark,
                    //remark_en = registration_record.remark_en,
                    status = registration_record.status,
                    lastModifiedBy = _system_user.id,
                    lastModifiedTime = DateTime.Now,
                    sua_id = registration_record.sua_id
                };

                if(registration_record.status == -1)
                {
                    approve_record.reject_id = registration_record.reject_reason;
                }

                ProductRegistration product_record = new ProductRegistration()
                {
                    id = registration_record.id,
                    point_gain = product_point_gain,
                    status = registration_record.status
                };

                bool approve_result = _product_services.ApproveProductRegistration(approve_record, product_record);

                GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                {
                    Name = "product",
                    DataId = product.ToString(),
                    Last_datetime = DateTime.Now,
                    Is_Sub = false
                };

                _gcdm_services.AddGCDMRecord(gcdm_datalog);

                //Send Email
                String from_name = "Samsung HK";
                String from_mail = "noreply@hk.mkt.samsung.com";
                String subject = "";
                string template = "";
                String message = "";
                string name = "";
                string dec_first_name = Enc.Decrypt(user.first_name,enc_key);
                string dec_last_name = Enc.Decrypt(user.last_name, enc_key);
                string dec_email = Enc.Decrypt(user.email, enc_key);
                String to_name = dec_first_name;
                String to_mail = dec_email;
                string reject_reason = "";

                if (registration_record.status == 1)
                {

                    ClubsPointCycle point_cycle = _point_services.GetValidPointCycle(user.sua_id);
                    List<PointHistory> total_point_log = _point_services.GetPointLogBySuaId(user.sua_id);

                    List<PointHistory> old_point_wallet = new List<PointHistory>();
                    old_point_wallet = _point_services.GetOldPointWallet(total_point_log);

                    List<PointHistory> new_point_wallet = new List<PointHistory>();

                    if (point_cycle != null)
                    {
                        //point wallet
                        new_point_wallet = _point_services.GetPointWallet(total_point_log, point_cycle.start_date, point_cycle.end_date, point_cycle.id);
                    }

                    int sum_new_point_wallet = new_point_wallet.Sum(p => p.point);
                    int sum_old_point_wallet = old_point_wallet.Sum(p => p.point);

                    int total_point_balance = sum_new_point_wallet + sum_old_point_wallet;

                    if (product_point_gain > 0)
                    {
                        if (user.default_language == "eng")
                        {
                            subject = "[Samsung Clubs] You have successfully earned S Dollar";
                            template = email_folder + @"product_registration_accept_en.html";
                            name = dec_first_name + " " + dec_last_name;
                        }
                        else
                        {
                            subject = "[Samsung Clubs]您已成功賺取 S Dollar";
                            template = email_folder + @"product_registration_accept_tc.html";
                            name = dec_last_name + " " + dec_first_name;
                        }


                        message = System.IO.File.ReadAllText(template);
                        message = message.Replace("{{name}}", name);
                        message = message.Replace("{{productreg_ref_number}}", product.id.ToString());
                        message = message.Replace("{{record_date}}", product.record_datetime.ToString("yyyy-MM-dd"));
                        message = message.Replace("{{invoice_no}}", product.invoice_number);
                        message = message.Replace("{{purchase_date}}", product.purchase_date.ToString("yyyy-MM-dd"));
                        message = message.Replace("{{serial_no}}", product.serial_number);
                        message = message.Replace("{{product_price}}", product.purchase_price.ToString());
                        message = message.Replace("{{sdollars_earned}}", product_point_gain.ToString());
                        message = message.Replace("{{redeem_point}}", total_point_balance.ToString());

                        string encodedmessage = HttpUtility.UrlEncode(message);
                        string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                        EmailHelper email = new EmailHelper();
                        email.SendEmail(postString);
                    }

                    if(bday_point_gain > 0)
                    {
                        if (user.default_language == "eng")
                        {
                            subject = "[Samsung Clubs] You have successfully earned Birthday Bonus Point";
                            template = email_folder + @"product_registration_bday_en.html";
                            name = dec_first_name + " " + dec_last_name;
                        }
                        else
                        {
                            subject = "[Samsung Clubs]您已成功賺取生日額外積分";
                            template = email_folder + @"product_registration_bday_tc.html";
                            name = dec_last_name + " " + dec_first_name;
                        }


                        message = System.IO.File.ReadAllText(template);
                        message = message.Replace("{{name}}", name);
                        message = message.Replace("{{productreg_ref_number}}", product.id.ToString());
                        message = message.Replace("{{record_date}}", product.record_datetime.ToString("yyyy-MM-dd"));
                        message = message.Replace("{{invoice_no}}", product.invoice_number);
                        message = message.Replace("{{purchase_date}}", product.purchase_date.ToString("yyyy-MM-dd"));
                        message = message.Replace("{{serial_no}}", product.serial_number);
                        message = message.Replace("{{product_price}}", product.purchase_price.ToString());
                        message = message.Replace("{{sdollars_earned}}", bday_point_gain.ToString());
                        message = message.Replace("{{redeem_point}}", total_point_balance.ToString());

                        string encodedmessage = HttpUtility.UrlEncode(message);
                        string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                        EmailHelper email = new EmailHelper();
                        email.SendEmail(postString);
                        //objEntity.ExecuteStoreCommand(sqlLog, message, EncDec.Encrypt(to_mail, strKeyEnc), DateTime.Now, objMgr.getUser().id, subject, true);
                    }
                }
                else if(registration_record.status == -1)
                {
                    if (user.default_language == "eng")
                    {
                        subject = "[Samsung Clubs] Unsuccessful in earning S Dollar";
                        template = email_folder + @"product_registration_reject_en.html";
                        name = dec_first_name + " " + dec_last_name;
                        reject_reason = reason.reason_en;
                    }
                    else
                    {
                        subject = "[Samsung Clubs] 未能成功賺取 S Dollar";
                        template = email_folder + @"product_registration_reject_tc.html";
                        name = dec_last_name + " " + dec_first_name;
                        reject_reason = reason.reason_tc;
                    }


                    message = System.IO.File.ReadAllText(template);
                    message = message.Replace("{{name}}", name);
                    message = message.Replace("{{productreg_ref_number}}", product.id.ToString());
                    message = message.Replace("{{record_date}}", product.record_datetime.ToString("yyyy-MM-dd"));
                    message = message.Replace("{{invoice_no}}", product.invoice_number);
                    message = message.Replace("{{purchase_date}}", product.purchase_date.ToString("yyyy-MM-dd"));
                    message = message.Replace("{{serial_no}}", product.serial_number);
                    message = message.Replace("{{product_price}}", product.purchase_price.ToString());
                    message = message.Replace("{{reject_reason}}", reject_reason);

                    string encodedmessage = HttpUtility.UrlEncode(message);
                    string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                    EmailHelper email = new EmailHelper();
                    email.SendEmail(postString);
                }


                return Json(new { success = true, responseText = "" }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }

        }



        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult AddRemarks()
        {
            bool isSuccess = false;
            string error_message = "";


            string remark = HttpContext.Request.Form["reg_remark"];
            int product_id = Convert.ToInt32(HttpContext.Request.Form["id"]);

            try
            {

                if (String.IsNullOrEmpty(remark) || String.IsNullOrEmpty(remark))
                {
                    ModelState.AddModelError("error", "Remarks could not be null");
                }

             
                if (ModelState.IsValid)
                {


                    ProductRegistrationRemarks reg_remark = new ProductRegistrationRemarks();
                    reg_remark.pro_reg_id = product_id;
                    reg_remark.remarks = remark;
                    reg_remark.CreatedBy = _system_user.id;
                    reg_remark.CreatedDate = DateTime.Now;            

                    isSuccess = _product_services.AddRemark(reg_remark);

                }
                else
                {
                    var errorMessages = ModelState.Values.SelectMany(v => v.Errors)
                                         .Select(e => e.ErrorMessage)
                                         .ToList();
                    foreach (var errorMessage in errorMessages)
                    {
                        error_message = error_message + errorMessage + "<br />";
                    }
                }
                return Json(new { success = isSuccess, responseText = error_message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = isSuccess, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

       


        [HttpPost]
        [loginAuthorize(Disable = true)]
        public ActionResult ImageData(ApproveProductRegistrationModel ImageFile)
        {
            try
            {

                string strSotagePage = System.Configuration.ConfigurationManager.AppSettings["API_SAVEFOLDER"].ToString();
                System.Web.HttpResponse Response = System.Web.HttpContext.Current.Response;
                string base64String = "";

                if (!String.IsNullOrEmpty(ImageFile.invoice_image))
                {
                    base64String = fileCopy(ImageFile.invoice_image);
                }

                //}
                return Json(new { success = true, responseText = base64String }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, responseText = "delete record success" }, JsonRequestBehavior.AllowGet);
            }
        }





        public string fileCopy(string filename)
        {
            string harshFilename = "";
            string strSotagePage = System.Configuration.ConfigurationManager.AppSettings["API_SAVEFOLDER"].ToString();
            string strTempSotagePage = System.Configuration.ConfigurationManager.AppSettings["API_SAVEFOLDER_MEDIA"].ToString() + @"\Temp\";

            filename = HttpUtility.UrlDecode(filename);

            if (System.IO.File.Exists(strSotagePage + filename))
            {
                string ext = Path.GetExtension(strSotagePage + filename);
                harshFilename = _string_util.MD5String(filename) + ext;
                System.IO.File.Copy(strSotagePage + filename, strTempSotagePage + harshFilename, true);

            }

            return harshFilename;
        }


        [CustomAttribte("Update")]
        public ActionResult UpdateProduct(int id = 0)
        {

            UpdateProductRegistrationViewModel model = new UpdateProductRegistrationViewModel();
            model.id = id;
            model.lst_channel = _channel_services.GetChannelList();

            if (id == 0)
            {
                return RedirectToAction("Index", "ProductRegistration");
            }

            return View("UpdateProduct", model);

        }

        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult UpdateProduct(UpdateProductRegistration model)
        {
            systemUser user = (systemUser)HttpContext.Session["User"];

            try
            {
                if (!String.IsNullOrEmpty(model.imei))
                {
                    ProductRegistration check_imei = _product_services.GetDuplicatedProductByImei(model.imei);

                    if (check_imei != null)
                    {
                        return Json(new { success = false, responseText = "duplicate imei" }, JsonRequestBehavior.AllowGet);
                    }
                }


                ProductRegistration product = _product_services.GetProductById(model.id);

                if (product == null)
                {
                    return Json(new { success = false, responseText = "record does not exist" }, JsonRequestBehavior.AllowGet);
                }


                product.serial_number = !String.IsNullOrEmpty(model.imei) ? model.imei : product.serial_number;
                product.model_name = !String.IsNullOrEmpty(model.model_name) ? model.model_name : product.model_name;
                product.model_code = !String.IsNullOrEmpty(model.model_code) ? model.model_code : product.model_code;
                product.invoice_number = !String.IsNullOrEmpty(model.invoice_no) ? model.invoice_no : product.invoice_number;
                product.purchase_date = model.purchase_date.HasValue ? model.purchase_date.Value : product.purchase_date;
                product.purchase_price = model.purchase_price.HasValue ? model.purchase_price.Value : product.purchase_price;
                product.channel_id = model.channel != 0 ? model.channel : product.channel_id;
                product.product_id = model.product_id != 0 ? model.product_id : product.product_id;


                bool result = _product_services.UpdateProductRegistration(product);

                CMSUpdateLog cms_log = new CMSUpdateLog()
                {
                    username = user.username,
                    operation = "Update :  " + JsonConvert.SerializeObject(model),
                    pid = model.id.ToString(),
                    createTime = DateTime.Now,
                    ip_address = HttpContext.Request.UserHostAddress,
                    type = "product"
                };

                _log_services.InsertCMSUpdateLog(cms_log);

                return Json(new { success = result, responseText = "record updated" }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, responseText = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [CustomAttribte("Update")]
        public ActionResult GetModelByImei(string imei)
        {

            product_model productModel = _product_util.CheckImei(imei);

            return Json(new { success = true, data = productModel }, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        [CustomAttribte("Update")]
        public ActionResult RemoveImage(int id, int type)
        {
            systemUser user = (systemUser)HttpContext.Session["User"];

            ProductRegistration product = _product_services.GetProductById(id);


            if (type == 1)
            {
                product.invoice_image = null;
            }

            if(type == 2)
            {
                product.invoice_image2 = null;
            }

            bool result = _product_services.UpdateImage(product);

            CMSUpdateLog cms_log = new CMSUpdateLog()
            {
                username = user.username,
                operation = "Remove Image :  image " + type,
                pid = id.ToString(),
                createTime = DateTime.Now,
                ip_address = HttpContext.Request.UserHostAddress,
                type = "product"
            };

            _log_services.InsertCMSUpdateLog(cms_log);

            return Json(new { success = result, data = "" }, JsonRequestBehavior.AllowGet);

        }


        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult UploadImage()
        {
            systemUser user = (systemUser)HttpContext.Session["User"];

            try
            {

                string id = HttpContext.Request.Form["id"];
                HttpPostedFileBase image_1_file = HttpContext.Request.Files["image_1"];
                HttpPostedFileBase image_2_file = HttpContext.Request.Files["image_2"];

                ProductRegistration product = _product_services.GetProductById(Convert.ToInt32(id));

                if (product == null)
                {
                    return Json(new { success = false, responseText = "record does not exist" }, JsonRequestBehavior.AllowGet);
                }

                var strNewName = "";

                if (image_1_file != null)
                {
                    strNewName = _string_util.rename(DateTime.Now.ToString()).Substring(0, 10);
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
                    string[] f = image_1_file.FileName.ToLower().Split('.');
                    strNewName = strToken + "." + f[f.Length - 1];

                    if (image_1_file != null && image_1_file.ContentLength > 0)
                    {
                        // Specify the directory where you want to save the file
                        string uploadDirectory = upload_file_local + @"\NewImg\Clubs\";

                        // Create a unique file name to avoid overwriting
                        string filePath = Path.Combine(uploadDirectory, strNewName);

                        // Save the file
                        image_1_file.SaveAs(filePath);

                        // Optionally return a success message or perform additional actions
                        Console.WriteLine("File uploaded successfully to: " + filePath);
                    }

                    product.invoice_image = @"\NewImg\Clubs\" + strNewName;
                }

                if (image_2_file != null)
                {
                    strNewName = _string_util.rename(DateTime.Now.ToString()).Substring(0, 10);
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
                    string[] f = image_2_file.FileName.ToLower().Split('.');
                    strNewName = strToken + "." + f[f.Length - 1];

                    if (image_2_file != null && image_2_file.ContentLength > 0)
                    {
                        // Specify the directory where you want to save the file
                        string uploadDirectory = upload_file_local + @"\NewImg\Clubs\";

                        // Create a unique file name to avoid overwriting
                        string filePath = Path.Combine(uploadDirectory, strNewName);

                        // Save the file
                        image_2_file.SaveAs(filePath);

                        // Optionally return a success message or perform additional actions
                        Console.WriteLine("File uploaded successfully to: " + filePath);
                    }

                    product.invoice_image2 = @"\NewImg\Clubs\" + strNewName;
                }

                bool result = _product_services.UpdateProductRegistration(product);

                CMSUpdateLog cms_log = new CMSUpdateLog()
                {
                    username = user.username,
                    operation = "Update Image :  image 1=" + (image_1_file != null ?product.invoice_image : "") + ",image 2=" + (image_2_file != null ? product.invoice_image2 : ""),
                    pid = id.ToString(),
                    createTime = DateTime.Now,
                    ip_address = HttpContext.Request.UserHostAddress,
                    type = "product"
                };

                _log_services.InsertCMSUpdateLog(cms_log);

                GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                {
                    Name = "product",
                    DataId = id.ToString(),
                    Last_datetime = DateTime.Now,
                    Is_Sub = false
                };

                _gcdm_services.AddGCDMRecord(gcdm_datalog);

                return Json(new { success = true, responseText = "image uploaded" }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, responseText = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}

