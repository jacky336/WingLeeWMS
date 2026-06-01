using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Utilities;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Web.Http;

namespace ClubsAPI.Controllers
{
    public class RedeemOfferController : BaseController
    {
        [HttpGet]
        [ActionName("GetOfferList")]
        public ResultMsg GetOfferList()
        {
            ResultMsg result = new ResultMsg();

            try
            {
                List<RedeemItem> lst_redeem_item = _redeem_services.GetActiveRedeemItem();
                List<RedeemItemModel> lst_record = new List<RedeemItemModel>();

                foreach(RedeemItem item in lst_redeem_item)
                {


                    RedeemItemModel redeem_item = new RedeemItemModel() { 
                        id = item.id,
                        title_hk = item.title_tc,
                        title_hk_en = item.title_eng,
                        desc_hk = item.html_tc,
                        desc_hk_en = item.html_eng,
                        point_required = item.point_required,
                        start_date = item.start_date != null ? item.start_date.Value.ToString("yyyy-MM-dd") : "",
                        end_date = item.end_date != null ? item.end_date.Value.ToString("yyyy-MM-dd") : "",
                        image = item.img_1,
                        inhand_qty = item.inhand_qty,
                        redeem_type = _redeem_services.GetRedeemItemTypeById(item.redeem_item_type_id),
                        display_order = item.id

                    };

                    if(redeem_item.redeem_type == 7)
                    {
                        redeem_item.display_order = 9999;
                    }

                    lst_record.Add(redeem_item);
                }

                lst_record = lst_record.OrderByDescending(r => r.display_order).ToList();
                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = lst_record;
                return result;
            }
            catch(Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
                return result;
            }
        }

