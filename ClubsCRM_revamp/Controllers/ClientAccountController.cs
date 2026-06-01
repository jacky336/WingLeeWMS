using ClubsCRM.Model;
using ClubsCRM.Model.Model;
using ClubsCRM.Services;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using System.Web.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Web;
using System.Web.SessionState;
using WebApplication.Common;
using System.Drawing;
using NPOI.HSSF.UserModel;
using System.Globalization;
using ClubsCRM.Model.Model.Table;
using WebApplication.Models;
using System.Net.Http;
using ClubsAPI.Common;
using Newtonsoft.Json;
using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Utilities;
using System.Configuration;
using NPOI.SS.Util;

namespace WebApplication.Controllers
{
    public class ClientAccountController : BaseController
    {

        [CustomAttribte("Read")]
        public ActionResult Index(int isBack = 0)
        {
            MemberViewModel model = new MemberViewModel();

            if (Session["search_email"] != null && isBack == 1)
            {

                model.email = Session["search_email"].ToString();
                model.phone = Session["search_phone"].ToString();
                model.sua_id = Session["search_sua_id"].ToString();
                model.campaign_code = Session["search_campaign_code"].ToString();


                string encEmail = "";
                string encPhone = "";

                if (!String.IsNullOrEmpty(model.email))
                {
                    encEmail = Enc.Encrypt(model.email, enc_key);
                }

                if (!String.IsNullOrEmpty(model.phone))
                {
                    encPhone = Enc.Encrypt(model.phone, enc_key);
                }


                List<User> lst_users = new List<User>();
                lst_users = _member_services.SearchUserRecord(encEmail, encPhone,model.sua_id, model.campaign_code);

                List<MemberDetailViewModel> decrypt_lst_user = new List<MemberDetailViewModel>();
                foreach (User item in lst_users)
                {
                    MemberDetailViewModel user = new MemberDetailViewModel
                    {
                        id = item.id,
                        first_name = Enc.Decrypt(item.first_name, enc_key),
                        last_name = Enc.Decrypt(item.last_name, enc_key),
                        phoneNumber = Enc.Decrypt(item.phoneNumber, enc_key),
                        email = Enc.Decrypt(item.email, enc_key),
                        member_type = item.member_type,
                        record_datetime = item.record_datetime,
                        default_language = item.default_language,
                        campaign_code = item.campaign_code,
                        last_login_time = item.last_login_time
                    };

                    decrypt_lst_user.Add(user);
                }

                model.lst_member = decrypt_lst_user;
            }

            return View("Index", model);

        }

        [CustomAttribte("Read")]
        [HttpPost]
        public ActionResult Index(MemberViewModel model)
        {

            Session["search_email"] = model.email != null ? model.email : "";
            Session["search_phone"] = model.phone != null ? model.phone : "";
            Session["search_sua_id"] = model.sua_id != null ? model.sua_id : "";
            Session["search_campaign_code"] = model.campaign_code != null ? model.campaign_code : "";


            string encEmail = "";
            string encPhone = "";

            if(!String.IsNullOrEmpty(model.email))
            {
                encEmail = Enc.Encrypt(model.email, enc_key);
            }

            if (!String.IsNullOrEmpty(model.phone))
            {
                encPhone = Enc.Encrypt(model.phone, enc_key);
            }

            List<User> lst_users = new List<User>();
            lst_users = _member_services.SearchUserRecord(encEmail, encPhone, model.sua_id,model.campaign_code);

            List<MemberDetailViewModel> decrypt_lst_user = new List<MemberDetailViewModel>();
            foreach (User item in lst_users)
            {
                MemberDetailViewModel user = new MemberDetailViewModel
                {
                    id = item.id,
                    first_name = Enc.Decrypt(item.first_name, enc_key),
                    last_name = Enc.Decrypt(item.last_name, enc_key),
                    phoneNumber = Enc.Decrypt(item.phoneNumber, enc_key),
                    email = Enc.Decrypt(item.email, enc_key),
                    member_type = item.member_type,
                    record_datetime = item.record_datetime,
                    default_language = item.default_language,
                    campaign_code = item.campaign_code,
                    last_login_time = item.last_login_time
                };

                decrypt_lst_user.Add(user);
            }

            model.lst_member = decrypt_lst_user;

            return View("Index", model);

        }




