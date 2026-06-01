using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.Table;
using CLubsCRM.Repository.Repository;
using ClubsData.Repository.Repository;

namespace ClubsCRM.Services
{
    public class ReportServices
    {
        private EventOfferRepository _event_offer_repository;
        private ProductRegReportRepository _product_reg_report_repository;
        private RedeemReportRepository _redeem_report_repository;
        private PointLogReportRepository _point_log_report_repository;
        private ClubsData.Repository.Repository.DataTableRepository _datatable_repository;

        public ReportServices()
        {
            this._product_reg_report_repository = new ProductRegReportRepository();
            this._redeem_report_repository = new RedeemReportRepository();
            this._point_log_report_repository = new PointLogReportRepository();
            this._event_offer_repository = new EventOfferRepository();
            this._datatable_repository = new ClubsData.Repository.Repository.DataTableRepository();
        }


        public DataTable GetProductRegistrationsDataTest(int event_id, string start_date, string end_date)
        {
            try
            {
                DataTable dt = new DataTable();

                //string whereSQL = "";


                //    whereSQL = @"   AND (ue.f21 IS NULL OR (
                //                (ue.f1 IS NULL OR ue.f1 = '' OR ue.f1 = '0') AND
                //                (ue.f2 IS NULL OR ue.f2 = '' OR ue.f2 = '0') AND
                //                (ue.f3 IS NULL OR ue.f3 = '' OR ue.f3 = '0') AND
                //                (ue.f4 IS NULL OR ue.f4 = '' OR ue.f4 = '0') AND
                //                (ue.f5 IS NULL OR ue.f5 = '' OR ue.f5 = '0') AND
                //                (ue.f6 IS NULL OR ue.f6 = '' OR ue.f6 = '0') AND
                //                (ue.f7 IS NULL OR ue.f7 = '' OR ue.f7 = '0') AND
                //                (ue.f8 IS NULL OR ue.f8 = '' OR ue.f8 = '0') AND
                //                (ue.f9 IS NULL OR ue.f9 = '' OR ue.f9 = '0') AND
                //                (ue.f10 IS NULL OR ue.f10 = '' OR ue.f10 = '0') AND
                //                (ue.f11 IS NULL OR ue.f11 = '' OR ue.f11 = '0') AND
                //                (ue.f12 IS NULL OR ue.f12 = '' OR ue.f12 = '0') AND
                //                (ue.f13 IS NULL OR ue.f13 = '' OR ue.f13 = '0') AND
                //                (ue.f14 IS NULL OR ue.f14 = '' OR ue.f14 = '0') AND
                //                (ue.f15 IS NULL OR ue.f15 = '' OR ue.f15 = '0') AND
                //                (ue.f16 IS NULL OR ue.f16 = '' OR ue.f16 = '0') AND
                //                (ue.f22 IS NULL OR ue.f22 = '' OR ue.f22 = '0') AND
                //                (ue.f23 IS NULL OR ue.f23 = '' OR ue.f23 = '0') AND
                //                (ue.f24 IS NULL OR ue.f24 = '' OR ue.f24 = '0') AND
                //                (ue.f26 IS NULL OR ue.f26 = '' OR ue.f26 = '0') AND
                //                (ue.f27 IS NULL OR ue.f27 = '' OR ue.f27 = '0') AND
                //                (ue.f28 IS NULL OR ue.f28 = '' OR ue.f28 = '0') AND
                //                (ue.f29 IS NULL OR ue.f29 = '' OR ue.f29 = '0') AND
                //                (ue.f30 IS NULL OR ue.f30 = '' OR ue.f30 = '0') AND
                //                (ue.f31 IS NULL OR ue.f31 = '' OR ue.f31 = '0') AND
                //                (ue.f32 IS NULL OR ue.f32 = '' OR ue.f32 = '0') AND
                //                (ue.f33 IS NULL OR ue.f33 = '' OR ue.f33 = '0') AND
                //                (ue.f34 IS NULL OR ue.f34 = '' OR ue.f34 = '0') AND
                //                (ue.f37 IS NULL OR ue.f37 = '' OR ue.f37 = '0') AND
                //                (ue.f39 IS NULL OR ue.f39 = '' OR ue.f39 = '0') AND
                //                (ue.f40 IS NULL OR ue.f40 = '' OR ue.f40 = '0') AND
                //                (ue.f41 IS NULL OR ue.f41 = '' OR ue.f41 = '0') AND
                //                (ue.f42 IS NULL OR ue.f42 = '' OR ue.f42 = '0') AND
                //                (ue.f43 IS NULL OR ue.f43 = '' OR ue.f43 = '0') AND
                //                (ue.f44 IS NULL OR ue.f44 = '' OR ue.f44 = '0') AND
                //                (ue.f45 IS NULL OR ue.f45 = '' OR ue.f45 = '0') AND
                //                (ue.f46 IS NULL OR ue.f46 = '' OR ue.f46 = '0') AND
                //                (ue.f47 IS NULL OR ue.f47 = '' OR ue.f47 = '0') AND
                //                (ue.f48 IS NULL OR ue.f48 = '' OR ue.f48 = '0') AND
                //                (ue.f49 IS NULL OR ue.f49 = '' OR ue.f49 = '0') AND
                //                (ue.f50 IS NULL OR ue.f50 = '' OR ue.f50 = '0') AND
                //                (ue.f51 IS NULL OR ue.f51 = '' OR ue.f51 = '0') AND
                //                (ue.f52 IS NULL OR ue.f52 = '' OR ue.f52 = '0') AND
                //                (ue.f53 IS NULL OR ue.f53 = '' OR ue.f53 = '0') AND
                //                (ue.f54 IS NULL OR ue.f54 = '' OR ue.f54 = '0') AND
                //                (ue.f55 IS NULL OR ue.f55 = '' OR ue.f55 = '0') AND
                //                (ue.f56 IS NULL OR ue.f56 = '' OR ue.f56 = '0') AND
                //                (ue.f57 IS NULL OR ue.f57 = '' OR ue.f57 = '0') AND
                //                (ue.f58 IS NULL OR ue.f58 = '' OR ue.f58 = '0') AND
                //                (ue.f59 IS NULL OR ue.f59 = '' OR ue.f59 = '0') AND
                //                (ue.f60 IS NULL OR ue.f60 = '' OR ue.f60 = '0'))) ";



                //    whereSQL = whereSQL + " and pr.status = 0";

                //List<rpt_ProductRegistration> lst_workshop_detail = new List<rpt_ProductRegistration>();
                //string sql = @"select pr.id,model_name,model_code,serial_number,purchase_date,pr.record_datetime from ProductRegistration pr 
                //                left join USerEvent ue on pr.id = ue.f21
                //                where pr.record_datetime between '" + start_date + "' AND '" + end_date + "' " + whereSQL;



                string sql_offer_field = "";
                string sql_offer_name = "";
                string sql_where = "";
                List<EventOfferList> lst_event_offer = _event_offer_repository.GetEventOfferListByEventId(event_id);

                //event_id = 1223;
                //start_date = "2020-05-19";
                //end_date = "2020-05-20";

                foreach (EventOfferList item in lst_event_offer)
                {
                    if (item.type != 4)
                    {
                        sql_offer_field = sql_offer_field + ",u." + item.offer_field + ",u." + item.pick_up_field;

                        if (item.type == 3 || item.type == 5)
                        {
                            sql_offer_name = sql_offer_name + "CASE WHEN " + item.offer_field + " = '1' THEN 1 ELSE 0 END AS " + item.offer_code + "," +
                                             "CASE WHEN " + item.offer_field + " = '1' THEN CASE WHEN " + item.pick_up_field + " = '2' OR " + item.pick_up_field + " = '1' THEN 'Sent' ELSE 'Unsent' END END AS " + item.offer_code + "RedemptionLetter,";
                        }
                        else if (item.type == 6 || item.type == 7)
                        {
                            sql_offer_name = sql_offer_name + "CASE WHEN " + item.offer_field + " <> '' OR " + item.offer_field + " IS NOT NULL THEN " + item.offer_field + " ELSE '0' END AS " + item.offer_code + "," +
                                             "CASE WHEN " + item.offer_field + " <> '' OR " + item.offer_field + " IS NOT NULL THEN CASE WHEN " + item.pick_up_field + " = '2' OR " + item.pick_up_field + " = '1' THEN 'Sent' ELSE 'Unsent' END END AS " + item.offer_code + "RedemptionLetter,";
                        }
                        else if (item.type == 1)
                        {
                            sql_offer_name = sql_offer_name + "CASE WHEN " + item.offer_field + " IN('1') THEN 1 ELSE 0 END AS " + item.offer_code + ", " +
                                             "CASE WHEN " + item.offer_field + " IN('1') THEN CASE WHEN " + item.pick_up_field + " = '2' THEN 'Used' ELSE 'Available' END END AS " + item.offer_code + "Status, " +
                                             "CASE WHEN " + item.offer_field + " IN('1') THEN CASE WHEN " + item.pick_up_field + " = '2' OR " + item.pick_up_field + " = '1' THEN 'Sent' ELSE 'Unsent' END END AS " + item.offer_code + "RedemptionLetter, " +
                                             "CASE WHEN " + item.offer_field + " IN('1') THEN RedemptionCenter ELSE NULL END AS " + item.offer_code + "RedemptionCenter,";
                        }
                        else if (item.type == 2)
                        {
                            sql_offer_name = sql_offer_name + "CASE WHEN " + item.offer_field + " IN('1', '2', '3') THEN 1 ELSE 0 END AS " + item.offer_code + ", " +
                                             "CASE WHEN " + item.offer_field + " = '1' THEN 'Bora Purple' WHEN " + item.offer_field + " = '2' THEN 'Graphite' WHEN " + item.offer_field + " = '3' THEN 'White' ELSE '' END AS " + item.offer_code + "Color, " +
                                             "CASE WHEN " + item.offer_field + " IN('1', '2', '3') THEN CASE WHEN " + item.pick_up_field + " = '2' THEN 'Used' ELSE 'Available' END END AS " + item.offer_code + "Status, " +
                                             "CASE WHEN " + item.offer_field + " IN('1', '2', '3') THEN CASE WHEN " + item.pick_up_field + " = '1' OR " + item.pick_up_field + " = '2' THEN 'Sent' ELSE 'Unsent' END END AS " + item.offer_code + "RedemptionLetter, " +
                                             "CASE WHEN " + item.offer_field + " IN('1','2','3') THEN  RedemptionCenter ELSE NULL END AS " + item.offer_code + "RedemptionCenter,";
                        }

                        sql_where = sql_where + "(u." + item.offer_field + " <> '' AND u." + item.offer_field + " <> '0' AND u." + item.offer_field + " IS NOT NULL) OR";
                    }
                }

                string sql = @"select * from (select ROW_NUMBER() over(partition by SerialNumber  order by RecordDateTime desc,ApprovalDate desc) as rowindex,* from (
                            SELECT ProductID, RecordDateTime, SerialNumber, ModelName, ModelCode, purchase_date, StatusoftheCase, ApprovedBy, ApprovalDate, remark, PurchaseChannel, PurchaseRegion, name, phone, email, CASE WHEN NewUsers = 'New Member' OR
                             NewUsers = 'Guest' THEN MobileType ELSE '' END AS MobileType, CASE WHEN NewUsers = 'New Member' OR
                             NewUsers = 'Guest' THEN MobileCode ELSE '' END AS MobileCode, NewUsers, Marketing, Language, IsSes, " + sql_offer_name +
                            @"RegistrantSurname, RegistrantFirstname, HKID, RegCountBySerialNo
                            FROM(SELECT p.id AS ProductID, p.record_datetime AS RecordDateTime, p.serial_number AS SerialNumber, p.model_name AS ModelName, p.model_code AS ModelCode, p.status AS StatusoftheCase, (select username from systemUser where id = r.lastModifiedBy) as ApprovedBy, r.lastModifiedTime AS ApprovalDate, r.remark, 
                            c.title_tc AS PurchaseChannel, n.name, n.f14 AS phone, u.f36, n.email, m.MobileType, p.point_gain, m.MobileCode, n.f29 AS Language, p.status, 
                            CASE WHEN(D.user_email = N.email AND DATEDIFF(day, us.record_datetime, p.record_datetime) = 0) THEN 'New Member' WHEN p.sua_id LIKE '397%' THEN 'Guest' ELSE 'Existing Member' END AS NewUsers, p.purchase_date, 
                            CASE WHEN c.district = 'MC' THEN c.district ELSE 'hk' END AS PurchaseRegion,
                            CASE WHEN u.f36 <> '' THEN u.f36 ELSE 'Online' END AS IsSes, CASE WHEN n.f30 = '1' THEN 'Opt-in' ELSE 'Opt-out' END AS Marketing, " + sql_offer_field.Substring(1) +
                            @",CASE WHEN u.f36 IS NOT NULL AND u.f17 IS NULL THEN (select top 1 ISNULL(address_tc,u.f36) from location l left join sesUser su on l.id = su.location_id where su.Username = u.f36) WHEN u.f17 IS NOT NULL THEN u.f38 ELSE NULL END AS RedemptionCenter 
                                ,PRI.LastName AS RegistrantSurname, PRI.FirstName AS RegistrantFirstname, PRI.HKID,
                                (SELECT COUNT(1) AS Expr1
                                FROM dbo.UserEvent
                                WHERE(f19 = u.f19)) AS RegCountBySerialNo
                            FROM dbo.ProductRegistration AS p INNER JOIN
                            dbo.UserEvent AS u ON p.id = u.f21 INNER JOIN
                            dbo.NonUserRegistration AS n ON n.product_registration_id = p.id INNER JOIN
                            dbo.Channel AS c ON p.channel_id = c.id LEFT OUTER JOIN
                            dbo.RegistrationApproveRecord AS r ON p.id = r.product_registration_id LEFT OUTER JOIN
                            dbo.MobileTypeRecord AS m ON m.UserEmail = n.email INNER JOIN
                            dbo.[user] AS us ON us.sua_id = u.sua_id LEFT OUTER JOIN
                            dbo.DATA_userDecrypt AS D ON D.sua_id = us.sua_id LEFT OUTER JOIN
                            dbo.ProductRegInfo AS PRI ON PRI.pro_reg_id = p.id
                            WHERE u.event_id = '" + event_id + "' AND u.f18 = '1' AND p.record_datetime BETWEEN '" + start_date + "' AND '" + end_date + "' AND (" + sql_where.Substring(0, sql_where.Length - 2) + ")) AS T ) a) as t where t.rowindex = 1";

