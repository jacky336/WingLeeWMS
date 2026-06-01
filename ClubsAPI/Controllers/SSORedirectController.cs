using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Services.services;
using ClubsCRM.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Mvc;

namespace ClubsAPI.Controllers
{
    public class SSORedirectController : Controller
    {
        // GET: SSORedirect
        private MemberSevices _member_services = new MemberSevices();
        public CouponCodeServices _coupon_code_services = new CouponCodeServices();
        public SESPromotionSevices _ses_promotion_services = new SESPromotionSevices();
        public ProductSevices _product_services = new ProductSevices();
        private GCDMSevices _gcdm_services = new GCDMSevices();
        private string samsung_account_domain = ConfigurationManager.AppSettings["samsung_account_domain"].ToString();
        private string samsung_account_api = ConfigurationManager.AppSettings["samsung_account_api"].ToString();
        private string samsung_developer_client_id = ConfigurationManager.AppSettings["samsung_developer_client_id"].ToString();
        private string samsung_developer_client_secret = ConfigurationManager.AppSettings["samsung_developer_client_secret"].ToString();
        private string strKeyEnc = ConfigurationManager.AppSettings["enckey"].ToString();
        private string domain_name = ConfigurationManager.AppSettings["domain_name"].ToString();
        private DataEncryptionUtil _data_encryption_util = new DataEncryptionUtil();
        private StringUtil _string_util = new StringUtil();
        private LogSevices _log_services = new LogSevices();

        public string gems_url = ConfigurationManager.AppSettings["gems_url"].ToString();
        public string email_folder = ConfigurationManager.AppSettings["email_template"].ToString();
        public string _web_alias = "membership";
        public string upload_file_path = ConfigurationManager.AppSettings["API_SAVEFOLDER"].ToString();


        public ActionResult IndexGetCode()
        {
            //var referrerUrl = Request.UrlReferrer;
            //ViewBag.Referrer = referrerUrl.ToString();
            //ViewBag.Error = "Access pages is forbidden";
            var referrerUrl = "test";

            // Check if referrer URL is not null
            if (referrerUrl != null)
            {
                if (referrerUrl.ToString().Contains(samsung_account_domain))
                {

                    string code = Request.QueryString["code"];
                    string state = Request.QueryString["state"];
                    string clubs_token = "";
                    string redirect_url = "";
                    string[] arr_state = null;



                    if (!String.IsNullOrEmpty(state))
                    {
                        arr_state = state.Split('|');
                        if (arr_state.Length >= 2)
                        {
                            clubs_token = state.Split('|')[0];
                            redirect_url = state.Split('|')[1];
                        }
                        else
                        {
                            clubs_token = state;
                        }
                    }

                    string strSUaID = "";

                    SamsungAccInfo samsung_profile = new SamsungAccInfo();

                    if (!String.IsNullOrEmpty(code))
                    {
                        ViewBag.code = code;
                        ViewBag.code = state;
                        return View();
                    }
                    else
                    {
                        // return login fail page
                        return View();
                    }

                }
                else
                {
                    //page forbidden
                    return View();
                }

            }
            else
            {
                //page forbidden
                return View();
            }

        }


