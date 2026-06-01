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
    public class CRMWorkshopController : BaseController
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
        public ActionResult Index(int isBack = 0)
        {
            CRMWorkshopListViewModel model = new CRMWorkshopListViewModel();
            model.lstStatus = lstStatus;
            model.lstPublishType = lstPublishType;

            if (Session["seach_crm_title"] != null && isBack == 1)
            {

                model.title = Session["seach_crm_title"].ToString();
                model.campaign_code = Session["seach_crm_campaign_code"].ToString();
                model.status = Session["seach_status"].ToString();
                model.publish_type = Session["seach_publish_type"].ToString();
                List<CRMWorkshopViewModel> lstWorkshop = _crmworkshop_services.SearchWorkshop(model.title, model.campaign_code, model.status, model.publish_type);
                model.lstWorkshop = lstWorkshop;
            }

             return View("CRMWorkshopList", model);

        }


        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(CRMWorkshopListViewModel vm)
        {
            List<CRMWorkshopViewModel> lstWorkshop = _crmworkshop_services.SearchWorkshop(vm.title, vm.campaign_code, vm.status, vm.publish_type);;
            Session["seach_crm_title"] = vm.title != null ? vm.title : "";
            Session["seach_crm_campaign_code"] = vm.campaign_code != null ? vm.campaign_code : "";
            Session["seach_status"] = vm.status != null ? vm.status : "100";
            Session["seach_publish_type"] = vm.publish_type != null ? vm.publish_type : "100";
            vm.lstWorkshop = lstWorkshop;
            vm.lstStatus = lstStatus;
            vm.lstPublishType = lstPublishType;
            return View("CRMWorkshopList", vm);
        }


        [CustomAttribte("Create")]
        public ActionResult CRMWorkshopCreate()
        {
            CRMWorkshopModel model = new CRMWorkshopModel();

            model.workshop_theme_items = _option_services.GetSelectListDataByType("workshop_theme");
            model.workshop_product_items = _option_services.GetSelectListDataByType("workshop_product");
            model.workshop_theme_items = _option_services.GetSelectListDataByType("workshop_theme");

            return View(model);
        }

        

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult CRMWorkshopCreate(CRMWorkshopModel workshop_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgCRMSessionForm";
            //string upload_image_api = "http://hkclubs.local.opentide.com.cn/offer_reg_api/api/Base/UploadImgCRMSessionForm";

            CRMWorkshopModel viewModel = new CRMWorkshopModel();
            viewModel.workshop_theme_items = _option_services.GetSelectListDataByType("workshop_theme");
            viewModel.workshop_product_items = _option_services.GetSelectListDataByType("workshop_product");

            if (!String.IsNullOrEmpty(workshop_model.campaign_code))
            {
                if (_crmworkshop_services.CheckWorkshopCampaignCodeExists(workshop_model.campaign_code))
                {
                    ModelState.AddModelError("error", "Unique campaign code is required.");
                }
            }

            if (ModelState.IsValid)
            {
                CRMWorkshop workshop = new CRMWorkshop();
                workshop.title_tc = workshop_model.title_tc;
                workshop.title_eng = workshop_model.title_eng;
                workshop.campaign_code = workshop_model.campaign_code;
                workshop.status = workshop_model.status;
                workshop.html_eng = workshop_model.html_eng;
                workshop.html_tc = workshop_model.html_tc;
                workshop.publish_type = workshop_model.publish_type;
                workshop.waiting_list = workshop_model.waiting_list;
                workshop.close_datetime = workshop_model.close_datetime;
                workshop.is_landing = (short)(workshop_model.is_landing ? 1 : 0);               
                workshop.theme = workshop_model.selected_workshop_theme == null ? "" : string.Join(",", workshop_model.selected_workshop_theme);
                workshop.product = workshop_model.selected_workshop_product == null ? "" : string.Join(",", workshop_model.selected_workshop_product);
                workshop.desc_hk = workshop_model.desc_hk;
                workshop.desc_hk_en = workshop_model.desc_hk_en;
                workshop.keywords_en = workshop_model.keywords_en;
                workshop.keywords_tc = workshop_model.keywords_tc;



                string json = "";
                string img_response = "";
                UploadImageResponse image_src = new UploadImageResponse();


                //workshop.img_1 = _file_util.UploadFiletoPublic(workshop_model.desktop_tc_img, @"\edm_banner\");
                //workshop.img_2 = _file_util.UploadFiletoPublic(workshop_model.mobile_tc_img, @"\edm_banner\");
                //workshop.img_3 = _file_util.UploadFiletoPublic(workshop_model.desktop_en_img, @"\edm_banner\");
                //workshop.img_4 = _file_util.UploadFiletoPublic(workshop_model.mobile_en_img, @"\edm_banner\");
                //workshop.thumbnail_tc = _file_util.UploadFiletoPublic(workshop_model.thumbnail_tc_img, @"\edm_banner\");
                //workshop.thumbnail_en = _file_util.UploadFiletoPublic(workshop_model.thumbnail_en_img, @"\edm_banner\");

                if (workshop_model.desktop_tc_img != null)
                {
                    FilesHelper _file1 = new FilesHelper();
                    string desktop_tc_src = _file1.ConvertToBase64(workshop_model.desktop_tc_img);
                    json = "{\"base64Str\":\"" + desktop_tc_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);
                    workshop.img_1 = image_src.filefordb;
                }

                if (workshop_model.mobile_tc_img != null)
                {
                    FilesHelper _file2 = new FilesHelper();
                    string mobile_tc_src = _file2.ConvertToBase64(workshop_model.mobile_tc_img);
                    json = "{\"base64Str\":\"" + mobile_tc_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    workshop.img_2 = image_src.filefordb;
                }


                if (workshop_model.desktop_en_img != null)
                {
                    FilesHelper _file3 = new FilesHelper();
                    string desktop_en_src = _file3.ConvertToBase64(workshop_model.desktop_en_img);
                    json = "{\"base64Str\":\"" + desktop_en_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    workshop.img_3 = image_src.filefordb;
                }


                if (workshop_model.mobile_en_img != null)
                {
                    FilesHelper _file4 = new FilesHelper();
                    string mobile_en_src = _file4.ConvertToBase64(workshop_model.mobile_en_img);
                    json = "{\"base64Str\":\"" + mobile_en_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    workshop.img_4 = image_src.filefordb;
                }

                if (workshop_model.thumbnail_tc_img != null)
                {
                    FilesHelper _file5 = new FilesHelper();
                    string thumbnail_tc_src = _file5.ConvertToBase64(workshop_model.thumbnail_tc_img);
                    json = "{\"base64Str\":\"" + thumbnail_tc_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    workshop.thumbnail_tc = image_src.filefordb;
                }

                if (workshop_model.thumbnail_en_img != null)
                {
                    FilesHelper _file6 = new FilesHelper();
                    string thumbnail_en_src = _file6.ConvertToBase64(workshop_model.thumbnail_en_img);
                    json = "{\"base64Str\":\"" + thumbnail_en_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    workshop.thumbnail_en = image_src.filefordb;
                }


                ViewBag.Error = false;
                workshop.lastModifiedTime = DateTime.Now;
                workshop.lastModifiedBy = user.id;
                workshop.is_deleted = 0;
                int id = _crmworkshop_services.AddCRMWorkshop(workshop);

                ViewBag.Message = "Record created";


                if (workshop.publish_type == "1")
                {
                    string filename_tc = "workshop_" + id + "_tc.html";
                    string file_name_tc = upload_file_path + @"\Share\" + filename_tc;
                    string redirect_url_tc = domian_name + @"/membership/event_form?id=" + id + @"&lang=hk";
                    string url_tc = domian_name + @"\Media\Share\" + filename_tc;
                    _files_helper.ExportHTML(file_name_tc, workshop.title_tc, workshop.desc_hk, "", url_tc, redirect_url_tc, workshop.keywords_tc);


                    string filename_en = "workshop_" + id + "_en.html";
                    string file_name_en = upload_file_path + @"\Share\" + filename_en;
                    string redirect_url_en = domian_name + @"/membership/event_form?id=" + id + @"&lang=hk_en";
                    string url_en = domian_name + @"\Media\Share\" + filename_en;
                    _files_helper.ExportHTML(file_name_en, workshop.title_eng, workshop.desc_hk_en, "", url_en, redirect_url_en, workshop.keywords_en);
                }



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
            return View(viewModel);
        }


        [CustomAttribte("Read")]
        public ActionResult CRMWorkshopUpdate(int id = 0)
        {            
             CRMWorkshop workshop = _crmworkshop_services.GetCRMWorkshopById(id);
            string image_path = domian_name + "/Media/";

            if (workshop != null)
            {
                CRMWorkshopModel view_model = new CRMWorkshopModel();
                view_model.title_tc = workshop.title_tc;
                view_model.title_eng = workshop.title_eng;
                view_model.campaign_code = workshop.campaign_code;
                view_model.status = workshop.status;
                view_model.html_eng = workshop.html_eng;
                view_model.html_tc = workshop.html_tc;
                view_model.publish_type = workshop.publish_type;
                view_model.waiting_list = workshop.waiting_list;
                view_model.close_datetime = workshop.close_datetime;
                view_model.desktop_tc_src = image_path + workshop.img_1;
                view_model.mobile_tc_src = image_path + workshop.img_2;
                view_model.desktop_en_src = image_path + workshop.img_3;
                view_model.mobile_en_src = image_path + workshop.img_4;
                view_model.thumbnail_tc_src = image_path + workshop.thumbnail_tc;
                view_model.thumbnail_en_src = image_path + workshop.thumbnail_en;
                view_model.is_landing = workshop.is_landing == 1 ? true : false;
                view_model.desc_hk = workshop.desc_hk;
                view_model.desc_hk_en = workshop.desc_hk_en;
                view_model.keywords_tc = workshop.keywords_tc;
                view_model.keywords_en = workshop.keywords_en;
                view_model.workshop_theme_items = _option_services.GetSelectListDataByType("workshop_theme");
                if (workshop.theme != null)
                {
                    view_model.selected_workshop_theme = workshop.theme.Split(',').ToList();
                }               
                view_model.workshop_product_items = _option_services.GetSelectListDataByType("workshop_product");
                if (workshop.product != null)
                {
                    view_model.selected_workshop_product = workshop.product.Split(',').ToList();
                }               
                return View(view_model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult CRMWorkshopUpdate(CRMWorkshopModel workshop_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgCRMSessionForm";
            //string upload_image_api = _upload_image_api + "/UploadImgCRMSessionForm";
            string image_path = domian_name + "/Media/";

            CRMWorkshop org_workshop = _crmworkshop_services.GetCRMWorkshopById(workshop_model.id);

            workshop_model.workshop_theme_items = _option_services.GetSelectListDataByType("workshop_theme");
            workshop_model.workshop_product_items = _option_services.GetSelectListDataByType("workshop_product");

            if (ModelState.IsValid)
            {
                ViewBag.Error = false;
                CRMWorkshop workshop = new CRMWorkshop();
                workshop.title_tc = workshop_model.title_tc;
                workshop.title_eng = workshop_model.title_eng;
                workshop.campaign_code = workshop_model.campaign_code;
                workshop.status = workshop_model.status;
                workshop.html_eng = workshop_model.html_eng;
                workshop.html_tc = workshop_model.html_tc;
                workshop.publish_type = workshop_model.publish_type;
                workshop.waiting_list = workshop_model.waiting_list;
                workshop.close_datetime = workshop_model.close_datetime;
                workshop.lastModifiedTime = DateTime.Now;
                workshop.lastModifiedBy = user.id;
                workshop.id = workshop_model.id;
                workshop.img_1 = org_workshop.img_1;
                workshop.img_2 = org_workshop.img_2;
                workshop.img_3 = org_workshop.img_3;
                workshop.img_4 = org_workshop.img_4;
                workshop.thumbnail_tc = org_workshop.thumbnail_tc;
                workshop.thumbnail_en = org_workshop.thumbnail_en;
                workshop.desc_hk = workshop_model.desc_hk;
                workshop.desc_hk_en = workshop_model.desc_hk_en;
                workshop.is_landing = (short)(workshop_model.is_landing ? 1 : 0);
                workshop.theme = workshop_model.selected_workshop_theme == null ? "" : string.Join(",", workshop_model.selected_workshop_theme);
                workshop.product = workshop_model.selected_workshop_product == null ? "" : string.Join(",", workshop_model.selected_workshop_product);
                workshop.keywords_en = workshop_model.keywords_en;
                workshop.keywords_tc = workshop_model.keywords_tc;

                string json = "";
                string img_response = "";
                UploadImageResponse image_src = new UploadImageResponse();



                //workshop.img_1 = _file_util.UploadFiletoPublic(workshop_model.desktop_tc_img, @"\edm_banner\");
                //workshop.img_2 = _file_util.UploadFiletoPublic(workshop_model.mobile_tc_img, @"\edm_banner\");
                //workshop.img_3 = _file_util.UploadFiletoPublic(workshop_model.desktop_en_img, @"\edm_banner\");
                //workshop.img_4 = _file_util.UploadFiletoPublic(workshop_model.mobile_en_img, @"\edm_banner\");
                //workshop.thumbnail_tc = _file_util.UploadFiletoPublic(workshop_model.thumbnail_tc_img, @"\edm_banner\");
                //workshop.thumbnail_en = _file_util.UploadFiletoPublic(workshop_model.thumbnail_en_img, @"\edm_banner\");

                if (workshop_model.desktop_tc_img != null)
                {
                    FilesHelper _file1 = new FilesHelper();
                    string desktop_tc_src = _file1.ConvertToBase64(workshop_model.desktop_tc_img);
                    json = "{\"base64Str\":\"" + desktop_tc_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    workshop.img_1 = image_src.filefordb;
                }


                if (workshop_model.mobile_tc_img != null)
                {
                    FilesHelper _file2 = new FilesHelper();
                    string mobile_tc_src = _file2.ConvertToBase64(workshop_model.mobile_tc_img);
                    json = "{\"base64Str\":\"" + mobile_tc_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    workshop.img_2 = image_src.filefordb;
                }

                if (workshop_model.desktop_en_img != null)
                {
                    FilesHelper _file3 = new FilesHelper();
                    string desktop_en_src = _file3.ConvertToBase64(workshop_model.desktop_en_img);
                    json = "{\"base64Str\":\"" + desktop_en_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    workshop.img_3 = image_src.filefordb;
                }


                if (workshop_model.mobile_en_img != null)
                {
                    FilesHelper _file4 = new FilesHelper();
                    string mobile_en_src = _file4.ConvertToBase64(workshop_model.mobile_en_img);
                    json = "{\"base64Str\":\"" + mobile_en_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    workshop.img_4 = image_src.filefordb;
                }

                if (workshop_model.thumbnail_tc_img != null)
                {
                    FilesHelper _file5 = new FilesHelper();
                    string thumbnail_tc_src = _file5.ConvertToBase64(workshop_model.thumbnail_tc_img);
                    json = "{\"base64Str\":\"" + thumbnail_tc_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    workshop.thumbnail_tc = image_src.filefordb;
                }

                if (workshop_model.thumbnail_en_img != null)
                {
                    FilesHelper _file6 = new FilesHelper();
                    string thumbnail_en_src = _file6.ConvertToBase64(workshop_model.thumbnail_en_img);
                    json = "{\"base64Str\":\"" + thumbnail_en_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    workshop.thumbnail_en = image_src.filefordb;
                }

                workshop_model.desktop_tc_src = image_path + workshop.img_1;
                workshop_model.mobile_tc_src = image_path + workshop.img_2;
                workshop_model.desktop_en_src = image_path + workshop.img_3;
                workshop_model.mobile_en_src = image_path + workshop.img_4;
                workshop_model.thumbnail_tc_src = image_path + workshop.thumbnail_tc;
                workshop_model.thumbnail_en_src = image_path + workshop.thumbnail_en;

                CRMWorkshop result = _crmworkshop_services.UpdateCRMWorkshopById(workshop);
                ViewBag.Message = "Record updated";

                if (workshop.publish_type == "1")
                {
                    string filename_tc = "workshop_" + workshop.id + "_tc.html";
                    string file_name_tc = upload_file_path + @"\Share\" + filename_tc;
                    string redirect_url_tc = domian_name + @"/membership/event_form?id=" + workshop.id + @"&lang=hk";
                    string url_tc = domian_name + @"\Media\Share\" + filename_tc;
                    _files_helper.ExportHTML(file_name_tc, workshop.title_tc, workshop.desc_hk, "", url_tc, redirect_url_tc, workshop.keywords_tc);


                    string filename_en = "workshop_" + workshop.id + "_en.html";
                    string file_name_en = upload_file_path + @"\Share\" + filename_en;
                    string redirect_url_en = domian_name + @"/membership/event_form?id=" + workshop.id + @"&lang=hk_en";
                    string url_en = domian_name + @"\Media\Share\" + filename_en;
                    _files_helper.ExportHTML(file_name_en, workshop.title_eng, workshop.desc_hk_en, "", url_en, redirect_url_en, workshop.keywords_en);
                }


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
            return View(workshop_model);
        }


        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult CRMWorkShopUpdateDisplayOrder(SwapDisplayOder model)
        {
            CRMWorkshop org_record = _crmworkshop_services.GetCRMWorkshopById(model.org_id);
            CRMWorkshop swap_record = _crmworkshop_services.GetCRMWorkshopById(model.swap_id);

            if (org_record != null && swap_record != null)
            {
                int org_sort_order = org_record.sort_order;
                org_record.sort_order = swap_record.sort_order;
                swap_record.sort_order = org_sort_order;
                CRMWorkshop result1 = _crmworkshop_services.UpdateCRMWorkshopById(org_record);
                CRMWorkshop result2 = _crmworkshop_services.UpdateCRMWorkshopById(swap_record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [CustomAttribte("Delete")]
        public ActionResult CRMWorkshopDelete(CRMWorkshop model)
        {
            int result = _crmworkshop_services.DeleteCRMWorkshopById(model.id);
            if (result > 0)
            {
                return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, responseText = "delete workshop failure" }, JsonRequestBehavior.AllowGet);
            }
        }

        [CustomAttribte("Read")]
        public ActionResult CRMWorkshopDetailList(int workshop_id = 0)
        {

            CRMWorkshopDetailListViewModel model = new CRMWorkshopDetailListViewModel();
            CRMWorkshop workshop = _crmworkshop_services.GetCRMWorkshopById(workshop_id);
            if (workshop_id > 0)
            {
                List<CRMWorkshopDetailViewModel> lstWorkshop = _crmworkshop_services.GetWorkshopDetailById(workshop_id);
                model.title = workshop.title_tc;
                List<location> lst_location = _location_services.GetLocationByType("worskhop_center");   
                model.lstLocation = lst_location;
                model.lstWorkshopDetail = lstWorkshop;
                model.selectedLstWorkshopDetail = lstWorkshop;
            }

            return View("CRMWorkshopDetailList", model);
        }


        [HttpPost]
        [CustomAttribte("Read")]
        public ActionResult CRMWorkshopDetailList(int workshop_id, int location_id, string date)
        {

            CRMWorkshopDetailListViewModel model = new CRMWorkshopDetailListViewModel();
            CRMWorkshop workshop = _crmworkshop_services.GetCRMWorkshopById(workshop_id);
            if (workshop_id > 0)
            {
                List<CRMWorkshopDetailViewModel> allLstWorkshop = _crmworkshop_services.GetWorkshopDetailById(workshop_id);
                List<CRMWorkshopDetailViewModel> lstWorkshop = _crmworkshop_services.SearchWorkshopDetail(workshop_id, location_id, date);
                model.title = workshop.title_tc;
                List<location> lst_location = _location_services.GetLocationByType("education_center");
                model.lstLocation = lst_location;
                model.selectedLstWorkshopDetail = lstWorkshop;
                model.lstWorkshopDetail = allLstWorkshop;
            }

            return View("CRMWorkshopDetailList", model);
        }



        //public ActionResult CRMWorkshopDetailCreate(int workshop_id)
        //{
        //    CRMWorkshop crm_workshop = _services.GetCRMWorkshopById(workshop_id);
        //    if(crm_workshop == null)
        //    {
        //        return RedirectToAction("Index");
        //    }


        //    ViewBag.workshop_id = workshop_id;
        //    return View(model);
        //}


        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult CRMWorkshopDetailCreate(CRMWorkshopDetail model)
        {
            bool isSuccess = false;
            string error_message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgWithFileName";
            //string upload_image_api = _upload_image_api + "/UploadImgWithFileName";
            try
            {
                if (ModelState.IsValid)
                {
                    CRMWorkshopDetail timeslot = _crmworkshop_services.GetDuplicatedTimeslot(model.timeslot, model.date.Date, model.location_id,model.workshop_id);
                    if (timeslot != null)
                    {
                        isSuccess = false;
                        error_message = "duplicated time slot";
                        return Json(new { success = isSuccess, responseText = error_message }, JsonRequestBehavior.AllowGet);
                    }
                    isSuccess = true;
                    model.seat_remain = model.quota;
                    model.lastModifiedTime = DateTime.Now;
                    model.lastModifiedBy = user.id;

                    QRCodeHelper _qr_code = new QRCodeHelper();
                    string qr_code = Guid.NewGuid().ToString().Replace("-", "").ToUpper();
                    string qr_code_path = System.Configuration.ConfigurationManager.AppSettings["API_SAVEFOLDER_MEDIA"].ToString() + @"/QRcode/";

                    CRMWorkshop workshop = _crmworkshop_services.GetCRMWorkshopById(model.workshop_id);
                    string qrContent = domian_name + @"/membership/event_form?workshop_code=" + qr_code;
                    //string qrContent = domian_name + @"/membership/event_form?workshop_code=" + qr_code + "&code=" + workshop.campaign_code;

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
                    model.workshop_code = qr_code;


                    int id = _crmworkshop_services.AddCRMWorkshopDetail(model);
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
            catch(Exception ex)
            {
                return Json(new { success = isSuccess, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [CustomAttribte("Read")]
        public ActionResult GetCRMWorkshopDetailById(int id)
        {
            try
            {
                CRMWorkshopDetail model = _crmworkshop_services.GetWorkshopDetailByDetailId(id);
                return Json(new { success = true, responseText = false,data = model }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        [CustomAttribte("Update")]
        public ActionResult CRMWorkshopDetailUpdateById(CRMWorkshopDetail model)
        {
            bool isSuccess = false;
            string error_message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            try
            {
                if (ModelState.IsValid)
                {
                    int org_quota = _crmworkshop_services.GetWorkshopDetailByDetailId(model.id).quota;

                    int increased_quota = model.quota - org_quota;

                    if (increased_quota > 0)
                    {
                        List<CRMWorkshopEnrollment> lst_enrollment = _crmworkshop_services.GetWaitingListToConfirmList(increased_quota, model.id);
                        foreach (CRMWorkshopEnrollment record in lst_enrollment)
                        {
                            QRCodeHelper _qr_code = new QRCodeHelper();
                            string qr_code = Guid.NewGuid().ToString().Replace("-", "").ToUpper();


                            string upload_image_api =  domian_name + "/offer_reg_api/api/Base/UploadImgWithFileName";
                            //string upload_image_api = "https://hkclubs.local.opentide.com.cn/offer_reg_api/api/Base/UploadImgWithFileName";

                            int qrWidth = 500;
                            int qrHeight = 500;
                            int Margin = 1;

                            string json = "";
                            string img_response = "";
                            FilesHelper _file = new FilesHelper();
                            UploadImageResponse image_src = new UploadImageResponse();
                            Bitmap bitmap_code = _qr_code.SaveQRCodeImage(qr_code, qrWidth, qrHeight, Margin);
                            string base64str_code = _file.BitmapToBase64String(bitmap_code);
                            json = "{\"base64Str\":\"" + base64str_code + "\", \"path\":\"QRCode\",\"filename\":\"" + qr_code + "\"}";
                            img_response = _http_request.posturl_with_response(upload_image_api, json);
                            image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                            record.qr_code = qr_code;
                            record.attend_status = 0;

                            CRMWorkshopEnrollment updated_enrollment = _crmworkshop_services.UpdateCRMEnrollmentById(record);

                            //CRMWorkshopEnrollmentViewModel enrollment_viewmodel = _crmworkshop_services.GetWorkshopEnrollmentViewModelById(record.id);

                            //CRMWorkShopConfirmationMessage confirm_message = new CRMWorkShopConfirmationMessage();
                            //confirm_message.workshop_detail_id = record.workshop_detail_id;
                            //confirm_message.first_name = record.FirstName;
                            //confirm_message.last_name = record.LastName;
                            //confirm_message.phone = record.Phone;
                            //confirm_message.email = record.Email;
                            //confirm_message.qr_code = record.qr_code;
                            //confirm_message.attend_type = 0;
                            //confirm_message.lang = record.Lang;
                            //confirm_message.timeslot = enrollment_viewmodel.timeslot;
                            //confirm_message.title_tc = enrollment_viewmodel.title_tc;
                            //confirm_message.title_en = enrollment_viewmodel.title_en;
                            //confirm_message.course_title_en = enrollment_viewmodel.course_title_en;
                            //confirm_message.course_title_tc = enrollment_viewmodel.course_title_tc;
                            //confirm_message.location_en = enrollment_viewmodel.location_en;
                            //confirm_message.location_tc = enrollment_viewmodel.location_tc;
                            //confirm_message.date = enrollment_viewmodel.date;
                            //confirm_message.google_url = _location_util.GetGoogleMapLink(enrollment_viewmodel.location_id,record.Lang);
                            _crmworkshop_helper.SendWhatsapp(updated_enrollment, 1);
                            _crmworkshop_helper.SendConfirmationEmail(updated_enrollment, 1);
                        }
                    }


                    isSuccess = true;
                    model.lastModifiedTime = DateTime.Now;
                    model.lastModifiedBy = user.id;
                    int result = _crmworkshop_services.UpdateWorkshopByDetailId(model);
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
        public ActionResult CRMWorkshopDetailDelete(CRMWorkshopDetail model)
        {
            CRMWorkshopDetail record = _crmworkshop_services.GetWorkshopDetailByDetailId(model.id);

            if (record != null && record != null)
            {
                record.is_deleted = 1;
                int result = _crmworkshop_services.UpdateWorkshopSeatRemain(record.id);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult CRMWorkShopDetailUpdateDisplayOrder(SwapDisplayOder model)
        {
            CRMWorkshopDetail org_record = _crmworkshop_services.GetWorkshopDetailByDetailId(model.org_id);
            CRMWorkshopDetail swap_record = _crmworkshop_services.GetWorkshopDetailByDetailId(model.swap_id);

            if (org_record != null && swap_record != null)
            {
                int org_sort_order = org_record.sort_order;
                org_record.sort_order = swap_record.sort_order;
                swap_record.sort_order = org_sort_order;
                int result1 = _crmworkshop_services.UpdateWorkshopByDetailId(org_record);
                int result2 = _crmworkshop_services.UpdateWorkshopByDetailId(swap_record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }




        [CustomAttribte("Read")]
        [HttpGet]
        public ActionResult GetCRMWorkshopDetailByWorkShopId(int workshop_id)
        {
            try
            {
                CRMWorkshop workshop = _crmworkshop_services.GetCRMWorkshopById(workshop_id);
                List<CRMWorkshopDetailViewModel> workshop_detail = _crmworkshop_services.GetWorkshopDetailById(workshop_id);
                if (workshop.publish_type != "2")
                {
                    workshop_detail = workshop_detail.Where(x => x.seat_remain > 0 || x.workshop_id == workshop_id).ToList();
                }

                return Json(new { success = true, responseText = false, data = workshop_detail }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpGet]
        [loginAuthorize(Disable = true)]
        public ActionResult GetCRMWorkshopById(int id)
        {
            try
            {
                List<CRMWorkshopDetailViewModel> model = _crmworkshop_services.GetWorkshopDetailById(id);
                return Json(new { success = true, responseText = false, data = model }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }


    }
}

