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
    public class GCDMRepository
    {

        protected readonly dbContext c;
        public GCDMRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public int AddGCDMRecord(GCDM_DataLog gcdm_record)
        {
            try
            {
                c.GCDM_DataLog.Add(gcdm_record);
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
