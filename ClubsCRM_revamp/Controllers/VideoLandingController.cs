using ClubsAPI.Common;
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
    public class VideoLandingController : Controller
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
        private List<SelectListItem> lstPublishType = new List<SelectListItem> {
            new SelectListItem { Text = "All", Value = "100" },
            new SelectListItem { Text = "Public", Value = "1" },
            //new SelectListItem { Text = "Private", Value = "2" },
            new SelectListItem { Text = "Member", Value = "3" },
        };

        // GET: VideoLanding
        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {
            VideoListViewModel model = new VideoListViewModel();
            model.lstStatus = lstStatus;
            model.lstPublishType = lstPublishType;

            if (Session["seach_video_status"] != null && isBack == 1)
            {
                model.title = Session["search_video_title"].ToString();
                model.status = Session["search_video_status"].ToString();
                model.type = (int)Session["search_video_publish_type"];

                List<VideoLanding> lst_video = _landing_services.SearchVideo(model.title, model.status, model.type);
                List<VideoViewModel> videoViewModels = GetVideoViewModels(lst_video);

                model.lstVideo = videoViewModels;
            }

            return View("Index", model);

        }

        [HttpPost]
        [CustomAttribte("Read")]
        public ActionResult Index(VideoListViewModel vm)
        {
            List<VideoLanding> lst_video = _landing_services.SearchVideo(vm.title, vm.status, vm.type);
            List<VideoViewModel> videoViewModels = GetVideoViewModels(lst_video);
            Session["search_video_title"] = vm.title != null ? vm.title : "";
            Session["search_video_status"] = vm.status != null ? vm.status : "100";
            Session["search_publish_type"] = vm.type == 0 ? vm.type : 100;

            vm.lstVideo = videoViewModels;
            vm.lstStatus = lstStatus;
            vm.lstPublishType = lstPublishType;
            return View("Index", vm);
        }

        [CustomAttribte("Create")]
        public ActionResult VideoLandingCreate()
        {
            VideoLandingModel model = new VideoLandingModel();
            model.video_theme_items = _option_services.GetSelectListDataByType("video_theme");
            model.video_product_items = _option_services.GetSelectListDataByType("video_product");

            return View(model);
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult VideoLandingCreate(VideoLandingModel video_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgCRMSessionForm";

            VideoLandingModel model = new VideoLandingModel();
            model.video_theme_items = _option_services.GetSelectListDataByType("video_theme");
            model.video_product_items = _option_services.GetSelectListDataByType("video_product");

            if (ModelState.IsValid)
            {
                VideoLanding video = new VideoLanding();
                video.title_hk = video_model.title_hk;
                video.title_hk_en = video_model.title_hk_en;
                video.url_hk = video_model.url_hk;
                video.url_hk_en = video_model.url_hk_en;
                video.desc_hk = video_model.desc_hk;
                video.desc_hk_en = video_model.desc_hk_en;
                video.html_hk = video_model.html_hk;
                video.html_hk_en = video_model.html_hk_en;
                video.theme = video_model.selected_video_theme == null ? "" : string.Join(",", video_model.selected_video_theme);
                video.product = video_model.selected_video_product == null ? "" : string.Join(",", video_model.selected_video_product);
                video.status = short.Parse(video_model.status);
                video.hashtag = video_model.hashtag;
                video.type = Int32.Parse(video_model.type);
                video.view_no = 0;

                string json = "";
                string img_response = "";
                UploadImageResponse image_src = new UploadImageResponse();

                if (video_model.thumbnail_hk != null)
                {
                    FilesHelper _file1 = new FilesHelper();
                    string thumbnail_src = _file1.ConvertToBase64(video_model.thumbnail_hk);
                    json = "{\"base64Str\":\"" + thumbnail_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    video.thumbnail_hk = "/Media/" + image_src.filefordb;
                }

                if (video_model.thumbnail_hk_en != null)
                {
                    FilesHelper _file1 = new FilesHelper();
                    string thumbnail_src = _file1.ConvertToBase64(video_model.thumbnail_hk_en);
                    json = "{\"base64Str\":\"" + thumbnail_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    video.thumbnail_hk_en = "/Media/" + image_src.filefordb;
                }

                ViewBag.Error = false;
                video.created_by = user.id;
                video.created_datetime = DateTime.Now;
                video.is_deleted = 0;
                int id = _landing_services.AddVideo(video);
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

            return View(model);
        }

        public List<VideoViewModel> GetVideoViewModels(List<VideoLanding> lst_video)
        {
            List<VideoViewModel> videoViewModels = new List<VideoViewModel>();
            foreach (VideoLanding video in lst_video)
            {
                VideoViewModel videoViewModel = new VideoViewModel();
                videoViewModel.id = video.id;
                videoViewModel.title_hk = video.title_hk;
                videoViewModel.title_hk_en = video.title_hk_en;
                videoViewModel.status = video.status;
                videoViewModel.type = video.type;
                videoViewModel.view_no = video.view_no;

                videoViewModels.Add(videoViewModel);
            }

            return videoViewModels;
        }


        [CustomAttribte("Update")]
        public ActionResult VideoLandingUpdate(int id)
        {
            VideoLanding video = _landing_services.GetVideoById(id);

            if (video != null)
            {
                VideoLandingModel view_model = new VideoLandingModel();
                view_model.video_theme_items = _option_services.GetSelectListDataByType("video_theme");
                view_model.video_product_items = _option_services.GetSelectListDataByType("video_product");

                view_model.id = video.id;
                view_model.title_hk = video.title_hk;
                view_model.title_hk_en = video.title_hk_en;
                view_model.url_hk = video.url_hk;
                view_model.url_hk_en = video.url_hk_en;
                view_model.thumbnail_hk_src = domian_name + video.thumbnail_hk;
                view_model.thumbnail_hk_en_src = domian_name + video.thumbnail_hk_en;
                view_model.desc_hk = video.desc_hk;
                view_model.desc_hk_en = video.desc_hk_en;
                view_model.status = video.status.ToString();
                view_model.hashtag = video.hashtag;
                if (!String.IsNullOrEmpty(video.theme))
                {
                    view_model.selected_video_theme = video.theme.Split(',').ToList();
                }
                if (!String.IsNullOrEmpty(video.product))
                {
                    view_model.selected_video_product = video.product.Split(',').ToList();
                }
                view_model.html_hk = video.html_hk;
                view_model.html_hk_en = video.html_hk_en;
                view_model.type = video.type.ToString();

                return View(view_model);
            }
            else
            {
                return RedirectToAction("Index");
            }

        }

        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult VideoLandingUpdate(VideoLandingModel video_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgCRMSessionForm";

            VideoLanding org_video = _landing_services.GetVideoById(video_model.id);

            video_model.video_theme_items = _option_services.GetSelectListDataByType("video_theme");
            video_model.video_product_items = _option_services.GetSelectListDataByType("video_product");

            if (ModelState.IsValid)
            {
                ViewBag.Error = false;
                VideoLanding video = new VideoLanding();
                video.id = video_model.id;
                video.title_hk = video_model.title_hk;
                video.title_hk_en = video_model.title_hk_en;
                video.url_hk = video_model.url_hk;
                video.url_hk_en = video_model.url_hk_en;
                video.desc_hk = video_model.desc_hk;
                video.desc_hk_en = video_model.desc_hk_en;
                video.html_hk = video_model.html_hk;
                video.html_hk_en = video_model.html_hk_en;
                video.theme = video_model.selected_video_theme == null ? "" : string.Join(",", video_model.selected_video_theme);
                video.product = video_model.selected_video_product == null ? "" : string.Join(",", video_model.selected_video_product);
                video.status = short.Parse(video_model.status);
                video.hashtag = video_model.hashtag;
                video.type = Int32.Parse(video_model.type);
                video.thumbnail_hk = org_video.thumbnail_hk;
                video.thumbnail_hk_en = org_video.thumbnail_hk_en;
                video.updated_by = user.id;
                video.updated_datetime = DateTime.Now;
                video.created_by = org_video.created_by;
                video.created_datetime = org_video.created_datetime;

                string json = "";
                string img_response = "";
                UploadImageResponse image_src = new UploadImageResponse();

                if (video_model.thumbnail_hk != null)
                {
                    FilesHelper _file1 = new FilesHelper();
                    string thumbnail_src = _file1.ConvertToBase64(video_model.thumbnail_hk);
                    json = "{\"base64Str\":\"" + thumbnail_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    video.thumbnail_hk = "/Media/" + image_src.filefordb;
                }

                if (video_model.thumbnail_hk_en != null)
                {
                    FilesHelper _file1 = new FilesHelper();
                    string thumbnail_en_src = _file1.ConvertToBase64(video_model.thumbnail_hk_en);
                    json = "{\"base64Str\":\"" + thumbnail_en_src + "\", \"path\":\"edm_banner\"}";
                    img_response = _http_request.posturl_with_response(upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    video.thumbnail_hk_en = "/Media/" + image_src.filefordb;
                }

                video_model.thumbnail_hk_src = domian_name + video.thumbnail_hk;
                video_model.thumbnail_hk_en_src = domian_name + video.thumbnail_hk_en;

                VideoLanding result = _landing_services.UpdateVideoById(video);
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
            return View(video_model);

        }


        [CustomAttribte("Delete")]
        [HttpPost]
        public ActionResult VideoLandingDelete(VideoViewModel video)
        {
            systemUser user = (systemUser)HttpContext.Session["User"];
            VideoLanding delete_video = _landing_services.GetVideoById(video.id);
            if (delete_video != null)
            {
                delete_video.is_deleted = 1;
                delete_video.deleted_by = user.id;
                delete_video.deleted_datetime = DateTime.Now;
                bool result = _landing_services.DeleteVideoById(delete_video);
            }

            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);

        }


    }
}