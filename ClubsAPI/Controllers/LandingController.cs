using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Api;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

namespace ClubsAPI.Controllers
{
    public class LandingController : BaseController
    {


        // GET: ClubsPoint
        [HttpGet]
        [ActionName("TestHeader")]
        public ResultMsg TestHeader()
        {
            string token = HttpContext.Current.Request.Headers["test_token"];
            ResultMsg result = new ResultMsg();
            result.StatusCode = 200;
            result.Message = token;
            return result;
        }






        // GET: ClubsPoint
        [HttpGet]
        [ActionName("GetLandingKV")]
        public ResultMsg GetLandingKV(string access_token, string sign)
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            string key = strKeyEnc;

            try
            {
                int member_type = 0;

                //access_token = HttpContext.Current.Request.Headers["access_token"];
                //sign = HttpContext.Current.Request.Headers["sign"];

                if (access_token != "null" && sign != "null")
                {

                    User logged_user = _member_services.GetUserByAccessToken(access_token);

                    if (logged_user == null)
                    {
                        //result.StatusCode = 301;
                        //result.Message = "token invalid";
                        //return result;
                    }
                    else
                    {
                        string check_sign = _enc_util.ComputeMD5Hash(access_token + logged_user.sua_id + strKeyEnc);

                        if (sign == check_sign)
                        {
                            member_type = logged_user.member_type;
                        }

                    }
                }


                List<HomeLanding> lst_landing_model = new List<HomeLanding>();
                List<HomeLanding> lst_landing = _landing_services.GetLandingList();


                //if (member_type == 1)
                //{
                //    HomeLanding landing_model = new HomeLanding();
                //    landing_model.id = 99;
                //    landing_model.desktop_img_hk = "https://hkclubs.samsung.com/Media/20251219441b385784.jpg";
                //    landing_model.desktop_img_hk_en = "https://hkclubs.samsung.com/Media/20251219d05fd50a11.jpg";
                //    landing_model.mobile_hk = "https://hkclubs.samsung.com/Media/20251219ed8dcaa0a3.jpg";
                //    landing_model.mobile_hk_en = "https://hkclubs.samsung.com/Media/2025121940f3be5467.jpg";
                //    landing_model.url_hk = domian_name + "/sso_stg/sso_prod_banner.html?state=" + access_token;
                //    landing_model.url_hk_en = domian_name + "/sso_stg/sso_prod_banner.html?state=" + access_token;
                //    lst_landing_model.Add(landing_model);
                //}

                foreach (HomeLanding record in lst_landing)
                {
                    HomeLanding landing_model = new HomeLanding();
                    landing_model.id = record.id;
                    landing_model.desktop_img_hk = domian_name + record.desktop_img_hk;
                    landing_model.desktop_img_hk_en = domian_name + record.desktop_img_hk_en;
                    landing_model.mobile_hk = domian_name + record.mobile_hk;
                    landing_model.mobile_hk_en = domian_name + record.mobile_hk_en;
                    landing_model.url_hk = record.url_hk;
                    landing_model.url_hk_en = record.url_hk_en;

                    if(member_type == 0)
                    {
                        landing_model.join_btn = record.join_btn;
                    }
                    else
                    {
                        landing_model.join_btn = 0;
                    }

                    lst_landing_model.Add(landing_model);
                }

                result.StatusCode = 200;
                result.Message = "success";
                result.Data = lst_landing_model;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }


