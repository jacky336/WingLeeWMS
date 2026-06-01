using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using CLubsCRM.Repository.Repository;
using ClubsData.Repository.Repository;


namespace ClubsCRM.Services
{


    public class ProductMonitorListServices
    {
        private ProductMonitorListRepository _repository;

        private ClubsData.Repository.Repository.DataTableRepository _datatable_repository;

        public ProductMonitorListServices()
        {
            this._repository = new ProductMonitorListRepository();
            this._datatable_repository = new ClubsData.Repository.Repository.DataTableRepository();
        }

        public List<ProductMonitorList> GetProductMonitorList(int prodcut_id)
        {
            try
             {
                List<ProductMonitorList> _ProductMonitorList = _repository.GetProductMonitorList(prodcut_id);
                return _ProductMonitorList;
            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public List<ProductMonitorWebType> GetProductMonitorWebType()
        {
            try
            {
                List<ProductMonitorWebType> _ProductMonitorWebType = _repository.GetProductMonitorWebType();
                return _ProductMonitorWebType;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

       
       public int ProductCreate(ProductMonitorList product)
        {
            try
            {
                int id = _repository.ProductCreate(product);
                product.id = id;
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public ProductMonitorList GetProductById(int id)
        {
            try
            {
                ProductMonitorList product = _repository.GetProductById(id);
                return product;

            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public ProductMonitorList UpdateProductById(ProductMonitorList product)
        {
            try
            {
                ProductMonitorList result = _repository.UpdateProductById(product);
                return result;
            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public ProductMonitorList DeleteProductById(ProductMonitorList product)
        {
            try
            {
                ProductMonitorList result = _repository.DeleteProductById(product);
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        
     
        
        
    }
}
