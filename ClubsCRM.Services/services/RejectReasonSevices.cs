using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class RejectReasonSevices
    {
        private RejectReasonRepository _repository;

        public RejectReasonSevices()
        {
            this._repository = new RejectReasonRepository();
        }

        //public List<location> GetLocationByType(string location_type)
        //{          
        //    try
        //    {
        //        List<location> lst_location = _repository.GetLocationByType(location_type);
        //        return lst_location;
        //    }
        //    catch(Exception ex)
        //    {
        //        return null;
        //    }
        //}




        //public location GetLocationById(int location_id)
        //{
        //    try
        //    {
        //        location location = _repository.GetLocationById(location_id);
        //        return location;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}



        public List<RejectReason> GetRejectReasonList()
        {
            return _repository.GetRejectReasonList();
        }


        public RejectReason GetRejectReasonById(int reason_id)
        {
            return _repository.GetRejectReasonById(reason_id);
        }
        public int RejectReasonCreate(RejectReason reason)
        {
            return _repository.RejectReasonCreate(reason);
        }

        public bool UpdateRejectReasonById(RejectReason reason)
        {
            return _repository.UpdateRejectReasonById(reason);
        }

        public bool RejectReasonDelete(RejectReason reason)
        {
            return _repository.RejectReasonDelete(reason);
        }
        public List<RejectReason> SearchRejectReason(string name)
        {
           return _repository.SearchRejectReason(name);
        }
    }
}
