using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class Email
    {
        public string message { get; set; }
    }

    public class Gems_Email
    {
        public string MailCode { get; set; }
        public string FromName { get; set; }
        public string ToMail { get; set; }
        public string FromMail { get; set; }
        public string ToName { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }

    }
}