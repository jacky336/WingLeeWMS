using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;


namespace ClubsCRM.Services
{
    public class ProductSevices
    {
        private ProductRepository _repository;

        public ProductSevices()
        {
            this._repository = new ProductRepository();
        }

        public List<ProductRegistration> GetProductRegistrationsBySuaId(string sua_id)
        {
            try
            {
                List<ProductRegistration> lst_product_reg = new List<ProductRegistration>();
                lst_product_reg = _repository.GetProductRegistrationBySuaId(sua_id);
                return lst_product_reg;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public int ProductRegister(ProductRegistration product)
        {
            try
            {
                int product_id = _repository.RegisterProduct(product);
                return product_id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public ProductRegistration GetProductByImei(string serial_number)
        {
            try
            {
                ProductRegistration product = _repository.GetProductByImei(serial_number);
                return product;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public ProductRegistration GetDuplicatedProductByImei(string serial_number)
        {
            try
            {
                ProductRegistration product = _repository.GetProductByImei(serial_number);

                if (product != null)
                {
                    if (product.status >= 0)
                    {
                        return product;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        //public ProductRegistration GetProductById(int id)
        //{
        //    try
        //    {
        //        ProductRegistration product = _repository.GetProductById(id);
        //        return product;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

       public bool UpdateProductRegistration(ProductRegistration product)
        {
            return _repository.UpdateProductRegistration(product);
        }

        public bool UpdateImage(ProductRegistration product)
        {
            return _repository.UpdateProductRegistration(product);
        }


        public RegistrationApproveRecord GetApprovedProductById(int product_reg_id)
        {
            try
            {
                RegistrationApproveRecord approve_product = _repository.GetProductApproveById(product_reg_id);
                return approve_product;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ApproveProductRegistrationModel> SearchProductRegisration(string email, string product_id, string model_name, string imei,int status)
        {
            return _repository.SearchProductRegistration(email, product_id, model_name, imei, status);
        }

        public ApproveProductRegistrationModel GetApproveProductById(int product_id)
        {
            return _repository.GetApproveProductById(product_id); ;
        }

        public ApproveDetailModel GetApproveDetail(int product_id)
        {
            return _repository.GetApproveDetail(product_id); ;
        }

        public List<ProductRemarksModel> GetApproveRemark(int product_id)
        {
            return _repository.GetRemarks(product_id); ;
        }

        public bool AddRemark(ProductRegistrationRemarks reg_remarks)
        {
            return _repository.AddRemarks(reg_remarks);
        }

        public bool ApproveProductRegistration(RegistrationApproveRecord approve_record,ProductRegistration product_record)
        {
            bool approve_result = _repository.ApproveProductRegistration(product_record);
            if(approve_result)
            {
                return _repository.AddApproveProductRegistrationLog(approve_record);
            }
            else
            {
                return false;
            }
        }


        public List<Product> SearchProductByProductCode(string product_code)
        {
            return _repository.SearchProductByProductCode(product_code);
        }

        public Product GetProductByProductCode(string product_code)
        {
            return _repository.GetProductByProductCode(product_code);
        }

        public bool CreateProduct(Product product)
        {
            return _repository.CreateProduct(product);
        }

        public Product GetProductById(int product_id)
        {
            return _repository.GetProductById(product_id);
        }

        public bool ProductUpdate(Product product)
        {
            return _repository.ProductUpdate(product);
        }

        public bool ProductDelete(Product product)
        {
            return _repository.ProductDelete(product);
        }
    }
}
