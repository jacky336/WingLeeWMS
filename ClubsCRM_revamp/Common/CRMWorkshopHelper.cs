using ClubsAPI.Common;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using WebApplication.Models;

namespace WebApplication.Common
{
    public class CRMWorkshopHelper
    {
        private DataEncryptionUtil _enc_util = new DataEncryptionUtil();
        private string email_folder = ConfigurationManager.AppSettings["email_template"].ToString();
        private string domian_name = ConfigurationManager.AppSettings["domain_name"].ToString();
        private LocationUtil _location_util = new LocationUtil();
        private string strKeyEnc = ConfigurationManager.AppSettings["enc_key"].ToString();
        private crmWorkshopSevices _workshop_services = new crmWorkshopSevices();
        private LogSevices _log_services = new LogSevices();
        private Whatsapp _whatsapp = new Whatsapp();


        public void SendWhatsapp(CRMWorkshopEnrollment content, int is_push_record)
        {
            CRMWorkshop crm_worskhop = _workshop_services.GetCRMWorkshopByDetailId(content.workshop_detail_id);
            if (crm_worskhop.publish_type == "2")
            {
                SendWhatsappPrivate(content, is_push_record, crm_worskhop.campaign_code);
            }
            else
            {
                //SendWhatsappGeneric(content);
            }
        }



        public void SendConfirmationEmail(CRMWorkshopEnrollment content, int is_push_record)
        {
            CRMWorkshop crm_worskhop = _workshop_services.GetCRMWorkshopByDetailId(content.workshop_detail_id);
            if (crm_worskhop.publish_type == "2")
            {
                SendConfirmationEmailPrivate(content, is_push_record, crm_worskhop.campaign_code);
            }
            else
            {
                SendConfirmationEmailGeneric(content, is_push_record);
            }
        }

        public void SendConfirmationEmailGeneric(CRMWorkshopEnrollment content, int is_push_record)
        {
            //HttpContext context = HttpContext.Current;
            //string domaiName = context.Request.Url.Host;
            string domaiName = "https://hkclubs.samsung.com";
            String dec_email = _enc_util.Decrypt(content.Email, strKeyEnc);
            String dec_firstname = _enc_util.Decrypt(content.FirstName, strKeyEnc);
            String dec_lastname = _enc_util.Decrypt(content.LastName, strKeyEnc);
            String dec_phone = _enc_util.Decrypt(content.Phone, strKeyEnc);


            CRMWorkshopEnrollmentViewModel enrollment_model = _workshop_services.GetWorkshopEnrollmentViewModelById(content.id);
            CRMWorkshop crm_worskhop = _workshop_services.GetCRMWorkshopByDetailId(content.workshop_detail_id);

            String google_url = enrollment_model.google_link_tc;

            if (content.Lang == "hk_en")
            {
                google_url = enrollment_model.google_link_eng;
            }

            bool result = false;
            //string strSotagePage = HttpContext.Current.Server.MapPath("~/");
            //String url = gems_url;
            String from_name = "Samsung HK";
            String from_mail = "noreply@hk.mkt.samsung.com";
            String to_mail = dec_email;
            String to_name = dec_firstname;
            String subject = "";
            string template = "";
            String message = "";
            //String final_url = url;
            string name = "";
            string course_name = "";
            string reg_location = "";
            string bottom_link = "";
            string subject_name = "";

            if (content.Lang == "hk_en")
            {
                if (content.FirstName == "4MAL+P3LUQhAvH348ZSoww==" && content.LastName == "4MAL+P3LUQhAvH348ZSoww==")
                {
                    subject_name = "Dear Member";
                    to_name = subject_name;
                }
                else
                {
                    subject_name = dec_firstname;
                }
            }
            else
            {
                if (content.FirstName == "4MAL+P3LUQhAvH348ZSoww==" && content.LastName == "4MAL+P3LUQhAvH348ZSoww==")
                {
                    subject_name = "親愛的會員";
                    to_name = subject_name;
                }
                else
                {
                    subject_name = dec_firstname;
                }
            }


            if (content.attend_status == 0)
            {
                if (is_push_record == 1)
                {
                    if (content.Lang == "hk_en")
                    {
                        subject = subject_name + " , your spot for the " + enrollment_model.course_title_en + " is confirmed!";
                        template = email_folder + @"workshop_enrollment_en.html";
                        name = dec_firstname + " " + dec_lastname;
                        course_name = enrollment_model.course_title_en;
                        reg_location = enrollment_model.location_en;
                        if (!String.IsNullOrEmpty(content.sua_id))
                        {
                            bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk_en";
                        }
                        else
                        {
                            bottom_link = domaiName + "/membership/inquiry?lang=hk_en";
                        }
                    }
                    else
                    {
                        subject = subject_name + " , 您的 " + enrollment_model.course_title_tc + "名額已確認！";
                        template = email_folder + @"workshop_enrollment_tc.html";
                        name = dec_lastname + " " + dec_firstname;
                        course_name = enrollment_model.course_title_tc;
                        reg_location = enrollment_model.location_tc;

                        if (!String.IsNullOrEmpty(content.sua_id))
                        {
                            bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk";
                        }
                        else
                        {
                            bottom_link = domaiName + "/membership/inquiry?lang=hk";
                        }
                    }
                }
                else
                {
                    if (content.Lang == "hk_en")
                    {
                        subject = subject_name + " , you have successfully registered the " + enrollment_model.course_title_en;
                        template = email_folder + @"workshop_enrollment_en.html";
                        name = dec_firstname + " " + dec_lastname;
                        course_name = enrollment_model.course_title_en;
                        reg_location = enrollment_model.location_en;

                        if (!String.IsNullOrEmpty(content.sua_id))
                        {
                            bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk_en";
                        }
                        else
                        {
                            bottom_link = domaiName + "/membership/inquiry?lang=hk_en";
                        }
                    }
                    else
                    {
                        subject = subject_name + " , 您已成功登記" + enrollment_model.course_title_tc;
                        template = email_folder + @"workshop_enrollment_tc.html";
                        name = dec_lastname + " " + dec_firstname;
                        course_name = enrollment_model.course_title_tc;
                        reg_location = enrollment_model.location_tc;

                        if (!String.IsNullOrEmpty(content.sua_id))
                        {
                            bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk";
                        }
                        else
                        {
                            bottom_link = domaiName + "/membership/inquiry?lang=hk";
                        }
                    }
                }
            }
            else if (content.attend_status == -1)
            {
                if (content.Lang == "hk_en")
                {
                    subject = subject_name + " , you have cancelled your registration for the " + enrollment_model.course_title_en;
                    template = email_folder + @"workshop_enrollment_cancel_en.html";
                    name = dec_firstname + " " + dec_lastname;
                    course_name = enrollment_model.course_title_en;
                    reg_location = enrollment_model.location_en;
                    bottom_link = domaiName + "/membership/smart_academy?type=event_registration&lang=hk_en";
                }
                else
                {
                    subject = subject_name + " , 您已取消登記" + enrollment_model.course_title_tc;
                    template = email_folder + @"workshop_enrollment_cancel_tc.html";
                    name = dec_lastname + " " + dec_firstname;
                    course_name = enrollment_model.course_title_tc;
                    reg_location = enrollment_model.location_tc;
                    bottom_link = domaiName + "/membership/smart_academy?type=event_registration&lang=hk";
                }
            }
            else if (content.attend_status == 10)
            {
                if (content.Lang == "hk_en")
                {
                    subject = subject_name + " , you are on the waiting list for the " + enrollment_model.course_title_en;
                    template = email_folder + @"workshop_enrollment_waiting_en.html";
                    name = dec_firstname + " " + dec_lastname;
                    course_name = enrollment_model.course_title_en;
                    reg_location = enrollment_model.location_en;
                    if (!String.IsNullOrEmpty(content.sua_id))
                    {
                        bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk_en";
                    }
                    else
                    {
                        bottom_link = domaiName + "/membership/inquiry?lang=hk_en";
                    }
                }
                else
                {
                    subject = subject_name + " , 您已在" + enrollment_model.course_title_tc + "候補名單";
                    template = email_folder + @"workshop_enrollment_waiting_tc.html";
                    name = dec_lastname + " " + dec_firstname;
                    course_name = enrollment_model.course_title_tc;
                    reg_location = enrollment_model.location_tc;
                    if (!String.IsNullOrEmpty(content.sua_id))
                    {
                        bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk";
                    }
                    else
                    {
                        bottom_link = domaiName + "/membership/inquiry?lang=hk";
                    }
                }
            }
            //else if (content.attend_status == 20)
            //{
            //    if (content.Lang == "hk_en")
            //    {
            //        subject = dec_firstname + " , your spot for the " + enrollment_model.course_title_en + " is confirmed!";
            //        template = email_folder + @"workshop_enrollment_en.html";
            //        name = dec_firstname + " " + dec_lastname;
            //        course_name = enrollment_model.course_title_en;
            //        reg_location = enrollment_model.location_en;
            //    }
            //    else
            //    {
            //        subject = dec_firstname + " , 您的 " + enrollment_model.course_title_tc + "名額已確認！";
            //        template = email_folder + @"workshop_enrollment_tc.html";
            //        name = dec_lastname + " " + dec_firstname;
            //        course_name = enrollment_model.course_title_tc;
            //        reg_location = enrollment_model.location_tc;
            //    }
            //}


            message = File.ReadAllText(template);
            message = message.Replace("{{name}}", name);
            message = message.Replace("{{email}}", dec_email);
            message = message.Replace("{{course_title}}", content.Lang == "hk_en" ? enrollment_model.course_title_en : enrollment_model.course_title_tc);
            message = message.Replace("{{contact_number}}", dec_phone);
            message = message.Replace("{{course_reg_name}}", course_name);
            message = message.Replace("{{course_reg_time}}", enrollment_model.timeslot);
            message = message.Replace("{{course_reg_location}}", reg_location);
            message = message.Replace("{{qr_code}}", domaiName + "/Media/QRCode/" + content.qr_code + ".jpg");
            message = message.Replace("{{course_date}}", enrollment_model.date);
            message = message.Replace("{{google_map}}", google_url);
            message = message.Replace("{{bottom_link}}", bottom_link);

            string encodedmessage = HttpContext.Current.Server.UrlEncode(message);
            string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

            EmailHelper email = new EmailHelper();
            email.SendEmail(postString);
            SendLog email_log = new SendLog
            {
                Send_Type = "E",
                Message = message,
                Receiver = content.Email,
                RecordDateTime = DateTime.Now,
                Send_By = 9999,
                Message_Status = "1"
            };
            int log_id = _log_services.AddSendEmailLog(email_log);

        }