        [HttpGet]
        [ActionName("GetEventList")]
        public ResultMsg GetEventList()
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            try
            {
                List<CRMWorkshop> lst_workshop = _workshop_services.GetLandingWorkShop();

                List<LandingEventModel> vm = new List<LandingEventModel>();

                if (lst_workshop != null)
                {
                    foreach (CRMWorkshop item in lst_workshop)
                    {
                        List<CRMWorkshopDetailViewModel> workshop_detail = _workshop_services.GetWorkshopDetailById(item.id);
                        string startDate = workshop_detail.Select(e => e.date).Min();
                        string endDate = workshop_detail.Select(e => e.date).Max();
                        string arr_location = String.Join(",", workshop_detail.Select(c => c.location_id).Distinct());

                        if (!String.IsNullOrEmpty(endDate))
                        {
                            if (DateTime.ParseExact(endDate, "yyyy-MM-dd", CultureInfo.InvariantCulture) >= DateTime.Now && (item.close_datetime >= DateTime.Now || item.close_datetime == null))
                            {
                                LandingEventModel model = new LandingEventModel();
                                model.thumbnail_hk = domian_name + "/Media/" + item.thumbnail_tc;
                                model.thumbnail_hk_en = domian_name + "/Media/" + item.thumbnail_en;
                                model.id = item.id;
                                model.type = item.publish_type;
                                model.title_hk = item.title_tc;
                                model.title_hk_en = item.title_eng;
                                model.html_hk = item.html_tc;
                                model.html_hk_en = item.html_eng;
                                model.theme = item.theme;
                                model.product = item.product;
                                model.campaign_code = item.campaign_code;
                                model.location_id = arr_location;
                                model.start_date = startDate;
                                model.end_date = endDate;
                                model.total_enrollment = _workshop_services.GetWorkshopEnrollmentByWorkshopId(item.id).Count();
                                model.desc_hk = item.desc_hk;
                                model.desc_hk_en = item.desc_hk_en;
                                vm.Add(model);
                            }
                        }
                    }
                }

                result.StatusCode = 200;
                result.Message = "success";
                result.Data = vm;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }

        [HttpGet]
        [ActionName("GetVideoList")]
        public ResultMsg GetVideoList(string access_token = "",string sign = "")
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            try
            {
                //string access_token = "";
                //string sign = "";
                bool isLogin = false;

                //access_token = HttpContext.Current.Request.Headers["access_token"];
                //sign = HttpContext.Current.Request.Headers["sign"];

                if (access_token != "null" && sign != "null")
                {

                    User logged_user = _member_services.GetUserByAccessToken(access_token);

                    if (logged_user == null)
                    {
                        //result.StatusCode = 301;
                        //result.Message = "token invalid";
                        //return result;
                    }
                    else
                    {
                        string check_sign = _enc_util.ComputeMD5Hash(access_token + logged_user.sua_id + strKeyEnc);

                        if (sign != check_sign)
                        {
                            //result.StatusCode = 301;
                            //result.Message = "token invalid";
                            //return result;
                        }
                        else
                        {
                            if (logged_user.login_fail_counter > 5)
                            {
                                //result.StatusCode = 302;
                                //result.Message = "token invalid";
                                //return result;
                            }
                            else
                            {
                                isLogin = true;
                            }
                        }

                    }
                }

                List<VideoLanding> lst_video = _landing_services.GetVideoList(isLogin);

                List<VideoLandingModel> vm = new List<VideoLandingModel>();

                if (lst_video != null)
                {
                    foreach (VideoLanding video in lst_video)
                    {
                        VideoLandingModel model = new VideoLandingModel();
                        model.thumbnail_hk = domian_name + video.thumbnail_hk;
                        model.thumbnail_hk_en = domian_name + video.thumbnail_hk_en;
                        model.url_hk = video.url_hk;
                        model.url_hk_en = video.url_hk_en;
                        model.title_hk = video.title_hk;
                        model.title_hk_en = video.title_hk_en;
                        model.theme = video.theme;
                        model.product = video.product;
                        model.display_order = video.display_order;
                        model.view_no = video.view_no;
                        model.id = video.id;
                        model.desc_hk = video.desc_hk;
                        model.desc_hk_en = video.desc_hk_en;
                        model.html_hk = video.html_hk;
                        model.html_hk_en = video.html_hk_en;
                        string formattedHashtags = "";
                        if (!String.IsNullOrEmpty(video.hashtag))
                        {
                            string[] hashtags = video.hashtag.Split(',').Select(tag => tag.Trim()).ToArray();
                            formattedHashtags = string.Join(",", hashtags);
                            
                        }
                        model.hashtag = formattedHashtags;

                        vm.Add(model);
                    }
                }

                result.StatusCode = 200;
                result.Message = "success";
                result.Data = vm;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }

