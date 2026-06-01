using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository.Repository
{
    public class SystemUserRepository
    {

        protected readonly dbContext c;
        public SystemUserRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public systemUser checkLogin(string username)
        {
            try
            {
                systemUser system_user = c.SystemUser.Where(user => user.username.Equals(username) && user.status == 1).FirstOrDefault();
                return system_user;
            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public int SystemUserCreate(systemUser user)
        {
            try
            {
                c.SystemUser.Add(user);
                c.SaveChanges();
                int id = user.id; // Yes it's here
                return id;
            }
            catch(Exception ex)
            {
                return -1;
            }
        }


        public systemUserRole GetUserRoleByUserId(int user_id)
        {
            try
            {
                return c.SystemUserRole.Where(r => r.system_user_id == user_id).FirstOrDefault();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int SystemUserRoleCreate(systemUserRole user_role)
        {
            try
            {
                c.SystemUserRole.Add(user_role);
                c.SaveChanges();
                int id = user_role.role_id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public bool SystemRoleRemove(int system_user_id)
        {
            try
            {

                List<systemUserRole> user_role = c.SystemUserRole.Where(x => x.system_user_id == system_user_id).ToList();
                c.SystemUserRole.RemoveRange(user_role);
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public systemUserRole GetRoleByUserId(int id)
        {
            try
            {
                systemUserRole role = c.SystemUserRole.Where(r => r.system_user_id == id).FirstOrDefault();
                return role;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public bool CheckedDuplicatedSystemUser(string username)
        {
            try
            { 
                systemUser record = c.SystemUser.Where(x => x.username == username).FirstOrDefault();
                if (record != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
                return false;
            }
        }


        public bool SystemUserResetPassword(systemUser user)
        {
            try
            {
                systemUser record = c.SystemUser.Where(x => x.id == user.id).FirstOrDefault();
                record.login_fail_counter = user.login_fail_counter;

                if (!String.IsNullOrEmpty(user.password))
                {
                    record.password = user.password;
                }

                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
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
            {
                return false;
            }
        }


        public List<Role> GetSystemUserRole()
        {
            try
            {
                List<Role> lst_system_role = c.UserRole.Where(x => x.status == 1).ToList();

                return lst_system_role;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public systemUser GetSystemUserById(int id)
        {
            try
            {
                systemUser system_user = c.SystemUser.Where(x => x.id == id).FirstOrDefault();

                return system_user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<systemUser> GetAllSystemUser()
        {
            try
            {
                List<systemUser> lst_system_user = c.SystemUser.ToList();

                return lst_system_user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public int RoleCreate(Role role)
        {
            try
            {
                c.UserRole.Add(role);
                c.SaveChanges();
                int id = role.id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public bool AccessRightCreate(systemAccessRight access_right)
        {
            try
            {
                c.systemAccessRight.Add(access_right);
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool AccessRightRemove(int role_id)
        {
            try
            {
                List<systemAccessRight> entitiesToRemove = c.systemAccessRight.Where(r => r.role_id == role_id).ToList(); // Replace with your condition
                c.systemAccessRight.RemoveRange(entitiesToRemove);
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public Role GetRoleById(int id)
        {
            try
            {
                Role role = c.UserRole.Where(x => x.id == id && x.status == 1).FirstOrDefault();
                return role;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public int DeleteRoleAccessRight(int role_id)
        {
            try
            {

                List<systemAccessRight> access_right = c.systemAccessRight.Where(x => x.role_id == role_id).ToList();
                c.systemAccessRight.RemoveRange(access_right);
                c.SaveChanges();
                return 1;
            }
            catch(Exception ex)
            {
                return -1;
            }
        }

        public Role UpdateRoleById(Role role)
        {
            try
            {
                Role update_record = GetRoleById(role.id);
                update_record.name = role.name;
                update_record.remark = role.remark;
                update_record.lastModifiedBy = role.lastModifiedBy;
                update_record.lastModifiedTime = role.lastModifiedTime;
                update_record.status = role.status;
                c.SaveChanges();
                return update_record;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public List<systemUserByRole> SearchSystemUser(string username,int role_id)
        {
            try
            {
                string where_sql = "";

                if(!String.IsNullOrEmpty(username))
                {
                    where_sql = where_sql + " AND username like '%" + username + "%'";
                }

                if(role_id != 100)
                {
                    where_sql = where_sql + " AND r.id = " + role_id;
                }


                List<systemUserByRole> lst_user_role = new List<systemUserByRole>();
                string sql = "	select u.*,r.id as role_id,r.name as role_name from systemUser u " +
                             "inner join systemUserRole ur on u.id = ur.system_user_id  " +
                             "inner join Role r on r.id = ur.role_id where 1 = 1 AND u.status = 1 " + where_sql;

                lst_user_role = c.Database.SqlQuery<systemUserByRole>(sql).ToList();

                return lst_user_role;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