        public void SendConfirmationEmailPrivate(CRMWorkshopEnrollment content, int is_push_record, string campaign_code = "")
        {
            //HttpContext context = HttpContext.Current;
            //string domaiName = context.Request.Url.Host;
            string domaiName = "https://hkclubs.samsung.com";
            String dec_email = _enc_util.Decrypt(content.Email, strKeyEnc);
            String dec_firstname = _enc_util.Decrypt(content.FirstName, strKeyEnc);
            String dec_lastname = _enc_util.Decrypt(content.LastName, strKeyEnc);
            String dec_phone = _enc_util.Decrypt(content.Phone, strKeyEnc);


            CRMWorkshopEnrollmentViewModel enrollment_model = _workshop_services.GetWorkshopEnrollmentViewModelById(content.id);
            CRMWorkshop crm_worskhop = _workshop_services.GetCRMWorkshopByDetailId(content.workshop_detail_id);

            String google_url = enrollment_model.google_link_tc;

            if (content.Lang == "hk_en")
            {
                google_url = enrollment_model.google_link_eng;
            }

            bool result = false;
            //string strSotagePage = HttpContext.Current.Server.MapPath("~/");
            //String url = gems_url;
            String from_name = "Samsung HK";
            String from_mail = "noreply@hk.mkt.samsung.com";
            String to_mail = dec_email;
            String to_name = dec_firstname;
            String subject = "";
            string template = "";
            String message = "";
            //String final_url = url;
            string name = "";
            string course_name = "";
            string reg_location = "";
            string bottom_link = "";
            string subject_name = "";

            if (content.Lang == "hk_en")
            {
                if (content.FirstName == "4MAL+P3LUQhAvH348ZSoww==" && content.LastName == "4MAL+P3LUQhAvH348ZSoww==")
                {
                    subject_name = "Dear Member";
                    to_name = subject_name;
                }
                else
                {
                    subject_name = dec_firstname;
                }
            }
            else
            {
                if (content.FirstName == "4MAL+P3LUQhAvH348ZSoww==" && content.LastName == "4MAL+P3LUQhAvH348ZSoww==")
                {
                    subject_name = "親愛的會員";
                    to_name = subject_name;
                }
                else
                {
                    subject_name = dec_firstname;
                }
            }


            if (content.attend_status == 0)
            {
                if (is_push_record == 1)
                {
                    if (content.Lang == "hk_en")
                    {
                        subject = subject_name + " , your spot for the " + enrollment_model.course_title_en + " is confirmed!";
                        template = email_folder + @"workshop_enrollment_en.html";
                        name = dec_firstname + " " + dec_lastname;
                        course_name = enrollment_model.course_title_en;
                        reg_location = enrollment_model.location_en;
                        if (!String.IsNullOrEmpty(content.sua_id))
                        {
                            bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk_en";
                        }
                        else
                        {
                            bottom_link = domaiName + "/membership/inquiry?lang=hk_en";
                        }
                    }
                    else
                    {
                        subject = subject_name + " , 您的 " + enrollment_model.course_title_tc + "名額已確認！";
                        template = email_folder + @"workshop_enrollment_tc.html";
                        name = dec_lastname + " " + dec_firstname;
                        course_name = enrollment_model.course_title_tc;
                        reg_location = enrollment_model.location_tc;

                        if (!String.IsNullOrEmpty(content.sua_id))
                        {
                            bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk";
                        }
                        else
                        {
                            bottom_link = domaiName + "/membership/inquiry?lang=hk";
                        }
                    }
                }
                else
                {
                    if (content.Lang == "hk_en")
                    {
                        subject = subject_name + " , you have successfully registered the " + enrollment_model.course_title_en;
                        template = email_folder + @"workshop_enrollment_en.html";
                        name = dec_firstname + " " + dec_lastname;
                        course_name = enrollment_model.course_title_en;
                        reg_location = enrollment_model.location_en;

                        if (!String.IsNullOrEmpty(content.sua_id))
                        {
                            bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk_en";
                        }
                        else
                        {
                            bottom_link = domaiName + "/membership/inquiry?lang=hk_en";
                        }
                    }
                    else
                    {
                        subject = subject_name + " , 您已成功登記" + enrollment_model.course_title_tc;
                        template = email_folder + @"workshop_enrollment_tc.html";
                        name = dec_lastname + " " + dec_firstname;
                        course_name = enrollment_model.course_title_tc;
                        reg_location = enrollment_model.location_tc;

                        if (!String.IsNullOrEmpty(content.sua_id))
                        {
                            bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk";
                        }
                        else
                        {
                            bottom_link = domaiName + "/membership/inquiry?lang=hk";
                        }
                    }
                }
            }
            else if (content.attend_status == -1)
            {
                if (content.Lang == "hk_en")
                {
                    subject = subject_name + " , you have cancelled your registration for the " + enrollment_model.course_title_en;
                    template = email_folder + @"workshop_enrollment_cancel_en.html";
                    name = dec_firstname + " " + dec_lastname;
                    course_name = enrollment_model.course_title_en;
                    reg_location = enrollment_model.location_en;
                    bottom_link = domaiName + "/membership/event_form?&lang=hk_en&code=" + campaign_code;
                }
                else
                {
                    subject = subject_name + " , 您已取消登記" + enrollment_model.course_title_tc;
                    template = email_folder + @"workshop_enrollment_cancel_tc.html";
                    name = dec_lastname + " " + dec_firstname;
                    course_name = enrollment_model.course_title_tc;
                    reg_location = enrollment_model.location_tc;
                    bottom_link = domaiName + "/membership/event_form?&lang=hk&code=" + campaign_code;
                }
            }
            else if (content.attend_status == 10)
            {
                if (content.Lang == "hk_en")
                {
                    subject = subject_name + " , you are on the waiting list for the " + enrollment_model.course_title_en;
                    template = email_folder + @"workshop_enrollment_waiting_en.html";
                    name = dec_firstname + " " + dec_lastname;
                    course_name = enrollment_model.course_title_en;
                    reg_location = enrollment_model.location_en;
                    if (!String.IsNullOrEmpty(content.sua_id))
                    {
                        bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk_en";
                    }
                    else
                    {
                        bottom_link = domaiName + "/membership/inquiry?lang=hk_en";
                    }
                }
                else
                {
                    subject = subject_name + " , 您已在" + enrollment_model.course_title_tc + "候補名單";
                    template = email_folder + @"workshop_enrollment_waiting_tc.html";
                    name = dec_lastname + " " + dec_firstname;
                    course_name = enrollment_model.course_title_tc;
                    reg_location = enrollment_model.location_tc;
                    if (!String.IsNullOrEmpty(content.sua_id))
                    {
                        bottom_link = domaiName + "/membership/member_zone?section=member_inquiry&lang=hk";
                    }
                    else
                    {
                        bottom_link = domaiName + "/membership/inquiry?lang=hk";
                    }
                }
            }
            //else if (content.attend_status == 20)
            //{
            //    if (content.Lang == "hk_en")
            //    {
            //        subject = dec_firstname + " , your spot for the " + enrollment_model.course_title_en + " is confirmed!";
            //        template = email_folder + @"workshop_enrollment_en.html";
            //        name = dec_firstname + " " + dec_lastname;
            //        course_name = enrollment_model.course_title_en;
            //        reg_location = enrollment_model.location_en;
            //    }
            //    else
            //    {
            //        subject = dec_firstname + " , 您的 " + enrollment_model.course_title_tc + "名額已確認！";
            //        template = email_folder + @"workshop_enrollment_tc.html";
            //        name = dec_lastname + " " + dec_firstname;
            //        course_name = enrollment_model.course_title_tc;
            //        reg_location = enrollment_model.location_tc;
            //    }
            //}


            message = File.ReadAllText(template);
            message = message.Replace("{{name}}", name);
            message = message.Replace("{{email}}", dec_email);
            message = message.Replace("{{course_title}}", content.Lang == "hk_en" ? enrollment_model.course_title_en : enrollment_model.course_title_tc);
            message = message.Replace("{{contact_number}}", dec_phone);
            message = message.Replace("{{course_reg_name}}", course_name);
            message = message.Replace("{{course_reg_time}}", enrollment_model.timeslot);
            message = message.Replace("{{course_reg_location}}", reg_location);
            message = message.Replace("{{qr_code}}", domaiName + "/Media/QRCode/" + content.qr_code + ".jpg");
            message = message.Replace("{{course_date}}", enrollment_model.date);
            message = message.Replace("{{google_map}}", google_url);
            message = message.Replace("{{bottom_link}}", bottom_link);

            string encodedmessage = HttpContext.Current.Server.UrlEncode(message);
            string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

            EmailHelper email = new EmailHelper();
            email.SendEmail(postString);
            SendLog email_log = new SendLog
            {
                Send_Type = "E",
                Message = message,
                Receiver = content.Email,
                RecordDateTime = DateTime.Now,
                Send_By = 9999,
                Message_Status = "1"
            };
            int log_id = _log_services.AddSendEmailLog(email_log);

        }


