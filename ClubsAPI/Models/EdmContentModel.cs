using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class EdmContentModel
    {
        public string ID { get; set; }
        public string projectName { get; set; }
        public string dest_folder { get; set; }
        public string token { get; set; }
        public string  data { get; set; }
        public int created_by { get; set; }
        public string imageFolder { get; set; }

    }
}