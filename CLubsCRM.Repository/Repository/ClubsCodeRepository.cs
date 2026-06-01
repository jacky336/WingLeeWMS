using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository.Repository
{
    public class ClubsCodeRepository
    {
        protected readonly dbContext c;
        public ClubsCodeRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }

    
        public bool InsertClubsWelcomeUsedCode(Clubs_Revamp_usedCode code)
        {
            try
            {
                c.Clubs_Revamp_usedCode.Add(code);
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
