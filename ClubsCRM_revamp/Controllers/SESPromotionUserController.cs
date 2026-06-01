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
    public class SESPromotionUserController : BaseController
    {

        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {

            SESPromotionUserListViewModel model = new SESPromotionUserListViewModel();
            model.lst_location = _location_services.GetLocationByType("gift_redemptioncenter");
            model.lst_location.Insert(0, new location { id = 100 ,title_tc = "All",title_eng = "All",address_tc = "All" , address_eng = "All" });

            if (Session["search_staff_id"] != null && isBack == 1)
            {

                model.staff_id = Session["search_staff_id"].ToString();
                model.status = Convert.ToInt16(Session["search_status"]);
                model.staff_name = Session["search_name"].ToString();

                List<OfferRedemption_account> lst_account = _sespromotion_services.SearchSESPromotionAccount(model.status, model.staff_id, model.staff_name);
                List<SESPromotionUserModel> lst_account_model = new List<SESPromotionUserModel>();

                foreach(OfferRedemption_account item in lst_account)
                {
                    SESPromotionUserModel account_model = new SESPromotionUserModel
                    {
                        id = item.id,
                        staff_id = item.staff_id,
                        staff_name = item.staff_name,
                        status = item.status
                    };

                    lst_account_model.Add(account_model);
                }


                 model.lst_promotion_account = lst_account_model;
            }

            return View("Index", model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(SESPromotionUserListViewModel model)
        {

            Session["search_staff_id"] = model.staff_id != null ? model.staff_id : "";
            Session["search_status"] = model.status != 0 ? model.status : 100;
            Session["search_name"] = model.staff_name != null ? model.staff_name : "";
            model.lst_location = _location_services.GetLocationByType("gift_redemptioncenter");
            model.lst_location.Insert(0, new location { id = 100, title_tc = "All", title_eng = "All", address_tc = "All", address_eng = "All" });

            List<OfferRedemption_account> lst_account = _sespromotion_services.SearchSESPromotionAccount(model.status, model.staff_id, model.staff_name);
            List<SESPromotionUserModel> lst_account_model = new List<SESPromotionUserModel>();

            foreach (OfferRedemption_account item in lst_account)
            {
                SESPromotionUserModel account_model = new SESPromotionUserModel
                {
                    id = item.id,
                    staff_id = item.staff_id,
                    staff_name = item.staff_name,
                    status = item.status
                };

                lst_account_model.Add(account_model);
            }


            model.lst_promotion_account = lst_account_model;
            return View("Index", model);

        }


        [CustomAttribte("Create")]
        public ActionResult SESPromotionUserCreate()
        {
            SESPromotionUserModel model = new SESPromotionUserModel();
            model.lst_location = _location_services.GetLocationByType("gift_redemptioncenter");
            return View(model);
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult SESPromotionUserCreate(SESPromotionUserModel model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            OfferRedemption_account ses_promotion_account = new OfferRedemption_account();

            if (model.password != model.confirm_Password)
            {
                 ModelState.AddModelError("confirm_Password", "Passwords do NOT match");

            }

            bool isDuplicatedRecord = _sespromotion_services.CheckDuplicateStaff(model.staff_id);

            if (isDuplicatedRecord)
            {
                ModelState.AddModelError("staff_id", "duplicated staff id");
            }


            if (ModelState.IsValid)
            {

                string hashPassword = _password_util.md5Pwd(_password_util.md5Pwd(model.password + enc_key));

                ses_promotion_account.staff_id = model.staff_id;
                ses_promotion_account.staff_name = model.staff_name;
                ses_promotion_account.password = hashPassword;
                ses_promotion_account.created_by = _system_user.id;
                ses_promotion_account.created_datetime = DateTime.Now;
                ses_promotion_account.is_deleted = 0;
                ses_promotion_account.status = model.status;
             
                int account_id = _sespromotion_services.SESPromotionUserCreate(ses_promotion_account);

                if(account_id > 0)
                {
                    foreach (string location in model.arr_location)
                    {
                        OfferRedemption_account_location account_location = new OfferRedemption_account_location()
                        {
                            staff_id = account_id,
                            location_id = Convert.ToInt32(location)
                        };

                        int account_location_id = _sespromotion_services.SESPromotionAccountLocationCreate(account_location);
                    }
                }

                ViewBag.Error = false;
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

            SESPromotionUserModel view_model = new SESPromotionUserModel()
            {
                lst_location = _location_services.GetLocationByType("gift_redemptioncenter")
            };

            return View(view_model);
        }

     


        [CustomAttribte("Update")]
        public ActionResult SESPromotionUserUpdate(int id = 0)
        {
            OfferRedemption_account ses_promotion_user = _sespromotion_services.GetSESPromotionUserById(id);
            SESPromotionUserModel view_model = new SESPromotionUserModel();
            view_model.id = ses_promotion_user.id;
            view_model.staff_id = ses_promotion_user.staff_id;
            view_model.staff_name = ses_promotion_user.staff_name;
            view_model.arr_location = _sespromotion_services.GetSESPromotionAccountLocationByStaffId(id).Select(l => l.location_id.ToString()).ToArray();
            view_model.lst_location = _location_services.GetLocationByType("gift_redemptioncenter");

            if (ses_promotion_user != null)
            {
                return View(view_model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult SESPromotionUserUpdate(SESPromotionUserModel model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            OfferRedemption_account ses_promotion_account = new OfferRedemption_account();
            model.lst_location = _location_services.GetLocationByType("gift_redemptioncenter");

            string hashPassward = "";
            if (!String.IsNullOrEmpty(model.password) || !String.IsNullOrEmpty(model.confirm_Password))
            {
                if (model.password != model.confirm_Password)
                {
                    ModelState.AddModelError("confirm_Password", "Passwords do NOT match");

                }
                else
                {
                    hashPassward = _password_util.md5Pwd(_password_util.md5Pwd(model.password + enc_key));
                }
            }
            else
            {
                  ModelState.Remove("password"); // Clear the error for the Name property
            }


            if (ModelState.IsValid)
            {

                ses_promotion_account.id = model.id;
                ses_promotion_account.staff_name = model.staff_name;
                ses_promotion_account.password = hashPassward;
                ses_promotion_account.updated_by = _system_user.id;
                ses_promotion_account.updated_datetime = DateTime.Now;
                ses_promotion_account.status = model.status;

                bool update_result = _sespromotion_services.SESPromotionUserUpdate(ses_promotion_account);

                if(update_result)
                {
                    bool remove_account_location = _sespromotion_services.SESPromotionAccountLocationDelete(model.id);

                    if(remove_account_location)
                    {
                        foreach (string location in model.arr_location)
                        {
                            OfferRedemption_account_location account_location = new OfferRedemption_account_location()
                            {
                                staff_id = model.id,
                                location_id = Convert.ToInt32(location)
                            };
                            int account_location_id = _sespromotion_services.SESPromotionAccountLocationCreate(account_location);
                        }
                    }
                }
                ViewBag.Error = false;
                ViewBag.Message = "Record updated";
                ModelState.Clear();
            }


            return View(model);
        }



        [HttpPost]
        [CustomAttribte("Delete")]
        public ActionResult DeleteUser(int id)
        {
            OfferRedemption_account ses_promotion_user = _sespromotion_services.GetSESPromotionUserById(id);
            ses_promotion_user.is_deleted = 1;
            ses_promotion_user.deleted_by = _system_user.id;
            ses_promotion_user.deleted_datetime = DateTime.Now;
            bool result = _sespromotion_services.SESPromotionUserDelete(ses_promotion_user);
            if (result)
            {
                return Json(new { success = true, responseText = "delete record success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, responseText = "delete record failure" }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}

