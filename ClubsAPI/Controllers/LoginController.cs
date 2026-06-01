using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Utilities;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Http;

namespace ClubsAPI.Controllers
{
    public class LoginController : BaseController
    {
        //private PasswordUtil _password_util = new PasswordUtil();
        //private DataEncryptionUtil _enc_util = new DataEncryptionUtil();
        //private MemberSevices _member_services = new MemberSevices();
        //private StringUtil _string_util = new StringUtil();
        // GET: Login
        [HttpPost]
        [ActionName("ClubsLoginAccess")]
        public ResultMsg ClubsLoginAccess(ClubsLoginRequest login)
        {
            ResultMsg result = new ResultMsg();
            string strKeyEnc = System.Configuration.ConfigurationManager.AppSettings["enckey"].ToString();
            string mdPwd = _password_util.md5Pwd(login.password);
            string encEmail = _enc_util.Encrypt(login.email, strKeyEnc);

            try
            {
                User login_user = new User();
                if (!String.IsNullOrEmpty(login.access_token_sa))
                {
                    login_user = _member_services.MemberLogin("", "", login.access_token_sa, 2);

                    if (login_user == null)
                    {
                        result.StatusCode = 301;
                        result.Message = "Invalid token";
                        return result;
                    }
                }
                else
                {
                    login_user = _member_services.MemberLogin(encEmail, mdPwd, "", 1);

                    if (login_user == null)
                    {
                        result.StatusCode = 303;
                        result.Message = "Incorrect email or password";
                        return result;
                    }
                    else
                    {
                        if(login_user.password != mdPwd)
                        {
                            result.StatusCode = 303;
                            result.Message = "Incorrect email or password";
                            return result;
                        }
                    }

                }

                LoginAccess login_access = new LoginAccess();


                if (login_user != null)
                {

                    if (!String.IsNullOrEmpty(login.access_token_sa))
                    {
                        string sign = _enc_util.ComputeMD5Hash(login.access_token_sa + login_user.sua_id + strKeyEnc);

                        if (login.sign_sa != sign)
                        {
                            result.StatusCode = 301;
                            result.Message = "Invalid token";
                            return result;
                        }
                    }


                    if (login_user.login_fail_counter >= 5)
                    {
                        result.StatusCode = 302;
                        result.Message = "Account has been locked";
                        return result;
                    }

                    //UserProfile user_profile = _member_services.GetUserProfile(login_user.sua_id);


                    login_access.access_token = _string_util.RandomString(24);
                    login_access.token_expire_time = DateTime.Now.AddHours(24);
                    login_access.signature = _enc_util.ComputeMD5Hash(login_access.access_token + login_user.sua_id + strKeyEnc);

                    //JWTHeader header = new JWTHeader();
                    //header.alg = "MD5";
                    //header.type = "JWT";

                    //JWTPayload payload = new JWTPayload();
                    //payload.sua_id = login_user.sua_id;
                    //payload.first_name = _enc_util.Decrypt(login_user.first_name, strKeyEnc);
                    //payload.last_name = _enc_util.Decrypt(login_user.last_name, strKeyEnc);
                    //payload.email = _enc_util.Decrypt(login_user.email, strKeyEnc);
                    //payload.phone = _enc_util.Decrypt(user_profile.phone, strKeyEnc);
                    //payload.expire_date = DateTime.Now.AddHours(24).ToString("yyyy-MM-dd HH:mm:ss");
                    //payload.access_token = _string_util.RandomString(24);
                    ////payload.sign = _enc_util.ComputeMD5Hash(payload.access_token + login_user.sua_id + strKeyEnc);
                    //payload.point_balance = user_profile.redeem_point;

                    //JWTSignature singature = new JWTSignature();
                    ////singature.signature = _password_util.md5Pwd(payload.sua_id + "@@" + DateTime.Now.AddMinutes(120).ToString("yyyyMMddHHmmss"));
                    //singature.signature = _enc_util.ComputeMD5Hash(payload.access_token + login_user.sua_id + strKeyEnc);

                    //byte[] bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(header));
                    //string base64String = Convert.ToBase64String(bytes);
                    //content.header = base64String;

                    //bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload));
                    //base64String = Convert.ToBase64String(bytes);
                    //content.payload = base64String;

                    //bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(singature));
                    //base64String = Convert.ToBase64String(bytes);
                    //content.signature = base64String;

                    string access_token = _member_services.UpdateLoginCode(login_access.access_token, DateTime.Now.AddMinutes(120), login_user.sua_id, login_user.sa_access_token);

                    LoginRecords login_log = new LoginRecords
                    {
                        sua_id = login_user.sua_id,
                        record_datetime = DateTime.Now
                    };

                    int update_login_log = _member_services.UpdateLoginLog(login_log);

                }

                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = login_access;
                return result;
            }
            catch(Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Login failure";
                return result;
            }
        }