        public void SendWhatsappGeneric(CRMWorkshopEnrollment message)
        {
            String dec_email = _enc_util.Decrypt(message.Email, strKeyEnc);
            String dec_firstname = _enc_util.Decrypt(message.FirstName, strKeyEnc);
            String dec_lastname = _enc_util.Decrypt(message.LastName, strKeyEnc);
            String dec_phone = _enc_util.Decrypt(message.Phone, strKeyEnc);

            CRMWorkshopEnrollmentViewModel enrollment_model = _workshop_services.GetWorkshopEnrollmentViewModelById(message.id);

            string google_url = enrollment_model.google_link_tc;

            if (message.Lang == "en")
            {
                google_url = enrollment_model.google_link_eng;
            }

            //String google_url = _location_util.GetGoogleMapLink(enrollment_model.location_id, message.Lang);


            string template = "";
            string full_name = dec_firstname + " " + dec_lastname;
            string location = enrollment_model.location_tc;
            string workshop_name = enrollment_model.title_tc;
            HttpContext context = HttpContext.Current;
            string domaiName = context.Request.Url.Host;
            string button = domaiName + "/Media/QRCode/" + message.qr_code + ".jpg";
            OmnichatContent content = new OmnichatContent();

            if (enrollment_model.attend_status == 0)
            {
                content.trackId = "workshop_registration";
                if (message.Lang == "hk_en")
                {
                    template = "generic_rsvp_confirmation_trigger_en";
                }
                else
                {
                    template = "generic_rsvp_confirmation_trigger_tc";
                }
            }
            else if (enrollment_model.attend_status == -1)
            {
                content.trackId = "workshop_cancellation";
                if (message.Lang == "hk_en")
                {
                    template = "generic_rsvp_cancellation_trigger_en";
                    button = domaiName + "/GalaxyEvent?lang=hk_en";
                }
                else
                {
                    template = "generic_rsvp_cancellation_trigger_tc";
                    button = domaiName + "/GalaxyEvent?lang=hk";
                }
            }
            else if (enrollment_model.attend_status == 10)
            {
                content.trackId = "workshop_waiting_list";
                if (message.Lang == "hk_en")
                {
                    template = "generic_rsvp_waiting_list_trigger_en";
                    button = domaiName + "/GalaxyEvent/enquiry?lang=hk_en";
                }
                else
                {
                    template = "generic_rsvp_waiting_list_trigger_tc";
                    button = domaiName + "/GalaxyEvent/enquiry?lang=hk";
                }
            }
            else if (enrollment_model.attend_status == 20)
            {
                content.trackId = "workshop_shop_promote";
                if (message.Lang == "hk_en")
                {
                    template = "generic_rsvp_reg_success_fromwl_trigger_en";
                }
                else
                {
                    template = "generic_rsvp_reg_success_fromwl_trigger_tc";
                }
            }

            if (message.Lang == "hk_en")
            {
                content.trackId = "workshop_walkin";
                full_name = dec_firstname + " " + dec_lastname;
                location = enrollment_model.location_en;
                workshop_name = enrollment_model.title_en;
            }



            List<Parameter> listPara = new List<Parameter>();
            Parameter para = new Parameter();
            para.type = "text";
            para.text = button;
            listPara.Add(para);

            List<Component> listComponent = new List<Component>();
            Component component = new Component();
            component.type = "button";
            component.index = "0";
            component.sub_type = "url";
            component.parameters = listPara;
            listComponent.Add(component);

            if (enrollment_model.attend_status == 0 || enrollment_model.attend_status == 20)
            {
                List<Parameter> listPara2 = new List<Parameter>();
                Parameter para2_1 = new Parameter();
                para2_1.type = "text";
                para2_1.text = google_url;

                listPara2.Add(para2_1);

                //component 3
                Component component2 = new Component();
                component2.type = "button";
                component2.index = "1";
                component2.sub_type = "url";
                component2.parameters = listPara2;
                listComponent.Add(component2);

            }

            List<Parameter> listPara1 = new List<Parameter>();

            Parameter para1 = new Parameter();
            para1.type = "text";
            para1.text = workshop_name;

            Parameter para2 = new Parameter();
            para2.type = "text";
            para2.text = dec_firstname;

            Parameter para3 = new Parameter();
            para3.type = "text";
            para3.text = dec_firstname;

            Parameter para4 = new Parameter();
            para4.type = "text";
            para4.text = full_name;

            Parameter para5 = new Parameter();
            para5.type = "text";
            para5.text = dec_email;

            Parameter para6 = new Parameter();
            para6.type = "text";
            para6.text = dec_phone;

            Parameter para7 = new Parameter();
            para7.type = "text";
            para7.text = workshop_name;

            Parameter para8 = new Parameter();
            para8.type = "text";
            para8.text = enrollment_model.date;

            Parameter para9 = new Parameter();
            para9.type = "text";
            para9.text = enrollment_model.timeslot;

            Parameter para10 = new Parameter();
            para10.type = "text";
            para10.text = location;

            listPara1.Add(para1);
            //listPara1.Add(para2);
            //listPara1.Add(para3);
            listPara1.Add(para4);
            listPara1.Add(para5);
            listPara1.Add(para6);
            listPara1.Add(para7);
            listPara1.Add(para8);
            listPara1.Add(para9);
            listPara1.Add(para10);


            //component 2
            Component component1 = new Component();
            component1.type = "body";
            component1.index = "0";
            component1.sub_type = "url";
            component1.parameters = listPara1;
            listComponent.Add(component1);


            WhatsppTemplate whatsapp_template = new WhatsppTemplate();
            //whatsapp_template.name = "api_test_v3";
            whatsapp_template.name = template;
            whatsapp_template.language = "en";
            whatsapp_template.components = listComponent;


            List<MessageType> listMessage = new List<MessageType>();
            MessageType message_type = new MessageType();
            message_type.type = "whatsappTemplate";
            message_type.whatsappTemplate = whatsapp_template;
            listMessage.Add(message_type);

            content.platform = "whatsapp";
            content.channelId = "85236984698";
            content.to = dec_phone;
            content.messages = listMessage;
            _whatsapp.SendWhatsApp(content);
        }


