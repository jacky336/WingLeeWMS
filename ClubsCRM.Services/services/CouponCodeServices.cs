using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Services.services
{
    public class CouponCodeServices
    {
        private CouponCodeRepository _repository;

        public CouponCodeServices()
        {
            this._repository = new CouponCodeRepository();
        }

        public AIWorkshop_Code GetAIWorkshopCodeByEnrollmentId(int p_id)
        {
            return _repository.GetAIWorkshopCodeByEnrollmentId(p_id);
        }

        public AIWorkshop_Code GetUnusedAIWorkshopCode()
        {
            return _repository.GetUnusedAIWorkshopCode();
        }


        public bool UpdateAIWorkshopCode(int id, int p_id)
        {
            return _repository.UpdateAIWorkshopCode(id, p_id);
        }

        public Clubs_Revamp_Code GetClubsRevampCode()
        {
            try
            {
                Clubs_Revamp_Code revamp_code = _repository.GetClubsRevampCode();
                return revamp_code;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Clubs_Revamp_Code GetClubsRevampCodeBySuaId(string sua_id)
        {
            try
            {
                Clubs_Revamp_Code revamp_code = _repository.GetClubsRevampCodeBySuaId(sua_id);
                return revamp_code;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public bool UpdateClubsRevampCode(int id, string sua_id)
        {
            try
            {
                return _repository.GetClubsRevampCode(id, sua_id);
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<string> GetUsedCodeList()
        {
            try
            {
                List<string> used_list = _repository.GetUsedCodeList();
                return used_list;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Clubs_Revamp_Code> GetClubsRevampCodeByDate(DateTime record_date, string type)
        {
            try
            {
                List<Clubs_Revamp_Code> codes = _repository.GetClubsRevampCodeByDate(record_date, type);
                return codes;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool UpdateReminderSendStatus(string code, string type)
        {
            try
            {
                bool result = _repository.UpdateReminderSendStatus(code, type);
                return result;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


    }
}
