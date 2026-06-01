//using ClubsCRM.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model
{
    public class BaseFunction
    {
        protected DataEncryptionUtil Enc = new DataEncryptionUtil();
        protected string enc_key = ConfigurationManager.AppSettings["enc_key"].ToString();
        protected string Decrypt(string value)
        {
            return Enc.Decrypt(value, enc_key);
        }

    }
}
