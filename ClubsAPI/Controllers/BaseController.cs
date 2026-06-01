using ClubsAPI.Common;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Services;
using ClubsCRM.Services.services;
using ClubsCRM.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace ClubsAPI.Controllers
{
    public class BaseController : ApiController
    {
        // GET: Base
        //public string sua_id { get; set; }

        public RedeemSevices _redeem_services = new RedeemSevices();
        public MemberSevices _member_services = new MemberSevices();
        public RejectReasonSevices _reject_reason_services = new RejectReasonSevices();
        public PointLogSevices _point_log_services = new PointLogSevices();
        public HomeLandingSevices _landing_services = new HomeLandingSevices();
        public crmWorkshopSevices _workshop_services = new crmWorkshopSevices();
        public LogSevices _log_services = new LogSevices();
        public locationSevices _location_services = new locationSevices();
        public ChannelServices _channel_servies = new ChannelServices();
        public ProductSevices _product_servies = new ProductSevices();
        public OTPValidationSevices _otp_servies = new OTPValidationSevices();
        public OptionServices _option_data_services = new OptionServices();
        public TrainerServices _trainer_services = new TrainerServices();
        public CouponCodeServices _coupon_code_services = new CouponCodeServices();
        public GCDMSevices _gcdm_services = new GCDMSevices();
        public DigitalFormServices _digital_form_services = new DigitalFormServices();


        public PasswordUtil _password_util = new PasswordUtil();
        public DataEncryptionUtil _enc_util = new DataEncryptionUtil();
        public StringUtil _string_util = new StringUtil();
        public LocationUtil _location_util = new LocationUtil();
        public QRCodeUtil _qrcode_util = new QRCodeUtil();
        public FileUtil _file_util = new FileUtil();
        public ProductUtil _product_util = new ProductUtil();

        //public string strKeyEnc = GetPIIKey();
        public string strKeyEnc = ConfigurationManager.AppSettings["enc_key"].ToString();
        public string gems_url = ConfigurationManager.AppSettings["gems_url"].ToString();
        public string email_folder = ConfigurationManager.AppSettings["email_template"].ToString();
        public string edm_folder = ConfigurationManager.AppSettings["API_SAVEFOLDER_MEDIA"].ToString();
        public string from_name = HttpContext.Current.Server.UrlEncode(System.Configuration.ConfigurationManager.AppSettings["mail_fromname"].ToString());
        public string from_mail = HttpContext.Current.Server.UrlEncode(System.Configuration.ConfigurationManager.AppSettings["mail_from"].ToString());
        public string qr_code_path = HttpContext.Current.Server.UrlEncode(System.Configuration.ConfigurationManager.AppSettings["qr_code_path"].ToString());
        public string _token = HttpContext.Current.Server.UrlEncode(System.Configuration.ConfigurationManager.AppSettings["api_token"].ToString());
        public string domian_name = ConfigurationManager.AppSettings["domain_name"].ToString();
        public string upload_file_path = ConfigurationManager.AppSettings["API_SAVEFOLDER"].ToString();
        //public string mcs_api = ConfigurationManager.AppSettings["mcs_api"].ToString();
        //public string check_imei_api = ConfigurationManager.AppSettings["check_imei_api"].ToString();


        public string upload_image_api = "/offer_reg_api/api/Base/UploadImgWithFileName";
        public string _web_alias = "membership";
        public string _gcrm_token = ConfigurationManager.AppSettings["gcrm_token"].ToString();
        public string _gcrm_api = ConfigurationManager.AppSettings["gcrm_api"].ToString();
        public string _gcrm_pid = ConfigurationManager.AppSettings["gcrm_pid"].ToString();
        public string _gcrm_country_code = ConfigurationManager.AppSettings["gcrm_country_code"].ToString();
        public string _gcrm_policy_id = ConfigurationManager.AppSettings["gcrm_policy_id"].ToString();


        public static string GetPIIKey()
        {
            //if (System.Web.HttpContext.Current.Session["PII_key"] == null)
            //{
                string file_path = ConfigurationManager.AppSettings["API_SAVEFOLDER"].ToString();
                string jsonString = System.IO.File.ReadAllText(file_path + "enc_key.json");
                EncKey key_list = JsonConvert.DeserializeObject<EncKey>(jsonString);
                KeyVersion version = key_list.versions.Where(v => v.state == "active").FirstOrDefault();
                //System.Web.HttpContext.Current.Session["PII_key"] = KeyDecoding(version.key);
                return KeyDecoding(version.key);
            //}
            //else
            //{
            //    return System.Web.HttpContext.Current.Session["PII_key"].ToString();
            //}

        }


        public static string KeyDecoding(string PII_Key)
        {
            try
            {
                var base64EncodedBytes = System.Convert.FromBase64String(PII_Key);
                string[] key = System.Text.Encoding.UTF8.GetString(base64EncodedBytes).Split('-');
                return key[2];
            }
            catch(Exception ex)
            {
                return "clubs2013";
            }
        }

    }
}