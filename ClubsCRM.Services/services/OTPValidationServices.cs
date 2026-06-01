using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class OTPValidationSevices
    {
        private OTPValidationRepository _repository;

        public OTPValidationSevices()
        {
            this._repository = new OTPValidationRepository();
        }

        public int InsertOPT(OTPValidation otp)
        {
            try
            {
                List<OTPValidation> unsed_record = _repository.GetUnusedOTPByEmail(otp.email);
                if (unsed_record != null)
                {
                    foreach (OTPValidation item in unsed_record)
                    {
                        item.status = "-1";
                        bool update_status = _repository.UpdateOTPStatus(item);
                    }
                }

                int record_id = _repository.InsertOPT(otp);
                return record_id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public bool OPTVerify(OTPValidation otp)
        {
            bool result = false;
            try
            {
                OTPValidation opt_record = _repository.OPTVerify(otp);

                if(opt_record != null)
                {
                    opt_record.status = "1";
                    bool update_recrod = _repository.UpdateOTPStatus(opt_record);

                    if(update_recrod)
                    {
                        result = true;
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool RemoveOldRecord()
        {
            bool result = false;
            try
            {
                bool update_recrod = _repository.RemoveOldRecord();
                result = true;
                return result;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}