        public void SendWhatsappPrivate(CRMWorkshopEnrollment message, int is_push_record, string campaign_code = "")
        {
            String dec_email = _enc_util.Decrypt(message.Email, strKeyEnc);
            String dec_firstname = _enc_util.Decrypt(message.FirstName, strKeyEnc);
            String dec_lastname = _enc_util.Decrypt(message.LastName, strKeyEnc);
            String dec_phone = _enc_util.Decrypt(message.Phone, strKeyEnc);

            CRMWorkshopEnrollmentViewModel enrollment_model = _workshop_services.GetWorkshopEnrollmentViewModelById(message.id);

            //String google_url = _location_util.GetGoogleMapLink(enrollment_model.location_id, message.Lang);


            string google_url = enrollment_model.google_link_tc;

            if (message.Lang == "en")
            {
                google_url = enrollment_model.google_link_eng;
            }

            string template = "";
            string full_name = dec_firstname + " " + dec_lastname;
            string location = enrollment_model.location_tc;
            string workshop_name = enrollment_model.title_tc;
            HttpContext context = HttpContext.Current;
            string domaiName = context.Request.Url.Host;
            string button = domaiName + "/Media/QRCode/" + message.qr_code + ".jpg";
            OmnichatContent content = new OmnichatContent();

            if (enrollment_model.attend_status == 0)
            {
                if (is_push_record == 1)
                {
                    content.trackId = "workshop_shop_promote";
                    if (message.Lang == "hk_en")
                    {
                        if (!String.IsNullOrEmpty(enrollment_model.sua_id))
                        {
                            template = "private_rsvp_reg_success_fromwl_trigger_en_for_member";
                        }
                        else
                        {
                            template = "private_rsvp_reg_success_fromwl_trigger_en_v2";
                        }
                    }
                    else
                    {
                        if (!String.IsNullOrEmpty(enrollment_model.sua_id))
                        {
                            template = "private_rsvp_reg_success_fromwl_trigger_tc_for_member_v3";
                        }
                        else
                        {
                            template = "private_rsvp_reg_success_fromwl_trigger_tc_v3";
                        }
                    }
                }
                else
                {
                    content.trackId = "workshop_registration";
                    if (message.Lang == "hk_en")
                    {
                        if (!String.IsNullOrEmpty(enrollment_model.sua_id))
                        {
                            template = "private_rsvp_confirmation_trigger_en_for_member";
                        }
                        else
                        {
                            template = "private_rsvp_confirmation_trigger_en_v2";
                        }
                    }
                    else
                    {
                        if (!String.IsNullOrEmpty(enrollment_model.sua_id))
                        {
                            template = "private_rsvp_confirmation_trigger_tc_for_member_v2";
                        }
                        else
                        {
                            template = "private_rsvp_confirmation_trigger_tc_v4";
                        }
                    }
                }
            }
            else if (enrollment_model.attend_status == -1)
            {
                content.trackId = "workshop_cancellation";
                if (message.Lang == "hk_en")
                {
                    template = "private_rsvp_cancellation_trigger_en";
                    button = domaiName + "/membership/event_form?lang=hk_en&code=" + campaign_code;
                }
                else
                {
                    template = "private_rsvp_cancellation_trigger_tc";
                    button = domaiName + "/membership/event_form?lang=hk&code=" + campaign_code;
                }
            }
            else if (enrollment_model.attend_status == 10)
            {
                content.trackId = "workshop_waiting_list";
                if (message.Lang == "hk_en")
                {

                    if (!String.IsNullOrEmpty(enrollment_model.sua_id))
                    {
                        button = domaiName + "/membership/login?lang=hk_en";
                    }
                    else
                    {
                        button = domaiName + "/membership/inquiry?lang=hk_en";
                    }

                    template = "private_rsvp_waiting_list_trigger_en";
                }
                else
                {
                    if (!String.IsNullOrEmpty(enrollment_model.sua_id))
                    {
                        button = domaiName + "/membership/login?lang=hk";
                    }
                    else
                    {
                        button = domaiName + "/membership/inquiry?lang=hk_en";
                    }

                    template = "private_rsvp_waiting_list_trigger_tc";
                }
            }


            if (message.Lang == "hk_en")
            {
                content.trackId = "workshop_walkin";
                full_name = dec_firstname + " " + dec_lastname;
                location = enrollment_model.location_en;
                workshop_name = enrollment_model.title_en;
            }



            List<Parameter> listPara = new List<Parameter>();
            Parameter para = new Parameter();
            para.type = "text";
            para.text = button;
            listPara.Add(para);

            List<Component> listComponent = new List<Component>();
            Component component = new Component();
            component.type = "button";
            component.index = "0";
            component.sub_type = "url";
            component.parameters = listPara;
            listComponent.Add(component);

            if (enrollment_model.attend_status == 0)
            {
                List<Parameter> listPara2 = new List<Parameter>();
                Parameter para2_1 = new Parameter();
                para2_1.type = "text";
                para2_1.text = google_url;

                listPara2.Add(para2_1);

                //component 3
                Component component2 = new Component();
                component2.type = "button";
                component2.index = "1";
                component2.sub_type = "url";
                component2.parameters = listPara2;
                listComponent.Add(component2);

            }

            List<Parameter> listPara1 = new List<Parameter>();

            //Parameter para1 = new Parameter();
            //para1.type = "text";
            //para1.text = workshop_name;

            //Parameter para2 = new Parameter();
            //para2.type = "text";
            //para2.text = dec_firstname;

            //Parameter para3 = new Parameter();
            //para3.type = "text";
            //para3.text = dec_firstname;

            Parameter para4 = new Parameter();
            para4.type = "text";
            para4.text = full_name;

            Parameter para5 = new Parameter();
            para5.type = "text";
            para5.text = dec_email;

            Parameter para6 = new Parameter();
            para6.type = "text";
            para6.text = dec_phone;

            Parameter para7 = new Parameter();
            para7.type = "text";
            para7.text = workshop_name;

            Parameter para8 = new Parameter();
            para8.type = "text";
            para8.text = enrollment_model.date;

            Parameter para9 = new Parameter();
            para9.type = "text";
            para9.text = enrollment_model.timeslot;

            Parameter para10 = new Parameter();
            para10.type = "text";
            para10.text = location;


            //listPara1.Add(para1);
            //listPara1.Add(para2);
            //listPara1.Add(para3);
            listPara1.Add(para4);
            listPara1.Add(para5);
            listPara1.Add(para6);
            listPara1.Add(para7);
            listPara1.Add(para8);
            listPara1.Add(para9);
            listPara1.Add(para10);


            //component 2
            Component component1 = new Component();
            component1.type = "body";
            component1.index = "0";
            component1.sub_type = "url";
            component1.parameters = listPara1;
            listComponent.Add(component1);


            WhatsppTemplate whatsapp_template = new WhatsppTemplate();
            //whatsapp_template.name = "api_test_v3";
            whatsapp_template.name = template;
            whatsapp_template.language = "en";
            whatsapp_template.components = listComponent;


            List<MessageType> listMessage = new List<MessageType>();
            MessageType message_type = new MessageType();
            message_type.type = "whatsappTemplate";
            message_type.whatsappTemplate = whatsapp_template;
            listMessage.Add(message_type);

            content.platform = "whatsapp";
            content.channelId = "85236984698";
            content.to = dec_phone;
            content.messages = listMessage;
            _whatsapp.SendWhatsApp(content);
        }

