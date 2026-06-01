using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLubsCRM.Repository.Repository
{
    public class EventOfferRepository
    {
        protected readonly dbContext c;
        public EventOfferRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<Event> GetEventList()
        {
            try
            {
                List<Event> lst_location = c.Event.Where(l => l.id > 1236 && l.status == 1).OrderBy(l => l.id).ToList();
                return lst_location;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<EventOfferList> GetEventOfferListByEventId(int event_id)
        {
            try
            {
                List<EventOfferList> lst_event_offer = c.EventOfferList.Where(l => l.event_id == event_id && l.status == 1).OrderBy(l => l.id).ToList();
                return lst_event_offer;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
