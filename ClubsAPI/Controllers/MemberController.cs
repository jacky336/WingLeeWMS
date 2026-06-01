using ClubsAPI.Models;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Utilities;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Web.Http;

namespace ClubsAPI.Controllers
{
    public class MemberController : BaseController
    {
        //private PasswordUtil _password_util = new PasswordUtil();
        //private DataEncryptionUtil _enc_util = new DataEncryptionUtil();
        //private MemberSevices _member_services = new MemberSevices();
        //private ProductSevices _product_services = new ProductSevices();
        //private RedeemSevices _redeem_services = new RedeemSevices();
        private PointLogSevices _pointlog_services = new PointLogSevices();
        //private StringUtil _string_util = new StringUtil();
        //private string strKeyEnc = ConfigurationManager.AppSettings["enc_key"].ToString();

        // GET: Login
        //[loginAuthorize]
        [HttpPost]
        [ActionName("GetMemberProfile")]
        public ResultMsg GetMemberProfile([FromBody] MemberZoneRequest req)
        {
            ResultMsg result = new ResultMsg();
            
            try
            {
                User user = _member_services.LoginAuthenication(req.access_token, req.sign);
                if(user == null)
                {
                    result.StatusCode = 301;
                    result.Message = "Invalid token";
                    return result;
                }
                MemberModel member_profile = new MemberModel();
                member_profile.sua_id = user.sua_id;
                member_profile.first_name = _enc_util.Decrypt(user.first_name, strKeyEnc);
                member_profile.last_name = _enc_util.Decrypt(user.last_name, strKeyEnc);
                member_profile.email  = _enc_util.Decrypt(user.email, strKeyEnc);
                //member_profile.bday_month = _enc_util.Decrypt(user.date_of_birth, strKeyEnc);

                DateTime bd_month;
                if(DateTime.TryParse(_enc_util.Decrypt(user.date_of_birth, strKeyEnc), out bd_month))
                {
                    string[] monthNames = {
                        "一月", "二月", "三月", "四月",
                        "五月", "六月", "七月", "八月",
                        "九月", "十月", "十一月", "十二月"
                    };
                    member_profile.bday_month_hk_en = new DateTime(1, bd_month.Month, 1).ToString("MMMM", CultureInfo.InvariantCulture);
                    member_profile.bday_month_hk = monthNames[bd_month.Month - 1];
                }   
               

                member_profile.phone = _enc_util.Decrypt(user.phoneNumber, strKeyEnc);

                //List<PointHistory> lst_point_log = _pointlog_services.GetPointLogBySuaId(sua_id);
                //List<PointHistory> pointHistory = _pointlog_services.GetPointBalances(lst_point_log);
                //int point_sum = pointHistory.Sum(p => p.point);
                ClubsPointCycle point_cycle = _point_log_services.GetValidPointCycle(user.sua_id);
                List<PointHistory> total_point_log = _point_log_services.GetPointLogBySuaId(user.sua_id);

                List<PointHistory> new_point_balance = new List<PointHistory>();
                List<PointHistory> old_point_log = new List<PointHistory>();

                if (point_cycle != null)
                {
                    new_point_balance = _point_log_services.GetPointWallet(total_point_log, point_cycle.start_date, point_cycle.end_date, point_cycle.id);
                }

                
                old_point_log = _point_log_services.GetOldPointWallet(total_point_log);

                member_profile.pont_balance = new_point_balance.Sum(p => p.point) + old_point_log.Sum(p => p.point);

                member_profile.my_favour = user.my_favour;
                member_profile.is_editable = user.is_editable;

                if(member_profile.pont_balance > 30000 && point_cycle != null)
                {
                    member_profile.reward_limit = (30000 - Math.Abs(_pointlog_services.GetRewardConverted(total_point_log, point_cycle.start_date, point_cycle.end_date, point_cycle.id).Sum(p => p.point))) / 100;

                    if(member_profile.reward_limit > 300)
                    {
                        member_profile.reward_limit = 300;
                    }
                }
                else
                {
                    member_profile.reward_limit = 300;
                }



                //string lang = _member_services.GetUserProfile(sua_id).default_language;
                if (user.default_language == "tc")
                {
                    member_profile.lang = "hk";
                } 
                else if (user.default_language == "eng")
                {
                    member_profile.lang = "hk_en";
                }

                if(!String.IsNullOrEmpty(member_profile.phone))
                {
                    string china_code = member_profile.phone.Substring(0, 2);
                    string hk_code = member_profile.phone.Substring(0, 3);
                    string mc_code = member_profile.phone.Substring(0, 3);

                    if(hk_code == "852")
                    {
                        member_profile.country_code = hk_code;
                        member_profile.mobile = member_profile.phone.Substring(3);
                    }
                    else if(mc_code == "853")
                    {
                        member_profile.country_code = hk_code;
                        member_profile.mobile = member_profile.phone.Substring(3);
                    }
                    else if(china_code == "86")
                    {
                        member_profile.country_code = china_code;
                        member_profile.mobile = member_profile.phone.Substring(2);
                    }
                    else
                    {
                        member_profile.country_code = "";
                        member_profile.mobile = member_profile.phone;
                    }

                }

                member_profile.reward_point = 0;
                member_profile.member_type = user.member_type;
               
                if(user.popup_count >= 3)
                {
                    member_profile.popup_type = 0;
                }
                else
                {
                    if (user.member_type == 2 && user.is_editable == 1)
                    {
                        member_profile.popup_type = 1;
                    }

                    if (user.member_type == 3 && user.is_editable == 1)
                    {
                        member_profile.popup_type = 2;
                    }
                }

                //if (!String.IsNullOrEmpty(user.clubs_email) && !String.IsNullOrEmpty(user.samsung_code))
                //{
                //    member_profile.member_type = 2;
                //}
                //else
                //{
                //    if (!String.IsNullOrEmpty(user.samsung_code))
                //    {
                //        member_profile.member_type = 3;
                //    }
                //    else
                //    {
                //        member_profile.member_type = 1;
                //    }
                //}


                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = member_profile;
                return result;
            }
            catch(Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to get record";
                return result;
            }
        }

