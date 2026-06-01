using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;
using ClubsCRM.Utilities;

namespace ClubsCRM.Services
{
    public class MemberSevices
    {
        private MemberRepository _repository;
        public string strKeyEnc = ConfigurationManager.AppSettings["enc_key"].ToString();

        public MemberSevices()
        {
            this._repository = new MemberRepository();
        }
        
        public User MemberLogin(string email, string password, string access_token, int type)
        {
            try
            {
                User user = new User();
                if (type == 1)
                {
                    user = _repository.GetUserByEmail(email);
                }
                else
                {
                    user = _repository.GetUserByAccessToken(access_token);
                }
                return user;

            }
            catch(Exception ex)
            {
                return null;
            }

        }

        public User LoginAuthenication(string access_token, string sign)
        {
            DataEncryptionUtil _data_encryption_util = new DataEncryptionUtil();
            try
            {
                User user = new User();
                if (!String.IsNullOrEmpty(access_token) && !String.IsNullOrEmpty(sign))
                {
                    user = GetUserByAccessToken(access_token);

                    if (user != null)
                    {
                        string check_sign = _data_encryption_util.ComputeMD5Hash(access_token + user.sua_id + strKeyEnc);

                        if (sign == check_sign)
                        {
                            return user;
                        }
                    }
                }

                return null;

            }
            catch (Exception ex)
            {
                return null;
            }

        }


        public List<User> GetUserByCampaignCode(string campaign_code)
        {
            List<User> lst_user = _repository.GetUserByCampaignCode();

            if(!String.IsNullOrEmpty(campaign_code))
            {
                lst_user = lst_user.Where(u => u.campaign_code.Contains(campaign_code)).ToList();
            }
            return lst_user;
        }

        public User GetUserByEmail(string email)
        {
            try
            {
                User user = new User();
                user = _repository.GetUserByEmail(email);
                return user;

            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public List<User> SearchUserRecord(string email,string phone,string sua_id,string campaign_code)
        {
            return _repository.SearchUserRecord(email, phone, sua_id, campaign_code);
        }


        public User GetAllTypeUserByEmail(string email)
        {
            try
            {
                User user = new User();
                user = _repository.GetAllTypeUserByEmail(email);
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
                User user = new User();
                user = _repository.GetUserByPhone(phone);
                return user;

            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public User GetUserByAccessToken(string access_token)
        {
            try
            {
                User user = new User();
                user = _repository.GetUserByAccessToken(access_token);
                return user;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int RegisterMember(User user , UserProfile user_profile)
        {
            try
            {
                User create_user = new User();
                UserProfile create_user_profile = new UserProfile();

                if (user != null && user_profile != null)
                {
                    create_user = _repository.CreateUser(user);
                    if(create_user != null)
                    {
                        create_user_profile = _repository.CreateUserProfile(user_profile);
                    }
                }

                if(create_user != null && create_user_profile != null)
                {
                    return 1;
                }
                else
                {
                    return -1;
                }

            }
            catch (Exception ex)
            {
                return -1;
            }

        }

        public User GetUserBySamsungCode(string samsung_code)
        {
            try
            {
                User user = new User();
                user = _repository.GetUserBySamsungCode(samsung_code);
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
                User user = new User();
                user = _repository.GetUserBySuaId(sua_id);
                return user;

            }
            catch (Exception ex)
            {
                return null;
            }

        }


        public User GetUserById(int id)
        {
                return _repository.GetUserById(id);
        }

        public User GetUserByResetCode(string reset_code)
        {
            try
            {
                User user = new User();
                user = _repository.GetUserByResetCode(reset_code);
                return user;

            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public List<User> CheckDuplicatePhoneNumber(string phone,string sua_id)
        {
            try
            {
                List<User> check_user_phone = new List<User>();
                check_user_phone = _repository.GetUserByPhoneNumber(phone).Where(u => u.sua_id != sua_id).ToList();
                return check_user_phone;

            }
            catch (Exception ex)
            {
                return null;
            }

        }

        //public UserProfile GetUserProfile (string sua_id)
        //{
        //    try
        //    {
        //        UserProfile user_profile = new UserProfile();
        //        user_profile = _repository.GetUserProfile(sua_id);
        //        return user_profile;

        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        public string UpdateLoginCode(string access_code, DateTime expire_date, string sua_id, string sa_access_token)
        {
            try
            {
                string result = _repository.UpdateLoginAccessCode(access_code, expire_date, sua_id, sa_access_token);
                return result;

            }
            catch (Exception ex)
            {
                return "";
            }
        }


        public int UpdateLoginCode(string sua_id)
        {
            try
            {
                int result = _repository.UpdateLoginFailCount(sua_id);
                return result;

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
                int result = _repository.UpdateSamsungAccountCode(samsung_code, sua_id);
                return result;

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
                int result = _repository.ResetPasswordCode(user);
                return result;

            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public bool ResetPassword(User user)
        {
            try
            {
                bool result = _repository.UpdatePassword(user);
                return result;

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
                int result = _repository.UpdateLoginLog(login_log);
                return result;

            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public bool UpdateUserProfile(UserProfile user_profile)
        {
            try
            {
                bool result = _repository.UpdateUserProfile(user_profile);
                return result;

            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool DelinkAccount(string SuaId)
        {
            try
            {
                bool result = _repository.DelinkAccount(SuaId);
                return result;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public int UpdatedClubsMemberInfo(User user)
        {
            try
            {
                int result = _repository.UpdatedClubsMemberInfo(user);
                return result;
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
                bool result = _repository.EditMemberProfile(sua_id, phone, lang, my_favour, popup_count);
                return result;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //public List<Testing_SendList> GetSendListByType(int type)
        //{
        //    try
        //    {
        //        List<Testing_SendList> testing_send_list = _repository.GetTestingSendList().Where(x => x.type == type).ToList();
        //        return testing_send_list;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        //public Testing_SendList GetSendListById(int id)
        //{
        //    try
        //    {
        //        Testing_SendList sendList = _repository.GetTestingSendListById(id);
        //        return sendList;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        //public Testing_SendList UpdateContactById(Testing_SendList contact)
        //{
        //    try
        //    {
        //        Testing_SendList result = _repository.UpdateContactById(contact);
        //        return result;

        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        //public int SendListCreate(Testing_SendList sendList)
        //{
        //    try
        //    {
        //        int id = _repository.SendListCreate(sendList);
        //        return id;
        //    }
        //    catch (Exception ex)
        //    {
        //        return -1;
        //    }
        //}

        //public bool DeleteSendListById(int id)
        //{
        //    try
        //    {
        //        int result = _repository.DeleteTestingSendList(id);
        //        if (result == 1)
        //        {
        //            return true;
        //        } 
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }
        //}

        //public List<Testing_SendList> SearchSendList(string name, string contact, int type)
        //{
        //    try
        //    {
        //        if (String.IsNullOrEmpty(name))
        //        {
        //            name = "";
        //        }

        //        if (String.IsNullOrEmpty(contact))
        //        {
        //            contact = "";
        //        }

        //        List<Testing_SendList> testing_SendLists = _repository.SearchSendList(name, contact, type);

        //        return testing_SendLists;

        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

    }
}
