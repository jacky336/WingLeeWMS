using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model;
using ClubsCRM.Model.Model.Table;
using CLubsCRM.Repository.Repository;
using ClubsData.Repository.Repository;

namespace ClubsCRM.Services
{
    public class EventOfferSevices
    {
        private EventOfferRepository _repository;
        private ProductRegReportRepository _report_repository;

        public EventOfferSevices()
        {
            this._repository = new EventOfferRepository();
        }

        /// <summary>
        /// 添加會員
        /// </summary>
        /// <param name="pMember">IMembers实例</param>
        /// <returns></returns>
        public List<Event> GetAllEventList()
        {
            try
            {
                List<Event> lst_event = _repository.GetEventList();
                if (lst_event != null)
                {
                    return lst_event;
                }

                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