        [HttpPost]
        [ActionName("UpdatePopupCount")]
        public ResultMsg UpdatePopupCount([FromBody] EditMemberModel model)
        {
            ResultMsg result = new ResultMsg();
            try
            {
                User user = _member_services.LoginAuthenication(model.access_token, model.sign);
                if (user == null)
                {
                    result.StatusCode = 301;
                    result.Message = "Invalid token";
                    return result;
                }

                _member_services.EditMemberProfile(user.sua_id, "", "", "", true);

                result.StatusCode = 200;
                result.Message = "Success";

                return result;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to update record";
                return result;
            }
        }


        //[loginAuthorize]
        [HttpPost]
        [ActionName("EditMemberProfile")]
        public ResultMsg EditMemberProfile([FromBody] EditMemberModel model)
        {
            ResultMsg result = new ResultMsg();
            string phone = "";
            string lang = "";
            string my_favour = "";

            try
            {
                User user = _member_services.LoginAuthenication(model.access_token, model.sign);
                if (user == null)
                {
                    result.StatusCode = 301;
                    result.Message = "Invalid token";
                    return result;
                }

                //User user = _member_services.GetUserBySuaId(sua_id);
                int is_editable = user.is_editable;
                
                if(user.member_type == 1)
                {
                    model.phone = null;
                }
                  

                if (!String.IsNullOrEmpty(model.phone) && is_editable == 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Fail to update record";
                    return result;
                }


                if (!String.IsNullOrEmpty(model.phone) || !String.IsNullOrEmpty(model.lang) || !String.IsNullOrEmpty(model.my_favour))
                {

                    if(!String.IsNullOrEmpty(model.phone))
                    {
                        phone = model.phone == null ? "" : _enc_util.Encrypt(model.phone, strKeyEnc);
                        List<User> check_user_phone = _member_services.CheckDuplicatePhoneNumber(phone, user.sua_id);

                        if(check_user_phone.Count > 0)
                        {
                            result.StatusCode = 308;
                            result.Message = "duplicate phone number";
                            return result;
                        }
                    }
                    
                    if (model.lang == null)
                    {
                        lang = "";
                    } 
                    else if (model.lang == "hk")
                    {
                        lang = "tc";
                    }
                    else if (model.lang == "hk_en")
                    {
                        lang = "eng";
                    }

                    my_favour = model.my_favour == null ? "" : model.my_favour;

                    _member_services.EditMemberProfile(user.sua_id, phone, lang, my_favour,false);


                    GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                    {
                        Name = "user",
                        DataId = user.sua_id,
                        Last_datetime = DateTime.Now,
                        Is_Sub = false
                    };

                    result.StatusCode = 200;
                    result.Message = "Success";
                }
                
                return result;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to update record";
                return result;
            }
        }


