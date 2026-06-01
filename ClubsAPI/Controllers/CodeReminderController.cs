using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Services.services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ClubsAPI.Controllers
{
    public class CodeReminderController : BaseController
    {
        private CouponCodeServices _coupon_code_services = new CouponCodeServices();
        private MemberSevices _member_services = new MemberSevices();
        private EmailHelper _email = new EmailHelper();
        private SMSHelper _sms = new SMSHelper();

        [HttpPost]
        public ResultMsg SendEmailReminder()
        {
            ResultMsg result = new ResultMsg();
            try
            {
                DateTime today = DateTime.Today;
                DateTime d45daysBefore = today.AddDays(-45);

                List<Clubs_Revamp_Code> codes = _coupon_code_services.GetClubsRevampCodeByDate(d45daysBefore, "email");
                List<CodeReminderModel> emailList = GetUserSendList(codes);
                result.Data = emailList;
                SendEmail(emailList);

                result.StatusCode = 200;
                result.Message = "email reminder sent";

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            
            return result;
        }

        public List<CodeReminderModel> GetUserSendList(List<Clubs_Revamp_Code> codes)
        {
            List<CodeReminderModel> user_list = new List<CodeReminderModel>();
            List<string> usedCoupon_list = _coupon_code_services.GetUsedCodeList();

            foreach (Clubs_Revamp_Code code in codes)
            {
                if (usedCoupon_list.Contains(code.Code))
                {
                    continue;
                }

                CodeReminderModel model = new CodeReminderModel();
                User user = _member_services.GetUserBySuaId(code.sua_id);
                model.Code = code.Code;
                model.sua_id = user.sua_id;
                model.email = user.email;
                model.first_name = user.first_name;
                model.last_name = user.last_name;
                model.phoneNumber = user.phoneNumber;
                model.default_language = user.default_language;

                user_list.Add(model);
            }

            return user_list;
        }

        public void SendEmail(List<CodeReminderModel> user_list)
        {
            foreach (CodeReminderModel user in user_list)
            {
                string dec_email = _enc_util.Decrypt(user.email, strKeyEnc);
                String url = gems_url;
                String from_name = "Samsung HK";
                String from_mail = "noreply@hk.mkt.samsung.com";
                String to_mail = dec_email;
                String to_name = _enc_util.Decrypt(user.last_name, strKeyEnc);
                String subject = "";
                String message = "";
                String final_url = url;
                string template = "";
                string name = "";

                if (user.default_language == "eng") 
                {
                    template = email_folder + @"workshop_enrollment_en.html";
                    name = _enc_util.Decrypt(user.first_name, strKeyEnc) + " " + _enc_util.Decrypt(user.last_name, strKeyEnc);
                    subject = "Revamp Code Reminder enenen";
                    
                }
                else
                {
                    template = email_folder + @"workshop_enrollment_tc.html";
                    subject = "Revamp Code Reminder tctctc";
                    name = _enc_util.Decrypt(user.last_name, strKeyEnc) + " " + _enc_util.Decrypt(user.first_name, strKeyEnc);
                }

                message = File.ReadAllText(template);
                message = message.Replace("{{name}}", name);
                string encodedmessage = HttpUtility.UrlEncode(message);
                string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                _email.SendEmail(postString);
                SendLog email_log = new SendLog
                {
                    Send_Type = "E",
                    Message = message,
                    Receiver = user.email,
                    RecordDateTime = DateTime.Now,
                    Send_By = 9999,
                    Message_Status = "1"
                };

                int log_id = _log_services.AddSendEmailLog(email_log);
                _coupon_code_services.UpdateReminderSendStatus(user.Code, "email");

            }
        }


        [HttpPost]
        public async Task<ResultMsg> SendSMSReminder()
        {
            ResultMsg result = new ResultMsg();
            try
            {
                DateTime today = DateTime.Today;
                DateTime d53daysBefore = today.AddDays(-53);

                List<Clubs_Revamp_Code> codes = _coupon_code_services.GetClubsRevampCodeByDate(d53daysBefore, "sms");               
                List<CodeReminderModel> phoneList = GetUserSendList(codes);
                result.Data = phoneList;
                await SendSMSAsync(phoneList);
                result.StatusCode = 200;
                result.Message = "SMS reminder sent";

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }

            return result;
        }

        public async Task SendSMSAsync(List<CodeReminderModel> user_list)
        {
            foreach (CodeReminderModel user in user_list)
            {
                string message = "";
                if (user.default_language == "eng")
                {
                    message = "en send sms reminder, code " + user.Code;
                }
                else
                {
                    message = "tc send sms reminder, code " + user.Code;
                }
                

                string phoneNumber = _enc_util.Decrypt(user.phoneNumber, strKeyEnc);              
                var sendRes = await SMSHelper.SendSMS(phoneNumber, message);

                _coupon_code_services.UpdateReminderSendStatus(user.Code, "sms");

            }

        }


    }
}