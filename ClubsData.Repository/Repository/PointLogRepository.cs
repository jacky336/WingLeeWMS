using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.Table;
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
    public class PointLogReportRepository
    {
        protected readonly dbContext c;
        public PointLogReportRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }

        public List<rpt_oldPointExpire> GetOldPointExpire(string start_date, string end_date)
        {
            try
            {
                List<rpt_oldPointExpire> lst_redeem_record = new List<rpt_oldPointExpire>();
                string sql = @"select * from PointHistory where related_table = 'expire' and sua_id <> '397dc33aa3b9a04dc6fcbaccf1c26905' and record_datetime >= @start_date and record_datetime <= @end_date ";

                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date)
                };
                lst_redeem_record = c.Database.SqlQuery<rpt_oldPointExpire>(sql, @params).ToList();

                return lst_redeem_record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<PointHistory> GetPointHistory(string start_date, string end_date)
        {
            try
            {
                List<PointHistory> lst_point_history = new List<PointHistory>();
                string sql = @"SELECT * FROM PointHistory WHERE record_datetime >= @start_date AND record_datetime <= @end_date";

                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date)
                };
                lst_point_history = c.Database.SqlQuery<PointHistory>(sql, @params).ToList();

                return lst_point_history;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }

}
