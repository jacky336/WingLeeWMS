using ClubsAPI.Common;
using ClubsCRM.Model.Model;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Services.services;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication.Common;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class DigitalFormController : BaseController
    {
        private HomeLandingSevices _landing_services = new HomeLandingSevices();
        private TrainerServices _trainer_services = new TrainerServices();

        //private List<SelectListItem> lstStatus = new List<SelectListItem> {
        //    new SelectListItem { Text = "All", Value = "100"},
        //    new SelectListItem { Text = "Enable", Value = "1" },
        //    new SelectListItem { Text = "Disable", Value = "0" },
        //};

        // GET: BlogLanding
        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {
            DigitalFormViewModel model = new DigitalFormViewModel();

            if (Session["search_title"] != null && isBack == 1)
            {
                model.title = Session["search_title"].ToString();
                model.status = Session["search_status"].ToString();
                model.campaign_code = Session["search_code"].ToString();

                List<DigitalFormCampaign> lst_campaign = _digital_form_services.SearchDigitalForm(model.campaign_code, model.title,model.status);

                model.lstCampaign = lst_campaign;
            }
            return View("Index", model);
        }


        [HttpPost]
        [CustomAttribte("Read")]
        public ActionResult Index(DigitalFormViewModel model)
        {
            List<DigitalFormCampaign> lst_campaign = _digital_form_services.SearchDigitalForm(model.campaign_code, model.title, model.status);
            Session["search_title"] = model.title != null ? model.title : "";
            Session["search_code"] = model.campaign_code != null ? model.campaign_code : "";
            Session["search_status"] = model.status != null ? model.status : "100";
            model.lstCampaign = lst_campaign;

            return View("Index", model);
        }

        [CustomAttribte("Create")]
        public ActionResult DigitalFormCreate()
        {
            return View();
        }

        [HttpPost, ValidateInput(false)]
        [CustomAttribte("Create")]
        public ActionResult DigitalFormCreate(DigitalFormModel form_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];

            DigitalFormCampaign check_campaign_code = _digital_form_services.GetDigitalFormCampaignByCampaignCode(form_model.campaign_code);

            if(check_campaign_code != null)
            {
                ModelState.AddModelError("campaign_code", "Campaign code is duplicated");
            }

            if (ModelState.IsValid)
            {
                DigitalFormCampaign campaign = new DigitalFormCampaign();
                campaign.campaign_code = form_model.campaign_code;
                campaign.campaign_name_tc = form_model.campaign_name_tc;
                campaign.campaign_name_en = form_model.campaign_name_en;
                campaign.check_type = form_model.check_type;

                if (!String.IsNullOrEmpty(form_model.html_tc))
                {
                    campaign.html_tc = string.Join(" ", form_model.html_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(form_model.html_tc))
                {
                    campaign.html_en = string.Join(" ", form_model.html_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(form_model.consent_tc))
                {
                    campaign.consent_tc = string.Join(" ", form_model.consent_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(form_model.consent_en))
                {
                    campaign.consent_en = string.Join(" ", form_model.consent_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(form_model.thankyou_tc))
                {
                    campaign.thankyou_tc = string.Join(" ", form_model.thankyou_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(form_model.thankyou_en))
                {
                    campaign.thankyou_en = string.Join(" ", form_model.thankyou_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(form_model.newsletter_tc))
                {
                    campaign.newsletter_tc = string.Join(" ", form_model.newsletter_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(form_model.newsletter_en))
                {
                    campaign.newsletter_en = string.Join(" ", form_model.newsletter_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                campaign.display_firstname = form_model.display_firstname;
                campaign.firstname_mandatory = form_model.firstname_mandatory;
                campaign.display_lastname = form_model.display_lastname;
                campaign.lastname_mandatory = form_model.lastname_mandatory;
                campaign.display_email = form_model.display_email;
                campaign.email_mandatory = form_model.email_mandatory;
                campaign.display_phone = form_model.display_phone;
                campaign.phone_mandatory = form_model.phone_mandatory;
                campaign.status = form_model.status;
                campaign.display_interest = form_model.display_interest;
                campaign.interest_mandatory = form_model.display_interest == 0 ? (short)0 : form_model.interest_mandatory;
                campaign.display_telecom = form_model.display_telecom;
                campaign.telecom_mandatory = form_model.display_telecom == 0 ? (short)0 : form_model.telecom_mandatory;
                campaign.display_join_clubs = form_model.display_join_clubs;
                campaign.display_imei = form_model.display_imei;
                campaign.imei_mandatory = form_model.display_imei == 0 ? (short)0 : form_model.imei_mandatory;
                campaign.check_imei = form_model.imei_mandatory == 0 ? (short)0 : form_model.check_imei;
                campaign.display_cta = form_model.display_cta;
                campaign.cta_url_tc = form_model.cta_url_tc;
                campaign.cta_url_en = form_model.cta_url_en;
                campaign.cta_label_tc = form_model.cta_label_tc;
                campaign.cta_label_en = form_model.cta_label_en;
                campaign.url_referral = form_model.url_referral;
                campaign.non_referral_redirect_tc = form_model.non_referral_redirect_tc;
                campaign.non_referral_redirect_en = form_model.non_referral_redirect_en;
                campaign.display_consent = form_model.display_consent;
                campaign.display_newsletter = form_model.display_newsletter;
                campaign.cta_type = form_model.cta_type;

                if (!String.IsNullOrEmpty(form_model.close_date))
                {
                    campaign.close_date = DateTime.ParseExact(form_model.close_date, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                }

                campaign.display_file = form_model.display_file;
                campaign.file_label_tc = form_model.file_label_tc;
                campaign.file_label_en = form_model.file_label_en;
                campaign.file_mandatory = form_model.display_file == 0 ? (short)0 : form_model.file_mandatory;
                campaign.kv_desktop_tc = _file_util.UploadFiletoPublic(form_model.kv_desktop_tc, @"\edm_banner\");
                campaign.kv_mobile_tc = _file_util.UploadFiletoPublic(form_model.kv_mobile_tc, @"\edm_banner\");
                campaign.kv_desktop_en = _file_util.UploadFiletoPublic(form_model.kv_desktop_en, @"\edm_banner\");
                campaign.kv_mobile_en = _file_util.UploadFiletoPublic(form_model.kv_mobile_en, @"\edm_banner\");


                ViewBag.Error = false;
                campaign.created_by = user.id;
                campaign.created_datetime = DateTime.Now;
                campaign.is_deleted = 0;
                form_model.id = _digital_form_services.DigitalFormCampaignCreate(campaign);

                if(form_model.display_imei == 1 && form_model.check_imei == 2 && form_model.model_list != null && form_model.model_list.ContentLength > 0)
                {
                    ImportModelList(form_model.model_list, form_model.id);
                }

                ViewBag.Message = "Record created";
                ModelState.Clear();
                return RedirectToAction("DigitalFormUpdate", new { id = form_model.id, redirectType = "create" });

            }
            else
            {
                return View();
            }

        }

        
        public bool ImportModelList(HttpPostedFileBase model_list,int campaign_id)
        {
            try
            {               
                // Verify that the file is an Excel file (optional)
                if (model_list.FileName.EndsWith(".xls") || model_list.FileName.EndsWith(".xlsx") || model_list.FileName.EndsWith(".csv"))
                {
                    // Read the Excel file
                    using (var stream = model_list.InputStream)
                    {
                        IWorkbook workbook;
                        if (model_list.FileName.EndsWith(".xls"))
                        {
                            workbook = new HSSFWorkbook(stream); // For Excel 97-2003 format (.xls)
                        }
                        else
                        {
                            workbook = new XSSFWorkbook(stream); // For Excel 2007 and above format (.xlsx)
                        }

                        //_services.ClearRSVPExclusiveTable();

                        // Access the worksheet
                        ISheet worksheet = workbook.GetSheetAt(0); // Assuming the first worksheet

                        IRow excelRow = worksheet.GetRow(1);

                        //add workshop

                        bool remove_record = _digital_form_services.RemoveDigitalFormDeviceModel(campaign_id);

                        if (remove_record)
                        {
                            //add workshop detail
                            for (int row = 1; row <= worksheet.LastRowNum; row++)
                            {
                                excelRow = worksheet.GetRow(row);
                                if (excelRow != null)
                                {
                                    if (excelRow.GetCell(0) != null)
                                    {
                                        DigitalFormDeviceModel record = new DigitalFormDeviceModel();
                                        record.model = excelRow.GetCell(0) != null ? excelRow.GetCell(0).ToString() : "";
                                        record.campaign_id = campaign_id;
                                        bool result = _digital_form_services.InsertDigitalFormDeviceModel(record);
                                    }

                                }
                            }
                        }

                    }

                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch(Exception ex)
            {
                return false;
            }
        }


        [CustomAttribte("Read")]
        public ActionResult ExportDeviceList(int campaign_id)
        {
            List<DigitalFormDeviceModel> data = _digital_form_services.GetDeviceModeByCampaignId(campaign_id);
            //return null;
            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);
            headerRow.CreateCell(0).SetCellValue("Device Model");


            if (data != null)
            {
                foreach (var item in data)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(item.model);

                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        }


        [CustomAttribte("Read")]
        public ActionResult DigitalFormUpdate(int id = 0, string redirectType = "")
        {

            if (redirectType == "create")
            {
                ViewBag.Error = false;
                ViewBag.Message = "Record created";
            }

            DigitalFormCampaign campaign = _digital_form_services.GetDigitalFromByCampaignId(id);

            if (campaign != null)
            {
                DigitalFormModel view_model = new DigitalFormModel();

                view_model.id = campaign.id;
                view_model.campaign_code = campaign.campaign_code;
                view_model.campaign_name_tc = campaign.campaign_name_tc;
                view_model.campaign_name_en = campaign.campaign_name_en;
                //view_model.kv_desktop_tc_src = campaign.kv_desktop_tc;
                //view_model.kv_desktop_en_src = campaign.kv_desktop_en;
                //view_model.kv_mobile_tc_src = campaign.kv_mobile_tc;
                //view_model.kv_mobile_en_src = campaign.kv_mobile_en;

                if (!String.IsNullOrEmpty(campaign.html_tc))
                {
                    view_model.html_tc = string.Join(" ", campaign.html_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(campaign.html_en))
                {
                    view_model.html_en = string.Join(" ", campaign.html_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }


                if (!String.IsNullOrEmpty(campaign.thankyou_tc))
                {
                    view_model.thankyou_tc = string.Join(" ", campaign.thankyou_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(campaign.thankyou_en))
                {
                    view_model.thankyou_en = string.Join(" ", campaign.thankyou_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(campaign.consent_tc))
                {
                    view_model.consent_tc = string.Join(" ", campaign.consent_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(campaign.consent_en))
                {
                    view_model.consent_en = string.Join(" ", campaign.consent_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(campaign.newsletter_tc))
                {
                    view_model.newsletter_tc = string.Join(" ", campaign.newsletter_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }

                if (!String.IsNullOrEmpty(campaign.newsletter_en))
                {
                    view_model.newsletter_en = string.Join(" ", campaign.newsletter_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                }


                view_model.display_firstname = campaign.display_firstname;
                view_model.firstname_mandatory = campaign.firstname_mandatory;
                view_model.display_lastname = campaign.display_lastname;
                view_model.lastname_mandatory = campaign.lastname_mandatory;
                view_model.display_email = campaign.display_email;
                view_model.email_mandatory = campaign.email_mandatory;
                view_model.display_phone = campaign.display_phone;
                view_model.phone_mandatory = campaign.phone_mandatory;
                view_model.url_referral = campaign.url_referral;
                view_model.non_referral_redirect_tc = campaign.non_referral_redirect_tc;
                view_model.non_referral_redirect_en = campaign.non_referral_redirect_en;
                view_model.check_type = campaign.check_type;
                view_model.display_interest = campaign.display_interest;
                view_model.interest_mandatory = campaign.interest_mandatory;
                view_model.display_telecom = campaign.display_telecom;
                view_model.telecom_mandatory = campaign.telecom_mandatory;
                view_model.display_imei = campaign.display_imei;
                view_model.imei_mandatory = campaign.imei_mandatory;
                view_model.display_join_clubs = campaign.display_join_clubs;
                view_model.display_cta = campaign.display_cta;
                view_model.cta_type = campaign.cta_type;
                view_model.cta_url_tc = campaign.cta_url_tc;
                view_model.cta_url_en = campaign.cta_url_en;
                view_model.cta_label_tc = campaign.cta_label_tc;
                view_model.cta_label_en = campaign.cta_label_en;
                view_model.check_imei = campaign.check_imei;
                view_model.display_file = campaign.display_file;
                view_model.file_label_tc = campaign.file_label_tc;
                view_model.file_label_en = campaign.file_label_en;
                view_model.file_mandatory = campaign.file_mandatory;
                view_model.kv_desktop_tc_src = String.IsNullOrEmpty(campaign.kv_desktop_tc) ? "" : campaign.kv_desktop_tc;
                view_model.kv_desktop_en_src = String.IsNullOrEmpty(campaign.kv_desktop_en) ? "" : campaign.kv_desktop_en;
                view_model.kv_mobile_tc_src = String.IsNullOrEmpty(campaign.kv_mobile_tc) ? "" : campaign.kv_mobile_tc;
                view_model.kv_mobile_en_src = String.IsNullOrEmpty(campaign.kv_mobile_en) ? "" : campaign.kv_mobile_en;
                view_model.display_consent = campaign.display_consent;
                view_model.display_newsletter = campaign.display_newsletter;

                if (campaign.close_date.HasValue)
                {
                    view_model.close_date = campaign.close_date.Value.ToString("yyyy-MM-dd HH:mm:ss");
                }

                view_model.status = campaign.status;
                            
                view_model.lst_question = GetQuestionByCampaignId(id);

                return View(view_model);

            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [HttpPost, ValidateInput(false)]
        [CustomAttribte("Update")]
        public ActionResult DigitalFormUpdate(DigitalFormModel form_model)
        {
            ViewBag.Error = true;
            ViewBag.Message = "";
            systemUser user = (systemUser)HttpContext.Session["User"];

            ModelState["campaign_code"].Errors.Clear();

            DigitalFormCampaign campaign = new DigitalFormCampaign();

            if (!String.IsNullOrEmpty(form_model.html_tc))
            {
                form_model.html_tc = string.Join(" ", form_model.html_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim(); ;
                campaign.html_tc = form_model.html_tc;
            }

            if (!String.IsNullOrEmpty(form_model.html_en))
            {
                form_model.html_en = string.Join(" ", form_model.html_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                campaign.html_en = form_model.html_en;
            }

            if (!String.IsNullOrEmpty(form_model.thankyou_tc))
            {
                form_model.thankyou_tc = string.Join(" ", form_model.thankyou_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim(); ;
                campaign.thankyou_tc = form_model.thankyou_tc;
            }

            if (!String.IsNullOrEmpty(form_model.thankyou_en))
            {
                form_model.thankyou_en = string.Join(" ", form_model.thankyou_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                campaign.thankyou_en = form_model.thankyou_en;
            }

            if (!String.IsNullOrEmpty(form_model.consent_tc))
            {
                form_model.consent_tc = string.Join(" ", form_model.consent_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim(); ;
                campaign.consent_tc = form_model.consent_tc;
            }

            if (!String.IsNullOrEmpty(form_model.consent_en))
            {
                form_model.consent_en = string.Join(" ", form_model.consent_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                campaign.consent_en = form_model.consent_en;
            }

            if (!String.IsNullOrEmpty(form_model.newsletter_tc))
            {
                form_model.newsletter_tc = string.Join(" ", form_model.newsletter_tc.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim(); ;
                campaign.newsletter_tc = form_model.newsletter_tc;
            }

            if (!String.IsNullOrEmpty(form_model.newsletter_en))
            {
                form_model.newsletter_en = string.Join(" ", form_model.newsletter_en.Split(new[] { '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Replace("  ", " ").Trim();
                campaign.newsletter_en = form_model.newsletter_en;
            }


            if (ModelState.IsValid)
            {

                ViewBag.Error = false;
                campaign.id = form_model.id;
                campaign.campaign_name_tc = form_model.campaign_name_tc;
                campaign.campaign_name_en = form_model.campaign_name_en;
                

                form_model.imei_mandatory = form_model.display_imei == 0 ? (short)0 : form_model.imei_mandatory;
                form_model.check_imei = form_model.imei_mandatory == 0 ? (short)0 : form_model.check_imei;
                form_model.interest_mandatory = form_model.display_interest == 0 ? (short)0 : form_model.interest_mandatory;
                form_model.telecom_mandatory = form_model.display_telecom == 0 ? (short)0 : form_model.telecom_mandatory;
                form_model.file_mandatory = form_model.display_file == 0 ? (short)0 : form_model.file_mandatory;


                campaign.display_firstname = form_model.display_firstname;
                campaign.firstname_mandatory = form_model.firstname_mandatory;
                campaign.display_lastname = form_model.display_lastname;
                campaign.lastname_mandatory = form_model.lastname_mandatory;
                campaign.display_email = form_model.display_email;
                campaign.email_mandatory = form_model.email_mandatory;
                campaign.display_phone = form_model.display_phone;
                campaign.phone_mandatory = form_model.phone_mandatory;
                campaign.check_type = form_model.check_type;
                campaign.check_imei = form_model.check_imei;
                campaign.display_imei = form_model.display_imei;
                campaign.imei_mandatory = form_model.imei_mandatory;
                campaign.display_interest = form_model.display_interest;
                campaign.interest_mandatory = form_model.interest_mandatory;
                campaign.display_telecom = form_model.display_telecom;
                campaign.telecom_mandatory = form_model.telecom_mandatory;
                campaign.display_join_clubs = form_model.display_join_clubs;
                campaign.display_file = form_model.display_file;
                campaign.file_label_tc = form_model.file_label_tc;
                campaign.file_label_en = form_model.file_label_en;
                campaign.file_mandatory = form_model.file_mandatory;
                campaign.status = form_model.status;
                campaign.display_cta = form_model.display_cta;
                campaign.cta_type = form_model.cta_type;
                campaign.cta_url_tc = form_model.cta_url_tc;
                campaign.cta_url_en = form_model.cta_url_en;
                campaign.cta_label_tc = form_model.cta_label_tc;
                campaign.cta_label_en = form_model.cta_label_en;
                campaign.url_referral = form_model.url_referral;
                campaign.non_referral_redirect_tc = form_model.non_referral_redirect_tc;
                campaign.non_referral_redirect_en = form_model.non_referral_redirect_en;
                campaign.display_consent = form_model.display_consent;
                campaign.display_newsletter = form_model.display_newsletter;

                campaign.updated_by = user.id;
                campaign.updated_datetime = DateTime.Now;

                if (!String.IsNullOrEmpty(form_model.close_date))
                {
                    campaign.close_date = DateTime.ParseExact(form_model.close_date, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                }


                if (form_model.kv_desktop_tc == null)
                {
                    campaign.kv_desktop_tc = !String.IsNullOrEmpty(form_model.kv_desktop_tc_src) ? form_model.kv_desktop_tc_src : null;
                }
                else
                {
                    campaign.kv_desktop_tc = _file_util.UploadFiletoPublic(form_model.kv_desktop_tc, @"\edm_banner\");
                    form_model.kv_desktop_tc_src = campaign.kv_desktop_tc;
                }


                if (form_model.kv_desktop_en == null)
                {
                    campaign.kv_desktop_en = !String.IsNullOrEmpty(form_model.kv_desktop_en_src) ? form_model.kv_desktop_en_src : null;
                }
                else
                {
                    campaign.kv_desktop_en = _file_util.UploadFiletoPublic(form_model.kv_desktop_en, @"\edm_banner\");
                    form_model.kv_desktop_en_src = campaign.kv_desktop_en;
                }

                if (form_model.kv_mobile_tc == null)
                {
                    campaign.kv_mobile_tc = !String.IsNullOrEmpty(form_model.kv_mobile_tc_src) ? form_model.kv_mobile_tc_src : null;
                }
                else
                {
                    campaign.kv_mobile_tc = _file_util.UploadFiletoPublic(form_model.kv_mobile_tc, @"\edm_banner\");
                    form_model.kv_mobile_tc_src = campaign.kv_mobile_tc;
                }


                if (form_model.kv_mobile_en == null)
                {
                    campaign.kv_mobile_en = !String.IsNullOrEmpty(form_model.kv_mobile_en_src) ? form_model.kv_mobile_en_src : null;
                }
                else
                {
                    campaign.kv_mobile_en = _file_util.UploadFiletoPublic(form_model.kv_mobile_en, @"\edm_banner\");
                    form_model.kv_mobile_en_src = campaign.kv_mobile_en;
                }


                bool result = _digital_form_services.UpdateDigitalFormCampaignById(campaign);
                //form_model.kv_desktop_tc_src = campaign.kv_desktop_tc == null ? form_model.kv_desktop_tc_src : campaign.kv_desktop_tc;
                //form_model.kv_mobile_tc_src = campaign.kv_mobile_tc == null ? form_model.kv_mobile_tc_src : campaign.kv_mobile_tc;
                //form_model.kv_desktop_en_src = campaign.kv_desktop_en == null ? form_model.kv_desktop_en_src : campaign.kv_desktop_en;
                //form_model.kv_mobile_en_src = campaign.kv_mobile_en == null ? form_model.kv_mobile_en_src : campaign.kv_mobile_en;

                form_model.lst_question = GetQuestionByCampaignId(campaign.id);

                if (form_model.display_imei == 1 && form_model.check_imei == 2 && form_model.model_list != null && form_model.model_list.ContentLength > 0)
                {
                    bool import_result = ImportModelList(form_model.model_list, campaign.id);
                }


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
            return View(form_model);

        }


        [HttpPost]
        [CustomAttribte("Delete")]
        public ActionResult DigitalFormCampaignDelete(int campaign_id)
        {
            systemUser user = (systemUser)HttpContext.Session["User"];
            DigitalFormCampaign campaign = new DigitalFormCampaign()
            {
                id = campaign_id,
                deleted_by = user.id,
                deleted_datetime = DateTime.Now,
                is_deleted = 1
            };

            bool result = _digital_form_services.DigitalFormCampaignDelete(campaign);

            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);

        }



        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult DigitalFormQuestionCreate()
        {
            bool isSuccess = false;
            string error_message = "";


            string input_type = HttpContext.Request.Form["input_type"];
            string label_tc = HttpContext.Request.Form["label_tc"];
            string label_en = HttpContext.Request.Form["label_en"];
            string option_tc = HttpContext.Request.Form["option_tc"];
            string option_en = HttpContext.Request.Form["option_en"];
            string max_option = HttpContext.Request.Form["max_option"];
            string maxlength = HttpContext.Request.Form["maxlength"];
            string status = HttpContext.Request.Form["status"];
            string start_date = HttpContext.Request.Form["start_date"];
            string end_date = HttpContext.Request.Form["end_date"];
            string campaign_id = HttpContext.Request.Form["campaign_id"];
            string mandatory = HttpContext.Request.Form["mandatory"];


            try
            {
                

                if (String.IsNullOrEmpty(label_tc) || String.IsNullOrEmpty(label_en))
                {
                    ModelState.AddModelError("error", "Label Name could not be null");
                }


                if(input_type == "select" || input_type == "checkbox" || input_type == "radio")
                {
                    if (String.IsNullOrEmpty(option_tc) || String.IsNullOrEmpty(option_en))
                    {
                        ModelState.AddModelError("error", "Option could not be null");
                    }
                    else
                    {
                        string[] arr_option_tc = option_tc.Split(',');
                        string[] arr_option_en = option_en.Split(',');

                        if(arr_option_tc.Length != arr_option_en.Length)
                        {
                            ModelState.AddModelError("error", "number of TC and EN option not match");
                        }
                    }
                }

                if (!String.IsNullOrEmpty(maxlength))
                {
                    if (Convert.ToInt32(maxlength) < 1)
                    {
                        ModelState.AddModelError("error", "Max length should be greater than 1");
                    }
                }

                if (!String.IsNullOrEmpty(max_option))
                {
                    if (Convert.ToInt32(max_option) < 1)
                    {
                        ModelState.AddModelError("error", "Mininum option should be greater than 1");
                    }
                }


                if (!String.IsNullOrEmpty(option_tc) || !String.IsNullOrEmpty(option_en))
                {
                    string[] arr_option_tc = option_tc.Split(',');
                    string[] arr_option_en = option_en.Split(',');

                    if (arr_option_tc.Length > 12)
                    { 
                        ModelState.AddModelError("error", "option TC should not greater than 12");
                    }

                    if (arr_option_en.Length > 12)
                    {
                        ModelState.AddModelError("error", "option EN should not greater than 12");
                    }
                }


                if (ModelState.IsValid)
                {


                    DigitalFormCampaignQuestion question = new DigitalFormCampaignQuestion();
                    question.campaign_id = Convert.ToInt32(campaign_id);
                    question.input_type = input_type;
                    question.label_tc = label_tc;
                    question.label_en = label_en;
                    question.mandatory = Convert.ToInt16(mandatory);
                    question.status = Convert.ToInt16(status);

                    if(input_type == "select" || input_type == "checkbox" || input_type == "radio")
                    {
                        question.option_tc = option_tc;
                        question.option_en = option_en;

                        if(input_type == "checkbox" && !String.IsNullOrEmpty(max_option))
                        {
                            short? intMaxOption = Convert.ToInt16(max_option);
                            question.max_option = intMaxOption > 12 ? 12 : intMaxOption;
                        }
                    }

                    if (input_type == "textarea" && !String.IsNullOrEmpty(maxlength))
                    {
                        question.maxlength = Convert.ToInt32(maxlength);
                    }

                    if (input_type == "datepicker")
                    {
                        if (!String.IsNullOrEmpty(start_date))
                        {
                            question.start_date = Convert.ToDateTime(start_date);
                        }

                        if (!String.IsNullOrEmpty(end_date))
                        {
                            question.end_date = Convert.ToDateTime(end_date);
                        }

                    }

                    question.created_by = _system_user.id;
                    question.created_datetime = DateTime.Now;
                    question.is_deleted = 0;


                    isSuccess = _digital_form_services.DigitalFormQuestionCreate(question);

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
        public ActionResult GetDigitalFormQuestionById(int id)
        {
            try
            {
                DigitalFormCampaignQuestion model = _digital_form_services.GetDigitalFormQuestionById(id);

                return Json(new { success = true, responseText = false, data = model }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        [CustomAttribte("Create")]
        public ActionResult UpdateDigitalFormQuestionById()
        {
            bool isSuccess = false;
            string error_message = "";


            string input_type = HttpContext.Request.Form["input_type"];
            string label_tc = HttpContext.Request.Form["label_tc"];
            string label_en = HttpContext.Request.Form["label_en"];
            string option_tc = HttpContext.Request.Form["option_tc"];
            string option_en = HttpContext.Request.Form["option_en"];
            string max_option = HttpContext.Request.Form["max_option"];
            string maxlength = HttpContext.Request.Form["maxlength"];
            string status = HttpContext.Request.Form["status"];
            string start_date = HttpContext.Request.Form["start_date"];
            string end_date = HttpContext.Request.Form["end_date"];
            string mandatory = HttpContext.Request.Form["mandatory"];
            string question_id = HttpContext.Request.Form["question_id"];


            try
            {

                if (String.IsNullOrEmpty(label_tc) || String.IsNullOrEmpty(label_en))
                {
                    ModelState.AddModelError("error", "Label Name could not be null");
                }


                if (input_type == "select" || input_type == "checkbox" || input_type == "radio")
                {
                    if (String.IsNullOrEmpty(option_tc) || String.IsNullOrEmpty(option_en))
                    {
                        ModelState.AddModelError("error", "Option could not be null");
                    }
                    else
                    {
                        string[] arr_option_tc = option_tc.Split(',');
                        string[] arr_option_en = option_en.Split(',');

                        if (arr_option_tc.Length != arr_option_en.Length)
                        {
                            ModelState.AddModelError("error", "number of TC and EN option not match");
                        }
                    }
                }

                if (!String.IsNullOrEmpty(maxlength))
                {
                    if (Convert.ToInt32(maxlength) < 1)
                    {
                        ModelState.AddModelError("error", "Max length should be greater than 1");
                    }
                }


                if (!String.IsNullOrEmpty(max_option))
                {
                    if (Convert.ToInt32(max_option) < 1)
                    {
                        ModelState.AddModelError("error", "Mininum option should be greater than 1");
                    }
                }


                if (!String.IsNullOrEmpty(option_tc) || !String.IsNullOrEmpty(option_en))
                {
                    string[] arr_option_tc = option_tc.Split(',');
                    string[] arr_option_en = option_en.Split(',');

                    if (arr_option_tc.Length > 12)
                    {
                        ModelState.AddModelError("error", "option TC should not greater than 12");
                    }

                    if (arr_option_en.Length > 12)
                    {
                        ModelState.AddModelError("error", "option EN should not greater than 12");
                    }
                }

                if (ModelState.IsValid)
                {


                    DigitalFormCampaignQuestion question = new DigitalFormCampaignQuestion();
                    question.id = Convert.ToInt32(question_id);
                    question.input_type = input_type;
                    question.label_tc = label_tc;
                    question.label_en = label_en;
                    question.mandatory = Convert.ToInt16(mandatory);
                    question.status = Convert.ToInt16(status);

                    if (input_type == "select" || input_type == "checkbox" || input_type == "radio")
                    {
                        question.option_tc = option_tc;
                        question.option_en = option_en;

                        if (input_type == "checkbox" && !String.IsNullOrEmpty(max_option))
                        {
                            short? intMaxOption = Convert.ToInt16(max_option);
                            question.max_option = intMaxOption > 12 ? 12 : intMaxOption;
                        }
                    }

                    if (input_type == "textarea" && !String.IsNullOrEmpty(maxlength))
                    {
                        question.maxlength = Convert.ToInt32(maxlength);
                    }

                    if (input_type == "datepicker")
                    {
                        if (!String.IsNullOrEmpty(start_date))
                        {
                            question.start_date = Convert.ToDateTime(start_date);
                        }

                        if (!String.IsNullOrEmpty(end_date))
                        {
                            question.end_date = Convert.ToDateTime(end_date);
                        }

                    }

                    question.created_by = _system_user.id;
                    question.created_datetime = DateTime.Now;
                    question.is_deleted = 0;


                    isSuccess = _digital_form_services.UpdateDigitalFormQuestionById(question);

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
        public ActionResult DigitalFormQuestionDelete(int question_id)
        {
            systemUser user = (systemUser)HttpContext.Session["User"];
            DigitalFormCampaignQuestion question = new DigitalFormCampaignQuestion()
            {
                id = question_id,
                deleted_by = user.id,
                deleted_datetime = DateTime.Now,
                is_deleted = 1
            };

            bool result = _digital_form_services.DigitalFormQuestionDelete(question);

            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);

        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult UpdateDisplayOrder(SwapDisplayOder model)
        {
            DigitalFormCampaignQuestion org_record = _digital_form_services.GetDigitalFormQuestionById(model.org_id);
            DigitalFormCampaignQuestion swap_record = _digital_form_services.GetDigitalFormQuestionById(model.swap_id);

            if (org_record != null && swap_record != null)
            {
                int org_sort_order = org_record.display_order;
                org_record.display_order = swap_record.display_order;
                swap_record.display_order = org_sort_order;
                bool result1 = _digital_form_services.UpdateDigitalFormQuestionById(org_record);
                bool result2 = _digital_form_services.UpdateDigitalFormQuestionById(swap_record);
            }
            return Json(new { success = true, responseText = "Your message successfuly sent!" }, JsonRequestBehavior.AllowGet);
        }


        [CustomAttribte("Read")]
        public ActionResult ExportToExcel(int campaign_id)
        {
            List<DigitalFormCustomer> data = _digital_form_services.GetDigitalFormCustomerByCampaignId(campaign_id);
            List<DigitalFormCampaignQuestion> lst_question = _digital_form_services.GetDigitalFormCampaignQuestionByCampaignId(campaign_id);
            //return null;
            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);
            headerRow.CreateCell(0).SetCellValue("First Name");
            headerRow.CreateCell(1).SetCellValue("Last Name");
            headerRow.CreateCell(2).SetCellValue("Email");
            headerRow.CreateCell(3).SetCellValue("Phone");
            headerRow.CreateCell(4).SetCellValue("Imei");
            headerRow.CreateCell(5).SetCellValue("Interest Product");
            headerRow.CreateCell(6).SetCellValue("Telecom");
            headerRow.CreateCell(7).SetCellValue("Join Clubs");
            headerRow.CreateCell(8).SetCellValue("Newsletter");
            headerRow.CreateCell(9).SetCellValue("Lang");
            headerRow.CreateCell(10).SetCellValue("Record Datetime");

            int columnIndex = 11;

            foreach(DigitalFormCampaignQuestion question in lst_question)
            {
                headerRow.CreateCell(columnIndex).SetCellValue(question.label_tc);
                columnIndex++;
            }



            if (data != null)
            {
                foreach (var item in data)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(Enc.Decrypt(item.first_name,enc_key));
                    dataRow.CreateCell(1).SetCellValue(Enc.Decrypt(item.last_name,enc_key));
                    dataRow.CreateCell(2).SetCellValue(Enc.Decrypt(item.email, enc_key));
                    dataRow.CreateCell(3).SetCellValue(Enc.Decrypt(item.phone, enc_key));
                    dataRow.CreateCell(4).SetCellValue(item.imei);
                    dataRow.CreateCell(5).SetCellValue(item.interest_product);
                    dataRow.CreateCell(6).SetCellValue(item.telecom);
                    dataRow.CreateCell(7).SetCellValue(!String.IsNullOrEmpty(item.sua_id) ? "Y" : "N");
                    dataRow.CreateCell(8).SetCellValue(item.newsletter);
                    dataRow.CreateCell(9).SetCellValue(item.lang);
                    dataRow.CreateCell(10).SetCellValue(item.record_datetime.ToString("yyyy-MM-dd HH:mm:ss"));

                    List<DigitalFormQuestionAndAnswer> lst_answer = _digital_form_services.GetDigitalQuestionAndAnswerByCustomer(item.id);

                    int columnIndex_2 = 11;

                    foreach (DigitalFormQuestionAndAnswer answer in lst_answer)
                    {
                        dataRow.CreateCell(columnIndex_2).SetCellValue(answer.answer);
                        columnIndex_2++;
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



        public List<DigitalFormCampaignQuestionModel> GetQuestionByCampaignId(int campaign_id)
        {
            List<DigitalFormCampaignQuestion> lst_question = _digital_form_services.GetDigitalFormCampaignQuestionByCampaignId(campaign_id);

            List<DigitalFormCampaignQuestionModel> lst_question_model = new List<DigitalFormCampaignQuestionModel>();

            for (int iCounter = 0; iCounter < lst_question.Count; iCounter++)
            {
                DigitalFormCampaignQuestionModel question_model = new DigitalFormCampaignQuestionModel();
                question_model.id = lst_question[iCounter].id;
                question_model.input_type = lst_question[iCounter].input_type;
                question_model.label_tc = lst_question[iCounter].label_tc;
                question_model.label_en = lst_question[iCounter].label_en;
                question_model.mandatory = lst_question[iCounter].mandatory;
                question_model.option_tc = lst_question[iCounter].option_tc;
                question_model.option_en = lst_question[iCounter].option_en;
                question_model.max_option = lst_question[iCounter].max_option;
                question_model.maxlength = lst_question[iCounter].maxlength;
                question_model.start_date = lst_question[iCounter].start_date;
                question_model.end_date = lst_question[iCounter].end_date;
                question_model.status = lst_question[iCounter].status;
                question_model.campaing_id = lst_question[iCounter].campaign_id;

                if (lst_question[iCounter].status == 1)
                {
                    if (iCounter > 0)
                    {
                        question_model.pre_id = lst_question[iCounter - 1].id;
                    }

                    if (iCounter < lst_question.Count - 1)
                    {
                        question_model.next_id = lst_question[iCounter + 1].id;
                    }
                }
                lst_question_model.Add(question_model);

            }

            return lst_question_model;
        }



    }
}