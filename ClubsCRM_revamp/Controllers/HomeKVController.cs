using ClubsAPI.Common;
using ClubsCRM.Model.Model;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication.Common;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class HomeKVController : Controller
    {
        private HomeLandingSevices _landing_services = new HomeLandingSevices();
        private OptionServices _option_services = new OptionServices();
        private HTTPRequest _http_request = new HTTPRequest();
        private string domian_name = ConfigurationManager.AppSettings["domain_name"].ToString();

        private List<SelectListItem> lstStatus = new List<SelectListItem> {
            new SelectListItem { Text = "All", Value = "100"},
            new SelectListItem { Text = "Enable", Value = "1" },
            new SelectListItem { Text = "Disable", Value = "0" },
        };


        // GET: VideoLanding
        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {
            HomeKVListViewModel model = new HomeKVListViewModel();
            model.lstStatus = lstStatus;

            if (Session["search_kv_status"] != null && isBack == 1)
            {
                model.desc = Session["search_kv_desc"].ToString();
                model.status = Session["search_kv_status"].ToString();

                List<HomeLanding> lst_home_kv = _landing_services.SearchHomeKV(model.desc, model.status);
                List<HomeKVViewModel> HomeKVViewModels = GetHomeKVViewModels(lst_home_kv);

                model.lstHomeKV = HomeKVViewModels;
            }

            return View("Index", model);

        }

        [HttpPost]
        [CustomAttribte("Read")]
        public ActionResult Index(HomeKVListViewModel vm)
        {
            List<HomeLanding> lst_home_kv = _landing_services.SearchHomeKV(vm.desc, vm.status);
            List<HomeKVViewModel> HomeKVViewModels = GetHomeKVViewModels(lst_home_kv);
            Session["search_kv_desc"] = vm.desc != null ? vm.desc : "";
            Session["search_kv_status"] = vm.status != null ? vm.status : "100";

            vm.lstHomeKV = HomeKVViewModels;
            vm.lstStatus = lstStatus;
            return View("Index", vm);
        }

        [CustomAttribte("Create")]
        public ActionResult HomeKVCreate()
        {
           HomeKVViewModel model = new HomeKVViewModel();
            return View(model);
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult HomeKVCreate(HomeKVViewModel kv_view_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgCRMSessionForm";

            if (ModelState.IsValid)
            {
                HomeLanding home_kv = new HomeLanding();
                home_kv.desc_hk = kv_view_model.desc_hk;
                home_kv.desc_hk_en = kv_view_model.desc_hk_en;
                home_kv.url_hk = kv_view_model.url_hk;
                home_kv.url_hk_en = kv_view_model.url_hk_en;
                home_kv.status = kv_view_model.status;


                string json = "";
                string img_response = "";
                UploadImageResponse image_src = new UploadImageResponse();

                if (kv_view_model.desktop_img_hk != null)
                {
                    FilesHelper _file1 = new FilesHelper();
                    string desktop_tc_src = _file1.ConvertToBase64(kv_view_model.desktop_img_hk);
                    json = "{\"base64Str\":\"" + desktop_tc_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);
                    home_kv.desktop_img_hk = "/Media/" + image_src.filefordb;
                }

                if (kv_view_model.desktop_img_hk_en != null)
                {
                    FilesHelper _file2 = new FilesHelper();
                    string desktop_en_src = _file2.ConvertToBase64(kv_view_model.desktop_img_hk_en);
                    json = "{\"base64Str\":\"" + desktop_en_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    home_kv.desktop_img_hk_en = "/Media/" + image_src.filefordb;
                }

                if (kv_view_model.mobile_hk != null)
                {
                    FilesHelper _file3 = new FilesHelper();
                    string mobile_tc_src = _file3.ConvertToBase64(kv_view_model.mobile_hk);
                    json = "{\"base64Str\":\"" + mobile_tc_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    home_kv.mobile_hk = "/Media/" + image_src.filefordb;
                }


                if (kv_view_model.mobile_hk_en != null)
                {
                    FilesHelper _file4 = new FilesHelper();
                    string mobile_en_src = _file4.ConvertToBase64(kv_view_model.mobile_hk_en);
                    json = "{\"base64Str\":\"" + mobile_en_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    home_kv.mobile_hk_en = "/Media/" + image_src.filefordb;
                }

                ViewBag.Error = false;
                home_kv.created_by = user.id;
                home_kv.created_datetime = DateTime.Now;
                home_kv.is_deleted = 0;
                int id = _landing_services.CreateHomeKV(home_kv);
                ViewBag.Message = "Record created";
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

            return View(kv_view_model);
        }

        public List<HomeKVViewModel> GetHomeKVViewModels(List<HomeLanding> lst_home_kv)
        {
            List<HomeKVViewModel> HomeKVViewModels = new List<HomeKVViewModel>();
            for (int iCounter = 0; iCounter < lst_home_kv.Count; iCounter ++)
            {
                HomeKVViewModel HomeKVViewModel = new HomeKVViewModel();
                HomeKVViewModel.id = lst_home_kv[iCounter].id;
                HomeKVViewModel.desc_hk = lst_home_kv[iCounter].desc_hk;
                HomeKVViewModel.desc_hk_en = lst_home_kv[iCounter].desc_hk_en;
                HomeKVViewModel.url_hk = lst_home_kv[iCounter].url_hk;
                HomeKVViewModel.url_hk_en = lst_home_kv[iCounter].url_hk_en;
                HomeKVViewModel.desktop_img_hk_src = lst_home_kv[iCounter].desktop_img_hk;
                HomeKVViewModel.desktop_img_hk_en_src = lst_home_kv[iCounter].desktop_img_hk_en;
                HomeKVViewModel.mobile_hk_src = lst_home_kv[iCounter].mobile_hk;
                HomeKVViewModel.mobile_hk_en_src = lst_home_kv[iCounter].mobile_hk_en;
                HomeKVViewModel.status = lst_home_kv[iCounter].status;

                if (lst_home_kv[iCounter].status == 1)
                {
                    if (iCounter > 0)
                    {
                        HomeKVViewModel.pre_id = lst_home_kv[iCounter - 1].id;
                    }

                    if (iCounter < lst_home_kv.Count - 1)
                    {
                        HomeKVViewModel.next_id = lst_home_kv[iCounter + 1].id;
                    }
                }


                HomeKVViewModels.Add(HomeKVViewModel);
            }

            return HomeKVViewModels;
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult UpdateDisplayOrder(SwapDisplayOder model)
        {
            HomeLanding org_record = _landing_services.GetHomKVById(model.org_id);
            HomeLanding swap_record = _landing_services.GetHomKVById(model.swap_id);

            if (org_record != null && swap_record != null)
            {
                int org_sort_order = org_record.display_order;
                org_record.display_order = swap_record.display_order;
                swap_record.display_order = org_sort_order;
                HomeLanding result1 = _landing_services.UpdateHomeKVById(org_record);
                HomeLanding result2 = _landing_services.UpdateHomeKVById(swap_record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }

        [CustomAttribte("Update")]
        public ActionResult HomeKVUpdate(int id)
        {
            HomeLanding home_kv = _landing_services.GetHomKVById(id);

            if (home_kv != null)
            {
                HomeKVViewModel view_model = new HomeKVViewModel();

                view_model.id = home_kv.id;
                view_model.desc_hk = home_kv.desc_hk;
                view_model.desc_hk_en = home_kv.desc_hk_en;
                view_model.url_hk = home_kv.url_hk;
                view_model.url_hk_en = home_kv.url_hk_en;
                view_model.desktop_img_hk_src = domian_name + home_kv.desktop_img_hk;
                view_model.desktop_img_hk_en_src = domian_name + home_kv.desktop_img_hk_en;
                view_model.mobile_hk_src = domian_name + home_kv.mobile_hk;
                view_model.mobile_hk_en_src = domian_name + home_kv.mobile_hk_en;
                view_model.status = home_kv.status;

                return View(view_model);
            }
            else
            {
                return RedirectToAction("Index");
            }

        }

        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult HomeKVUpdate(HomeKVViewModel kv_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgCRMSessionForm";

            HomeLanding org_home_kv = _landing_services.GetHomKVById(kv_model.id);


            if (ModelState.IsValid)
            {
                ViewBag.Error = false;
                HomeLanding home_kv = new HomeLanding();
                home_kv.id = kv_model.id;
                home_kv.desc_hk = kv_model.desc_hk;
                home_kv.desc_hk_en = kv_model.desc_hk_en;
                home_kv.url_hk = kv_model.url_hk;
                home_kv.url_hk_en = kv_model.url_hk_en;
                home_kv.status = kv_model.status;
                home_kv.desktop_img_hk = org_home_kv.desktop_img_hk;
                home_kv.desktop_img_hk_en = org_home_kv.desktop_img_hk_en;
                home_kv.mobile_hk = org_home_kv.mobile_hk;
                home_kv.mobile_hk_en = org_home_kv.mobile_hk_en;
                home_kv.updated_by = user.id;
                home_kv.updated_datetime = DateTime.Now;
                home_kv.created_by = org_home_kv.created_by;
                home_kv.created_datetime = org_home_kv.created_datetime;

                string json = "";
                string img_response = "";
                UploadImageResponse image_src = new UploadImageResponse();

                if (kv_model.desktop_img_hk != null)
                {
                    FilesHelper _file1 = new FilesHelper();
                    string desktop_hk_src = _file1.ConvertToBase64(kv_model.desktop_img_hk);
                    json = "{\"base64Str\":\"" + desktop_hk_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    home_kv.desktop_img_hk = "/Media/" + image_src.filefordb;
                }

                if (kv_model.desktop_img_hk_en != null)
                {
                    FilesHelper _file2 = new FilesHelper();
                    string desktop_hk_en_src = _file2.ConvertToBase64(kv_model.desktop_img_hk_en);
                    json = "{\"base64Str\":\"" + desktop_hk_en_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    home_kv.desktop_img_hk_en = "/Media/" + image_src.filefordb;
                }

                if (kv_model.mobile_hk != null)
                {
                    FilesHelper _file3 = new FilesHelper();
                    string mobile_hk_src = _file3.ConvertToBase64(kv_model.mobile_hk);
                    json = "{\"base64Str\":\"" + mobile_hk_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    home_kv.mobile_hk = "/Media/" + image_src.filefordb;
                }

                if (kv_model.mobile_hk_en != null)
                {
                    FilesHelper _file4 = new FilesHelper();
                    string mobile_hk_en_src = _file4.ConvertToBase64(kv_model.mobile_hk_en);
                    json = "{\"base64Str\":\"" + mobile_hk_en_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    home_kv.mobile_hk_en = "/Media/" + image_src.filefordb;
                }

                kv_model.desktop_img_hk_src = domian_name + home_kv.desktop_img_hk;
                kv_model.desktop_img_hk_en_src = domian_name + home_kv.desktop_img_hk_en;
                kv_model.mobile_hk_src = domian_name + home_kv.mobile_hk;
                kv_model.mobile_hk_en_src = domian_name + home_kv.mobile_hk_en;

                HomeLanding result = _landing_services.UpdateHomeKVById(home_kv);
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
            return View(kv_model);

        }


        [CustomAttribte("Delete")]
        [HttpPost]
        public ActionResult DeleteRecord(HomeKVViewModel model)
        {
            systemUser user = (systemUser)HttpContext.Session["User"];
            HomeLanding delete_kv = _landing_services.GetHomKVById(model.id);
            if (delete_kv != null)
            {
                delete_kv.is_deleted = 1;
                delete_kv.deleted_by = user.id;
                delete_kv.deleted_datetime = DateTime.Now;
                bool result = _landing_services.DeletHomeKvById(delete_kv);
            }

            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);

        }


    }
}