using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLubsCRM.Repository.Repository
{
    public class EmailTaskRepository
    {
        protected readonly dbContext c;
        public EmailTaskRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public string AddEmailTask(Email_TaskRecord record)
        {
            try
            {
                c.Email_TaskRecord.Add(record);
                c.SaveChanges();
                string id = record.id.ToString(); // Yes it's here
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
                List<Email_TaskRecord> records = c.Email_TaskRecord.Where(e => e.lastModifiedBy == system_user_id).OrderByDescending(x => x.RecordDatetime).ToList();
                return records;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public int AddEmailContact(Email_Contacts email_record)
        {
            try
            {
                c.Email_Contacts.Add(email_record);
                c.SaveChanges();
                int id = email_record.Id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }

        public int DeleteEmailTask(Guid Tid)
        {
            try
            {
                Email_TaskRecord email_task = GetEmailTaskById(Tid);
                c.Email_TaskRecord.Remove(email_task);
                c.SaveChanges();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }

        public int DeleteEmailRecord(string Tid)
        {
            try
            {
                List<Email_Contacts> lst_email = GetEmailListByTaskId(Tid);
                c.Email_Contacts.RemoveRange(lst_email);
                c.SaveChanges();
                return 1;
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
                Email_TaskRecord email_task = c.Email_TaskRecord.Where(x => x.id == id).FirstOrDefault();
                return email_task;
            }
            catch (Exception ex)
            {
                return null;
            }

        }


        public List<Email_Contacts> GetEmailListByTaskId(string id)
        {
            try
            {
                List<Email_Contacts> lst_emails = c.Email_Contacts.Where(x => x.TId == id).ToList();
                return lst_emails;
            }
            catch (Exception ex)
            {
                return null;
            }

        }


        public int UpdateEmailRecordById(int id)
        {
            try
            {
                Email_Contacts update_record = c.Email_Contacts.Where(x => x.Id == id).FirstOrDefault();
                update_record.RecordDatetime = DateTime.Now;
                c.SaveChanges();
                return update_record.Id;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }

        public string UpdateEmailTaskById(Guid tid,int total_no)
        {
            try
            {
                Email_TaskRecord update_record = c.Email_TaskRecord.Where(x => x.id == tid).FirstOrDefault();
                update_record.SendIsSuccessCount = total_no;
                c.SaveChanges();
                return update_record.id.ToString();
            }
            catch (Exception ex)
            {
                return "-1";
            }

        }

    }
}
