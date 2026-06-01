using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ClubsCRM.Services.services
{
    public class TrainerServices
    {
        private TrainerRepository _repository;

        public TrainerServices()
        {
            this._repository = new TrainerRepository();
        }

        public CPTHK_Trainer GetTrainerById(int trainer_id)
        {
            try
            {
                CPTHK_Trainer trainer = _repository.GetTrainerById(trainer_id);
                return trainer;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<SelectListItem> GetTrainerSelectList()
        {
            try
            {
                List<SelectListItem> selectListItems = _repository.GetTrainerSelectList();
                return selectListItems;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
