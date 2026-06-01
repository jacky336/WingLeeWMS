using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;


namespace ClubsCRM.Services
{
    public class WarehouseLocationSevices
    {
        private WarehouseLocationRepository _repository;

        public WarehouseLocationSevices()
        {
            this._repository = new WarehouseLocationRepository();
        }

        public List<WarehouseLocation> SearchWarehouseLocation(string location)
        {
            return _repository.SearchWarehouseLocation(location);
        }


        public bool CreateWarehouseLocation(WarehouseLocation location)
        {
            return _repository.CreateWarehouseLocation(location);
        }

        public WarehouseLocation GetWarehouseLocationById(int location_id)
        {
            return _repository.GetWarehouseLocationById(location_id);
        }

        public bool WarehouseLocationUpdate(WarehouseLocation location)
        {
            return _repository.WarehouseLocationUpdate(location);
        }

        public bool WarehouseLocationDelete(WarehouseLocation location)
        {
            return _repository.WarehouseLocationDelete(location);
        }
    }
}
