using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.General
{

    public class UploadImageResponse
    {
        public string errmsg { get; set; }
        public int status { get; set; }
        public string filename { get; set; }
        public string filefordb { get; set; }

        public string token { get; set; }

    }

}