        [HttpGet]
        [ActionName("GetOfferDetail")]
        public ResultMsg GetOfferDetail(int redeem_id)
        {
            ResultMsg result = new ResultMsg();

            try
            {
                RedeemItem record = _redeem_services.GetRedeemItemById(redeem_id);
                RedeemItemModel redeem_item = new RedeemItemModel();

                if (record.status == 1 && record.start_date <= DateTime.Now && record.end_date >= DateTime.Now)
                {

                    redeem_item.id = record.id;
                    redeem_item.title_hk = record.title_tc;
                    redeem_item.title_hk_en = record.title_eng;
                    redeem_item.desc_hk = record.html_tc;
                    redeem_item.desc_hk_en = record.html_eng;
                    redeem_item.point_required = record.point_required;
                    redeem_item.start_date = record.start_date != null ? record.start_date.Value.ToString("yyyy-MM-dd") : "";
                    redeem_item.end_date = record.end_date != null ? record.end_date.Value.ToString("yyyy-MM-dd") : "";
                    redeem_item.image = record.img_1;
                    redeem_item.inhand_qty = record.inhand_qty;
                    redeem_item.redeem_type = _redeem_services.GetRedeemItemTypeById(record.redeem_item_type_id);
                }
                else
                {
                    result.StatusCode = 603;
                    result.Message = "redeem item not exist";
                    return result;
                }


                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = redeem_item;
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
        [ActionName("RedeemOffer")]
        public ResultMsg RedeemOffer([FromBody] RedeemOfferRequest redeem_request)
        {
            ResultMsg result = new ResultMsg();
            try
            {
                User user = _member_services.LoginAuthenication(redeem_request.access_token, redeem_request.sign);
                if (user == null)
                {
                    result.StatusCode = 301;
                    result.Message = "Invalid token";
                    return result;
                }


                ClubsPointCycle point_cycle = _point_log_services.GetValidPointCycle(user.sua_id);
                List<PointHistory> total_point_log = _point_log_services.GetPointLogBySuaId(user.sua_id);

                //point wallet
                List<PointHistory> old_point_wallet = new List<PointHistory>();
                old_point_wallet = _point_log_services.GetOldPointWallet(total_point_log);

                List<PointHistory> new_point_wallet = new List<PointHistory>();
                List<PointHistory> valid_new_point_wallet = new List<PointHistory>();
                List<PointHistory> redeem_by_product_point = new List<PointHistory>();

                if (point_cycle != null)
                {
                    //point wallet
                    new_point_wallet = _point_log_services.GetPointWallet(total_point_log, point_cycle.start_date, point_cycle.end_date, point_cycle.id);                    //valid point wallet
                    redeem_by_product_point = _point_log_services.GetPointUsed(total_point_log, point_cycle.start_date, point_cycle.end_date, point_cycle.id);
                    //valid_new_point_wallet = _point_log_services.GetValidPointWallet(total_point_log, point_cycle.start_date, point_cycle.end_date);
                }
                //List<PointHistory> bday_point_wallet = _point_log_services.GetBdayPointWallet(total_point_log, point_cycle.start_date, point_cycle.end_date);

                ////used point

                //List<PointHistory> valid_bday_point_wallet = _point_log_services.GetValidBdayPointWallet(total_point_log, point_cycle.start_date, point_cycle.end_date);

                //List<PointHistory> redeem_by_bday_point = _point_log_services.GetBdayPointUsed(total_point_log, point_cycle.start_date, point_cycle.end_date);
                //List<PointHistory> rewards_by_bday_point = _point_log_services.GetBdayPointUsed(total_point_log, point_cycle.start_date, point_cycle.end_date); 

                List<PointHistory> total_point_wallet = old_point_wallet.Concat(new_point_wallet).OrderBy(w => w.record_datetime).ToList();

                RedeemItem record = _redeem_services.GetRedeemItemById(redeem_request.redeem_item_id);
                int point_used = redeem_request.quantity * record.point_required;
                int sum_new_point_wallet = new_point_wallet.Sum(p => p.point);
                int sum_old_point_wallet = old_point_wallet.Sum(p => p.point);

                int sum_redeem_by_product_point = redeem_by_product_point.Sum(p => p.point);
                //int sum_redeem_by_bday_point = redeem_by_bday_point.Sum(p => p.point);
                //int sum_redeem_rewards_by_bday_point = rewards_by_bday_point.Sum(p => p.point);


                RedeemItemModel redeem_item = new RedeemItemModel();

                if (record.status == 0 || record.start_date > DateTime.Now || record.end_date < DateTime.Now)
                {
                    result.StatusCode = 603;
                    result.Message = "redeem item not exist";
                    return result;
                }

                if (record.inhand_qty < redeem_request.quantity)
                {
                    result.StatusCode = 602;
                    result.Message = "not enough stock for redeem item";
                    return result;
                }

                //UserProfile user_profile = _member_services.GetUserProfile(sua_id);
                //List<PointHistory> lst_point_log = _point_log_services.GetPointLogBySuaId(sua_id);
                //int total_point = _point_log_services.GetPointBalances(lst_point_log).Sum(p => p.point);
                //User user = _member_services.GetUserBySuaId(user.sua_id);


                if (sum_new_point_wallet + sum_old_point_wallet < point_used)
                {
                    result.StatusCode = 601;
                    result.Message = "Not enough point";
                    return result;
                }



                //if (valid_new_point_wallet.Sum(p => p.point) + sum_old_point_wallet <= point_used)
                //{
                //    result.StatusCode = 604;
                //    result.Message = "point redeem over limit";
                //    return result;
                //}


                //if (Math.Abs(redeem_by_bday_point.Sum(p => p.point)) + point_used > 200000)
                //{
                //    result.StatusCode = 605;
                //    result.Message = "Birthday point redeem over limit";
                //    return result;
                //}


                //find out consume which type of point gain
                int new_point_consume = 0;
                //int bday_point_consume = 0;
                //int product_point_consume = 0;
                int old_point_consume = 0;
                int point_consume_remain = point_used;
                //string product_point_log_desc = "";
                string new_point_log_desc = "";
                string old_point_log_desc = "";

                foreach (PointHistory point_wallet in total_point_wallet)
                {

                    point_consume_remain = point_wallet.point - point_consume_remain;

                    if (point_consume_remain < 0)
                    {
                        if (point_wallet.related_table == "gain_bday" || point_wallet.related_table == "gain_product_reg" || point_wallet.related_table == "gain_adjustment" || point_wallet.related_table == "gain_event")
                        {
                            new_point_consume = new_point_consume + point_wallet.point;
                            new_point_log_desc = new_point_log_desc + point_wallet.id + ":" + point_wallet.point + ",";

                        }
                        else
                        {
                            old_point_consume = old_point_consume + point_wallet.point;
                            old_point_log_desc = old_point_log_desc + point_wallet.id + ":" + point_wallet.point + ",";
                        }

                        point_consume_remain = Math.Abs(point_consume_remain); 
                    }
                    else
                    {
                        if (point_wallet.related_table == "gain_bday" || point_wallet.related_table == "gain_product_reg" || point_wallet.related_table == "gain_adjustment" || point_wallet.related_table == "gain_event")
                        {

                            new_point_consume = new_point_consume + point_wallet.point - point_consume_remain;
                            new_point_log_desc = new_point_log_desc + point_wallet.id + ":" + (point_wallet.point - point_consume_remain) + ",";

                        }
                        else
                        {
                            old_point_consume = old_point_consume + point_wallet.point - point_consume_remain;
                            old_point_log_desc = old_point_log_desc + point_wallet.id + ":" + (point_wallet.point - point_consume_remain) + ",";
                        }

                        break;
                    }

                }


                if (Math.Abs(redeem_by_product_point.Sum(p => p.point)) + new_point_consume > 70000)
                {
                    result.StatusCode = 604;
                    result.Message = "point redeem over limit";
                    return result;
                }

                //deduct user point
                //user_profile.redeem_point = user_profile.redeem_point - point_used;
                //bool update_profile_result = _member_services.UpdateUserProfile(user_profile);

                //if(update_profile_result)
                //{
                //add redeem record
                RedeemRecord redeem_record = new RedeemRecord();
                    redeem_record.location_id = 26;
                    redeem_record.redeem_item_id = redeem_request.redeem_item_id;
                    redeem_record.quantity = redeem_request.quantity;
                    redeem_record.status = 2;
                    redeem_record.remark = DateTime.Now.ToString("yyyy-MM-dd");
                    redeem_record.lastModifiedBy = 0;
                    redeem_record.lastModifiedTime = DateTime.Now;
                    redeem_record.point_used = (new_point_consume + old_point_consume) * -1;
                    redeem_record.sua_id = user.sua_id;
                    redeem_record.record_datetime = DateTime.Now;
                    redeem_record.approve_datetime = DateTime.Now;
                    redeem_record.redeem_datetime = DateTime.Now;

                    int redeem_id = _redeem_services.AddRedeemRecord(redeem_record);

                    if (redeem_id != -1)
                    {

                        GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                        {
                            Name = "redeem",
                            DataId = redeem_id.ToString(),
                            Last_datetime = DateTime.Now,
                            Is_Sub = false
                        };

                        int gcdm_log = _gcdm_services.AddGCDMRecord(gcdm_datalog);

                        bool update_stock_result = _redeem_services.UpdateOfferStock(redeem_request.redeem_item_id, redeem_request.quantity);
                        

                        //Add point History
                        List<PointHistory> add_point_history = new List<PointHistory>();

                        if (old_point_consume > 0)
                        {
                            PointHistory old_point_history = new PointHistory();
                            old_point_history.point = old_point_consume * -1;
                            old_point_history.description = old_point_log_desc.Remove(old_point_log_desc.Length - 1);
                            old_point_history.related_table = "redeem_coupon_old_point";
                            old_point_history.record_id = redeem_id;
                            old_point_history.record_datetime = DateTime.Now;
                            old_point_history.sua_id = user.sua_id;
                            old_point_history.point_cycle_id = 0;

                        add_point_history.Add(old_point_history);
                        }


                        if (new_point_consume > 0)
                        {
                            PointHistory new_point_history = new PointHistory();
                            new_point_history.point = new_point_consume * -1;
                            new_point_history.description = new_point_log_desc.Remove(new_point_log_desc.Length - 1);
                            new_point_history.related_table = "redeem_coupon_point";
                            new_point_history.record_id = redeem_id;
                            new_point_history.record_datetime = DateTime.Now;
                            new_point_history.sua_id = user.sua_id;
                            new_point_history.point_cycle_id = point_cycle.id;


                        add_point_history.Add(new_point_history);
                        }


                        List<int> point_result = _point_log_services.AddPointHistory(add_point_history);



                        if (point_result != null)
                        {
                            //Send Coupon Email
                            List<php_ecoupon_code> lst_coupon = _redeem_services.GetRedeemCoupon(record.coupon_code, redeem_request.quantity);
                            string template = email_folder + record.email_template.Replace("{lang}", user.default_language == "eng" ? "en" : "tc");
                            //string strSotagePage = HttpContext.Current.Server.MapPath("~/");
                            string dec_email = _enc_util.Decrypt(user.email, strKeyEnc);
                            String url = gems_url;
                            String from_name = "Samsung HK";
                            String from_mail = "noreply@hk.mkt.samsung.com";
                            String to_mail = dec_email;
                            String to_name = _enc_util.Decrypt(user.last_name, strKeyEnc);
                            String subject = user.default_language == "eng" ? record.subject_eng : record.subject_tc;
                            String message = "";
                            String final_url = url;
                            string name = _enc_util.Decrypt(user.first_name, strKeyEnc);



                        foreach (php_ecoupon_code coupon in lst_coupon)
                        {

                            bool assign_code = _redeem_services.AssignCouponCode(user.sua_id, redeem_id, coupon.id);
                            HttpContext context = HttpContext.Current;
                            string domaiName = context.Request.Url.Host;

                            message = File.ReadAllText(template);
                            message = message.Replace("{{name}}", name);
                            message = message.Replace("{{pname}}", name);
                            message = message.Replace("{{email}}", dec_email);
                            message = message.Replace("{{code}}", coupon.code);
                            message = message.Replace("{{coupon_serial}}", coupon.code_key);
                            message = message.Replace("{{good_before}}", coupon.code_end_time.ToString("yyyy-MM-dd"));
                            message = message.Replace("{{good_before_name}}", coupon.code_end_time.ToString("yyyy-MM-dd"));

                            string encodedmessage = HttpContext.Current.Server.UrlEncode(message);
                            string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                            EmailHelper email = new EmailHelper();
                            email.SendEmail(postString);
                            SendLog email_log = new SendLog
                            {
                                Send_Type = "E",
                                Message = message,
                                Receiver = to_mail,
                                RecordDateTime = DateTime.Now,
                                Send_By = 9999,
                                Message_Status = "1"
                            };
                            int log_id = _log_services.AddSendEmailLog(email_log);
                        }

                        //Send redeem confirmation
                        string gift_name = ""; 

                            if (user.default_language == "eng")
                            {
                                template = email_folder + "redeem_offer_confirmation_en.html";
                                subject = "【Samsung Clubs】Your S Dollar is deducted by rewards redemption";
                                gift_name = record.title_eng;


                            }
                            else
                            {
                                template = email_folder + "redeem_offer_confirmation_tc.html";
                                subject = "【Samsung Clubs】您的 S Dollar 已被扣除以兌換獎勵";
                                gift_name = record.title_tc;
                            }


                            message = File.ReadAllText(template);
                            message = message.Replace("{{name}}", name);
                            message = message.Replace("{{redeem_id}}", redeem_id.ToString());
                            message = message.Replace("{{record_date}}", redeem_record.record_datetime.ToString("yyyy-MM-dd"));
                            message = message.Replace("{{gift_name}}", gift_name);
                            message = message.Replace("{{gift_qty}}", redeem_record.quantity.ToString());
                            message = message.Replace("{{point_used}}", point_used.ToString("N0"));
                            message = message.Replace("{{point_balance}}", (sum_new_point_wallet + sum_old_point_wallet - point_used).ToString("N0"));

                            string encodedmessage2 = HttpContext.Current.Server.UrlEncode(message);
                            string postString2 = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage2);

                            EmailHelper email2 = new EmailHelper();
                            email2.SendEmail(postString2);
                            SendLog email_log2 = new SendLog
                            {
                                Send_Type = "E",
                                Message = message,
                                Receiver = to_mail,
                                RecordDateTime = DateTime.Now,
                                Send_By = 9999,
                                Message_Status = "1"
                            };
                            int log_id2 = _log_services.AddSendEmailLog(email_log2);

                        }
                    }
                //}

                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = null;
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
        [ActionName("ConvertRewards")]
        public ResultMsg ConvertRewards([FromBody] RedeemOfferRequest redeem_request)
        {
            ResultMsg result = new ResultMsg();
            try
            {
                // User user = _member_services.GetUserBySuaId(sua_id);

                User user = _member_services.LoginAuthenication(redeem_request.access_token, redeem_request.sign);
                if (user == null)
                {
                    result.StatusCode = 301;
                    result.Message = "Invalid token";
                    return result;
                }



                GCRMRewardsBalance hasRewardBalance = GetRewardBalance(user.sa_access_token);

                if(user.member_type == 1)
                {
                    result.StatusCode = 610;
                    result.Message = "not linked sa account";
                    return result;
                }

                if(redeem_request.convert_point <= 0)
                {
                    result.StatusCode = 608;
                    result.Message = "convert point must be greater than zero";
                    return result;
                }

                if(hasRewardBalance.errorCode == "RWD0N3002")
                {
                    result.StatusCode = 607;
                    result.Message = "SA not opt in reward";
                    return result;

                }

                if(hasRewardBalance.errorCode != "200")
                {
                    result.StatusCode = 609;
                    result.Message = "connect gcrm api error";
                    return result;
                }

                ClubsPointCycle point_cycle = _point_log_services.GetValidPointCycle(user.sua_id);
                List<PointHistory> total_point_log = _point_log_services.GetPointLogBySuaId(user.sua_id);

                //point wallet
                List<PointHistory> old_point_wallet = new List<PointHistory>();
                List<PointHistory> convert_rewards_point = new List<PointHistory>();
                old_point_wallet = _point_log_services.GetOldPointWallet(total_point_log);

                List<PointHistory> new_point_wallet = new List<PointHistory>();
                if (point_cycle != null)
                {
                    //new point wallet
                    new_point_wallet = _point_log_services.GetPointWallet(total_point_log, point_cycle.start_date, point_cycle.end_date,point_cycle.id);

                    //convert reward in point cycle
                    convert_rewards_point = _point_log_services.GetRewardConverted(total_point_log, point_cycle.start_date, point_cycle.end_date, point_cycle.id);

                }



                List<PointHistory> total_point_wallet = old_point_wallet.Concat(new_point_wallet).OrderBy(w => w.record_datetime).ToList();

                RedeemItem record = _redeem_services.GetRedeemItemById(redeem_request.redeem_item_id);
                int point_used = redeem_request.convert_point;
                int sum_new_point_wallet = new_point_wallet.Sum(p => p.point);
                int sum_old_point_wallet = old_point_wallet.Sum(p => p.point);

                int sum_convert_rewards_point = convert_rewards_point.Sum(p => p.point);



                RedeemItemModel redeem_item = new RedeemItemModel();

                if (record.status == 0 || record.start_date > DateTime.Now || record.end_date < DateTime.Now)
                {
                    result.StatusCode = 603;
                    result.Message = "redeem item not exist";
                    return result;
                }

                if (record.inhand_qty < redeem_request.quantity)
                {
                    result.StatusCode = 602;
                    result.Message = "not enough stock for redeem item";
                    return result;
                }

                //UserProfile user_profile = _member_services.GetUserProfile(sua_id);
                //List<PointHistory> lst_point_log = _point_log_services.GetPointLogBySuaId(sua_id);
                //int total_point = _point_log_services.GetPointBalances(lst_point_log).Sum(p => p.point);



                if (sum_new_point_wallet + sum_old_point_wallet < point_used)
                {
                    result.StatusCode = 601;
                    result.Message = "Not enough point";
                    return result;
                }

                if (Math.Abs(sum_convert_rewards_point) + point_used > 30000)
                {
                    result.StatusCode = 606;
                    result.Message = "point redeem over limit";
                    return result;
                }


                //find out consume which type of point gain
                int new_point_consume = 0;
                //int bday_point_consume = 0;
                //int product_point_consume = 0;
                int old_point_consume = 0;
                int point_consume_remain = point_used;
                //string product_point_log_desc = "";
                string new_point_log_desc = "";
                string old_point_log_desc = "";

                foreach (PointHistory point_wallet in total_point_wallet)
                {

                    point_consume_remain = point_wallet.point - point_consume_remain;

                    if (point_consume_remain < 0)
                    {
                        if (point_wallet.related_table == "gain_bday" || point_wallet.related_table == "gain_product_reg" || point_wallet.related_table == "gain_adjustment" || point_wallet.related_table == "gain_event")
                        {
                            new_point_consume = new_point_consume + point_wallet.point;
                            new_point_log_desc = new_point_log_desc + point_wallet.id + ":" + point_wallet.point + ",";

                        }
                        else
                        {
                            old_point_consume = old_point_consume + point_wallet.point;
                            old_point_log_desc = old_point_log_desc + point_wallet.id + ":" + point_wallet.point + ",";
                        }

                        point_consume_remain = Math.Abs(point_consume_remain);
                    }
                    else
                    {
                        if (point_wallet.related_table == "gain_bday" || point_wallet.related_table == "gain_product_reg" || point_wallet.related_table == "gain_adjustment" || point_wallet.related_table == "gain_event")
                        {

                            new_point_consume = new_point_consume + point_wallet.point - point_consume_remain;
                            new_point_log_desc = new_point_log_desc + point_wallet.id + ":" + (point_wallet.point - point_consume_remain) + ",";

                        }
                        else
                        {
                            old_point_consume = old_point_consume + point_wallet.point - point_consume_remain;
                            old_point_log_desc = old_point_log_desc + point_wallet.id + ":" + (point_wallet.point - point_consume_remain) + ",";
                        }

                        break;
                    }

                }
                //deduct user point
                //user_profile.redeem_point = user_profile.redeem_point - point_used;
                //bool update_profile_result = _member_services.UpdateUserProfile(user_profile);

                //if(update_profile_result)
                //{
                //add redeem record
                RedeemRecord redeem_record = new RedeemRecord();
                redeem_record.location_id = 26;
                redeem_record.redeem_item_id = redeem_request.redeem_item_id;
                redeem_record.quantity = redeem_request.convert_point;
                redeem_record.status = 2;
                redeem_record.remark = DateTime.Now.ToString("yyyy-MM-dd");
                redeem_record.lastModifiedBy = 0;
                redeem_record.lastModifiedTime = DateTime.Now;
                redeem_record.point_used = (new_point_consume + old_point_consume) * -1;
                redeem_record.sua_id = user.sua_id;
                redeem_record.record_datetime = DateTime.Now;
                redeem_record.approve_datetime = DateTime.Now;
                redeem_record.redeem_datetime = DateTime.Now;

                int redeem_id = _redeem_services.AddRedeemRecord(redeem_record);

                if (redeem_id != -1)
                {

                    bool update_stock_result = _redeem_services.UpdateOfferStock(redeem_request.redeem_item_id, redeem_request.quantity);


                    if(point_cycle == null)
                    {
                        DateTime start_date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
                        DateTime end_date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59).AddDays(365);
                        DateTime lastDay = new DateTime(end_date.Year, end_date.Month, DateTime.DaysInMonth(end_date.Year, end_date.Month));
                        DateTime end_date_with_last_date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, lastDay.Day, 23, 59, 59).AddDays(365);

                        ClubsPointCycle point_cycle_object = new ClubsPointCycle();
                        point_cycle_object.sua_id = user.sua_id;
                        point_cycle_object.start_date = start_date;
                        point_cycle_object.end_date = new DateTime(2026,3,31,23,59,59);
                        point_cycle_object.created_datetime = DateTime.Now;
                        point_cycle_object.type = 0;
                        point_cycle_object.status = 1;

                        point_cycle = _point_log_services.AddPointCycle(point_cycle_object);

                    }

                    //Add point History
                    List<PointHistory> add_point_history = new List<PointHistory>();

                    if (old_point_consume > 0)
                    {
                        PointHistory old_point_history = new PointHistory();
                        old_point_history.point = old_point_consume * -1;
                        old_point_history.description = old_point_log_desc.Remove(old_point_log_desc.Length - 1);
                        old_point_history.related_table = "redeem_reward_old_point";
                        old_point_history.record_id = redeem_id;
                        old_point_history.record_datetime = DateTime.Now;
                        old_point_history.sua_id = user.sua_id;
                        old_point_history.point_cycle_id = point_cycle.id;

                        add_point_history.Add(old_point_history);
                    }


                    if (new_point_consume > 0)
                    {
                        PointHistory new_point_history = new PointHistory();
                        new_point_history.point = new_point_consume * -1;
                        new_point_history.description = new_point_log_desc.Remove(new_point_log_desc.Length - 1);
                        new_point_history.related_table = "redeem_reward_point";
                        new_point_history.record_id = redeem_id;
                        new_point_history.record_datetime = DateTime.Now;
                        new_point_history.sua_id = user.sua_id;
                        new_point_history.point_cycle_id = point_cycle.id;

                        add_point_history.Add(new_point_history);
                    }


                    List<int> point_result = _point_log_services.AddPointHistory(add_point_history);


                    //convert rewards point
                    GCRMConvertRewardsResponse ConvertRewardsResult = ConvertPointToGCRM(redeem_request.convert_point, redeem_id, user.sa_access_token);
                    foreach (int point_log_id in point_result)
                    {
                        bool update_point_history_1 = _point_log_services.UpdatePointHistoryRemark(point_log_id, JsonConvert.SerializeObject(ConvertRewardsResult));
                    }

                    if (ConvertRewardsResult.errorCode != "200")
                    {
                        result.StatusCode = 609;
                        result.Message = "convert point error";
                        return result;
                    }

                    GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                    {
                        Name = "redeem",
                        DataId = redeem_id.ToString(),
                        Last_datetime = DateTime.Now,
                        Is_Sub = false
                    };

                    int gcdm_log = _gcdm_services.AddGCDMRecord(gcdm_datalog);

                    if (point_result != null)
                    {
                        //Send Coupon Email
                        //List<php_ecoupon_code> lst_coupon = _redeem_services.GetRedeemCoupon(record.coupon_code, redeem_request.quantity);
                        string template = "";
                        //string strSotagePage = HttpContext.Current.Server.MapPath("~/");
                        string dec_email = _enc_util.Decrypt(user.email, strKeyEnc);
                        String url = gems_url;
                        String from_name = "Samsung HK";
                        String from_mail = "noreply@hk.mkt.samsung.com";
                        String to_mail = dec_email;
                        String to_name = _enc_util.Decrypt(user.last_name, strKeyEnc);
                        String subject = user.default_language == "eng" ? "【Samsung ClubS】You have successfully converted S Dollars to Samsung Rewards points" : "【Samsung ClubS】您已成功將S Dollar 轉換 Samsung Rewards 積分";
                        String message = "";
                        String final_url = url;
                        string name = _enc_util.Decrypt(user.first_name, strKeyEnc);


                        string gift_name = "";

                        if (user.default_language == "eng")
                        {
                            template = email_folder + "redeem_rewards_confirmation_en.html";
                            subject = "【Samsung ClubS】You have successfully converted S Dollars to Samsung Rewards points";
                            gift_name = record.title_eng;


                        }
                        else
                        {
                            template = email_folder + "redeem_rewards_confirmation_tc.html";
                            subject = "【Samsung ClubS】您已成功將S Dollar 轉換 Samsung Rewards 積分";
                            gift_name = record.title_tc;
                        }


                        message = File.ReadAllText(template);
                        message = message.Replace("{{name}}", name);
                        message = message.Replace("{{redeem_id}}", redeem_id.ToString());
                        message = message.Replace("{{record_date}}", redeem_record.record_datetime.ToString("yyyy-MM-dd"));
                        message = message.Replace("{{gift_name}}", gift_name);
                        message = message.Replace("{{gift_qty}}", redeem_record.quantity.ToString());
                        message = message.Replace("{{point_used}}", point_used.ToString("N0"));
                        message = message.Replace("{{point_balance}}", (sum_new_point_wallet + sum_old_point_wallet - point_used).ToString("N0"));

                        string encodedmessage2 = HttpContext.Current.Server.UrlEncode(message);
                        string postString2 = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage2);

                        EmailHelper email2 = new EmailHelper();
                        email2.SendEmail(postString2);
                        SendLog email_log2 = new SendLog
                        {
                            Send_Type = "E",
                            Message = message,
                            Receiver = to_mail,
                            RecordDateTime = DateTime.Now,
                            Send_By = 9999,
                            Message_Status = "1"
                        };
                        int log_id2 = _log_services.AddSendEmailLog(email_log2);
                        //foreach (php_ecoupon_code coupon in lst_coupon)
                        //{

                        //    HttpContext context = HttpContext.Current;
                        //    string domaiName = context.Request.Url.Host;

                        //    message = File.ReadAllText(template);
                        //    message = message.Replace("{{name}}", name);
                        //    message = message.Replace("{{pname}}", name);
                        //    message = message.Replace("{{email}}", dec_email);
                        //    message = message.Replace("{{code}}", coupon.code);
                        //    message = message.Replace("{{coupon_serial}}", coupon.code_key);
                        //    message = message.Replace("{{good_before}}", coupon.code_end_time.ToString("yyyy-MM-dd"));
                        //    message = message.Replace("{{good_before_name}}", coupon.code_end_time.ToString("yyyy-MM-dd"));

                        //    string encodedmessage = HttpContext.Current.Server.UrlEncode(message);
                        //    string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                        //    EmailHelper email = new EmailHelper();
                        //    email.SendEmail(postString);
                        //    SendLog email_log = new SendLog
                        //    {
                        //        Send_Type = "E",
                        //        Message = message,
                        //        Receiver = to_mail,
                        //        RecordDateTime = DateTime.Now,
                        //        Send_By = 9999,
                        //        Message_Status = "1"
                        //    };
                        //    int log_id = _log_services.AddSendEmailLog(email_log);
                        //}
                    }
                }
                //}

                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = null;
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to get record";
                return result;
            }
        }

