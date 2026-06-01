using ClubsCRM.Model.Model.Table;
using CLubsCRM.Repository;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository.Repository
{
    public class EdmContentRepository: FormWhereClause
    {
        protected readonly dbContext c;
        public EdmContentRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<EdmContent> GetEdmContentList()
        {
            try
            {
                List<EdmContent> lst_edm = c.EdmContent.Where(l => l.is_deleted == 0).OrderByDescending(l => l.created_datetime).ToList();

                return lst_edm;
            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public EdmCampaign GetEdmCampaignByFolderName(string folde_name)
        {
            try
            {
                EdmCampaign edm_campgian = c.EdmCampaign.Where(c => c.FolderName == folde_name).OrderByDescending(c => c.id).FirstOrDefault();

                return edm_campgian;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<EdmFile> GetEdmFileByCampaignId(int campaign_id)
        {
            try
            {
                List<EdmFile> lst_edmfile = c.EdmFile.Where(f => f.EdmCampaignId == campaign_id).ToList();

                return lst_edmfile;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int EdmCampaignCreate(EdmCampaign edm_campaign)
        {
            try
            {
                c.EdmCampaign.Add(edm_campaign);
                c.SaveChanges();
                return edm_campaign.id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public int EdmFileCreate(EdmFile edm_file)
        {
            try
            {
                c.EdmFile.Add(edm_file);
                c.SaveChanges();
                return edm_file.id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public EdmContent GetEdmContentById(string edm_id)
        {
            try
            {
                EdmContent edm_content = c.EdmContent.Where(e => e.is_deleted == 0 && e.id == edm_id).FirstOrDefault();

                return edm_content;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string EdmContentCreate(EdmContent edm_content)
        {
            try
            {
                c.EdmContent.Add(edm_content);
                c.SaveChanges();
                return edm_content.id;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool EdmContentUpdate(EdmContent edm_content)
        {
            try
            {
                EdmContent update_record = c.EdmContent.Find(edm_content.id);
                update_record.projectName = edm_content.projectName;
                update_record.status = edm_content.status;
                update_record.data = edm_content.data;
                update_record.updated_by = edm_content.updated_by;
                update_record.updated_datetime = edm_content.updated_datetime;

                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }



        public DigitalFormCampaign GetDigitalFormCampaignById(int campaign_id)
        {
            try
            {
                DigitalFormCampaign campaign = c.DigitalFormCampaign.Where(l =>l.id == campaign_id && l.is_deleted == 0).FirstOrDefault();
                return campaign;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public DigitalFormCampaign GetDigitalFormCampaignByCampaignCode(string campaign_code)
        {
            try
            {
                DigitalFormCampaign campaign = c.DigitalFormCampaign.Where(l => l.status == 1 && l.campaign_code == campaign_code && l.is_deleted == 0).FirstOrDefault();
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
                List<DigitalFormCampaignQuestion> lst_options = c.DigitalFormCampaignQuestion.Where(l => l.status == 1 && l.campaign_id == campaign_id && l.is_deleted == 0).OrderBy(l => l.display_order).ToList();
                return lst_options;

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public DigitalFormCustomer GetDigitalFormCustomerById(int id)
        {
            try
            {
                return c.DigitalFormCustomer.Where(c => c.id == id).FirstOrDefault();

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<DigitalFormCustomer> GetDigitalFormCustomerByCampaign(int campaign_id)
        {
            try
            {
                return c.DigitalFormCustomer.Where(c => c.campaign_id == campaign_id).ToList();

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<DigitalFormCustomer> GetAllDigitalFormCustomer()
        {
            try
            {
                return c.DigitalFormCustomer.ToList();

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<DigitalFormDeviceModel> GetDeviceModeByCampaignId(int campaign_id)
        {
            try
            {
                return c.DigitalFormDeviceModel.Where(c => c.campaign_id == campaign_id).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public int InsertDigitalFormCustomer(DigitalFormCustomer customer)
        {
            try
            {
                c.DigitalFormCustomer.Add(customer);
                c.SaveChanges();
                return customer.id;

            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public bool UpdateDigitalFormCustomer(int customer_id, string sua_id)
        {
            try
            {
                DigitalFormCustomer update_record = c.DigitalFormCustomer.Find(customer_id);
                update_record.sua_id = sua_id;

                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }


        public bool InsertDigitalFormCustomerAnswer(DigitalFormCustomerAnswer customer_answer)
        {
            try
            {
                c.DigitalFormCustomerAnswer.Add(customer_answer);
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool InsertDigitalFormDeviceModel(DigitalFormDeviceModel device_model)
        {
            try
            {
                c.DigitalFormDeviceModel.Add(device_model);
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool RemoveDigitalFormDeviceModel(int campaign_id)
        {
            try
            {
                c.DigitalFormDeviceModel.RemoveRange(c.DigitalFormDeviceModel.Where(a => a.campaign_id == campaign_id).ToList());
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool UpdateDigitalFormCampaignById(DigitalFormCampaign campaign)
        {
            try
            {
                DigitalFormCampaign update_record = c.DigitalFormCampaign.Find(campaign.id);

                update_record.display_firstname = campaign.display_firstname;
                update_record.firstname_mandatory = campaign.firstname_mandatory;
                update_record.display_lastname = campaign.display_lastname;
                update_record.lastname_mandatory = campaign.lastname_mandatory;
                update_record.display_email = campaign.display_email;
                update_record.email_mandatory = campaign.email_mandatory;
                update_record.display_phone = campaign.display_phone;
                update_record.phone_mandatory = campaign.phone_mandatory;
                update_record.campaign_name_tc = campaign.campaign_name_tc;
                update_record.campaign_name_en = campaign.campaign_name_en;
                update_record.html_tc = campaign.html_tc;
                update_record.html_en = campaign.html_en;
                update_record.url_referral = campaign.url_referral;
                update_record.non_referral_redirect_tc = campaign.non_referral_redirect_tc;
                update_record.non_referral_redirect_en = campaign.non_referral_redirect_en;
                update_record.thankyou_tc = campaign.thankyou_tc;
                update_record.thankyou_en = campaign.thankyou_en;
                update_record.display_consent = campaign.display_consent;
                update_record.consent_tc = campaign.consent_tc;
                update_record.consent_en = campaign.consent_en;
                update_record.display_newsletter = campaign.display_newsletter;
                update_record.newsletter_tc = campaign.newsletter_tc;
                update_record.newsletter_en = campaign.newsletter_en;
                update_record.kv_desktop_tc = campaign.kv_desktop_tc;
                update_record.kv_desktop_en = campaign.kv_desktop_en;
                update_record.kv_mobile_tc = campaign.kv_mobile_tc;
                update_record.kv_mobile_en = campaign.kv_mobile_en;
                update_record.check_type = campaign.check_type;
                update_record.display_interest = campaign.display_interest;
                update_record.interest_mandatory = campaign.interest_mandatory;
                update_record.display_telecom = campaign.display_telecom;
                update_record.telecom_mandatory = campaign.telecom_mandatory;
                update_record.display_imei = campaign.display_imei;
                update_record.imei_mandatory = campaign.imei_mandatory;
                update_record.display_join_clubs = campaign.display_join_clubs;
                update_record.display_cta = campaign.display_cta;
                update_record.cta_type = campaign.cta_type;
                update_record.cta_url_tc = campaign.cta_url_tc;
                update_record.cta_url_en = campaign.cta_url_en;
                update_record.cta_label_tc = campaign.cta_label_tc;
                update_record.cta_label_en = campaign.cta_label_en;
                update_record.check_imei = campaign.check_imei;
                update_record.display_file = campaign.display_file;
                update_record.file_label_tc = campaign.file_label_tc;
                update_record.file_label_en = campaign.file_label_en;
                update_record.file_mandatory = campaign.file_mandatory;
                update_record.kv_desktop_tc = campaign.kv_desktop_tc;
                update_record.kv_desktop_en = campaign.kv_desktop_en;
                update_record.kv_mobile_tc = campaign.kv_mobile_tc;
                update_record.kv_mobile_en = campaign.kv_mobile_en;
                update_record.status = campaign.status;
                update_record.updated_by = campaign.updated_by;
                update_record.updated_datetime = campaign.updated_datetime;
                update_record.close_date = campaign.close_date;
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }

        }


        public bool DigitalFormCampaignDelete(DigitalFormCampaign campaign)
        {
            try
            {
                DigitalFormCampaign update_record = c.DigitalFormCampaign.Find(campaign.id);
                update_record.deleted_by = campaign.deleted_by;
                update_record.deleted_datetime = campaign.deleted_datetime;
                update_record.is_deleted = 1;
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public int DigitalFormQuestionCreate(DigitalFormCampaignQuestion question)
        {
            try
            {
                c.DigitalFormCampaignQuestion.Add(question);
                c.SaveChanges();
                return question.id;

            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public DigitalFormCampaignQuestion GetDigitalFormQuestionById(int question_id)
        {
            try
            {
                return c.DigitalFormCampaignQuestion.Where(q => q.id == question_id && q.is_deleted == 0).FirstOrDefault();

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool UpdateDigitalFormQuestionById(DigitalFormCampaignQuestion question)
        {
            try
            {
                DigitalFormCampaignQuestion update_record = c.DigitalFormCampaignQuestion.Find(question.id);
                update_record.input_type = question.input_type;
                update_record.label_tc = question.label_tc;
                update_record.label_en = question.label_en;
                update_record.mandatory = question.mandatory;
                update_record.option_tc = question.option_tc;
                update_record.option_en = question.option_en;
                update_record.start_date = question.start_date;
                update_record.end_date = question.end_date;
                update_record.max_option = question.max_option;
                update_record.maxlength = question.maxlength;
                update_record.status = question.status;
                update_record.updated_by = question.updated_by;
                update_record.updated_datetime = question.updated_datetime;
                update_record.display_order = question.display_order != 0 ? question.display_order : update_record.display_order;
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }

        }


        public bool DigitalFormQuestionDelete(DigitalFormCampaignQuestion question)
        {
            try
            {
                DigitalFormCampaignQuestion update_record = c.DigitalFormCampaignQuestion.Find(question.id);
                update_record.deleted_by = question.deleted_by;
                update_record.deleted_datetime = question.deleted_datetime;
                update_record.is_deleted = 1;
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }

        }


        public List<DigitalFormQuestionAndAnswer> GetDigitalQuestionAndAnswerByCustomer(int customer_id)
        {
            try
            {
                List<DigitalFormQuestionAndAnswer> question_answer = new List<DigitalFormQuestionAndAnswer>();
                string sql = "select label_tc,answer from DigitalFormCampaignQuestion q left join DigitalFormCustomerAnswer a on q.id = a.question_id where customer_id = @customer_id";

                var @params = new[]{
                   new SqlParameter("@customer_id", customer_id)
                };
                question_answer = c.Database.SqlQuery<DigitalFormQuestionAndAnswer>(sql, @params).ToList();

                return question_answer;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int AddHandraise2026(CE_Handraise_2026 handraise_2026)
        {
            try
            {
                c.CEHandraise2026.Add(handraise_2026);
                c.SaveChanges();
                return handraise_2026.id;

            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public List<DigitalFormCampaignCustomer> SearchCustomer(string campaign_code,string email,string phone)
        {
            try
            {
                string where_clasue = "";
                if(!String.IsNullOrEmpty(campaign_code))
                {
                    where_clasue = where_clasue + " AND campaign_code = '" + RemoveKeywords(campaign_code) + "'";
                }

                if (!String.IsNullOrEmpty(email))
                {
                    where_clasue = where_clasue + " AND email = '" + RemoveKeywords(email) + "'";
                }

                if (!String.IsNullOrEmpty(phone))
                {
                    where_clasue = where_clasue + " AND phone = '" + RemoveKeywords(phone) + "'";
                }

                List<DigitalFormCampaignCustomer> lst_customer = new List<DigitalFormCampaignCustomer>();
                string sql = "SELECT cust.*,c.campaign_code,c.campaign_name_tc, c.campaign_name_en FROM DigitalFormCustomer cust inner join DigitalFormCampaign c on c.id= cust.campaign_id WHERE 1 = 1" + where_clasue;

                lst_customer = c.Database.SqlQuery<DigitalFormCampaignCustomer>(sql).ToList();

                return lst_customer;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public DigitalFormCampaignCustomer GetCampaignCustomerById(int id)
        {
            try
            {

                DigitalFormCampaignCustomer customer_detail = new DigitalFormCampaignCustomer();
                string sql = "SELECT cust.*,c.campaign_code,c.campaign_name_tc, c.campaign_name_en FROM DigitalFormCustomer cust inner join DigitalFormCampaign c on c.id= cust.campaign_id WHERE cust.id = @id";

                var @params = new[]{
                   new SqlParameter("@id", id)
                };

                customer_detail = c.Database.SqlQuery<DigitalFormCampaignCustomer>(sql, @params).FirstOrDefault();

                return customer_detail;

            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