        [HttpPost]
        [ActionName("AddArticleView")]
        public ResultMsg AddArticleView([FromBody] req_ArticleViewAndLike model)
        {
            ResultMsg result = new ResultMsg();
            try
            {
                bool add_view_count = _landing_services.AddArticleView(model.id,model.article_type);

                if (!String.IsNullOrEmpty(model.sua_id))
                {
                    VideoBlogViewLog view_log = new VideoBlogViewLog()
                    {
                        record_id = model.id,
                        sua_id = model.sua_id,
                        type = model.article_type,
                        record_datetime = DateTime.Now
                    };

                    int updated_result = _log_services.InsertVideoBlogViewLog(view_log);

                    GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                    {
                        Name = "blog_video",
                        DataId = model.id.ToString(),
                        Last_datetime = DateTime.Now,
                        Is_Sub = false
                    };

                    _gcdm_services.AddGCDMRecord(gcdm_datalog);

                    if (updated_result > 0)
                    {
                        result.StatusCode = 200;
                        result.Message = "Success";
                    }
                    else
                    {
                        result.StatusCode = 500;
                        result.Message = "Fail to update record";

                    }
                }

                result.StatusCode = 200;
                result.Message = "view by guest";

                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to update record";
                return result;
            }
        }


        //[HttpGet]
        //[ActionName("GetVideoById")]
        //public ResultMsg GetVideoById()
        //{
        //    ResultMsg result = new ResultMsg();
        //    result.StatusCode = 500;
        //    result.Message = "fail to get record";

        //    try
        //    {
        //        List<VideoLanding> lst_video = _landing_services.GetVideoList();

        //        List<VideoLandingModel> vm = new List<VideoLandingModel>();

        //        if (lst_video != null)
        //        {
        //            foreach (VideoLanding video in lst_video)
        //            {
        //                VideoLandingModel model = new VideoLandingModel();
        //                model.thumbnail = video.thumbnail;
        //                model.url = video.url;
        //                model.desc_hk = video.desc_hk;
        //                model.desc_hk_en = video.desc_hk_en;
        //                model.theme = video.theme;
        //                model.product = video.product;
        //                model.display_order = video.display_order;
        //                string formattedHashtags = "";
        //                if (!String.IsNullOrEmpty(video.hashtag))
        //                {
        //                    string[] hashtags = video.hashtag.Split(',').Select(tag => tag.Trim()).ToArray();
        //                    formattedHashtags = string.Join(",", hashtags);

        //                }
        //                model.hashtag = formattedHashtags;

        //                vm.Add(model);
        //            }
        //        }

        //        result.StatusCode = 200;
        //        result.Message = "success";
        //        result.Data = vm;

        //    }
        //    catch (Exception ex)
        //    {
        //        result.StatusCode = 500;
        //        result.Message = ex.ToString();
        //    }
        //    return result;
        //}


        [HttpGet]
        [ActionName("GetBlogList")]
        public ResultMsg GetBlogList()
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            try
            {
                List<BlogLanding> lst_blog = _landing_services.GetBlogList();
                List<BlogLandingModel> vm = new List<BlogLandingModel>();

                if (lst_blog != null)
                {
                    foreach (BlogLanding blog in lst_blog)
                    {
                        CPTHK_Trainer trainer = _trainer_services.GetTrainerById(blog.trainer_id);
                        List<LikeLog> like_log = _log_services.GetArticleLikeById("blog", blog.id);

                        BlogLandingModel model = new BlogLandingModel();
                        model.thumbnail_hk = domian_name + blog.thumbnail_hk;
                        model.thumbnail_hk_en = domian_name + blog.thumbnail_hk_en;
                        model.html_hk = blog.html_hk;
                        model.html_hk_en = blog.html_hk_en;
                        model.product = blog.product;
                        model.theme = blog.theme;
                        model.title_hk = blog.title_hk;
                        model.title_hk_en = blog.title_hk_en;
                        model.display_order = blog.display_order;
                        model.view_no = blog.view_no;
                        model.id = blog.id;
                        model.desc_hk = blog.desc_hk;
                        model.desc_hk_en = blog.desc_hk_en;
                        model.kv_hk = domian_name + blog.kv_hk;
                        model.kv_hk_en = domian_name + blog.kv_hk_en;

                        string formattedHashtags = "";
                        if (!String.IsNullOrEmpty(blog.hashtag))
                        {
                            string[] hashtags = blog.hashtag.Split(',').Select(tag => tag.Trim()).ToArray();
                            formattedHashtags = string.Join(",", hashtags);

                        }
                        model.hashtag = formattedHashtags;

                        if (trainer != null)
                        {
                            model.trainer_name_hk = trainer.name_hk;
                            model.trainer_name_hk_en = trainer.name_hk_en;
                            model.trainer_img = trainer.profile_img;
                        }

                        model.total_like = like_log.Count;
                        model.allow_like = _log_services.CheckArticleLikeWithSameIP("blog", blog.id, HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]);

                        vm.Add(model);
                    }
                }