                dt = _datatable_repository.GetDataTableFromDbConnection(sql);

                //return dt.Rows.Count.ToString();
                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public DataTable GetOfferRegReportByEventId(int event_id, string start_date, string end_date)
        {
            try
            {

                DataTable dt = new DataTable();
                string sql_offer_field = "";
                string sql_offer_name = "";
                string sql_where = "";
                List<EventOfferList> lst_event_offer = _event_offer_repository.GetEventOfferListByEventId(event_id);

                //event_id = 1223;
                //start_date = "2020-05-19";
                //end_date = "2020-05-20";

                foreach (EventOfferList item in lst_event_offer)
                {
                    sql_offer_field = sql_offer_field + ",u." + item.offer_field + ",u." + item.pick_up_field;

                    if (item.type != 4)
                    {

                        if (item.type == 3 || item.type == 5)
                        {
                            sql_offer_name = sql_offer_name + "CASE WHEN " + item.offer_field + " = '1' THEN 1 ELSE 0 END AS " + item.offer_code + "," +
                                             "CASE WHEN " + item.offer_field + " = '1' THEN CASE WHEN " + item.pick_up_field + " = '2' OR " + item.pick_up_field + " = '1' THEN 'Sent' ELSE 'Unsent' END END AS " + item.offer_code + "RedemptionLetter,";
                        }
                        else if (item.type == 6 || item.type == 7)
                        {
                            sql_offer_name = sql_offer_name + "CASE WHEN " + item.offer_field + " <> '' OR " + item.offer_field + " IS NOT NULL THEN " + item.offer_field + " ELSE '0' END AS " + item.offer_code + "," +
                                             "CASE WHEN " + item.offer_field + " <> '' OR " + item.offer_field + " IS NOT NULL THEN CASE WHEN " + item.pick_up_field + " = '2' OR " + item.pick_up_field + " = '1' THEN 'Sent' ELSE 'Unsent' END END AS " + item.offer_code + "RedemptionLetter,";
                        }
                        else if (item.type == 1)
                        {
                            sql_offer_name = sql_offer_name + "CASE WHEN " + item.offer_field + " IN('1') THEN 1 ELSE 0 END AS " + item.offer_code + ", " +
                                             "CASE WHEN " + item.offer_field + " IN('1') THEN CASE WHEN " + item.pick_up_field + " = '2' THEN 'Used' ELSE 'Available' END END AS " + item.offer_code + "Status, " +
                                             "CASE WHEN " + item.offer_field + " IN('1') THEN CASE WHEN " + item.pick_up_field + " = '2' OR " + item.pick_up_field + " = '1' THEN 'Sent' ELSE 'Unsent' END END AS " + item.offer_code + "RedemptionLetter, " +
                                             "CASE WHEN " + item.offer_field + " IN('1') THEN RedemptionCenter ELSE NULL END AS " + item.offer_code + "RedemptionCenter,";
                        }
                        else if (item.type == 2)
                        {
                            sql_offer_name = sql_offer_name + "CASE WHEN " + item.offer_field + " IN('1', '2', '3') THEN 1 ELSE 0 END AS " + item.offer_code + ", " +
                                             "CASE WHEN " + item.offer_field + " = '1' THEN 'Bora Purple' WHEN " + item.offer_field + " = '2' THEN 'Graphite' WHEN " + item.offer_field + " = '3' THEN 'White' ELSE '' END AS " + item.offer_code + "Color, " +
                                             "CASE WHEN " + item.offer_field + " IN('1', '2', '3') THEN CASE WHEN " + item.pick_up_field + " = '2' THEN 'Used' ELSE 'Available' END END AS " + item.offer_code + "Status, " +
                                             "CASE WHEN " + item.offer_field + " IN('1', '2', '3') THEN CASE WHEN " + item.pick_up_field + " = '1' OR " + item.pick_up_field + " = '2' THEN 'Sent' ELSE 'Unsent' END END AS " + item.offer_code + "RedemptionLetter, " +
                                             "CASE WHEN " + item.offer_field + " IN('1','2','3') THEN  RedemptionCenter ELSE NULL END AS " + item.offer_code + "RedemptionCenter,";
                        }

                        sql_where = sql_where + "(u." + item.offer_field + " <> '' AND u." + item.offer_field + " <> '0' AND u." + item.offer_field + " IS NOT NULL) OR";
                    }
                    else if (item.type == 4)
                    {
                        sql_offer_name = sql_offer_name + item.offer_field + " As PreOrderCode,";
                    }
                }

                string sql = @"select * from (select ROW_NUMBER() over(partition by SerialNumber  order by RegistrationDateTime desc,ApprovalDate desc) as rowindex,* from (
                            SELECT ProductID,RegistrationDateTime, SerialNumber, ModelName, ModelCode, (CONVERT(VARCHAR(10), purchase_date, 103)) as purchase_date, StatusoftheCase, ApprovedBy, ApprovalDate, remark, PurchaseChannel, PurchaseRegion, name, phone, email, CASE WHEN NewUsers = 'New Member' OR
                             NewUsers = 'Guest' THEN MobileType ELSE '' END AS MobileType, CASE WHEN NewUsers = 'New Member' OR
                             NewUsers = 'Guest' THEN MobileCode ELSE '' END AS MobileCode, NewUsers, Marketing, Language, IsSes, " + sql_offer_name +
                            @"RegistrantSurname, RegistrantFirstname, HKID, RegCountBySerialNo
                            FROM(SELECT p.id AS ProductID, p.record_datetime AS RegistrationDateTime, p.serial_number AS SerialNumber, p.model_name AS ModelName, p.model_code AS ModelCode, p.status AS StatusoftheCase, (select username from systemUser where id = r.lastModifiedBy) as ApprovedBy, r.lastModifiedTime AS ApprovalDate, r.remark, 
                            c.title_tc AS PurchaseChannel, n.name, n.f14 AS phone, u.f36, n.email, m.MobileType, p.point_gain, m.MobileCode, n.f29 AS Language, p.status, 
                            CASE WHEN(us.sua_id = N.sua_id AND DATEDIFF(day, us.record_datetime, p.record_datetime) = 0) THEN 'New Member' WHEN p.sua_id LIKE '397%' THEN 'Guest' ELSE 'Existing Member' END AS NewUsers, p.purchase_date, 
                            CASE WHEN c.district = 'MC' THEN c.district ELSE 'hk' END AS PurchaseRegion,
                            CASE WHEN u.f36 <> '' THEN u.f36 ELSE 'Online' END AS IsSes, CASE WHEN n.f30 = '1' THEN 'Opt-in' ELSE 'Opt-out' END AS Marketing, " + sql_offer_field.Substring(1) +
                            @",CASE WHEN u.f36 IS NOT NULL AND u.f17 IS NULL THEN (select top 1 ISNULL(address_tc,u.f36) from location l left join sesUser su on l.id = su.location_id where su.Username = u.f36) WHEN u.f17 IS NOT NULL THEN u.f38 ELSE NULL END AS RedemptionCenter 
                                ,PRI.LastName AS RegistrantSurname, PRI.FirstName AS RegistrantFirstname, PRI.HKID,
                                (SELECT COUNT(1) AS Expr1
                                FROM dbo.UserEvent
                                WHERE(f19 = u.f19)) AS RegCountBySerialNo
                            FROM dbo.ProductRegistration AS p INNER JOIN
                            dbo.UserEvent AS u ON p.id = u.f21 INNER JOIN
                            dbo.NonUserRegistration AS n ON n.product_registration_id = p.id INNER JOIN
                            dbo.Channel AS c ON p.channel_id = c.id LEFT OUTER JOIN
                            dbo.RegistrationApproveRecord AS r ON p.id = r.product_registration_id LEFT OUTER JOIN
                            dbo.MobileTypeRecord AS m ON m.UserEmail = n.email INNER JOIN
                            dbo.[user] AS us ON us.sua_id = u.sua_id LEFT OUTER JOIN
                            dbo.ProductRegInfo AS PRI ON PRI.pro_reg_id = p.id
                            WHERE u.event_id = '" + event_id + "' AND u.f18 = '1' AND p.record_datetime BETWEEN '" + start_date + "' AND '" + end_date + "' AND (" + sql_where.Substring(0, sql_where.Length - 2) + ")) AS T ) a) as t where t.rowindex = 1";

