using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class GCDMSevices
    {
        private GCDMRepository _repository;

        public GCDMSevices()
        {
            this._repository = new GCDMRepository();
        }

        public int AddGCDMRecord(GCDM_DataLog gcdm_log)
        {
            try
            {
                int result = _repository.AddGCDMRecord(gcdm_log);
                return result;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
    }
}