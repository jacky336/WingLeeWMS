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
    public class systemUserSevices
    {
        private SystemUserRepository _repository;

        public systemUserSevices()
        {
            this._repository = new SystemUserRepository();
        }

        /// <summary>
        /// 添加會員
        /// </summary>
        /// <param name="pMember">IMembers实例</param>
        /// <returns></returns>
        public systemUser checkSystemUserLogin(string username)
        {          
            bool result = false;
            try
            {
                systemUser user = _repository.checkLogin(username);
                if (user != null)
                {
                    return user;
                }

                return null;
            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public int SystemUserCreate(systemUser user)
        {
            int result = 0;
            result = _repository.SystemUserCreate(user);
            return result;
        }


        public systemUserRole GetUserRoleByUserId(int user_id)
        {
             return _repository.GetRoleByUserId(user_id);
        }

        public int SystemUserRoleCreate(systemUserRole user)
        {
            int result = 0;
            bool remove_role = _repository.SystemRoleRemove(user.system_user_id);
            if (remove_role)
            {
                result = _repository.SystemUserRoleCreate(user);
            }
            return result;
        }


        public bool UpdateSystemUser(systemUser user)
        {
            bool result = false;
            try
            {
                result = _repository.UpdateSystemUser(user);

                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }


        public bool CheckDuplicatedSystemUser(string username)
        {
            try
            {
                return _repository.CheckedDuplicatedSystemUser(username);
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool SystemUserResetPassword(systemUser system_user)
        {
            try
            {
                return _repository.SystemUserResetPassword(system_user);
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public List<Role> GetSystemUserRole()
        {
            List<Role> lst_role = new List<Role>();
            try
            {
                lst_role = _repository.GetSystemUserRole();


                return lst_role;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public systemUserRole GetRoleByUserId(int id)
        {

            try
            {
                return _repository.GetRoleByUserId(id);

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
                return _repository.GetSystemUserById(id);


            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int RoleCreate(Role model)
        {
            try
            {
                int id = _repository.RoleCreate(model);

                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public bool AccessRoleCreate(List<systemAccessRight> lst_access_right)
        {
            
            try
            {
                if (lst_access_right.Count > 0)
                {
                    bool remove_result = AccessRightRemove(lst_access_right[0].role_id);
                }
                foreach (systemAccessRight access_right in lst_access_right)
                {
                    bool result = _repository.AccessRightCreate(access_right);
                }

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
                 bool result = _repository.AccessRightRemove(role_id);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //public int DeleteRoleAccessRight(int role_id)
        //{
        //    systemAccessRight access_right = _repository.
        //}

        public Role GetRoleById(int id)
        {
            try
            {
                Role role = _repository.GetRoleById(id);
                return role;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Role UpdateRoleById(Role role)
        {
            try
            {
                Role result = _repository.UpdateRoleById(role);
                return result;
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
                List<systemUserByRole> result = _repository.SearchSystemUser(username, role_id);
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<systemUser> GetAllSystemUser()
        {
            return _repository.GetAllSystemUser();
        }
    }
}
