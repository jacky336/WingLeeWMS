using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;


namespace ClubsCRM.Services
{
    public class OptionServices
    {
        private OptionRepository _repository;

        public OptionServices()
        {
            this._repository = new OptionRepository();
        }
        
        public OptionData GetOptionDataByType(string type)
        {
            try
            {
                OptionData option_data = _repository.GetOptionDataByType(type);
                return option_data;
            }
            catch(Exception ex)
            {
                return null;
            }

        }

        public List<SelectListItem> GetSelectListDataByType(string type)
        {
            OptionData workshop_data = GetOptionDataByType(type);

            List<string> list_option = workshop_data.option_text_eng.Split('|').ToList();

            List<SelectListItem> selectListItems = new List<SelectListItem>();
            foreach (string option in list_option)
            {
                string[] split = option.Split('=');

                if (split[0] == "0")
                {
                    continue;
                }

                SelectListItem item = new SelectListItem
                {
                    Text = split[1].ToString(),
                    Value = split[0].ToString()
                };
                selectListItems.Add(item);
            }

            return selectListItems;
        }
    }
}