                dt = _datatable_repository.GetDataTableFromDbConnection(sql);

                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }


        }

        public DataTable ExportRewardConversion(string start_date, string end_date)
        {
            try
            {

                DataTable dt = new DataTable();


                string sql = @"select email,first_name,last_name,point,related_table,ph.record_datetime,remarks from PointHistory ph left join [User] u on ph.sua_id = u.sua_id where related_table in ('redeem_reward_old_point','redeem_reward_point') and record_dateime BETWEEN '" + start_date + "' AND '" + end_date + "'";

                dt = _datatable_repository.GetDataTableFromDbConnection(sql);

                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public string TestGetProductRegistrationsData(string start_date, string end_date)
        {
            return _product_reg_report_repository.TestGetProductRegistration(start_date, end_date);
        }


        public List<rpt_ProductRegistration> GetProductRegistrationsData(string start_date, string end_date)
        {
            return _product_reg_report_repository.GetProductRegistration(start_date, end_date);
        }

        public string GetProductRegistrationsDataTest(string start_date, string end_date)
        {
            return _product_reg_report_repository.GetProductRegistrationTest(start_date, end_date);
        }

        public List<rpt_RedeemRecord> GetRedeemRecord(string start_date, string end_date)
        {
            return _redeem_report_repository.GetRedeemRecord(start_date, end_date);
        }

        public List<php_ecoupon_code> GetCouponRecord(string start_date, string end_date,string type)
        {
            return _redeem_report_repository.GetCouponRecord(start_date, end_date,type);
        }

        public List<rpt_oldPointExpire> GetoldExpirePoint(string start_date, string end_date)
        {
            return _point_log_report_repository.GetOldPointExpire(start_date, end_date);
        }

        public List<rpt_ClubsPointProductReg> GetProductRegistrationByApproveDate(string start_date, string end_date)
        {
            return _product_reg_report_repository.GetProductRegistrationByApproveDate(start_date, end_date);
        }

        public List<PointHistory> GetPointHistoryLog(string start_date, string end_date)
        {
            return _point_log_report_repository.GetPointHistory(start_date, end_date);
        }
    }
}
