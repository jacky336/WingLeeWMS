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
    public class PointLogRepository
    {

        protected readonly dbContext c;
        public PointLogRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<PointHistory> GetPointLogBySuaId(string sua_id)
        {
            try
            {
                List<PointHistory> lst_point_log = c.PointHistory.Where(p => p.sua_id == sua_id).ToList();
                return lst_point_log;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ClubsPointCycle> GetPointCycle(string sua_id)
        {
            try
            {
                List<ClubsPointCycle> lst_point_cycle = c.ClubsPointCycle.Where(p => p.sua_id == sua_id).OrderByDescending(p => p.created_datetime).ToList();
                return lst_point_cycle;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<PointHistory> GetPointGainBySuaId(int point_cycle_id,string sua_id)
        {
            try
            {
                List<PointHistory> lst_point_cycle = c.PointHistory.Where(p => p.sua_id == sua_id && p.point_cycle_id == point_cycle_id && p.point > 0).ToList();
                return lst_point_cycle;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public ClubsPointCycle AddPointCycle(ClubsPointCycle point_cycle)
        {
            try
            {
                c.ClubsPointCycle.Add(point_cycle);
                c.SaveChanges();
                return point_cycle;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool UpdatePointHistoryRemarks(int point_log_id,string remarks)
        {
            try
            {
                //PointHistory update_point_log = c.PointHistory.Where(l => l.id == id).FirstOrDefault();
                //if (update_point_log != null)
                //{
                //    update_point_log.remarks = remarks;
                //    c.SaveChanges();
                //}
                using (var context = new dbContext())
                {
                    var parameters = new[]
                            {
                                new SqlParameter("@p0", remarks),
                                new SqlParameter("@p1", point_log_id),
                            };

                    string sql = "UPDATE PointHistory SET remarks =@p0 WHERE id = @p1";
                    //int affectedRows = c.Database.ExecuteSqlCommand(sql, point_history.point, point_history.description, point_history.related_table, point_history.record_id, point_history.record_datetime, point_history.sua_id);
                    var insertedIdList = context.Database.ExecuteSqlCommand(sql, parameters);
                    //int id = context.Database.SqlQuery<int>(sql, parameters).Single();

                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }



        public List<int> AddPointHistory(List<PointHistory> lst_point_history)
        {
            List<int> inserted_id = new List<int>();
            using (var context = new dbContext())
            {
                using (var transaction = context.Database.BeginTransaction())
               {
                    try
                    {
                        //c.PointHistory.AddRange(lst_point_history);

                        // Save changes to the database
                        //c.SaveChanges();
                        foreach (PointHistory point_history in lst_point_history)
                        {

                            var parameters = new[]
                            {
                                new SqlParameter("@p0", point_history.point),
                                new SqlParameter("@p1", point_history.description),
                                new SqlParameter("@p2", point_history.related_table),
                                new SqlParameter("@p3", point_history.record_id),
                                new SqlParameter("@p4", point_history.record_datetime),
                                new SqlParameter("@p5", point_history.sua_id),
                                new SqlParameter("@p6", point_history.point_cycle_id)
                            };

                            string sql = "insert into [PointHistory] (point, description, related_table, record_id, record_datetime, sua_id,point_cycle_id) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6);SELECT CAST(scope_identity() AS int);";
                            //int affectedRows = c.Database.ExecuteSqlCommand(sql, point_history.point, point_history.description, point_history.related_table, point_history.record_id, point_history.record_datetime, point_history.sua_id);
                            //var insertedIdList = context.Database.ExecuteSqlCommand(sql, parameters);
                            int id = context.Database.SqlQuery<int>(sql, parameters).Single();

                            inserted_id.Add(id);
                        }
                        //c.PointHistory.Add(point_history);
                        //c.SaveChanges();
                        transaction.Commit();
                        return inserted_id;
                    }
                    catch (Exception ex)
                    {
                        return null;
                    }

                }
            }
        }
    }
}