        [CustomAttribte("Read")]
        public ActionResult ClientDetails(int id = 0)
        {
            User user = _member_services.GetUserById(id);

            if (user == null)
            {
                return RedirectToAction("Index");
            }


            ClubsPointCycle point_cycle = _point_services.GetValidPointCycle(user.sua_id);
            List<PointHistory> total_point_log = _point_services.GetPointLogBySuaId(user.sua_id);
            List<PointHistory> new_point_wallet = new List<PointHistory>();

            if (point_cycle != null)
            {
                //point wallet
                new_point_wallet = _point_services.GetPointWallet(total_point_log, point_cycle.start_date, point_cycle.end_date, point_cycle.id);
            }

            MemberDetailViewModel member = new MemberDetailViewModel()
            {
                id = user.id,
                sua_id = user.sua_id,
                first_name = Enc.Decrypt(user.first_name, enc_key),
                last_name = Enc.Decrypt(user.last_name, enc_key),
                email = Enc.Decrypt(user.email, enc_key),
                phoneNumber = Enc.Decrypt(user.phoneNumber, enc_key),
                date_of_birth = Enc.Decrypt(user.date_of_birth, enc_key),
                newsLetter = user.newsLetter,
                default_language = user.default_language,
                member_type = user.member_type,
                record_datetime = user.record_datetime,
                sa_link_datetime = user.sa_link_datetime,
                campaign_code = user.campaign_code,
                point_balance = new_point_wallet.Sum(p => p.point)
        };


            member.lst_product_registation = _product_services.GetProductRegistrationsBySuaId(member.sua_id);
            member.lst_point_cycle = _point_services.GetPointCycleBySuaId(member.sua_id);
            member.lst_point_history = _point_services.GetPointLogBySuaId(member.sua_id).OrderByDescending(p => p.record_datetime).ToList();
            member.lst_enrollment = _crmworkshop_services.GetWorkshopEnrollmentViewModelListBySuaId(member.sua_id);

            List<RedeemRecord> redeemRecords = _redeem_services.GetRedeemRecordsBySuaId(member.sua_id);

            List<RedeemRecordViewModel> lst_redeem_record = new List<RedeemRecordViewModel>();

            List<RedeemItem> lst_redeem_item = _redeem_services.GetActiveRedeemItem();

            foreach(RedeemRecord item in redeemRecords)
            {
                RedeemRecordViewModel redeem_record = new RedeemRecordViewModel()
                {
                    id = item.id,
                    title_tc = lst_redeem_item.Where(r => r.id == item.redeem_item_id).FirstOrDefault() == null ? "" : lst_redeem_item.Where(r => r.id == item.redeem_item_id).FirstOrDefault().title_tc,
                    quantity = item.quantity,
                    status = item.status,
                    point_used = item.point_used,
                    record_datetime = item.record_datetime,
                };

                lst_redeem_record.Add(redeem_record);
            }

            member.lst_redeem_record = lst_redeem_record;

            return View(member);
        }


        [HttpPost]
        [CustomAttribte("Delete")]
        public ActionResult DelinkAccount(string SuaId)
        {
            systemUser system_user = (systemUser)HttpContext.Session["User"];
            bool result = _member_services.DelinkAccount(SuaId);

            if (result)
            {
                CMSUpdateLog cms_log = new CMSUpdateLog()
                {
                    username = system_user.username,
                    operation = "Delink Account :  " + SuaId,
                    pid = SuaId,
                    createTime = DateTime.Now,
                    ip_address = HttpContext.Request.UserHostAddress,
                    type = "member"
                };

                _log_services.InsertCMSUpdateLog(cms_log);

                return Json(new { success = true, responseText = "delink account success" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, responseText = "delink account failure" }, JsonRequestBehavior.AllowGet);
            }
        }


