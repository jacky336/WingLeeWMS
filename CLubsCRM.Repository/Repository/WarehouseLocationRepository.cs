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
    public class WarehouseLocationRepository
    {

        protected readonly dbContext c;
        public WarehouseLocationRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<WarehouseLocation> SearchWarehouseLocation(string location)
        {
            try
            {
                List<WarehouseLocation> lst_location = new List<WarehouseLocation>();

                if (!String.IsNullOrEmpty(location))
                {
                    lst_location = c.WarehouseLocation.Where(l => l.isDeleted == 0 && l.Location == location).ToList();
                }
                else
                {
                    lst_location = c.WarehouseLocation.Where(l => l.isDeleted == 0).ToList();
                }

                return lst_location;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public bool CreateWarehouseLocation(WarehouseLocation location)
        {
            try
            {
                c.WarehouseLocation.Add(location);
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public WarehouseLocation GetWarehouseLocationById(int location_id)
        {
            try
            {
                WarehouseLocation location = c.WarehouseLocation.Where(a => a.id == location_id && a.isDeleted == 0).FirstOrDefault();
                return location;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool WarehouseLocationUpdate(WarehouseLocation address)
        {
            try
            {
                WarehouseLocation update_record = c.WarehouseLocation.Find(address.id);
                update_record.Location = address.Location;
                update_record.Remarks = address.Remarks;
                update_record.UpdatedBy = address.UpdatedBy;
                update_record.UpdatedDate = address.UpdatedDate;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool WarehouseLocationDelete(WarehouseLocation location)
        {
            try
            {
                WarehouseLocation update_record = c.WarehouseLocation.Find(location.id);
                update_record.DeletedBy = location.DeletedBy;
                update_record.DeletedDate = location.DeletedDate;
                update_record.isDeleted = location.isDeleted;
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
