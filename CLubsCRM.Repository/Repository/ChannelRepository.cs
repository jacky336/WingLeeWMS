using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository.Repository
{
    public class ChannelRepository
    {
        protected readonly dbContext c;
        public ChannelRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public Channel GetChannelById(int channel_id)
        {
            try
            {
                Channel channel = c.Channel.Where(l => l.id == channel_id).FirstOrDefault();
                return channel;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int ChannelCreate(Channel channel)
        {
            c.Channel.Add(channel);
            c.SaveChanges();
            int id = channel.id; // Yes it's here
            return id;
        }



        public bool UpdateChannelById(Channel channel)
        {
            try
            {
                Channel update_record = c.Channel.Find(channel.id);
                update_record.title_tc = channel.title_tc;
                update_record.title_eng = channel.title_eng;
                update_record.description_tc = channel.description_tc;
                update_record.description_eng = channel.description_eng;
                update_record.district = channel.district;
                update_record.status = channel.status;
                update_record.sort_order = channel.sort_order;
                update_record.lastModifiedBy = channel.lastModifiedBy;
                update_record.lastModifiedTime = channel.lastModifiedTime;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }


        public bool ChannelDelete(Channel channel)
        {

            Channel record = c.Channel.Find(channel.id);
            if (record != null)
            {
                record.status = channel.status;
                record.lastModifiedBy = channel.lastModifiedBy;
                record.lastModifiedTime = channel.lastModifiedTime;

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


        public List<Channel> GetChannelList()
        {
            try
            {
                List<Channel> lst_channel = c.Channel.Where(l => l.status == 1).OrderByDescending(l => l.sort_order).ToList();
                return lst_channel;

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<Channel> GetAllChannelList()
        {
            try
            {
                List<Channel> lst_channel = c.Channel.OrderBy(l => l.id).ToList().OrderByDescending(l => l.sort_order).ToList();
                return lst_channel;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
