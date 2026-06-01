using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Services.services
{
    public class DigitalFormServices
    {
        private DigitalFormRepository _repository;

        public DigitalFormServices()
        {
            this._repository = new DigitalFormRepository();
        }

        public List<DigitalFormCampaign> GetAllDigitalFormCampaignList()
        {
            return _repository.GetAllDigitalFormCampaignList();
        }

        public List<DigitalFormCampaign> SearchDigitalForm(string campaign_code, string title, string status)
        {
            try
            {
                List<DigitalFormCampaign> lst_campaign = _repository.GetAllDigitalFormCampaignList();

                if (!String.IsNullOrEmpty(campaign_code))
                {
                    lst_campaign = lst_campaign.Where(c => c.campaign_code == campaign_code).ToList();
                }

                if (!String.IsNullOrEmpty(title))
                {
                    lst_campaign = lst_campaign.Where(c => c.campaign_name_tc.Contains(title) || c.campaign_name_en.Contains(title)).ToList();
                }

                if(status != "All")
                {
                    lst_campaign = lst_campaign.Where(c => c.status == Convert.ToInt32(status)).ToList();
                }

                return lst_campaign;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<DigitalFormCustomer> GetDigitalFormDashboard(int campaign_id = 0, DateTime? start_date = null, DateTime? end_date = null)
        {
            try
            {
                List<DigitalFormCustomer> lst_customer = _repository.GetAllDigitalFormCustomer();

                if (campaign_id != 0)
                {
                    lst_customer = lst_customer.Where(c => c.campaign_id == campaign_id).ToList();
                }

                if (start_date != null)
                {
                    lst_customer = lst_customer.Where(c => c.record_datetime >= start_date).ToList();
                }

                if (end_date != null)
                {
                    lst_customer = lst_customer.Where(c => c.record_datetime <= end_date).ToList();
                }

                return lst_customer;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public int DigitalFormCampaignCreate(DigitalFormCampaign campaign)
        {
            return _repository.DigitalFormCamapaignCreate(campaign);
        }

        public bool InsertDigitalFormDeviceModel(DigitalFormDeviceModel device_model)
        {
            return _repository.InsertDigitalFormDeviceModel(device_model);
        }

        public bool RemoveDigitalFormDeviceModel(int campaign_id)
        {
            return _repository.RemoveDigitalFormDeviceModel(campaign_id);
        }

        public bool DigitalFormCampaignDelete(DigitalFormCampaign campaign)
        {
            return _repository.DigitalFormCampaignDelete(campaign);
        }

        public DigitalFormCampaign GetDigitalFormCampaignByCampaignCode(string campaign_code)
        {
            try
            {
                DigitalFormCampaign campaign = _repository.GetDigitalFormCampaignByCampaignCode(campaign_code);
                return campaign;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<DigitalFormCampaignQuestion> GetDigitalFormCampaignQuestionByCampaignId(int campaign_id)
        {
            try
            {
                List<DigitalFormCampaignQuestion> lst_option = _repository.GetDigitalFormCampaignQuestionByCampaignId(campaign_id);
                return lst_option;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public DigitalFormCampaign GetDigitalFromByCampaignId(int campaign_id)
        {
            return _repository.GetDigitalFormCampaignById(campaign_id);
        }

        public bool UpdateDigitalFormCampaignById(DigitalFormCampaign campaign)
        {
            return _repository.UpdateDigitalFormCampaignById(campaign);
        }

        public List<DigitalFormCustomer> GetDigitalFormCustomerByCampaignId(int campaign_id)
        {
            return _repository.GetDigitalFormCustomerByCampaign(campaign_id);
        }


        public List<DigitalFormCustomer> GetDigitalFormCustomerByImeiAndCampaign(int campaign_id, string imei)
        {
            return _repository.GetDigitalFormCustomerByCampaign(campaign_id).Where(c => c.imei == imei).ToList() ;
        }

        public List<DigitalFormDeviceModel> GetDeviceModeByCampaignId(int campaign_id,string device_model)
        {
            return _repository.GetDeviceModeByCampaignId(campaign_id).Where(c => c.model == device_model).ToList();
        }


        public List<DigitalFormDeviceModel> GetDeviceModeByCampaignId(int campaign_id)
        {
            return _repository.GetDeviceModeByCampaignId(campaign_id);
        }


        public List<DigitalFormCustomer> GetDigitalFormCustomerByPhoneOrEmail(int campaign_id, string email = "",string phone = "")
        {
            List<DigitalFormCustomer> lst_customer = new List<DigitalFormCustomer>();

            if (!String.IsNullOrEmpty(phone))
            {
                lst_customer = _repository.GetDigitalFormCustomerByCampaign(campaign_id).Where(c => c.phone == phone).ToList();
            }

            if (!String.IsNullOrEmpty(email))
            {
                lst_customer = _repository.GetDigitalFormCustomerByCampaign(campaign_id).Where(c => c.email == email).ToList();
            }

            return lst_customer;
        }


        public List<DigitalFormCustomer> GetDigitalFormCustomerByPhoneAndEmail(int campaign_id, string email = "", string phone = "")
        {
            List<DigitalFormCustomer> lst_customer = new List<DigitalFormCustomer>();


            lst_customer = _repository.GetDigitalFormCustomerByCampaign(campaign_id).Where(c => c.phone == phone && c.email == email).ToList();


            return lst_customer;
        }


        public List<DigitalFormCustomer> GetDigitalFormCustomerByEmail(int campaign_id, string email)
        {
            return _repository.GetDigitalFormCustomerByCampaign(campaign_id).Where(c => c.email == email).ToList();
        }


        public int InserDigitalFormCustomer(DigitalFormCustomer customer)
        {
            return _repository.InsertDigitalFormCustomer(customer);
        }

        public bool UpdateDigitalFormCustomer(int customer_id, string sua_id)
        {
            return _repository.UpdateDigitalFormCustomer(customer_id, sua_id);
        }

        public bool InserDigitalFormCustomerAnswer(DigitalFormCustomerAnswer customer_answer)
        {
            return _repository.InsertDigitalFormCustomerAnswer(customer_answer);
        }

        public bool DigitalFormQuestionCreate(DigitalFormCampaignQuestion question)
        {

            int id = _repository.DigitalFormQuestionCreate(question);
            question.display_order = id;
            UpdateDigitalFormQuestionById(question);
            return id > 0 ? true:false;
        }

        public DigitalFormCampaignQuestion GetDigitalFormQuestionById(int question_id)
        {
            return _repository.GetDigitalFormQuestionById(question_id);
        }

        public bool UpdateDigitalFormQuestionById(DigitalFormCampaignQuestion question)
        {
            return _repository.UpdateDigitalFormQuestionById(question);
        }

        public bool DigitalFormQuestionDelete(DigitalFormCampaignQuestion question)
        {
            return _repository.DigitalFormQuestionDelete(question);
        }

        public List<DigitalFormQuestionAndAnswer> GetDigitalQuestionAndAnswerByCustomer(int customer_id)
        {
            return _repository.GetDigitalQuestionAndAnswerByCustomer(customer_id);
        }

        public int AddHandraiser(CE_Handraise_2026 handraise_2026)
        {
            return _repository.AddHandraise2026(handraise_2026);
        }

        public List<DigitalFormCampaignCustomer> SearchCustomer(string campaign_code, string email, string phone)
        {
            return _repository.SearchCustomer(campaign_code, email, phone);
        }

        public DigitalFormCustomer GetDigitalFormCustomerById(int id)
        {
            return _repository.GetDigitalFormCustomerById(id);
        }

        public DigitalFormCampaignCustomer GetDigitalFormCampaignCustomerById(int id)
        {
            return _repository.GetCampaignCustomerById(id);
        }
    }
}