        [HttpPost]
        [ActionName("ForgetPassword")]
        public ResultMsg ForgetPassword([FromBody] MemberModel model)
        {
            ResultMsg result = new ResultMsg();

            try
            {
                User user = _member_services.GetUserByEmail(_enc_util.Encrypt(model.email, strKeyEnc));


                if (user != null)
                {
                    if (user.member_type == 2)
                    {
                        result.StatusCode = 309;
                        result.Message = "account linked sa";
                        return result;
                    }

                    string reset_password_code =  _string_util.RandomString(24);
                    user.reset_password_code = reset_password_code;
                    user.password_timestamp = DateTime.Now.AddHours(24);
                    int update_result = _member_services.ResetPasswordCode(user);

                    // send email
                    //UserProfile user_profile = _member_services.GetUserProfile(user.sua_id);

                    String dec_email = _enc_util.Decrypt(user.email, strKeyEnc);
                    String dec_firstname = _enc_util.Decrypt(user.first_name, strKeyEnc);
                    String dec_lastname = _enc_util.Decrypt(user.last_name, strKeyEnc);
                    String dec_phone = _enc_util.Decrypt(user.phoneNumber, strKeyEnc);

                    String url = gems_url;
                    String from_name = "Samsung HK";
                    String from_mail = "noreply@hk.mkt.samsung.com";
                    String to_mail = _enc_util.Decrypt(user.email, strKeyEnc);
                    String to_name = _enc_util.Decrypt(user.first_name, strKeyEnc);
                    String subject = "";
                    string template = "";
                    String message = "";
                    String final_url = url;
                    string name = "";


                    if (user.default_language == "eng")
                    {
                        subject = HttpContext.Current.Server.UrlEncode("[Samsung Clubs] Your reset password link");
                        template = email_folder + @"reset_passwd_email_en.html";
                        name = dec_firstname + " " + dec_lastname;
                    }
                    else
                    {
                        subject = HttpContext.Current.Server.UrlEncode("[Samsung Clubs] 重設密碼連結");
                        template = email_folder + @"reset_passwd_email.html";
                        name = dec_lastname + " " + dec_firstname;
                    }


                    message = File.ReadAllText(template);
                    message = message.Replace("{{name}}", name);
                    message = message.Replace("{{Surname}}", dec_firstname);
                    message = message.Replace("{{reset_url}}", domian_name + "/" + _web_alias + "/reset_password?reset_code=" + reset_password_code + "&sua_id=" + user.sua_id);
                    message = message.Replace("{{sua_id}}", user.sua_id);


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

                }
                else
                {
                    result.StatusCode = 306;
                    result.Message = "user does not exist";
                    return result;
                }


                result.StatusCode = 200;
                result.Message = "Success";
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "forget password failure";
                return result;
            }
        }





        [HttpPost]
        [ActionName("ResetPassword")]
        public ResultMsg ResetPassword([FromBody] ResetPasswordModel model)
        {
            ResultMsg result = new ResultMsg();

            try
            {
                User user = _member_services.GetUserByResetCode(model.reset_code);
                string mdPwd = _password_util.md5Pwd(model.password);

                if (user != null)
                {
                    if (DateTime.Now < user.password_timestamp)
                    {

                        string reset_password_code = _string_util.RandomString(24);
                        user.reset_password_code = reset_password_code;
                        user.password_timestamp = DateTime.Now;
                        user.password = mdPwd;
                        int update_result = _member_services.ResetPasswordCode(user);
                        bool reset_passowrd = _member_services.ResetPassword(user);
                        if (reset_passowrd == false)
                        {
                            result.StatusCode = 500;
                            result.Message = "Fail to reset password";
                            return result;
                        }

                    }
                    else
                    {
                        result.StatusCode = 307;
                        result.Message = "reset code not valid";
                        return result;
                    }

                }
                else
                {
                    result.StatusCode = 306;
                    result.Message = "user not exist";
                    return result;
                }


                result.StatusCode = 200;
                result.Message = "Success";
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to reset password";
                return result;
            }
        }



        [HttpPost]
        [ActionName("ClubsLoginOTP")]
        public ResultMsg ClubsLoginOTP(ClubsLoginRequest login)
        {
            ResultMsg result = new ResultMsg();
            string strKeyEnc = System.Configuration.ConfigurationManager.AppSettings["enckey"].ToString();
            string mdPwd = _password_util.md5Pwd(login.password);
            string encEmail = _enc_util.Encrypt(login.email, strKeyEnc);

            try
            {
                User login_user = new User();

                login_user = _member_services.MemberLogin(encEmail, mdPwd, "", 1);
                MemberModel member_model = new MemberModel();

                if (login_user == null)
                {
                    result.StatusCode = 303;
                    result.Message = "Incorrect email or password";
                    return result;
                }
                else
                {

                    if (login_user.member_type == 2 || login_user.member_type == 3)
                    {
                        result.StatusCode = 309;
                        result.Message = "link up already, please use sa login";
                        return result;
                    }
                    if (login_user.password != mdPwd)
                    {
                        result.StatusCode = 303;
                        result.Message = "Incorrect email or password";
                        return result;
                    }
                }

          
                if (login_user != null)
                {

                    if (login_user.login_fail_counter >= 5)
                    {
                        result.StatusCode = 302;
                        result.Message = "Account has been locked";
                        return result;
                    }                  

                }

                member_model.email = _enc_util.Decrypt(login_user.email, strKeyEnc);
                member_model.first_name = _enc_util.Decrypt(login_user.first_name, strKeyEnc);
                member_model.sua_id = login_user.sua_id;
                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = member_model;
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Login failure";
                return result;
            }
        }
    }
}