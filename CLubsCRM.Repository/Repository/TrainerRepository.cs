using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ClubsCRM.Repository.Repository
{
    public class TrainerRepository
    {
        protected readonly dbContext c;
        public TrainerRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }

        public CPTHK_Trainer GetTrainerById(int trainer_id)
        {
            try
            {
                CPTHK_Trainer trainer = c.CTPHKTrainer.Where(l => l.id == trainer_id).FirstOrDefault();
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
                List<CPTHK_Trainer> trainers = c.CTPHKTrainer.Where(l => l.is_deleted == 0).ToList();

                List<SelectListItem> selectListItems = new List<SelectListItem>();
                foreach(CPTHK_Trainer trainer in trainers)
                {
                    SelectListItem item = new SelectListItem
                    {
                        Text = trainer.name_hk_en,
                        Value = trainer.id.ToString()
                    };
                    selectListItems.Add(item);
                }

                return selectListItems;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
