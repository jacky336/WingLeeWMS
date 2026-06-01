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
    public class DigitalFormCustomerController : BaseController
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
            DigitalFormCustomerViewModel model = new DigitalFormCustomerViewModel();

            if (Session["search_campaign_code"] != null && isBack == 1)
            {
                model.campaign_code = Session["search_campaign_code"].ToString();
                model.email = Session["search_email"].ToString();
                model.phone = Session["search_phone"].ToString();

                string enc_email = String.IsNullOrEmpty(model.email) ? model.email : Enc.Encrypt(model.email, enc_key);
                string enc_phone = String.IsNullOrEmpty(model.phone) ? model.phone : Enc.Encrypt(model.phone, enc_key);


                List<DigitalFormCampaignCustomer> lst_customer = _digital_form_services.SearchCustomer(model.campaign_code, enc_email, enc_phone);

                model.lst_customer = lst_customer;
            }
            return View("Index", model);
        }


        [HttpPost]
        [CustomAttribte("Read")]
        public ActionResult Index(DigitalFormCustomerViewModel model)
        {
            string enc_email = String.IsNullOrEmpty(model.email) ? model.email : Enc.Encrypt(model.email, enc_key);
            string enc_phone = String.IsNullOrEmpty(model.phone) ? model.phone : Enc.Encrypt(model.phone, enc_key);

            List<DigitalFormCampaignCustomer> lst_customer = _digital_form_services.SearchCustomer(model.campaign_code, enc_email, enc_phone);
            Session["search_campaign_code"] = model.campaign_code != null ? model.campaign_code : "";
            Session["search_email"] = model.email != null ? model.email : "";
            Session["search_phone"] = model.phone != null ? model.phone : "";
            model.lst_customer = lst_customer;

            return View("Index", model);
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
        public ActionResult DigitalFormCustomerDetail(int id = 0)
        {
              DigitalFormCustomerDetailViewModel view_model = new DigitalFormCustomerDetailViewModel();

            if(id != 0)
            {
                view_model.customer = _digital_form_services.GetDigitalFormCampaignCustomerById(id);
                view_model.lst_answer = _digital_form_services.GetDigitalQuestionAndAnswerByCustomer(id);        
                return View(view_model);

            }
            else
            {
                return RedirectToAction("Index");
            }
        }

    }
}