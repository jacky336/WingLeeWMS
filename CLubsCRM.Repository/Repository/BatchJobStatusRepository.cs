using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CLubsCRM.Repository.Repository
{
    public class BatchJobStatusRepository
    {

        protected readonly dbContext c;
        public BatchJobStatusRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public BatchJobStatus GetBatchJobById(int id)
        {
            try
            {
                BatchJobStatus batchJob = c.Batch_Job_status.Where(x => x.id == id).FirstOrDefault();
                Console.WriteLine(batchJob);
                return batchJob;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
