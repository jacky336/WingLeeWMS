using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository.Repository
{
    public class CouponCodeRepository
    {
        protected readonly dbContext c;
        public CouponCodeRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }



        public AIWorkshop_Code GetAIWorkshopCodeByEnrollmentId(int p_id)
        {
            try
            {
                AIWorkshop_Code aiworkshop_code = c.AIWorkshop_Code.Where(c => c.p_id == p_id).FirstOrDefault();
                return aiworkshop_code;

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public AIWorkshop_Code GetUnusedAIWorkshopCode()
        {
            try
            {
                AIWorkshop_Code aiworkshop_code = c.AIWorkshop_Code.Where(c => c.p_id == null && c.status == 0).FirstOrDefault();
                return aiworkshop_code;

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public bool UpdateAIWorkshopCode(int id, int p_id)
        {
            try
            {
                AIWorkshop_Code updated_record = c.AIWorkshop_Code.Find(id);
                updated_record.status = 1;
                updated_record.p_id = p_id;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }




        public Clubs_Revamp_Code GetClubsRevampCode()
        {
            try
            {
                Clubs_Revamp_Code revamp_code = c.ClubsRevampCode.Where(l => l.status == 0 && (l.sua_id == null || l.sua_id == "")).FirstOrDefault();
                return revamp_code;

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public Clubs_Revamp_Code GetClubsRevampCodeBySuaId(string sua_id)
        {
            try
            {
                Clubs_Revamp_Code revamp_code = c.ClubsRevampCode.Where(l => l.sua_id == sua_id).FirstOrDefault();
                return revamp_code;

            }
            catch (Exception ex)
            {
                return null;
            }
        }




        public bool GetClubsRevampCode(int id, string sua_id)
        {
            try
            {
                Clubs_Revamp_Code revamp_code = c.ClubsRevampCode.Find(id);
                revamp_code.status = 1;
                revamp_code.sua_id = sua_id;
                revamp_code.record_datetime = DateTime.Now;
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<string> GetUsedCodeList()
        {
            try
            {
                List<string> used_list = c.Clubs_Revamp_usedCode.Select(c => c.code).ToList();
                return used_list;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<Clubs_Revamp_Code> GetClubsRevampCodeByDate(DateTime record_date, string type)
        {
            try
            {
                List<Clubs_Revamp_Code> codes = new List<Clubs_Revamp_Code>();
                DateTime today = DateTime.Today;
                DateTime d61daysBefore = today.AddDays(-61);

                if (type == "email")
                {
                    codes = c.ClubsRevampCode
                        .Where(l =>
                            l.record_datetime != null &&
                            DbFunctions.TruncateTime(l.record_datetime) <= record_date.Date &&
                            DbFunctions.TruncateTime(l.record_datetime) > d61daysBefore &&
                            l.email_isSend == 0
                        ).ToList();

                }
                else if (type == "sms")
                {
                    codes = c.ClubsRevampCode
                        .Where(l =>
                            l.record_datetime != null &&
                            DbFunctions.TruncateTime(l.record_datetime) <= record_date.Date &&
                            DbFunctions.TruncateTime(l.record_datetime) > d61daysBefore &&
                            l.sms_isSend == 0
                        ).ToList();

                }
                return codes;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool UpdateReminderSendStatus(string update_code, string type)
        {
            try
            {
                Clubs_Revamp_Code code = c.ClubsRevampCode.Where(c => c.Code == update_code).FirstOrDefault();
                if (type == "email")
                {
                    code.email_isSend = 1;
                }
                else if (type == "sms")
                {
                    code.sms_isSend = 1;
                }

                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
