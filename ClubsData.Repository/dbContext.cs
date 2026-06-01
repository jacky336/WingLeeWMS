using ClubsCRM.Model;
using ClubsCRM.Model.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository
{
    public class dbContext : DbContext
    {
        public dbContext() : base("name=NewSEHKDataConnection")
        {
        }

        //public dbContext() : base("name=DefaultConnection")
        //{
        //}
        //public System.Data.Entity.DbSet<systemUser> SystemUser { get; set; }
        //public System.Data.Entity.DbSet<CRMWorkshop> CRMWorkshop { get; set; }
        //public System.Data.Entity.DbSet<CRMWorkshopDetail> CRMWorkshopDetail { get; set; }
        //public System.Data.Entity.DbSet<CRMWorkshopEnrollment> CRMWorkshopEnrollment { get; set; }
        //public System.Data.Entity.DbSet<location> Location { get; set; }
        //public System.Data.Entity.DbSet<Event> Event { get; set; }
    }

}