        //public void SendWorkshopEmail(CRMWorkShopConfirmationMessage content)
        //{
        //    String from_name = "Samsung HK";
        //    String from_mail = "noreply@hk.mkt.samsung.com";
        //    String to_mail = "";
        //    String to_name = "";
        //    String subject = "";
        //    string template = "";
        //    String message = "";
        //    string name = "";
        //    string course_name = "";
        //    string reg_location = "";
        //    string course_title = "";


        //    content.last_name = _enc_util.Decrypt(content.last_name, enc_key);
        //    content.first_name = _enc_util.Decrypt(content.first_name, enc_key);
        //    content.phone = _enc_util.Decrypt(content.phone, enc_key);
        //    content.email = _enc_util.Decrypt(content.email, enc_key);

        //    to_mail = content.email;
        //    to_name = content.first_name;

        //    if (content.lang == "hk_en")
        //    {
        //        name = content.first_name + " " + content.last_name;
        //        course_name = content.title_en;
        //        reg_location = content.location_en;
        //        course_title = content.course_title_en;
        //    }
        //    else
        //    {
        //        name = content.last_name + " " + content.first_name;
        //        course_name = content.title_tc;
        //        reg_location = content.location_tc;
        //        course_title = content.course_title_tc;
        //    }

        //    if (content.attend_type == 0)
        //    {
        //        if (content.lang == "hk_en")
        //        {
        //            subject = content.first_name + " , you have successfully registered the " + course_title;
        //            template = email_folder + @"workshop_enrollment_en.html";
        //        }
        //        else
        //        {
        //            subject = content.first_name + " , 您已成功登記" + course_title;
        //            template = email_folder + @"workshop_enrollment_tc.html";
        //        }
        //    }
        //    else if (content.attend_type == -1)
        //    {
        //        if (content.lang == "hk_en")
        //        {
        //            subject = content.first_name + " , you have cancelled your registration for the " + course_title;
        //            template = email_folder + @"workshop_enrollment_cancel_en.html";
        //        }
        //        else
        //        {
        //            subject = content.first_name + " , 您已取消登記" + course_title;
        //            template = email_folder + @"workshop_enrollment_cancel_tc.html";
        //        }
        //    }
        //    else if (content.attend_type == 10)
        //    {
        //        if (content.lang == "hk_en")
        //        {
        //            subject = content.first_name + " , you are on the waiting list for the " + course_title;
        //            template = email_folder + @"workshop_enrollment_waiting_en.html";
        //        }
        //        else
        //        {
        //            subject = content.first_name + " , 您已" + course_title + "候補名單";
        //            template = email_folder + @"workshop_enrollment_waiting_tc.html";
        //        }
        //    }
        //    else if (content.attend_type == 20)
        //    {
        //        if (content.lang == "hk_en")
        //        {
        //            subject = content.first_name + " , your spot for the " + course_title + " is confirmed!";
        //            template = email_folder + @"workshop_enrollment_en.html";

