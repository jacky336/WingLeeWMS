using ClubsCRM.Model.Model.General;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication.Common;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class RedeemItemController : BaseController
    {
        private List<SelectListItem> lstStatus = new List<SelectListItem> {
            new SelectListItem { Text = "All", Value = "100"},
            new SelectListItem { Text = "Active", Value = "1" },
            new SelectListItem { Text = "Disabled", Value = "0" },
        };


        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {
            RedeemItemListViewModel model = new RedeemItemListViewModel();
            model.lstStatus = lstStatus;
            model.lstItemType = GetRedeemItemTypeSelectList();

            if (Session["search_redeem_title_hk"] != null && isBack == 1)
            {
                model.title_hk = Session["search_redeem_title_hk"].ToString();
                model.title_hk_en = Session["search_redeem_title_hk_en"].ToString();
                model.status = Session["search_redeem_status"].ToString();
                model.selected_itemType = Convert.ToInt32(Session["search_redeem_type"]);

                List<RedeemItem> redeemItems = _redeem_services.SearchRedeemItem(model.title_hk, model.title_hk_en, model.selected_itemType, Convert.ToInt32(model.status));
                List<RedeemItemViewModel> lstItems = GetRedeemItemViewModelList(redeemItems);
                model.lstRedeemItem = lstItems;
            }
 
            return View("Index", model);
        }

        public List<RedeemItemViewModel> GetRedeemItemViewModelList(List<RedeemItem> redeemItems)
        {
            List<RedeemItemViewModel> lstItems = new List<RedeemItemViewModel>();
            foreach (RedeemItem item in redeemItems)
            {
                RedeemItemViewModel itemModel = new RedeemItemViewModel();
                itemModel.id = item.id;
                itemModel.image = item.img_1;
                itemModel.title_hk = item.title_tc;
                itemModel.title_hk_en = item.title_eng;
                itemModel.html_tc = item.html_tc;
                itemModel.html_eng = item.html_eng;
                itemModel.start_date = item.start_date;
                itemModel.end_date = item.end_date;
                itemModel.inhand_qty = item.inhand_qty;
                RedeemItemType type = _redeem_services.GetRedeemItemType(item.redeem_item_type_id);
                itemModel.item_type = type.title_eng;
                itemModel.status = item.status;

                lstItems.Add(itemModel);
            }

            return lstItems;
        }

        public List<SelectListItem> GetRedeemItemTypeSelectList()
        {
            List<SelectListItem> selectListItems = new List<SelectListItem>();
            List<RedeemItemType> type_list = _redeem_services.GetRedeemItemTypeList();
            foreach (RedeemItemType type in type_list)
            {
                SelectListItem item = new SelectListItem
                {
                    Text = type.title_eng,
                    Value = type.id.ToString()
                };
                selectListItems.Add(item);
            }

            return selectListItems;
        }

        [HttpPost]
        [CustomAttribte("Read")]
        public ActionResult Index(RedeemItemListViewModel vm)
        {
            RedeemItemListViewModel model = new RedeemItemListViewModel();
            model.lstStatus = lstStatus;
            model.lstItemType = GetRedeemItemTypeSelectList();

            List<RedeemItem> redeemItems = _redeem_services.SearchRedeemItem(vm.title_hk, vm.title_hk_en, vm.selected_itemType, Convert.ToInt32(vm.status));
            List<RedeemItemViewModel> lstItems = GetRedeemItemViewModelList(redeemItems);
            Session["search_redeem_title_hk"] = vm.title_hk != null ? vm.title_hk : "";
            Session["search_redeem_title_hk_en"] = vm.title_hk_en != null ? vm.title_hk_en : "";
            Session["search_redeem_status"] = vm.status != null ? vm.status : "100";
            Session["search_redeem_type"] = vm.selected_itemType != 0 ? vm.selected_itemType : 0;

            model.lstRedeemItem = lstItems;

            return View("Index", model);
        }

        [CustomAttribte("Create")]
        public ActionResult RedeemItemCreate()
        {
            RedeemItemModel model = new RedeemItemModel();
            model.lstItemType = GetRedeemItemTypeSelectList();

            return View(model);
        }

        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult RedeemItemCreate(RedeemItemModel item_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];
            string upload_image_api = domian_name + "/offer_reg_api/api/Base/UploadImgCRMSessionForm";

            RedeemItemModel model = new RedeemItemModel();
            model.lstItemType = GetRedeemItemTypeSelectList();

            item_model.limit_qty = 99999; 

            if (ModelState.IsValid)
            {
                RedeemItem redeemItem = new RedeemItem();
                redeemItem.title_tc = item_model.title_tc;
                redeemItem.title_eng = item_model.title_eng;
                redeemItem.html_tc = item_model.title_tc;
                redeemItem.html_eng = item_model.html_eng;
                redeemItem.start_date = item_model.start_date;
                redeemItem.end_date = item_model.end_date;
                redeemItem.point_required = item_model.point_required;
                redeemItem.actual_cost = item_model.actual_cost;
                redeemItem.inhand_qty = item_model.inhand_qty;
                redeemItem.limit_qty = item_model.inhand_qty;
                redeemItem.status = item_model.status;
                redeemItem.coupon_code = item_model.coupon_code;
                redeemItem.email_template = item_model.email_template;
                redeemItem.subject_eng = item_model.subject_eng;
                redeemItem.subject_tc = item_model.subject_tc;
                redeemItem.redeem_item_type_id = item_model.redeem_item_type_id;
                redeemItem.lastModifiedBy = user.id;
                redeemItem.lastModifiedTime = DateTime.Now;
                redeemItem.is_deleted = 0;

                string json = "";
                string img_response = "";
                UploadImageResponse image_src = new UploadImageResponse();


                if (item_model.img_1 != null)
                {
                    redeemItem.img_1 = _file_util.UploadFiletoPublic(item_model.img_1, @"\edm_banner\");
                }


                if (item_model.img_2 != null)
                {
                    redeemItem.img_2 = _file_util.UploadFiletoPublic(item_model.img_2, @"\edm_banner\");
                }

                ViewBag.Error = false;
                int id = _redeem_services.AddRedeemItem(redeemItem);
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


        [CustomAttribte("Update")]
        public ActionResult RedeemItemUpdate(int id = 0)
        {
            RedeemItem redeem_item = _redeem_services.GetRedeemItemById(id);

            RedeemItemModel redeem_item_model = new RedeemItemModel();
            redeem_item_model.id = redeem_item.id;
            redeem_item_model.redeem_item_type_id = redeem_item.redeem_item_type_id;
            redeem_item_model.title_tc = redeem_item.title_tc;
            redeem_item_model.title_eng = redeem_item.title_eng;
            redeem_item_model.html_tc = redeem_item.html_tc;
            redeem_item_model.html_eng = redeem_item.html_eng;
            redeem_item_model.start_date = redeem_item.start_date;
            redeem_item_model.end_date = redeem_item.end_date;
            redeem_item_model.point_required = redeem_item.point_required;
            redeem_item_model.actual_cost = redeem_item.actual_cost;
            redeem_item_model.inhand_qty = redeem_item.inhand_qty;
            redeem_item_model.img_1_src = redeem_item.img_1;
            redeem_item_model.img_2_src = redeem_item.img_2;
            redeem_item_model.status = redeem_item.status;
            redeem_item_model.coupon_code = redeem_item.coupon_code;
            redeem_item_model.email_template = redeem_item.email_template;
            redeem_item_model.subject_tc = redeem_item.subject_tc;
            redeem_item_model.subject_eng = redeem_item.subject_eng;
            redeem_item_model.lstItemType = GetRedeemItemTypeSelectList();

            if (redeem_item != null)
            {
                return View(redeem_item_model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult RedeemItemUpdate(RedeemItemModel model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "Update failure";

            if (ModelState.IsValid)
            {
                RedeemItem redeem_item = _redeem_services.GetRedeemItemById(model.id);

                RedeemItem redeem_item_model = new RedeemItem();
                redeem_item_model.id = model.id;
                redeem_item_model.redeem_item_type_id = model.redeem_item_type_id;
                redeem_item_model.title_tc = model.title_tc;
                redeem_item_model.title_eng = model.title_eng;
                redeem_item_model.html_tc = model.html_tc;
                redeem_item_model.html_eng = model.html_eng;
                redeem_item_model.start_date = model.start_date;
                redeem_item_model.end_date = model.end_date;
                redeem_item_model.point_required = model.point_required;
                redeem_item_model.actual_cost = model.actual_cost;
                redeem_item_model.inhand_qty = model.inhand_qty;
                redeem_item_model.status = model.status;
                redeem_item_model.coupon_code = model.coupon_code;
                redeem_item_model.email_template = model.email_template;
                redeem_item_model.subject_tc = model.subject_tc;
                redeem_item_model.subject_eng = model.subject_eng;
                redeem_item_model.lastModifiedBy = _system_user.id;
                redeem_item_model.lastModifiedTime = DateTime.Now;
                redeem_item_model.is_deleted = 0;


                if (model.img_1 != null)
                {
                    redeem_item_model.img_1 = _file_util.UploadFiletoPublic(model.img_1, @"\edm_banner\");
                }

                model.img_1_src = model.img_1 != null ? redeem_item_model.img_1 : redeem_item.img_1;


                if (model.img_2 != null)
                {
                    redeem_item_model.img_2 = _file_util.UploadFiletoPublic(model.img_2, @"\edm_banner\");
                }

                model.img_2_src = model.img_2 != null ? redeem_item_model.img_2 : redeem_item.img_2;

                model.lstItemType = GetRedeemItemTypeSelectList();

                bool result = _redeem_services.RedeemItemUpdate(redeem_item_model);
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
        public ActionResult DeleteRedeemItem(int RedeemItemId)
        {
            RedeemItem redeem_item = _redeem_services.GetRedeemItemById(RedeemItemId);
            redeem_item.is_deleted = 1;
            redeem_item.deleted_by = _system_user.id;
            redeem_item.deleted_datetime = DateTime.Now;
            bool result = _redeem_services.RedeemItemUpdate(redeem_item);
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