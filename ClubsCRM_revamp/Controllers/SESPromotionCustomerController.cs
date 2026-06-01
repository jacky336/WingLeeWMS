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
    public class SESPromotionCustomerController : BaseController
    {

        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {

            SESCustomerViewModel model = new SESCustomerViewModel();
            model.lst_offer_campaign = _sespromotion_services.GetSESPromotionCampaign();
            model.lst_offer_campaign.Insert(0, new OfferRedemption_campaign { id = 100 ,campaignName= "All"});

            if (Session["search_campaign_id"] != null && isBack == 1)
            {

                model.email = Session["search_email"].ToString();
                model.campaign_id = Convert.ToInt16(Session["search_campaign_id"]);
                model.name = Session["search_name"].ToString();
                model.phone = Session["search_phone"].ToString();
                model.imei = Session["search_imei"].ToString();
                model.invoice_no = Session["search_invoice_no"].ToString();

                string encEmail = "";
                string encName = "";
                string encPhone = "";

                if (!String.IsNullOrEmpty(model.email))
                {
                    encEmail = Enc.Encrypt(model.email, enc_key);
                }

                if (!String.IsNullOrEmpty(model.phone))
                {
                    encPhone = Enc.Encrypt(model.phone, enc_key);
                }


                if (!String.IsNullOrEmpty(model.name))
                {
                    encName = Enc.Encrypt(model.name, enc_key);
                }

                List<SESPromotionCustomerList> lst_customer = _sespromotion_services.GetSESCustomerList(encEmail, encPhone, encName, model.imei,model.campaign_id,model.invoice_no);

                List<SESPromotionCustomerList> decrypt_lst_customer = new List<SESPromotionCustomerList>();
                foreach (SESPromotionCustomerList item in lst_customer)
                {
                    SESPromotionCustomerList customer = new SESPromotionCustomerList
                    {
                        id = item.id,
                        name = Enc.Decrypt(item.name, enc_key),
                        phoneNumber = Enc.Decrypt(item.phoneNumber, enc_key),
                        email = Enc.Decrypt(item.email, enc_key),
                        invoiceNo = item.invoiceNo,
                        purchaseDate = item.purchaseDate,
                        imei = item.imei,
                        deviceModel = item.deviceModel,
                        modelName = item.modelName,
                        campaignName = item.campaignName
                    };

                    decrypt_lst_customer.Add(customer);
                }

                model.lst_customer = decrypt_lst_customer;
            }

            return View("Index", model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(SESCustomerViewModel model)
        {

            Session["search_email"] = model.email != null ? model.email : "";
            Session["search_campaign_id"] = model.campaign_id != 0 ? model.campaign_id : 100;
            Session["search_name"] = model.name != null ? model.name : "";
            Session["search_phone"] = model.phone != null ? model.phone : "";
            Session["search_imei"] = model.imei != null ? model.imei : "";
            Session["search_invoice_no"] = model.invoice_no != null ? model.invoice_no : "";

            model.lst_offer_campaign = _sespromotion_services.GetSESPromotionCampaign();
            model.lst_offer_campaign.Insert(0, new OfferRedemption_campaign { id = 100, campaignName = "All" });

            string encEmail = "";
            string encName = "";
            string encPhone = "";

            if(!String.IsNullOrEmpty(model.email))
            {
                encEmail = Enc.Encrypt(model.email, enc_key);
            }

            if (!String.IsNullOrEmpty(model.phone))
            {
                encPhone = Enc.Encrypt(model.phone, enc_key);
            }


            if (!String.IsNullOrEmpty(model.name))
            {
                encName = Enc.Encrypt(model.name, enc_key);
            }

            List<SESPromotionCustomerList> lst_customer = _sespromotion_services.GetSESCustomerList(encEmail, encPhone, encName, model.imei, model.campaign_id, model.invoice_no);

            List<SESPromotionCustomerList> decrypt_lst_customer = new List<SESPromotionCustomerList>();
            foreach(SESPromotionCustomerList item in lst_customer)
            {
                SESPromotionCustomerList customer = new SESPromotionCustomerList
                {
                    id = item.id,
                    name = !String.IsNullOrEmpty(item.name) ? Enc.Decrypt(item.name, enc_key) : "",
                    phoneNumber = !String.IsNullOrEmpty(item.phoneNumber) ? Enc.Decrypt(item.phoneNumber, enc_key) : "",
                    email = !String.IsNullOrEmpty(item.email) ? Enc.Decrypt(item.email, enc_key) : "",
                    invoiceNo = !String.IsNullOrEmpty(item.invoiceNo) ?item.invoiceNo : "",
                    purchaseDate = item.purchaseDate != null ?item.purchaseDate : null,
                    imei = !String.IsNullOrEmpty(item.imei) ? item.imei.Remove(item.imei.Length - 1) : "",
                    deviceModel = item.deviceModel,
                    modelName = item.modelName,
                    campaignName = item.campaignName,
                    image1 = String.IsNullOrEmpty(item.image1) ? null : domian_name + "/Media/" + item.image1,
                    image2 = String.IsNullOrEmpty(item.image2) ? null : domian_name + "/Media/" + item.image2,
                    image3 = String.IsNullOrEmpty(item.image3) ? null : domian_name + "/Media/" + item.image3
                };

                decrypt_lst_customer.Add(customer);
            }

            model.lst_customer = decrypt_lst_customer;

            return View("Index", model);

        }

     


        [CustomAttribte("Read")]
        public ActionResult SESPromotionCustomerDetail(int id = 0)
        {
            SESCustomerDetailViewModel view_model = new SESCustomerDetailViewModel();

            SESPromotionCustomerList ses_promotion_customer = _sespromotion_services.GetSESCustomerById(id);
            ses_promotion_customer.email = !String.IsNullOrEmpty(ses_promotion_customer.email) ? Enc.Decrypt(ses_promotion_customer.email, enc_key) : "";
            ses_promotion_customer.phoneNumber = !String.IsNullOrEmpty(ses_promotion_customer.phoneNumber) ? Enc.Decrypt(ses_promotion_customer.phoneNumber, enc_key) : "";
            ses_promotion_customer.name = !String.IsNullOrEmpty(ses_promotion_customer.name) ?Enc.Decrypt(ses_promotion_customer.name, enc_key) : "";
            ses_promotion_customer.image1 = String.IsNullOrEmpty(ses_promotion_customer.image1) ? null : domian_name + "/Media/" + ses_promotion_customer.image1;
            ses_promotion_customer.image2 = String.IsNullOrEmpty(ses_promotion_customer.image2) ? null : domian_name + "/Media/" + ses_promotion_customer.image2;
            ses_promotion_customer.image3 = String.IsNullOrEmpty(ses_promotion_customer.image3) ? null : domian_name + "/Media/" + ses_promotion_customer.image3;

            List<SESPromotionCustomerGift> lst_gift = _sespromotion_services.GetSESCustomerGiftById(id);

            view_model.ses_customer = ses_promotion_customer;
            view_model.lst_gift = lst_gift;
            view_model.lst_imei = _sespromotion_services.GetCustomerImeiByCustomerId(id);

            if (ses_promotion_customer != null)
            {
                return View(view_model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        [CustomAttribte("Delete")]
        public ActionResult DeleteRecord(int id)
        {
            OfferRedemption_customer customer = _sespromotion_services.GetSESCustomerByRecordId(id);
            customer.is_deleted = 1;
            customer.deletedBy = _system_user.id;
            customer.deletedDateTime = DateTime.Now;
            bool result = _sespromotion_services.SESPromotionCustomerDelete(customer);
            if (result)
            {
                return Json(new { success = true, responseText = "delete record success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, responseText = "delete record failure" }, JsonRequestBehavior.AllowGet);
            }
        }


        [CustomAttribte("Read")]
        public ActionResult ExportToExcel(int campaign_id)
        {
            List<OfferRedemption_gift> lst_gift = _sespromotion_services.GetSESPromotionGiftByCampaignId(campaign_id);
            List<SESPromotionCustomerList> lst_customer = _sespromotion_services.GetSESCustomerListDetail(campaign_id);

            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);

            for (int col = 0; col < 16; col++)
            {
                worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 1, col, col));
            }

            headerRow.CreateCell(0).SetCellValue("Name");
            headerRow.CreateCell(1).SetCellValue("Email");
            headerRow.CreateCell(2).SetCellValue("Phone");
            headerRow.CreateCell(3).SetCellValue("IMEI");
            headerRow.CreateCell(4).SetCellValue("Device Name");
            headerRow.CreateCell(5).SetCellValue("Device Model");
            headerRow.CreateCell(6).SetCellValue("Invocie No");
            headerRow.CreateCell(7).SetCellValue("Promo Code");
            headerRow.CreateCell(8).SetCellValue("Pre Order No");
            headerRow.CreateCell(9).SetCellValue("Purchase Date");
            headerRow.CreateCell(10).SetCellValue("Purchase Price");
            headerRow.CreateCell(11).SetCellValue("Campaign Name");
            headerRow.CreateCell(12).SetCellValue("Created By");
            headerRow.CreateCell(13).SetCellValue("Created Name");
            headerRow.CreateCell(14).SetCellValue("Created Date");
            headerRow.CreateCell(15).SetCellValue("Shop Location");

            int colCounter = 16;

            foreach (OfferRedemption_gift gift in lst_gift)
            {
                worksheet.AddMergedRegion(new CellRangeAddress(0, 0, colCounter, colCounter +5));
                headerRow.CreateCell(colCounter).SetCellValue(gift.giftName);
                //headerRow.CreateCell(colCounter + 2).SetCellValue(gift.giftName + " Pick Up Date");
                //headerRow.CreateCell(colCounter + 3).SetCellValue(gift.giftName + " Pick Up Date");
                colCounter = colCounter + 6;
            }

            int hello = rowIndex;
            headerRow = worksheet.CreateRow(rowIndex++);
            colCounter = 16;
            foreach (OfferRedemption_gift gift in lst_gift)
            {
                headerRow.CreateCell(colCounter).SetCellValue("Pick Up Status");
                headerRow.CreateCell(colCounter + 1).SetCellValue("Pick Up Date");
                headerRow.CreateCell(colCounter + 2).SetCellValue("Update By");
                headerRow.CreateCell(colCounter + 3).SetCellValue("Update Name");
                headerRow.CreateCell(colCounter + 4).SetCellValue("Update Date");
                headerRow.CreateCell(colCounter + 5).SetCellValue("Remarks");
                colCounter = colCounter + 6;
            }


            if (lst_customer != null)
            {
                foreach (var item in lst_customer)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(!String.IsNullOrEmpty(item.name) ? Enc.Decrypt(item.name,enc_key) : "");
                    dataRow.CreateCell(1).SetCellValue(!String.IsNullOrEmpty(item.email) ? Enc.Decrypt(item.email, enc_key) : "");
                    dataRow.CreateCell(2).SetCellValue(!String.IsNullOrEmpty(item.phoneNumber) ? Enc.Decrypt(item.phoneNumber, enc_key) :"");
                    dataRow.CreateCell(3).SetCellValue(item.imei);
                    dataRow.CreateCell(4).SetCellValue(item.modelName);
                    dataRow.CreateCell(5).SetCellValue(item.deviceModel);
                    dataRow.CreateCell(6).SetCellValue(item.invoiceNo);
                    dataRow.CreateCell(7).SetCellValue(item.PromoCode);
                    dataRow.CreateCell(8).SetCellValue(item.PreOrderNo);
                    dataRow.CreateCell(9).SetCellValue(item.purchaseDate != null ? item.purchaseDate.Value.ToString("yyyy-MM-dd") : "");
                    dataRow.CreateCell(10).SetCellValue(item.price != null ? item.price.Value.ToString() : "");
                    dataRow.CreateCell(11).SetCellValue(item.campaignName);
                    dataRow.CreateCell(12).SetCellValue(item.CreatedBy);
                    dataRow.CreateCell(13).SetCellValue(item.CreatedName);
                    dataRow.CreateCell(14).SetCellValue(item.createdDateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    dataRow.CreateCell(15).SetCellValue(item.title_tc);

                    List<SESPromotionCustomerGiftDetail> lst_customer_gift = _sespromotion_services.GetSESCustomerGiftDetail(campaign_id, item.id);


                    colCounter = 16;

                    foreach (SESPromotionCustomerGiftDetail customer_gift in lst_customer_gift)
                    {
                        if (customer_gift.pickUPStatus != null)
                        {
                            dataRow.CreateCell(colCounter).SetCellValue(customer_gift.pickUPStatus.Value == 1 ? "Y" : "N");

                            if(customer_gift.pickUPStatus.Value == 1)
                            {
                                dataRow.CreateCell(colCounter + 1).SetCellValue(customer_gift.pickUpDate != null ? customer_gift.pickUpDate.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
                                dataRow.CreateCell(colCounter + 2).SetCellValue(customer_gift.lastModifiedBy);
                                dataRow.CreateCell(colCounter + 3).SetCellValue(customer_gift.lastModifiedName);
                                dataRow.CreateCell(colCounter + 4).SetCellValue(customer_gift.lastModifiedDateTime != null ? customer_gift.lastModifiedDateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");

                            }
                            else
                            {
                                dataRow.CreateCell(colCounter + 1).SetCellValue(" -- ");
                                dataRow.CreateCell(colCounter + 2).SetCellValue(" -- ");
                                dataRow.CreateCell(colCounter + 3).SetCellValue(" -- ");
                                dataRow.CreateCell(colCounter + 4).SetCellValue(" -- ");
                            }

                        }
                        else
                        {
                            dataRow.CreateCell(colCounter).SetCellValue(" -- ");
                            dataRow.CreateCell(colCounter + 1).SetCellValue(" -- ");
                            dataRow.CreateCell(colCounter + 2).SetCellValue(" -- ");
                            dataRow.CreateCell(colCounter + 3).SetCellValue(" -- ");
                            dataRow.CreateCell(colCounter + 4).SetCellValue(" -- ");
                        }

                        dataRow.CreateCell(colCounter + 5).SetCellValue(customer_gift.remarks);

                        colCounter = colCounter + 6;
                    }

                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        }

    }
}