                result.StatusCode = 200;
                result.Message = "success";
                result.Data = vm;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }



        [HttpGet]
        [ActionName("GetBlogById")]
        public ResultMsg GetBlogById(int blog_id)
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            try
            {
                BlogLanding blog = _landing_services.GetBlogById(blog_id);
                BlogLandingModel model = new BlogLandingModel();

                if (blog != null)
                {
                    CPTHK_Trainer trainer = _trainer_services.GetTrainerById(blog.trainer_id);
                    List<LikeLog> like_log = _log_services.GetArticleLikeById("blog", blog.id);

                    model.thumbnail_hk = domian_name + blog.thumbnail_hk;
                    model.thumbnail_hk_en = domian_name + blog.thumbnail_hk_en;
                    model.html_hk = !String.IsNullOrEmpty(blog.html_hk) ? HttpUtility.HtmlDecode(blog.html_hk.Replace("<p>","").Replace("</p>","<br /><br />")) : "";
                    model.html_hk_en = !String.IsNullOrEmpty(blog.html_hk_en) ? HttpUtility.HtmlDecode(blog.html_hk_en.Replace("<p>", "").Replace("</p>", "<br /><br />")) : "";
                    model.product = blog.product;
                    model.theme = blog.theme;
                    model.title_hk = blog.title_hk;
                    model.title_hk_en = blog.title_hk_en;
                    model.display_order = blog.display_order;
                    model.desc_hk = blog.desc_hk;
                    model.desc_hk_en = blog.desc_hk_en;
                    if (!String.IsNullOrEmpty(blog.kv_hk))
                    {
                        model.kv_hk = domian_name + blog.kv_hk;
                    }

                    if (!String.IsNullOrEmpty(blog.kv_hk_en))
                    {
                        model.kv_hk_en = domian_name + blog.kv_hk_en;
                    }

                    string formattedHashtags = "";
                    if (!String.IsNullOrEmpty(blog.hashtag))
                    {
                        string[] hashtags = blog.hashtag.Split(',').Select(tag => tag.Trim()).ToArray();
                        formattedHashtags = string.Join(",", hashtags);

                    }
                    model.hashtag = formattedHashtags;

                    if (trainer != null)
                    {
                        model.trainer_name_hk = trainer.name_hk;
                        model.trainer_name_hk_en = trainer.name_hk_en;
                        model.trainer_img = trainer.profile_img;
                    }

                    model.total_like = like_log.Count;
                    model.allow_like = _log_services.CheckArticleLikeWithSameIP("blog", blog.id, HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]);

                }

