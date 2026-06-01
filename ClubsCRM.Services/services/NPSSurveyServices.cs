using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class NPSSurveySevices
    {
        private NPSSurveyRepository _repository;

        public NPSSurveySevices()
        {
            this._repository = new NPSSurveyRepository();
        }

        public List<NPSSMSLog> GetSurveyListBySendStatus(int is_send)
        {
            try
            {
                List<NPSSMSLog> lst_survey= _repository.GetNPSSurveyBySendStatus(is_send);
                return lst_survey;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<NPSSMSLog> GetSurveyListByUpdateStatus(int is_send,int update_status)
        {
            try
            {
                List<NPSSMSLog> lst_survey = _repository.GetNPSSurveyByUpdateStatus(is_send, update_status);
                return lst_survey;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public NPSSMSLog GetSurveyById(int record_id)
        {
            try
            {
                NPSSMSLog survey = _repository.GetNPSSurveyByRecordId(record_id);
                return survey;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int UpdateSurveyById (NPSSMSLog survey_record)
        {
            try
            {
                return _repository.UpdateSurveyById(survey_record);
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
    }
}