        public GCRMRewardsBalance GetRewardBalance(string sa_access_token)
        {
            GCRMRewardsBalance rewards_balance = new GCRMRewardsBalance();

            string apiUrl = _gcrm_api + "/sap/bc/ZRWD1103"; 
            string bearerToken = _gcrm_token;

            using (HttpClient client = new HttpClient())
            {
                // Set the Bearer token in the Authorization header
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

                // Add custom headers if needed
                client.DefaultRequestHeaders.Add("x-smrs-cc2", _gcrm_country_code);
                client.DefaultRequestHeaders.Add("x-smrs-pid", _gcrm_pid);
                //client.DefaultRequestHeaders.Add("user-id", "apxDYJcMUok3jGgrUQVnCV3AW121");
                client.DefaultRequestHeaders.Add("user-id", sa_access_token);

                try
                {
                    HttpResponseMessage response = client.GetAsync(apiUrl).Result; // Synchronous call

                    // Check if the response is successful
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResponse = response.Content.ReadAsStringAsync().Result; // Synchronous read
                        rewards_balance = JsonConvert.DeserializeObject<GCRMRewardsBalance>(jsonResponse);
                        rewards_balance.errorCode = "200";
                        rewards_balance.errorMessage = "Success";
                        Console.WriteLine("Response received:");
                        Console.WriteLine(jsonResponse);
                    }
                    else
                    {
                        string jsonResponse = response.Content.ReadAsStringAsync().Result;
                        rewards_balance = JsonConvert.DeserializeObject<GCRMRewardsBalance>(jsonResponse);
                    }
                }
                catch (Exception ex)
                {
                    rewards_balance.errorCode = "500";
                    rewards_balance.errorMessage = ex.ToString();
                }
            }

