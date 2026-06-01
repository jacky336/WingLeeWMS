using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository
{
    public class DbContextFactory : IDbContextFactory
    {
        private readonly dbContext c;
        public DbContextFactory()
        {
            c = new dbContext();
        }

        public dbContext GetContext()
        {
            return c;
        }


    }

    public interface IDbContextFactory
    {
        dbContext GetContext();
    }
}
