using ClubsCRM.Model.Model;
using ClubsCRM.Model.Model.Api;
using ClubsCRM.Repository;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLubsCRM.Repository.Repository
{
    public class ClubsPointRepository
    {
        protected readonly dbContext c;
        public ClubsPointRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }
        public List<job_ClubsPointExpiryReminder> GetAllUserPointGain(DateTime start_date, DateTime end_date)
        {
            try
            {
                List<job_ClubsPointExpiryReminder> lst_point = new List<job_ClubsPointExpiryReminder>();
                string sql = "SELECT p.sua_id,sum(point) as point,u.first_name,u.default_language ,redeem_point,email FROM [dbo].[PointHistory] p LEFT JOIN [User] u on p.sua_id = u.sua_id LEFT JOIN UserProfile up on up.sua_id = p.sua_id where p.record_datetime between @start_date AND @end_date AND redeem_point > 0 group by p.sua_id,first_name,u.default_language,redeem_point,email";
                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date)
                };
                lst_point = c.Database.SqlQuery<job_ClubsPointExpiryReminder>(sql, @params).ToList();

                return lst_point;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<job_ClubsPointExpiryReminder> GetPointHistorydByUser(string sua_id, DateTime start_date, DateTime end_date)
        {
            try
            {
                List<job_ClubsPointExpiryReminder> point_by_user = new List<job_ClubsPointExpiryReminder>();
                string sql = "	SELECT sua_id, point ,record_datetime FROM [dbo].[PointHistory] p where p.record_datetime BETWEEN @start_date AND @end_date AND sua_id = @sua_id ";
                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date),
                   new SqlParameter("@sua_id", sua_id)
                };
                point_by_user = c.Database.SqlQuery<job_ClubsPointExpiryReminder>(sql, @params).ToList();

                return point_by_user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
