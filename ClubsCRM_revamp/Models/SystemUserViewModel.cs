using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{
    public class ChnagePasswordViewModel
    {
        public string new_password { set; get; }
        public string confirm_password { set; get; }
    }

    public class SystemUserRoleViewModel
    {
        public List<Role> lst_role { get; set; }
    }


    public class SystemUserListViewModel
    {
        public int role_id { get; set; }
        public string username { get; set; }
        public List<Role> lst_role { get; set; }
        public List<systemUserByRole> lst_user { get; set; }
    }



    public class SystemUserModel
    {
        public int role_id { get; set; }
        public int id { get; set; }

        [Required]
        public string username { get; set; }
        public short Status { get; set; }
        public List<Role> lst_role { get; set; }
    }

    public class RoleViewModel
    {
        public Role role { get; set; }
        public List<systemAccessRight> access_right {get;set;}
        public List<RoleAccessSection> role_access { get; set; }
        public List<systemAccessType> lst_access_type { get; set; }
    }

    public class RoleAccessSection
    {
        public int section_id { get; set; }
        public string section_name { get; set; }
        public List<RoleAccessModule> module { get; set; }


    }

    public class RoleAccessModule
    {
        public int module_id { get; set; }
        public int type { get; set; }
        public string module_name { get; set; }
    }

}