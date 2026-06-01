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
    public class SESPromotionCampaignController : BaseController
    {

        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {

            SESPromotionCampaignListViewModel model = new SESPromotionCampaignListViewModel();

            if (Session["search_campaign_name"] != null && isBack == 1)
            {

                model.campaign_name = Session["search_campaign_name"].ToString();
                //model.start_date = DateTime.ParseExact(Session["search_location_id"].ToString);
                //model.end_date = Convert.ToInt16(Session["search_status"]);
                model.status = Convert.ToInt16(Session["search_status"]);

                DateTime? dt_startDate = null;
                DateTime? dt_endDate = null;

                if (!String.IsNullOrEmpty(model.start_date))
                {
                    dt_startDate = DateTime.ParseExact(Session["search_start_date"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

                }

                if (!String.IsNullOrEmpty(model.end_date))
                {
                    dt_endDate = DateTime.ParseExact(Session["search_end_date"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

                }

                 model.lst_offer_campaign = _sespromotion_services.SearchSESPromotionCampaign(model.status, model.campaign_name, dt_startDate, dt_endDate);
            }

            return View("Index", model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(SESPromotionCampaignListViewModel model)
        {

            Session["search_campaign_name"] = model.campaign_name != null ? model.campaign_name : "";
            Session["search_start_date"] = model.start_date != null ? model.start_date : "";
            Session["search_end_date"] = model.end_date != null ? model.end_date : "";
            Session["search_status"] = model.status != 0 ? model.status : 100;


            DateTime? dt_startDate = null;
            DateTime? dt_endDate = null;

            if (!String.IsNullOrEmpty(model.start_date))
            {
                dt_startDate = DateTime.ParseExact(Session["search_start_date"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

                }

            if (!String.IsNullOrEmpty(model.end_date))
            {
                dt_endDate = DateTime.ParseExact(Session["search_end_date"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);

                }

            model.lst_offer_campaign = _sespromotion_services.SearchSESPromotionCampaign(model.status, model.campaign_name, dt_startDate, dt_endDate);

            return View("Index", model);

        }


        [CustomAttribte("Create")]
        public ActionResult SESPromotionCampaignCreate()
        {
            SESPromotionCampaignUpdateModel model = new SESPromotionCampaignUpdateModel();
            model.lst_device_model = GetProductList();
            return View(model);
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult SESPromotionCampaignCreate(SESPromotionCampaignUpdateModel model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            model.lst_device_model = GetProductList();

            if (ModelState.IsValid)
            {
                DateTime today = DateTime.Now;
                if(model.startDate > today || model.endDate < today)
                {
                    model.status = 0;
                }
                else
                {
                    model.status = 1;
                }

                OfferRedemption_campaign campaign = new OfferRedemption_campaign();
                campaign.campaignName = model.campaignName;
                campaign.startDate = model.startDate;
                campaign.endDate = model.endDate;
                campaign.status = model.status;
                campaign.is_preorder_code = model.is_preorder_code;
                campaign.pii_isManda = model.pii_isManda;
                campaign.phone_isManda = model.phone_isManda;
                campaign.email_isManda = model.email_isManda;
                campaign.promoCode_isManda = model.promo_code_isManda;
                campaign.purchaseDate_isManda = model.purchasre_date_isManda;
                campaign.invoiceNumber_isManda = model.invoice_no_isManda;
                campaign.price_isManda = model.price_isManda;
                campaign.is_allproducts = model.is_allproducts;
                campaign.preorder_no_isManda = model.preorder_no_isManda;
                campaign.createdBy = _system_user.id;
                campaign.createdDateTime = DateTime.Now;
                campaign.is_deleted = 0;

                model.createdBy = _system_user.id;
                model.createdDateTime = DateTime.Now;
                int campaign_id = _sespromotion_services.SESPromotionCampaignCreate(campaign);

                if (campaign_id > 0)
                {
                    if (!String.IsNullOrEmpty(model.product_type) && model.is_allproducts == false)
                    {
                        string[] arr_product_type = model.product_type.Split(',');
                        List<OfferRedemption_deviceModel> lst_device_model = new List<OfferRedemption_deviceModel>();

                        foreach (string type_id in arr_product_type)
                        {
                            OfferRedemption_deviceModel device_model = new OfferRedemption_deviceModel()
                            {
                                model_code = type_id,
                                campaign_id = campaign_id,
                                status = 1,
                                createdBy = _system_user.id,
                                createdDateTime = DateTime.Now
                            };
                            lst_device_model.Add(device_model);
                        }
                        var result = _sespromotion_services.InsertDeviceModel(lst_device_model, campaign_id);
                    }
                }


                ViewBag.Error = false;
                ViewBag.Message = "Record created";
                ModelState.Clear();
                return RedirectToAction("SESPromotionCampaignUpdate", new { id = campaign_id, redirectType = "create" });
            }
            else
            {
                return View(model);
            }

        }




        [CustomAttribte("Update")]
        public ActionResult SESPromotionCampaignUpdate(int id = 0,string redirectType = "")
        {
            if(redirectType == "create")
            {
                ViewBag.Error = false;
                ViewBag.Message = "Record created";
            }

            OfferRedemption_campaign campaign = _sespromotion_services.GetSESPromotionCampaignById(id);

            SESPromotionCampaignUpdateModel campaign_model = new SESPromotionCampaignUpdateModel();
            campaign_model.id = campaign.id;
            campaign_model.campaignName = campaign.campaignName;
            campaign_model.startDate = campaign.startDate;
            campaign_model.endDate = campaign.endDate;
            campaign_model.is_preorder_code = campaign.is_preorder_code;
            campaign_model.status = campaign.status;
            campaign_model.pii_isManda = campaign.pii_isManda;
            campaign_model.phone_isManda = campaign.phone_isManda;
            campaign_model.email_isManda = campaign.email_isManda;
            campaign_model.invoice_no_isManda = campaign.invoiceNumber_isManda;
            campaign_model.purchasre_date_isManda = campaign.purchaseDate_isManda;
            campaign_model.price_isManda = campaign.price_isManda;
            campaign_model.is_allproducts = campaign.is_allproducts;
            campaign_model.preorder_no_isManda = campaign.preorder_no_isManda;
            campaign_model.promo_code_isManda = campaign.promoCode_isManda;
            campaign_model.createdBy = campaign.createdBy;
            campaign_model.createdDateTime = campaign.createdDateTime;
            campaign_model.lastModifiedBy = campaign.lastModifiedBy;
            campaign_model.lastModifiedDateTime = campaign.lastModifiedDateTime;
            campaign_model.deletedBy = campaign.deletedBy;
            campaign_model.deletedDateTime = campaign.deletedDateTime;
            campaign_model.is_deleted = campaign.is_deleted;
            campaign_model.lst_offer_gift = _sespromotion_services.GetSESPromotionGiftByCampaignId(campaign.id);
            campaign_model.selected_device_model = _sespromotion_services.GetDeviceModelByCampaignId(campaign.id);
            campaign_model.lst_device_model = GetProductList();
            //campaign_model.lst_device_model = _sespromotion_services.GetDeviceModelByCampaignId(campaign.id);

            if (campaign_model != null)
            {
                return View(campaign_model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult SESPromotionCampaignUpdate(SESPromotionCampaignUpdateModel model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "Update failure";
            model.selected_device_model = _sespromotion_services.GetDeviceModelByCampaignId(model.id);
            model.lst_device_model = GetProductList();

            OfferRedemption_campaign campaign = new OfferRedemption_campaign();
            campaign.id = model.id;
            campaign.campaignName = model.campaignName;
            campaign.startDate = model.startDate;
            campaign.endDate = model.endDate;
            campaign.status = model.status;
            campaign.is_preorder_code = model.is_preorder_code;
            campaign.pii_isManda = model.pii_isManda;
            campaign.phone_isManda = model.phone_isManda;
            campaign.email_isManda = model.email_isManda;
            campaign.promoCode_isManda = model.promo_code_isManda;
            campaign.purchaseDate_isManda = model.purchasre_date_isManda;
            campaign.invoiceNumber_isManda = model.invoice_no_isManda;
            campaign.price_isManda = model.price_isManda;
            campaign.is_allproducts = model.is_allproducts;
            campaign.preorder_no_isManda = model.preorder_no_isManda;
            campaign.createdBy = model.createdBy;
            campaign.createdDateTime = model.createdDateTime;
            campaign.lastModifiedBy = _system_user.id;
            campaign.lastModifiedDateTime = DateTime.Now;
            campaign.is_deleted = model.is_deleted;
            

            model.lst_offer_gift = _sespromotion_services.GetSESPromotionGiftByCampaignId(campaign.id);

            if (ModelState.IsValid)
            {
                model.lastModifiedBy = _system_user.id;
                model.lastModifiedDateTime = DateTime.Now;
                bool result = _sespromotion_services.SESPromotionCampaignUpdate(campaign);

                if (result)
                {
                    bool remove = _sespromotion_services.SESPromotionRemoveDeviceModel(campaign.id);

                    if (remove && !String.IsNullOrEmpty(model.product_type) && model.is_allproducts == false)
                    {

                        string[] arr_product_type = model.product_type.Split(',');
                        List<OfferRedemption_deviceModel> lst_device_model = new List<OfferRedemption_deviceModel>();

                        foreach (string type_id in arr_product_type)
                        {
                            OfferRedemption_deviceModel device_model = new OfferRedemption_deviceModel()
                            {
                                model_code = type_id,
                                campaign_id = model.id,
                                status = 1,
                                createdBy = _system_user.id,
                                createdDateTime = DateTime.Now
                            };
                            lst_device_model.Add(device_model);
                        }
                        var insert_device_model = _sespromotion_services.InsertDeviceModel(lst_device_model, model.id);
                    }
                    model.selected_device_model = _sespromotion_services.GetDeviceModelByCampaignId(campaign.id);
                    model.lst_device_model = GetProductList();
                }

                if (result)
                {
                    ViewBag.Error = false;
                    ViewBag.Message = "Record Updated";
                    ModelState.Clear();
                }
            }

            return View(model);
        }



        [HttpPost]
        [CustomAttribte("Delete")]
        public ActionResult DeleteCampaign(int id)
        {
            OfferRedemption_campaign ses_promotion_campaign = _sespromotion_services.GetSESPromotionCampaignById(id);
            ses_promotion_campaign.is_deleted = 1;
            ses_promotion_campaign.deletedBy = _system_user.id;
            ses_promotion_campaign.deletedDateTime = DateTime.Now;
            bool result = _sespromotion_services.SESPromotionCampaignDelete(ses_promotion_campaign);
            if (result)
            {
                return Json(new { success = true, responseText = "delete record success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, responseText = "delete record failure" }, JsonRequestBehavior.AllowGet);
            }
        }

        //[HttpPost]
        //[CustomAttribte("Create")]
        //public ActionResult RedmeptionGiftCreate(SESPromotiohGiftModel model)
        //{
        //    string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgWithFileName";
        //    bool isSuccess = false;
        //    string error_message = "";
        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {

        //            //string qr_code_path = System.Configuration.ConfigurationManager.AppSettings["API_SAVEFOLDER_MEDIA"].ToString() + @"/edm_banner/";


        //            //int qrWidth = 500;
        //            //int qrHeight = 500;
        //            //int Margin = 1;


        //            //string json = "";
        //            //string img_response = "";
        //            //FilesHelper _file = new FilesHelper();
        //            //string base64str_code = _file.ConvertToBase64(model.img);
        //            //json = "{\"base64Str\":\"" + base64str_code + "\", \"path\":\"edm_banner\",\"filename\":\"" + qr_code + "\"}";
        //            //img_response = _http_request.posturl_with_response(upload_image_api, json);
        //            //image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);



        //            HttpPostedFile postedFile = model.giftImg;

        //            var strNewName = _string_util.rename(DateTime.Now.ToString()).Substring(0, 10);
        //            var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
        //            string[] f = model.giftImg.FileName.ToLower().Split('.');
        //            strNewName = strToken + "." + f[f.Length - 1];

        //            if (postedFile != null && postedFile.ContentLength > 0)
        //            {
        //                // Specify the directory where you want to save the file
        //                string uploadDirectory = upload_file_path + @"\NewImg\Clubs\";

        //                // Create a unique file name to avoid overwriting
        //                string filePath = Path.Combine(uploadDirectory, strNewName);

        //                // Save the file
        //                postedFile.SaveAs(filePath);

        //                // Optionally return a success message or perform additional actions
        //                Console.WriteLine("File uploaded successfully to: " + filePath);
        //            }


        //            OfferRedemption_gift gift = new OfferRedemption_gift()
        //            {
        //                giftName = model.giftName,
        //                startDate = model.startDate,
        //                endDate = model.endDate,
        //                img = @"\NewImg\Clubs\" + strNewName,
        //                status = model.status,
        //                createdBy = _system_user.id,
        //                createdDateTime = DateTime.Now
        //            };
        //            int id = _sespromotion_services.SESPromotionGiftCreate(gift);
        //            if (id > 0)
        //            {
        //                isSuccess = true;
        //            }
        //        }
        //        else
        //        {
        //            var errorMessages = ModelState.Values.SelectMany(v => v.Errors)
        //                                 .Select(e => e.ErrorMessage)
        //                                 .ToList();
        //            foreach (var errorMessage in errorMessages)
        //            {
        //                error_message = error_message + errorMessage + "<br />";
        //            }
        //        }
        //        return Json(new { success = isSuccess, responseText = error_message }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = isSuccess, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
        //    }
        //}


        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult RedmeptionGiftCreate()
        {
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgWithFileName";
            bool isSuccess = false;
            string error_message = "";

            string gift_name = HttpContext.Request.Form["gift_name"];
            HttpPostedFileBase file = HttpContext.Request.Files["gift_img"];
            string gift_start_date = HttpContext.Request.Form["gift_start_date"];
            string gift_end_date = HttpContext.Request.Form["gift_end_date"];
            string campaign_id = HttpContext.Request.Form["campaign_id"];
            string gift_status = HttpContext.Request.Form["gift_status"];
            string gift_quota = HttpContext.Request.Form["gift_quota"];
            string is_ce_product = HttpContext.Request.Form["is_ce_product"];

            try
            {

                if (String.IsNullOrEmpty(HttpContext.Request.Form["gift_name"]))
                {
                    ModelState.AddModelError("error", "Gift name could not be null");
                }


                if (String.IsNullOrEmpty(HttpContext.Request.Form["gift_start_date"]))
                {
                    ModelState.AddModelError("error", "Start date could not be null");
                }

                if (String.IsNullOrEmpty(HttpContext.Request.Form["gift_end_date"]))
                {
                    ModelState.AddModelError("error", "End date could not be null");
                }



                int status = 0;

                if (!String.IsNullOrEmpty(gift_start_date) && !String.IsNullOrEmpty(gift_end_date))
                {

                    DateTime dt_StartDate = Convert.ToDateTime(gift_start_date);
                    DateTime dt_EndDate = Convert.ToDateTime(gift_end_date);


                    if (dt_StartDate > DateTime.Now || dt_EndDate < DateTime.Now)
                    {
                        status = 0;
                    }
                    else
                    {
                        status = 1;
                    }
                }

                int quota = 99999;

                if(!String.IsNullOrEmpty(gift_quota))
                {
                    if (Convert.ToInt32(gift_quota) < 99999)
                    {
                        quota = Convert.ToInt32(gift_quota);
                    }
                }

                if (ModelState.IsValid)
                {

                    //HttpPostedFile postedFile = model.giftImg;

                    var strNewName = "";


                    if (file != null && file.ContentLength > 0)
                    {
                        strNewName = _string_util.rename(DateTime.Now.ToString()).Substring(0, 10);
                        var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
                        string[] f = file.FileName.ToLower().Split('.');
                        strNewName = strToken + "." + f[f.Length - 1];
                        // Specify the directory where you want to save the file
                        string uploadDirectory = upload_file_path + @"\edm_banner\";

                        // Create a unique file name to avoid overwriting
                        string filePath = Path.Combine(uploadDirectory, strNewName);

                        // Save the file
                        file.SaveAs(filePath);

                        // Optionally return a success message or perform additional actions
                        Console.WriteLine("File uploaded successfully to: " + filePath);

                        strNewName = domian_name + @"\Media\edm_banner\" + strNewName;
                    }


                    OfferRedemption_gift gift = new OfferRedemption_gift()
                    {
                        giftName = gift_name,
                        startDate = Convert.ToDateTime(gift_start_date),
                        endDate = Convert.ToDateTime(gift_end_date),
                        img = strNewName,
                        status = status,
                        giftQuota = quota,
                        is_ce_product = (is_ce_product == "1"),
                        campaign_id = Convert.ToInt32(campaign_id),
                        createdBy = _system_user.id,
                        createdDateTime = DateTime.Now
                    };
                    int id = _sespromotion_services.SESPromotionGiftCreate(gift);
                    if (id > 0)
                    {
                        isSuccess = true;
                    }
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




        [HttpGet]
        [CustomAttribte("Read")]
        public ActionResult GetGiftById(int id)
        {
            try
            {
                OfferRedemption_gift model = _sespromotion_services.GetSESPromotionGiftById(id);

                return Json(new { success = true, responseText = false, data = model }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult UpdateGiftById()
        {
            bool isSuccess = false;
            string error_message = "";



            string gift_name = HttpContext.Request.Form["gift_name"];
            HttpPostedFileBase file = HttpContext.Request.Files["gift_img"];
            string gift_start_date = HttpContext.Request.Form["gift_start_date"];
            string gift_end_date = HttpContext.Request.Form["gift_end_date"];
            string campaign_id = HttpContext.Request.Form["campaign_id"];
            string gift_status = HttpContext.Request.Form["gift_status"];
            string gift_id = HttpContext.Request.Form["gift_id"];
            string gift_quota = HttpContext.Request.Form["gift_quota"];
            string is_ce_product = HttpContext.Request.Form["is_ce_product"];

            try
            {
                if (ModelState.IsValid)
                {

                    if (String.IsNullOrEmpty(HttpContext.Request.Form["gift_name"]))
                    {
                        ModelState.AddModelError("error", "Gift name could not be null");
                    }


                    if (String.IsNullOrEmpty(HttpContext.Request.Form["gift_start_date"]))
                    {
                        ModelState.AddModelError("error", "Start date could not be null");
                    }

                    if (String.IsNullOrEmpty(HttpContext.Request.Form["gift_end_date"]))
                    {
                        ModelState.AddModelError("error", "End date could not be null");
                    }

                    int quota = 99999;

                    if (!String.IsNullOrEmpty(gift_quota))
                    {
                        if (Convert.ToInt32(gift_quota) < 99999)
                        {
                            quota = Convert.ToInt32(gift_quota);
                        }
                    }

                    var strNewName = "";


                    if (file != null && file.ContentLength > 0)
                    {
                        strNewName = _string_util.rename(DateTime.Now.ToString()).Substring(0, 10);
                        var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
                        string[] f = file.FileName.ToLower().Split('.');
                        strNewName = strToken + "." + f[f.Length - 1];
                        // Specify the directory where you want to save the file
                        string uploadDirectory = upload_file_path + @"\edm_banner\";

                        // Create a unique file name to avoid overwriting
                        string filePath = Path.Combine(uploadDirectory, strNewName);

                        // Save the file
                        file.SaveAs(filePath);

                        // Optionally return a success message or perform additional actions
                        Console.WriteLine("File uploaded successfully to: " + filePath);

                        strNewName = domian_name + @"\Media\edm_banner\" + strNewName;
                    }

                    OfferRedemption_gift gift = new OfferRedemption_gift()
                    {
                        id = Convert.ToInt32(gift_id),
                        giftName = gift_name,
                        startDate = Convert.ToDateTime(gift_start_date),
                        endDate = Convert.ToDateTime(gift_end_date),
                        img = strNewName,
                        giftQuota = quota,
                        is_ce_product = (is_ce_product == "1"),
                        status = Convert.ToInt32(gift_status),
                        campaign_id = Convert.ToInt32(campaign_id),
                        lastModifiedBy = _system_user.id,
                        lastModifiedDateTime = DateTime.Now
                    };

                    bool result = _sespromotion_services.SESPromotionGiftUpdate(gift);
                    if(result)
                    {
                        isSuccess = true;
                    }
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
        [CustomAttribte("Delete")]
        public ActionResult DeleteGift(int id)
        {
            OfferRedemption_gift record = _sespromotion_services.GetSESPromotionGiftById(id);

            if (record != null && record != null)
            {
                record.is_deleted = 1;
                record.deletedBy = _system_user.id;
                record.deletedDateTime = DateTime.Now;
                bool result = _sespromotion_services.SESPromotionGiftDelete(record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }

        public List<ProductModelType> GetProductList()
        {
            List<ProductModel> product = _sespromotion_services.GetProductModelList();

            var distinct_product_type = product.Select(m => m.model_type).Distinct();

            List<ProductModelType> lst_product_type = new List<ProductModelType>();

            int iCounter = 1;

            foreach(string type in distinct_product_type)
            {
                ProductModelType product_type = new ProductModelType()
                {
                    id = iCounter,
                    product_type = type
                };

                product_type.lst_product_model = product.Where(p => p.model_type == type).ToList();

                lst_product_type.Add(product_type);
                iCounter++;
            }
            return lst_product_type;
        }
    }
}

