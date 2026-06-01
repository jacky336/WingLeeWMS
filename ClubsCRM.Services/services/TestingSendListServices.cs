using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;


namespace ClubsCRM.Services
{
    public class TestingSendListSevices
    {
        private TestingSendListRepository _repository;

        public TestingSendListSevices()
        {
            this._repository = new TestingSendListRepository();
        }
        
        public List<Testing_SendList> GetSendList()
        {
            List<Testing_SendList> lst_testing_send = new List<Testing_SendList>();

            try
            {
                lst_testing_send = _repository.GetTestingSendList();

                return lst_testing_send;

            }
            catch(Exception ex)
            {
                return null;
            }

        }
        
        public List<Testing_SendList> GetSendListByType(int type)
        {
            try
            {
                List<Testing_SendList> testing_send_list = _repository.GetTestingSendList().Where(x => x.type == type).ToList();
                return testing_send_list;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Testing_SendList GetSendListById(int id)
        {
            try
            {
                Testing_SendList sendList = _repository.GetTestingSendListById(id);
                return sendList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Testing_SendList UpdateContactById(Testing_SendList contact)
        {
            try
            {
                Testing_SendList result = _repository.UpdateContactById(contact);
                return result;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int SendListCreate(Testing_SendList sendList)
        {
            try
            {
                int id = _repository.SendListCreate(sendList);
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public bool DeleteSendListById(int id)
        {
            try
            {
                int result = _repository.DeleteTestingSendList(id);
                if (result == 1)
                {
                    return true;
                } 
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<Testing_SendList> SearchSendList(string name, string contact, int type)
        {
            try
            {
                if (String.IsNullOrEmpty(name))
                {
                    name = "";
                }

                if (String.IsNullOrEmpty(contact))
                {
                    contact = "";
                }

                List<Testing_SendList> testing_SendLists = _repository.SearchSendList(name, contact, type);

                return testing_SendLists;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