        //        }
        //        else
        //        {
        //            subject = content.first_name + " , 您的 " + course_title + "名額已確認！";
        //            template = email_folder + @"workshop_enrollment_tc.html";

        //        }
        //    }




        //    message = System.IO.File.ReadAllText(template);
        //    message = message.Replace("{{name}}", name);
        //    message = message.Replace("{{email}}", content.email);
        //    message = message.Replace("{{contact_number}}", content.phone);
        //    message = message.Replace("{{course_reg_name}}", course_name);
        //    message = message.Replace("{{course_reg_time}}", content.timeslot);
        //    message = message.Replace("{{course_reg_location}}", reg_location);
        //    message = message.Replace("{{qr_code}}", domian_name + "/Media/QRCode/" + content.qr_code + ".jpg");
        //    message = message.Replace("{{course_date}}", content.date);
        //    message = message.Replace("{{course_title}}", course_title);
        //    message = message.Replace("{{google_map}}", content.google_url);

        //    string encodedmessage = HttpUtility.UrlEncode(message);
        //    string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

        //    EmailHelper email = new EmailHelper();
        //    email.SendEmail(postString);

        //}

        //public void SendCRMWhatsapp(CRMWorkShopConfirmationMessage message)
        //{
        //    CRMWorkshop crm_workshop = _services.GetCRMWorkshopByDetailId(message.workshop_detail_id);
        //    if (crm_workshop.publish_type == "2")
        //    {
        //        //SendCRMWhatsappPrivate(message);
        //    }
        //    else
        //    {
        //        //SendCRMWhatsappGeneric(message);
        //    }
        //}

