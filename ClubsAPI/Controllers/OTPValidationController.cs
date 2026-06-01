using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Api;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

namespace ClubsAPI.Controllers
{
    public class OTPValidationController : BaseController
    {

        [HttpPost]
        [ActionName("SendOTPCode")]
        public ResultMsg SendOTPCode([FromBody] OTP_request otp_request)
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "get otp code fail";

            try
            {

                //if (!Request.Headers.Contains("sua_id"))
                //{
                //    result.StatusCode = 301;
                //    result.Message = Request.Headers.Contains("sua_id").ToString();
                //    return result;
                //}

                //User user = _member_services.GetUserBySuaId(Request.Headers.GetValues("sua_id").FirstOrDefault());

                //if (user == null)
                //{
                //    result.StatusCode = 305;
                //    result.Message = "Invalid sua_id";
                //    return result;
                //}


                User user = _member_services.GetUserBySuaId(otp_request.sua_id);

                if (user == null)
                {
                    result.StatusCode = 305;
                    result.Message = "Invalid sua_id";
                    return result;
                }

                bool remove_record = _otp_servies.RemoveOldRecord();
                OTPValidation otp = new OTPValidation();
                otp.email = user.email;

                Random random = new Random();
                int sixDigitNumber = random.Next(100000, 1000000);
                otp.otp = sixDigitNumber.ToString();
                otp.verifyType = "email";
                otp.record_datetime = DateTime.Now;
                otp.status = "0";

                int otp_id = _otp_servies.InsertOPT(otp);

                if(otp_id > 0)
                {
                    //send email;
                    //string strSotagePage = HttpContext.Current.Server.MapPath("~/");
                    //UserProfile user_profile = _member_services.GetUserProfile(user.sua_id);


                    String dec_email = _enc_util.Decrypt(user.email, strKeyEnc);
                    String dec_firstname = _enc_util.Decrypt(user.first_name, strKeyEnc);
                    String dec_lastname = _enc_util.Decrypt(user.last_name, strKeyEnc);
                    String dec_phone = _enc_util.Decrypt(user.phoneNumber, strKeyEnc);

                    String url = gems_url;
                    String from_name = "Samsung HK";
                    String from_mail = "noreply@hk.mkt.samsung.com";
                    String to_mail = _enc_util.Decrypt(user.email,strKeyEnc);
                    String to_name = _enc_util.Decrypt(user.first_name,strKeyEnc);
                    String subject = "";
                    string template = "";
                    String message = "";
                    String final_url = url;
                    string name = "";


                    if (user.default_language == "eng")
                    {
                        subject = HttpContext.Current.Server.UrlEncode("[Samsung Clubs] Your One-time verification (OTP)code");
                        template = email_folder + @"otp_code_en.html";

                        if (user.first_name == "4MAL+P3LUQhAvH348ZSoww==" && user.last_name == "4MAL+P3LUQhAvH348ZSoww==")
                        {
                            name = "Dear Member";
                        }
                        else
                        {
                            name = dec_firstname + " " + dec_lastname;
                        }
                    }
                    else
                    {
                        subject = HttpContext.Current.Server.UrlEncode("[Samsung Clubs] 您的一次性驗証碼 (OTP)");
                        template = email_folder + @"otp_code_tc.html";

                        if (user.first_name == "4MAL+P3LUQhAvH348ZSoww==" && user.last_name == "4MAL+P3LUQhAvH348ZSoww==")
                        {
                            name = "親愛的會員";
                        }
                        else
                        {
                            name = dec_lastname + " " + dec_firstname;
                        }
                    }



                    message = File.ReadAllText(template);
                    message = message.Replace("{{name}}", name);
                    message = message.Replace("{{sms_code}}", sixDigitNumber.ToString());


                    string encodedmessage = HttpContext.Current.Server.UrlEncode(message);
                    string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                    EmailHelper email = new EmailHelper();
                    email.SendEmail(postString);
                    SendLog email_log = new SendLog
                    {
                        Send_Type = "E",
                        Message = message,
                        Receiver = dec_email,
                        RecordDateTime = DateTime.Now,
                        Send_By = 9999,
                        Message_Status = "1"
                    };
                    int log_id = _log_services.AddSendEmailLog(email_log);

                    result.StatusCode = 200;
                    result.Message = "success";
                }
                return result;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "fail to send code";
            }
            return result;
        }


        [HttpPost]
        [ActionName("OTPVerification")]
        public ResultMsg OTPVerification([FromBody] OTP_request otp_request)
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 309;
            result.Message = "otp verify failure";

            try
            {
                //if (!Request.Headers.Contains("sua_id"))
                //{
                //    result.StatusCode = 301;
                //    result.Message = "Invalid sua_id";
                //    return result;
                //}


                //User user = _member_services.GetUserBySuaId(Request.Headers.GetValues("sua_id").FirstOrDefault());

                //if (user == null)
                //{
                //    result.StatusCode = 305;
                //    result.Message = "Invalid sua_id";
                //    return result;
                //}

                User user = _member_services.GetUserBySuaId(otp_request.sua_id);
                if (user == null)
                {
                    result.StatusCode = 305;
                    result.Message = "Invalid sua_id";
                    return result;
                }

                OTPValidation otp = new OTPValidation();
                otp.otp = otp_request.code;
                otp.email = user.email;

                bool check_otp = _otp_servies.OPTVerify(otp);

                if(check_otp)
                {
                    result.StatusCode = 200;
                    result.Message = "success";
                }

                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 309;
                result.Message = "otp verify failure";
            }
            return result;
        }

    }
}