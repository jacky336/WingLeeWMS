using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    //public class JWTContent
    //{
    //    public string header { get; set; }
    //    public string payload { get; set; }
    //    public string signature { get; set; }
    //}

    //public class JWTHeader
    //{
    //    public string alg { get; set; }
    //    public string type { get; set; }
    //}

    //public class JWTPayload
    //{
    //    public string sua_id { get; set; }
    //    public string first_name { get; set; }
    //    public string last_name { get; set; }
    //    public string email { get; set; }
    //    public string phone { get; set; }
    //    public string expire_date { get; set; }
    //    public string access_token { get; set; }
    //    public int point_balance { get; set; }
    //}

    //public class JWTSignature
    //{
    //    public string signature { get; set; }
    //}

    public class LoginAccess
    {
        public string access_token { get; set; }
        public DateTime token_expire_time { get; set; }
        public string signature { get; set; }
    }

    public class ClubsLoginRequest
    {
        public string email { get; set; }
        public string password { get; set; }
        public string samsung_code { get; set; }
        public string access_token_sa { get; set; }
        public string sign_sa { get; set; }
        public int type { get; set; }

    }

    public class AccessToken
    {
        public string access_token { get; set; }
        public int refresh_token_expires_in { get; set; }
        public int refresh_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public string userId { get; set; }
        public int access_token_expires_in { get; set; }
    }

    public class SamsungAccInfo
    {
        public string sub { get; set; }
        public string family_name { get; set; }
        public string given_name { get; set; }
        public string birthdate { get; set; }
        public string preferred_username { get; set; }
        public string email { get; set; }

        public bool email_verified;
    }

    public class SSOViewMOdel_test
    {
        public string message { get; set; }
        public string redirect_url { get; set; }
        public string access_token { get; set; }
        public string sua_id { get; set; }
        public string sign { get; set; }
        public string hashed_guid { get; set; }
        public string family_name { get; set; }
        public string given_name { get; set; }
        public string birthdate { get; set; }
        public string preferred_username { get; set; }
        public string email { get; set; }

        public bool email_verified;
        public string code { get; set; }
        public string state { get; set; }
    }
}