        //[loginAuthorize]
        [HttpPost]
        [ActionName("GetRegisteredProduct")]
        public ResultMsg GetRegisteredProduct([FromBody] MemberZoneRequest req)
        {
            ResultMsg result = new ResultMsg();

            try
            {
                User user = _member_services.LoginAuthenication(req.access_token, req.sign);
                if (user == null)
                {
                    result.StatusCode = 301;
                    result.Message = "Invalid token";
                    return result;
                }
                List<ProductRegistration> lst_records = _product_servies.GetProductRegistrationsBySuaId(user.sua_id);
                List<ProductRegistrationModel> lst_product_reg = new List<ProductRegistrationModel>();

                foreach(ProductRegistration item in lst_records)
                {
                    RegistrationApproveRecord approve_product = _product_servies.GetApprovedProductById(item.id);


                    ProductRegistrationModel product = new ProductRegistrationModel()
                    {
                        product_name = item.model_name,
                        registration_date = item.record_datetime,
                        invoice_no = item.invoice_number,
                        purchase_date = item.purchase_date.ToString("yyyy-MM-dd"),
                        serial_no = item.serial_number,
                        status = item.status,
                        point_earn = "+" + item.point_gain.ToString("N0"),
                        price = item.purchase_price
                    };

                    product.reject_reason_tc = approve_product == null ? "" : approve_product.remark;
                    product.reject_reason_en = approve_product == null ? "" : approve_product.remark;

                    RejectReason reject_reason = new RejectReason();
                    if (approve_product != null)
                    {
                        if (approve_product.reject_id.HasValue)
                        {
                            reject_reason = _reject_reason_services.GetRejectReasonById(approve_product.reject_id.Value);
                            product.reject_reason_tc = reject_reason.reason_tc;
                            product.reject_reason_en = reject_reason.reason_en;
                        }
                    }

                    lst_product_reg.Add(product);
                }

                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = lst_product_reg;
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to get record";
                return result;
            }
        }


        //[loginAuthorize]
        [HttpPost]
        [ActionName("GetRedeemHistory")]
        public ResultMsg GetRedeemHistory([FromBody] MemberZoneRequest req)
        {
            ResultMsg result = new ResultMsg();

            try
            {
                User user = _member_services.LoginAuthenication(req.access_token, req.sign);
                if (user == null)
                {
                    result.StatusCode = 301;
                    result.Message = "Invalid token";
                    return result;
                }

                List<RedeemRecord> lst_redeem_records = _redeem_services.GetRedeemRecordsBySuaId(user.sua_id);
                List<RedeemItem> lst_redeemItem = _redeem_services.GetRedeemItem();

                List<RedeemRecordModel> lst_records = new List<RedeemRecordModel>();

                foreach (RedeemRecord item in lst_redeem_records)
                {
                    RedeemItem redeemItem = lst_redeemItem.Where(x => x.id == item.redeem_item_id).FirstOrDefault();

                    RedeemRecordModel redeem_record = new RedeemRecordModel();
                    redeem_record.quantity = item.quantity;
                    redeem_record.point_used = item.point_used.ToString("N0");
                    redeem_record.redeem_date = item.redeem_datetime != null ? item.redeem_datetime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";

                    if (item.status == 2)
                    {
                        redeem_record.status = 1;
                    }
                    else
                    {
                        redeem_record.status = item.status;
                    }
                    redeem_record.gift_name_hk = redeemItem != null ? redeemItem.title_tc : "";
                    redeem_record.gift_name_hk_en = redeemItem != null ? redeemItem.title_eng : "";


                    lst_records.Add(redeem_record);
                }

                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = lst_records;
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to get record";
                return result;
            }
        }


        [HttpPost]
        [ActionName("GetCouponCode")]
        public ResultMsg GetCouponCode([FromBody] MemberZoneRequest req)
        {
            ResultMsg result = new ResultMsg();

            try
            {
                User user = _member_services.LoginAuthenication(req.access_token, req.sign);
                if (user == null)
                {
                    result.StatusCode = 301;
                    result.Message = "Invalid token";
                    return result;
                }

                List<php_ecoupon_code> lst_redeem_records = _redeem_services.GetCouponBySuaId(user.sua_id);

                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = lst_redeem_records;
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to get record";
                return result;
            }
        }


