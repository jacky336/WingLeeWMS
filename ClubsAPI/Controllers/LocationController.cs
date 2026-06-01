using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Services.services;

namespace ClubsAPI.Controllers
{
    public class LocationController : BaseController
    {

        [HttpGet]
        [ActionName("GetLocationByType")]
        public ResultMsg GetLocationByType(int type)
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            string locationType = "";

            try
            {
                if (type == 1)
                {
                    locationType = "redemption_center";
                }
                else if (type == 2)
                {
                    locationType = "worskhop_center";
                }
                
                List<location> lst_location = _location_services.GetLocationByType(locationType);

                List<LocationModel> locationModels = new List<LocationModel>();
                LocationModel init_option = new LocationModel();

                init_option.location_id = 0;
                init_option.title_hk = "所有地點";
                init_option.title_hk_en = "All Locations";

                locationModels.Add(init_option);

                if (lst_location != null)
                {
                    foreach (location location in lst_location)
                    {
                        LocationModel model = new LocationModel();
                        model.location_id = location.id;
                        model.title_hk = location.title_tc;
                        model.title_hk_en = location.title_eng;
                        model.address_hk = location.address_tc;
                        model.address_hk_en = location.address_eng;
                        model.google_url_hk = "";
                        model.google_url_hk_en = "";
                        locationModels.Add(model);
                    }
                }

                result.StatusCode = 200;
                result.Message = "success";
                result.Data = locationModels;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;
        }

        [HttpGet]
        [ActionName("GetChannel")]
        public ResultMsg GetChannel()
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 500;
            result.Message = "fail to get record";

            try
            {
                List<Channel> lst_channel = _channel_servies.GetChannelList();

                List<ChannelModel> channelModels = new List<ChannelModel>();

                if (lst_channel != null)
                {
                    foreach(Channel channel in lst_channel)
                    {
                        ChannelModel model = new ChannelModel();
                        model.channel_id = channel.id;
                        model.title_hk = channel.title_tc;
                        model.title_hk_en = channel.title_eng;

                        if(channel.description_tc == "online store")
                        {
                            model.type = "online";
                        }
                        else
                        {
                            model.type = "retail";
                        }

                        channelModels.Add(model);
                    }
                }

                result.StatusCode = 200;
                result.Message = "success";
                result.Data = channelModels;

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
            }
            return result;

        }


    }
}