using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CLubsCRM.Repository.Repository
{
    public class ProductMonitorListRepository
    {

        protected readonly dbContext c;
        public ProductMonitorListRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<ProductMonitorList> GetProductMonitorList(int prodcut_id)
        {
            try
             {
                if(prodcut_id == 0)
                {
                    //for export report
                    List<ProductMonitorList> _ProductMonitorList = c.EstoreData.ToList();
                    return _ProductMonitorList;
                }
                else
                {
                    List<ProductMonitorList> _ProductMonitorList = c.EstoreData.Where(d => d.WebType == prodcut_id && d.isDeleted == 0).ToList();
                    return _ProductMonitorList;
                }
          
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ProductMonitorWebType> GetProductMonitorWebType()
        {
            try
            {
                List<ProductMonitorWebType> _ProductMonitorWebType = c.EstoreData_WebType.ToList();
                return _ProductMonitorWebType;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

            public int ProductCreate(ProductMonitorList product)
            {
                try
                {
                    c.EstoreData.Add(product);
                c.SaveChanges();
                int id = product.id;
                return id;
                }
                catch (Exception ex)
                {
                Console.WriteLine($"Exception: {ex.Message}");
                return -1;
                }
            }

        public ProductMonitorList GetProductById(int id)
        {
            try
            {
                ProductMonitorList product = c.EstoreData.Where(x => x.id == id && x.Is_updating == 0).FirstOrDefault();
                return product;
            }catch(Exception ex)
            {
                return null;
            }
        }

        public ProductMonitorList UpdateProductById(ProductMonitorList product)
        {
            try
            {
                ProductMonitorList update_record = GetProductById(product.id);
                update_record.ProductType = product.ProductType;
                update_record.ProductCategory = product.ProductCategory;
               update_record.ProductCode = product.ProductCode;
                update_record.IsKeyProduct = product.IsKeyProduct;
                update_record.LastUpdateDatetime = DateTime.Now;

                c.SaveChanges();
                return update_record;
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
                ProductMonitorList delete_record = GetProductById(product.id);
                delete_record.isDeleted = 1;
                delete_record.LastUpdateDatetime = DateTime.Now;

                c.SaveChanges();
                return delete_record;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

     
    }
}
