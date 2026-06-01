using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository.Repository
{
    public class SystemMenuRepository
    {

        protected readonly dbContext c;
        public SystemMenuRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<systemAccessMenu> GetSystemMenuByRole(int system_user_id)
        {
            try
            {
                List<systemAccessMenu> lst_system_menu = new List<systemAccessMenu>();
                string sql = "select access_type,section_name,module_name,sm.controller_prefix,url from systemAccessRight sa " +
                             "  inner join systemMenuModule sm on sa.module_id = sm.id " +
                             "  inner join systemMenuSection ss on ss.id = sm.section_id " +
                             "  inner join systemUserRole sr on sr.role_id = sa.role_id " +
                             " where sr.system_user_id = @system_user_id and sm.is_deleted = 0 and ss.is_deleted = 0 order by ss.display_order,sm.display_order";
                var @params = new[]{
                   new SqlParameter("@system_user_id", system_user_id)
                };
                //lst_system_menu = c.Database.SqlQuery<systemMenu>(sql, @params).ToList();
                lst_system_menu = c.Database.SqlQuery<systemAccessMenu>(sql, @params).ToList();

                return lst_system_menu;
            }
            catch(Exception ex)
            {
                return null;
            }
        }



        public List<systemMenuSection> GetSystemMenuSection()
        {
            try
            {
                List<systemMenuSection> lst_system_menu_section = c.systemMenuSection.Where(x => x.is_deleted == 0).OrderBy(x => x.display_order).ToList();

                return lst_system_menu_section;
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
                List<systemAccessType> lst_access_type = c.systemAccessType.OrderBy(x => x.id).ToList();

                return lst_access_type;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<systemAccessRight> GetAllAccessRight()
        {
            try
            {
                List<systemAccessRight> lst_role_access_right = c.systemAccessRight.ToList();

                return lst_role_access_right;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public List<systemAccessRight> GetRoleAccessRight(int role_id)
        {
            try
            {
                List<systemAccessRight> lst_role_access_right = c.systemAccessRight.Where(r => r.role_id == role_id).ToList();

                return lst_role_access_right;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public int SectionCreate(systemMenuSection section)
        {
            try
            {
                c.systemMenuSection.Add(section);
                c.SaveChanges();
                int id = section.id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public systemMenuSection GetSectoinById(int id)
        {
            try
            {
                systemMenuSection section = c.systemMenuSection.Where(x => x.id == id && x.is_deleted == 0).FirstOrDefault();
                return section;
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
                systemMenuSection update_record = GetSectoinById(section.id);
                update_record.section_name = section.section_name;
                update_record.updated_by = section.updated_by;
                update_record.updated_datetime = section.updated_datetime;
                update_record.display_order = section.display_order != 0 ? section.display_order : update_record.display_order;

                c.SaveChanges();
                return update_record;
            }
            catch (Exception ex)
            {
                return null;
            }

        }



        public List<systemMenuModule> GetSystemMenuModule()
        {
            try
            {
                List<systemMenuModule> lst_system_menu_module = c.systemMenuModule.Where(x => x.is_deleted == 0).OrderBy(x => x.display_order).ToList();

                return lst_system_menu_module;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<systemMenuModule> GetModuleBySectionId(int section_id)
        {
            try
            {
                List<systemMenuModule> lst_module = c.systemMenuModule.Where(x => x.is_deleted == 0).OrderBy(x =>x.section_id).OrderBy(x => x.display_order).ToList();

                if (section_id != 100)
                {
                    lst_module = lst_module.Where(x => x.section_id == section_id).ToList();
                }        

                return lst_module;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public int ModuleCreate(systemMenuModule module)
        {
            try
            {
                c.systemMenuModule.Add(module);
                c.SaveChanges();
                int id = module.id; // Yes it's here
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
                systemMenuModule module = c.systemMenuModule.Where(x => x.id == id && x.is_deleted == 0).FirstOrDefault();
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
                systemMenuModule update_record = GetModuleById(module.id);
                update_record.section_id = module.section_id;
                update_record.controller_prefix = module.controller_prefix;
                update_record.module_name = module.module_name;
                update_record.url = module.url;
                update_record.type = module.type;
                update_record.updated_by = module.updated_by;
                update_record.updated_datetime = module.updated_datetime;
                update_record.display_order = module.display_order != 0 ? module.display_order : update_record.display_order;

                c.SaveChanges();
                return update_record;
            }
            catch (Exception ex)
            {
                return null;
            }

        }



        public bool UpdateSystemUser(systemUser user)
        {

            systemUser record = c.SystemUser.Where(x => x.id == user.id).FirstOrDefault();
            if (record != null)
            {
                record.username = user.username;
                record.password = user.password;
                record.lastLoginTIme = user.lastLoginTIme;
                record.access_token = user.access_token;
                record.status = user.status;
                record.lastModifiedBy = user.lastModifiedBy;
                record.try_login_date = user.try_login_date;
                record.login_fail_counter = user.login_fail_counter;
                int row = c.SaveChanges();

                if (row > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
                return false;
        }

    }
}
