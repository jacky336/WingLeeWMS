using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class systemMenuSevices
    {
        private SystemMenuRepository _repository;

        public systemMenuSevices()
        {
            this._repository = new SystemMenuRepository();
        }

        public List<systemAccessMenu> GetSystemMenuByRole(int system_user_id)
        {
            List<systemAccessMenu> lst_system_menu = new List<systemAccessMenu>();
            try
            {
                lst_system_menu = _repository.GetSystemMenuByRole(system_user_id);


                return lst_system_menu;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<systemMenuSection> GetSystemMenuSection()
        {
            List<systemMenuSection> lst_system_menu = new List<systemMenuSection>();
            try
            {
                lst_system_menu = _repository.GetSystemMenuSection();


                return lst_system_menu;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<systemAccessType> GetSystemAccessType()
        {
            try
            {
                List<systemAccessType> lst_access_type = _repository.GetSystemAccessType();
                return lst_access_type;
            }
            catch
            {
                return null;
            }
        }



        public List<systemAccessRight> GetAllAccessRight()
        {
            return _repository.GetAllAccessRight();
        }

        public List<systemAccessRight> GetRoleAccessRight(int role_id)
        {
            try
            {
                List<systemAccessRight> lst_role_access_right = _repository.GetRoleAccessRight(role_id);
                return lst_role_access_right;
            }
            catch
            {
                return null;
            }
        }

        public int SectiobCreate(systemMenuSection model)
        {
            try
            {
                int id = _repository.SectionCreate(model);
                model.display_order = id;
                UpdateSectionById(model);

                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public systemMenuSection GetSectionById(int id)
        {
            try
            {
                systemMenuSection workshop = _repository.GetSectoinById(id);
                return workshop;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public systemMenuSection UpdateSectionById(systemMenuSection section)
        {
            try
            {
                systemMenuSection result = _repository.UpdateSectionById(section);
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<systemMenuModule> SearchModule(int section_id)
        {
            try
            {

                List<systemMenuModule> lst_module = _repository.GetModuleBySectionId(section_id);

                return lst_module;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<systemMenuModule> GetSystemMenuModule()
        {
            List<systemMenuModule> lst_system_menu = new List<systemMenuModule>();
            try
            {
                lst_system_menu = _repository.GetSystemMenuModule();


                return lst_system_menu;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<systemMenuModule> GetSystemMenuModuleBySectionId(int section_id)
        {
            List<systemMenuModule> lst_system_menu = new List<systemMenuModule>();
            try
            {
                lst_system_menu = _repository.GetSystemMenuModule().Where(x => x.section_id == section_id).ToList();


                return lst_system_menu;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int ModuleCreate(systemMenuModule model)
        {
            try
            {
                int id = _repository.ModuleCreate(model);
                model.display_order = id;
                UpdateModuleById(model);

                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public systemMenuModule GetModuleById(int id)
        {
            try
            {
                systemMenuModule module = _repository.GetModuleById(id);
                return module;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public systemMenuModule UpdateModuleById(systemMenuModule module)
        {
            try
            {
                systemMenuModule result = _repository.UpdateModuleById(module);
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
