using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Services.services
{
    public class EdmContentServices
    {
        private EdmContentRepository _repository;

        public EdmContentServices()
        {
            this._repository = new EdmContentRepository();
        }

        public List<EdmContent> GetEdmContentList(string projectName)
        {
            try
            {
                List<EdmContent> lst_campaign = _repository.GetEdmContentList();

                if (!String.IsNullOrEmpty(projectName))
                {
                    lst_campaign = lst_campaign.Where(c => c.projectName.Contains(projectName)).ToList();
                }

                return lst_campaign;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public EdmContent GetEdmContentById(string edm_id)
        {
            return _repository.GetEdmContentById(edm_id);
        }



        public string EdmContentCreate(EdmContent edm_content)
        {
            return _repository.EdmContentCreate(edm_content);
        }

        public int EdmCampaignCreate(EdmCampaign edm_campaign)
        {
            return _repository.EdmCampaignCreate(edm_campaign);
        }

        public int EdmFileCreate(EdmFile edm_file)
        {
            return _repository.EdmFileCreate(edm_file);
        }

        public EdmCampaign GetEdmCampaignByFolderName(string folder_name)
        {
            return _repository.GetEdmCampaignByFolderName(folder_name);
        }

        public List<EdmFile> GetEdmFileByCampaignId(int campaign_id)
        {
            return _repository.GetEdmFileByCampaignId(campaign_id);
        }

        public bool EdmContentUpdate(EdmContent edm_content)
        {
            return _repository.EdmContentUpdate(edm_content);
        }

    }
}
