using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Services.services
{
    public class ChannelServices
    {
        private ChannelRepository _repository;

        public ChannelServices()
        {
            this._repository = new ChannelRepository();
        }

        public List<Channel> GetChannelList()
        {
            try
            {
                List<Channel> lst_channel = _repository.GetChannelList();
                return lst_channel;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Channel> GetAllChannelList()
        {
            List<Channel> lst_channel = _repository.GetAllChannelList();
            return lst_channel.OrderBy(c => c.id).ToList();
        }

        public List<Channel> SearchChannel()
        {
            try
            {
                List<Channel> lst_channel = _repository.GetChannelList();
                return lst_channel;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Channel> SearchChannel(string title,int status)
        {
            try
            {
                List<Channel> lst_channel = _repository.GetAllChannelList();

                if(!String.IsNullOrEmpty(title))
                {

                    lst_channel = lst_channel.Where(c => c.title_tc.Contains(title) || c.title_eng.Contains(title)).ToList();
                }

                if(status != 100)
                {
                    lst_channel = lst_channel.Where(c => c.status == status).ToList();
                }

                return lst_channel;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Channel GetChannelById(int channel_id)
        {
            return _repository.GetChannelById(channel_id);
        }

        public int ChannelCreate(Channel channel)
        {
            int channel_id =  _repository.ChannelCreate(channel);
            channel.sort_order = channel_id;
            UpdateChannelById(channel);
            return channel_id;
        }

        public bool ChannelDelete(Channel channel)
        {
            return _repository.ChannelDelete(channel);
        }

        public bool UpdateChannelById(Channel channel)
        {
            return _repository.UpdateChannelById(channel);
        }

    }
}
