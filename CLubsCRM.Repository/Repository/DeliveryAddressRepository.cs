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
    public class DeliveryAddressRepository: FormWhereClause
    {

        protected readonly dbContext c;
        public DeliveryAddressRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }

        public List<DeliveryAddress> SearchDeliveryAddress(string address)
        {
            try
            {
                List<DeliveryAddress> lst_address = new List<DeliveryAddress>();
                if (String.IsNullOrEmpty(address))
                {
                    lst_address = c.DeliveryAddress.Where(d => d.isDeleted == 0).ToList();
                }
                else
                {
                    lst_address = c.DeliveryAddress.Where(pr => (pr.Company.Contains(address) || pr.InvContact.Contains(address)
                    || pr.InvAddress.Contains(address) || pr.DelContact.Contains(address) || pr.DelAddress.Contains(address)) && pr.isDeleted == 0).ToList();
                }
                return lst_address;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        //public Product SearchDeliveryAddress(string product_code)
        //{
        //    try
        //    {
        //        Product product = c.Product.Where(pr => pr.ProductCode == product_code && pr.isDeleted == 0).FirstOrDefault();
        //        return product;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}



        public bool CreateDeliveryAddress(DeliveryAddress address)
        {
            try
            {
                c.DeliveryAddress.Add(address);
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public DeliveryAddress GetDeliveryAddressById(int address_id)
        {
            try
            {
                DeliveryAddress address = c.DeliveryAddress.Where(a => a.id == address_id && a.isDeleted == 0).FirstOrDefault();
                return address;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool DeliveryAddressUpdate(DeliveryAddress address)
        {
            try
            {
                DeliveryAddress update_record = c.DeliveryAddress.Find(address.id);
                update_record.Company = address.Company;
                update_record.InvContact = address.InvContact;
                update_record.InvAddress = address.InvAddress;
                update_record.InvRegion = address.InvRegion;
                update_record.InvTelCode = address.InvTelCode;
                update_record.InvTel = address.InvTel;
                update_record.InvFaxCode = address.InvFaxCode;
                update_record.InvFax = address.InvFax;
                update_record.DelContact = address.DelContact;
                update_record.DelAddress = address.DelAddress;
                update_record.DelRoute = address.DelRoute;
                update_record.DelTelCode = address.DelTelCode;
                update_record.DelTel = address.DelTel;
                update_record.DelFaxCode = address.DelFaxCode;
                update_record.DelFax = address.DelFax;
                update_record.Remarks = address.Remarks;
                update_record.ApprovalLvl = address.ApprovalLvl;
                update_record.Approver1 = address.Approver1;
                update_record.Approver2 = address.Approver2;
                update_record.Approver3 = address.Approver3;
                update_record.Approver4 = address.Approver4;
                update_record.UpdatedBy = address.UpdatedBy;
                update_record.UpdatedDate = address.UpdatedDate;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeliveryAddressDelete(DeliveryAddress address)
        {
            try
            {
                DeliveryAddress update_record = c.DeliveryAddress.Find(address.id);
                update_record.DeletedBy = address.DeletedBy;
                update_record.DeletedDate = address.DeletedDate;
                update_record.isDeleted = address.isDeleted;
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
