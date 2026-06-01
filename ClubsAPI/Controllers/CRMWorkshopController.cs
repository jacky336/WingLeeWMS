using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Api;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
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
    public class CRMWorkshopController : BaseController
    {
        HTTPRequest http_request = new HTTPRequest();
        private WriteLog _writelog = new WriteLog();
        private EmailHelper _email = new EmailHelper();
        private Whatsapp _whatsapp = new Whatsapp();



        [HttpGet]
        [ActionName("AIWorkshopCertEdm")]
        public Models.ResultMsg AIWorkshopCertEdm(string token)
        {
            Models.ResultMsg result = new Models.ResultMsg();
            if (token != _token)
            {
                result.StatusCode = 501;
                result.Message = "invalid token";
                return result;
            }

            string job_date = DateTime.Now.ToString("yyyy-MM-dd");
            DateTime job_datetime = DateTime.Now;
            string log_folder = "crm_workshop_reminder";

            //_writelog.CwLog(log_folder, "---------------------start-------------------");
            try
            {

                List<job_CRMWorkshopReminder> lst_reminder = _workshop_services.GetAIWorkshopRecord();
                foreach (job_CRMWorkshopReminder record in lst_reminder)
                {
                    string record_id = record.id.ToString();
                    string first_name = DataEncryption.Decrypt(record.FirstName, strKeyEnc);
                    string last_name = DataEncryption.Decrypt(record.LastName, strKeyEnc);
                    string phone = DataEncryption.Decrypt(record.Phone, strKeyEnc);
                    string email = DataEncryption.Decrypt(record.Email, strKeyEnc);
                    string send_reminder = record.send_reminder.ToString();
                    string lang = record.Lang;
                    string workshop_title_en = record.title_eng;
                    string workshop_title_tc = record.title_tc;
                    string address_eng = record.address_eng;
                    string address_tc = record.address_tc;
                    string date = record.workshop_date.ToString("yyyy-MM-dd");
                    string timeslot = record.timeslot;
                    string qr_code = record.qr_code;
                    string google_url = record.google_link_tc;

                    if (lang == "hk_en")
                    {
                        google_url = record.google_link_eng;
                    }

                    DateTime workshop_datetime = DateTime.Parse(date + " " + timeslot.Substring(0, 5));
                    TimeSpan difference = workshop_datetime - job_datetime;


                    if (difference.TotalHours <= 24 && workshop_datetime > job_datetime && send_reminder == "0")
                    {

                        if (record.Email != "XSCEi7aB7+ibfYHErIniLQ==")
                        {
                            //String url = System.Configuration.ConfigurationManager.AppSettings["mail_url"].ToString();
                            String from_name = "Samsung HK";
                            String from_mail = "noreply@hk.mkt.samsung.com";
                            String to_mail = email;
                            String to_name = first_name;
                            String subject = "";
                            string template = "";
                            String message = "";
                            //String final_url = url;
                            string name = "";
                            string course_name = "";
                            string reg_location = "";
                            //CRMWorkShopDetail WorkShopDetail = objEntity.ExecuteStoreQuery<CRMWorkShopDetail>("select wd.*,l.*,c.title_tc as workshop_title_tc,c.title_eng as workshop_title_en from CRMWorkShopDetail wd left join location l on wd.location_id = l.id left join CRMWorkShop c on c.id = wd.workshop_id where wd.id = " + model.workshop_detail_id).FirstOrDefault();


                            if (lang == "hk_en")
                            {
                                template = email_folder + @"workshop_enrollment_en.html";
                                name = first_name + " " + last_name;
                                subject = name + " , you have successfully registered the " + course_name;
                                course_name = workshop_title_en;
                                reg_location = address_eng;
                            }
                            else
                            {
                                template = email_folder + @"workshop_enrollment_tc.html";
                                name = last_name + " " + first_name;
                                subject = name + " , you have cancelled your registration for the " + course_name;
                                course_name = workshop_title_tc;
                                reg_location = address_tc;
                            }

                            message = File.ReadAllText(template);


                            message = message.Replace("{{name}}", name);
                            message = message.Replace("{{email}}", email);
                            message = message.Replace("{{contact_number}}", phone);
                            message = message.Replace("{{course_reg_name}}", course_name);
                            message = message.Replace("{{course_reg_time}}", timeslot);
                            message = message.Replace("{{course_reg_location}}", reg_location);
                            message = message.Replace("{{course_date}}", date);
                            message = message.Replace("{{qr_code}}", qr_code_path + qr_code + ".jpg");
                            message = message.Replace("{{google_map}}", google_url);
                            message = message.Replace("{{course_title}}", course_name);
                            string encodedmessage = HttpUtility.UrlEncode(message);
                            string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);


                            _email.SendEmail(postString);
                        }
                        else
                        {
                            string template = "";
                            string full_name = first_name + " " + last_name;
                            string location = address_tc;
                            string workshop_name = workshop_title_tc;
                            HttpContext context = HttpContext.Current;
                            string domaiName = context.Request.Url.Host;
                            string button = domaiName + "/Media/QRCode/" + qr_code + ".jpg";
                            OmnichatContent content = new OmnichatContent();


                            if (lang == "hk_en")
                            {
                                content.trackId = "Miracle_rsvp_event_reminder";
                                full_name = first_name + " " + last_name;
                                location = address_eng;
                                workshop_name = workshop_title_en;
                            }


                            content.trackId = "Miracle_rsvp_event_reminder";
                            if (lang == "hk_en")
                            {
                                template = "ai_academy_post_whatsapp_tc_20260521";
                            }
                            else
                            {
                                template = "ai_academy_post_whatsapp_tc_20260521";
                            }


                            List<Parameter> listPara = new List<Parameter>();
                            Parameter para = new Parameter();
                            para.type = "text";
                            para.text = "https://hkclubs.samsung.com/api/CRMWorkshop/DownloadAICertImage?CID=" + qr_code;
                            listPara.Add(para);

                            List<Component> listComponent = new List<Component>();
                            Component component = new Component();
                            component.type = "button";
                            component.index = "0";
                            component.sub_type = "url";
                            component.parameters = listPara;
                            listComponent.Add(component);



                            List<Parameter> listPara2 = new List<Parameter>();
                            Parameter para2_1 = new Parameter();
                            para2_1.type = "text";
                            para2_1.text = "https://www.linkedin.com/in/chun-ho-lee-326467405/edit/forms/certification/new?name=SamsungAI&organizationId=SamsungID&issueYear=2025&issueMonth=8&expirationYear=2028&expirationMonth=10&certUrl=https%3A%2F%2Fhkclubs.samsung.com%2Fapi%2FCRMWorkshop%2FDownloadAICertImage%3FCID%3D" + qr_code + "&certId=123";
                            listPara2.Add(para2_1);

                            //component 3
                            Component component2 = new Component();
                            component2.type = "button";
                            component2.index = "1";
                            component2.sub_type = "url";
                            component2.parameters = listPara2;
                            listComponent.Add(component2);



                            List<Parameter> listPara1 = new List<Parameter>();
                            Parameter para1 = new Parameter();
                            para1.type = "text";
                            para1.text = first_name;

                            Parameter para2 = new Parameter();
                            para2.type = "text";
                            para2.text = full_name;


                            listPara1.Add(para1);
                            listPara1.Add(para2);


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
                            content.to = phone;
                            content.messages = listMessage;

                            _whatsapp.SendWhatsApp(content);
                        }

                        //if (record.location_id == 54)
                        //{
                        //    if (lang == "hk_en")
                        //    {

                        //        template = "b6q6_event_reminder_successreg_tst_howtogo_en";

                        //    }
                        //    else
                        //    {
                        //        template = "b6q6_event_reminder_successreg_tst_howtogo_tc";
                        //    }


                        //    whatsapp_template = new WhatsppTemplate();
                        //    whatsapp_template.name = template;
                        //    whatsapp_template.language = "en";
                        //    whatsapp_template.components = null;


                        //    listMessage = new List<MessageType>();
                        //    message_type = new MessageType();
                        //    message_type.type = "whatsappTemplate";
                        //    message_type.whatsappTemplate = whatsapp_template;
                        //    listMessage.Add(message_type);

                        //    content.platform = "whatsapp";
                        //    content.channelId = "85236984698";
                        //    content.to = phone;
                        //    content.messages = listMessage;

                        //    _whatsapp.SendWhatsApp(content);
                        //}

                        CRMWorkshopEnrollment enrollment = _workshop_services.GetWorkshopEnrollmentById(record.id);
                        enrollment.send_reminder = 1;
                        CRMWorkshopEnrollment updated_enrollment = _workshop_services.UpdateCRMEnrollmentById(enrollment);

                    }
                }


                result.StatusCode = 200;
                result.Message = "success";
                result.Data = lst_reminder;
                //_writelog.CwLog(log_folder, "total record sent out : " + lst_reminder.Count);

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
                //_writelog.CwLog(log_folder, "error : " + ex.ToString());
            }
            return result;
        }




        [HttpGet]
        [ActionName("SendWorkshopReminder")]
        public Models.ResultMsg SendWorkshopReminder(string token, string enc_date = "")
        {
            Models.ResultMsg result = new Models.ResultMsg();
            if (token != _token)
            {
                result.StatusCode = 501;
                result.Message = "invalid token";
                return result;
            }

            string job_date = DateTime.Now.ToString("yyyy-MM-dd");
            DateTime job_datetime = DateTime.Now;
            string log_folder = "crm_workshop_reminder";
            if (!String.IsNullOrEmpty(enc_date))
            {
                job_date = DataEncryption.Decrypt(enc_date, strKeyEnc);
                job_datetime = Convert.ToDateTime(job_date + " " + job_datetime.ToString("HH:mm:ss"));
            }

            //_writelog.CwLog(log_folder, "---------------------start-------------------");
            try
            {

                List<job_CRMWorkshopReminder> lst_reminder = _workshop_services.GetWorkshopEnrollmentListByCurrentDate(job_date);
                foreach (job_CRMWorkshopReminder record in lst_reminder)
                {
                    string record_id = record.id.ToString();
                    string first_name = DataEncryption.Decrypt(record.FirstName, strKeyEnc);
                    string last_name = DataEncryption.Decrypt(record.LastName, strKeyEnc);
                    string phone = DataEncryption.Decrypt(record.Phone, strKeyEnc);
                    string email = DataEncryption.Decrypt(record.Email, strKeyEnc);
                    string send_reminder = record.send_reminder.ToString();
                    string lang = record.Lang;
                    string workshop_title_en = record.title_eng;
                    string workshop_title_tc = record.title_tc;
                    string address_eng = record.address_eng;
                    string address_tc = record.address_tc;
                    string date = record.workshop_date.ToString("yyyy-MM-dd");
                    string timeslot = record.timeslot;
                    string qr_code = record.qr_code;
                    string google_url = record.google_link_tc;

                    if(lang == "hk_en")
                    {
                        google_url = record.google_link_eng;
                    }

                    DateTime workshop_datetime = DateTime.Parse(date + " " + timeslot.Substring(0, 5));
                    TimeSpan difference = workshop_datetime - job_datetime;


                    if (difference.TotalHours <= 24 && workshop_datetime > job_datetime && send_reminder == "0")
                    {

                        //String url = System.Configuration.ConfigurationManager.AppSettings["mail_url"].ToString();
                        String from_name = "Samsung HK";
                        String from_mail = "noreply@hk.mkt.samsung.com";
                        String to_mail = email;
                        String to_name = first_name;
                        String subject = "";
                        string template = "";
                        String message = "";
                        //String final_url = url;
                        string name = "";
                        string course_name = "";
                        string reg_location = "";
                        //CRMWorkShopDetail WorkShopDetail = objEntity.ExecuteStoreQuery<CRMWorkShopDetail>("select wd.*,l.*,c.title_tc as workshop_title_tc,c.title_eng as workshop_title_en from CRMWorkShopDetail wd left join location l on wd.location_id = l.id left join CRMWorkShop c on c.id = wd.workshop_id where wd.id = " + model.workshop_detail_id).FirstOrDefault();


                        if (lang == "hk_en")
                        {
                            template = email_folder + @"workshop_enrollment_en.html";
                            name = first_name + " " + last_name;
                            subject = name + " , you have successfully registered the " + course_name;
                            course_name = workshop_title_en;
                            reg_location = address_eng;
                        }
                        else
                        {
                            template = email_folder + @"workshop_enrollment_tc.html";
                            subject = name + " , you have cancelled your registration for the " + course_name;
                            name = last_name + " " + first_name;
                            course_name = workshop_title_tc;
                            reg_location = address_tc;
                        }

                        message = File.ReadAllText(template);


                        message = message.Replace("{{name}}", name);
                        message = message.Replace("{{email}}", email);
                        message = message.Replace("{{contact_number}}", phone);
                        message = message.Replace("{{course_reg_name}}", course_name);
                        message = message.Replace("{{course_reg_time}}", timeslot);
                        message = message.Replace("{{course_reg_location}}", reg_location);
                        message = message.Replace("{{course_date}}", date);
                        message = message.Replace("{{qr_code}}", qr_code_path + qr_code + ".jpg");
                        message = message.Replace("{{google_map}}", google_url);
                        message = message.Replace("{{course_title}}", course_name);
                        string encodedmessage = HttpUtility.UrlEncode(message);
                        string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);


                        //_email.SendEmail(postString);

                        string full_name = first_name + " " + last_name;
                        string location = address_tc;
                        string workshop_name = workshop_title_tc;
                        HttpContext context = HttpContext.Current;
                        string domaiName = context.Request.Url.Host;
                        string button = domaiName + "/Media/QRCode/" + qr_code + ".jpg";
                        OmnichatContent content = new OmnichatContent();


                        if (lang == "hk_en")
                        {
                            content.trackId = "Miracle_rsvp_event_reminder";
                            full_name = first_name + " " + last_name;
                            location = address_eng;
                            workshop_name = workshop_title_en;
                        }


                        content.trackId = "Miracle_rsvp_event_reminder";
                        if (lang == "hk_en")
                        {
                              template = "miracle_rsvp_event_reminder_successreg_trigger_en_v2";
                        }
                        else
                        {
                             template = "miracle_rsvp_event_reminder_successreg_trigger_tc_v2";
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



                        List<Parameter> listPara1 = new List<Parameter>();
                        Parameter para1 = new Parameter();
                        para1.type = "text";
                        para1.text = first_name;

                        Parameter para2 = new Parameter();
                        para2.type = "text";
                        para2.text = full_name;

                        Parameter para3 = new Parameter();
                        para3.type = "text";
                        para3.text = email;

                        Parameter para4 = new Parameter();
                        para4.type = "text";
                        para4.text = phone;

                        Parameter para5 = new Parameter();
                        para5.type = "text";
                        para5.text = workshop_name;

                        Parameter para6 = new Parameter();
                        para6.type = "text";
                        para6.text = date;

                        Parameter para7 = new Parameter();
                        para7.type = "text";
                        para7.text = timeslot;

                        Parameter para8 = new Parameter();
                        para8.type = "text";
                        para8.text = location;

                        listPara1.Add(para1);
                        listPara1.Add(para2);
                        listPara1.Add(para3);
                        listPara1.Add(para4);
                        listPara1.Add(para5);
                        listPara1.Add(para6);
                        listPara1.Add(para7);
                        listPara1.Add(para8);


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
                        content.to = phone;
                        content.messages = listMessage;

                        _whatsapp.SendWhatsApp(content);

                        //if (record.location_id == 54)
                        //{
                        //    if (lang == "hk_en")
                        //    {

                        //        template = "b6q6_event_reminder_successreg_tst_howtogo_en";

                        //    }
                        //    else
                        //    {
                        //        template = "b6q6_event_reminder_successreg_tst_howtogo_tc";
                        //    }


                        //    whatsapp_template = new WhatsppTemplate();
                        //    whatsapp_template.name = template;
                        //    whatsapp_template.language = "en";
                        //    whatsapp_template.components = null;


                        //    listMessage = new List<MessageType>();
                        //    message_type = new MessageType();
                        //    message_type.type = "whatsappTemplate";
                        //    message_type.whatsappTemplate = whatsapp_template;
                        //    listMessage.Add(message_type);

                        //    content.platform = "whatsapp";
                        //    content.channelId = "85236984698";
                        //    content.to = phone;
                        //    content.messages = listMessage;

                        //    _whatsapp.SendWhatsApp(content);
                        //}

                        CRMWorkshopEnrollment enrollment = _workshop_services.GetWorkshopEnrollmentById(record.id);
                        enrollment.send_reminder = 1;
                        CRMWorkshopEnrollment updated_enrollment = _workshop_services.UpdateCRMEnrollmentById(enrollment);

                    }
                }


                result.StatusCode = 200;
                result.Message = "success";
                result.Data = lst_reminder;
                //_writelog.CwLog(log_folder, "total record sent out : " + lst_reminder.Count);

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
                //_writelog.CwLog(log_folder, "error : " + ex.ToString());
            }
            return result;
        }



        [HttpGet]
        [ActionName("SendReminderForUnAttended")]
        public Models.ResultMsg SendReminderForUnAttended(string token, string enc_date = "")
        {
            Models.ResultMsg result = new Models.ResultMsg();
            if (token != _token)
            {
                result.StatusCode = 501;
                result.Message = "invalid token";
                return result;
            }

            string job_date = DateTime.Now.ToString("yyyy-MM-dd");
            DateTime job_datetime = DateTime.Now;
            string log_folder = "crm_workshop_unattended_reminder";
            if (!String.IsNullOrEmpty(enc_date))
            {
                job_date = DataEncryption.Decrypt(enc_date, strKeyEnc);
                job_datetime = Convert.ToDateTime(job_date + " " + job_datetime.ToString("HH:mm:ss"));
            }

            //_writelog.CwLog(log_folder, "---------------------start-------------------");
            try
            {

                List<job_CRMWorkshopReminder> lst_reminder = _workshop_services.GetWorkshopEnrollmentUnattendedListByCurrentDate(job_date);
                foreach (job_CRMWorkshopReminder record in lst_reminder)
                {
                    string record_id = record.id.ToString();
                    string first_name = DataEncryption.Decrypt(record.FirstName, strKeyEnc);
                    string last_name = DataEncryption.Decrypt(record.LastName, strKeyEnc);
                    string phone = DataEncryption.Decrypt(record.Phone, strKeyEnc);
                    string email = DataEncryption.Decrypt(record.Email, strKeyEnc);
                    string send_reminder = record.send_reminder.ToString();
                    string lang = record.Lang;
                    string workshop_title_en = record.title_eng;
                    string workshop_title_tc = record.title_tc;
                    string address_eng = record.address_eng;
                    string address_tc = record.address_tc;
                    string date = record.workshop_date.ToString("yyyy-MM-dd");
                    string timeslot = record.timeslot;
                    string qr_code = record.qr_code;

                    // DateTime workshop_datetime = DateTime.Parse(date + " " + timeslot.Substring(0, 5));
                    //TimeSpan difference = job_datetime - workshop_datetime;

                    DateTime workshop_datetime = DateTime.Parse(date + " " + timeslot.Substring(0, 5));
                    TimeSpan difference = workshop_datetime - job_datetime;


                    if (difference.TotalHours <= 24 && workshop_datetime > job_datetime && (record.attend_status == 10 || record.attend_status == -1) && record.send_reminder == 0)
                    {

                        //if (workshop_datetime < job_datetime && difference.TotalHours >= 1)
                        //{

                        //String url = System.Configuration.ConfigurationManager.AppSettings["mail_url"].ToString();
                        String from_name = "Samsung HK";
                        String from_mail = "noreply@hk.mkt.samsung.com";
                        String to_mail = email;
                        String to_name = first_name;
                        String subject = "";
                        string template = "";
                        String message = "";
                        //String final_url = url;
                        string name = "";
                        string course_name = "";
                        string reg_location = "";
                        string payload = "";
                        //CRMWorkShopDetail WorkShopDetail = objEntity.ExecuteStoreQuery<CRMWorkShopDetail>("select wd.*,l.*,c.title_tc as workshop_title_tc,c.title_eng as workshop_title_en from CRMWorkShopDetail wd left join location l on wd.location_id = l.id left join CRMWorkShop c on c.id = wd.workshop_id where wd.id = " + model.workshop_detail_id).FirstOrDefault();

                        if (lang == "hk_en")
                        {
                            subject = "Join Samsung Live EN";
                            template = email_folder + @"workshop_enrollment_en.html";
                            name = first_name + " " + last_name;
                            course_name = workshop_title_en;
                            reg_location = address_eng;
                        }
                        else
                        {
                            subject = "Join Samsung Live TC";
                            template = email_folder + @"workshop_enrollment_tc.html";
                            name = last_name + " " + first_name;
                            course_name = workshop_title_tc;
                            reg_location = address_tc;
                        }

                        message = File.ReadAllText(template);


                        message = message.Replace("{{name}}", name);
                        message = message.Replace("{{email}}", email);
                        message = message.Replace("{{contact_number}}", phone);
                        message = message.Replace("{{course_reg_name}}", course_name);
                        message = message.Replace("{{course_reg_time}}", timeslot);
                        message = message.Replace("{{course_reg_location}}", reg_location);
                        message = message.Replace("{{course_date}}", date);
                        message = message.Replace("{{qr_code}}", qr_code_path + qr_code + ".jpg");
                        string encodedmessage = HttpUtility.UrlEncode(message);
                        string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);


                        //_email.SendEmail(postString);

                        string full_name = first_name + " " + last_name;
                        string location = address_tc;
                        string workshop_name = workshop_title_tc;
                        HttpContext context = HttpContext.Current;
                        string domaiName = context.Request.Url.Host;
                        string button = domaiName + "/Media/QRCode/" + qr_code + ".jpg";
                        OmnichatContent content = new OmnichatContent();


                        if (lang == "hk_en")
                        {
                            content.trackId = "Miracle_rsvp_event_reminder";
                            full_name = first_name + " " + last_name;
                            location = address_eng;
                            workshop_name = workshop_title_en;
                        }


                        content.trackId = "Miracle_rsvp_event_reminder";
                        if (lang == "hk_en")
                        {
                            template = "miracle_rsvp_event_reminder_wl_cancelled_trigger_en";
                            payload = "{\"id\": \"a080f562-c54b-4cff-bf2d-8fa18911060b\",\"block\":\"1e9657f8-bfb0-407b-8764-be2495cca6f9\",\"action\":\"bot\"}";
                        }
                        else
                        {
                            template = "miracle_rsvp_event_reminder_wl_cancelled_trigger_tc";
                            payload = "{\"id\": \"a080f562-c54b-4cff-bf2d-8fa18911060b\",\"block\":\"ab7b3da6-0312-4857-89ef-ab837c32f73c\",\"action\":\"bot\"}";
                        }




                        List<Parameter> listPara = new List<Parameter>();
                        Parameter para = new Parameter();
                        para.type = "payload";
                        para.payload = payload;
                        listPara.Add(para);

                        List<Component> listComponent = new List<Component>();
                        Component component = new Component();
                        component.type = "button";
                        component.index = "0";
                        component.sub_type = "quick_reply";
                        component.parameters = listPara;
                        listComponent.Add(component);

                        List<Parameter> listPara1 = new List<Parameter>();
                        Parameter para1 = new Parameter();
                        para1.type = "text";
                        para1.text = first_name;

                        listPara1.Add(para1);


                        //component 2
                        Component component2 = new Component();
                        component2.type = "body";
                        component2.index = "0";
                        component2.sub_type = "url";
                        component2.parameters = listPara1;
                        listComponent.Add(component2);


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
                        content.to = phone;
                        content.messages = listMessage;

                        _whatsapp.SendWhatsApp(content);

                        CRMWorkshopEnrollment enrollment = _workshop_services.GetWorkshopEnrollmentById(record.id);
                        enrollment.send_reminder = 1;
                        CRMWorkshopEnrollment updated_enrollment = _workshop_services.UpdateCRMEnrollmentById(enrollment);

                    }
                }


                result.StatusCode = 200;
                result.Message = "success";
                result.Data = lst_reminder;
                //_writelog.CwLog(log_folder, "total record sent out : " + lst_reminder.Count);

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
                //_writelog.CwLog(log_folder, "error : " + ex.ToString());
            }
            return result;
        }




        [HttpGet]
        [ActionName("SendReminderForAbsented")]
        public Models.ResultMsg SendReminderForAbsented(string token, string enc_date = "")
        {
            Models.ResultMsg result = new Models.ResultMsg();
            if (token != _token)
            {
                result.StatusCode = 501;
                result.Message = "invalid token";
                return result;
            }

            string job_date = DateTime.Now.ToString("yyyy-MM-dd");
            DateTime job_datetime = DateTime.Now;
            string log_folder = "crm_workshop_absented_reminder";
            if (!String.IsNullOrEmpty(enc_date))
            {
                job_date = DataEncryption.Decrypt(enc_date, strKeyEnc);
                job_datetime = Convert.ToDateTime(job_date + " " + job_datetime.ToString("HH:mm:ss"));
            }

            // _writelog.CwLog(log_folder, "---------------------start-------------------");
            try
            {

                List<job_CRMWorkshopReminder> lst_reminder = _workshop_services.GetWorkshopEnrollmentUnattendedListByCurrentDate(job_date);
                foreach (job_CRMWorkshopReminder record in lst_reminder)
                {
                    string record_id = record.id.ToString();
                    string first_name = DataEncryption.Decrypt(record.FirstName, strKeyEnc);
                    string last_name = DataEncryption.Decrypt(record.LastName, strKeyEnc);
                    string phone = DataEncryption.Decrypt(record.Phone, strKeyEnc);
                    string email = DataEncryption.Decrypt(record.Email, strKeyEnc);
                    string send_reminder = record.send_reminder.ToString();
                    string lang = record.Lang;
                    string workshop_title_en = record.title_eng;
                    string workshop_title_tc = record.title_tc;
                    string address_eng = record.address_eng;
                    string address_tc = record.address_tc;
                    string date = record.workshop_date.ToString("yyyy-MM-dd");
                    string timeslot = record.timeslot;
                    string qr_code = record.qr_code;

                    DateTime workshop_datetime = DateTime.Parse(date + " " + timeslot.Substring(0, 5));
                    TimeSpan difference = job_datetime - workshop_datetime;



                    if (workshop_datetime < job_datetime && difference.TotalHours >= 1 && record.attend_status == 0 && send_reminder != "2")
                    {

                        //String url = System.Configuration.ConfigurationManager.AppSettings["mail_url"].ToString();
                        String from_name = "Samsung HK";
                        String from_mail = "noreply@hk.mkt.samsung.com";
                        String to_mail = email;
                        String to_name = first_name;
                        String subject = "";
                        string template = "";
                        String message = "";
                        //String final_url = url;
                        string name = "";
                        string course_name = "";
                        string reg_location = "";
                        string payload = "";
                        //CRMWorkShopDetail WorkShopDetail = objEntity.ExecuteStoreQuery<CRMWorkShopDetail>("select wd.*,l.*,c.title_tc as workshop_title_tc,c.title_eng as workshop_title_en from CRMWorkShopDetail wd left join location l on wd.location_id = l.id left join CRMWorkShop c on c.id = wd.workshop_id where wd.id = " + model.workshop_detail_id).FirstOrDefault();

                        if (lang == "hk_en")
                        {
                            subject = "Join Samsung Live EN";
                            template = email_folder + @"workshop_enrollment_en.html";
                            name = first_name + " " + last_name;
                            course_name = workshop_title_en;
                            reg_location = address_eng;
                        }
                        else
                        {
                            subject = "Join Samsung Live TC";
                            template = email_folder + @"workshop_enrollment_tc.html";
                            name = last_name + " " + first_name;
                            course_name = workshop_title_tc;
                            reg_location = address_tc;
                        }

                        message = File.ReadAllText(template);


                        message = message.Replace("{{name}}", name);
                        message = message.Replace("{{email}}", email);
                        message = message.Replace("{{contact_number}}", phone);
                        message = message.Replace("{{course_reg_name}}", course_name);
                        message = message.Replace("{{course_reg_time}}", timeslot);
                        message = message.Replace("{{course_reg_location}}", reg_location);
                        message = message.Replace("{{course_date}}", date);
                        message = message.Replace("{{qr_code}}", qr_code_path + qr_code + ".jpg");
                        string encodedmessage = HttpUtility.UrlEncode(message);
                        string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);


                        //_email.SendEmail(postString);

                        string full_name = first_name + " " + last_name;
                        string location = address_tc;
                        string workshop_name = workshop_title_tc;
                        HttpContext context = HttpContext.Current;
                        string domaiName = context.Request.Url.Host;
                        string button = domaiName + "/Media/QRCode/" + qr_code + ".jpg";
                        OmnichatContent content = new OmnichatContent();


                        if (lang == "hk_en")
                        {
                            content.trackId = "Miracle_rsvp_absented";
                            full_name = first_name + " " + last_name;
                            location = address_eng;
                            workshop_name = workshop_title_en;
                        }


                        content.trackId = "Miracle_rsvp_absented";
                        if (lang == "hk_en")
                        {
                            template = "miracle_rsvp_absented_trigger_en";
                            payload = "{\"id\": \"a080f562-c54b-4cff-bf2d-8fa18911060b\",\"block\":\"38305334-0ba4-4910-8380-33cff86019d3\",\"action\":\"bot\"}";
                        }
                        else
                        {
                            template = "miracle_rsvp_absented_trigger_tc";
                            payload = "{\"id\": \"a080f562-c54b-4cff-bf2d-8fa18911060b\",\"block\":\"04571730-6ac7-47d7-98a9-8f2712654889\",\"action\":\"bot\"}";
                        }


                        List<Parameter> listPara = new List<Parameter>();
                        Parameter para = new Parameter();
                        para.type = "payload";
                        para.text = button;
                        para.payload = payload;
                        listPara.Add(para);

                        List<Component> listComponent = new List<Component>();
                        Component component = new Component();
                        component.type = "button";
                        component.index = "0";
                        component.sub_type = "quick_reply";
                        component.parameters = listPara;
                        listComponent.Add(component);

                        List<Parameter> listPara1 = new List<Parameter>();
                        Parameter para1 = new Parameter();
                        para1.type = "text";
                        para1.text = first_name;


                        listPara1.Add(para1);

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
                        content.to = phone;
                        content.messages = listMessage;

                        _whatsapp.SendWhatsApp(content);

                        CRMWorkshopEnrollment enrollment = _workshop_services.GetWorkshopEnrollmentById(record.id);
                        enrollment.send_reminder = 2;
                        CRMWorkshopEnrollment updated_enrollment = _workshop_services.UpdateCRMEnrollmentById(enrollment);

                    }
                }


                result.StatusCode = 200;
                result.Message = "success";
                result.Data = lst_reminder;
                //_writelog.CwLog(log_folder, "total record sent out : " + lst_reminder.Count);

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
                //_writelog.CwLog(log_folder, "error : " + ex.ToString());
            }
            return result;
        }


        [HttpGet]
        [ActionName("GetWorkShopList")]
        public Models.ResultMsg GetWorkShopList(string access_token = "", string sign = "", string type = "", string code = "", string workshop_code = "")
        {


            bool isLogin = false;
            Models.ResultMsg objReturn = new Models.ResultMsg();

            try
            {
                //string access_token = "";
                //string sign = "";

                //access_token = HttpContext.Current.Request.Headers["access_token"];
                //sign = HttpContext.Current.Request.Headers["sign"];

                if (access_token != "null" && sign != "null")
                {

                    User logged_user = _member_services.GetUserByAccessToken(access_token);

                    if (logged_user == null)
                    {
                        //objReturn.StatusCode = 301;
                        //objReturn.Message = "token invalid";
                        //return objReturn;
                    }
                    else
                    {
                        string check_sign = _enc_util.ComputeMD5Hash(access_token + logged_user.sua_id + strKeyEnc);

                        if (sign != check_sign)
                        {
                            //objReturn.StatusCode = 301;
                            //objReturn.Message = "token invalid";
                            //return objReturn;
                        }
                        else
                        {
                            if (logged_user.login_fail_counter > 5)
                            {
                                //objReturn.StatusCode = 302;
                                //objReturn.Message = "account locked";
                                //return objReturn;
                            }
                            else
                            {
                                isLogin = true;
                            }
                        }

                    }
                }

                List<CRMWorkshop> workshops = new List<CRMWorkshop>();


                if (!String.IsNullOrEmpty(workshop_code))
                {
                    workshops = _workshop_services.GetWorkshopList(workshop_code);
                }
                else if (!String.IsNullOrEmpty(code))
                {

                    workshops = _workshop_services.GetWorkshopList(code, "2");

                    if(workshops.Count > 0)
                    {
                        if (workshops.FirstOrDefault().close_datetime != null)
                        {
                            if (workshops.FirstOrDefault().close_datetime.Value < DateTime.Now)
                            {
                                objReturn.StatusCode = 701;
                                objReturn.Message = "event closed";
                                return objReturn;
                            }
                        }
                    }

                }
                else if (isLogin == true)
                {
                    List<string> arr_publish = new List<string> { "1", "3"};
                    workshops = _workshop_services.GetWorkshopList(arr_publish);
                }
                else
                {
                    List<string> arr_publish = new List<string> { "1"};
                    workshops = _workshop_services.GetWorkshopList(arr_publish);
                }


                List<rep_WorkshopListModel> lstCourses = new List<rep_WorkshopListModel>();
                foreach (CRMWorkshop ws in workshops)
                {
                    rep_WorkshopListModel workshop = new rep_WorkshopListModel();
                    workshop.id = ws.id;
                    workshop.tutor_name = ws.tutor_name;
                    workshop.remark = ws.remark;

                    if (!String.IsNullOrEmpty(ws.img_1))
                    {
                        workshop.desktop_tc_img = "/Media/" + ws.img_1;
                    }

                    if (!String.IsNullOrEmpty(ws.img_3))
                    { 
                        workshop.desktop_en_img = "/Media/" + ws.img_3;                                  
                    }

                    if (!String.IsNullOrEmpty(ws.img_2))
                    {
                        workshop.mobile_tc_img = "/Media/" + ws.img_2;
                    }

                    if (!String.IsNullOrEmpty(ws.img_4))
                    {
                        workshop.mobile_en_img = "/Media/" + ws.img_4;
                    }
                    workshop.title_hk = ws.title_tc;
                    workshop.title_hk_en = ws.title_eng;
                    workshop.html_hk = ws.html_tc;
                    workshop.html_hk_en = ws.html_eng;


                    List<CRMWorkShopWithLocation> lstWorkShopDetail = new List<CRMWorkShopWithLocation>();

                    if (!String.IsNullOrEmpty(workshop_code))
                    {

                        lstWorkShopDetail = _workshop_services.GetWorkShopWithLocation(0,workshop_code);
                    }
                    else
                    {
                        lstWorkShopDetail = _workshop_services.GetWorkShopWithLocation(ws.id, "");
                    }

                    var lstGroupByLocation = lstWorkShopDetail.Where(x => x.workshop_id == ws.id).Select(m => new { m.location_id, m.address_tc, m.address_eng, m.title_tc, m.title_eng }).Distinct();
                    List<WorkShopLocation> lst_location = new List<WorkShopLocation>();
                    foreach (var location in lstGroupByLocation)
                    {
                        WorkShopLocation workshop_location = new WorkShopLocation();


                            workshop_location.address_hk_en = "(" + location.title_eng + ") " + location.address_eng;
                            workshop_location.address_hk = "(" + location.title_tc + ") " + location.address_tc;


                        var lstGroupByWorkShopDate = lstWorkShopDetail.Where(x => x.location_id == location.location_id && x.workshop_id == ws.id).Select(m => new { m.date }).Distinct();

                        List<WorkShopeDate> lst_workshop_date = new List<WorkShopeDate>();
                        foreach (var workShopDate in lstGroupByWorkShopDate)
                        {
                            WorkShopeDate workshop_date = new WorkShopeDate();
                            workshop_date.date = workShopDate.date.ToString("yyyy-MM-dd");

                            var lstTimeSlot = lstWorkShopDetail.Where(x => x.date == workShopDate.date && x.workshop_id == ws.id && x.location_id == location.location_id).Select(m => new { m.timeslot, m.id, m.quota_remain });

                            List<TimeSlot> lst_time_slot = new List<TimeSlot>();

                            foreach (var WorkShopTimeSlot in lstTimeSlot)
                            {

                                TimeSlot time_slot = new TimeSlot();
                                time_slot.workshop_detail_id = WorkShopTimeSlot.id;
                                time_slot.time_slot_hk = WorkShopTimeSlot.timeslot;
                                time_slot.time_slot_hk_en = WorkShopTimeSlot.timeslot;
                                time_slot.quota = WorkShopTimeSlot.quota_remain;
                                lst_time_slot.Add(time_slot);

                                if (WorkShopTimeSlot.quota_remain <= 0)
                                {
                                    if (ws.waiting_list == 1)
                                    {
                                        time_slot.time_slot_hk  = WorkShopTimeSlot.timeslot + " (名額已滿，候補名單登記)";
                                        time_slot.time_slot_hk_en = WorkShopTimeSlot.timeslot + " (Full, waiting list registration)";

                                        time_slot.quota = 999;
                                    }
                                    else
                                    {

                                        time_slot.time_slot_hk = WorkShopTimeSlot.timeslot + " (Full)";
                                        time_slot.time_slot_hk_en = WorkShopTimeSlot.timeslot + " (名額已滿)";
                                        time_slot.quota = WorkShopTimeSlot.quota_remain;
                                    }
                                }

                            }

                            workshop_date.workshop_time = lst_time_slot;
                            lst_workshop_date.Add(workshop_date);

                        }

                        workshop_location.workshop_date = lst_workshop_date;
                        lst_location.Add(workshop_location);
                    }
          
                    workshop.workshop_location = lst_location;
                    lstCourses.Add(workshop);
                }

                objReturn.StatusCode = 200;
                objReturn.Message = "Success";
                objReturn.Data = lstCourses;

            }
            catch (Exception ex)
            {
                objReturn.StatusCode = 500;
                objReturn.Message = "fail to get workshop list";
            }
            return objReturn;
        }



        [HttpGet]
        [ActionName("GetWorkShopListById")]
        public Models.ResultMsg GetWorkShopListById(int workshop_detail_id)
        {


            //bool isLogin = false;
            Models.ResultMsg objReturn = new Models.ResultMsg();

            try
            {
                //if (Request.Headers.Authorization != null && Request.Headers.Authorization.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase))
                //{
                //    // Extract the Bearer token
                //    string bear_token = Request.Headers.Authorization.Parameter;
                //    if (!String.IsNullOrEmpty(bear_token))
                //    {
                //        User member_samsung_code = _member_services.GetUserBySamsungCode(bear_token);
                //        User member_sua_id = _member_services.GetUserBySuaId(bear_token);
                //        if (member_samsung_code != null || member_sua_id != null)
                //        {
                //            isLogin = true;
                //        }

                //        if (!isLogin)
                //        {
                //            objReturn.StatusCode = 601;
                //            objReturn.Message = "token invalid";
                //            return objReturn;
                //        }
                //    }

                //}

                List<CRMWorkshop> workshops = new List<CRMWorkshop>();

                CRMWorkshop crm_workshop = _workshop_services.GetCRMWorkshopByDetailId(workshop_detail_id);

                workshops.Add(crm_workshop);

                List<rep_WorkshopListModel> lstCourses = new List<rep_WorkshopListModel>();
                foreach (CRMWorkshop ws in workshops)
                {
                    rep_WorkshopListModel workshop = new rep_WorkshopListModel();
                    workshop.id = ws.id;
                    workshop.tutor_name = ws.tutor_name;
                    workshop.remark = ws.remark;
                    workshop.desktop_tc_img = "/Media/" + ws.img_1;
                    workshop.desktop_en_img = "/Media/" + ws.img_3;
                    workshop.mobile_tc_img = "/Media/" + ws.img_2;
                    workshop.mobile_en_img = "/Media/" + ws.img_4;
                    workshop.title_hk = ws.title_tc;
                    workshop.title_hk_en = ws.title_eng;
                    workshop.html_hk = ws.html_tc;
                    workshop.html_hk_en = ws.html_eng;


                    List<CRMWorkShopWithLocation> lstWorkShopDetail = new List<CRMWorkShopWithLocation>();


                    lstWorkShopDetail = _workshop_services.GetWorkShopWithLocation(ws.id, "");


                    var lstGroupByLocation = lstWorkShopDetail.Where(x => x.workshop_id == ws.id && x.id != workshop_detail_id).Select(m => new { m.location_id, m.address_tc, m.address_eng, m.title_tc, m.title_eng }).Distinct();
                    List<WorkShopLocation> lst_location = new List<WorkShopLocation>();
                    foreach (var location in lstGroupByLocation)
                    {
                        WorkShopLocation workshop_location = new WorkShopLocation();


                        workshop_location.address_hk_en = "(" + location.title_eng + ") " + location.address_eng;
                        workshop_location.address_hk = "(" + location.title_tc + ") " + location.address_tc;


                        var lstGroupByWorkShopDate = lstWorkShopDetail.Where(x => x.location_id == location.location_id && x.workshop_id == ws.id && x.id != workshop_detail_id).Select(m => new { m.date }).Distinct();

                        List<WorkShopeDate> lst_workshop_date = new List<WorkShopeDate>();
                        foreach (var workShopDate in lstGroupByWorkShopDate)
                        {
                            WorkShopeDate workshop_date = new WorkShopeDate();
                            workshop_date.date = workShopDate.date.ToString("yyyy-MM-dd");

                            var lstTimeSlot = lstWorkShopDetail.Where(x => x.date == workShopDate.date && x.workshop_id == ws.id && x.location_id == location.location_id && x.id != workshop_detail_id).Select(m => new { m.timeslot, m.id, m.quota_remain });

                            List<TimeSlot> lst_time_slot = new List<TimeSlot>();

                            foreach (var WorkShopTimeSlot in lstTimeSlot)
                            {

                                TimeSlot time_slot = new TimeSlot();
                                time_slot.workshop_detail_id = WorkShopTimeSlot.id;
                                time_slot.time_slot_hk = WorkShopTimeSlot.timeslot;
                                time_slot.time_slot_hk_en = WorkShopTimeSlot.timeslot;
                                time_slot.quota = WorkShopTimeSlot.quota_remain;
                                lst_time_slot.Add(time_slot);

                                if (WorkShopTimeSlot.quota_remain <= 0)
                                {
                                    if (ws.waiting_list == 1)
                                    {
                                        time_slot.time_slot_hk = WorkShopTimeSlot.timeslot + " (名額已滿，候補名單登記)";
                                        time_slot.time_slot_hk_en = WorkShopTimeSlot.timeslot + " (Full, waiting list registration)";

                                        time_slot.quota = 999;
                                    }
                                    else
                                    {

                                        time_slot.time_slot_hk = WorkShopTimeSlot.timeslot + " (Full)";
                                        time_slot.time_slot_hk_en = WorkShopTimeSlot.timeslot + " (名額已滿)";
                                        time_slot.quota = WorkShopTimeSlot.quota_remain;
                                    }
                                }

                            }

                            workshop_date.workshop_time = lst_time_slot;
                            lst_workshop_date.Add(workshop_date);

                        }

                        workshop_location.workshop_date = lst_workshop_date;
                        lst_location.Add(workshop_location);
                    }

                    workshop.workshop_location = lst_location;
                    lstCourses.Add(workshop);
                }

                objReturn.StatusCode = 200;
                objReturn.Message = "Success";
                objReturn.Data = lstCourses;

            }
            catch (Exception ex)
            {
                objReturn.StatusCode = 500;
                objReturn.Message = "fail to get workshop list";
            }
            return objReturn;
        }



        [HttpPost]
        public Models.ResultMsg WorkShopEnrollment([FromBody] req_WorkShopEnrollment model)
        {

            var resultMsg = new Models.ResultMsg();
            int enrollment_id = 0;
            bool isLogin = false;
            string bear_token = "";
            string SuaId = "";
            CRMWorkshop ws = _workshop_services.GetCRMWorkshopByDetailId(model.workshop_detail_id);


            string access_token = "";
            string sign = "";

            //access_token = HttpContext.Current.Request.Headers["access_token"];
            //sign = HttpContext.Current.Request.Headers["sign"];

            access_token = model.access_token;
            sign = model.sign;

            User logged_user = new User();

            if (!String.IsNullOrEmpty(access_token) || !String.IsNullOrEmpty(sign))
            {

                logged_user = _member_services.GetUserByAccessToken(access_token);

                if (logged_user == null)
                {
                    //resultMsg.StatusCode = 301;
                    //resultMsg.Message = "token invalid";
                    //return resultMsg;
                }
                else
                {
                    string check_sign = _enc_util.ComputeMD5Hash(access_token + logged_user.sua_id + strKeyEnc);

                    if (sign != check_sign)
                    {
                        //resultMsg.StatusCode = 301;
                        //resultMsg.Message = "token invalid";
                        //return resultMsg;
                    }
                    else
                    {
                        if (logged_user.login_fail_counter > 5)
                        {
                            //resultMsg.StatusCode = 302;
                            //resultMsg.Message = "account locked";
                            //return resultMsg;
                        }
                        else
                        {
                            isLogin = true;
                            SuaId = logged_user.sua_id;
                            model.first_name = _enc_util.Decrypt(logged_user.first_name, strKeyEnc);
                            model.last_name = _enc_util.Decrypt(logged_user.last_name, strKeyEnc);
                            model.email = _enc_util.Decrypt(logged_user.email, strKeyEnc);
                            model.newsletter = 1;

                            if (!String.IsNullOrEmpty(logged_user.phoneNumber))
                            {
                                model.phone = _enc_util.Decrypt(logged_user.phoneNumber, strKeyEnc);
                            }
                        }
                    }

                }
            }

            string enc_firstname = _enc_util.Encrypt(model.first_name.ToLower(), strKeyEnc);
            string enc_lastname = _enc_util.Encrypt(model.last_name.ToLower(), strKeyEnc);
            string enc_email = _enc_util.Encrypt(model.email.ToLower(), strKeyEnc);
            string enc_phone = _enc_util.Encrypt(model.phone.ToLower(), strKeyEnc);
            RSVP_Exclusive_Email rsvp_exclusive_email = _workshop_services.GetRSVPExclusiveEmailByEmail(model.email);
            try
            {

                if (model.action == "walk_in")
                {
                    CRMWorkshopEnrollment enrollment = new CRMWorkshopEnrollment
                    {
                        workshop_detail_id = model.workshop_detail_id,
                        workshop_date = DateTime.ParseExact(model.workshop_date, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                        FirstName = enc_firstname,
                        LastName = enc_lastname,
                        Email = enc_email,
                        Phone = enc_phone,
                        Lang = model.lang,
                        Newsletter = model.newsletter,
                        remarks = rsvp_exclusive_email == null ? "" : rsvp_exclusive_email.remarks,
                        attend_status = 2,
                        enroll_timestamp = DateTime.Now,
                        attend_datetime = DateTime.Now,
                        qr_code = Guid.NewGuid().ToString().Replace("-", "").ToUpper()
                };
                    enrollment_id = _workshop_services.AddWorkshopEnrollment(enrollment);

                    //send coupon thru omichat
                    if(ws.publish_type == "2")
                    {
                        //SendWhatsappCoupon(model.email, model.phone, model.lang);
                    }

                    //cancel the workshop with same section
                    CRMWorkshopEnrollment cancel_enrollment = new CRMWorkshopEnrollment();

                    cancel_enrollment = _workshop_services.CancelEnrollemntInSameSection(model.workshop_detail_id, enc_email, enc_phone, SuaId);


                    if (cancel_enrollment != null)
                    {
                        SendConfirmationEmail(cancel_enrollment,0);
                        SendWhatsapp(cancel_enrollment,0);

                        //push waiting list to pending
                        CRMWorkshopEnrollment waiting_enrollment = _workshop_services.UpdateEnrollmentWaitingList(cancel_enrollment.workshop_detail_id);
                        if (waiting_enrollment != null)
                        {
                            SendConfirmationEmail(waiting_enrollment,1);
                            SendWhatsapp(waiting_enrollment,1);
                        }

                    }

                    AIWorkshopCodeUpdate(enrollment_id);

                    resultMsg.StatusCode = 200;
                    resultMsg.Message = "Success";
                    return resultMsg;
                };


                CRMWorkshopDetail checkQuota = _workshop_services.GetWorkshopDetailByDetailId(model.workshop_detail_id);
                int checkTotalSubmission = _workshop_services.GetEnrollmentSubmission(model.workshop_detail_id);

                if (checkQuota == null)
                {
                    resultMsg.StatusCode = 502;
                    resultMsg.Data = "Course not exist";
                    return resultMsg;
                }


                CRMWorkshopEnrollment checkDuplicationSubmit = _workshop_services.GetDuplicationSubmission(model.workshop_detail_id, enc_email, enc_phone);

                if (isLogin == true)
                {
                    checkDuplicationSubmit = _workshop_services.GetDuplicationSubmission(model.workshop_detail_id, enc_email, enc_phone, SuaId);
                };


                if (checkDuplicationSubmit != null)
                {
                    resultMsg.StatusCode = 703;
                    resultMsg.Data = "duplicated submission";
                    return resultMsg;
                }

                int result_code = 200;
                short attend_status = 10;
                if (ws.waiting_list == 1)
                {
                    if (checkQuota.seat_remain > 0 && checkTotalSubmission < checkQuota.quota)
                    {
                        attend_status = 0;
                    }
                    else
                    {
                        result_code = 201;
                    }
                }
                else
                {
                    if (checkQuota.seat_remain > 0 && checkTotalSubmission < checkQuota.quota)
                    {
                        attend_status = 0;
                    }
                    else
                    {
                        resultMsg.StatusCode = 704;
                        resultMsg.Data = "full quota";
                        return resultMsg;
                    }

                }

                if (model.action == "submit")
                {

                    if (isLogin == true && logged_user.is_editable == 1 && (logged_user.member_type == 1 || logged_user.member_type == 3))
                    {
                        List<User> check_user_phone = _member_services.CheckDuplicatePhoneNumber(enc_phone, SuaId);

                        if (check_user_phone.Count > 0)
                        {
                            resultMsg.StatusCode = 308;
                            resultMsg.Message = "duplicate phone number";
                            return resultMsg;
                        }

                        _member_services.EditMemberProfile(logged_user.sua_id, enc_phone, "", "",false);

                    }


                    if (checkQuota.seat_remain > 0 && checkTotalSubmission < checkQuota.quota)
                    {
                        attend_status = 0;
                    }

                    QRCodeUtil _qr_code = new QRCodeUtil();
                    string qr_code = Guid.NewGuid().ToString().Replace("-", "").ToUpper();
                    string qr_code_path = System.Configuration.ConfigurationManager.AppSettings["API_SAVEFOLDER_MEDIA"].ToString() + @"/QRcode/";

                    int qrWidth = 500;
                    int qrHeight = 500;
                    int Margin = 1;

                    string json = "";
                    string img_response = "";
                    FileUtil _file = new FileUtil();
                    UploadImageResponse image_src = new UploadImageResponse();
                    Bitmap bitmap_code = _qr_code.SaveQRCodeImage(qr_code, qrWidth, qrHeight, Margin);
                    string base64str_code = _file.BitmapToBase64String(bitmap_code);
                    json = "{\"base64Str\":\"" + base64str_code + "\", \"path\":\"QRCode\",\"filename\":\"" + qr_code + "\"}";
                    img_response = http_request.posturl_with_response(domian_name + upload_image_api, json);
                    image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);


                    CRMWorkshopEnrollment enrollment = new CRMWorkshopEnrollment
                    {
                        workshop_detail_id = model.workshop_detail_id,
                        workshop_date = DateTime.ParseExact(model.workshop_date, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                        FirstName = enc_firstname,
                        LastName = enc_lastname,
                        Email = enc_email,
                        Phone = enc_phone,
                        Lang = model.lang,
                        Newsletter = model.newsletter,
                        sua_id = SuaId,
                        qr_code = qr_code,
                        remarks = rsvp_exclusive_email == null ? "" : rsvp_exclusive_email.remarks,
                        attend_status = attend_status,
                        enroll_timestamp = DateTime.Now
                    };

                    enrollment_id = _workshop_services.AddWorkshopEnrollment(enrollment);

                    SendConfirmationEmail(enrollment,0);
                    SendWhatsapp(enrollment,0);
                }

                resultMsg.StatusCode = result_code;

            }
            catch (Exception ex)
            {
                resultMsg.StatusCode = 500;
                resultMsg.Data = ex.ToString();
            }
            return resultMsg;
        }



        [HttpGet]
        public Models.ResultMsg CheckDuplcateSubmission(int workshop_detail_id, string email = "", string phone = "", string access_token = "", string sign = "")
        {
            Models.ResultMsg resultMsg = new Models.ResultMsg();
            string sua_id = "";

            try
            {

                //string access_token = "";
                //string sign = "";

                //access_token = HttpContext.Current.Request.Headers["access_token"];
                //sign = HttpContext.Current.Request.Headers["sign"];

                if (access_token != "null" && sign != "null")
                {

                    User logged_user = _member_services.GetUserByAccessToken(access_token);

                    if (logged_user == null)
                    {
                        //resultMsg.StatusCode = 301;
                        //resultMsg.Message = "token invalid";
                        //return resultMsg;
                    }
                    else
                    {
                        string check_sign = _enc_util.ComputeMD5Hash(access_token + logged_user.sua_id + strKeyEnc);

                        if (sign != check_sign)
                        {
                            //resultMsg.StatusCode = 301;
                            //resultMsg.Message = "token invalid";
                            //return resultMsg;
                        }
                        else
                        {
                            if (logged_user.login_fail_counter > 5)
                            {
                                //resultMsg.StatusCode = 302;
                                //resultMsg.Message = "account locked";
                                //return resultMsg;
                            }
                            else
                            {
                                if (String.IsNullOrEmpty(logged_user.phoneNumber) && !String.IsNullOrEmpty(phone))
                                {

                                    User _check_user = _member_services.GetUserByPhone(_enc_util.Encrypt(phone, strKeyEnc));
                                    if (_check_user != null)
                                    {
                                        resultMsg.StatusCode = 308;
                                        resultMsg.Message = "duplicated user phone number";
                                        return resultMsg;
                                    }
                                }
                                sua_id = logged_user.sua_id;
                            }
                        }

                    }
                }


                CRMWorkshopEnrollmentViewModel enrollment_model = new CRMWorkshopEnrollmentViewModel();
                CRMWorkshopEnrollment enrollment = _workshop_services.GetWorkshopEnrollmentInSameSession(_enc_util.Encrypt(email, strKeyEnc), _enc_util.Encrypt(phone, strKeyEnc), sua_id, workshop_detail_id);



                if (enrollment != null)
                {
                    CRMWorkshopDetail workshop_detail = _workshop_services.GetWorkshopDetailByDetailId(enrollment.workshop_detail_id);
                    location location = _location_services.GetLocationById(workshop_detail.location_id);

                    enrollment_model.timeslot = workshop_detail.timeslot;
                    enrollment_model.date = enrollment.workshop_date.ToString("yyyy-MM-dd");
                    enrollment_model.location_tc = location.title_tc + " - " + location.address_tc;
                    enrollment_model.location_en = location.title_eng + " - " + location.address_eng;
                    enrollment_model.workshop_detail_id = enrollment.workshop_detail_id;
                    resultMsg.StatusCode = 703;
                    resultMsg.Message = "duplicate submission";
                    resultMsg.Data = enrollment_model;
                }
                else
                {
                    resultMsg.StatusCode = 200;
                    resultMsg.Message = "no duplicate submission";

                }

            }
            catch (Exception ex)
            {
                resultMsg.StatusCode = 500;
                resultMsg.Message = "check record failure";
            }
            return resultMsg;
        }


        [HttpPost]
        public Models.ResultMsg ModifyWorkShopEnrollment([FromBody] req_WorkShopEnrollment model)
        {

            var resultMsg = new Models.ResultMsg();
            bool isLogin = false;
            string SuaId = "";
            CRMWorkshop ws = _workshop_services.GetCRMWorkshopByDetailId(model.workshop_detail_id);
            try
            {

                string access_token = "";
                string sign = "";

                //access_token = HttpContext.Current.Request.Headers["access_token"];
                //sign = HttpContext.Current.Request.Headers["sign"];

                access_token = model.access_token;
                sign = model.sign;

                if (!String.IsNullOrEmpty(access_token) || !String.IsNullOrEmpty(sign))
                {

                    User logged_user = _member_services.GetUserByAccessToken(access_token);

                    if (logged_user == null)
                    {
                        //resultMsg.StatusCode = 301;
                        //resultMsg.Message = "token invalid";
                        //return resultMsg;
                    }
                    else
                    {
                        string check_sign = _enc_util.ComputeMD5Hash(access_token + logged_user.sua_id + strKeyEnc);

                        if (sign != check_sign)
                        {
                            //resultMsg.StatusCode = 301;
                            //resultMsg.Message = "token invalid";
                            //return resultMsg;
                        }
                        else
                        {
                            if (logged_user.login_fail_counter > 5)
                            {
                                //resultMsg.StatusCode = 302;
                                //resultMsg.Message = "account locked";
                                //return resultMsg;
                            }
                            else
                            {
                                SuaId = logged_user.sua_id;
                                isLogin = true;
                            }
                        }

                    }
                }

                CRMWorkshopDetail changeWorkshop = _workshop_services.GetWorkshopDetailByDetailId(model.workshop_detail_id);
                CRMWorkshopEnrollment enrollmentRecord = _workshop_services.GetWorkshopEnrollmentById(model.id);
                CRMWorkshopDetail originalWorkshop = _workshop_services.GetWorkshopDetailByDetailId(enrollmentRecord.workshop_detail_id);

                int totalSubmission = _workshop_services.GetEnrollmentSubmission(model.workshop_detail_id);

                if (isLogin == true)
                {
                    if (enrollmentRecord.sua_id != SuaId)
                    {
                        resultMsg.StatusCode = 505;
                        resultMsg.Data = "Course info not match";
                        return resultMsg;
                    }
                }
                else
                {
                    if (_enc_util.Decrypt(enrollmentRecord.Email, strKeyEnc).ToLower() != model.email.ToLower() || _enc_util.Decrypt(enrollmentRecord.Phone, strKeyEnc).ToLower() != model.phone.ToLower())
                    {
                        resultMsg.StatusCode = 505;
                        resultMsg.Data = "Course info not match";
                        return resultMsg;
                    }
                }

                //check course exist
                if (changeWorkshop == null)
                {
                    resultMsg.StatusCode = 502;
                    resultMsg.Data = "Course not exist";
                    return resultMsg;
                }

                //check change time not over 3
                if (enrollmentRecord.change_count >= 3)
                {
                    resultMsg.StatusCode = 504;
                    resultMsg.Data = "exceed modify limit";
                    return resultMsg;
                }

                QRCodeUtil _qr_code = new QRCodeUtil();
                string qr_code = Guid.NewGuid().ToString().Replace("-", "").ToUpper();
                string qr_code_path = System.Configuration.ConfigurationManager.AppSettings["API_SAVEFOLDER_MEDIA"].ToString() + @"/QRcode/";

                int qrWidth = 500;
                int qrHeight = 500;
                int Margin = 1;

                string json = "";
                string img_response = "";
                FileUtil _file = new FileUtil();
                UploadImageResponse image_src = new UploadImageResponse();
                Bitmap bitmap_code = _qr_code.SaveQRCodeImage(qr_code, qrWidth, qrHeight, Margin);
                string base64str_code = _file.BitmapToBase64String(bitmap_code);
                json = "{\"base64Str\":\"" + base64str_code + "\", \"path\":\"QRCode\",\"filename\":\"" + qr_code + "\"}";
                img_response = http_request.posturl_with_response(domian_name + upload_image_api, json);
                image_src = JsonConvert.DeserializeObject<UploadImageResponse>(img_response);

                short attend_status = 10;
                if (changeWorkshop.seat_remain > 0 && totalSubmission < changeWorkshop.quota)
                {
                    attend_status = 0;
                }

                enrollmentRecord.workshop_detail_id = model.workshop_detail_id;
                enrollmentRecord.workshop_date = DateTime.ParseExact(model.workshop_date, "yyyy-MM-dd", CultureInfo.InvariantCulture); ;
                enrollmentRecord.qr_code = qr_code;
                enrollmentRecord.attend_status = attend_status;
                enrollmentRecord.change_count = enrollmentRecord.change_count + 1;

                CRMWorkshopEnrollment updated_enrollment = _workshop_services.UpdateCRMEnrollmentById(enrollmentRecord);
                int updated_org_seat_result = _workshop_services.UpdateWorkshopSeatRemain(originalWorkshop.id);
                int updated_new_seat_result = _workshop_services.UpdateWorkshopSeatRemain(enrollmentRecord.workshop_detail_id);

                SendConfirmationEmail(updated_enrollment,0);
                SendWhatsapp(updated_enrollment,0);


                //push waiting list to pending
                CRMWorkshopEnrollment waiting_enrollment = _workshop_services.UpdateEnrollmentWaitingList(originalWorkshop.id);
                if (waiting_enrollment != null)
                {
                    SendConfirmationEmail(waiting_enrollment,1);
                    SendWhatsapp(waiting_enrollment,1);
                }             

                resultMsg.StatusCode = 200;
                resultMsg.Message = "Succes";

            }
            catch (Exception ex)
            {
                resultMsg.StatusCode = 500;
                resultMsg.Data = "submit error";
            }
            return resultMsg;
        }


        [HttpPost]
        public Models.ResultMsg CancelWorkshopEnrollment([FromBody] req_WorkShopEnrollment model)
        {

            var resultMsg = new Models.ResultMsg();
            bool isLogin = false;
            string SuaId = "";

            try
            {

                string access_token = "";
                string sign = "";

                //access_token = HttpContext.Current.Request.Headers["access_token"];
                //sign = HttpContext.Current.Request.Headers["sign"];
                access_token = model.access_token;
                sign = model.sign;

                if (!String.IsNullOrEmpty(access_token) || !String.IsNullOrEmpty(sign))
                //if (access_token != "null" && sign != "null")
                {

                    User logged_user = _member_services.GetUserByAccessToken(access_token);

                    if (logged_user == null)
                    {
                        //resultMsg.StatusCode = 301;
                        //resultMsg.Message = "token invalid";
                        //return resultMsg;
                    }
                    else
                    {
                        string check_sign = _enc_util.ComputeMD5Hash(access_token + logged_user.sua_id + strKeyEnc);

                        if (sign != check_sign)
                        {
                            //resultMsg.StatusCode = 301;
                            //resultMsg.Message = "token invalid";
                            //return resultMsg;
                        }
                        else
                        {
                            if (logged_user.login_fail_counter > 5)
                            {
                                //resultMsg.StatusCode = 302;
                                //resultMsg.Message = "account locked";
                                //return resultMsg;
                            }
                            else
                            {
                                SuaId = logged_user.sua_id;
                            }
                        }

                    }
                }

                if (!String.IsNullOrEmpty(model.email))
                {
                    model.email = _enc_util.Encrypt(model.email.ToLower().Trim(), strKeyEnc);
                }

                if (!String.IsNullOrEmpty(model.phone))
                {
                    model.phone = _enc_util.Encrypt(model.phone.ToLower().Trim(), strKeyEnc);
                }


                CRMWorkshopEnrollment enrollmentRecord = _workshop_services.GetWorkshopEnrollmentById(model.id); 
                int org_status = enrollmentRecord.attend_status;

                if (isLogin == true)
                {
                    if (enrollmentRecord.sua_id != SuaId && (enrollmentRecord.attend_status == -1 || enrollmentRecord.attend_status == 1 || enrollmentRecord.attend_status == 2))
                    {
                        resultMsg.StatusCode = 705;
                        resultMsg.Data = "Course info not match";
                        return resultMsg;
                    }
                }
                else
                {
                    if ((_enc_util.Decrypt(enrollmentRecord.Email, strKeyEnc).ToLower() != model.email.ToLower() || _enc_util.Decrypt(enrollmentRecord.Phone, strKeyEnc).ToLower() != model.phone.ToLower()) && (enrollmentRecord.attend_status == -1 || enrollmentRecord.attend_status == 1 || enrollmentRecord.attend_status == 2))
                    {
                        resultMsg.StatusCode = 705;
                        resultMsg.Data = "Course info not match";
                        return resultMsg;
                    }
                }

                enrollmentRecord.attend_status = -1;
                CRMWorkshopEnrollment updated_enrollment = _workshop_services.UpdateCRMEnrollmentById(enrollmentRecord);


                SendConfirmationEmail(updated_enrollment,0);
                SendWhatsapp(updated_enrollment,0);

                //update workshop seat remain
                int updated_new_seat_result = _workshop_services.UpdateWorkshopSeatRemain(enrollmentRecord.workshop_detail_id);

                if (org_status == 0)
                {
                    //push waiting list to pending
                    CRMWorkshopEnrollment waiting_enrollment = _workshop_services.UpdateEnrollmentWaitingList(enrollmentRecord.workshop_detail_id);
                    if (waiting_enrollment != null)
                    {
                        SendConfirmationEmail(waiting_enrollment, 1);
                        SendWhatsapp(waiting_enrollment, 1);
                    }
                }

                resultMsg.StatusCode = 200;
                resultMsg.Message = "Success";

            }
            catch (Exception ex)
            {
                resultMsg.StatusCode = 500;
                resultMsg.Message = "submit error";
            }
            return resultMsg;
        }





        [HttpGet]
        public Models.ResultMsg GetEnrollmentList(string access_token = "", string sign= "",string email = "", string phone = "")
        {

            bool isLogin = false;
            string SuaId = "";
            Models.ResultMsg objReturn = new Models.ResultMsg();

            try
            {
                //string access_token = "";
                //string sign = "";

                //access_token = HttpContext.Current.Request.Headers["access_token"];
                //sign = HttpContext.Current.Request.Headers["sign"];

                //if (!String.IsNullOrEmpty(access_token) || !String.IsNullOrEmpty(sign))
                if (access_token != "null" && sign != "null")
                {

                    User logged_user = _member_services.GetUserByAccessToken(access_token);

                    if (logged_user == null)
                    {
                        //objReturn.StatusCode = 301;
                        //objReturn.Message = "token invalid";
                        //return objReturn;
                    }
                    else
                    {
                        string check_sign = _enc_util.ComputeMD5Hash(access_token + logged_user.sua_id + strKeyEnc);

                        if (sign != check_sign)
                        {
                            //objReturn.StatusCode = 301;
                            //objReturn.Message = "token invalid";
                            //return objReturn;
                        }
                        else
                        {
                            if (logged_user.login_fail_counter > 5)
                            {
                                //objReturn.StatusCode = 302;
                                //objReturn.Message = "account locked";
                                //return objReturn;
                            }
                            else
                            {
                                SuaId = logged_user.sua_id;
                                email = logged_user.email;
                                phone = logged_user.phoneNumber;
                            }
                        }

                    }
                }



                if(String.IsNullOrEmpty(SuaId))
                {
                    if (!String.IsNullOrEmpty(email))
                    {
                        email = _enc_util.Encrypt(email.ToLower(), strKeyEnc);
                    }

                    if (!String.IsNullOrEmpty(phone))
                    {
                        phone = _enc_util.Encrypt(phone.ToLower(), strKeyEnc);

                    }
                }

                List<CRMWorkshopEnrollmentViewModel> lst_enrollment = _workshop_services.GetWorkshopEnrollmentViewModelList(email, phone, SuaId);

                List<CRMWorkshopEnrollmentViewModel> new_lst_enrollment = new List<CRMWorkshopEnrollmentViewModel>();

                if (lst_enrollment != null)
                {
                    foreach (CRMWorkshopEnrollmentViewModel item in lst_enrollment)
                    {
                        CRMWorkshopEnrollmentViewModel enrollment_model = new CRMWorkshopEnrollmentViewModel();

                        enrollment_model.FirstName = _enc_util.Decrypt(item.FirstName, strKeyEnc);
                        enrollment_model.LastName = _enc_util.Decrypt(item.LastName, strKeyEnc);
                        enrollment_model.Email = _enc_util.Decrypt(item.Email, strKeyEnc);
                        enrollment_model.Phone = _enc_util.Decrypt(item.Phone, strKeyEnc);
                        enrollment_model.location_tc = item.location_tc;
                        enrollment_model.location_en = item.location_en;
                        enrollment_model.title_tc = item.title_tc;
                        enrollment_model.title_en = item.title_en;
                        enrollment_model.date = item.date;
                        enrollment_model.timeslot = item.timeslot;
                        enrollment_model.id = item.id;
                        enrollment_model.workshop_detail_id = item.workshop_detail_id;
                        enrollment_model.change_count = item.change_count;
                        enrollment_model.attend_status = item.attend_status;

                        DateTime workshop_datetime = DateTime.Parse(item.date + " " + item.timeslot.Substring(0, 5));

                        TimeSpan difference = workshop_datetime - DateTime.Now;
                        if (item.change_count < 3 && (item.attend_status == 0 || item.attend_status == 10) && difference.TotalHours >= 36)
                        {
                            enrollment_model.is_editable = 1;
                        }

                        item.is_cancel = 0;
                        if (difference.TotalHours >= 1 && (item.attend_status == 0 || item.attend_status == 10))
                        {
                            enrollment_model.is_cancel = 1;
                        }

                        new_lst_enrollment.Add(enrollment_model);
                    }
                }

                objReturn.StatusCode = 200;
                objReturn.Message = "Success";
                objReturn.Data = new_lst_enrollment;

            }
            catch (Exception ex)
            {
                objReturn.StatusCode = 500;
                objReturn.Message = "fail to get workshop list";
            }
            return objReturn;
        }

        public void SendWhatsappCoupon(string email, string phone, string lang)
        {
            string chatBotID = "a080f562-c54b-4cff-bf2d-8fa18911060b";
            string wtsappTempl_tc = "miracle_event_checkin_tc_v2";
            string wtsappTempl_en = "miracle_event_checkin_en_v2";


           // RSVP_Exclusive_Email exclusive_record = _workshop_services.GetRSVPExclusiveEmailByEmail(email);

            string payload_tc = "{\"id\": \"" + chatBotID + "\",\"block\":\"7812b277-f0f9-4e38-992e-4adca363a0cf\",\"action\":\"bot\"}";
            string payload_en = "{\"id\": \"" + chatBotID + "\",\"block\":\"70d77cee-60c1-421b-9570-5f39e8e6fcbe\",\"action\":\"bot\"}";


            List<Parameter> listPara = new List<Parameter>();
            Parameter para = new Parameter();
            para.type = "payload";
            para.payload = lang == "hk_en" ? payload_en : payload_tc;
            listPara.Add(para);

            List<Component> listComponent = new List<Component>();
            Component component = new Component();
            component.type = "button";
            component.index = "0";
            component.sub_type = "quick_reply";
            component.parameters = listPara;
            listComponent.Add(component);

            //List<Parameter> listPara1 = new List<Parameter>();
            //Parameter para1 = new Parameter();
            //para1.type = "text";
            //para1.text = "test";

            //Parameter para2 = new Parameter();
            //para2.type = "text";
            //para2.text = "test";

            //Parameter para3 = new Parameter();
            //para3.type = "text";
            //para3.text = "test";

            //Parameter para4 = new Parameter();
            //para4.type = "text";
            //para4.text = "test";

            //listPara1.Add(para1);
            //listPara1.Add(para2);
            //listPara1.Add(para3);
            //listPara1.Add(para4);


            ////component 2
            //Component component1 = new Component();
            //component1.type = "body";
            //component1.index = "0";
            //component1.sub_type = "url";
            //component1.parameters = listPara1;
            //listComponent.Add(component1);


            WhatsppTemplate whatsapp_template = new WhatsppTemplate();
            whatsapp_template.name = lang == "hk_en" ? wtsappTempl_en : wtsappTempl_tc;
            whatsapp_template.language = lang == "hk_en" ? "en" : "zh_HK";
            whatsapp_template.components = listComponent;


            List<MessageType> listMessage = new List<MessageType>();
            MessageType message_type = new MessageType();
            message_type.type = "whatsappTemplate";
            message_type.whatsappTemplate = whatsapp_template;
            listMessage.Add(message_type);


            OmnichatContent content = new OmnichatContent();
            content.trackId = "paradigm_event_crm_workshop";
            content.platform = "whatsapp";
            content.channelId = "85236984698";
            content.to = phone;
            content.messages = listMessage;
            _whatsapp.SendWhatsApp(content);
        }


        public void SendWhatsapp(CRMWorkshopEnrollment content,int is_push_record)
        {
            CRMWorkshop crm_worskhop = _workshop_services.GetCRMWorkshopByDetailId(content.workshop_detail_id);
            if(crm_worskhop.publish_type == "2")
            {
                //SendWhatsappPrivate(content, is_push_record, crm_worskhop.campaign_code);
            }
            else
            {
                //SendWhatsappGeneric(content);
            }
        }

        public void AIWorkshopCodeUpdate(int enrollment_id)
        {
            AIWorkshop_Code used_code = _coupon_code_services.GetAIWorkshopCodeByEnrollmentId(enrollment_id);
            if(used_code == null)
            {
                AIWorkshop_Code unused_code = _coupon_code_services.GetUnusedAIWorkshopCode();

                bool result = _coupon_code_services.UpdateAIWorkshopCode(unused_code.id, enrollment_id);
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

        public void SendConfirmationEmailGeneric(CRMWorkshopEnrollment content,int is_push_record)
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

            if(content.Lang == "hk_en")
            {
                google_url = enrollment_model.google_link_eng;
            }

            bool result = false;
            //string strSotagePage = HttpContext.Current.Server.MapPath("~/");
            String url = gems_url;
            String from_name = "Samsung HK";
            String from_mail = "noreply@hk.mkt.samsung.com";
            String to_mail = dec_email;
            String to_name = dec_firstname;
            String subject = "";
            string template = "";
            String message = "";
            String final_url = url;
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
            SendLog email_log = new SendLog {
                Send_Type = "E",
                Message = message,
                Receiver = content.Email,
                RecordDateTime = DateTime.Now,
                Send_By = 9999,
                Message_Status = "1"
            };
            int log_id = _log_services.AddSendEmailLog(email_log);

        }


        public void SendConfirmationEmailPrivate(CRMWorkshopEnrollment content, int is_push_record,string campaign_code = "")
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
            String url = gems_url;
            String from_name = "Samsung HK";
            String from_mail = "noreply@hk.mkt.samsung.com";
            String to_mail = dec_email;
            String to_name = dec_firstname;
            String subject = "";
            string template = "";
            String message = "";
            String final_url = url;
            string name = "";
            string course_name = "";
            string reg_location = "";
            string bottom_link = "";
            string subject_name = "";

            if(content.Lang == "hk_en")
            {
                if(content.FirstName == "4MAL+P3LUQhAvH348ZSoww==" && content.LastName == "4MAL+P3LUQhAvH348ZSoww==")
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

            if(message.Lang == "en")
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


        public void SendWhatsappPrivate(CRMWorkshopEnrollment message,int is_push_record,string campaign_code = "")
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
                    //button = domaiName + "/membership/event_form?lang=hk_en&code=" + campaign_code;
                    button = "https://hkclubs.samsung.com/membership/event_form?lang=hk_en&code=" + campaign_code;
                }
                else
                {
                    template = "private_rsvp_cancellation_trigger_tc";
                    //button = domaiName + "/membership/event_form?lang=hk&code=" + campaign_code;
                    button = "https://hkclubs.samsung.com/membership/event_form?lang=hk&code=" + campaign_code;
                }
            }
            else if (enrollment_model.attend_status == 10)
            {
                content.trackId = "workshop_waiting_list";
                if (message.Lang == "hk_en")
                {

                    if (!String.IsNullOrEmpty(enrollment_model.sua_id))
                    {
                        //button = domaiName + "/membership/login?lang=hk_en";
                        button = "https://hkclubs.samsung.com/membership/login?lang=hk_en";
                    }
                    else
                    {
                        //button = domaiName + "/membership/inquiry?lang=hk_en";
                        button = "https://hkclubs.samsung.com/membership/inquiry?lang=hk_en";
                    }

                    template = "private_rsvp_waiting_list_trigger_en";
                }
                else
                {
                    if (!String.IsNullOrEmpty(enrollment_model.sua_id))
                    {
                        //button = domaiName + "/membership/login?lang=hk";
                        button = "https://hkclubs.samsung.com/membership/login?lang=hk";

                    }
                    else
                    {
                        //button = domaiName + "/membership/inquiry?lang=hk_en";
                        button = "https://hkclubs.samsung.com/membership/inquiry?lang=hk";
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

    }
}