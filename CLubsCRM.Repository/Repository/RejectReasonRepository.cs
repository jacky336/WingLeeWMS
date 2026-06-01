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
    public class RejectReasonRepository
    {

        protected readonly dbContext c;
        public RejectReasonRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        //public List<location> GetLocationByType(string location_type)
        //{
        //    try
        //    {
        //        List<location> lst_location = c.Location.Where(l => l.type == location_type && l.is_deleted == 0).OrderBy(l => l.title_tc).ToList();
        //        return lst_location;
        //    }
        //    catch(Exception ex)
        //    {
        //        return null;
        //    }
        //}

        public List<RejectReason> GetRejectReasonList()
        {
            try
            {
                List<RejectReason> lst_reason = c.RejectReason.Where(r => r.is_deleted == 0).OrderBy(r => r.id).ToList();
                return lst_reason;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RejectReason GetRejectReasonById(int reason_id)
        {
            try
            {
                RejectReason reason = c.RejectReason.Where(r => r.id == reason_id).FirstOrDefault();
                return reason;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int RejectReasonCreate (RejectReason reason)
        {
            c.RejectReason.Add(reason);
            c.SaveChanges();
            int id = reason.id; // Yes it's here
            return id;
        }



        public bool UpdateRejectReasonById(RejectReason reason)
        {
            try
            {
                RejectReason update_record = c.RejectReason.Find(reason.id);
                update_record.name = reason.name;
                update_record.reason_tc = reason.reason_tc;
                update_record.reason_en = reason.reason_en;
                update_record.updated_by = reason.updated_by;
                update_record.updated_datetime = reason.updated_datetime;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }


        public bool RejectReasonDelete(RejectReason reason)
        {

            RejectReason record = c.RejectReason.Find(reason.id);
            if (record != null)
            {
                record.is_deleted = reason.is_deleted;
                record.deleted_by = reason.deleted_by;
                record.deleted_datetime = reason.deleted_datetime;

                int row = c.SaveChanges();

                if (row > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }


        public List<RejectReason> SearchRejectReason(string name)
        {
            List<RejectReason> lst_reason = c.RejectReason.Where(r => r.is_deleted == 0).ToList();

            if(!String.IsNullOrEmpty(name))
            {
                lst_reason = lst_reason.Where(r => r.name.Contains(name)).ToList();
            }

            return lst_reason;
        }

    }
}
