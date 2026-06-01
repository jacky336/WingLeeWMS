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
using System.Web.Mvc;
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
    public class CRMWorkshopEnrollmentController : BaseController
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
        public ActionResult Index()
        {

            CRMWorkshopEnrollmentListViewModel model = new CRMWorkshopEnrollmentListViewModel();
            model.lstWorkshop = _crmworkshop_services.SearchWorkshop("","","100","100");
            return View("Index", model);
        }


        [CustomAttribte("Update")]
        [HttpPost]
        public ActionResult UpdateEnrollmentTimeSlot(CRMWorkshopEnrollment model)
        {
            systemUser user = (systemUser)HttpContext.Session["User"];
            
            try
            {
                int enrollment_id = model.id;
                int new_workshop_detail_id = model.workshop_detail_id;
                //change wiaitng list to success enrollment for orginal workshop
                CRMWorkshopEnrollment enrollment_record = _crmworkshop_services.GetWorkshopEnrollmentById(enrollment_id);

                int org_workshop_detail_id = enrollment_record.workshop_detail_id;

                CRMWorkShopConfirmationMessage confirm_message = new CRMWorkShopConfirmationMessage();
                CRMWorkshopEnrollment record = new CRMWorkshopEnrollment();
                if (enrollment_record.attend_status == 0)
                {
                   CRMWorkshopEnrollment waiting_enrollment = _crmworkshop_services.GetWaitingListToConfirmList(1, enrollment_record.workshop_detail_id).FirstOrDefault();
                    if (waiting_enrollment != null)
                    {
                        waiting_enrollment.attend_status = 0;
                        record = _crmworkshop_services.UpdateCRMEnrollmentById(waiting_enrollment);

                        CRMWorkshopEnrollmentViewModel waiting_enrollment_view_model = _crmworkshop_services.GetWorkshopEnrollmentViewModelById(waiting_enrollment.id);

                        //confirm_message.workshop_detail_id = waiting_enrollment.workshop_detail_id;
                        //confirm_message.first_name = waiting_enrollment.FirstName;
                        //confirm_message.last_name = waiting_enrollment.LastName;
                        //confirm_message.phone = waiting_enrollment.Phone;
                        //confirm_message.email = waiting_enrollment.Email;
                        //confirm_message.qr_code = waiting_enrollment.qr_code;
                        //confirm_message.attend_type = 0;
                        //confirm_message.lang = waiting_enrollment.Lang;
                        //confirm_message.timeslot = waiting_enrollment_view_model.timeslot;
                        //confirm_message.title_tc = waiting_enrollment_view_model.title_tc;
                        //confirm_message.title_en = waiting_enrollment_view_model.title_en;
                        //confirm_message.location_en = waiting_enrollment_view_model.location_en;
                        //confirm_message.location_tc = waiting_enrollment_view_model.location_tc;
                        //confirm_message.course_title_en = waiting_enrollment_view_model.course_title_en;
                        //confirm_message.course_title_tc = waiting_enrollment_view_model.course_title_tc;
                        //confirm_message.date = waiting_enrollment_view_model.date;
                        //confirm_message.google_url = _location_util.GetGoogleMapLink(waiting_enrollment_view_model.location_id, waiting_enrollment_view_model.Lang);


                        _crmworkshop_helper.SendWhatsapp(waiting_enrollment,1);
                        _crmworkshop_helper.SendConfirmationEmail(waiting_enrollment,1);
                    }

                }

                //move enrollment to other workshop
                CRMWorkshopDetail workshop = _crmworkshop_services.GetWorkshopDetailByDetailId(new_workshop_detail_id);
                CRMWorkshopEnrollment new_record = _crmworkshop_services.GetWorkshopEnrollmentById(enrollment_id);
                new_record.workshop_detail_id = new_workshop_detail_id;
                new_record.workshop_date = workshop.date;
                int is_push = 0;
                if (workshop.seat_remain > 0)
                {
                    new_record.attend_status = 0;
                    is_push = 0;
                }
                else
                {
                    new_record.attend_status = 10;
                    is_push = 1;
                }


                record = _crmworkshop_services.UpdateCRMEnrollmentById(new_record);


                //CRMWorkshopEnrollmentViewModel workshop_view_model = _crmworkshop_services.GetWorkshopEnrollmentViewModelById(new_record.id);
                //confirm_message.workshop_detail_id = workshop_view_model.workshop_detail_id;
                //confirm_message.first_name = workshop_view_model.FirstName;
                //confirm_message.last_name = workshop_view_model.LastName;
                //confirm_message.phone = workshop_view_model.Phone;
                //confirm_message.email = workshop_view_model.Email;
                //confirm_message.qr_code = workshop_view_model.qr_code;
                //confirm_message.attend_type = workshop_view_model.attend_status;
                //confirm_message.lang = workshop_view_model.Lang;
                //confirm_message.timeslot = workshop_view_model.timeslot;
                //confirm_message.title_tc = workshop_view_model.title_tc;
                //confirm_message.title_en = workshop_view_model.title_en;
                //confirm_message.location_en = workshop_view_model.location_en;
                //confirm_message.location_tc = workshop_view_model.location_tc;
                //confirm_message.course_title_en = workshop_view_model.course_title_en;
                //confirm_message.course_title_tc = workshop_view_model.course_title_tc;
                //confirm_message.date = workshop_view_model.date;
                //confirm_message.google_url = _location_util.GetGoogleMapLink(workshop_view_model.location_id, workshop_view_model.Lang);
                //SendCRMWhatsapp(confirm_message);
                _crmworkshop_helper.SendConfirmationEmail(new_record, is_push);
                _crmworkshop_helper.SendWhatsapp(new_record, is_push);


                //update quota
                //CRMWorkshopDetail workshop_detail = _services.GetWorkshopDetailByDetailId(org_workshop_detail_id);
                int result1 = _crmworkshop_services.UpdateWorkshopSeatRemain(org_workshop_detail_id);
                int result2 = _crmworkshop_services.UpdateWorkshopSeatRemain(new_workshop_detail_id);

                //workshop_detail = _services.GetWorkshopDetailByDetailId(new_workshop_detail_id);
                //workshop_detail = _services.UpdateCRMWorkshopDetailById(workshop_detail);

                RSVP_TimeSlot_Log change_log = new RSVP_TimeSlot_Log();
                change_log.enrollment_id = new_record.id;
                change_log.org_course_id = org_workshop_detail_id;
                change_log.new_course_id = new_workshop_detail_id;
                change_log.updated_datetime = DateTime.Now;
                change_log.updated_by = user.id;
                int log_id = _crmworkshop_services.AddChangeTimeslotLog(change_log);


                return Json(new { success = true, responseText = false, data = model }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }



        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(CRMWorkshopEnrollmentListViewModel model)
        {
            if(!String.IsNullOrEmpty(model.email))
            {
                model.email = Enc.Encrypt(model.email, enc_key);
            }

            if (!String.IsNullOrEmpty(model.phone))
            {
                model.phone = Enc.Encrypt(model.phone, enc_key);
            }

            CRMWorkshopEnrollmentListViewModel view_model = new CRMWorkshopEnrollmentListViewModel();
            model.lstWorkshop = _crmworkshop_services.SearchWorkshop("", "", "100", "100");
            model.lstEnrollment = _crmworkshop_services.SearchWorkshopEnrollment(model.title,model.email, model.phone);


            List<CRMWorkshopEnrollmentViewModel> decrypt_enrollment_list = new List<CRMWorkshopEnrollmentViewModel>();
            foreach (CRMWorkshopEnrollmentViewModel item in model.lstEnrollment)
            {
                CRMWorkshopEnrollmentViewModel data = new CRMWorkshopEnrollmentViewModel
                {
                    id = item.id,
                    workshop_detail_id = item.workshop_detail_id,
                    campaign_code = item.campaign_code,
                    title_tc = item.title_tc,
                    title_en = item.title_en,
                    location_tc = item.location_tc,
                    location_en = item.location_en,
                    attend_status = item.attend_status,
                    timeslot = item.timeslot,
                    date = item.date,
                    enroll_timestamp = item.enroll_timestamp,
                    FirstName = Enc.Decrypt(item.FirstName, enc_key),
                    LastName = Enc.Decrypt(item.LastName, enc_key),
                    Email = Enc.Decrypt(item.Email,enc_key),
                    Phone = Enc.Decrypt(item.Phone,enc_key),
                    Lang = item.Lang,
                    Newsletter = item.Newsletter,
                    sua_id = item.sua_id,
                    change_count = item.change_count,
                    qr_code = item.qr_code,
                    attend_datetime = item.attend_datetime,
                    remarks = item.remarks,
                    remarks2 = item.remarks2,
                    workshop_id = item.workshop_id,
                    course_title_tc = item.course_title_tc,
                    course_title_en = item.course_title_en,
                    location_id = item.location_id
                };

                decrypt_enrollment_list.Add(data);
            }

            model.lstEnrollment = decrypt_enrollment_list;

            return View("Index", model);
        }


        [CustomAttribte("Read")]
        [HttpGet]
        public ActionResult GetCRMWorkshopEnrollmentById(int id)
        {
            try
            {
                CRMWorkshopEnrollmentViewModel model = _crmworkshop_services.GetWorkshopEnrollmentViewModelById(id);
                model.FirstName = Enc.Decrypt(model.FirstName, enc_key);
                model.LastName = Enc.Decrypt(model.LastName, enc_key);
                model.Phone = Enc.Decrypt(model.Phone, enc_key);
                model.Email = Enc.Decrypt(model.Email, enc_key);
                return Json(new { success = true, responseText = false, data = model }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        [CustomAttribte("Read")]
        public ActionResult ExportToExcel(string title,string email,string phone)
        {
            List<CRMWorkshopEnrollmentViewModel> data = _crmworkshop_services.SearchWorkshopEnrollment(title, email, phone);
            //return null;
            IWorkbook workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet("Sheet1");

            int rowIndex = 0;
            IRow headerRow = worksheet.CreateRow(rowIndex++);
            headerRow.CreateCell(0).SetCellValue("Campaign Code");
            headerRow.CreateCell(1).SetCellValue("Workshop");
            headerRow.CreateCell(2).SetCellValue("Date");
            headerRow.CreateCell(3).SetCellValue("Location");
            headerRow.CreateCell(4).SetCellValue("Timeslot");
            headerRow.CreateCell(5).SetCellValue("First Name");
            headerRow.CreateCell(6).SetCellValue("Last Name");
            headerRow.CreateCell(7).SetCellValue("Email");
            headerRow.CreateCell(8).SetCellValue("Phone");
            headerRow.CreateCell(9).SetCellValue("Enroll Datetime");
            headerRow.CreateCell(10).SetCellValue("Attend Status");
            headerRow.CreateCell(11).SetCellValue("Attend Datetime");
            headerRow.CreateCell(12).SetCellValue("Newsletter");
            headerRow.CreateCell(13).SetCellValue("Language");
            headerRow.CreateCell(14).SetCellValue("QR Code");
            headerRow.CreateCell(15).SetCellValue("Remarks");
            headerRow.CreateCell(16).SetCellValue("Remarks 2");
            headerRow.CreateCell(17).SetCellValue("Change Count");
            headerRow.CreateCell(18).SetCellValue("Id");

            if (data != null)
            {
                foreach (var item in data)
                {
                    IRow dataRow = worksheet.CreateRow(rowIndex++);
                    dataRow.CreateCell(0).SetCellValue(item.campaign_code);
                    dataRow.CreateCell(1).SetCellValue(item.title_tc);
                    dataRow.CreateCell(2).SetCellValue(item.date);
                    dataRow.CreateCell(3).SetCellValue(item.location_tc);
                    dataRow.CreateCell(4).SetCellValue(item.timeslot);
                    dataRow.CreateCell(5).SetCellValue(Enc.Decrypt(item.FirstName,enc_key));
                    dataRow.CreateCell(6).SetCellValue(Enc.Decrypt(item.LastName,enc_key));
                    dataRow.CreateCell(7).SetCellValue(Enc.Decrypt(item.Email,enc_key));
                    dataRow.CreateCell(8).SetCellValue(Enc.Decrypt(item.Phone,enc_key));
                    dataRow.CreateCell(9).SetCellValue(item.enroll_timestamp.ToString("yyyy-MM-dd HH:mm:ss"));
                    if (item.attend_status == 0)
                    {
                        dataRow.CreateCell(10).SetCellValue("Pending");
                    }
                    else if (item.attend_status == 1)
                    {
                        dataRow.CreateCell(10).SetCellValue("Attended");
                    }
                    else if (item.attend_status == 2)
                    {
                        dataRow.CreateCell(10).SetCellValue("Attended (Walk in)");
                    }
                    else if (item.attend_status == 10)
                    {
                        dataRow.CreateCell(10).SetCellValue("On waiting list");
                    }
                    else if (item.attend_status == -1)
                    {
                        dataRow.CreateCell(10).SetCellValue("Cancelled");
                    }

                    if (item.attend_datetime != null)
                    {
                        dataRow.CreateCell(11).SetCellValue(item.attend_datetime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    dataRow.CreateCell(12).SetCellValue(item.Newsletter);
                    dataRow.CreateCell(13).SetCellValue(item.Lang);
                    dataRow.CreateCell(14).SetCellValue(item.qr_code);
                    dataRow.CreateCell(15).SetCellValue(item.remarks);
                    dataRow.CreateCell(16).SetCellValue(item.remarks2);
                    dataRow.CreateCell(17).SetCellValue(item.change_count);
                    dataRow.CreateCell(18).SetCellValue(item.id);
                }
            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);

            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "export.xlsx");
        }


        //[HttpGet]
        //public ActionResult GetCRMWorkshopDetailByWorkShopId(int workshop_id)
        //{
        //    try
        //    {
        //        CRMWorkshop workshop = _services.GetCRMWorkshopById(workshop_id);
        //        List<CRMWorkshopDetailViewModel> workshop_detail = _services.GetWorkshopDetailById(workshop_id);
        //        if (workshop.publish_type != "2")
        //        {
        //            workshop_detail = workshop_detail.Where(x => x.seat_remain > 0 || x.workshop_id == workshop_id).ToList();
        //        }

        //        return Json(new { success = true, responseText = false, data = workshop_detail }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
        //    }
        //}



        //[HttpGet]
        //public ActionResult GetCRMWorkshopById(int id)
        //{
        //    try
        //    {
        //        List<CRMWorkshopDetailViewModel> model = _services.GetWorkshopDetailById(id);
        //        return Json(new { success = true, responseText = false, data = model }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, responseText = ex.ToString() }, JsonRequestBehavior.AllowGet);
        //    }
        //}
    }
}