            return rewards_balance;
        }


        public GCRMConvertRewardsResponse ConvertPointToGCRM(int convert_point,int redeem_id,string sa_access_token)
        {
            //User user = _member_services.GetUserBySuaId(sua_id);

            string apiUrl = _gcrm_api + "/sap/bc/ZPNT5010"; // Replace with your API URL
            string bearerToken = _gcrm_token;

            GCRMConvertRewardsResponse convert_result = new GCRMConvertRewardsResponse();

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {

                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
                    // Add any additional headers if necessary
                    httpClient.DefaultRequestHeaders.Add("User-Agent", "Postman-Token");
                    httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                    httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive");
                    httpClient.DefaultRequestHeaders.Add("x-smrs-cc2", _gcrm_country_code);
                    httpClient.DefaultRequestHeaders.Add("x-smrs-pid", _gcrm_pid);
                    httpClient.DefaultRequestHeaders.Add("user-id", sa_access_token);
                    //httpClient.DefaultRequestHeaders.Add("user-id", "apxDYJcMUok3jGgrUQVnCV3AW");

                    // Serialize the data object to JSON

                    GCRMConvertRewardsRequest gcrm_post_data = new GCRMConvertRewardsRequest
                    {
                        id = _gcrm_pid + redeem_id,
                        timestamp = ((DateTimeOffset)DateTime.Now).ToUnixTimeSeconds().ToString(),
                        requestType = "A",
                        contactIdOrigin = "ESTORE",
                        externalObjectType = "hk",
                        originalTransactionId = "",
                        transactionAmount = convert_point,
                        policyId = _gcrm_policy_id,
                    };

                    var jsonContent = JsonConvert.SerializeObject(gcrm_post_data);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    try
                    {
                        // Make the POST request synchronously
                        HttpResponseMessage response = httpClient.PostAsync(apiUrl, content).Result;

                        if (response.IsSuccessStatusCode)
                        {
                            response.EnsureSuccessStatusCode(); // Throw if not a success code.

                            // Read the response content
                            string jsonResponse = response.Content.ReadAsStringAsync().Result;
                            convert_result = JsonConvert.DeserializeObject<GCRMConvertRewardsResponse>(jsonResponse);
                            convert_result.errorCode = "200";
                            convert_result.errorMessage = "Success";
                        }
                        else
                        {
                            string jsonResponse = response.Content.ReadAsStringAsync().Result;
                            convert_result = JsonConvert.DeserializeObject<GCRMConvertRewardsResponse>(jsonResponse);
                        }
                    }
                    catch (HttpRequestException e)
                    {
                        Console.WriteLine($"Request error: {e.Message}");
                    }

                }
            }
            catch (Exception ex)
            {


            }

            return convert_result;

        }

    }
}