        //public void SendCRMWhatsappGeneric(CRMWorkShopConfirmationMessage message)
        //{
        //    message.last_name = _enc_util.Decrypt(message.last_name, enc_key);
        //    message.first_name = _enc_util.Decrypt(message.first_name, enc_key);
        //    message.phone = _enc_util.Decrypt(message.phone, enc_key);
        //    message.email = _enc_util.Decrypt(message.email, enc_key);

        //    string template = "";
        //    string full_name = message.first_name + " " + message.last_name; ;
        //    string location = message.location_tc;
        //    string workshop_name = message.title_tc;
        //    //string domain = "https://" + _http_request.GetCurrentDomain();
        //    string button = domian_name + "/Media/QRCode/" + message.qr_code + ".jpg";
        //    OmnichatContent content = new OmnichatContent();


        //    if (message.attend_type == 0)
        //    {
        //        content.trackId = "workshop_registration";
        //        if (message.lang == "hk_en")
        //        {
        //            template = "generic_rsvp_confirmation_trigger_en";
        //        }
        //        else
        //        {
        //            template = "generic_rsvp_confirmation_trigger_tc";
        //        }
        //    }
        //    else if (message.attend_type == -1)
        //    {
        //        content.trackId = "workshop_cancellation";
        //        if (message.lang == "hk_en")
        //        {
        //            template = "generic_rsvp_cancellation_trigger_en";
        //            button = domian_name + "/GalaxyEvent?lang=hk_en";
        //        }
        //        else
        //        {
        //            template = "generic_rsvp_cancellation_trigger_tc";
        //            button = domian_name + "/GalaxyEvent?lang=hk";
        //        }
        //    }
        //    else if (message.attend_type == 10)
        //    {
        //        content.trackId = "workshop_waiting_list";
        //        if (message.lang == "hk_en")
        //        {
        //            template = "generic_rsvp_waiting_list_trigger_en";
        //            button = domian_name + "/GalaxyEvent/enquiry?lang=hk_en";
        //        }
        //        else
        //        {
        //            template = "generic_rsvp_waiting_list_trigger_tc";
        //            button = domian_name + "/GalaxyEvent/enquiry?lang=hk";
        //        }
        //    }
        //    else if (message.attend_type == 20)
        //    {
        //        content.trackId = "workshop_shop_promote";
        //        if (message.lang == "hk_en")
        //        {
        //            template = "generic_rsvp_reg_success_fromwl_trigger_en";
        //        }
        //        else
        //        {
        //            template = "generic_rsvp_reg_success_fromwl_trigger_tc";
        //        }
        //    }

        //    if (message.lang == "hk_en")
        //    {
        //        content.trackId = "workshop_walkin";
        //        full_name = message.first_name + " " + message.last_name;
        //        location = message.location_en;
        //        workshop_name = message.title_en;
        //    }



        //    List<Parameter> listPara = new List<Parameter>();
        //    Parameter para = new Parameter();
        //    para.type = "text";
        //    para.text = button;
        //    listPara.Add(para);

        //    List<Component> listComponent = new List<Component>();
        //    Component component = new Component();
        //    component.type = "button";
        //    component.index = "0";
        //    component.sub_type = "url";
        //    component.parameters = listPara;
        //    listComponent.Add(component);

        //    if (message.attend_type == 0 || message.attend_type == 20)
        //    {
        //        List<Parameter> listPara2 = new List<Parameter>();
        //        Parameter para2_1 = new Parameter();
        //        para2_1.type = "text";
        //        para2_1.text = message.google_url;

        //        listPara2.Add(para2_1);

        //        //component 3
        //        Component component2 = new Component();
        //        component2.type = "button";
        //        component2.index = "1";
        //        component2.sub_type = "url";
        //        component2.parameters = listPara2;
        //        listComponent.Add(component2);

        //    }

        //    List<Parameter> listPara1 = new List<Parameter>();
        //    Parameter para1 = new Parameter();
        //    para1.type = "text";
        //    para1.text = workshop_name;

        //    Parameter para2 = new Parameter();
        //    para2.type = "text";
        //    para2.text = full_name;

        //    Parameter para3 = new Parameter();
        //    para3.type = "text";
        //    para3.text = message.email;

        //    Parameter para4 = new Parameter();
        //    para4.type = "text";
        //    para4.text = message.phone;

        //    Parameter para5 = new Parameter();
        //    para5.type = "text";
        //    para5.text = workshop_name;

        //    Parameter para6 = new Parameter();
        //    para6.type = "text";
        //    para6.text = message.date;

        //    Parameter para7 = new Parameter();
        //    para7.type = "text";
        //    para7.text = message.timeslot;

        //    Parameter para8 = new Parameter();
        //    para8.type = "text";
        //    para8.text = location;

        //    listPara1.Add(para1);
        //    listPara1.Add(para2);
        //    listPara1.Add(para3);
        //    listPara1.Add(para4);
        //    listPara1.Add(para5);
        //    listPara1.Add(para6);
        //    listPara1.Add(para7);
        //    listPara1.Add(para8);


        //    //component 2
        //    Component component1 = new Component();
        //    component1.type = "body";
        //    component1.index = "0";
        //    component1.sub_type = "url";
        //    component1.parameters = listPara1;
        //    listComponent.Add(component1);


        //    WhatsppTemplate whatsapp_template = new WhatsppTemplate();
        //    //whatsapp_template.name = "api_test_v3";
        //    whatsapp_template.name = template;
        //    whatsapp_template.language = "en";
        //    whatsapp_template.components = listComponent;


        //    List<MessageType> listMessage = new List<MessageType>();
        //    MessageType message_type = new MessageType();
        //    message_type.type = "whatsappTemplate";
        //    message_type.whatsappTemplate = whatsapp_template;
        //    listMessage.Add(message_type);

        //    content.platform = "whatsapp";
        //    content.channelId = "85236984698";
        //    content.to = message.phone;
        //    content.messages = listMessage;
        //    _whatsapp.SendWhatsApp(content);
        //}

