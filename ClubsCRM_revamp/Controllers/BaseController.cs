using ClubsAPI.Common;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Services.services;
using ClubsCRM.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebApplication.Common;
using Newtonsoft.Json;

namespace WebApplication.Controllers
{
    public class BaseController : Controller
    {


        public ProductSevices _product_services = new ProductSevices();
        public DeliveryAddressSevices _delivery_address_services = new DeliveryAddressSevices();
        public WarehouseLocationSevices _warehouse_location_services = new WarehouseLocationSevices();

        public systemUser _system_user => HttpContext.Session["User"] as systemUser;
        public GCDMSevices _gcdm_services = new GCDMSevices();
        public systemUserSevices _system_user_services = new systemUserSevices();
        public ChannelServices _channel_services = new ChannelServices();
        public systemMenuSevices _system_menu_services = new systemMenuSevices();
        public crmWorkshopSevices _crmworkshop_services  = new crmWorkshopSevices();
        public ClubsCodeServices _clubscode_services = new ClubsCodeServices();
        public PointLogSevices _point_services = new PointLogSevices();
        public locationSevices _location_services = new locationSevices();
        public OptionServices _option_services = new OptionServices();
        public SESPromotionSevices _sespromotion_services = new SESPromotionSevices();
        public DigitalFormServices _digital_form_services = new DigitalFormServices();
        public RedeemSevices _redeem_services = new RedeemSevices();
        public MemberSevices _member_services = new MemberSevices();
        public LogSevices _log_services = new LogSevices();
        public RejectReasonSevices _reject_reason_services = new RejectReasonSevices();
        public HTTPRequest _http_request = new HTTPRequest();
        public Whatsapp _whatsapp = new Whatsapp();
        public string email_folder = ConfigurationManager.AppSettings["email_template"].ToString();
        public string domian_name = ConfigurationManager.AppSettings["domain_name"].ToString();
        public LocationUtil _location_util = new LocationUtil();

        public string enc_key = GetPIIKey();
        //public string enc_key = ConfigurationManager.AppSettings["enc_key"].ToString();

        public string upload_file_path = ConfigurationManager.AppSettings["API_SAVEFOLDER_MEDIA"].ToString();
        public string upload_file_local = ConfigurationManager.AppSettings["API_SAVEFOLDER"].ToString();
        public DataEncryptionUtil Enc = new DataEncryptionUtil();
        public PasswordUtil _password_util = new PasswordUtil();
        public StringUtil _string_util = new StringUtil();
        public FileUtil _file_util = new FileUtil();
        public CRMWorkshopHelper _crmworkshop_helper = new CRMWorkshopHelper();
        public FilesHelper _files_helper = new FilesHelper();
        public ProductUtil _product_util = new ProductUtil();
        public ActionResult Init()
        {
            return View();
        }


        public static string GetPIIKey()
        {
            if (System.Web.HttpContext.Current.Session["PII_key"] != null)
            {
                return System.Web.HttpContext.Current.Session["PII_key"].ToString();
            }
            else
            {
                string file_path = ConfigurationManager.AppSettings["API_SAVEFOLDER"].ToString();
                string jsonString = System.IO.File.ReadAllText(file_path + "key/enc_key.json");
                EncKey key_list = JsonConvert.DeserializeObject<EncKey>(jsonString);
                KeyVersion version = key_list.versions.Where(v => v.state == "active").FirstOrDefault();
                System.Web.HttpContext.Current.Session["PII_key"] = KeyDecoding(version.key);
                return KeyDecoding(version.key);
            }

        }


        public static string KeyDecoding(string PII_Key)
        {
            try
            {
                var base64EncodedBytes = System.Convert.FromBase64String(PII_Key);
                string[] key = System.Text.Encoding.UTF8.GetString(base64EncodedBytes).Split('-');
                return key[2];
            }
            catch (Exception ex)
            {
                return "clubs2013";
            }
        }


        [HttpGet]
        [loginAuthorize(Disable = true)]
        public ActionResult GetPdf(string fileName)
        {
            string strStoragePage = ConfigurationManager.AppSettings["API_SAVEFOLDER"].ToString();


            if (!String.IsNullOrEmpty(fileName))
            {
                fileName = fileName.Replace("/Media/", string.Empty);

                string path = strStoragePage + fileName;

                if (System.IO.File.Exists(path))
                {
                    byte[] fileBytes = System.IO.File.ReadAllBytes(path);
                    string fileContentType = "application/" + Path.GetExtension(path).Substring(1);
                    return File(fileBytes, fileContentType, Path.GetFileName(path));
                }
                else
                {
                    return HttpNotFound("File not found.");
                }
            }

            return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access denied.");
        }
    }
}