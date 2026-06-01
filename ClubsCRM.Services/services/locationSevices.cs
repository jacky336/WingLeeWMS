using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class locationSevices
    {
        private locationRepository _repository;

        public locationSevices()
        {
            this._repository = new locationRepository();
        }

        public List<location> GetLocationByType(string location_type)
        {          
            try
            {
                List<location> lst_location = _repository.GetLocationByType(location_type);
                return lst_location;
            }
            catch(Exception ex)
            {
                return null;
            }
        }
        public location GetLocationById(int location_id)
        {
            try
            {
                location location = _repository.GetLocationById(location_id);
                return location;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<location> GetAllLocation()
        {
            return _repository.GetAllLocation();
        }

        public int locationCreate(location location)
        {
            return _repository.LocationCreate(location);
        }

        public bool UpdateLocationById(location location)
        {
            return _repository.UpdateLocationById(location);
        }

        public bool LocationDelete(location location)
        {
            return _repository.locationDelete(location);
        }
        public List<location> SearchLocation(string type,int status)
        {
           return _repository.SearchLocation(type,status);
        }
    }
}