                result.StatusCode = 200;
                result.Message = "success";
                result.Data = model;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }


        [HttpGet]
        [ActionName("GetRelatedVideoList")]
        public ResultMsg GetRelatedVideoList(string hashtag,string access_token = "", string sign = "")
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            try
            {
                //string access_token = "";
                //string sign = "";
                bool isLogin = false;

                //access_token = HttpContext.Current.Request.Headers["access_token"];
                //sign = HttpContext.Current.Request.Headers["sign"];

                if (access_token != "null" && sign != "null")
                {

                    User logged_user = _member_services.GetUserByAccessToken(access_token);

                    if (logged_user == null)
                    {
                        //result.StatusCode = 301;
                        //result.Message = "token invalid";
                        //return result;
                    }
                    else
                    {
                        string check_sign = _enc_util.ComputeMD5Hash(access_token + logged_user.sua_id + strKeyEnc);

                        if (sign != check_sign)
                        {
                            //result.StatusCode = 301;
                            //result.Message = "token invalid";
                            //return result;
                        }
                        else
                        {
                            if (logged_user.login_fail_counter > 5)
                            {
                                //result.StatusCode = 302;
                                //result.Message = "token invalid";
                                //return result;
                            }
                            else
                            {
                                isLogin = true;
                            }
                        }

                    }
                }


                string[] hashtag_list = hashtag.Split(',').Select(h => h.Trim()).ToArray();

                List<VideoLanding> lst_video = _landing_services.GetRelatedVideoList(hashtag_list, isLogin);
                List<VideoLandingModel> vm = new List<VideoLandingModel>();

                if (lst_video != null)
                {
                    foreach (VideoLanding video in lst_video)
                    {
                        VideoLandingModel model = new VideoLandingModel();
                        model.thumbnail_hk = domian_name + video.thumbnail_hk;
                        model.thumbnail_hk_en = domian_name + video.thumbnail_hk_en;
                        //model.url = video.url;
                        model.url_hk = video.url_hk;
                        model.url_hk_en = video.url_hk_en;
                        model.title_hk = video.title_hk;
                        model.title_hk_en = video.title_hk_en;
                        model.display_order = video.display_order;
                        model.theme = video.theme;
                        model.product = video.product;
                        model.id = video.id;
                        model.view_no = video.view_no;
                        model.desc_hk = video.desc_hk;
                        model.desc_hk_en = video.desc_hk_en;
                        model.html_hk = video.html_hk;
                        model.html_hk_en = video.html_hk_en;
                        string formattedHashtags = "";
                        if (!String.IsNullOrEmpty(video.hashtag))
                        {
                            string[] hashtags = video.hashtag.Split(',').Select(tag => tag.Trim()).ToArray();
                            formattedHashtags = string.Join(",", hashtags);

                        }
                        model.hashtag = formattedHashtags;

                        vm.Add(model);
                    }
                }

                result.StatusCode = 200;
                result.Message = "success";
                result.Data = vm;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }

        public ResultMsg GetRelatedBlogList(string hashtag)
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            try
            {
                string[] hashtag_list = hashtag.Split(',').Select(h => h.Trim()).ToArray();

                List<BlogLanding> lst_blog = _landing_services.GetRelatedBlogList(hashtag_list);
                List<BlogLandingModel> vm = new List<BlogLandingModel>();

                if (lst_blog != null)
                {
                    foreach (BlogLanding blog in lst_blog)
                    {
                        CPTHK_Trainer trainer = _trainer_services.GetTrainerById(blog.trainer_id);
                        List<LikeLog> like_log = _log_services.GetArticleLikeById("blog", blog.id);

                        BlogLandingModel model = new BlogLandingModel();
                        model.thumbnail_hk = domian_name + blog.thumbnail_hk;
                        model.thumbnail_hk_en = domian_name + blog.thumbnail_hk_en;
                        model.html_hk = blog.html_hk;
                        model.html_hk_en = blog.html_hk_en;
                        model.product = blog.product;
                        model.theme = blog.theme;
                        model.title_hk = blog.title_hk;
                        model.title_hk_en = blog.title_hk_en;
                        model.display_order = blog.display_order;
                        model.id = blog.id;
                        model.view_no = blog.view_no;
                        model.desc_hk = blog.desc_hk;
                        model.desc_hk_en = blog.desc_hk_en;
                        model.kv_hk = domian_name + blog.kv_hk;
                        model.kv_hk_en = domian_name + blog.kv_hk_en;

                        string formattedHashtags = "";
                        if (!String.IsNullOrEmpty(blog.hashtag))
                        {
                            string[] hashtags = blog.hashtag.Split(',').Select(tag => tag.Trim()).ToArray();
                            formattedHashtags = string.Join(",", hashtags);

                        }
                        model.hashtag = formattedHashtags;

                        if (trainer != null)
                        {
                            model.trainer_name_hk = trainer.name_hk;
                            model.trainer_name_hk_en = trainer.name_hk_en;
                            model.trainer_img = trainer.profile_img;
                        }

                        model.total_like = like_log.Count;
                        model.allow_like = _log_services.CheckArticleLikeWithSameIP("blog", blog.id, HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]);

                        vm.Add(model);
                    }
                }

                result.StatusCode = 200;
                result.Message = "success";
                result.Data = vm;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }


        [HttpGet]
        [ActionName("GetBlogListByTrainer")]
        public ResultMsg GetBlogListByTrainer(int trainer_id)
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            try
            {

                List<BlogLanding> lst_blog = _landing_services.GetBlogList().Where(b => b.trainer_id == trainer_id).ToList();
                List<BlogLandingModel> vm = new List<BlogLandingModel>();

                if (lst_blog != null)
                {
                    foreach (BlogLanding blog in lst_blog)
                    {
                        CPTHK_Trainer trainer = _trainer_services.GetTrainerById(blog.trainer_id);
                        List<LikeLog> like_log = _log_services.GetArticleLikeById("blog", blog.id);

                        BlogLandingModel model = new BlogLandingModel();
                        model.thumbnail_hk = domian_name + blog.thumbnail_hk;
                        model.thumbnail_hk_en = domian_name + blog.thumbnail_hk_en;
                        model.html_hk = blog.html_hk;
                        model.html_hk_en = blog.html_hk_en;
                        model.product = blog.product;
                        model.theme = blog.theme;
                        model.title_hk = blog.title_hk;
                        model.title_hk_en = blog.title_hk_en;
                        model.display_order = blog.display_order;
                        model.id = blog.id;
                        model.view_no = blog.view_no;
                        model.desc_hk = blog.desc_hk;
                        model.desc_hk_en = blog.desc_hk_en;
                        model.kv_hk = domian_name + blog.kv_hk;
                        model.kv_hk_en = domian_name + blog.kv_hk_en;

                        string formattedHashtags = "";
                        if (!String.IsNullOrEmpty(blog.hashtag))
                        {
                            string[] hashtags = blog.hashtag.Split(',').Select(tag => tag.Trim()).ToArray();
                            formattedHashtags = string.Join(",", hashtags);

                        }
                        model.hashtag = formattedHashtags;

                        if (trainer != null)
                        {
                            model.trainer_name_hk = trainer.name_hk;
                            model.trainer_name_hk_en = trainer.name_hk_en;
                            model.trainer_img = trainer.profile_img;
                        }

                        model.total_like = like_log.Count;
                        model.allow_like = _log_services.CheckArticleLikeWithSameIP("blog", blog.id, HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]);

                        vm.Add(model);
                    }
                }

                result.StatusCode = 200;
                result.Message = "success";
                result.Data = vm;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }


        [HttpPost]
        [ActionName("AddArticleLike")]
        public ResultMsg AddArticleLike([FromBody] req_ArticleViewAndLike model)
        {
            ResultMsg result = new ResultMsg();
            int updated_result = 0;
            try
            {
                LikeLog like_log = new LikeLog
                {
                    Category = model.article_type,
                    Category_Id = model.id,
                    IpAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"],
                    LogDate = DateTime.Now
                };

                if (_log_services.CheckArticleLikeWithSameIP(like_log.Category, like_log.Category_Id, like_log.IpAddress) == true)
                {
                    updated_result = _log_services.AddLikeLog(like_log);
                }

                if (updated_result > 0)
                {
                    result.StatusCode = 200;
                    result.Message = "Success";
                }
                else if (updated_result == 0)
                {
                    result.StatusCode = 801;
                    result.Message = "unable to like article with same ip address";
                }
                else
                {
                    result.StatusCode = 500;
                    result.Message = "Fail to update record";
                }

                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to update record";
                return result;
            }
        }

    }
}