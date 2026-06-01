using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class LogSevices
    {
        private LogRepository _repository;

        public LogSevices()
        {
            this._repository = new LogRepository();
        }

        public int AddSendEmailLog(SendLog emai_log)
        {
            try
            {
                int result = _repository.AddSendEmailLog(emai_log);
                return result;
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
                int result = _repository.AddLikeLog(like_log);
                return result;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public List<LikeLog> GetArticleLikeById(string category, int cat_id)
        {
            try
            {
                List<LikeLog> lst_like = _repository.GetLikeLogById(category, cat_id).ToList();
                return lst_like;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public bool CheckArticleLikeWithSameIP(string category, int cat_id, string ip_address)
        {
            bool result = false;
            try
            {
                List<LikeLog> lst_like = _repository.GetLikeLogById(category, cat_id).Where(l => l.IpAddress == ip_address).ToList();

                if(lst_like.Count == 0)
                {
                    result = true;
                }

                return result;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public int InsertVideoBlogViewLog(VideoBlogViewLog view_log)
        {
            return _repository.InsertVideoBlogViewLog(view_log);
        }

        public bool InsertCMSUpdateLog(CMSUpdateLog cms_log)
        {
            return _repository.InsertCMSUpdateLog(cms_log);
        }
    }
}