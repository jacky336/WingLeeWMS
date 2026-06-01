using ClubsAPI.Common;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication.Common;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class RedeemRecordController : BaseController
    {
        private List<SelectListItem> lstStatus = new List<SelectListItem> {
            new SelectListItem { Text = "All", Value = "100"},
            new SelectListItem { Text = "Pending", Value = "1" },
            new SelectListItem { Text = "Approve", Value = "2" },
            new SelectListItem { Text = "Reject", Value = "-1" },
        };


        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {
            RedeemRecordListViewModel model = new RedeemRecordListViewModel();

            if (Session["search_email"] != null && isBack == 1)
            {
                model.email = Session["search_email"].ToString();
                model.phone = Session["search_phone"].ToString();
                model.redeem_item = Session["search_redeem_item"].ToString();
                model.status = Convert.ToInt32(Session["search_status"]);

                model.lstRedeemRecord = _redeem_services.SearchRedeemRecord(model.email, model.phone, model.redeem_item, model.status);
            }

            model.lstStatus = lstStatus;
            return View("Index", model);
        }


        [HttpPost]
        [CustomAttribte("Read")]
        public ActionResult Index(RedeemRecordListViewModel vm)
        {
            RedeemRecordListViewModel model = new RedeemRecordListViewModel();
            model.lstRedeemRecord = _redeem_services.SearchRedeemRecord(vm.email, vm.phone, vm.redeem_item,vm.status);

            Session["search_email"] = vm.email != null ? vm.email : "";
            Session["search_phone"] = vm.phone != null ? vm.phone : "";
            Session["search_redeem_item"] = vm.redeem_item != null ? vm.redeem_item : "";
            Session["search_status"] = vm.status;

            model.lstStatus = lstStatus;
            return View("Index", model);
        }



        [CustomAttribte("Read")]
        public ActionResult RedeemRecordDetail(int id = 0)
        {
            RedeemRecordViewModel redeem_record = _redeem_services.GetRedeemRecordDetailById(id);

            if (redeem_record != null)
            {
                return View(redeem_record);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        [CustomAttribte("Read")]
        public ActionResult ResendCoupon(int record_id, string sua_id,int redeem_item_id)
        {
            try
            {
                List<php_ecoupon_code> lst_coupon_code = _redeem_services.GetCouponByRedeemId(record_id);
                RedeemRecord redeem_record = _redeem_services.GetRedeemRecordById(record_id);
                RedeemItem redeem_item = _redeem_services.GetRedeemItemById(redeem_item_id);
                List<RedeemItemType> lst_redeem_item_type = _redeem_services.GetRedeemItemTypeList();
                User user = _member_services.GetUserBySuaId(sua_id);


                ClubsPointCycle point_cycle = _point_services.GetValidPointCycle(user.sua_id);
                List<PointHistory> total_point_log = _point_services.GetPointLogBySuaId(user.sua_id);
                List<PointHistory> new_point_wallet = new List<PointHistory>();

                if (point_cycle != null)
                {
                    //point wallet
                    new_point_wallet = _point_services.GetPointWallet(total_point_log, point_cycle.start_date, point_cycle.end_date, point_cycle.id);
                }



                RedeemItemType redeem_item_type = lst_redeem_item_type.Where(t => t.id == redeem_item.redeem_item_type_id).FirstOrDefault();

                string redeem_type = "E-Coupon";

                if(redeem_item_type != null)
                {
                    redeem_type = redeem_item_type.title_eng == "samsung_reward" || redeem_item_type.title_eng == "samsung_reward_20" ? "samsung_reward" : redeem_type;
                }

                if (redeem_item != null)
                {

                    if (!String.IsNullOrEmpty(redeem_item.email_template) && redeem_type == "E-Coupon")
                    {
                        foreach (php_ecoupon_code coupon_code in lst_coupon_code)
                        {
                            String from_name = "Samsung HK";
                            String from_mail = "noreply@hk.mkt.samsung.com";
                            String to_mail = "";
                            String to_name = "";
                            String subject = "";
                            string template = "";
                            String message = "";
                            string name = "";


                            user.last_name = Enc.Decrypt(user.last_name, enc_key);
                            user.first_name = Enc.Decrypt(user.first_name, enc_key);
                            user.email = Enc.Decrypt(user.email, enc_key);

                            to_mail = user.email;
                            to_name = user.first_name;

                            if (user.default_language == "eng")
                            {

                                name = user.first_name + " " + user.last_name;
                                subject = redeem_item.subject_eng;
                                template = email_folder + redeem_item.email_template.Replace("{lang}", "en");

                            }
                            else
                            {
                                name = user.last_name + " " + user.first_name;
                                subject = redeem_item.subject_tc;
                                template = email_folder + redeem_item.email_template.Replace("{lang}", "tc");
                            }



                            message = System.IO.File.ReadAllText(template);
                            message = message.Replace("{{name}}", name);
                            message = message.Replace("{{pname}}", name);
                            message = message.Replace("{{email}}", user.email);
                            message = message.Replace("{{code}}", coupon_code.code);
                            message = message.Replace("{{coupon_serial}}", coupon_code.code_key);
                            message = message.Replace("{{good_before}}", coupon_code.code_end_time.ToString("yyyy-MM-dd"));
                            message = message.Replace("{{good_before_name}}", coupon_code.code_end_time.ToString("yyyy-MM-dd"));

                            string encodedmessage = HttpUtility.UrlEncode(message);
                            string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                            EmailHelper email = new EmailHelper();
                            email.SendEmail(postString);
                        }
                    }
                    else if (redeem_type == "samsung_reward")
                    {
                        String from_name = "Samsung HK";
                        String from_mail = "noreply@hk.mkt.samsung.com";
                        String to_mail = "";
                        String to_name = "";
                        String subject = "";
                        string template = "";
                        String message = "";
                        string name = "";


                        user.last_name = Enc.Decrypt(user.last_name, enc_key);
                        user.first_name = Enc.Decrypt(user.first_name, enc_key);
                        user.email = Enc.Decrypt(user.email, enc_key);

                        to_mail = user.email;
                        to_name = user.first_name;

                        if (user.default_language == "eng")
                        {

                            name = user.first_name + " " + user.last_name;
                            subject = "【Samsung ClubS】You have successfully converted S Dollars to Samsung Rewards points";
                            template = email_folder + "redeem_rewards_confirmation_en.html";

                        }
                        else
                        {
                            name = user.last_name + " " + user.first_name;
                            subject = "【Samsung ClubS】您已成功將S Dollar 轉換 Samsung Rewards 積分";
                            template = email_folder + "redeem_rewards_confirmation_tc.html";
                        }



                        message = System.IO.File.ReadAllText(template);
                        message = message.Replace("{{name}}", name);
                        message = message.Replace("{{pname}}", name);
                        message = message.Replace("{{email}}", user.email);
                        message = message.Replace("{{redeem_id}}", redeem_record.id.ToString());
                        message = message.Replace("{{record_date}}", redeem_record.record_datetime.ToString("yyyy-MM-dd HH:mm:ss"));
                        message = message.Replace("{{point_used}}", redeem_record.point_used.ToString());
                        message = message.Replace("{{point_balance}}", new_point_wallet.Sum(p => p.point).ToString());

                        string encodedmessage = HttpUtility.UrlEncode(message);
                        string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, to_mail, from_mail, to_name, subject, encodedmessage);

                        EmailHelper email = new EmailHelper();
                        email.SendEmail(postString);
                    }
                    
                }


                return Json(new { success = true, responseText = "coupon resend to " + user.email }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, responseText = "resend fail (" + ex.Message + ")" }, JsonRequestBehavior.AllowGet);
            }
        }

        [CustomAttribte("Read")]
        public ActionResult ExportToRedeemRecord(string email,string phone)
        {
            email = !String.IsNullOrEmpty(email) ? Enc.Encrypt(email, enc_key) : "";
            phone = !String.IsNullOrEmpty(phone) ? Enc.Encrypt(phone, enc_key) : "";

            List <RedeemRecordViewModel> lst_redeem_record = _redeem_services.GetRedeemRecordByPerson(email, phone);

            IWorkbook workbook = new XSSFWorkbook();
            ISheet product_reg_ws = workbook.CreateSheet("Redeem Record");

            int rowIndex = 0;
            IRow headerRow = product_reg_ws.CreateRow(rowIndex++);

            headerRow.CreateCell(0).SetCellValue("ID");
            headerRow.CreateCell(1).SetCellValue("Redeem Type");
            headerRow.CreateCell(2).SetCellValue("Redeem Item");
            headerRow.CreateCell(3).SetCellValue("Qty");
            headerRow.CreateCell(4).SetCellValue("Point Used");
            headerRow.CreateCell(5).SetCellValue("Sua ID");
            headerRow.CreateCell(6).SetCellValue("Record Datetime");


            foreach (var item in lst_redeem_record)
            {
                IRow dataRow = product_reg_ws.CreateRow(rowIndex++);
                dataRow.CreateCell(0).SetCellValue(item.id);
                dataRow.CreateCell(1).SetCellValue(item.RedeemType);
                dataRow.CreateCell(2).SetCellValue(item.title_tc);
                dataRow.CreateCell(3).SetCellValue(item.quantity);
                dataRow.CreateCell(4).SetCellValue(item.point_used);
                dataRow.CreateCell(5).SetCellValue(item.sua_id);
                dataRow.CreateCell(6).SetCellValue(item.record_datetime.ToString("yyyy-MM-dd HH:mm:ss"));

            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);
            //return new FileStreamResult(new MemoryStream(stream.ToArray()), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            //{
            //    FileDownloadName = "offer_reg_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx"
            //};
            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "redeem_record_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
        }



        [CustomAttribte("Read")]
        public ActionResult ExportToCoupon(string sua_id)
        {

            List<php_ecoupon_code> lst_coupon = _redeem_services.GetCouponBySuaId(sua_id);

            IWorkbook workbook = new XSSFWorkbook();
            ISheet product_reg_ws = workbook.CreateSheet("Coupon");

            int rowIndex = 0;
            IRow headerRow = product_reg_ws.CreateRow(rowIndex++);

            headerRow.CreateCell(0).SetCellValue("ID");
            headerRow.CreateCell(1).SetCellValue("Redeem Record ID");
            headerRow.CreateCell(2).SetCellValue("Code");
            headerRow.CreateCell(3).SetCellValue("Start Date");
            headerRow.CreateCell(4).SetCellValue("End Date");
            headerRow.CreateCell(5).SetCellValue("Code Type");


            foreach (var item in lst_coupon)
            {
                IRow dataRow = product_reg_ws.CreateRow(rowIndex++);
                dataRow.CreateCell(0).SetCellValue(item.id);
                dataRow.CreateCell(1).SetCellValue(item.event_enroll_id);
                if (item.code_type == "coupon_pns_100")
                {
                    dataRow.CreateCell(2).SetCellValue(item.code);
                }
                else
                {
                    dataRow.CreateCell(2).SetCellValue(item.code_key);
                }
                dataRow.CreateCell(3).SetCellValue(item.code_start_time.ToString("yyyy-MM-dd HH:mm:ss"));
                dataRow.CreateCell(4).SetCellValue(item.code_end_time.ToString("yyyy-MM-dd HH:mm:ss"));
                dataRow.CreateCell(5).SetCellValue(item.code_type);

            }

            // Prepare the response for downloading the Excel file
            MemoryStream stream = new MemoryStream();
            workbook.Write(stream);
            //stream.Seek(0, SeekOrigin.Begin);
            //return new FileStreamResult(new MemoryStream(stream.ToArray()), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            //{
            //    FileDownloadName = "offer_reg_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx"
            //};
            // Return the Excel file as a downloadable attachment
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "coupon_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
        }

    }
}