        //[loginAuthorize]
        [HttpPost]
        [ActionName("GetPointHistory")]
        public ResultMsg GetPointHistory([FromBody] MemberZoneRequest req)
        {
            ResultMsg result = new ResultMsg();

            try
            {
                User user = _member_services.LoginAuthenication(req.access_token, req.sign);
                if (user == null)
                {
                    result.StatusCode = 301;
                    result.Message = "Invalid token";
                    return result;
                }

                List<PointHistory> lst_point_log = _point_log_services.GetPointLogBySuaId(user.sua_id).OrderByDescending(p => p.record_datetime).ToList();
        
                List<PointLogModel> lst_records = new List<PointLogModel>();

                PointHistoryModel pointHistoryModel = new PointHistoryModel();

                foreach (PointHistory item in lst_point_log)
                {

                    PointLogModel point_log = new PointLogModel();

                    //if(item.point > 0)
                    //{
                    //    point_log.point = "+" + item.point.ToString("N0");
                    //}
                    //else if (item.point < 0)
                    //{
                    //    point_log.point = item.point.ToString("N0");
                    //}
                    //else
                    //{
                    //    point_log.point = "0";
                    //}
                    point_log.intPoint = item.point;
                    point_log.point_date = item.record_datetime.ToString("yyyy-MM-dd HH:mm:ss");

                    if(item.related_table == "ProductRegistration" || item.related_table == "gain_product_reg")
                    {
                        point_log.point_type = 1;
                    }
                    else if (item.related_table == "bday" || item.related_table == "gain_bday")
                    {
                        point_log.point_type = 2;
                    }
                    else if (item.related_table == "redeem_record" || item.related_table == "redeem_coupon_point" || item.related_table == "redeem_coupon_old_point")
                    {
                        point_log.point_type = 3;
                    }
                    else if (item.related_table == "redeem_reward_point" || item.related_table == "redeem_reward_old_point")
                    {
                        point_log.point_type = 4;
                    }
                    else if (item.related_table == "event" || item.related_table == "gain_event")
                    {
                        point_log.point_type = 5;
                    }
                    else if (item.related_table == "adjustment" || item.related_table == "gain_adjustment")
                    {
                        point_log.point_type = 6;
                        point_log.remarks = item.remarks;
                    }
                    else if (item.related_table == "expire")
                    {
                        point_log.point_type = 7;
                    }
                    else
                    {
                        point_log.point_type = 8;
                    }

                    point_log.group_id = item.id;

                    if (item.point < 0 && item.related_table != "expire")
                    {
                        point_log.group_id = item.record_id == null ? item.id : item.record_id.Value;
                    }

                    lst_records.Add(point_log);
                }

                lst_records = lst_records.GroupBy(p => p.group_id)
                                            .Select(g => new PointLogModel
                                            {
                                                group_id = g.Key,
                                                point_date = g.FirstOrDefault().point_date, // Get the first point_date from the group
                                                intPoint = g.Sum(p => p.intPoint), // Get the first point from the group
                                                point_type = g.FirstOrDefault().point_type // Get the first point_type from the group
                                            })
                                            .ToList();


                List<PointLogModel> lst_group_records = new List<PointLogModel>();

                foreach (PointLogModel item in lst_records)
                {
                    PointLogModel point_log = new PointLogModel();
                    point_log.group_id = item.group_id;
                    point_log.point_date = item.point_date;
                    point_log.point_type = item.point_type;
                    point_log.intPoint = item.intPoint;
                    if (item.intPoint > 0)
                    {
                        point_log.point = "+" + item.intPoint.ToString("N0");
                    }
                    else if (item.intPoint < 0)
                    {
                        point_log.point = item.intPoint.ToString("N0");
                    }
                    else
                    {
                        point_log.point = "0";
                    }
                    lst_group_records.Add(point_log);
                }

                pointHistoryModel.point_history = lst_group_records;


                ClubsPointCycle point_cycle = _point_log_services.GetValidPointCycle(user.sua_id);
                List<PointHistory> total_point_log = _point_log_services.GetPointLogBySuaId(user.sua_id);
                int new_point_balance = 0;
                if (point_cycle != null)
                {
                    NewPointWallet new_point_wallet = new NewPointWallet();

                    new_point_balance = _point_log_services.GetPointWallet(total_point_log, point_cycle.start_date, point_cycle.end_date,point_cycle.id).Sum(p => p.point);
                    new_point_wallet.point_cycle_start = point_cycle.start_date.ToString("yyyy-MM-dd");
                    new_point_wallet.point_cycle_end = point_cycle.end_date.ToString("yyyy-MM-dd");
                    new_point_wallet.point_use_ceiling = 70000;
                    new_point_wallet.reward_convert_ceiling = 30000;
                    new_point_wallet.point_used = Math.Abs(_pointlog_services.GetPointUsed(total_point_log, point_cycle.start_date,point_cycle.end_date, point_cycle.id).Sum(p => p.point));
                    new_point_wallet.reward_converted = Math.Abs(_pointlog_services.GetRewardConverted(total_point_log, point_cycle.start_date, point_cycle.end_date, point_cycle.id).Sum(p => p.point));
                    new_point_wallet.balance = new_point_balance;
                    pointHistoryModel.new_point_wallet = new_point_wallet;

                   
                }

                List<PointHistory> old_point_log = new List<PointHistory>();
                old_point_log = _point_log_services.GetOldPointWallet(total_point_log);

                List<OldPointBalanceModel> old_point_expire = new List<OldPointBalanceModel>();

                foreach(PointHistory point_log in old_point_log)
                {
                    OldPointBalanceModel point_expire = new OldPointBalanceModel();
                    point_expire.point = point_log.point.ToString("N0");

                    DateTime dateAfterTwoYears = point_log.record_datetime.AddYears(2);
                    DateTime comparisonDate = new DateTime(2026, 3, 31,23,59,59);

                    if(dateAfterTwoYears > comparisonDate)
                    {
                        point_expire.expiry_date = "2026-03-31";                       
                    }
                    else
                    {
                        point_expire.expiry_date = dateAfterTwoYears.ToString("yyyy-MM-dd");
                    }
                    old_point_expire.Add(point_expire);
                }

                OldPointWallet old_point_wallet = new OldPointWallet();
                old_point_wallet.point_expire = old_point_expire;
                old_point_wallet.balance = old_point_log.Sum(p => p.point);

                pointHistoryModel.total_balance = new_point_balance + old_point_log.Sum(p => p.point);
                pointHistoryModel.old_point_wallet = old_point_wallet;


                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = pointHistoryModel;
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to get record";
                return result;
            }
        }


