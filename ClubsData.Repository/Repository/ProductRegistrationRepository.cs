using ClubsCRM.Model.Model.Report;
using ClubsCRM.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsData.Repository.Repository
{
    public class ProductRegReportRepository
    {
        protected readonly dbContext c;
        public ProductRegReportRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public string TestGetProductRegistration(string start_date, string end_date)
        {          
            try
            {              
                List<rpt_ProductRegistration> lst_product_reg = new List<rpt_ProductRegistration>();
                string sql = @"select p.*,c.title_tc as channel,r.LastModifiedTime as approve_datetime,'' as FromSES from ProductRegistration p inner join Channel c on p.channel_id = c.id " +
                              " left join (select product_registration_id,MAX(LastModifiedTime) as LastModifiedTime " +
                              " from RegistrationApproveRecord group by product_registration_id) r on r.product_registration_id = p.id" +
                              " where p.record_datetime >= @start_date and p.record_datetime <= @end_date";
                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date)
                };
                lst_product_reg = c.Database.SqlQuery<rpt_ProductRegistration>(sql, @params).ToList();

                return sql;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        public List<rpt_ProductRegistration> GetProductRegistration(string start_date, string end_date)
        {

            try
            {
                List<rpt_ProductRegistration> lst_product_reg = new List<rpt_ProductRegistration>();
                string sql = @"select p.*,c.title_tc as channel,r.LastModifiedTime as approve_datetime, CASE WHEN is_pointgain = 1 THEN 'Y' ELSE 'N' END as FromSES,pr.remarks  from ProductRegistration p inner join Channel c on p.channel_id = c.id " +
                              " left join OfferRedemption_customer_imei i on p.serial_number = i.imei and i.is_deleted = 0" +
                              " left join (select product_registration_id,MAX(LastModifiedTime) as LastModifiedTime " +
                              " from RegistrationApproveRecord group by product_registration_id) r on r.product_registration_id = p.id" +
                              " OUTER APPLY (SELECT TOP 1 *FROM   ProductRegistrationRemarks WHERE  pro_reg_id = p.id) AS pr " +
                              " where p.record_datetime >= @start_date and p.record_datetime <= @end_date";
                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date)
                };
                lst_product_reg = c.Database.SqlQuery<rpt_ProductRegistration>(sql, @params).ToList();

                return lst_product_reg;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public string GetProductRegistrationTest(string start_date, string end_date)
        {
            //product_offer 100 = all product registration, 0 = no offer , 1 = have offer
            try
            {

                List<rpt_ProductRegistration> lst_product_reg = new List<rpt_ProductRegistration>();
                string sql = @"select p.*,c.title_tc as channel,r.LastModifiedTime as approve_datetime from ProductRegistration p inner join Channel c on p.channel_id = c.id " +
                              "left join (select product_registration_id,MAX(LastModifiedTime) as LastModifiedTime from RegistrationApproveRecord group by product_registration_id) r on r.product_registration_id = p.id" +
                              " where p.record_datetime >= @start_date and p.record_datetime <= @end_date";
                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date)
                };
                lst_product_reg = c.Database.SqlQuery<rpt_ProductRegistration>(sql, @params).ToList();

                return sql;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }



        //public List<rpt_PointExpire> GetPointExpireByDate(string start_date, string end_date)
        //{

        //    //product_offer 100 = all product registration, 0 = no offer , 1 = have offer
        //    try
        //    {

        //        List<rpt_PointExpire> lst_point_expire = new List<rpt_PointExpire>();
        //        string sql = @"  select * from PointHistory  
        //                         where record_datetime >= @start_date and record_datetime <= @end_date and point < 0 
        //                         and description like '%expire%' and sua_id <> '397dc33aa3b9a04dc6fcbaccf1c26905'
        //                     ";
        //        var @params = new[]{
        //           new SqlParameter("@start_date", start_date),
        //           new SqlParameter("@end_date", end_date)
        //        };
        //        lst_point_expire = c.Database.SqlQuery<rpt_PointExpire>(sql, @params).ToList();

        //        return lst_point_expire;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}
        public List<rpt_ClubsPointProductReg> GetProductRegistrationByApproveDate(string start_date, string end_date)
        { 
        
            //product_offer 100 = all product registration, 0 = no offer , 1 = have offer
            try
            {

                List<rpt_ClubsPointProductReg> lst_product_reg = new List<rpt_ClubsPointProductReg>();
                string sql = @" select
                             pr.sua_id,model_name,model_code,purchase_date,record_datetime as product_regdate,purchase_price,point_gain,serial_number,title_tc,pr.status 
                             from ProductRegistration pr
                             inner join Channel c on pr.channel_id = c.id
                             inner join RegistrationApproveRecord a on pr.id = a.product_registration_id
                             where a.lastModifiedTime >= @start_date and a.lastModifiedTime < @end_date and pr.status = 1 and a.status = 1
                             ";
                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date)
                };
                lst_product_reg = c.Database.SqlQuery<rpt_ClubsPointProductReg>(sql, @params).ToList();

                return lst_product_reg;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<rpt_ClubsPointProductReg> GetPointExpirt(string start_date, string end_date)
        {

            //product_offer 100 = all product registration, 0 = no offer , 1 = have offer
            try
            {

                List<rpt_ClubsPointProductReg> lst_product_reg = new List<rpt_ClubsPointProductReg>();
                string sql = @" select * from PointHistory where record_datetime >= @start_date and record_datetime <= @end_date";
                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date)
                };
                lst_product_reg = c.Database.SqlQuery<rpt_ClubsPointProductReg>(sql, @params).ToList();

                return lst_product_reg;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public string GetProductRegistrationTest(string start_date, string end_date, int status, int product_offer)
        {
            //product_offer 100 = all product registration, 0 = no offer , 1 = have offer
            try
            {
                string whereSQL = "";

                if (product_offer == 0)
                {
                    whereSQL = @"   AND (ue.f21 IS NULL OR (
                                (ue.f1 IS NULL OR ue.f1 = '' OR ue.f1 = '0') AND
                                (ue.f2 IS NULL OR ue.f2 = '' OR ue.f2 = '0') AND
                                (ue.f3 IS NULL OR ue.f3 = '' OR ue.f3 = '0') AND
                                (ue.f4 IS NULL OR ue.f4 = '' OR ue.f4 = '0') AND
                                (ue.f5 IS NULL OR ue.f5 = '' OR ue.f5 = '0') AND
                                (ue.f6 IS NULL OR ue.f6 = '' OR ue.f6 = '0') AND
                                (ue.f7 IS NULL OR ue.f7 = '' OR ue.f7 = '0') AND
                                (ue.f8 IS NULL OR ue.f8 = '' OR ue.f8 = '0') AND
                                (ue.f9 IS NULL OR ue.f9 = '' OR ue.f9 = '0') AND
                                (ue.f10 IS NULL OR ue.f10 = '' OR ue.f10 = '0') AND
                                (ue.f11 IS NULL OR ue.f11 = '' OR ue.f11 = '0') AND
                                (ue.f12 IS NULL OR ue.f12 = '' OR ue.f12 = '0') AND
                                (ue.f13 IS NULL OR ue.f13 = '' OR ue.f13 = '0') AND
                                (ue.f14 IS NULL OR ue.f14 = '' OR ue.f14 = '0') AND
                                (ue.f15 IS NULL OR ue.f15 = '' OR ue.f15 = '0') AND
                                (ue.f16 IS NULL OR ue.f16 = '' OR ue.f16 = '0') AND
                                (ue.f22 IS NULL OR ue.f22 = '' OR ue.f22 = '0') AND
                                (ue.f23 IS NULL OR ue.f23 = '' OR ue.f23 = '0') AND
                                (ue.f24 IS NULL OR ue.f24 = '' OR ue.f24 = '0') AND
                                (ue.f26 IS NULL OR ue.f26 = '' OR ue.f26 = '0') AND
                                (ue.f27 IS NULL OR ue.f27 = '' OR ue.f27 = '0') AND
                                (ue.f28 IS NULL OR ue.f28 = '' OR ue.f28 = '0') AND
                                (ue.f29 IS NULL OR ue.f29 = '' OR ue.f29 = '0') AND
                                (ue.f30 IS NULL OR ue.f30 = '' OR ue.f30 = '0') AND
                                (ue.f31 IS NULL OR ue.f31 = '' OR ue.f31 = '0') AND
                                (ue.f32 IS NULL OR ue.f32 = '' OR ue.f32 = '0') AND
                                (ue.f33 IS NULL OR ue.f33 = '' OR ue.f33 = '0') AND
                                (ue.f34 IS NULL OR ue.f34 = '' OR ue.f34 = '0') AND
                                (ue.f37 IS NULL OR ue.f37 = '' OR ue.f37 = '0') AND
                                (ue.f39 IS NULL OR ue.f39 = '' OR ue.f39 = '0') AND
                                (ue.f40 IS NULL OR ue.f40 = '' OR ue.f40 = '0') AND
                                (ue.f41 IS NULL OR ue.f41 = '' OR ue.f41 = '0') AND
                                (ue.f42 IS NULL OR ue.f42 = '' OR ue.f42 = '0') AND
                                (ue.f43 IS NULL OR ue.f43 = '' OR ue.f43 = '0') AND
                                (ue.f44 IS NULL OR ue.f44 = '' OR ue.f44 = '0') AND
                                (ue.f45 IS NULL OR ue.f45 = '' OR ue.f45 = '0') AND
                                (ue.f46 IS NULL OR ue.f46 = '' OR ue.f46 = '0') AND
                                (ue.f47 IS NULL OR ue.f47 = '' OR ue.f47 = '0') AND
                                (ue.f48 IS NULL OR ue.f48 = '' OR ue.f48 = '0') AND
                                (ue.f49 IS NULL OR ue.f49 = '' OR ue.f49 = '0') AND
                                (ue.f50 IS NULL OR ue.f50 = '' OR ue.f50 = '0') AND
                                (ue.f51 IS NULL OR ue.f51 = '' OR ue.f51 = '0') AND
                                (ue.f52 IS NULL OR ue.f52 = '' OR ue.f52 = '0') AND
                                (ue.f53 IS NULL OR ue.f53 = '' OR ue.f53 = '0') AND
                                (ue.f54 IS NULL OR ue.f54 = '' OR ue.f54 = '0') AND
                                (ue.f55 IS NULL OR ue.f55 = '' OR ue.f55 = '0') AND
                                (ue.f56 IS NULL OR ue.f56 = '' OR ue.f56 = '0') AND
                                (ue.f57 IS NULL OR ue.f57 = '' OR ue.f57 = '0') AND
                                (ue.f58 IS NULL OR ue.f58 = '' OR ue.f58 = '0') AND
                                (ue.f59 IS NULL OR ue.f59 = '' OR ue.f59 = '0') AND
                                (ue.f60 IS NULL OR ue.f60 = '' OR ue.f60 = '0'))) ";
                }

                if (status != 99)
                {
                    whereSQL = whereSQL + " and pr.status = @status";
                }
                List<rpt_ProductRegistration> lst_workshop_detail = new List<rpt_ProductRegistration>();
                string sql = @"select pr.id,model_name,model_code,serial_number,purchase_date,pr.record_datetime from ProductRegistration pr 
                                left join USerEvent ue on pr.id = ue.f21
                                where pr.record_datetime between @start_date AND @end_date " + whereSQL;
                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date),
                   new SqlParameter("@status", status)
                };
                lst_workshop_detail = c.Database.SqlQuery<rpt_ProductRegistration>(sql, @params).ToList();

                return sql;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //public DataTable GetRewardPointHistory(string start_date, string end_date)
        //{

        //}

        public DataTable OfferRegistrationData(int event_id, string sql)
        {
            DataTable dt = new DataTable();

            //string test = @"select * from (select ROW_NUMBER() over(partition by SerialNumber  order by RecordDateTime desc,ApprovalDate desc) as rowindex,* from (
            //                SELECT ProductID, RecordDateTime, SerialNumber, ModelName, ModelCode, purchase_date, StatusoftheCase, ApprovedBy, ApprovalDate, remark, PurchaseChannel, PurchaseRegion, name, phone, email, CASE WHEN NewUsers = 'New Member' OR
            //                 NewUsers = 'Guest' THEN MobileType ELSE '' END AS MobileType, CASE WHEN NewUsers = 'New Member' OR
            //                 NewUsers = 'Guest' THEN MobileCode ELSE '' END AS MobileCode, NewUsers, Marketing, f29 AS Language, IsSes, 
            //                ZFlip5SamsungCare, ZFlip5SamsungCareRedemptionLetter, ZFold5SamsungCare,ZFold5SamsungCareRedemptionLetter,
            //                ZFlip5SamsungCare498, ZFlip5SamsungCare498RedemptionLetter, ZFold5SamsungCare998, ZFold5SamsungCare998RedemptionLetter,
            //                ZFlip5TradeIn800, ZFlip5TradeIn800RedemptionLetter, ZFold5TradeIn800, ZFold5TradeIn800RedemptionLetter,
            //                ZFlip5DisneyPlus, ZFlip5DisneyPlusRedemptionLetter, ZFold5DisneyPlus, ZFold5DisneyPlusRedemptionLetter,
            //                ZFlip5Octupus200, ZFlip5Octupus200RedemptionLetter, ZFold5Octupus200, ZFold5Octupus200RedemptionLetter,
            //                RegistrantSurname, RegistrantFirstname, HKID, RegCountBySerialNo
            //                FROM(SELECT p.id AS ProductID, p.record_datetime AS RecordDateTime, p.serial_number AS SerialNumber, p.model_name AS ModelName, p.model_code AS ModelCode, p.status AS StatusoftheCase, (select username from systemUser where id = r.lastModifiedBy) as ApprovedBy, r.lastModifiedTime AS ApprovalDate, r.remark, 
            //                c.title_tc AS PurchaseChannel, n.name, n.f14 AS phone, u.f36, n.email, m.MobileType, p.point_gain, m.MobileCode, n.f29, p.status, 
            //                CASE WHEN(D.user_email = N.email AND DATEDIFF(day, us.record_datetime, p.record_datetime) = 0) THEN 'New Member' WHEN p.sua_id LIKE '397%' THEN 'Guest' ELSE 'Existing Member' END AS NewUsers, p.purchase_date, 
            //                CASE WHEN c.district = 'MC' THEN c.district ELSE 'hk' END AS PurchaseRegion,
            //                CASE WHEN u.f36 <> '' THEN u.f36 ELSE 'Online' END AS IsSes, CASE WHEN n.f30 = '1' THEN 'Opt-in' ELSE 'Opt-out' END AS Marketing, 
            //                CASE WHEN u.f1 = '1' THEN 1 ELSE 0 END AS ZFlip5SamsungCare,
            //                CASE WHEN u.f1 = '1' THEN CASE WHEN u.f2 = '2' OR u.f2 = '1' THEN 'Sent' ELSE 'Unsent' END END AS ZFlip5SamsungCareRedemptionLetter,
            //                CASE WHEN u.f3 = '1' THEN 1 ELSE 0 END AS ZFold5SamsungCare,
            //                CASE WHEN u.f3 = '1' THEN CASE WHEN u.f4 = '2' OR u.f4 = '1' THEN 'Sent' ELSE 'Unsent' END END AS ZFold5SamsungCareRedemptionLetter,
            //                CASE WHEN u.f5 = '1' THEN 1 ELSE 0 END AS ZFlip5SamsungCare498,
            //                CASE WHEN u.f5 = '1' THEN CASE WHEN u.f6 = '2' OR u.f6 = '1' THEN 'Sent' ELSE 'Unsent' END END AS ZFlip5SamsungCare498RedemptionLetter,
            //                CASE WHEN u.f7 = '1' THEN 1 ELSE 0 END AS ZFold5SamsungCare998,
            //                CASE WHEN u.f7 = '1' THEN CASE WHEN u.f8 = '2' OR u.f8 = '1' THEN 'Sent' ELSE 'Unsent' END END AS ZFold5SamsungCare998RedemptionLetter,
            //                CASE WHEN u.f9 = '1' THEN 1 ELSE 0 END AS ZFlip5TradeIn800,
            //                CASE WHEN u.f9 = '1' THEN CASE WHEN u.f10 = '2' OR u.f10 = '1' THEN 'Sent' ELSE 'Unsent' END END AS ZFlip5TradeIn800RedemptionLetter,
            //                CASE WHEN u.f11 = '1' THEN 1 ELSE 0 END AS ZFold5TradeIn800,
            //                CASE WHEN u.f11 = '1' THEN CASE WHEN u.f12 = '2' OR u.f12 = '1' THEN 'Sent' ELSE 'Unsent' END END AS ZFold5TradeIn800RedemptionLetter,
            //                CASE WHEN u.f13 = '1' THEN 1 ELSE 0 END AS ZFlip5DisneyPlus,
            //                CASE WHEN u.f13 = '1' THEN CASE WHEN u.f14 = '2' OR u.f14 = '1' THEN 'Sent' ELSE 'Unsent' END END AS ZFlip5DisneyPlusRedemptionLetter,
            //                CASE WHEN u.f15 = '1' THEN 1 ELSE 0 END AS ZFold5DisneyPlus,
            //                CASE WHEN u.f15 = '1' THEN CASE WHEN u.f16 = '2' OR u.f16 = '1' THEN 'Sent' ELSE 'Unsent' END END AS ZFold5DisneyPlusRedemptionLetter,
            //                CASE WHEN u.f22 <> '' OR u.f22 IS NOT NULL THEN u.f22 ELSE '0' END AS ZFlip5Octupus200,
            //                CASE WHEN u.f22 <> '' OR u.f22 IS NOT NULL THEN CASE WHEN u.f23 = '2' OR u.f23 = '1' THEN 'Sent' ELSE 'Unsent' END END AS ZFlip5Octupus200RedemptionLetter,
            //                CASE WHEN u.f26 <> '' OR u.f26 IS NOT NULL THEN u.f26 ELSE '0' END AS ZFold5Octupus200,
            //                CASE WHEN u.f26 <> '' OR u.f26 IS NOT NULL THEN CASE WHEN u.f27 = '2' OR u.f27 = '1' THEN 'Sent' ELSE 'Unsent' END END AS ZFold5Octupus200RedemptionLetter,
            //                PRI.LastName AS RegistrantSurname, PRI.FirstName AS RegistrantFirstname, PRI.HKID,
            //                    (SELECT COUNT(1) AS Expr1
            //                    FROM dbo.UserEvent
            //                    WHERE(f19 = u.f19)) AS RegCountBySerialNo
            //                FROM dbo.ProductRegistration AS p INNER JOIN
            //                dbo.UserEvent AS u ON p.id = u.f21 INNER JOIN
            //                dbo.NonUserRegistration AS n ON n.product_registration_id = p.id INNER JOIN
            //                dbo.Channel AS c ON p.channel_id = c.id LEFT OUTER JOIN
            //                dbo.RegistrationApproveRecord AS r ON p.id = r.product_registration_id LEFT OUTER JOIN
            //                dbo.MobileTypeRecord AS m ON m.UserEmail = n.email INNER JOIN
            //                dbo.[user] AS us ON us.sua_id = u.sua_id LEFT OUTER JOIN
            //                dbo.DATA_userDecrypt AS D ON D.sua_id = us.sua_id LEFT OUTER JOIN
            //                dbo.ProductRegInfo AS PRI ON PRI.pro_reg_id = p.id
            //                WHERE(u.event_id = '1223') AND(u.f18 = '1')) AS T
            //                ) a) as t where t.rowindex = 1";
            return dt;
        }
    }

}
