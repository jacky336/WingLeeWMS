using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model;
using ClubsCRM.Model.Model.Api;
using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.Table;
using CLubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class EmailTaskServices
    {
        private EmailTaskRepository _repository;

        public EmailTaskServices()
        {
            this._repository = new EmailTaskRepository();
        }

        public string AddEmailTask(Email_TaskRecord email_task)
        {
            try
            {
                string id = _repository.AddEmailTask(email_task);
                return id;
            }
            catch (Exception ex)
            {
                return "-1";
            }
        }

        public List<Email_TaskRecord> GetTaskList(int system_user_id)
        {
            try
            {
                List<Email_TaskRecord> lst_record = _repository.GetTaskList(system_user_id);
                return lst_record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int ImportSendList(Email_Contacts email_contacts)
        {
            try
            {
                int id = _repository.AddEmailContact(email_contacts);
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public Email_TaskRecord GetEmailTaskById(Guid id)
        {
            try
            {
                Email_TaskRecord emal_task = _repository.GetEmailTaskById(id);
                return emal_task;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Email_Contacts> GetEmailListByType(string id,int type = 100)
        {
            try
            {
                List<Email_Contacts> lst_email = new List<Email_Contacts>();
                switch (type)
                {
                    case 1:
                         lst_email = _repository.GetEmailListByTaskId(id).Where(x => x.RecordDatetime != null).ToList();
                        break;
                    case 0:
                         lst_email = _repository.GetEmailListByTaskId(id).Where(x => x.RecordDatetime == null).ToList();
                        break;
                    default:
                        lst_email = _repository.GetEmailListByTaskId(id).ToList();
                        break;
                }

                return lst_email;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool DeleteEmailTask(string Tid)
        {
            try
            {
                int del_result1 = _repository.DeleteEmailTask(new Guid(Tid));
                int del_result2 = _repository.DeleteEmailRecord(Tid);
                if(del_result1 == 1 && del_result2 == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public string UpdateEmaikTask(Guid tid, int total_no)
        {
            try
            {
                string id = _repository.UpdateEmailTaskById(tid, total_no);
                return id;
            }
            catch (Exception ex)
            {
                return "-1";
            }
        }

        public int UpdateEmailRecord(int record_id)
        {
            try
            {
                int id = _repository.UpdateEmailRecordById(record_id);
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

    }
}
