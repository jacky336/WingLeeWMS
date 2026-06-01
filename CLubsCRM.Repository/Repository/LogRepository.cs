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
    public class LogRepository
    {

        protected readonly dbContext c;
        public LogRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public int AddSendEmailLog(SendLog email_log)
        {
            try
            {
                c.Sendlog.Add(email_log);
                c.SaveChanges();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public int AddLikeLog(LikeLog like_log)
        {
            try
            {
                c.LikeLog.Add(like_log);
                c.SaveChanges();
                return like_log.id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public List<LikeLog> GetLikeLogById(string category, int cat_id)
        {
            try
            {
                List<LikeLog> lst_like_log = c.LikeLog.Where(l => l.Category == category && l.Category_Id == cat_id).ToList();
                return lst_like_log;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int InsertVideoBlogViewLog(VideoBlogViewLog view_log)
        {
            try
            {
                c.VideoBlogViewLog.Add(view_log);
                c.SaveChanges();
                return view_log.id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public bool InsertCMSUpdateLog(CMSUpdateLog cms_log)
        {
            try
            {
                c.CMSUpdateLog.Add(cms_log);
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
