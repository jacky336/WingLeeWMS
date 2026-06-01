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
    public class locationRepository
    {

        protected readonly dbContext c;
        public locationRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<location> GetLocationByType(string location_type)
        {
            try
            {
                List<location> lst_location = c.Location.Where(l => l.type == location_type && l.is_deleted == 0).OrderBy(l => l.title_tc).ToList();
                return lst_location;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public List<location> GetAllLocation()
        {
            try
            {
                List<location> lst_location = c.Location.Where(l => l.is_deleted == 0).OrderBy(l => l.id).ToList();
                return lst_location;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public location GetLocationById(int location_id)
        {
            try
            {
                location location = c.Location.Where(l => l.id == location_id).FirstOrDefault();
                return location;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int LocationCreate (location location)
        {
            c.Location.Add(location);
            c.SaveChanges();
            int id = location.id; // Yes it's here
            return id;
        }



        public bool UpdateLocationById(location location)
        {
            try
            {
                location update_record = GetLocationById(location.id);
                update_record.title_tc = location.title_tc;
                update_record.title_eng = location.title_eng;
                update_record.address_tc = location.address_tc;
                update_record.address_eng = location.address_eng;
                update_record.google_link_tc = location.google_link_tc;
                update_record.google_link_eng = location.google_link_eng;
                update_record.phone = location.phone;
                update_record.email = location.email;
                update_record.lastModifiedBy = location.lastModifiedBy;
                update_record.lastModifiedTime = location.lastModifiedTime;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }


        public bool locationDelete(location location)
        {

            location record = c.Location.Find(location.id);
            if (record != null)
            {
                record.is_deleted = location.is_deleted;
                record.deleted_by = location.deleted_by;
                record.deleted_datetime = location.deleted_datetime;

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


        public List<location> SearchLocation(string type, int status )
        {
            List<location> lst_location = c.Location.Where(l => l.is_deleted == 0).ToList();

            if(type != "All")
            {
                lst_location = c.Location.Where(l => l.type == type).ToList();
            }

            if(status != 100)
            {
                lst_location = c.Location.Where(l => l.status == status).ToList();
            }

            return lst_location;
        }
    }
}
