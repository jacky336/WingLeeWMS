using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Api;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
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
    public class DigitalFormController : BaseController
    {

        HTTPRequest http_request = new HTTPRequest();

        [HttpGet]
        [ActionName("GetDigitalFormQuestion")]
        public ResultMsg GetDigitalFormQuestion(string CampaignCode)
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            try
            {


                DigitalFormCampaign campaign = _digital_form_services.GetDigitalFormCampaignByCampaignCode(CampaignCode);

                if (campaign == null)
                {
                    result.StatusCode = 501;
                    result.Message = "campaign not exist";
                    return result;
                }

                List<DigitalFormCampaignQuestion> lst_question = _digital_form_services.GetDigitalFormCampaignQuestionByCampaignId(campaign.id);


                if (campaign.close_date.HasValue)
                {
                    if (campaign.close_date < DateTime.Now)
                    {
                        result.Message = "campaign closed";
                        result.StatusCode = 502;
                        return result;
                    }
                }

                if (lst_question == null)
                {
                    result.StatusCode = 201;
                    result.Message = "no question";
                    return result;
                }

                if(campaign.display_imei == 0)
                {
                    campaign.imei_mandatory = 0;
                }

                if(campaign.display_imei == 0)
                {
                    campaign.file_mandatory = 0;
                }

                if (campaign.display_interest == 0)
                {
                    campaign.interest_mandatory = 0;
                }

                if (campaign.display_telecom == 0)
                {
                    campaign.telecom_mandatory = 0;
                }


                DigitalFormCampaignView campaign_model = new DigitalFormCampaignView() {
                    id = campaign.id,
                    display_firstname = campaign.display_firstname,
                    firstname_mandatory = campaign.firstname_mandatory,
                    display_lastname = campaign.display_lastname,
                    lastname_mandatory = campaign.lastname_mandatory,
                    display_email = campaign.display_email,
                    email_mandatory = campaign.email_mandatory,
                    display_phone = campaign.display_phone,
                    phone_mandatory = campaign.phone_mandatory,
                    campaign_code = campaign.campaign_code,
                    campaign_name_tc = campaign.campaign_name_tc,
                    campaign_name_en = campaign.campaign_name_en,
                    kv_desktop_en = campaign.kv_desktop_en,
                    kv_desktop_tc = campaign.kv_desktop_tc,
                    kv_mobile_tc = campaign.kv_mobile_tc,
                    kv_mobile_en = campaign.kv_mobile_en,
                    file_label_en = campaign.file_label_en,
                    file_label_tc = campaign.file_label_tc,
                    html_tc = campaign.html_tc,
                    html_en = campaign.html_en,
                    url_referral = campaign.url_referral,
                    non_referral_redirect_tc = String.IsNullOrEmpty(campaign.non_referral_redirect_tc) ? "https://hkclubs.samsung.com/membership?lang=hk" : campaign.non_referral_redirect_tc,
                    non_referral_redirect_en = String.IsNullOrEmpty(campaign.non_referral_redirect_en) ? "https://hkclubs.samsung.com/membership?lang=hk_en" : campaign.non_referral_redirect_en,
                    consent_tc = campaign.consent_tc,
                    consent_en = campaign.consent_en,
                    display_consent = campaign.display_consent,
                    newsletter_tc = campaign.newsletter_tc,
                    newsletter_en = campaign.newsletter_en,
                    display_newsletter = campaign.display_newsletter == 0 ? (short)0 : (short)1,
                    thankyou_tc = campaign.thankyou_tc,
                    thankyou_en = campaign.thankyou_en,
                    close_date = campaign.close_date,
                    check_type = campaign.check_type,
                    display_imei = campaign.display_imei,
                    check_imei = campaign.check_imei,
                    imei_mandatory = campaign.imei_mandatory,
                    display_file = campaign.display_file,
                    file_mandatory = campaign.file_mandatory,
                    display_interest = campaign.display_interest,
                    interest_mandatory = campaign.interest_mandatory,
                    display_telecom = campaign.display_telecom,
                    telecom_mandatory = campaign.telecom_mandatory,
                    display_join_clubs = campaign.display_join_clubs,
                    display_cta = campaign.display_cta,
                    cta_label_tc = campaign.cta_label_tc,
                    cta_label_en = campaign.cta_label_en,
                    cta_url_tc = campaign.cta_url_tc,
                    cta_url_en = campaign.cta_url_en
                };

                List<DigitalFormQuestion> lst_question_model = new List<DigitalFormQuestion>();

                foreach (DigitalFormCampaignQuestion item in lst_question)
                {
                    DigitalFormQuestion question = new DigitalFormQuestion()
                    {
                        id = "q" + item.id,
                        input_type = item.input_type,
                        label_tc = item.label_tc,
                        label_en = item.label_en,
                        mandatory = item.mandatory,
                        start_date = item.start_date,
                        end_date = item.end_date,
                        max_option = item.max_option,
                        maxlength = item.maxlength,
                        error_msg_tc = item.error_msg_tc,
                        error_msg_en = item.error_msg_en
                    };

                    if (!String.IsNullOrEmpty(item.option_tc) && !String.IsNullOrEmpty(item.option_tc))
                    {
                        string[] arr_option_tc = item.option_tc.Split(',');
                        string[] arr_option_en = item.option_en.Split(',');

                        List<DigitalFormQuestionOption> lst_option = new List<DigitalFormQuestionOption>();

                        for (int iCounter = 0; iCounter < arr_option_en.Length; iCounter++)
                        {
                            DigitalFormQuestionOption option = new DigitalFormQuestionOption()
                            {
                                text_tc = arr_option_tc[iCounter],
                                text_en = arr_option_en[iCounter],
                                value = arr_option_en[iCounter]
                            };

                            lst_option.Add(option);
                        }

                        question.lst_option = lst_option;
                    }

                    lst_question_model.Add(question);
                }

                campaign_model.lst_question = lst_question_model;

                result.StatusCode = 200;
                result.Message = "success";
                result.Data = campaign_model;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }


        //[HttpGet]
        //[ActionName("CheckDuplicationSubmit")]
        //public ResultMsg CheckDuplicationSubmit(string CampaignCode, string email = "",string phone = "")
        //{
        //    ResultMsg result = new ResultMsg();
        //    try
        //    {


        //        DigitalFormCampaign campaign = _digital_form_services.GetDigitalFormCampaignByCampaignCode(CampaignCode);

        //        List<DigitalFormCustomer> lst_customer = new List<DigitalFormCustomer>();

        //        if (campaign.check_type == 1)
        //        {                    
        //            lst_customer = _digital_form_services.GetDigitalFormCustomerByPhoneOrEmail(campaign.id, _enc_util.Encrypt(email,strKeyEnc), "");

        //            if(lst_customer.Count > 0)
        //            {
        //                result.StatusCode = 701;
        //                result.Message = "duplicated email";
        //                return result;
        //            }
        //        }

        //        if (campaign.check_type == 2)
        //        {
        //            List<DigitalFormCustomer> lst_customer_email = new List<DigitalFormCustomer>();
        //            List<DigitalFormCustomer> lst_customer_phone = new List<DigitalFormCustomer>();

        //            lst_customer_email = _digital_form_services.GetDigitalFormCustomerByPhoneOrEmail(campaign.id, _enc_util.Encrypt(email, strKeyEnc), "");
        //            lst_customer_phone = _digital_form_services.GetDigitalFormCustomerByPhoneOrEmail(campaign.id, "", _enc_util.Encrypt(phone, strKeyEnc));

        //            if (lst_customer_email.Count > 0 && lst_customer_phone.Count > 0)
        //            {
        //                result.StatusCode = 703;
        //                result.Message = "duplicated email and phone no";
        //                return result;
        //            }

        //            if (lst_customer_email.Count > 0 )
        //            {
        //                result.StatusCode = 701;
        //                result.Message = "duplicated email";
        //                return result;
        //            }


        //            if (lst_customer_phone.Count > 0)
        //            {
        //                result.StatusCode = 702;
        //                result.Message = "duplicated email";
        //                return result;
        //            }
        //        }


        //        if (campaign.check_type == 3)
        //        {
        //            lst_customer = _digital_form_services.GetDigitalFormCustomerByPhoneAndEmail(campaign.id, _enc_util.Encrypt(email, strKeyEnc), _enc_util.Encrypt(phone, strKeyEnc));

        //            if (lst_customer.Count > 0)
        //            {
        //                result.StatusCode = 703;
        //                result.Message = "duplicated email and phone no";
        //                return result;
        //            }
        //        }


        //        result.StatusCode = 200;
        //        result.Message = "success";

        //    }
        //    catch (Exception ex)
        //    {
        //        result.StatusCode = 500;
        //        result.Message = ex.ToString();
        //    }
        //    return result;
        //}

        public ResultMsg CheckDuplicationSubmit(string CampaignCode, string email = "", string phone = "")
        {
            ResultMsg result = new ResultMsg();
            try
            {


                DigitalFormCampaign campaign = _digital_form_services.GetDigitalFormCampaignByCampaignCode(CampaignCode);

                List<DigitalFormCustomer> lst_customer = new List<DigitalFormCustomer>();

                if (campaign.check_type == 1)
                {
                    lst_customer = _digital_form_services.GetDigitalFormCustomerByPhoneOrEmail(campaign.id, _enc_util.Encrypt(email, strKeyEnc), "");

                    if (lst_customer.Count > 0)
                    {
                        result.StatusCode = 701;
                        result.Message = "duplicated email";
                        return result;
                    }
                }

                if (campaign.check_type == 4)
                {
                    lst_customer = _digital_form_services.GetDigitalFormCustomerByPhoneOrEmail(campaign.id, "", _enc_util.Encrypt(phone, strKeyEnc));

                    if (lst_customer.Count > 0)
                    {
                        result.StatusCode = 704;
                        result.Message = "duplicated phone";
                        return result;
                    }
                }

                if (campaign.check_type == 2)
                {
                    List<DigitalFormCustomer> lst_customer_email = new List<DigitalFormCustomer>();
                    List<DigitalFormCustomer> lst_customer_phone = new List<DigitalFormCustomer>();

                    lst_customer_email = _digital_form_services.GetDigitalFormCustomerByPhoneOrEmail(campaign.id, _enc_util.Encrypt(email, strKeyEnc), "");
                    lst_customer_phone = _digital_form_services.GetDigitalFormCustomerByPhoneOrEmail(campaign.id, "", _enc_util.Encrypt(phone, strKeyEnc));

                    if (lst_customer_email.Count > 0 && lst_customer_phone.Count > 0)
                    {
                        result.StatusCode = 703;
                        result.Message = "duplicated email and phone no";
                        return result;
                    }

                    if (lst_customer_email.Count > 0)
                    {
                        result.StatusCode = 701;
                        result.Message = "duplicated email";
                        return result;
                    }


                    if (lst_customer_phone.Count > 0)
                    {
                        result.StatusCode = 702;
                        result.Message = "duplicated email";
                        return result;
                    }
                }


                if (campaign.check_type == 3)
                {
                    lst_customer = _digital_form_services.GetDigitalFormCustomerByPhoneAndEmail(campaign.id, _enc_util.Encrypt(email, strKeyEnc), _enc_util.Encrypt(phone, strKeyEnc));

                    if (lst_customer.Count > 0)
                    {
                        result.StatusCode = 703;
                        result.Message = "duplicated email and phone no";
                        return result;
                    }
                }


                result.StatusCode = 200;
                result.Message = "success";

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }




        //[HttpGet]
        //[ActionName("CheckImei")]
        //public ResultMsg CheckImei(string CampaignCode,string imei)
        //{
        //    ResultMsg result = new ResultMsg();
        //    result.StatusCode = 500;
        //    result.Message = "fail to get record";

        //    try
        //    {


        //        DigitalFormCampaign campaign = _digital_form_services.GetDigitalFormCampaignByCampaignCode(CampaignCode);

        //        //get model code by imei
        //        string checkimei_url = "https://hkclubs.samsung.com/ClubsAPI/api/Product/CheckProductImei?serial_number=" + imei;
        //        string check_imei_json = http_request.GetResponse(checkimei_url);
        //        ResultMsg obj_imei = JsonConvert.DeserializeObject<ResultMsg>(check_imei_json);


        //        if (obj_imei.StatusCode != 200)
        //        {
        //            result.StatusCode = 401;
        //            result.Message = "Invalid imei";
        //            return result;
        //        }


        //        if(campaign.check_imei == 1)
        //        {
        //            List<DigitalFormCustomer> lst_customer = _digital_form_services.GetDigitalFormCustomerByImeiAndCampaign(campaign.id, imei);

        //            if(lst_customer.Count > 0)
        //            {
        //                result.StatusCode = 402;
        //                result.Message = "duplicate imei submission";
        //                return result;
        //            }
        //        }


        //        if (campaign.check_imei == 2)
        //        {
        //            check_imei_result purchase_info = JsonConvert.DeserializeObject<check_imei_result>(obj_imei.Data.ToString());
        //            List<DigitalFormDeviceModel> lst_device_model = _digital_form_services.GetDeviceModeByCampaignId(campaign.id, purchase_info.result[0].ModelCD);

        //            if (lst_device_model.Count == 0)
        //            {
        //                result.StatusCode = 403;
        //                result.Message = "invalid device model";
        //                return result;
        //            }
        //        }



        //        result.StatusCode = 200;
        //        result.Message = "success";

        //    }
        //    catch (Exception ex)
        //    {
        //        result.StatusCode = 500;
        //        result.Message = ex.ToString();
        //    }
        //    return result;
        //}


        public ResultMsg CheckImei(string CampaignCode, string imei)
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            try
            {


                DigitalFormCampaign campaign = _digital_form_services.GetDigitalFormCampaignByCampaignCode(CampaignCode);


                if(campaign.display_imei == 0 || campaign.imei_mandatory == 0)
                {
                    result.StatusCode = 200;
                    result.Message = "success";
                    return result;
                }

                //get model code by imei
                string checkimei_url = "https://hkclubs.samsung.com/ClubsAPI/api/Product/CheckProductImei?serial_number=" + imei;
                string check_imei_json = http_request.GetResponse(checkimei_url);
                ResultMsg obj_imei = JsonConvert.DeserializeObject<ResultMsg>(check_imei_json);


                if (obj_imei.StatusCode != 200)
                {
                    result.StatusCode = 401;
                    result.Message = "Invalid imei";
                    return result;
                }

                List<DigitalFormCustomer> lst_customer = new List<DigitalFormCustomer>();

                if (campaign.check_imei == 1 || campaign.check_imei == 2)
                {
                    lst_customer = _digital_form_services.GetDigitalFormCustomerByImeiAndCampaign(campaign.id, imei);

                    if (lst_customer.Count > 0)
                    {
                        result.StatusCode = 402;
                        result.Message = "duplicate imei submission";
                        return result;
                    }
                }


                if (campaign.check_imei == 2)
                {
                    check_imei_result purchase_info = JsonConvert.DeserializeObject<check_imei_result>(obj_imei.Data.ToString());
                    List<DigitalFormDeviceModel> lst_device_model = _digital_form_services.GetDeviceModeByCampaignId(campaign.id, purchase_info.result[0].ModelCD);

                    if (lst_device_model.Count == 0)
                    {
                        result.StatusCode = 403;
                        result.Message = "invalid device model";
                        return result;
                    }
                }



                result.StatusCode = 200;
                result.Message = "success";

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }





        //[loginAuthorize]
        [HttpPost]
        [ActionName("SubmitForm")]
        public ResultMsg SubmitForm()
        {
            ResultMsg result = new ResultMsg();


            try
            {


                if (HttpContext.Current.Request.Form["campaign_code"] == null)
                {
                    result.Message = "campaign does not exist";
                    result.StatusCode = 501;
                    return result;
                }

                DigitalFormCampaign campaign = _digital_form_services.GetDigitalFormCampaignByCampaignCode(HttpContext.Current.Request.Form["campaign_code"]);

                if (campaign == null)
                {
                    result.Message = "campaign does not exist";
                    result.StatusCode = 501;
                    return result;
                }

                if (campaign.close_date.HasValue)
                {
                    if (campaign.close_date < DateTime.Now)
                    {
                        result.Message = "campaign closed";
                        result.StatusCode = 502;
                        return result;
                    }
                }



                if(HttpContext.Current.Request.Form["first_name"] == null && campaign.firstname_mandatory == 1)
                {

                    result.Message = "please fill first name";
                    result.StatusCode = 504;
                    return result;
                }

                if (HttpContext.Current.Request.Form["last_name"] == null && campaign.lastname_mandatory == 1)
                {

                    result.Message = "please fill last name";
                    result.StatusCode = 504;
                    return result;
                }

                if (HttpContext.Current.Request.Form["email"] == null && campaign.email_mandatory == 1)
                {

                    result.Message = "please fill email";
                    result.StatusCode = 504;
                    return result;
                }

                if (HttpContext.Current.Request.Form["phone"] == null && campaign.phone_mandatory == 1)
                {

                    result.Message = "please fill phone";
                    result.StatusCode = 504;
                    return result;
                }


                // Retrieve the string parameter
                string first_name = HttpContext.Current.Request.Form["first_name"];

                string last_name = HttpContext.Current.Request.Form["last_name"];

                string email = HttpContext.Current.Request.Form["email"];

                string phone = HttpContext.Current.Request.Form["phone"];

                string campaign_code = HttpContext.Current.Request.Form["campaign_code"];

                string serial_no = HttpContext.Current.Request.Form["is_clubs"];

                string enc_email = HttpContext.Current.Request.Form["email"] != null ?_enc_util.Encrypt(email, strKeyEnc) : "";

                string enc_phone = HttpContext.Current.Request.Form["phone"] != null ?_enc_util.Encrypt(phone, strKeyEnc) : "";




                ResultMsg check_imei = CheckImei(HttpContext.Current.Request.Form["campaign_code"], HttpContext.Current.Request.Form["imei"]);

                if (check_imei.StatusCode != 200)
                {
                    return check_imei;
                }


                ResultMsg check_duplicate_submit = CheckDuplicationSubmit(HttpContext.Current.Request.Form["campaign_code"], email, phone);

                if (check_duplicate_submit.StatusCode != 200)
                {
                    return check_duplicate_submit;
                }



                if (HttpContext.Current.Request.Form["join_clubs"] == "Y")
                {

                    User user_email = _member_services.GetAllTypeUserByEmail(enc_email);

                    User user_phone = _member_services.GetUserByPhone(enc_phone);

                    if (user_email != null)
                    {

                        result.Message = "register clubs already";
                        result.StatusCode = 601;
                        return result;
                    }

                    if (user_phone != null)
                    {

                        result.Message = "duplicated phone number";
                        result.StatusCode = 602;
                        return result;
                    }
                }


                DigitalFormCustomer customer = new DigitalFormCustomer();

                if (campaign.display_file == 1)
                {

                    HttpPostedFile postedFile = HttpContext.Current.Request.Files["images"];
                    var strNewName = "";

                    if (postedFile != null)
                    {
                        if (postedFile.ContentLength > 0)
                        {
                            strNewName = _string_util.rename(DateTime.Now.ToString()).Substring(0, 10);
                            var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
                            string[] f = postedFile.FileName.ToLower().Split('.');
                            strNewName = strToken + "." + f[f.Length - 1];

                            if (postedFile != null && postedFile.ContentLength > 0)
                            {
                                // Specify the directory where you want to save the file
                                string uploadDirectory = upload_file_path + @"\NewImg\Clubs\";

                                // Create a unique file name to avoid overwriting
                                string filePath = Path.Combine(uploadDirectory, strNewName);

                                // Save the file
                                postedFile.SaveAs(filePath);

                                // Optionally return a success message or perform additional actions
                                Console.WriteLine("File uploaded successfully to: " + filePath);
                            }

                            customer.images = @"\NewImg\Clubs\" + strNewName;
                        }
                    }
                }

                customer.first_name = HttpContext.Current.Request.Form["first_name"] != null ? _enc_util.Encrypt(first_name, strKeyEnc) : "";
                customer.last_name = HttpContext.Current.Request.Form["last_name"] != null ? _enc_util.Encrypt(last_name, strKeyEnc) : "";
                customer.email = enc_email;
                customer.phone = enc_phone;
                customer.campaign_id = campaign.id;
                customer.lang = HttpContext.Current.Request.Form["lang"] != null ? HttpContext.Current.Request.Form["lang"] : "tc";
                customer.record_datetime = DateTime.Now;

                if (HttpContext.Current.Request.Form["imei"] != null)
                {
                    customer.imei = HttpContext.Current.Request.Form["imei"];
                }

                if (HttpContext.Current.Request.Form["interest_product"] != null)
                {
                    customer.interest_product = HttpContext.Current.Request.Form["interest_product"];
                }


                if (HttpContext.Current.Request.Form["telecom"] != null)
                {
                    customer.telecom = HttpContext.Current.Request.Form["telecom"];
                }

                if (HttpContext.Current.Request.Form["newsletter"] != null)
                {
                    customer.newsletter = Convert.ToInt16(HttpContext.Current.Request.Form["newsletter"]);
                }

                int customer_id = _digital_form_services.InserDigitalFormCustomer(customer);

                GCDM_DataLog gcdm_datalog_form = new GCDM_DataLog
                {
                    Name = "digital_form",
                    DataId = customer_id.ToString(),
                    Last_datetime = DateTime.Now,
                    Is_Sub = false
                };

                _gcdm_services.AddGCDMRecord(gcdm_datalog_form);

                if (customer_id > 0)
                {
                    string answer = HttpContext.Current.Request.Form["answer"];

                    if (!String.IsNullOrEmpty(answer))
                    {
                        string[] arr_answer = answer.Split(';');

                        foreach (string item in arr_answer)
                        {
                            string[] pair_value = item.Split('=');

                            DigitalFormCustomerAnswer customer_answer = new DigitalFormCustomerAnswer()
                            {
                                question_id = Convert.ToInt32(pair_value[0].Replace("q", "")),
                                answer = pair_value[1],
                                customer_id = customer_id
                            };

                            bool add_answer = _digital_form_services.InserDigitalFormCustomerAnswer(customer_answer);
                        }
                    }

                    //string hello = _password_util.md5Pwd(_password_util.ComputeKeccak256Hash("1qaz@WSX"));

                    if (HttpContext.Current.Request.Form["join_clubs"] == "Y")
                    {
                        string dob = HttpContext.Current.Request.Form["dob"];

                        string bday = dob != null ? dob.Substring(0, 4) + "-" + dob.Substring(5, 2) + "-01" : "";
                        string strSUaID = _string_util.MD5String(DateTime.Now.ToString());
                        var strMemberCode = first_name + last_name + bday;

                        User _user = new User
                        {
                            sua_id = strSUaID,
                            first_name = _enc_util.Encrypt(first_name, strKeyEnc),
                            last_name = _enc_util.Encrypt(last_name, strKeyEnc),
                            email = enc_email,
                            phoneNumber = enc_phone,
                            password = _password_util.md5Pwd(_password_util.ComputeKeccak256Hash(phone)),
                            date_of_birth = _enc_util.Encrypt(bday, strKeyEnc),
                            member_code = _enc_util.Encrypt(strMemberCode, strKeyEnc),
                            status = 1,
                            record_datetime = DateTime.Now,
                            //objUser.last_login_time = DateTime.Now;
                            last_login_time = DateTime.Now,
                            gender = "M",
                            checkTerms = "Y",
                            newsLetter = customer.newsletter == 1 ? "Y" : "N",
                            email_code = "",
                            city = "HK",  //所属地区
                            password_timestamp = DateTime.Now,
                            is_editable = 1,
                            default_language = "tc",
                            member_type = 1,
                            popup_count = 0,
                            campaign_code = campaign.campaign_code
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



                        int add_member = _member_services.RegisterMember(_user, _user_profile);
                        if (add_member == 1)
                        {

                            bool update_custoerm = _digital_form_services.UpdateDigitalFormCustomer(customer_id, strSUaID);

                            GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                            {
                                Name = "user",
                                DataId = strSUaID,
                                Last_datetime = DateTime.Now,
                                Is_Sub = false
                            };
                            int gcdm_log = _gcdm_services.AddGCDMRecord(gcdm_datalog);
                        }
                    }

                }

                //send welcome email
                if (campaign_code == "f1h26")
                {
                    String url = gems_url;
                    String from_name = "Samsung HK";
                    String from_mail = "noreply@hk.mkt.samsung.com";
                    String to_mail = email;
                    String to_name = first_name;
                    String subject = "";
                    string template = "";
                    String message = "";
                    String final_url = url;


                    DateTime targetDate = new DateTime(2026, 2, 26, 1,59, 59);
                    DateTime currentDate = DateTime.Now;

                    if (currentDate > targetDate)
                    {
                        template = email_folder + @"miracle_trigger_submission_v3.html";
                    }
                    else
                    {
                        template = email_folder + @"miracle_trigger_submission_v2.html";
                    }

                    subject = "多謝您參與遊戲！Thanks for joining the game! ";


                    message = System.IO.File.ReadAllText(template);

                    string encodedmessage = HttpContext.Current.Server.UrlEncode(message);

                    string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                    EmailHelper email_helper = new EmailHelper();
                    email_helper.SendEmail(postString);
                    SendLog email_log = new SendLog
                    {
                        Send_Type = "E",
                        Message = message,
                        Receiver = customer.email,
                        RecordDateTime = DateTime.Now,
                        Send_By = 9999,
                        Message_Status = "1"
                    };
                    int log_id = _log_services.AddSendEmailLog(email_log);
                }



                result.Message = "Success";
                result.StatusCode = 200;

                short display_cta = 0;

                if(campaign.display_cta == 1)
                {
                    if(campaign.cta_type == 1)
                    {
                        display_cta = 1;
                    }
                    else if (campaign.cta_type == 2)
                    {
                        User user = _member_services.GetAllTypeUserByEmail(enc_email);
                        if(user == null)
                        {
                            display_cta = 1;
                        }
                        else if(user.member_type == 1)
                        {
                            display_cta = 1;
                        }
                    }
                }
                result.Data = new { display_cta = display_cta};
                return result;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.StatusCode = 500;
                return result;
            }
        }



        [HttpGet]
        [ActionName("ShowOptInConsentByEmail")]
        public ResultMsg ShowOptInConsentByEmail(string email,string CampaignCode)
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "";

            try
            {
                DigitalFormCampaign campaign = _digital_form_services.GetDigitalFormCampaignByCampaignCode(CampaignCode);
                if (campaign.display_newsletter == 2)
                {
                    User user = _member_services.GetAllTypeUserByEmail(_enc_util.Encrypt(email, strKeyEnc));
                    if (user == null)
                    {
                        result.StatusCode = 200;
                    }
                }
                else if(campaign.display_newsletter == 1)
                {
                    result.StatusCode = 200;
                }

                result.Message = "";

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }


        [HttpPost]
        [ActionName("CESubmitForm")]
        public ResultMsg CESubmitForm(CE_Handraise_2026 record)
        {
            ResultMsg result = new ResultMsg();


            try
            {

                if (ModelState.IsValid)
                {
                    string enc_email = _enc_util.Encrypt(record.email, strKeyEnc);

                    string enc_phone = _enc_util.Encrypt(record.phone, strKeyEnc);

                    string enc_first_name = _enc_util.Encrypt(record.first_name, strKeyEnc);

                    string enc_last_name = _enc_util.Encrypt(record.last_name, strKeyEnc);

                    CE_Handraise_2026 handraiser_2026 = new CE_Handraise_2026()
                    {
                        first_name = enc_first_name,
                        last_name = enc_last_name,
                        phone = enc_phone,
                        email = enc_email,
                        lang = record.lang,
                        newsletter = record.newsletter,
                        record_datetime = DateTime.Now,
                        q1 = record.q1,
                        q2 = record.q2
                    };


                    int customer_id = _digital_form_services.AddHandraiser(handraiser_2026);


                    result.Message = "Success";
                    result.StatusCode = 200;
                    return result;
                }
                else
                {

                    result.Message = "please fill all field";
                    result.StatusCode = 500;
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.StatusCode = 500;
                return result;
            }
        }


    }
}