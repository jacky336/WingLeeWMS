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
    public class NPSSurveyRepository
    {

        protected readonly dbContext c;
        public NPSSurveyRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<NPSSMSLog> GetNPSSurveyBySendStatus(int is_send)
        {
            try
            {
                List<NPSSMSLog> lst_survey = c.NPS_SMS_Log.Where(l => l.is_send == 0).OrderBy(l => l.record_datetime).ToList();
                return lst_survey;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<NPSSMSLog> GetNPSSurveyByUpdateStatus(int is_send, int update_status)
        {
            try
            {
                List<NPSSMSLog> lst_survey = c.NPS_SMS_Log.Where(l => l.is_send == 1 && l.updateStatus == 0).OrderBy(l => l.record_datetime).ToList();
                return lst_survey;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public NPSSMSLog GetNPSSurveyByRecordId(int id)
        {
            try
            {
                NPSSMSLog survey = c.NPS_SMS_Log.Where(l => l.id == id).FirstOrDefault();
                return survey;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int UpdateSurveyById(NPSSMSLog nps_log_record)
        {
            try
            {
                NPSSMSLog update_survey = GetNPSSurveyByRecordId(nps_log_record.id);
                update_survey.updateStatus = nps_log_record.updateStatus;
                update_survey.is_send = nps_log_record.is_send;
                c.SaveChanges();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }

    }
}
