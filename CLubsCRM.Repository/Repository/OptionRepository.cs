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
    public class OptionRepository
    {

        protected readonly dbContext c;
        public OptionRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public OptionData GetOptionDataByType(string type)
        {
            try
            {
                OptionData option_data = c.OptionData.Where(r => r.option_key == type).FirstOrDefault();
                return option_data;

            }
            catch (Exception ex)
            {
                return null;
            }
        }      

    }
}
