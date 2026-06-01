using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.General
{
    public class EncKey
    {
        public string keyName { get; set; }
        public string activeVersion { get; set; }
        public List<KeyVersion> versions { get; set; }
    }

    public class KeyVersion
    {
        public string version { get; set; }
        public string state { get; set; }
        public string key { get; set; }
    }
}
