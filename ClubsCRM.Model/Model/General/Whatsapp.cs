using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.General
{
    public class OmnichatContent
    {
        public string trackId { get; set; }
        public string platform { get; set; }
        public string channelId { get; set; }
        public string to { get; set; }
        public List<MessageType> messages { get; set; }
    }

    public class MessageType
    {
        public string type { get; set; }
        public WhatsppTemplate whatsappTemplate { get; set; }
    }

    public class WhatsppTemplate
    {
        public string name { get; set; }
        public string language { get; set; }

        public List<Component> components { get; set; }
    }

    public class Component
    {
        public string type { get; set; }
        public string index { get; set; }
        public string sub_type { get; set; }
        public List<Parameter> parameters { get; set; }
        //public List<PayloadParameter> payload_parameters { get; set; }
    }

    public class Parameter
    {
        public string type { get; set; }
        public string text { get; set; }
        public string payload { get; set; }
    }

    //public class PayloadParameter
    //{
    //    public string type { get; set; }
    //    public string payload { get; set; }
    //}
}