        [HttpGet]
        [ActionName("GetRewardsPoint")]
        public string GetRewardsPoint()
        {

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "AAIoc3N0NjMyN2RlZl9zeXMyMDI1MDgwNTAwMDFfYXpoLXFjeXNsZWN2bKY7blkvr-4aKnS2vUPsqKIbL-LWiqbnL48_rllZ30lz9NNU01QpgcDIMlShRtnfr8xM-h3RBHZ7xrDq1wadfxu15yuNbGhdbTJTw7a679E1");
                    client.DefaultRequestHeaders.Add("User-Agent", "Postman-Token");
                    client.DefaultRequestHeaders.Add("Accept", "application/json");
                    client.DefaultRequestHeaders.Add("Connection", "keep-alive");
                    client.DefaultRequestHeaders.Add("x-smrs-cc2", "HK");
                    client.DefaultRequestHeaders.Add("x-smrs-pid", "S_CLUBS_HK");
                    client.DefaultRequestHeaders.Add("user-id", "5tYfInZHY5XO0G4etPtxE15n6V_8exUrPY2g86QMQLQ");

                    string req = "https://api-qas-rewards.gcdmloyalty.com/crm/eims/sap/bc/ZRWD1103";


                    var response = client.GetAsync(req).Result; // Synchronous call

                    if (response.IsSuccessStatusCode)
                    {
                        string responseData = response.Content.ReadAsStringAsync().Result; // Synchronous read
                        //SamsungAccInfo samsung_info = JsonConvert.DeserializeObject<SamsungAccInfo>(responseData);
                        return responseData;
                    }
                    else
                    {
                        //Console.WriteLine($"Error: {response.StatusCode}");
                        return response.Content.ReadAsStringAsync().Result;
                    }

                }

            }
            catch (Exception ex)
            {
                return ex.ToString();
            }

        }

    }
}