        //public void SendCRMWhatsappPrivate(CRMWorkShopConfirmationMessage message)
        //{
        //    message.last_name = _enc_util.Decrypt(message.last_name, enc_key);
        //    message.first_name = _enc_util.Decrypt(message.first_name, enc_key);
        //    message.phone = _enc_util.Decrypt(message.phone, enc_key);
        //    message.email = _enc_util.Decrypt(message.email, enc_key);

        //    string template = "";
        //    string full_name = message.first_name + " " + message.last_name; ;
        //    string location = message.location_tc;
        //    string workshop_name = message.title_tc;
        //    //string domain = "https://" + _http_request.GetCurrentDomain();
        //    string button = domian_name + "/Media/QRCode/" + message.qr_code + ".jpg";
        //    OmnichatContent content = new OmnichatContent();

        //    CRMWorkshop workshop = _services.GetCRMWorkshopByDetailId(message.workshop_detail_id);

        //    if (message.attend_type == 0)
        //    {
        //        content.trackId = "workshop_registration";
        //        if (message.lang == "hk_en")
        //        {
        //            template = "private_rsvp_confirmation_trigger_en";
        //        }
        //        else
        //        {
        //            template = "private_rsvp_confirmation_trigger_tc";
        //        }
        //    }
        //    else if (message.attend_type == -1)
        //    {
        //        content.trackId = "workshop_cancellation";
        //        if (message.lang == "hk_en")
        //        {
        //            template = "private_rsvp_cancellation_trigger_en";
        //            button = domian_name + "/GalaxyEvent?lang=hk_en&code=" + workshop.campaign_code;
        //        }
        //        else
        //        {
        //            template = "private_rsvp_cancellation_trigger_tc";
        //            button = domian_name + "/GalaxyEvent?lang=hk&code=" + workshop.campaign_code;
        //        }
        //    }
        //    else if (message.attend_type == 10)
        //    {
        //        content.trackId = "workshop_waiting_list";
        //        if (message.lang == "hk_en")
        //        {
        //            template = "generic_rsvp_waiting_list_trigger_en";
        //            button = domian_name + "/GalaxyEvent/enquiry?lang=hk_en";
        //        }
        //        else
        //        {
        //            template = "generic_rsvp_waiting_list_trigger_tc";
        //            button = domian_name + "/GalaxyEvent/enquiry?lang=hk";
        //        }
        //    }
        //    else if (message.attend_type == 20)
        //    {
        //        content.trackId = "workshop_shop_promote";
        //        if (message.lang == "hk_en")
        //        {
        //            template = "generic_rsvp_reg_success_fromwl_trigger_en";
        //        }
        //        else
        //        {
        //            template = "generic_rsvp_reg_success_fromwl_trigger_tc";
        //        }
        //    }

        //    if (message.lang == "hk_en")
        //    {
        //        content.trackId = "workshop_walkin";
        //        full_name = message.first_name + " " + message.last_name;
        //        location = message.location_en;
        //        workshop_name = message.title_en;
        //    }



        //    List<Parameter> listPara = new List<Parameter>();
        //    Parameter para = new Parameter();
        //    para.type = "text";
        //    para.text = button;
        //    listPara.Add(para);

        //    List<Component> listComponent = new List<Component>();
        //    Component component = new Component();
        //    component.type = "button";
        //    component.index = "0";
        //    component.sub_type = "url";
        //    component.parameters = listPara;
        //    listComponent.Add(component);

        //    if (message.attend_type == 0 || message.attend_type == 20)
        //    {
        //        List<Parameter> listPara2 = new List<Parameter>();
        //        Parameter para2_1 = new Parameter();
        //        para2_1.type = "text";
        //        para2_1.text = message.google_url;

        //        listPara2.Add(para2_1);

        //        //component 3
        //        Component component2 = new Component();
        //        component2.type = "button";
        //        component2.index = "1";
        //        component2.sub_type = "url";
        //        component2.parameters = listPara2;
        //        listComponent.Add(component2);

        //    }

        //    List<Parameter> listPara1 = new List<Parameter>();
        //    Parameter para1 = new Parameter();
        //    para1.type = "text";
        //    para1.text = workshop_name;

        //    Parameter para2 = new Parameter();
        //    para2.type = "text";
        //    para2.text = full_name;

        //    Parameter para3 = new Parameter();
        //    para3.type = "text";
        //    para3.text = message.email;

        //    Parameter para4 = new Parameter();
        //    para4.type = "text";
        //    para4.text = message.phone;

        //    Parameter para5 = new Parameter();
        //    para5.type = "text";
        //    para5.text = workshop_name;

        //    Parameter para6 = new Parameter();
        //    para6.type = "text";
        //    para6.text = message.date;

        //    Parameter para7 = new Parameter();
        //    para7.type = "text";
        //    para7.text = message.timeslot;

        //    Parameter para8 = new Parameter();
        //    para8.type = "text";
        //    para8.text = location;

        //    listPara1.Add(para1);
        //    listPara1.Add(para2);
        //    listPara1.Add(para3);
        //    listPara1.Add(para4);
        //    listPara1.Add(para5);
        //    listPara1.Add(para6);
        //    listPara1.Add(para7);
        //    listPara1.Add(para8);


        //    //component 2
        //    Component component1 = new Component();
        //    component1.type = "body";
        //    component1.index = "0";
        //    component1.sub_type = "url";
        //    component1.parameters = listPara1;
        //    listComponent.Add(component1);


        //    WhatsppTemplate whatsapp_template = new WhatsppTemplate();
        //    //whatsapp_template.name = "api_test_v3";
        //    whatsapp_template.name = template;
        //    whatsapp_template.language = "en";
        //    whatsapp_template.components = listComponent;


        //    List<MessageType> listMessage = new List<MessageType>();
        //    MessageType message_type = new MessageType();
        //    message_type.type = "whatsappTemplate";
        //    message_type.whatsappTemplate = whatsapp_template;
        //    listMessage.Add(message_type);

        //    content.platform = "whatsapp";
        //    content.channelId = "85236984698";
        //    content.to = message.phone;
        //    content.messages = listMessage;
        //    _whatsapp.SendWhatsApp(content);
        //}
    }
}