using ClubsCRM.Model;
using ClubsCRM.Model.Model;
using ClubsCRM.Model.Model.Api;
using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository.Repository
{
    public class CRMWorkshopRepository
    {

        protected readonly dbContext c;
        public CRMWorkshopRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<CRMWorkshop> SearchWorkshop(string title, string campaign_code,int status,string publish_type)
        {
            try
            {
                List<CRMWorkshop> lst_workshop = c.CRMWorkshop.Where(x=>x.is_deleted == 0).OrderBy(ws=>ws.sort_order).ToList();

                if (status != 100)
                {
                    lst_workshop = lst_workshop.Where(ws => ws.status == status).ToList();
                }

                if (publish_type != "100")
                {
                    lst_workshop = lst_workshop.Where(ws => ws.publish_type == publish_type).ToList();
                }

                if(!String.IsNullOrEmpty(title))
                {
                    lst_workshop = lst_workshop.Where(ws => ws.title_tc.Contains(title) || ws.title_eng.Contains(title)).ToList();
                }

                if (!String.IsNullOrEmpty(campaign_code))
                {
                    lst_workshop = lst_workshop.Where(ws => ws.campaign_code == campaign_code || ws.campaign_code == campaign_code).ToList();
                }

                return lst_workshop;
            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public List<CRMWorkshop> GetActiveWorkshop()
        {

            try
            {
                List<CRMWorkshop> lst_ws = c.CRMWorkshop.Where(ws => ws.status == 1 && ws.is_deleted == 0).OrderByDescending(x => x.sort_order).ToList();
                return lst_ws;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public int AddCRMWorkShop(CRMWorkshop workshop)
        {

            try
            {
                c.CRMWorkshop.Add(workshop);
                c.SaveChanges();
                int id = workshop.id; // Yes it's here
                return id;
            }
            catch(Exception ex)
            {
                return -1;
            }
    
        }

        public int AddWorkshopEnrollment(CRMWorkshopEnrollment enrollment)
        {
            try
            {
                c.CRMWorkshopEnrollment.Add(enrollment);
                c.SaveChanges();
                int id = enrollment.id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public int AddRSVPExclusiveEmail(RSVP_Exclusive_Email record)
        {

            try
            {
                c.RSVP_Exclusive_Email.Add(record);
                c.SaveChanges();
                int id = record.id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }


        public int AddMysteryGiftGame2024List(MysteryGiftGame2024_IMEI_LIST record)
        {

            try
            {
                c.MysteryGiftGame2024_imei_list.Add(record);
                c.SaveChanges();
                int id = record.id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }


        public RSVP_Exclusive_Email UpdateRSVPExclusiveEmailByEmail(RSVP_Exclusive_Email rsvp_email)
        {

            try
            {
                RSVP_Exclusive_Email update_record = GetRSVPExclusiveEmailByEmail(rsvp_email.email);
                update_record.remarks = rsvp_email.remarks;
                c.SaveChanges();
                return update_record;
            }
            catch (Exception ex)
            {
                return null;
            }

        }


        public RSVP_Exclusive_Email GetRSVPExclusiveEmailByEmail(string email)
        {

            try
            {
                RSVP_Exclusive_Email record = c.RSVP_Exclusive_Email.Where(x => x.email == email).FirstOrDefault();
                return record;
            }
            catch (Exception ex)
            {
                return null;
            }

        }



        public void ClearRSVPExclusiveTable()
        {
            c.Database.ExecuteSqlCommand("TRUNCATE TABLE RSVP_Exclusive_Email");
        }

        public CRMWorkshop GetCRMWorkshopById(int id)
        {
            try
            {
                    CRMWorkshop workshop = c.CRMWorkshop.Where(ws => ws.id == id).FirstOrDefault();
                    return workshop;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public CRMWorkshop GetCRMWorkshopByDetailId(int workshop_detail_id)
        {
            try
            {
                CRMWorkshop workshop = c.CRMWorkshop.Where(ws => ws.id == (c.CRMWorkshopDetail.Where(wd => wd.id == workshop_detail_id).Select(wd => wd.workshop_id).FirstOrDefault())).FirstOrDefault();
                return workshop;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public CRMWorkshop UpdateCRMWorkShopById(CRMWorkshop workshop)
        {
            try
            {
                CRMWorkshop update_record = GetCRMWorkshopById(workshop.id);
                update_record.title_eng = workshop.title_eng;
                update_record.title_tc = workshop.title_tc;
                update_record.html_tc = workshop.html_tc;
                update_record.html_eng = workshop.html_eng;
                update_record.campaign_code = workshop.campaign_code;
                update_record.img_1 = workshop.img_1;
                update_record.img_2 = workshop.img_2;
                update_record.img_3 = workshop.img_3;
                update_record.img_4 = workshop.img_4;
                update_record.sort_order = workshop.sort_order != 0 ? workshop.sort_order : update_record.sort_order;
                update_record.remark = workshop.remark;
                update_record.tutor_name = workshop.tutor_name;
                update_record.waiting_list = workshop.waiting_list;
                update_record.publish_type = workshop.publish_type;
                update_record.status = workshop.status;
                update_record.lastModifiedBy = workshop.lastModifiedBy;
                update_record.lastModifiedTime = workshop.lastModifiedTime;
                update_record.close_datetime = workshop.close_datetime;
                update_record.desc_hk = workshop.desc_hk;
                update_record.desc_hk_en = workshop.desc_hk_en;
                update_record.is_landing = workshop.is_landing;
                update_record.theme = workshop.theme;
                update_record.product = workshop.product;
                update_record.thumbnail_tc = workshop.thumbnail_tc;
                update_record.thumbnail_en = workshop.thumbnail_en;
                update_record.keywords_en = workshop.keywords_en;
                update_record.keywords_tc = workshop.keywords_tc;
                c.SaveChanges();
                return update_record;
            }
            catch (Exception ex)
            {
                return null;
            }

        }


        public CRMWorkshopEnrollment UpdateWorkShopEnrollmentById(CRMWorkshopEnrollment enrollment)
        {
            try
            {
                CRMWorkshopEnrollment update_record = c.CRMWorkshopEnrollment.Find(enrollment.id);
                update_record.workshop_detail_id = enrollment.workshop_detail_id;
                update_record.attend_status = enrollment.attend_status;
                update_record.workshop_date = enrollment.workshop_date;
                update_record.enroll_timestamp = enrollment.enroll_timestamp;
                update_record.FirstName = enrollment.FirstName;
                update_record.LastName = enrollment.LastName;
                update_record.Email = enrollment.Email;
                update_record.Phone = enrollment.Phone;
                update_record.Lang = enrollment.Lang;
                update_record.Newsletter = enrollment.Newsletter;
                update_record.sua_id = enrollment.sua_id;
                update_record.change_count = enrollment.change_count;
                update_record.qr_code = enrollment.qr_code;
                update_record.attend_datetime = enrollment.attend_datetime;
                update_record.send_reminder = enrollment.send_reminder;
                update_record.remarks = enrollment.remarks;
                update_record.attend_status = enrollment.attend_status;
                c.SaveChanges();
                return update_record;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public List<CRMWorkshopDetail> GetWorkshopDetail()
        {
            try
            {
                List<CRMWorkshopDetail> lst_ws_detail = c.CRMWorkshopDetail.Where(x => x.is_deleted == 0 && x.date > DateTime.Now).ToList();
                return lst_ws_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<CRMWorkshopDetail> GetWorkshopDetail(string workshop_code)
        {
            try
            {
                List<CRMWorkshopDetail> lst_ws_detail = c.CRMWorkshopDetail.Where(x => x.workshop_code == workshop_code).ToList();
                return lst_ws_detail;
            }
            catch(Exception ex)
            {
                return null;
            }
        }



        public List<CRMWorkshopDetailViewModel> GetWorkshopDetailById(int workshop_id)
        {
            try
            {
                List<CRMWorkshopDetailViewModel> lst_workshop_detail = new List<CRMWorkshopDetailViewModel>();
                string sql = "select workshop_id,d.id,ws.title_tc as title,CONVERT(char(10), date,126) as date,timeslot,quota,seat_remain,d.status,l.title_tc as location,location_id,(select count(1) from CRMWorkShopEnrollment where attend_status = 10 and workshop_detail_id = d.id) as waiting_list from CRMWorkShop ws " +
                             "inner join CRMWorkShopDetail d on ws.id = d.workshop_id " +
                             "inner join location l on d.location_id = l.id " +
                             "where ws.id = @workshop_id and d.is_deleted = 0 and ws.is_deleted = 0 order by d.sort_order asc";
                var @params = new[]{
                   new SqlParameter("@workshop_id", workshop_id)
                };
                lst_workshop_detail = c.Database.SqlQuery<CRMWorkshopDetailViewModel>(sql, @params).ToList();

                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<CRMWorkshopDetailViewModel> SearchWorkshopDetail(int workshop_id, int location_id, string date)
        {
            try
            {
                List<CRMWorkshopDetailViewModel> lst_workshop_detail = new List<CRMWorkshopDetailViewModel>();
                string sql = "select workshop_id,d.id,ws.title_tc as title,CONVERT(char(10), date,126) as date,timeslot,quota,seat_remain,d.status,l.title_tc as location,location_id,(select count(1) from CRMWorkShopEnrollment where attend_status = 10 and workshop_detail_id = d.id) as waiting_list from CRMWorkShop ws " +
                             "inner join CRMWorkShopDetail d on ws.id = d.workshop_id " +
                             "inner join location l on d.location_id = l.id " +
                             "where ws.id = @workshop_id and d.is_deleted = 0 and ws.is_deleted = 0 order by d.sort_order asc";
                var @params = new[]{
                   new SqlParameter("@workshop_id", workshop_id)
                };
                lst_workshop_detail = c.Database.SqlQuery<CRMWorkshopDetailViewModel>(sql, @params).ToList();

                if (location_id != 100)
                {
                    lst_workshop_detail = lst_workshop_detail.Where(d => d.location_id == location_id).ToList();
                }
                if (date != "all")
                {
                    lst_workshop_detail = lst_workshop_detail.Where(d => d.date == date).ToList();
                }


                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<rpt_CRMWorkshop_fullfillment> GetWorkshopfullfillment(int workshop_id)
        {
            try
            {
                List<rpt_CRMWorkshop_fullfillment> lst_workshop_detail = new List<rpt_CRMWorkshop_fullfillment>();
                string sql = "select  CONVERT(VARCHAR(10), date, 23) as date,timeslot,title_tc,d.id,location_id," +
                             "(select count(1) from CRMWorkShopEnrollment where workshop_detail_id = d.id and attend_status = 0) as registed,   " +
                             "(select count(1) from CRMWorkShopEnrollment where workshop_detail_id = d.id and attend_status = 1) as attended,   " +
                             "(select count(1) from CRMWorkShopEnrollment where workshop_detail_id = d.id and attend_status = 10) as waiting_list,   " +
                             "(select count(1) from CRMWorkShopEnrollment where workshop_detail_id = d.id and attend_status = -1) as cancelled,   " +
                             "(select count(1) from CRMWorkShopEnrollment where workshop_detail_id = d.id and attend_status = 2) as walk_in,quota   " +
                             "from CRMWorkShopDetail d left join location l on d.location_id = l.id where workshop_id = @workshop_id and d.is_deleted = 0 order by date,timeslot ";
                var @params = new[]{
                   new SqlParameter("@workshop_id", workshop_id)
                };
                lst_workshop_detail = c.Database.SqlQuery<rpt_CRMWorkshop_fullfillment>(sql, @params).ToList();

                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<job_CRMWorkshopReminder> GetAIWorkshopRecord()
        {
            try
            {
                List<job_CRMWorkshopReminder> lst_workshop_detail = new List<job_CRMWorkshopReminder>();
                string sql = "select e.*, d.timeslot, w.title_eng, w.title_tc, l.address_eng, l.address_tc,d.location_id,l.google_link_tc,l.google_link_eng from CRMWorkShopEnrollment AS e " +
                             "JOIN CRMWorkShopDetail AS d ON e.workshop_detail_id = d.id " +
                             "JOIN CRMWorkShop AS w ON d.workshop_id = w.id " +
                             "JOIN Location AS l ON d.location_id = l.id " +
                             "WHERE w.theme like '%6%' and send_reminder = 0 and d.date >= '2026-05-20' and (attend_status = 1 OR attend_status = 2)";

                lst_workshop_detail = c.Database.SqlQuery<job_CRMWorkshopReminder>(sql).ToList();

                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public List<job_CRMWorkshopReminder> GetWorkshopEnrollmentListByCurrentDate(string job_date)
        {
            try
            {
                List<job_CRMWorkshopReminder> lst_workshop_detail = new List<job_CRMWorkshopReminder>();
                string sql = "select e.*, d.timeslot, w.title_eng, w.title_tc, l.address_eng, l.address_tc,d.location_id,l.google_link_tc,l.google_link_eng from CRMWorkShopEnrollment AS e " +
                             "JOIN CRMWorkShopDetail AS d ON e.workshop_detail_id = d.id " +
                             "JOIN CRMWorkShop AS w ON d.workshop_id = w.id " +
                             "JOIN Location AS l ON d.location_id = l.id " +
                             "WHERE CONVERT(datetime, CAST(d.date AS varchar) +' ' + SUBSTRING(d.timeslot, 1, CHARINDEX(' - ', d.timeslot) - 1), 120) >= '" + job_date + "' " +
                             "AND CONVERT(datetime, CAST(d.date AS varchar) +' ' + SUBSTRING(d.timeslot, 1, CHARINDEX(' - ', d.timeslot) - 1), 120) <= DATEADD(HOUR, 24, '" + job_date + " 23:59:59') and send_reminder = 0 and attend_status = 0 and w.publish_type = 2";

                lst_workshop_detail = c.Database.SqlQuery<job_CRMWorkshopReminder>(sql).ToList();

                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<job_CRMWorkshopReminder> GetWorkshopEnrollmentUnattendedListByCurrentDate(string job_date)
        {
            try
            {
                List<job_CRMWorkshopReminder> lst_workshop_detail = new List<job_CRMWorkshopReminder>();
                string sql = "select * from ( select e1.*, d.timeslot, w.title_eng, w.title_tc, l.address_eng, l.address_tc ,d.workshop_id, ROW_NUMBER() OVER (PARTITION BY e1.Email,e1.Phone ORDER BY e1.Enroll_Timestamp DESC) AS rn     from CRMWorkShopEnrollment AS e1   " +
                             "  JOIN CRMWorkShopDetail AS d ON e1.workshop_detail_id = d.id  " +
                             "  JOIN CRMWorkShop AS w ON d.workshop_id = w.id   " +
                             "  JOIN Location AS l ON d.location_id = l.id  " +
                             "  WHERE w.publish_type = 2 AND CONVERT(datetime, CAST(d.date AS varchar) +' ' + SUBSTRING(d.timeslot, 1, CHARINDEX(' - ', d.timeslot) - 1), 120) >= '2025-01-01' " +
                             "  AND CONVERT(datetime, CAST(d.date AS varchar) +' ' + SUBSTRING(d.timeslot, 1, CHARINDEX(' - ', d.timeslot) - 1), 120) <= DATEADD(DAY, 30, '" + job_date + " 23:59:59') " +
                             "  and  e1.enroll_timestamp =  (SELECT MAX(enroll_timestamp) FROM CRMWorkShopEnrollment e2 LEFT JOIN CRMWorkShopDetail d2 ON e2.workshop_detail_id = d2.id WHERE e1.email = e2.email AND d2.workshop_id = d.workshop_id)) a where a.rn = 1";
                lst_workshop_detail = c.Database.SqlQuery<job_CRMWorkshopReminder>(sql).ToList();

                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public int DeleteWorkShop(int workshop_id)
        {
            try
            {
                string sqlQuery = "UPDATE CRMWorkshop set is_deleted = 1 where id = @workshop_id";

                var parameters = new[]
                {
                    new SqlParameter("@workshop_id", workshop_id)
                };

                int rowsAffected1 = c.Database.ExecuteSqlCommand(sqlQuery, parameters);
                int rowsAffected2 = 0;
                if (rowsAffected1 > 0)
                {
                    sqlQuery = "UPDATE CRMWorkShopDetail set is_deleted = 1 where workshop_id = @workshop_id";

                    parameters = new[]
                    {
                        new SqlParameter("@workshop_id", workshop_id)
                    };

                    rowsAffected2 = c.Database.ExecuteSqlCommand(sqlQuery, parameters);
                }

                return rowsAffected1 + rowsAffected2;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public int AddCRMWorkShopDetail(CRMWorkshopDetail workshop_detail)
        {

            try
            {
                c.CRMWorkshopDetail.Add(workshop_detail);
                c.SaveChanges();
                int id = workshop_detail.id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }




        public int AddChangeTimeslotLog(RSVP_TimeSlot_Log log)
        {

            try
            {
                c.RSVP_TimeSlot_Log.Add(log);
                c.SaveChanges();
                int id = log.id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }


        public CRMWorkshopDetail GetWorkshopDetailByDetailId(int id)
        {
            try
            {
                CRMWorkshopDetail workshop_detail = c.CRMWorkshopDetail.Where(ws => ws.id == id).FirstOrDefault();
                return workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public CRMWorkshopDetail GetDuplicatedTimeslot(string timeslot, DateTime date, int location_id, int workshop_id)
        {
            try
            {
                CRMWorkshopDetail workshop_detail = c.CRMWorkshopDetail.Where(ws => ws.location_id == location_id && ws.timeslot == timeslot && ws.date == date && ws.workshop_id == workshop_id && ws.is_deleted == 0).FirstOrDefault();
                return workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public CRMWorkshopDetail UpdateCRMWorkShopById(CRMWorkshopDetail workshop_detail)
        {
            try
            {
                CRMWorkshopDetail update_record = GetWorkshopDetailByDetailId(workshop_detail.id);
                update_record.date = workshop_detail.date;
                update_record.location_id = workshop_detail.location_id;
                update_record.quota = workshop_detail.quota;
                update_record.seat_remain = workshop_detail.seat_remain;
                update_record.timeslot = workshop_detail.timeslot;
                update_record.status = workshop_detail.status;
                update_record.sort_order = workshop_detail.sort_order != 0 ? workshop_detail.sort_order : update_record.sort_order;
                update_record.lastModifiedBy = workshop_detail.lastModifiedBy;
                update_record.lastModifiedTime = workshop_detail.lastModifiedTime;
                c.SaveChanges();
                return update_record;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public int UpdateWorkshopSeat(int seat_remain, int workshop_detail_id)
        {
            try
            {
                CRMWorkshopDetail update_record = GetWorkshopDetailByDetailId(workshop_detail_id);
                update_record.seat_remain = update_record.seat_remain + seat_remain;
                c.SaveChanges();
                return update_record.id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public CRMWorkshopEnrollment GetWorkshopEnrollment(int workshop_enrollment_id)
        {
            try
            {
                CRMWorkshopEnrollment workshop_enrollment = c.CRMWorkshopEnrollment.Where(x => x.id == workshop_enrollment_id).FirstOrDefault();
                return workshop_enrollment;
            }
            catch (Exception ex)
            {
                return null;
            }

        }



        public List<CRMWorkshopEnrollmentViewModel> SearchWorkshopEnrollment(string title, string email, string phone)
        {
            try
            {
                string whereQuery = "WHERE 1 = 1";
                List<CRMWorkshopEnrollmentViewModel> lst_workshop_detail = new List<CRMWorkshopEnrollmentViewModel>();
                string sql = "select s.campaign_code,s.title_tc as title_tc,s.title_eng as title_en,l.title_tc as location_tc,l.title_eng as location_en,CONVERT(char(10), d.date,126) as date,timeslot,e.* from CRMWorkShopEnrollment e " +
                             "inner join CRMWorkShopDetail d on e.workshop_detail_id = d.id " +
                             "inner join CRMWorkShop s on s.id = d.workshop_id " +
                             "inner join location l on l.id = d.location_id ";

                if (title != "100")
                {
                    whereQuery = whereQuery + " AND d.workshop_id = " + title;
                }

                if (!String.IsNullOrEmpty(email))
                {
                    whereQuery = whereQuery + " AND e.email = '" + email + "'";
                }

                if (!String.IsNullOrEmpty(phone))
                {
                    whereQuery = whereQuery + " AND e.phone like '%" + phone + "%'";
                }

                sql = sql + whereQuery + " ORDER BY e.enroll_timestamp DESC";

                lst_workshop_detail = c.Database.SqlQuery<CRMWorkshopEnrollmentViewModel>(sql).ToList();

                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<CRMWorkshopEnrollment> GetWorkshopEnrollmentByWorkshopDetail(int workshop_detail_id)
        {
            try
            {
                List<CRMWorkshopEnrollment> lst_workshop_detail = new List<CRMWorkshopEnrollment>();
                lst_workshop_detail = c.CRMWorkshopEnrollment.Where(x => x.workshop_detail_id == workshop_detail_id).ToList();

                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<CRMWorkshopEnrollment> GetDuplicationSubmission(int workshop_detail_id,string email, string phone)
        {
            try
            {
                List<CRMWorkshopEnrollment> lst_workshop_detail = new List<CRMWorkshopEnrollment>();
                lst_workshop_detail = c.CRMWorkshopEnrollment.Where(x => x.workshop_detail_id == workshop_detail_id && (x.Email == email || x.Phone == phone) && x.attend_status >= 0).ToList();

                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<CRMWorkshopEnrollment> GetDuplicationSubmission(int workshop_detail_id, string email, string phone, string sua_id)
        {
            try
            {
                List<CRMWorkshopEnrollment> lst_workshop_detail = new List<CRMWorkshopEnrollment>();
                lst_workshop_detail = c.CRMWorkshopEnrollment.Where(x => x.workshop_detail_id == workshop_detail_id && (x.Email == email || x.Phone == phone || x.sua_id == sua_id) && x.attend_status >= 0).ToList();

                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }




        public List<CRMWorkshopEnrollmentViewModel> GetWorkshopWaitingList(int workshop_detail_id)
        {
            try
            {
                List<CRMWorkshopEnrollmentViewModel> lst_enrollment = new List<CRMWorkshopEnrollmentViewModel>();
                string sql = "select s.campaign_code,s.title_tc as title_tc,s.title_eng as title_en,l.title_tc as location_tc,l.title_eng as location_en,CONVERT(char(10), d.date,126) as date,timeslot,e.* from CRMWorkShopEnrollment e " +
                             "inner join CRMWorkShopDetail d on e.workshop_detail_id = d.id " +
                             "inner join CRMWorkShop s on s.id = d.workshop_id " +
                             "inner join location l on l.id = d.location_id ";

                lst_enrollment = c.Database.SqlQuery<CRMWorkshopEnrollmentViewModel>(sql).ToList();
                return lst_enrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public CRMWorkshopEnrollmentViewModel GetWorkshopEnrollmentViewModelById(int id)
        {
            try
            {
                string whereQuery = "WHERE 1 = 1";
                CRMWorkshopEnrollmentViewModel workshop_detail = new CRMWorkshopEnrollmentViewModel();
                string sql = "select s.title_tc as title_tc,s.title_eng as title_en,l.title_tc + ' - ' +  l.address_tc as location_tc ,l.title_eng + ' - ' + l.address_eng as location_en,s.title_tc as course_title_tc,s.title_eng as course_title_en,CONVERT(char(10), d.date,126) as date,timeslot,d.workshop_id,d.location_id,google_link_tc,google_link_eng,e.* from CRMWorkShopEnrollment e " +
                             "inner join CRMWorkShopDetail d on e.workshop_detail_id = d.id " +
                             "inner join CRMWorkShop s on s.id = d.workshop_id " +
                             "inner join location l on l.id = d.location_id ";

                if (id != 0)
                {
                    whereQuery = whereQuery + " AND e.id = " + id;
                }


                sql = sql + whereQuery;

                workshop_detail = c.Database.SqlQuery<CRMWorkshopEnrollmentViewModel>(sql).FirstOrDefault();

                return workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<CRMWorkshopEnrollmentViewModel> GetWorkshopEnrollmentViewModelList(string sua_id,string email, string phone)
        {
            try
            {
                List<CRMWorkshopEnrollmentViewModel> enrollment_detail = new List<CRMWorkshopEnrollmentViewModel>();
                string sql = "select s.title_tc as title_tc,s.title_eng as title_en,l.title_tc as location_tc ,l.title_eng as location_en,s.title_tc as course_title_tc,s.title_eng as course_title_en,CONVERT(char(10), d.date,126) as date,timeslot,d.workshop_id,d.location_id,e.* from CRMWorkShopEnrollment e " +
                             "inner join CRMWorkShopDetail d on e.workshop_detail_id = d.id " +
                             "inner join CRMWorkShop s on s.id = d.workshop_id " +
                             "inner join location l on l.id = d.location_id WHERE (e.sua_id = @sua_id) OR (e.email = @email AND e.Phone = @phone AND (e.sua_id = '' OR e.sua_id = NULL)) order by e.enroll_timestamp desc";

              var @params = new[]{
                   new SqlParameter("@sua_id", sua_id),
                   new SqlParameter("@email", email),
                   new SqlParameter("@phone", phone)
                };
                enrollment_detail = c.Database.SqlQuery<CRMWorkshopEnrollmentViewModel>(sql, @params).ToList();

                return enrollment_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<CRMWorkshopEnrollmentViewModel> GetWorkshopEnrollmentViewModelList(string email,string phone)
        {
            try
            {
                List<CRMWorkshopEnrollmentViewModel> enrollment_detail = new List<CRMWorkshopEnrollmentViewModel>();
                string sql = "select s.title_tc as title_tc,s.title_eng as title_en,l.title_tc as location_tc ,l.title_eng as location_en,s.title_tc as course_title_tc,s.title_eng as course_title_en,CONVERT(char(10), d.date,126) as date,timeslot,d.workshop_id,d.location_id,e.* from CRMWorkShopEnrollment e " +
                             "inner join CRMWorkShopDetail d on e.workshop_detail_id = d.id " +
                             "inner join CRMWorkShop s on s.id = d.workshop_id " +
                             "inner join location l on l.id = d.location_id WHERE e.email = @email AND e.phone= @phone and (sua_id IS NULL or sua_id = '') order by e.enroll_timestamp desc";

                var @params = new[]{
                   new SqlParameter("@email", email),
                   new SqlParameter("@phone", phone),
                };
                enrollment_detail = c.Database.SqlQuery<CRMWorkshopEnrollmentViewModel>(sql, @params).ToList();

                return enrollment_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<CRMWorkshopEnrollmentViewModel> GetWorkshopEnrollmentViewModelList(string sua_id)
        {
            try
            {
                List<CRMWorkshopEnrollmentViewModel> enrollment_detail = new List<CRMWorkshopEnrollmentViewModel>();
                string sql = "select s.title_tc as title_tc,s.title_eng as title_en,l.title_tc as location_tc ,l.title_eng as location_en,s.title_tc as course_title_tc,s.title_eng as course_title_en,CONVERT(char(10), d.date,126) as date,timeslot,d.workshop_id,d.location_id,e.* from CRMWorkShopEnrollment e " +
                             "inner join CRMWorkShopDetail d on e.workshop_detail_id = d.id " +
                             "inner join CRMWorkShop s on s.id = d.workshop_id " +
                             "inner join location l on l.id = d.location_id WHERE e.sua_id = @sua_id order by e.enroll_timestamp desc";

                var @params = new[]{
                   new SqlParameter("@sua_id", sua_id),
                };
                enrollment_detail = c.Database.SqlQuery<CRMWorkshopEnrollmentViewModel>(sql, @params).ToList();

                return enrollment_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public CRMWorkshopEnrollment GetWorkshopEnrollmentById(int enrollment_id)
        {
            try
            {
                CRMWorkshopEnrollment enrollment = new CRMWorkshopEnrollment();
                enrollment = c.CRMWorkshopEnrollment.Where(x => x.id == enrollment_id).FirstOrDefault();

                return enrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public CRMWorkshopEnrollment GetWorkshopEnrollmentByEmail(string email)
        {
            try
            {
                CRMWorkshopEnrollment enrollment = new CRMWorkshopEnrollment();
                enrollment = c.CRMWorkshopEnrollment.Where(x => x.Email == email && x.attend_status != -1 ).FirstOrDefault();

                return enrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public CRMWorkshopEnrollment GetWorkshopEnrollmentInSameSession(string email, string phone,int workshop_detail_id)
        {
            try
            {
                List<int> lst_ws_detail = c.CRMWorkshopDetail.Where(x => x.workshop_id == (c.CRMWorkshopDetail.Where(y => y.id == workshop_detail_id).Select(y => y.workshop_id).FirstOrDefault())).Select(x => x.id).ToList();

                CRMWorkshopEnrollment enrollment = c.CRMWorkshopEnrollment.Where(x => (x.Email == email || x.Phone == phone) && (x.attend_status == 0 || x.attend_status == 10) && (x.sua_id == "" || x.sua_id == null)&& lst_ws_detail.Contains(x.workshop_detail_id)).FirstOrDefault();
                //CRMWorkshopEnrollmentViewModel workshop_detail = new CRMWorkshopEnrollmentViewModel();
                //string sql = "select s.title_tc as title_tc,s.title_eng as title_en,l.title_tc + ' - ' +  l.address_tc as location_tc ,l.title_eng + ' - ' + l.address_eng as location_en,s.title_tc as course_title_tc,s.title_eng as course_title_en,CONVERT(char(10), d.date,126) as date,timeslot,d.workshop_id,d.location_id,e.* from CRMWorkShopEnrollment e " +
                //         "inner join CRMWorkShopDetail d on e.workshop_detail_id = d.id " +
                //         "inner join CRMWorkShop s on s.id = d.workshop_id " +
                //         "inner join location l on d.location_id = l.id " +
                //         "where (e.email = @email or e.phone = @phone) and workshop_detail_id in (select id from CRMWorkShopDetail where workshop_id in (select workshop_id from CRMWorkShopDetail where id = @workshop_detail_id)) and attend_status in (0,10)";

                //var @params = new[]{
                //   new SqlParameter("@email", email),
                //   new SqlParameter("@phone", phone),
                //   new SqlParameter("@workshop_detail_id", workshop_detail_id),
                //};

                //workshop_detail = c.Database.SqlQuery<CRMWorkshopEnrollmentViewModel>(sql, @params).FirstOrDefault();

                return enrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public CRMWorkshopEnrollment GetWorkshopEnrollmentInSameSession(int workshop_detail_id, string sua_id)
        {
            try
            {
                List<int> lst_ws_detail = c.CRMWorkshopDetail.Where(x => x.workshop_id == (c.CRMWorkshopDetail.Where(y => y.id == workshop_detail_id).Select(y => y.workshop_id).FirstOrDefault())).Select(x => x.id).ToList();

                CRMWorkshopEnrollment enrollment = c.CRMWorkshopEnrollment.Where(x => x.sua_id == sua_id && (x.attend_status == 0 || x.attend_status == 10) && lst_ws_detail.Contains(x.workshop_detail_id)).FirstOrDefault();

                return enrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<CRMWorkshopEnrollment> GetWorkshopEnrollmentByWorkshopId(int workshop_id)
        {
            try
            {
                List<int> lst_ws_detail = c.CRMWorkshopDetail.Where(x => x.workshop_id == workshop_id).Select(x => x.id).ToList();

                List<CRMWorkshopEnrollment> lst_enrollment = c.CRMWorkshopEnrollment.Where(x => (x.attend_status == 0 || x.attend_status == 10) && lst_ws_detail.Contains(x.workshop_detail_id)).ToList();

                return lst_enrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool CheckWorkshopCampaignCodeExists(string code)
        {
            return c.CRMWorkshop.Any(x => x.campaign_code.ToLower() == code.ToLower());
        }


        public List<CRMWorkShopWithLocation> GetWorkShopWithLocation(string  workshop_code)
        {
            try
            {
                List<CRMWorkShopWithLocation> lst_workshop_detail = new List<CRMWorkShopWithLocation>();
                string sql = "select *, 100 as quota_remain  from CRMWorkShopDetail wd left join location l on wd.location_id = l.id where  workshop_code=@workshop_code and wd.status = 1 and wd.is_deleted = 0 ";
                var @params = new[]{
                   new SqlParameter("@workshop_code", workshop_code)
                };
                lst_workshop_detail = c.Database.SqlQuery<CRMWorkShopWithLocation>(sql, @params).ToList();

                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<CRMWorkShopWithLocation> GetWorkShopWithLocation(int workshop_id)
        {
            try
            {
                List<CRMWorkShopWithLocation> lst_workshop_detail = new List<CRMWorkShopWithLocation>();
                string sql = "select *, (quota-(select count(1) from CRMWorkShopEnrollment where workshop_detail_id = wd.id and attend_status in (0,1))) as quota_remain  from CRMWorkShopDetail " + 
                             " wd left join location l on wd.location_id = l.id where workshop_id = @workshop_id AND wd.date > '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "' and wd.status = 1 and wd.is_deleted = 0 " + 
                             " order by CASE WHEN seat_remain <= 0 THEN 0 ELSE 100 END DESC,wd.sort_order ASC";
                var @params = new[]{
                   new SqlParameter("@workshop_id", workshop_id)
                };
                lst_workshop_detail = c.Database.SqlQuery<CRMWorkShopWithLocation>(sql, @params).ToList();

                return lst_workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
