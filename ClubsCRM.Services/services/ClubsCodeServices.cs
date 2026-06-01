using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Services.services
{
    public class ClubsCodeServices
    {
        private ClubsCodeRepository _repository;

        public ClubsCodeServices()
        {
            this._repository = new ClubsCodeRepository();
        }

        public bool InsertClubsWelcomeUsedCode(Clubs_Revamp_usedCode code)
        {
            return _repository.InsertClubsWelcomeUsedCode(code);
        }


    }
}