        [CustomAttribte("Read")]
        public ActionResult ExportCampaign(string campaign_code)
        {

            List<User> lst_user = _member_services.GetUserByCampaignCode(campaign_code);

            List<OfferRedemption_campaign> lst_campaign = _sespromotion_services.GetSESPromotionCampaign();

            List<SESPromotionJoinClubs> lst_join_info = _sespromotion_services.GetSESPromotionJoinClubsInfo();

            IWorkbook workbook = new XSSFWorkbook();
            ISheet product_reg_ws = workbook.CreateSheet("Member List");

            int rowIndex = 0;
            IRow headerRow = product_reg_ws.CreateRow(rowIndex++);

            headerRow.CreateCell(0).SetCellValue("Sua ID");
            headerRow.CreateCell(1).SetCellValue("First Name");
            headerRow.CreateCell(2).SetCellValue("Last Name");
            headerRow.CreateCell(3).SetCellValue("Email");
            headerRow.CreateCell(4).SetCellValue("Phone");
            headerRow.CreateCell(5).SetCellValue("Member Type");
            headerRow.CreateCell(6).SetCellValue("Reg Date");
            headerRow.CreateCell(7).SetCellValue("Link Up Date");
            headerRow.CreateCell(8).SetCellValue("Campaign Code");
            headerRow.CreateCell(9).SetCellValue("Campaign Name");
            headerRow.CreateCell(10).SetCellValue("Staff Name");
            headerRow.CreateCell(11).SetCellValue("SES Location");

            foreach (var user in lst_user)
            {
                IRow dataRow = product_reg_ws.CreateRow(rowIndex++);
                dataRow.CreateCell(0).SetCellValue(user.sua_id);
                dataRow.CreateCell(1).SetCellValue(Enc.Decrypt(user.first_name,enc_key));
                dataRow.CreateCell(2).SetCellValue(Enc.Decrypt(user.last_name, enc_key));
                dataRow.CreateCell(3).SetCellValue(Enc.Decrypt(user.email, enc_key));
                dataRow.CreateCell(4).SetCellValue(Enc.Decrypt(user.phoneNumber, enc_key));

                string member_type = "Non Link Up Member";
                if (user.member_type == 2)
                {
                    member_type = "Linked Up Member";
                }
                else if (user.member_type == 3)
                {
                    member_type = "SA Member";
                }
                dataRow.CreateCell(5).SetCellValue(member_type);
                dataRow.CreateCell(6).SetCellValue(user.record_datetime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                dataRow.CreateCell(7).SetCellValue(user.sa_link_datetime.HasValue ? user.sa_link_datetime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
                dataRow.CreateCell(8).SetCellValue(user.campaign_code);

                int campaign_id = String.IsNullOrEmpty(user.campaign_code) ? 0 : Convert.ToInt32(user.campaign_code.Replace("SES_", ""));

                OfferRedemption_campaign campaign = lst_campaign.Where(c => c.id == campaign_id).FirstOrDefault();
                SESPromotionJoinClubs joinClubs = lst_join_info.Where(c => c.sua_id == user.sua_id).FirstOrDefault(); 

                dataRow.CreateCell(9).SetCellValue(campaign == null ? "" : campaign.campaignName);
                dataRow.CreateCell(10).SetCellValue(joinClubs == null ? "" : joinClubs.staff_name);
                dataRow.CreateCell(11).SetCellValue(joinClubs == null ? "" : joinClubs.title_tc);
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
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "member_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
        }

   


        [CustomAttribte("Read")]
        public ActionResult ExportToExcel(string sua_id)
        {

            List<ProductRegistration> lst_product_registation = _product_services.GetProductRegistrationsBySuaId(sua_id);
            List<ClubsPointCycle> lst_point_cycle = _point_services.GetPointCycleBySuaId(sua_id);
            List<PointHistory> lst_point_history = _point_services.GetPointLogBySuaId(sua_id).ToList();
            List<CRMWorkshopEnrollmentViewModel> lst_enrollment = _crmworkshop_services.GetWorkshopEnrollmentViewModelListBySuaId(sua_id);

            List<RedeemRecord> redeemRecords = _redeem_services.GetRedeemRecordsBySuaId(sua_id);

            List<RedeemRecordViewModel> lst_redeem_record = new List<RedeemRecordViewModel>();

            List<RedeemItem> lst_redeem_item = _redeem_services.GetRedeemItem();

            foreach (RedeemRecord item in redeemRecords)
            {
                RedeemItem redeem_item = lst_redeem_item.Where(r => r.id == item.redeem_item_id).FirstOrDefault();

                RedeemRecordViewModel redeem_record = new RedeemRecordViewModel()
                {
                    id = item.id,
                    title_tc = redeem_item != null ? redeem_item.title_tc : "",
                    quantity = item.quantity,
                    status = item.status,
                    point_used = item.point_used,
                    record_datetime = item.record_datetime,
                };

                lst_redeem_record.Add(redeem_record);
            }



            IWorkbook workbook = new XSSFWorkbook();
            ISheet product_reg_ws = workbook.CreateSheet("Product Registration");

            int rowIndex = 0;
            IRow headerRow = product_reg_ws.CreateRow(rowIndex++);

            headerRow.CreateCell(0).SetCellValue("ID");
            headerRow.CreateCell(1).SetCellValue("Model Name");
            headerRow.CreateCell(2).SetCellValue("Model Code");
            headerRow.CreateCell(3).SetCellValue("Serial No");
            headerRow.CreateCell(4).SetCellValue("Invoice No");
            headerRow.CreateCell(5).SetCellValue("Purchase Date");
            headerRow.CreateCell(6).SetCellValue("Purchase Price");
            headerRow.CreateCell(7).SetCellValue("Record Date");
            headerRow.CreateCell(8).SetCellValue("Status");


            foreach (var item in lst_product_registation)
            {
                IRow dataRow = product_reg_ws.CreateRow(rowIndex++);
                dataRow.CreateCell(0).SetCellValue(item.id);
                dataRow.CreateCell(1).SetCellValue(item.model_name);
                dataRow.CreateCell(2).SetCellValue(item.model_code);
                dataRow.CreateCell(3).SetCellValue(item.serial_number);
                dataRow.CreateCell(4).SetCellValue(item.invoice_number);
                dataRow.CreateCell(5).SetCellValue(item.purchase_date.ToString("yyyy-MM-dd HH:mm:ss"));
                dataRow.CreateCell(6).SetCellValue(item.purchase_price.ToString());
                dataRow.CreateCell(7).SetCellValue(item.record_datetime.ToString("dd/MM/yyyy HH:mm:ss"));
                dataRow.CreateCell(8).SetCellValue(item.status);
            }




            //Generate Redeem Record worksheet
            ISheet redeem_ws = workbook.CreateSheet("Redeem Record");


            int rowIndex_redeem = 0;

            IRow header_redeem = redeem_ws.CreateRow(rowIndex_redeem++);


            header_redeem.CreateCell(0).SetCellValue("ID");
            header_redeem.CreateCell(1).SetCellValue("Redeem Item");
            header_redeem.CreateCell(2).SetCellValue("Quantity");
            header_redeem.CreateCell(3).SetCellValue("Point Used");
            header_redeem.CreateCell(4).SetCellValue("Record Date");
            header_redeem.CreateCell(5).SetCellValue("Status");


            foreach (var item in lst_redeem_record)
            {
                IRow dataRow = redeem_ws.CreateRow(rowIndex_redeem++);
                dataRow.CreateCell(0).SetCellValue(item.id);
                dataRow.CreateCell(1).SetCellValue(item.title_tc);
                dataRow.CreateCell(2).SetCellValue(item.quantity);
                dataRow.CreateCell(3).SetCellValue(item.point_used);
                dataRow.CreateCell(4).SetCellValue(item.record_datetime.ToString("dd/MM/yyyy HH:mm:ss"));
                dataRow.CreateCell(5).SetCellValue(item.status);
            }


            //Generate Workshop worksheet
            ISheet workshop_ws = workbook.CreateSheet("Workshop Enrollment");


            int rowIndex_workshop = 0;

            IRow header_workshop = workshop_ws.CreateRow(rowIndex_workshop++);


            header_workshop.CreateCell(0).SetCellValue("ID");
            header_workshop.CreateCell(1).SetCellValue("Course Name");
            header_workshop.CreateCell(2).SetCellValue("Date");
            header_workshop.CreateCell(3).SetCellValue("Timeslot");
            header_workshop.CreateCell(4).SetCellValue("Location");
            header_workshop.CreateCell(5).SetCellValue("Eroll Time");
            header_workshop.CreateCell(6).SetCellValue("Attend Time");
            header_workshop.CreateCell(7).SetCellValue("Status");


            foreach (var item in lst_enrollment)
            {
                IRow dataRow = workshop_ws.CreateRow(rowIndex_workshop++);
                dataRow.CreateCell(0).SetCellValue(item.id);
                dataRow.CreateCell(1).SetCellValue(item.title_tc);
                dataRow.CreateCell(2).SetCellValue(item.date);
                dataRow.CreateCell(3).SetCellValue(item.timeslot);
                dataRow.CreateCell(4).SetCellValue(item.location_tc);
                dataRow.CreateCell(5).SetCellValue(item.enroll_timestamp.ToString("yyyy-MM-dd HH:mm:ss"));
                dataRow.CreateCell(6).SetCellValue(item.attend_datetime.HasValue ? item.attend_datetime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");

                string status = "";
                if(item.attend_status == 0)
                {
                    status = "Enrolled";
                }
                else if (item.attend_status == 1)
                {
                    status = "Attended";
                }
                else if (item.attend_status == 2)
                {
                    status = "Walk In";
                }
                else if (item.attend_status == 10)
                {
                    status = "Waiting List";
                }
                else if (item.attend_status == -1)
                {
                    status = "Cancelled";
                }

                dataRow.CreateCell(7).SetCellValue(status);

            }

            //Generate Point History worksheet
            ISheet point_history_ws = workbook.CreateSheet("Point History");


            int rowIndex_point_history = 0;

            IRow header_point_history = point_history_ws.CreateRow(rowIndex_point_history++);


            header_point_history.CreateCell(0).SetCellValue("ID");
            header_point_history.CreateCell(1).SetCellValue("Point");
            header_point_history.CreateCell(2).SetCellValue("Description");
            header_point_history.CreateCell(3).SetCellValue("Type");
            header_point_history.CreateCell(4).SetCellValue("Record ID");
            header_point_history.CreateCell(5).SetCellValue("Record Datetime");
            header_point_history.CreateCell(6).SetCellValue("Point Cycle ID");


            foreach (var item in lst_point_history)
            {
                IRow dataRow = point_history_ws.CreateRow(rowIndex_point_history++);
                dataRow.CreateCell(0).SetCellValue(item.id);
                dataRow.CreateCell(1).SetCellValue(item.point);
                dataRow.CreateCell(2).SetCellValue(item.description);
                dataRow.CreateCell(3).SetCellValue(item.related_table);
                dataRow.CreateCell(4).SetCellValue(item.record_id.HasValue ? item.record_id.ToString() : "");
                dataRow.CreateCell(5).SetCellValue(item.record_datetime.ToString("yyyy-MM-dd HH:mm:ss"));
                dataRow.CreateCell(6).SetCellValue(item.point_cycle_id.HasValue ? item.point_cycle_id.ToString(): "");

            }

            //Generate Point Cycle worksheet
            ISheet point_cycle_ws = workbook.CreateSheet("Point Cycle");


            int rowIndex_point_cycle = 0;

            IRow header_point_cycle = point_cycle_ws.CreateRow(rowIndex_point_cycle++);


            header_point_cycle.CreateCell(0).SetCellValue("ID");
            header_point_cycle.CreateCell(1).SetCellValue("Start Date");
            header_point_cycle.CreateCell(2).SetCellValue("End Date");
            header_point_cycle.CreateCell(3).SetCellValue("Status");


            foreach (var item in lst_point_cycle)
            {
                IRow dataRow = point_cycle_ws.CreateRow(rowIndex_point_cycle++);
                dataRow.CreateCell(0).SetCellValue(item.id);
                dataRow.CreateCell(1).SetCellValue(item.start_date.ToString("yyyy-MM-dd HH:mm:ss"));
                dataRow.CreateCell(2).SetCellValue(item.end_date.ToString("yyyy-MM-dd HH:mm:ss"));
                dataRow.CreateCell(3).SetCellValue(item.status);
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
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "offer_reg_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx");
        }

    }
}

