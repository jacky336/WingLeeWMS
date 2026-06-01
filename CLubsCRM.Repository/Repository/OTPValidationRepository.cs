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
    public class OTPValidationRepository
    {

        protected readonly dbContext c;
        public OTPValidationRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public int InsertOPT(OTPValidation opt)
        {
            try
            {
                c.OTPValidation.Add(opt);
                c.SaveChanges();
                return opt.id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public OTPValidation OPTVerify(OTPValidation otp)
        {
            try
            {
                var cutoffDate = DateTime.Now.AddSeconds(-180);

                OTPValidation record = c.OTPValidation.Where(x => x.email == otp.email && x.otp == otp.otp && x.status == "0" && otp.record_datetime < cutoffDate).OrderByDescending(x => x.record_datetime).FirstOrDefault();
                return record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<OTPValidation> GetUnusedOTPByEmail(string email)
        {
            try
            {
                List<OTPValidation> record = c.OTPValidation.Where(x => x.email == email && x.status == "0").ToList();
                return record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool UpdateOTPStatus(OTPValidation opt)
        {

            try
            {
                OTPValidation update_record = c.OTPValidation.Find(opt.id);
                update_record.status = opt.status;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool RemoveOldRecord()
        {
            bool result = false;
            try
            {
                var cutoffDate = DateTime.Now.AddDays(-2);

                var oldRecords = c.OTPValidation.Where(e => e.record_datetime < cutoffDate).ToList();
                c.OTPValidation.RemoveRange(oldRecords);
                c.SaveChanges();
                return result;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
