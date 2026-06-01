using ClubsCRM.Model.Model.Table;
using CLubsCRM.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository.Repository
{
    public class ProductRepository: FormWhereClause
    {

        protected readonly dbContext c;
        public ProductRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<ProductRegistration> GetProductRegistrationBySuaId(string sua_id)
        {
            try
            {
                List<ProductRegistration> lst_product_reg = c.ProductRegistrations.Where(pr => pr.sua_id == sua_id).OrderByDescending(pr => pr.record_datetime).ToList();
                return lst_product_reg;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int RegisterProduct(ProductRegistration product)
        {
            try
            {
                c.ProductRegistrations.Add(product);
                c.SaveChanges();
                return product.id;
            }
            catch(Exception ex)
            {
                return -1;
            }
        }

        public ProductRegistration GetProductByImei(string serial_number)
        {
            try
            {
                ProductRegistration product = c.ProductRegistrations.Where(pr => pr.serial_number == serial_number).OrderByDescending(p => p.record_datetime).FirstOrDefault();
                return product;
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
        //        ProductRegistration product = c.ProductRegistrations.Where(pr => pr.id == id).FirstOrDefault();
        //        return product;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        public RegistrationApproveRecord GetProductApproveById(int product_reg_id)
        {
            try
            {
                RegistrationApproveRecord approve_product = c.RegistrationApproveRecord.Where(r => r.product_registration_id == product_reg_id).OrderByDescending(p => p.lastModifiedTime).FirstOrDefault();
                return approve_product;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public bool AddRemarks(ProductRegistrationRemarks reg_remark)
        {
            try
            {
                c.ProductRegistrationRemarks.Add(reg_remark);
                c.SaveChanges();
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }


        public bool AddApproveProductRegistrationLog(RegistrationApproveRecord approve_record)
        {
            try
            {
                c.RegistrationApproveRecord.Add(approve_record);
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool ApproveProductRegistration(ProductRegistration product_record)
        {
            try
            {
                ProductRegistration update_record = c.ProductRegistrations.Find(product_record.id);
                update_record.point_gain = product_record.point_gain;
                update_record.status = product_record.status;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool UpdateProductRegistration(ProductRegistration product_record)
        {
            try
            {
                ProductRegistration update_record = c.ProductRegistrations.Find(product_record.id);
                update_record.serial_number = product_record.serial_number;
                update_record.model_name = product_record.model_name;
                update_record.model_code = product_record.model_code;
                update_record.invoice_number = product_record.invoice_number;
                update_record.purchase_price = product_record.purchase_price;
                update_record.purchase_date = product_record.purchase_date;
                update_record.channel_id = product_record.channel_id;
                update_record.product_id = product_record.product_id;
                update_record.invoice_image = product_record.invoice_image;
                update_record.invoice_image2 = product_record.invoice_image2;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool UpdateImage(ProductRegistration product_record)
        {
            try
            {
                ProductRegistration update_record = c.ProductRegistrations.Find(product_record.id);
                update_record.invoice_image = product_record.invoice_image;
                update_record.invoice_image2 = product_record.invoice_image2;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public List<ApproveProductRegistrationModel> SearchProductRegistration(string email, string product_id, string model_name, string imei,int status)
        {
            string sqlWhere = "";

            if (!String.IsNullOrEmpty(email))
            {
                sqlWhere = sqlWhere + " AND email = '" + email + "'";
            }

            if (!String.IsNullOrEmpty(imei))
            {
                sqlWhere = sqlWhere + " AND serial_number = '" + imei + "'";
            }

            if (!String.IsNullOrEmpty(product_id))
            {
                sqlWhere = sqlWhere + " AND pr.id = '" + product_id + "'";
            }

            if (!String.IsNullOrEmpty(model_name))
            {
                sqlWhere = sqlWhere + " AND model_name like '%" + model_name + "%'";
            }

            if (status != 100)
            {
                sqlWhere = sqlWhere + " AND pr.status =" + status;
            }

            try
            {
                List<ApproveProductRegistrationModel> lst_product = new List<ApproveProductRegistrationModel>();
                string sql = "select top 50 pr.id,model_code,purchase_date,purchase_price,serial_number,model_name,point_gain,pr.status,pr.record_datetime, " +
                             "email,first_name,last_name,phoneNumber,default_language,c.title_tc,c.title_eng,invoice_number,invoice_image,invoice_image2,pr.sua_id from ProductRegistration pr " +
                             "inner join[User] u on pr.sua_id = u.sua_id " +
                             "inner join[Channel] c on pr.channel_id = c.id WHERE 1 = 1 " + RemoveKeywords(sqlWhere) +
                             " order by pr.record_datetime desc";


                lst_product = c.Database.SqlQuery<ApproveProductRegistrationModel>(sql).ToList();
                return lst_product;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public ApproveProductRegistrationModel GetApproveProductById(int product_id)
        {
            try
            {
                ApproveProductRegistrationModel product = new ApproveProductRegistrationModel();
                string sql = "select top 50 pr.id,model_code,purchase_date,purchase_price,serial_number,model_name,point_gain,pr.status,pr.record_datetime, " +
                             "email,first_name,last_name,phoneNumber,default_language,c.title_tc,c.title_eng,invoice_number,invoice_image,invoice_image2,pr.sua_id from ProductRegistration pr " +
                             "inner join[User] u on pr.sua_id = u.sua_id " +
                             "inner join[Channel] c on pr.channel_id = c.id WHERE pr.id = @product_id ";

                var @params = new[]{
                   new SqlParameter("@product_id", product_id)
                };

                product = c.Database.SqlQuery<ApproveProductRegistrationModel>(sql, @params).FirstOrDefault();
                return product;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public ApproveDetailModel GetApproveDetail(int product_id)
        {
            try
            {
                ApproveDetailModel approve_detail = new ApproveDetailModel();
                string sql = "select top 1 username as approve_by ,a.lastModifiedTime as approve_datetime ,reason_tc as remark,reason_en as remark_en from RegistrationApproveRecord a " +
                             "  inner join systemUser u on a.lastModifiedBy = u.id " +
                             "  left join RejectReason r on r.id = a.reject_id" + 
                             "  where product_registration_id = @product_id order by a.lastModifiedTime DESC";

                var @params = new[]{
                   new SqlParameter("@product_id", product_id)
                };

                approve_detail = c.Database.SqlQuery<ApproveDetailModel>(sql, @params).FirstOrDefault();
                return approve_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ProductRemarksModel> GetRemarks(int product_id)
        {
            try
            {
                List<ProductRemarksModel> lst_remarks = new List<ProductRemarksModel>();
                string sql = "select username,CreatedDate,remarks from ProductRegistrationRemarks a " +
                             "inner join systemUser u on a.CreatedBy = u.id " +
                             "where pro_reg_id = @product_id order by a.CreatedDate DESC";

                var @params = new[]{
                   new SqlParameter("@product_id", product_id)
                };

                lst_remarks = c.Database.SqlQuery<ProductRemarksModel>(sql, @params).ToList();
                return lst_remarks;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public List<Product> SearchProductByProductCode(string product_code)
        {
            try
            {
                List<Product> lst_product = c.Product.Where(pr => pr.ProductCode.Contains(product_code) && pr.isDeleted == 0).ToList();
                return lst_product;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Product GetProductByProductCode(string product_code)
        {
            try
            {
                Product product = c.Product.Where(pr => pr.ProductCode == product_code && pr.isDeleted == 0).FirstOrDefault();
                return product;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public bool CreateProduct(Product product)
        {
            try
            {
                c.Product.Add(product);
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public Product GetProductById(int product_id)
        {
            try
            {
                Product product = c.Product.Where(pr => pr.id == product_id && pr.isDeleted == 0).FirstOrDefault();
                return product;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool ProductUpdate(Product product)
        {
            try
            {
                Product update_record = c.Product.Find(product.id);
                update_record.ProductNameTC = product.ProductNameTC;
                update_record.ProductNameEN = product.ProductNameEN;
                update_record.DescTC = product.DescTC;
                update_record.DescEN = product.DescEN;
                update_record.Barcode = product.Barcode;
                update_record.Country = product.Country;
                update_record.Cost = product.Cost;
                update_record.Price = product.Price;
                update_record.PackageDescTC = product.PackageDescTC;
                update_record.PackageDescEN = product.PackageDescEN;
                update_record.SmallestQty = product.SmallestQty;
                update_record.InboxQty = product.InboxQty;
                update_record.OutboxQty = product.OutboxQty;
                update_record.CartonQty = product.CartonQty;
                update_record.PalletQty = product.PalletQty;
                update_record.UnitLength = product.UnitLength;
                update_record.UnitHeight = product.UnitHeight;
                update_record.UnitWidth = product.UnitWidth;
                update_record.OuterLength = product.OuterLength;
                update_record.OuterWidth = product.OuterWidth;
                update_record.OuterHeight = product.OuterHeight;
                update_record.NetWeight = product.NetWeight;
                update_record.GrossWeight = product.GrossWeight;
                update_record.COO = product.COO;
                update_record.RemarksTC = product.RemarksTC;
                update_record.RemarksEN = product.RemarksEN;
                update_record.UpdatedBy = product.UpdatedBy;
                update_record.UpdatedDate = product.UpdatedDate;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool ProductDelete(Product product)
        {
            try
            {
                Product update_record = c.Product.Find(product.id);
                update_record.DeletedBy = product.DeletedBy;
                update_record.DeletedDate = product.DeletedDate;
                update_record.isDeleted = product.isDeleted;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
