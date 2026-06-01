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
    public class MemberRepository
    {

        protected readonly dbContext c;
        public MemberRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<User> GetUserByCampaignCode()
        {
            try
            {
                List<User> lst_user = c.Users.Where(l => l.campaign_code != null).ToList();
                return lst_user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public User GetUserByEmail(string email)
        {
            try
            {
                User user = c.Users.Where(l => l.email == email && l.status >= 0 && (l.member_type == 1 || l.member_type == 2)).FirstOrDefault();
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<User> SearchUserRecord(string email, string phone,string sua_id,string campaign_code)
        {
            try
            {
                IQueryable<User> query = c.Users;

                if (!string.IsNullOrWhiteSpace(email))
                    query = query.Where(u => u.email == email);

                if (!string.IsNullOrWhiteSpace(phone))
                    query = query.Where(u => u.phoneNumber == phone);

                if (!string.IsNullOrWhiteSpace(sua_id))
                    query = query.Where(u => u.sua_id == sua_id );

                if (!string.IsNullOrWhiteSpace(campaign_code))
                    query = query.Where(u => u.campaign_code.Contains(campaign_code));

                query = query.Where(u => u.status >= 0);

                return query.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public User GetAllTypeUserByEmail(string email)
        {
            try
            {
                User user = c.Users.Where(l => l.email == email && l.status >= 0).FirstOrDefault();
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public User GetUserByPhone(string phone)
        {
            try
            {
                User user = c.Users.Where(l => l.phoneNumber == phone && l.status >= 0).FirstOrDefault();
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<User> GetUserByPhoneNumber(string phone)
        {
            try
            {
                List<User> lst_user = c.Users.Where(l => l.phoneNumber == phone && l.status >= 0).ToList();
                return lst_user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public User CreateUser(User user)
        {
            try
            {
                c.Users.Add(user);
                c.SaveChanges();
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public UserProfile CreateUserProfile(UserProfile user_profile)
        {
            try
            {
                c.UserProfile.Add(user_profile);
                c.SaveChanges();
                return user_profile;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public User GetUserBySamsungCode(string samsung_code)
        {
            User user = new User();
            try
            {
                user = c.Users.Where(l => l.samsung_code == samsung_code && l.status >= 0).FirstOrDefault();
                return user;
            }
            catch (Exception ex)
            {
                user.samsung_code = "error";
                return user;
            }
        }


        public User GetUserByAccessToken(string access_token)
        {
            try
            {
                User user = c.Users.Where(l => l.access_token == access_token && l.status >= 0 && l.token_expire_time > DateTime.Now).FirstOrDefault();
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public User GetUserBySuaId(string sua_id)
        {
            try
            {
                User user = c.Users.Where(l => l.sua_id == sua_id && l.status >= 0).FirstOrDefault();
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public User GetUserById(int id)
        {
            try
            {
                User user = c.Users.Where(l => l.id == id).FirstOrDefault();
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public User GetUserByResetCode(string reset_code)
        {
            try
            {
                User user = c.Users.Where(l => l.reset_password_code == reset_code && l.status >= 0).FirstOrDefault();
                return user;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public UserProfile GetUserProfile (string sua_id)
        {
            try
            {
                UserProfile user_profile = c.UserProfile.Where(l => l.sua_id == sua_id).FirstOrDefault();
                return user_profile;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string UpdateLoginAccessCode(string access_code, DateTime expire_time, string sua_id,string sa_access_token)
        {
            try
            {
                User update_record = c.Users.Find(sua_id);
                update_record.access_token = access_code;
                update_record.token_expire_time = expire_time;
                update_record.login_fail_counter = 0;
                update_record.last_login_time = DateTime.Now;
                update_record.sa_access_token = sa_access_token;
                c.SaveChanges();
                return access_code;
            }
            catch (Exception ex)
            {
                return "-1";
            }

        }

        public int UpdateLoginFailCount(string sua_id)
        {
            try
            {
                User update_record = c.Users.Find(sua_id);
                update_record.login_fail_counter += 1;
                update_record.try_login_date = DateTime.Now;
                c.SaveChanges();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }

        public int UpdateSamsungAccountCode(string samsung_code, string sua_id)
        {
            try
            {
                User update_record = c.Users.Find(sua_id);
                update_record.samsung_code = samsung_code;
                c.SaveChanges();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }


        public int ResetPasswordCode(User user)
        {
            try
            {
                User update_record = c.Users.Find(user.sua_id);
                update_record.reset_password_code = user.reset_password_code;
                update_record.password_timestamp = user.password_timestamp;
                c.SaveChanges();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }

        public int UpdatedClubsMemberInfo(User user)
        {
            try
            {
                User update_record = c.Users.Find(user.sua_id);
                update_record.clubs_email = user.clubs_email;
                update_record.clubs_phone = user.clubs_phone;
                update_record.email = user.email;
                //update_record.phoneNumber = user.phoneNumber;
                update_record.first_name = user.first_name;
                update_record.last_name = user.last_name;
                //update_record.date_of_birth = user.date_of_birth;
                update_record.is_editable = user.is_editable;
                update_record.member_type = user.member_type;
                update_record.sa_access_token = user.sa_access_token;
                update_record.sa_link_datetime = user.sa_link_datetime;
                update_record.campaign_code = user.campaign_code;
                c.SaveChanges();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public bool DelinkAccount(string SuaId)
        {

            try
            {
                User update_record = c.Users.Find(SuaId);
                update_record.samsung_code = null;
                update_record.member_type = 1;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool UpdateUserProfile(UserProfile user_profile)
        {

            try
            {
                UserProfile update_record = GetUserProfile(user_profile.sua_id);
                update_record.redeem_point = user_profile.redeem_point;
                update_record.record_datetime = user_profile.record_datetime;
                update_record.default_language = user_profile.default_language;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
         }

        public bool UpdatePassword(User user)
        {

            try
            {
                User update_record = c.Users.Find(user.sua_id);
                update_record.password = user.password;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public int UpdateLoginLog(LoginRecords login_log)
        {
            try
            {
                c.LoginRecords.Add(login_log);
                c.SaveChanges();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }

        }

        public bool EditMemberProfile(string sua_id, string phone, string lang, string my_favour,bool popup_count)
        {
            try
            {
                User update_record_user = c.Users.Find(sua_id);
                UserProfile update_record_userProfile = GetUserProfile(sua_id);

                if (!String.IsNullOrEmpty(phone))
                {
                    update_record_user.phoneNumber = phone;
                    update_record_user.is_editable = 0;
                }
                if (!String.IsNullOrEmpty(lang))
                {
                    //update_record_userProfile.default_language = lang;
                    update_record_user.default_language = lang;
                }
                if (!String.IsNullOrEmpty(my_favour))
                {
                    update_record_user.my_favour = my_favour;
                }

                if(popup_count)
                {
                    update_record_user.popup_count += 1;
                }
                
                   
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
