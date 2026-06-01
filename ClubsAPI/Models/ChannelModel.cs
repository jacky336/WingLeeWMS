using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class ChannelModel
    {
        public int channel_id { get; set; }
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public string type { get; set; }

    }
}