using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("systemUser")]
    [Serializable]
    public class systemUser
    {
        public int id { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public DateTime? lastLoginTIme { get; set; }
        public string access_token { get; set; }
        public short status { get; set; }
        public int? lastModifiedBy { get; set; }
        public DateTime? lastModifiedTime { get; set; }
        public DateTime? try_login_date { get; set; }
        public int? login_fail_counter { get; set; }
    }

    [Serializable]
    public class systemUserByRole
    {
        public int id { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public DateTime? lastLoginTIme { get; set; }
        public string access_token { get; set; }
        public short status { get; set; }
        public int? lastModifiedBy { get; set; }
        public DateTime? lastModifiedTime { get; set; }
        public DateTime? try_login_date { get; set; }
        public int? login_fail_counter { get; set; }
        public int role_id { get; set; }
        public string role_name { get; set; }

    }

    [Table("systemUserRole")]
    [Serializable]
    public class systemUserRole
    {
        public int id { get; set; }
        public int system_user_id { get; set; }
        public int role_id { get; set; }
        public int? lastModifiedBy { get; set; }
        public DateTime? lastModifiedTime { get; set; }

    }

}