        public ActionResult Index()
        {
            var referrerUrl = Request.UrlReferrer;
            //ViewBag.Referrer = referrerUrl.ToString();
            ViewBag.Error = "Access pages is forbidden";
            SSOViewMOdel_test vm = new SSOViewMOdel_test();
            //var referrerUrl = "test";

            // Check if referrer URL is not null
            if (referrerUrl != null)
            {
                if (referrerUrl.ToString().Contains(samsung_account_domain))
                {
                    string code = Request.QueryString["code"];
                    string state = Request.QueryString["state"];
                    string clubs_token = "";
                    string redirect_url = "";
                    string[] arr_state = null;
                    string campaign_code = "";

                    if (!String.IsNullOrEmpty(state))
                    {
                        arr_state = state.Split('|');
                        if (arr_state.Length >= 2)
                        {
                            clubs_token = state.Split('|')[0];
                            campaign_code = state.Split('|')[1];
                        }
                    }

                    string strSUaID = "";

                    SamsungAccInfo samsung_profile = new SamsungAccInfo();

                    if (!String.IsNullOrEmpty(code))
                    {
                        //Get access token;
                        AccessToken access_token = GetAccessToken(code , "Index");


                        if (access_token == null)
                        {
                            // return login fail page
                            vm.message = "sa login failure";
                            return Redirect(domain_name + "/" + _web_alias + "/login_fail?message=get_access_code_fail");
                        }

                        samsung_profile = GetSamsungUserProfile(access_token.access_token, access_token.userId);

                        if (samsung_profile == null)
                        {
                            // return login fail page
                            vm.message = "sa login failure";
                            return Redirect(domain_name + "/" + _web_alias + "/login_fail?message=get_profile_fail");
                        }

                        string bday = samsung_profile.birthdate != null ? samsung_profile.birthdate.Substring(0, 4) + "-" + samsung_profile.birthdate.Substring(4, 2) + "-01" : "";


                        //login by sa
                        User user = _member_services.GetUserBySamsungCode(samsung_profile.sub);

                        //if not clubs acc or new sa account , create a dummy acc in clubs
                        if (user == null)
                        {

                            strSUaID = _string_util.MD5String(DateTime.Now.ToString());
                            var strMemberCode = samsung_profile.given_name + samsung_profile.family_name + bday;

                            User _user = new User
                            {
                                sua_id = strSUaID,
                                first_name = _data_encryption_util.Encrypt(samsung_profile.given_name, strKeyEnc),
                                last_name = _data_encryption_util.Encrypt(samsung_profile.family_name, strKeyEnc),
                                email = _data_encryption_util.Encrypt(samsung_profile.email, strKeyEnc),
                                password = "94dd8f797a54943d205a5b568701e829",
                                date_of_birth = _data_encryption_util.Encrypt(bday, strKeyEnc),
                                member_code = _data_encryption_util.Encrypt(strMemberCode, strKeyEnc),
                                status = 1,
                                record_datetime = DateTime.Now,
                                //objUser.last_login_time = DateTime.Now;
                                last_login_time = DateTime.Now,
                                gender = "M",
                                checkTerms = "Y",
                                newsLetter = "Y",
                                email_code = "",
                                city = "HK",  //所属地区
                                password_timestamp = DateTime.Now,
                                samsung_code = samsung_profile.sub,
                                is_editable = 1,
                                default_language = "tc",
                                member_type = 3,
                                popup_count = 0,
                                campaign_code = !String.IsNullOrEmpty(campaign_code) && campaign_code != "undefined" ? "CRM_" + campaign_code : null
                            };

                            UserProfile _user_profile = new UserProfile
                            {
                                sua_id = strSUaID,
                                industry = "",
                                income_range = "",
                                marriage = "",
                                no_of_child = "",
                                education_lvl = "",
                                hobbit = "",
                                where_to_know_me = "",
                                default_language = "tc",
                                phone = null,
                                record_datetime = DateTime.Now,
                                redeem_point = 0
                            };



                            int result = _member_services.RegisterMember(_user, _user_profile);
                            //if (result == 1)
                            //{

                                GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                                {
                                    Name = "user",
                                    DataId = strSUaID,
                                    Last_datetime = DateTime.Now,
                                    Is_Sub = false
                                };
                                int gcdm_log = _gcdm_services.AddGCDMRecord(gcdm_datalog);


                              if(campaign_code == "PromoterPoints")
                              {
                                //send welcome email
                                String dec_email = _data_encryption_util.Decrypt(_user.email, strKeyEnc);
                                String dec_firstname = _data_encryption_util.Decrypt(_user.first_name, strKeyEnc);
                                String dec_lastname = _data_encryption_util.Decrypt(_user.last_name, strKeyEnc);


                                String url = gems_url;
                                String from_name = "Samsung HK";
                                String from_mail = "noreply@hk.mkt.samsung.com";
                                String to_mail = _data_encryption_util.Decrypt(_user.email, strKeyEnc);
                                String to_name = _data_encryption_util.Decrypt(_user.first_name, strKeyEnc);
                                String subject = "";
                                string template = "";
                                String message = "";
                                String final_url = url;
                                string name = "";



                                template = email_folder + @"promotion_point.html";
                                subject = HttpContext.Server.UrlEncode("恭喜您已成功換領Trip.com HK$300優惠碼！Congratulations! Here is your Trip.com HK$300 discount! ");


                                message = System.IO.File.ReadAllText(template);
                                message = message.Replace("{{name}}", samsung_profile.given_name);
                                //message = message.Replace("{{code_end_date2}}", code_end_date2);


                                string encodedmessage = HttpContext.Server.UrlEncode(message);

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

                                // return profile edit page
                            //}
                        }
                        else
                        {
                            //if (user.samsung_code != "error")
                            //{
                            strSUaID = user.sua_id;
                            User update_new_user = new User();
                            update_new_user.first_name = _data_encryption_util.Encrypt(samsung_profile.given_name, strKeyEnc);
                            update_new_user.last_name = _data_encryption_util.Encrypt(samsung_profile.family_name, strKeyEnc);
                            update_new_user.email = _data_encryption_util.Encrypt(samsung_profile.email, strKeyEnc);
                            update_new_user.sa_access_token = access_token.access_token;
                            //user.date_of_birth = _data_encryption_util.Encrypt(bday, strKeyEnc);

                            int update_samsung_account = _member_services.UpdatedClubsMemberInfo(user);

                            if (user.email != _data_encryption_util.Encrypt(samsung_profile.email, strKeyEnc) ||
                                user.date_of_birth != _data_encryption_util.Encrypt(samsung_profile.birthdate, strKeyEnc) ||
                                user.first_name != _data_encryption_util.Encrypt(samsung_profile.given_name, strKeyEnc) ||
                                user.last_name != _data_encryption_util.Encrypt(samsung_profile.family_name, strKeyEnc))
                            {
                                GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                                {
                                    Name = "user",
                                    DataId = strSUaID,
                                    Last_datetime = DateTime.Now,
                                    Is_Sub = false
                                };
                                int gcdm_log = _gcdm_services.AddGCDMRecord(gcdm_datalog);
                            }
                            //}
                            //else
                            //{
                            //    vm.message = "get account error";
                            //    return Redirect(domain_name + "/wingo/login_fail?message=get_account_error");
                            //}
                        }




                        string update_login_access_code = _member_services.UpdateLoginCode(_string_util.RandomString(24), DateTime.Now.AddMinutes(120), strSUaID,access_token.access_token);

                        vm.message = "sa login success";
                        vm.access_token = update_login_access_code;
                        vm.sua_id = strSUaID;
                        vm.sign = _data_encryption_util.ComputeMD5Hash(update_login_access_code + strSUaID + strKeyEnc);
                        return Redirect(domain_name + "/" + _web_alias + "/after_samsung_account_login?access_token=" + vm.access_token + "&sign=" + vm.sign + "&redirect_url=" + redirect_url);



                    }
                    else
                    {
                        // return login fail page
                        vm.message = "sa login failure";
                        return Redirect(domain_name + "/" + _web_alias + "/login_fail?message=get_code_fail");
                    }

                }
                else
                {
                    //page forbidden
                    vm.message = "page forbidden";
                    return View();
                }

            }
            else
            {
                //page forbidden
                vm.message = "page forbidden";
                return View();
            }

        }


        public ActionResult LocalIndex()
        {

            string url = "http://localhost:3000/" + _web_alias;
            var referrerUrl = Request.UrlReferrer;
            //ViewBag.Referrer = referrerUrl.ToString();
            ViewBag.Error = "Access pages is forbidden";
            SSOViewMOdel_test vm = new SSOViewMOdel_test();
            //var referrerUrl = "test";

            // Check if referrer URL is not null
            if (referrerUrl != null)
            {
                if (referrerUrl.ToString().Contains(samsung_account_domain))
                {
                    string code = Request.QueryString["code"];
                    string state = Request.QueryString["state"];
                    string clubs_token = "";
                    string redirect_url = "";
                    string[] arr_state = null;
                    string campaign_code = "";

                    if (!String.IsNullOrEmpty(state))
                    {
                        arr_state = state.Split('|');
                        if (arr_state.Length >= 2)
                        {
                            clubs_token = state.Split('|')[0];
                            campaign_code = state.Split('|')[1];
                        }
                    }


                    string strSUaID = "";

                    SamsungAccInfo samsung_profile = new SamsungAccInfo();
                    //samsung_profile.sub = "Hw8bB2oyaGwCPGhgCDm49WVHRjDEx5FOTTwSQWxLY0c";
                    //samsung_profile.family_name = "Lee";
                    //samsung_profile.given_name = "Chun Ho";
                    //samsung_profile.birthdate = "19810122";
                    //samsung_profile.preferred_username = "jackylee336@yahoo.com";
                    //samsung_profile.email = "jackylee336@yahoo.com";
                    //samsung_profile.email_verified = true;

                    if (!String.IsNullOrEmpty(code))
                    {
                        //Get access token;
                        AccessToken access_token = GetAccessToken(code, "LocalIndex");


                        if (access_token == null)
                        {
                            // return login fail page
                            vm.message = "sa login failure";
                            return Redirect(url + "/login_fail?message=get_access_code_fail");
                        }

                        samsung_profile = GetSamsungUserProfile(access_token.access_token, access_token.userId);

                        if (samsung_profile == null)
                        {
                            // return login fail page
                            vm.message = "sa login failure";
                            return Redirect(url + "/login_fail?message=get_profile_fail");
                        }

                        string bday = samsung_profile.birthdate != null ? samsung_profile.birthdate.Substring(0, 4) + "-" + samsung_profile.birthdate.Substring(4, 2) + "-01" : "";


                        //login by sa
                        User user = _member_services.GetUserBySamsungCode(samsung_profile.sub);

                        //if not clubs acc or new sa account , create a dummy acc in clubs
                        if (user == null)
                        {

                            strSUaID = _string_util.MD5String(DateTime.Now.ToString());
                            var strMemberCode = samsung_profile.given_name + samsung_profile.family_name + bday;

                            User _user = new User
                            {
                                sua_id = strSUaID,
                                first_name = _data_encryption_util.Encrypt(samsung_profile.given_name, strKeyEnc),
                                last_name = _data_encryption_util.Encrypt(samsung_profile.family_name, strKeyEnc),
                                email = _data_encryption_util.Encrypt(samsung_profile.email, strKeyEnc),
                                password = "94dd8f797a54943d205a5b568701e829",
                                date_of_birth = _data_encryption_util.Encrypt(bday, strKeyEnc),
                                member_code = _data_encryption_util.Encrypt(strMemberCode, strKeyEnc),
                                status = 1,
                                record_datetime = DateTime.Now,
                                //objUser.last_login_time = DateTime.Now;
                                last_login_time = DateTime.Now,
                                gender = "M",
                                checkTerms = "Y",
                                newsLetter = "Y",
                                email_code = "",
                                city = "HK",  //所属地区
                                password_timestamp = DateTime.Now,
                                samsung_code = samsung_profile.sub,
                                is_editable = 1,
                                default_language = "tc",
                                member_type = 3,
                                popup_count = 0,
                                campaign_code = !String.IsNullOrEmpty(campaign_code) && campaign_code != "undefined" ? "CRM_" + campaign_code : null
                            };

                            UserProfile _user_profile = new UserProfile
                            {
                                sua_id = strSUaID,
                                industry = "",
                                income_range = "",
                                marriage = "",
                                no_of_child = "",
                                education_lvl = "",
                                hobbit = "",
                                where_to_know_me = "",
                                default_language = "tc",
                                phone = null,
                                record_datetime = DateTime.Now,
                                redeem_point = 0
                            };



                            int result = _member_services.RegisterMember(_user, _user_profile);
                            if (result == 1)
                            {
                                GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                                {
                                    Name = "user",
                                    DataId = strSUaID,
                                    Last_datetime = DateTime.Now,
                                    Is_Sub = false
                                };

                                int gcdm_log = _gcdm_services.AddGCDMRecord(gcdm_datalog);
                                // return profile edit page
                            }
                        }
                        else
                        {
                            //if (user.samsung_code != "error")
                            //{
                                strSUaID = user.sua_id;
                                user.first_name = _data_encryption_util.Encrypt(samsung_profile.given_name, strKeyEnc);
                                user.last_name = _data_encryption_util.Encrypt(samsung_profile.family_name, strKeyEnc);
                                user.email = _data_encryption_util.Encrypt(samsung_profile.email, strKeyEnc);
                                user.sa_access_token = access_token.access_token;
                                //user.date_of_birth = _data_encryption_util.Encrypt(bday, strKeyEnc);
                                int update_samsung_account = _member_services.UpdatedClubsMemberInfo(user);

                            //}
                            //else
                            //{
                            //    vm.message = "get account error";
                            //    return Redirect(url + "/login_fail?message=get_account_error");
                            //}
                        }

                        string update_login_access_code = _member_services.UpdateLoginCode(_string_util.RandomString(24), DateTime.Now.AddMinutes(120), strSUaID, access_token.access_token);

                        vm.message = "sa login success";
                        vm.access_token = update_login_access_code;
                        vm.sua_id = strSUaID;
                        vm.sign = _data_encryption_util.ComputeMD5Hash(update_login_access_code + strSUaID + strKeyEnc);
                        return Redirect(url + "/after_samsung_account_login?access_token=" + vm.access_token + "&sign=" + vm.sign + "&redirect_url=" + redirect_url);



                    }
                    else
                    {
                        // return login fail page
                        vm.message = "sa login failure";
                        return Redirect(url + "/login_fail?message=get_code_fail");
                    }

                }
                else
                {
                    //page forbidden
                    vm.message = "page forbidden";
                    return View("");
                }

            }
            else
            {
                //page forbidden
                vm.message = "page forbidden";
                return View();
            }

        }

        public ActionResult SALinkUp()
        {
            var referrerUrl = Request.UrlReferrer;
            ViewBag.Referrer = referrerUrl.ToString();
            ViewBag.Error = "Access pages is forbidden";
            SSOViewMOdel_test vm = new SSOViewMOdel_test();
            //var referrerUrl = "test";

            // Check if referrer URL is not null
            if (referrerUrl != null)
            {
                if (referrerUrl.ToString().Contains(samsung_account_domain))
                {
                    string code = Request.QueryString["code"];
                    string state = Request.QueryString["state"];
                    string clubs_token = "";
                    string[] arr_state = null;
                    string campaign_code = "";

                    //if (!String.IsNullOrEmpty(state))
                    //{
                    //    clubs_token = state;
                    //}


                    if (!String.IsNullOrEmpty(state))
                    {
                        arr_state = state.Split('|');
                        if (arr_state.Length >= 2)
                        {
                            clubs_token = state.Split('|')[0];
                            campaign_code = state.Split('|')[1];
                        }
                        else
                        {
                            clubs_token = state;
                        }
                    }

                    SamsungAccInfo samsung_profile = new SamsungAccInfo();

                    if (!String.IsNullOrEmpty(code))
                    {
                        //Get access token;
                        AccessToken access_token = GetAccessToken(code, "SALinkUp");


                        if (access_token == null)
                        {
                            // return login fail page
                            vm.message = "sa login failure";
                            //return Redirect(domain_name + "/wingo/login_fail?message=get_access_code_fail");
                            return Redirect(domain_name + "/" + _web_alias + "/get_access_code_fail");
                        }

                        samsung_profile = GetSamsungUserProfile(access_token.access_token, access_token.userId);

                        if (samsung_profile == null)
                        {
                            // return login fail page
                            vm.message = "sa login failure";
                            //return Redirect(domain_name + "/wingo/login_fail?message=get_profile_fail");
                            return Redirect(domain_name + "/" + _web_alias + "/get_profile_fail");
                        }

                        string bday = samsung_profile.birthdate != null ? samsung_profile.birthdate.Substring(0, 4) + "-" + samsung_profile.birthdate.Substring(4, 2) + "-01" : "";

                        //link up account

                        User check_SA_account = _member_services.GetUserBySamsungCode(samsung_profile.sub);

                        if(check_SA_account != null)
                        {
                            vm.message = "sa account linked already";
                            //return Redirect(domain_name + "/wingo/login_fail?message=sa_account_linked_already");
                            return Redirect(domain_name + "/" + _web_alias + "/is_linked");
                        }

                        User user_not_linked_sa = _member_services.GetUserByAccessToken(clubs_token);
                        if (user_not_linked_sa != null)
                        {
                            if (String.IsNullOrEmpty(user_not_linked_sa.samsung_code))
                            {
                                int update_samsung_code = _member_services.UpdateSamsungAccountCode(samsung_profile.sub, user_not_linked_sa.sua_id);

                                User sa_info = new User();
                                sa_info.sua_id = user_not_linked_sa.sua_id;
                                sa_info.first_name = _data_encryption_util.Encrypt(samsung_profile.given_name, strKeyEnc);
                                sa_info.last_name = _data_encryption_util.Encrypt(samsung_profile.family_name, strKeyEnc);
                                sa_info.email = _data_encryption_util.Encrypt(samsung_profile.email, strKeyEnc);
                                sa_info.date_of_birth = _data_encryption_util.Encrypt(bday, strKeyEnc);
                                sa_info.clubs_email = user_not_linked_sa.email;
                                sa_info.clubs_phone = user_not_linked_sa.phoneNumber;
                                sa_info.is_editable = 1;
                                sa_info.member_type = 2;
                                sa_info.sa_link_datetime = DateTime.Now;
                                sa_info.sa_access_token = access_token.access_token;
                                sa_info.campaign_code = !String.IsNullOrEmpty(campaign_code) && campaign_code != "undefined" ? "CRM_" + campaign_code : null;
                                int update_clubs_info = _member_services.UpdatedClubsMemberInfo(sa_info);

                                //check any sent code
                                //Clubs_Revamp_Code RevampCode = new Clubs_Revamp_Code();
                                //RevampCode = _coupon_code_services.GetClubsRevampCodeBySuaId(sa_info.sua_id);
                                //bool isOldCode = false;
                                //if (RevampCode == null)
                                //{
                                //    RevampCode = _coupon_code_services.GetClubsRevampCode();
                                //    bool update_revamp_code = _coupon_code_services.UpdateClubsRevampCode(RevampCode.id, sa_info.sua_id);
                                //}
                                //else
                                //{
                                //    if(RevampCode.record_datetime == null)
                                //    {
                                //        isOldCode = true;
                                //    }
                                //}

                                //copy product registration from ses
                                ProductRegistrationForSES(sa_info.sua_id);


                                ////send welcome email
                                //String dec_email = _data_encryption_util.Decrypt(sa_info.email, strKeyEnc);
                                //String dec_firstname = _data_encryption_util.Decrypt(sa_info.first_name, strKeyEnc);
                                //String dec_lastname = _data_encryption_util.Decrypt(sa_info.last_name, strKeyEnc);


                                //String url = gems_url;
                                //String from_name = "Samsung HK";
                                //String from_mail = "noreply@hk.mkt.samsung.com";
                                //String to_mail = _data_encryption_util.Decrypt(sa_info.email, strKeyEnc);
                                //String to_name = _data_encryption_util.Decrypt(sa_info.first_name, strKeyEnc);
                                //String subject = "";
                                //string template = "";
                                //String message = "";
                                //String final_url = url;
                                //string name = "";
                                //string code_end_date1 = "";
                                //string code_end_date2 = "";


                                //DateTime currentDate = DateTime.Now; // or any specific date
                                //DateTime Phase1_endDate = new DateTime(2026, 3, 2);
                                //DateTime EndDate = DateTime.Now.AddDays(60);
                                //DateTimeFormatInfo us = new CultureInfo("en-US", false).DateTimeFormat;

                                //if (isOldCode == false && RevampCode.record_datetime != null)
                                //{
                                //    EndDate = RevampCode.record_datetime.Value.AddDays(60);
                                //}


                                //if (user_not_linked_sa.default_language == "eng")
                                //{

                                //    if (isOldCode)
                                //    {
                                //        template = email_folder + @"clubs_revamp_trigger_en.html";
                                //    }
                                //    else
                                //    {
                                //        template = email_folder + @"clubs_revamp_trigger_v2_en.html";
                                //    }

                                //    if (currentDate < Phase1_endDate)
                                //    {
                                //        code_end_date1 = EndDate.ToString("dd-MMM-yyyy",us);
                                //        code_end_date2 = EndDate.ToString("dd MMMM yyyy",us);
                                //    }
                                //    else
                                //    {
                                //        code_end_date1 = "30-Apr-2026";
                                //        code_end_date2 = "30 April 2026";
                                //    }


                                //    subject = HttpContext.Server.UrlEncode(dec_firstname + ", you have successfully linked your ClubS and Samsung Account. Redeem your exclusive HK$100 promo code");
                                //    name = dec_firstname + " " + dec_lastname;
                                //}
                                //else
                                //{
                                //    if (currentDate < Phase1_endDate)
                                //    {
                                //        code_end_date1 = EndDate.ToString("yyyy年MM月dd日");
                                //        code_end_date2 = EndDate.ToString("yyyy年MM月dd日");
                                //    }
                                //    else
                                //    {
                                //        code_end_date1 = "2026年4月30日";
                                //        code_end_date2 = "2026年4月30日";
                                //    }

                                //    subject = HttpContext.Server.UrlEncode(dec_firstname + "，您已成功連結 ClubS 與三星帳戶，領取您的專屬港幣$100兌換碼");
                                //    if (isOldCode)
                                //    {
                                //        template = email_folder + @"clubs_revamp_trigger_tc.html";
                                //    }
                                //    else
                                //    {
                                //        template = email_folder + @"clubs_revamp_trigger_v2_tc.html";
                                //    }
                                //    name = dec_lastname + " " + dec_firstname;
                                //}




                                //message = System.IO.File.ReadAllText(template);
                                //message = message.Replace("{{code}}", RevampCode.Code);
                                //message = message.Replace("{{code_end_date1}}", code_end_date1);
                                //message = message.Replace("{{code_end_date2}}", code_end_date2);


                                //string encodedmessage = HttpContext.Server.UrlEncode(message);

                                //string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                                //EmailHelper email = new EmailHelper();
                                //email.SendEmail(postString);
                                //SendLog email_log = new SendLog
                                //{
                                //    Send_Type = "E",
                                //    Message = message,
                                //    Receiver = dec_email,
                                //    RecordDateTime = DateTime.Now,
                                //    Send_By = 9999,
                                //    Message_Status = "1"
                                //};
                                //int log_id = _log_services.AddSendEmailLog(email_log);



                                //if (update_clubs_info == 1)
                                //{
                                    GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                                    {
                                        Name = "user",
                                        DataId = sa_info.sua_id,
                                        Last_datetime = DateTime.Now,
                                        Is_Sub = false
                                    };

                                    int gcdm_log = _gcdm_services.AddGCDMRecord(gcdm_datalog);
                                //}
                                //successful linkup
                                vm.message = "linkup success";
                                return Redirect(domain_name + "/" + _web_alias + "/member_zone");

                            }
                            else
                            {
                                vm.message = "linkup already";
                                return Redirect(domain_name + "/" + _web_alias + "/member_zone");

                            }
                        }
                        else
                        {
                            //token not valid
                            vm.message = "linkup token invalid";
                            return Redirect(domain_name + "/" + _web_alias + "/linkup_fail_" + clubs_token);
                           // return Redirect(domain_name + "/wingo/login_fail?message=linkup_fail_" + clubs_token);
                        }

                    }
                    else
                    {
                        // return login fail page
                        vm.message = "sa login failure";
                        return Redirect(domain_name + "/" + _web_alias + "/get_code_fail");
                        //return Redirect(domain_name + "/wingo/login_fail?message=get_code_fail");
                    }

                }
                else
                {
                    //page forbidden
                    vm.message = "page forbidden";
                    return View();
                    //return Redirect(domain_name + "/wingo/login_fail?message=page_forbidden");
                }

            }
            else
            {
                //page forbidden
                vm.message = "page forbidden";
                return View();
            }

        }



        public ActionResult LocalSALinkUp()
        {
            //var referrerUrl = Request.UrlReferrer;
            //ViewBag.Referrer = referrerUrl.ToString();
            ViewBag.Error = "Access pages is forbidden";
            SSOViewMOdel_test vm = new SSOViewMOdel_test();
            var referrerUrl = "test";

            // Check if referrer URL is not null
            if (referrerUrl != null)
            {
                if (referrerUrl.ToString().Contains(samsung_account_domain) || 1 == 1)
                {
                    string code = Request.QueryString["code"];
                    string state = Request.QueryString["state"];
                    string clubs_token = "";

                    if (!String.IsNullOrEmpty(state))
                    {
                        clubs_token = state;
                    }

                    SamsungAccInfo samsung_profile = new SamsungAccInfo();

                    if (!String.IsNullOrEmpty(code))
                    {
                        //Get access token;
                        AccessToken access_token = GetAccessToken(code, "LocalSALinkUp");


                        if (access_token == null)
                        {
                            // return login fail page
                            vm.message = "sa login failure";
                            return Redirect("http://localhost:3000/" + _web_alias + "/login_fail?message=get_access_code_fail");
                        }

                        samsung_profile = GetSamsungUserProfile(access_token.access_token, access_token.userId);

                        if (samsung_profile == null)
                        {
                            // return login fail page
                            vm.message = "sa login failure";
                            return Redirect("http://localhost:3000/" + _web_alias + "/login_fail?message=get_profile_fail");
                        }

                        string bday = samsung_profile.birthdate != null ? samsung_profile.birthdate.Substring(0, 4) + "-" + samsung_profile.birthdate.Substring(4, 2) + "-01" : "";

                        //link up account


                        User check_SA_account = _member_services.GetUserBySamsungCode(samsung_profile.sub);

                        if (check_SA_account != null)
                        {
                            vm.message = "sa account linked already";
                            return Redirect(domain_name + "/" + _web_alias + "/is_linked");
                        }


                        User user_not_linked_sa = _member_services.GetUserByAccessToken(clubs_token);
                        if (user_not_linked_sa != null)
                        {
                            if (String.IsNullOrEmpty(user_not_linked_sa.samsung_code))
                            {
                                int update_samsung_code = _member_services.UpdateSamsungAccountCode(samsung_profile.sub, user_not_linked_sa.sua_id);

                                User sa_info = new User();
                                sa_info.sua_id = user_not_linked_sa.sua_id;
                                sa_info.first_name = _data_encryption_util.Encrypt(samsung_profile.given_name, strKeyEnc);
                                sa_info.last_name = _data_encryption_util.Encrypt(samsung_profile.family_name, strKeyEnc);
                                sa_info.email = _data_encryption_util.Encrypt(samsung_profile.email, strKeyEnc);
                                sa_info.date_of_birth = _data_encryption_util.Encrypt(bday, strKeyEnc);
                                sa_info.is_editable = 1;
                                sa_info.clubs_email = user_not_linked_sa.email;
                                sa_info.clubs_phone = user_not_linked_sa.phoneNumber;
                                sa_info.member_type = 2;
                                sa_info.sa_access_token = access_token.access_token;
                                //sa_info.campaign_code = !String.IsNullOrEmpty(campaign_code) ? "CRM_" + campaign_code : null;
                                int update_clubs_info = _member_services.UpdatedClubsMemberInfo(sa_info);

                                //check any sent code
                                Clubs_Revamp_Code RevampCode = new Clubs_Revamp_Code();
                                RevampCode = _coupon_code_services.GetClubsRevampCodeBySuaId(sa_info.sua_id);
                                if (RevampCode == null)
                                {
                                    RevampCode = _coupon_code_services.GetClubsRevampCode();
                                    bool update_revamp_code = _coupon_code_services.UpdateClubsRevampCode(RevampCode.id, sa_info.sua_id);
                                }

                                //send welcome email
                                String dec_email = _data_encryption_util.Decrypt(sa_info.email, strKeyEnc);
                                String dec_firstname = _data_encryption_util.Decrypt(sa_info.first_name, strKeyEnc);
                                String dec_lastname = _data_encryption_util.Decrypt(sa_info.last_name, strKeyEnc);

                                String url = gems_url;
                                String from_name = "Samsung HK";
                                String from_mail = "noreply@hk.mkt.samsung.com";
                                String to_mail = _data_encryption_util.Decrypt(sa_info.email, strKeyEnc);
                                String to_name = _data_encryption_util.Decrypt(sa_info.first_name, strKeyEnc);
                                String subject = "";
                                string template = "";
                                String message = "";
                                String final_url = url;
                                string name = "";


                                if (user_not_linked_sa.default_language == "eng")
                                {
                                    subject = HttpContext.Server.UrlEncode(dec_firstname + ", you have successfully linked your ClubS and Samsung Account");
                                    template = email_folder + @"clubs_revamp_trigger_en.html";
                                    name = dec_firstname + " " + dec_lastname;
                                }
                                else
                                {
                                    subject = HttpContext.Server.UrlEncode(dec_firstname + "，您已成功連結ClubS 與三星帳戶");
                                    template = email_folder + @"clubs_revamp_trigger_tc.html";
                                    name = dec_lastname + " " + dec_firstname;
                                }


                                message = System.IO.File.ReadAllText(template);
                                message = message.Replace("{{code}}", RevampCode.Code);


                                string encodedmessage = HttpContext.Server.UrlEncode(message);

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


                                if (update_clubs_info == 1)
                                {
                                    GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                                    {
                                        Name = "user",
                                        DataId = sa_info.sua_id,
                                        Last_datetime = DateTime.Now,
                                        Is_Sub = false
                                    };
                                }

                                //successful linkup
                                vm.message = "linkup success";
                                return Redirect("http://localhost:3000/" + _web_alias + "/member_zone");
                            }
                            else
                            {
                                vm.message = "linkup already";
                                return Redirect("http://localhost:3000/" + _web_alias + "/member_zone");

                            }
                        }
                        else
                        {
                            //token not valid
                            vm.message = "linkup token invalid";
                            return Redirect("http://localhost:3000/" + _web_alias + "/login_fail?message=linkup_fail_" + clubs_token);
                        }

                    }
                    else
                    {
                        // return login fail page
                        vm.message = "sa login failure";
                        return Redirect("http://localhost:3000/" + _web_alias + "/login_fail?message=get_code_fail");
                    }

                }
                else
                {
                    //page forbidden
                    vm.message = "page forbidden";
                    return View();
                }

            }
            else
            {
                //page forbidden
                vm.message = "page forbidden";
                return View();
            }

        }


        public ActionResult ProductRegistration()
        {
            string hello = strKeyEnc;
            ViewBag.key = hello;
            return View();
        }


        public void ProductRegistrationForSES(string sua_id)
        {
            List<OfferRedemption_customer> lst_customer = _ses_promotion_services.GetCustomerBySuaIdWithinTwoMonths(sua_id);
            foreach(OfferRedemption_customer customer in lst_customer)
            {
                List<OfferRedemption_customer_imei> lst_imei = _ses_promotion_services.GetCustomerImeiByCustomerId(customer.id);

                foreach(OfferRedemption_customer_imei imei in lst_imei)
                {
                    if(imei.is_pointgain == 0)
                    {
                        ProductRegistration reg_product = _product_services.GetDuplicatedProductByImei(imei.imei);

                        string url = domain_name + @"/Media/" + customer.image1;
                        string fileName = Path.GetFileName(url);
                        string localPath = upload_file_path + @"\NewImg\Clubs\" + fileName; // Desired local path

                        using (HttpClient httpClient = new HttpClient())
                        {
                            try
                            {
                                var task = httpClient.GetAsync(url);
                                task.Wait(); // Blocking call

                                var response = task.Result;
                                response.EnsureSuccessStatusCode();

                                using (var fileStream = new FileStream(localPath, FileMode.Create, FileAccess.Write, FileShare.None))
                                {
                                    var copyTask = response.Content.CopyToAsync(fileStream);
                                    copyTask.Wait(); // Blocking call
                                }

                                Console.WriteLine("File downloaded successfully!");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error: " + ex.Message);
                            }
                        }


                        if(!String.IsNullOrEmpty(customer.image2))
                        {
                            url = domain_name + @"/Media/" + customer.image2;
                            fileName = Path.GetFileName(url);
                            localPath = upload_file_path + @"\NewImg\Clubs\" + fileName; // Desired local path

                            using (HttpClient httpClient = new HttpClient())
                            {
                                try
                                {
                                    var task = httpClient.GetAsync(url);
                                    task.Wait(); // Blocking call

                                    var response = task.Result;
                                    response.EnsureSuccessStatusCode();

                                    using (var fileStream = new FileStream(localPath, FileMode.Create, FileAccess.Write, FileShare.None))
                                    {
                                        var copyTask = response.Content.CopyToAsync(fileStream);
                                        copyTask.Wait(); // Blocking call
                                    }

                                    Console.WriteLine("File downloaded successfully!");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine("Error: " + ex.Message);
                                }
                            }
                        }

                        if (reg_product == null)
                        {
                            ProductRegistration new_product = new ProductRegistration()
                            {
                                model_code = imei.deviceModel,
                                product_id = !String.IsNullOrEmpty(imei.product_id) ? Convert.ToInt32(imei.product_id) : 9999,
                                purchase_date = customer.purchaseDate.HasValue ? customer.purchaseDate.Value : customer.createdDateTime,
                                serial_number = imei.imei,
                                invoice_number = customer.invoiceNo,
                                purchase_price = Convert.ToDecimal(customer.price),
                                invoice_image = !String.IsNullOrEmpty(customer.image1) ? @"\NewImg\Clubs\" + fileName : null,
                                invoice_image2 = !String.IsNullOrEmpty(customer.image2) ? @"\NewImg\Clubs\" + fileName : null,
                                channel_id = 7,
                                model_name = imei.modelName,
                                record_datetime = DateTime.Now,
                                point_gain = 0,
                                quantity = 1,
                                sua_id = sua_id,
                                approve_warranty = false,
                                status = 0
                            };

                           int result = _product_services.ProductRegister(new_product);

                           if(result > 0)
                            {
                                _ses_promotion_services.OfferRedemptionImeiUpdate(imei.id);
                            }
                        }
                    }
                }
            }
        }
        public ActionResult IndexMockUp()
        {
            //var referrerUrl = Request.UrlReferrer;
            //ViewBag.Referrer = referrerUrl.ToString();
            //ViewBag.Error = "Access pages is forbidden";
            SSOViewMOdel_test vm = new SSOViewMOdel_test();
            var referrerUrl = "test";

            // Check if referrer URL is not null
            if (referrerUrl != null)
            {
                if (referrerUrl.ToString().Contains(samsung_account_domain))
                {
                    string code = Request.QueryString["code"];
                    string state = Request.QueryString["state"];
                    string clubs_token = "";
                    string redirect_url = "";
                    string[] arr_state = null;

                    if (!String.IsNullOrEmpty(state))
                    {
                        arr_state = state.Split('|');
                        if (arr_state.Length >= 2)
                        {
                            clubs_token = state.Split('|')[0];
                            redirect_url = state.Split('|')[1];
                        }
                        else
                        {
                            clubs_token = state;
                        }
                    }


                    SamsungAccInfo samsung_profile = new SamsungAccInfo();

                    if (!String.IsNullOrEmpty(code))
                    {
                        //Get access token;
                        AccessToken access_token = GetAccessToken(code, "IndexMockUp");


                        if (access_token == null)
                        {
                            // return login fail page
                            vm.message = "sa login failure";
                            return Redirect("http://localhost:3000/" + _web_alias + "/login_fail");
                        }

                        samsung_profile = GetSamsungUserProfile(access_token.access_token, access_token.userId);

                        if (samsung_profile == null)
                        {
                            // return login fail page
                            vm.message = "sa login failure";
                            return Redirect("http://localhost:3000/" + _web_alias + "/login_fail");
                        }



                        vm.message = "sa login success";
                        vm.hashed_guid = samsung_profile.sub;
                        vm.family_name = samsung_profile.family_name;
                        vm.given_name = samsung_profile.given_name;
                        vm.birthdate = samsung_profile.birthdate;
                        vm.preferred_username = samsung_profile.preferred_username;
                        vm.email = samsung_profile.email;
                        vm.email_verified = samsung_profile.email_verified;
                        vm.access_token = access_token.access_token;
                        return View(vm);


                    }
                    else
                    {
                        // return login fail page
                        vm.message = "sa login failure";
                        return Redirect("http://localhost:3000/" + _web_alias + "/login_fail");
                    }

                }
                else
                {
                    //page forbidden
                    vm.message = "page forbidden";
                    return Redirect("http://localhost:3000/" + _web_alias + "/login_fail");
                }

            }
            else
            {
                //page forbidden
                vm.message = "page forbidden";
                return Redirect("http://localhost:3000/" + _web_alias + "/login_fail");
            }

        }

        public AccessToken GetAccessToken(string code,string redirect_url)
        {
            AccessToken access_token = new AccessToken();
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Prepare the form data
                    var dict = new Dictionary<string, string>
                                {
                                    { "grant_type", "authorization_code" },
                                    { "code", code },
                                    { "client_id", samsung_developer_client_id }, // Replace with actual client_id
                                    { "client_secret", samsung_developer_client_secret }, // Replace with actual client_secret
                                    //{ "redirect_uri", domain_name + "/ClubsAPI/SSORedirect/" + redirect_url} // Replace with actual redirect_uri
                                    { "redirect_uri", "https://hkclubs.local.opentide.com.cn/ClubsAPI/SSORedirect/IndexGetCode" } // Replace with actual redirect_uri
                                };

                    var req = new HttpRequestMessage(HttpMethod.Post, samsung_account_api + "/auth/oauth2/v2/token")
                    {
                        Content = new FormUrlEncodedContent(dict)
                    };

                    // Send the request synchronously
                    HttpResponseMessage response = client.SendAsync(req).Result;

                    // Check if the response is successful
                    if (response.IsSuccessStatusCode)
                    {
                        // Read the content as a string
                        string jsonResponse = response.Content.ReadAsStringAsync().Result;
                        access_token = JsonConvert.DeserializeObject<AccessToken>(jsonResponse);
                        return access_token;

                    }
                    else
                    {
                        // Handle the error response
                        Console.WriteLine($"Error: {response.StatusCode}");
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;

            }
        }

        public SamsungAccInfo GetSamsungUserProfile(string token, string user_id)
        {
            SamsungAccInfo acc_info = new SamsungAccInfo();
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    client.DefaultRequestHeaders.Add("User-Agent", "Postman-Token");
                    client.DefaultRequestHeaders.Add("Accept", "application/json");
                    client.DefaultRequestHeaders.Add("Connection", "keep-alive");
                    client.DefaultRequestHeaders.Add("x-osp-userId", user_id);
                    client.DefaultRequestHeaders.Add("x-osp-appId", samsung_developer_client_id);

                    string req = samsung_account_api + "/v2/profile/user/userinfo";


                    var response = client.GetAsync(req).Result; // Synchronous call

                    if (response.IsSuccessStatusCode)
                    {
                        string responseData = response.Content.ReadAsStringAsync().Result; // Synchronous read
                        SamsungAccInfo samsung_info = JsonConvert.DeserializeObject<SamsungAccInfo>(responseData);
                        return samsung_info;
                    }
                    else
                    {
                        Console.WriteLine($"Error: {response.StatusCode}");
                        return null;
                    }

                }
            }
            catch (Exception ex)
            {
                return null;

            }


        }
    }
}