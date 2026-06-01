using ClubsAPI.Common;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Services.services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication.Common;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class BlogLandingController : BaseController
    {
        private HomeLandingSevices _landing_services = new HomeLandingSevices();
        private TrainerServices _trainer_services = new TrainerServices();

        private List<SelectListItem> lstStatus = new List<SelectListItem> {
            new SelectListItem { Text = "All", Value = "100"},
            new SelectListItem { Text = "Enable", Value = "1" },
            new SelectListItem { Text = "Disable", Value = "0" },
        };

        // GET: BlogLanding
        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {
            BlogListViewModel model = new BlogListViewModel();
            model.lstStatus = lstStatus;

            if (Session["search_blog_title"] != null && isBack == 1)
            {
                model.title = Session["search_blog_title"].ToString();
                model.status = Session["search_blog_status"].ToString();

                List<BlogLanding> lst_blog = _landing_services.SearchBlog(model.title, model.status);
                List<BlogViewModel> blogViewModels = GetBlogViewModels(lst_blog);

                model.lstBlog = blogViewModels;
            }

            return View("Index", model);
        }

        [HttpPost]
        [CustomAttribte("Read")]
        public ActionResult Index(BlogListViewModel vm)
        {
            List<BlogLanding> lst_blog = _landing_services.SearchBlog(vm.title, vm.status);
            List<BlogViewModel> blogViewModels = GetBlogViewModels(lst_blog);
            Session["search_blog_title"] = vm.title != null ? vm.title : "";
            Session["search_blog_status"] = vm.status != null ? vm.status : "100";
            vm.lstBlog = blogViewModels;
            vm.lstStatus = lstStatus;

            return View("Index", vm);
        }

        [CustomAttribte("Create")]
        public ActionResult BlogLandingCreate()
        {
            BlogLandingModel model = new BlogLandingModel();
            model.blog_theme_items = _option_services.GetSelectListDataByType("blog_theme");
            model.blog_product_items = _option_services.GetSelectListDataByType("blog_product");
            model.blog_trainers = _trainer_services.GetTrainerSelectList();

            return View(model);
        }

        [HttpPost, ValidateInput(false)]
        [CustomAttribte("Create")]
        public ActionResult BlogLandingCreate(BlogLandingModel blog_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgCRMSessionForm";

            BlogLandingModel model = new BlogLandingModel();
            model.blog_theme_items = _option_services.GetSelectListDataByType("blog_theme");
            model.blog_product_items = _option_services.GetSelectListDataByType("blog_product");
            model.blog_trainers = _trainer_services.GetTrainerSelectList();

            if (ModelState.IsValid)
            {
                BlogLanding blog = new BlogLanding();
                blog.title_hk = blog_model.title_hk;
                blog.title_hk_en = blog_model.title_hk_en;
                blog.desc_hk = blog_model.desc_hk;
                blog.desc_hk_en = blog_model.desc_hk_en;
                //blog.html_hk = HttpUtility.HtmlEncode(blog_model.html_hk);
                //blog.html_hk_en = HttpUtility.HtmlEncode(blog_model.html_hk_en);
                //blog.html_hk = blog_model.html_hk;
                //blog.html_hk_en = blog_model.html_hk_en;
                if (!String.IsNullOrEmpty(blog_model.html_hk))
                {
                    blog.html_hk = string.Join(" ", blog_model.html_hk.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(blog_model.html_hk_en))
                {
                    blog.html_hk_en = string.Join(" ", blog_model.html_hk_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }
                blog.status = short.Parse(blog_model.status);
                blog.theme = blog_model.selected_blog_theme == null ? "" : string.Join(",", blog_model.selected_blog_theme);
                blog.product = blog_model.selected_blog_product == null ? "" : string.Join(",", blog_model.selected_blog_product);
                blog.hashtag = blog_model.hashtag;
                blog.trainer_id = Int32.Parse(blog_model.selected_trainer_id);
                blog.keywords_tc = blog_model.keywords_tc;
                blog.keywords_en = blog_model.keywords_en;
                blog.view_no = 0;

                string json = "";
                string img_response = "";
                UploadImageResponse image_src = new UploadImageResponse();


                //if (file != null && file.ContentLength > 0)
                //{
                //    strNewName = _string_util.rename(DateTime.Now.ToString()).Substring(0, 10);
                //    var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
                //    string[] f = file.FileName.ToLower().Split('.');
                //    strNewName = strToken + "." + f[f.Length - 1];
                //    // Specify the directory where you want to save the file
                //    string uploadDirectory = upload_file_path + @"\edm_banner\";

                //    // Create a unique file name to avoid overwriting
                //    string filePath = Path.Combine(uploadDirectory, strNewName);

                //    // Save the file
                //    file.SaveAs(filePath);

                //    // Optionally return a success message or perform additional actions
                //    Console.WriteLine("File uploaded successfully to: " + filePath);

                //    strNewName = domian_name + @"\Media\edm_banner\" + strNewName;
                //}

                if (blog_model.thumbnail_hk != null)
                {
                    //FilesHelper _file1 = new FilesHelper();
                    //string thumbnail_src = _file1.ConvertToBase64(blog_model.thumbnail_hk);
                    //json = "{\"base64Str\":\"" + thumbnail_src + "\", \"path\":\"edm_banner\"}";
                    //img_response = _http_request.posturl_with_response(upload_image_api, json);
                    //image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);
                    //thumbnail_src = @"\Media\edm_banner\" + thumbnail_src;

                    string thumbnail_src = _string_util.rename(DateTime.Now.ToString()).Substring(0, 10);
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + thumbnail_src;
                    string[] f = blog_model.thumbnail_hk.FileName.ToLower().Split('.');
                    thumbnail_src = strToken + "." + f[f.Length - 1];
                    // Specify the directory where you want to save the file
                    string uploadDirectory = upload_file_path + @"\edm_banner\";

                    // Create a unique file name to avoid overwriting
                    string filePath = Path.Combine(uploadDirectory, thumbnail_src);

                    // Save the file
                    blog_model.thumbnail_hk.SaveAs(filePath);

                    blog.thumbnail_hk = @"\Media\edm_banner\" + thumbnail_src;
                }

                if (blog_model.thumbnail_hk_en != null)
                {
                    //FilesHelper _file1 = new FilesHelper();
                    //string thumbnail_src = _file1.ConvertToBase64(blog_model.thumbnail_hk_en);
                    //json = "{\"base64Str\":\"" + thumbnail_src + "\", \"path\":\"edm_banner\"}";
                    //img_response = _http_request.posturl_with_response(upload_image_api, json);
                    //image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);


                    string thumbnail_src = _string_util.rename(DateTime.Now.AddMinutes(1).ToString()).Substring(0, 10);
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + thumbnail_src;
                    string[] f = blog_model.thumbnail_hk_en.FileName.ToLower().Split('.');
                    thumbnail_src = strToken + "." + f[f.Length - 1];
                    // Specify the directory where you want to save the file
                    string uploadDirectory = upload_file_path + @"\edm_banner\";

                    // Create a unique file name to avoid overwriting
                    string filePath = Path.Combine(uploadDirectory, thumbnail_src);
                    // Save the file
                    blog_model.thumbnail_hk_en.SaveAs(filePath);

                    blog.thumbnail_hk_en = @"\Media\edm_banner\" + thumbnail_src;
                }
                if (blog_model.kv_hk != null)
                {
                    //FilesHelper _file1 = new FilesHelper();
                    //string kv_src = _file1.ConvertToBase64(blog_model.kv_hk);
                    //json = "{\"base64Str\":\"" + kv_src + "\", \"path\":\"edm_banner\"}";
                    //img_response = _http_request.posturl_with_response(upload_image_api, json);
                    //image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);



                    string kv_src = _string_util.rename(DateTime.Now.AddMinutes(2).ToString()).Substring(0, 10);
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + kv_src;
                    string[] f = blog_model.kv_hk.FileName.ToLower().Split('.');
                    kv_src = strToken + "." + f[f.Length - 1];
                    // Specify the directory where you want to save the file
                    string uploadDirectory = upload_file_path + @"\edm_banner\";

                    // Create a unique file name to avoid overwriting
                    string filePath = Path.Combine(uploadDirectory, kv_src);
                    // Save the file
                    blog_model.kv_hk.SaveAs(filePath);

                    blog.kv_hk = @"\Media\edm_banner\" + kv_src;
                }

                if (blog_model.kv_hk_en != null)
                {
                    //FilesHelper _file1 = new FilesHelper();
                    //string kv_src = _file1.ConvertToBase64(blog_model.kv_hk_en);
                    //json = "{\"base64Str\":\"" + kv_src + "\", \"path\":\"edm_banner\"}";
                    //img_response = _http_request.posturl_with_response(upload_image_api, json);
                    //image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);


                    string kv_src = _string_util.rename(DateTime.Now.AddMinutes(3).ToString()).Substring(0, 10);
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + kv_src;
                    string[] f = blog_model.kv_hk_en.FileName.ToLower().Split('.');
                    kv_src = strToken + "." + f[f.Length - 1];
                    // Specify the directory where you want to save the file
                    string uploadDirectory = upload_file_path + @"\edm_banner\";

                    // Create a unique file name to avoid overwriting
                    string filePath = Path.Combine(uploadDirectory, kv_src);
                    // Save the file
                    blog_model.kv_hk_en.SaveAs(filePath);

                    blog.kv_hk_en = @"\Media\edm_banner\" + kv_src;
                }

                ViewBag.Error = false;
                blog.created_by = user.id;
                blog.created_datetime = DateTime.Now;
                blog.is_deleted = 0;
                int id = _landing_services.AddBlog(blog);

                string filename_tc = "blog_" + blog_model.id + "_tc.html";
                string file_name_tc = upload_file_path + @"\Share\" + filename_tc;
                string redirect_url_tc = domian_name + @"/membership/blog_article?blog_id=" + blog_model.id + @"&lang=hk";
                string url_tc = domian_name + @"\Media\Share\" + filename_tc;
                _files_helper.ExportHTML(file_name_tc, blog.title_hk, blog.desc_hk, "", url_tc, redirect_url_tc, blog.keywords_tc);


                string filename_en = "blog_" + blog_model.id + "_en.html";
                string file_name_en = upload_file_path + @"\Share\" + filename_en;
                string redirect_url_en = domian_name + @"/membership/blog_article?blog_id=" + blog_model.id + @"&lang=hk_en";
                string url_en = domian_name + @"\Media\Share\" + filename_en;
                _files_helper.ExportHTML(file_name_en, blog.title_hk_en, blog.desc_hk_en, "", url_en, redirect_url_en, blog.keywords_en);

                ViewBag.Message = "Record created";
                ModelState.Clear();

            }
            //else
            //{
            //    var errorMessages = ModelState.Values.SelectMany(v => v.Errors)
            //                         .Select(e => e.ErrorMessage)
            //                         .ToList();
            //    foreach (var errorMessage in errorMessages)
            //    {
            //        ViewBag.Message = ViewBag.Message + errorMessage + "<br />";
            //    }
            //}

            return View(model);

        }


        [HttpPost]
        [CustomAttribte("Read")]
        public ActionResult UploadImage(HttpPostedFileBase upload, string CKEditorFuncNum)
        {
            //if (upload != null && upload.ContentLength > 0)
            //{
            //    var fileName = Path.GetFileName(upload.FileName);
            //    var path = Path.Combine(Server.MapPath("~/UploadedImages/"), fileName);
            //    upload.SaveAs(path);

            //    // Return the URL of the uploaded image
            //    var url = Url.Content("~/UploadedImages/" + fileName);
            //    return Json(new { uploaded = 1, url = url });
            //}
            //return Json(new { uploaded = 0 });
            var strNewName = "";
            strNewName = _string_util.rename(DateTime.Now.ToString()).Substring(0, 10);
            var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
            string[] f = upload.FileName.ToLower().Split('.');
            strNewName = strToken + "." + f[f.Length - 1];
            // Specify the directory where you want to save the file
            string uploadDirectory = upload_file_path + @"\edm_banner\";

            // Create a unique file name to avoid overwriting
            string filePath = Path.Combine(uploadDirectory, strNewName);

            // Save the file
            upload.SaveAs(filePath);

            // Optionally return a success message or perform additional actions
            Console.WriteLine("File uploaded successfully to: " + filePath);

            strNewName = domian_name + @"/Media/edm_banner/" + strNewName;


            return Content($"<script type='text/javascript'>window.parent.CKEDITOR.tools.callFunction({CKEditorFuncNum}, '{strNewName}', '');</script>");
            //return Json(new { uploaded = 1, url = strNewName });
        }



        [CustomAttribte("Read")]
        public ActionResult BlogLandingUpdate(int id)
        {
            BlogLanding blog = _landing_services.GetAllBlogById(id);

            if (blog != null)
            {
                BlogLandingModel view_model = new BlogLandingModel();
                view_model.blog_theme_items = _option_services.GetSelectListDataByType("blog_theme");
                view_model.blog_product_items = _option_services.GetSelectListDataByType("blog_product");
                view_model.blog_trainers = _trainer_services.GetTrainerSelectList();

                view_model.id = blog.id;
                view_model.title_hk = blog.title_hk;
                view_model.title_hk_en = blog.title_hk_en;
                view_model.thumbnail_hk_src = domian_name + blog.thumbnail_hk;
                view_model.thumbnail_hk_en_src = domian_name + blog.thumbnail_hk_en;
                view_model.desc_hk = blog.desc_hk;
                view_model.desc_hk_en = blog.desc_hk_en;
                view_model.keywords_tc = blog.keywords_tc;
                view_model.keywords_en = blog.keywords_en;

                if (blog.id < 45)
                {
                    if (!String.IsNullOrEmpty(blog.html_hk))
                    {
                        view_model.html_hk = string.Join(" ", blog.html_hk.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                    }

                    if (!String.IsNullOrEmpty(blog.html_hk_en))
                    {
                        view_model.html_hk_en = string.Join(" ", blog.html_hk_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                    }
                }
                else
                {
                    view_model.html_hk = blog.html_hk;
                    view_model.html_hk_en = blog.html_hk_en;
                }

                view_model.status = blog.status.ToString();
                view_model.hashtag = blog.hashtag;
                view_model.selected_trainer_id = blog.trainer_id.ToString();
                if (!String.IsNullOrEmpty(blog.theme))
                {
                    view_model.selected_blog_theme = blog.theme.Split(',').ToList();
                }
                if (!String.IsNullOrEmpty(blog.product))
                {
                    view_model.selected_blog_product = blog.product.Split(',').ToList();
                }

                if (String.IsNullOrEmpty(blog.kv_hk))
                {
                    view_model.kv_hk_src = "";
                }
                else
                {
                    view_model.kv_hk_src = domian_name + blog.kv_hk;
                }

                if (String.IsNullOrEmpty(blog.kv_hk_en))
                {
                    view_model.kv_hk_en_src = "";
                }
                else
                {
                    view_model.kv_hk_en_src = domian_name + blog.kv_hk_en;
                }

                return View(view_model);

            }
            else
            {
                return RedirectToAction("Index");
            }
        }



        [CustomAttribte("Read")]
        public ActionResult BlogPreview(int id,string lang)
        {
            BlogLanding blog = _landing_services.GetAllBlogById(id);
            string html = "";

            if (blog != null)
            {
                BlogPreview view_model = new BlogPreview();

                if (blog.id < 45)
                {
                    if (!String.IsNullOrEmpty(blog.html_hk))
                    {
                        blog.html_hk = string.Join(" ", blog.html_hk.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                    }

                    if (!String.IsNullOrEmpty(blog.html_hk_en))
                    {
                        blog.html_hk_en = string.Join(" ", blog.html_hk_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                    }
                }

             
               if(lang == "en")
                {
                    view_model.html = blog.html_hk_en;
                }
               else
                {
                    view_model.html = blog.html_hk;
                }

                return View(view_model);

            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ValidateInput(false)]
        [CustomAttribte("Update")]
        public ActionResult BlogLandingUpdate(BlogLandingModel blog_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgCRMSessionForm";

            BlogLanding org_blog = _landing_services.GetAllBlogById(blog_model.id);

            blog_model.blog_theme_items = _option_services.GetSelectListDataByType("blog_theme");
            blog_model.blog_product_items = _option_services.GetSelectListDataByType("blog_product");
            blog_model.blog_trainers = _trainer_services.GetTrainerSelectList();


            if (ModelState["thumbnail_hk"] != null)
            {
                ModelState["thumbnail_hk"].Errors.Clear();
            }

            if (ModelState["thumbnail_hk_en"] != null)
            {
                ModelState["thumbnail_hk_en"].Errors.Clear();
            }



            if (ModelState.IsValid)
            {

                ViewBag.Error = false;
                BlogLanding blog = new BlogLanding();


                if(!String.IsNullOrEmpty(blog_model.html_hk))
                {
                    blog_model.html_hk = string.Join(" ", blog_model.html_hk.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(blog_model.html_hk_en))
                {
                    blog_model.html_hk_en = string.Join(" ", blog_model.html_hk_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                blog.id = blog_model.id;
                blog.title_hk = blog_model.title_hk;
                blog.title_hk_en = blog_model.title_hk_en;
                blog.desc_hk = blog_model.desc_hk;
                blog.desc_hk_en = blog_model.desc_hk_en;
                //blog.html_hk = HttpUtility.HtmlEncode(blog_model.html_hk);
                //blog.html_hk_en = HttpUtility.HtmlEncode(blog_model.html_hk_en);

                blog.html_hk = blog_model.html_hk;
                blog.html_hk_en = blog_model.html_hk_en;

                blog.theme = blog_model.selected_blog_theme == null ? "" : string.Join(",", blog_model.selected_blog_theme);
                blog.product = blog_model.selected_blog_product == null ? "" : string.Join(",", blog_model.selected_blog_product);
                blog.trainer_id = Int32.Parse(blog_model.selected_trainer_id);
                blog.status = short.Parse(blog_model.status);
                blog.hashtag = blog_model.hashtag;
                blog.thumbnail_hk = org_blog.thumbnail_hk;
                blog.thumbnail_hk_en = org_blog.thumbnail_hk_en;
                blog.kv_hk = org_blog.kv_hk;
                blog.kv_hk_en = org_blog.kv_hk_en;
                blog.updated_by = user.id;
                blog.updated_datetime = DateTime.Now;
                blog.created_by = org_blog.created_by;
                blog.created_datetime = org_blog.created_datetime;
                blog.keywords_tc = blog_model.keywords_tc;
                blog.keywords_en = blog_model.keywords_en;

                if (String.IsNullOrEmpty(blog_model.kv_hk_src))
                {
                    blog_model.kv_hk_src = "";
                    blog.kv_hk = null;
                }

                if (String.IsNullOrEmpty(blog_model.kv_hk_en_src))
                {
                    blog_model.kv_hk_en_src = "";
                    blog.kv_hk_en = null;
                }

                string json = "";
                string img_response = "";
                UploadImageResponse image_src = new UploadImageResponse();

                if (blog_model.thumbnail_hk != null)
                {
                    //FilesHelper _file1 = new FilesHelper();
                    //string thumbnail_src = _file1.ConvertToBase64(blog_model.thumbnail_hk);
                    //json = "{\"base64Str\":\"" + thumbnail_src + "\", \"path\":\"edm_banner\"}";
                    //img_response = _http_request.posturl_with_response(upload_image_api, json);
                    //image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    //blog.thumbnail_hk = "/Media/" + image_src.filefordb;


                    string thumbnail_src = _string_util.rename(DateTime.Now.ToString()).Substring(0, 10);
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + thumbnail_src;
                    string[] f = blog_model.thumbnail_hk.FileName.ToLower().Split('.');
                    thumbnail_src = strToken + "." + f[f.Length - 1];
                    // Specify the directory where you want to save the file
                    string uploadDirectory = upload_file_path + @"\edm_banner\";

                    // Create a unique file name to avoid overwriting
                    string filePath = Path.Combine(uploadDirectory, thumbnail_src);

                    // Save the file
                    blog_model.thumbnail_hk.SaveAs(filePath);

                    blog.thumbnail_hk = @"\Media\edm_banner\" + thumbnail_src;
                }

                if (blog_model.thumbnail_hk_en != null)
                {
                    //FilesHelper _file1 = new FilesHelper();
                    //string thumbnail_en_src = _file1.ConvertToBase64(blog_model.thumbnail_hk_en);
                    //json = "{\"base64Str\":\"" + thumbnail_en_src + "\", \"path\":\"edm_banner\"}";
                    //img_response = _http_request.posturl_with_response(upload_image_api, json);
                    //image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    //blog.thumbnail_hk_en = "/Media/" + image_src.filefordb;

                    string thumbnail_src = _string_util.rename(DateTime.Now.AddMinutes(1).ToString()).Substring(0, 10);
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + thumbnail_src;
                    string[] f = blog_model.thumbnail_hk_en.FileName.ToLower().Split('.');
                    thumbnail_src = strToken + "." + f[f.Length - 1];
                    // Specify the directory where you want to save the file
                    string uploadDirectory = upload_file_path + @"\edm_banner\";

                    // Create a unique file name to avoid overwriting
                    string filePath = Path.Combine(uploadDirectory, thumbnail_src);
                    // Save the file
                    blog_model.thumbnail_hk_en.SaveAs(filePath);

                    blog.thumbnail_hk_en = @"\Media\edm_banner\" + thumbnail_src;
                }

                if (blog_model.kv_hk != null)
                {
                    //FilesHelper _file1 = new FilesHelper();
                    //string kv_src = _file1.ConvertToBase64(blog_model.kv_hk);
                    //json = "{\"base64Str\":\"" + kv_src + "\", \"path\":\"edm_banner\"}";
                    //img_response = _http_request.posturl_with_response(upload_image_api, json);
                    //image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    //blog.kv_hk = "/Media/" + image_src.filefordb;

                    string kv_src = _string_util.rename(DateTime.Now.AddMinutes(2).ToString()).Substring(0, 10);
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + kv_src;
                    string[] f = blog_model.kv_hk.FileName.ToLower().Split('.');
                    kv_src = strToken + "." + f[f.Length - 1];
                    // Specify the directory where you want to save the file
                    string uploadDirectory = upload_file_path + @"\edm_banner\";

                    // Create a unique file name to avoid overwriting
                    string filePath = Path.Combine(uploadDirectory, kv_src);
                    // Save the file
                    blog_model.kv_hk.SaveAs(filePath);

                    blog.kv_hk = @"\Media\edm_banner\" + kv_src;
                    blog_model.kv_hk_src = domian_name + blog.kv_hk;
                }

                if (blog_model.kv_hk_en != null)
                {
                    //FilesHelper _file1 = new FilesHelper();
                    //string kv_en_src = _file1.ConvertToBase64(blog_model.kv_hk_en);
                    //json = "{\"base64Str\":\"" + kv_en_src + "\", \"path\":\"edm_banner\"}";
                    //img_response = _http_request.posturl_with_response(upload_image_api, json);
                    //image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                    //blog.kv_hk_en = "/Media/" + image_src.filefordb;

                    string kv_src = _string_util.rename(DateTime.Now.AddMinutes(3).ToString()).Substring(0, 10);
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + kv_src;
                    string[] f = blog_model.kv_hk_en.FileName.ToLower().Split('.');
                    kv_src = strToken + "." + f[f.Length - 1];
                    // Specify the directory where you want to save the file
                    string uploadDirectory = upload_file_path + @"\edm_banner\";

                    // Create a unique file name to avoid overwriting
                    string filePath = Path.Combine(uploadDirectory, kv_src);
                    // Save the file
                    blog_model.kv_hk_en.SaveAs(filePath);

                    blog.kv_hk_en = @"\Media\edm_banner\" + kv_src;
                    blog_model.kv_hk_en_src = domian_name + blog.kv_hk_en;

                }

                blog_model.thumbnail_hk_src = domian_name + blog.thumbnail_hk;
                blog_model.thumbnail_hk_en_src = domian_name + blog.thumbnail_hk_en;


                BlogLanding result = _landing_services.UpdateBlogById(blog);

                string filename_tc = "blog_" + blog_model.id + "_tc.html";
                string file_name_tc = upload_file_path + @"\Share\" + filename_tc;
                string redirect_url_tc = domian_name + @"/membership/blog_article?blog_id=" + blog_model.id + @"&lang=hk";
                string url_tc = domian_name + @"\Media\Share\" + filename_tc;
                _files_helper.ExportHTML(file_name_tc, blog.title_hk, blog.desc_hk, "", url_tc, redirect_url_tc, blog.keywords_tc);


                string filename_en = "blog_" + blog_model.id + "_en.html";
                string file_name_en = upload_file_path + @"\Share\" + filename_en;
                string redirect_url_en = domian_name + @"/membership/blog_article?blog_id=" + blog_model.id + @"&lang=hk_en";
                string url_en = domian_name + @"\Media\Share\" + filename_en;
                _files_helper.ExportHTML(file_name_en, blog.title_hk_en, blog.desc_hk_en, "", url_en, redirect_url_en, blog.keywords_en);


                ViewBag.Message = "Record updated";
                ModelState.Clear();

            }
            //else
            //{
            //    var errorMessages = ModelState.Values.SelectMany(v => v.Errors)
            //                         .Select(e => e.ErrorMessage)
            //                         .ToList();
            //    foreach (var errorMessage in errorMessages)
            //    {
            //        ViewBag.Message = ViewBag.Message + errorMessage + "<br />";
            //    }

            //}
            return View(blog_model);

        }


        [HttpPost]
        [CustomAttribte("Delete")]
        public ActionResult BlogLandingDelete(BlogViewModel blog)
        {
            systemUser user = (systemUser)HttpContext.Session["User"];
            BlogLanding delete_blog = _landing_services.GetAllBlogById(blog.id);
            if (delete_blog != null)
            {
                delete_blog.is_deleted = 1;
                delete_blog.deleted_by = user.id;
                delete_blog.deleted_datetime = DateTime.Now;
                bool result = _landing_services.DeleteBlogById(delete_blog);
            }

            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);

        }


        public List<BlogViewModel> GetBlogViewModels(List<BlogLanding> lst_blog)
        {
            List<BlogViewModel> blogViewModels = new List<BlogViewModel>();
            foreach (BlogLanding blog in lst_blog)
            {
                BlogViewModel blogViewModel = new BlogViewModel();
                blogViewModel.id = blog.id;
                blogViewModel.title_hk = blog.title_hk;
                blogViewModel.title_hk_en = blog.title_hk_en;
                blogViewModel.status = blog.status;
                blogViewModel.view_no = blog.view_no;

                blogViewModels.Add(blogViewModel);
            }

            return blogViewModels;
        }
    }
}