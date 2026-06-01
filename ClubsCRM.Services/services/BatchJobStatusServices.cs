using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using CLubsCRM.Repository.Repository;
using ClubsData.Repository.Repository;


namespace ClubsCRM.Services
{


    public class BatchJobStatusServices
    {
       
        private BatchJobStatusRepository _repository;

        public BatchJobStatusServices()
        {
            this._repository = new BatchJobStatusRepository();
        }

            public BatchJobStatus GetBatchJobById(int id)
             {
                try
                {
                    BatchJobStatus batchJob = _repository.GetBatchJobById(id);
                    return batchJob;

                }
                catch(Exception ex)
                {
                    return null;
                }
             }

    }
}
