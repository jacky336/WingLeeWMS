using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;


namespace ClubsCRM.Services
{
    public class DeliveryAddressSevices
    {
        private DeliveryAddressRepository _repository;

        public DeliveryAddressSevices()
        {
            this._repository = new DeliveryAddressRepository();
        }

        public List<DeliveryAddress> SearchDeliveryAddress(string product_code)
        {
            return _repository.SearchDeliveryAddress(product_code);
        }


        public bool CreateDeliveryAddress(DeliveryAddress address)
        {
            return _repository.CreateDeliveryAddress(address);
        }

        public DeliveryAddress GetDeliveryAddressById(int product_id)
        {
            return _repository.GetDeliveryAddressById(product_id);
        }

        public bool DeliveryAddressUpdate(DeliveryAddress address)
        {
            return _repository.DeliveryAddressUpdate(address);
        }

        public bool DeliveryAddressDelete(DeliveryAddress address)
        {
            return _repository.DeliveryAddressDelete(address);
        }
    }
}
