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
    public class TestingSendListRepository
    {

        protected readonly dbContext c;
        public TestingSendListRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }

        public Testing_SendList UpdateContactById(Testing_SendList contact)
        {
            try
            {
                Testing_SendList update_record = GetTestingSendListById(contact.id);
                update_record.name = contact.name;
                update_record.contact = contact.contact;
                update_record.type = contact.type;
                c.SaveChanges();
                return update_record;

            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public Testing_SendList GetTestingSendListById(int id)
        {
            try
            {
                Testing_SendList sendList = c.Testing_SendList.Where(x => x.id == id).FirstOrDefault();
                return sendList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Testing_SendList> GetTestingSendList()
        {
            try
            {
                List<Testing_SendList> send_list = c.Testing_SendList.ToList();
                return send_list;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Testing_SendList> SearchSendList(string name, string contact, int type)
        {
            try
            {
                List<Testing_SendList> testing_SendLists = c.Testing_SendList.ToList();
                
                if (type != 100)
                {
                    testing_SendLists = testing_SendLists.Where(l => l.type == type).ToList();
                }
                if (!String.IsNullOrEmpty(name))
                {
                    testing_SendLists = testing_SendLists.Where(l => l.name.ToLower().Contains(name.ToLower())).ToList();
                }
                if (!String.IsNullOrEmpty(contact))
                {
                    testing_SendLists = testing_SendLists.Where(l => l.contact.ToLower().Contains(contact.ToLower())).ToList();
                }

                return testing_SendLists;
            }
            catch(Exception ex)
            {
                return null;
            }
                       
        }

        public int SendListCreate(Testing_SendList sendList)
        {
            try
            {
                c.Testing_SendList.Add(sendList);
                c.SaveChanges();
                int id = sendList.id;
                return id;
            }
            catch(Exception ex)
            {
                return -1;
            }

        }

        public int DeleteTestingSendList(int id)
        {
            try
            {
                Testing_SendList sendList = GetTestingSendListById(id);
                c.Testing_SendList.Remove(sendList);
                c.SaveChanges();
                return 1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


    }
}
