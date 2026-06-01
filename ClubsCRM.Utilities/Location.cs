using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Utilities
{
    public class LocationUtil
    {
        public string GetGoogleMapLink(int location_id, string lang)
        {

            string google_url = "";
             if(lang == "hk_en")
            {
                if(location_id == 1)
                {
                    google_url = "https://maps.app.goo.gl/CTXM6gieNB9mvx5S9";
                }
                else if(location_id == 54)
                {
                    google_url = "https://maps.app.goo.gl/XRSae6UabhRexkb19";
                }
                else if (location_id == 55)
                {
                    google_url = "https://maps.app.goo.gl/vTuPREQwcPLAaKyq7";
                }
                else if (location_id == 56)
                {
                    google_url = "https://maps.app.goo.gl/vrHkEGHxJLhmWDGd8";
                }
                else if (location_id == 52)
                {
                    google_url = "https://maps.app.goo.gl/tuMYZRuLt2WPvey16";
                }
                else if (location_id == 46)
                {
                    google_url = "https://maps.app.goo.gl/CpzCHFifDNgeuZvA8";
                }
                else if (location_id == 48)
                {
                    google_url = "https://maps.app.goo.gl/x9G156cJsAjYJAZE9";
                }
                else if (location_id == 44)
                {
                    google_url = "https://maps.app.goo.gl/mZTEZo5Bac8AXL7m7";
                }
                else if (location_id == 43)
                {
                    google_url = "https://maps.app.goo.gl/ohwkpLwtUmtvSNCA6";
                }
                else if (location_id == 45)
                {
                    google_url = "https://maps.app.goo.gl/RA5a9ZwS7wWiYToz9";
                }
                else if (location_id == 47)
                {
                    google_url = "https://maps.app.goo.gl/TLTwUZQrK1qHio8a6";
                }
                else if (location_id == 58)
                {
                    google_url = "https://maps.app.goo.gl/UowVGsnZR3n4U4F17";
                }
                else if (location_id == 59)
                {
                    google_url = "https://maps.app.goo.gl/BcrgMN93ryd53F4M8";
                }
                else
                {
                    google_url = "https://maps.app.goo.gl/CTXM6gieNB9mvx5S9";
                }
            }
             else
            {
                if (location_id == 1)
                {
                    google_url = "https://maps.app.goo.gl/w4jcJVrBVZDnqfP1A";
                }
                else if (location_id == 54)
                {
                    google_url = "https://maps.app.goo.gl/JmL1WyTc68qGH2CK7";
                }
                else if (location_id == 55)
                {
                    google_url = "https://maps.app.goo.gl/hcJ9kH4T5rHY3EKo8";
                }
                else if (location_id == 56)
                {
                    google_url = "https://maps.app.goo.gl/HffByCzb4jFCiFun9";
                }
                else if (location_id == 52)
                {
                    google_url = "https://maps.app.goo.gl/24uejWnGoQpMQPoJ8";
                }
                else if (location_id == 46)
                {
                    google_url = "https://maps.app.goo.gl/w2qjJpnyAfLt3HNG9";
                }
                else if (location_id == 48)
                {
                    google_url = "https://maps.app.goo.gl/226hDutp263bwNhW9";
                }
                else if (location_id == 44)
                {
                    google_url = "https://maps.app.goo.gl/gcEmjRofAiu57LsD9";
                }
                else if (location_id == 43)
                {
                    google_url = "https://maps.app.goo.gl/6Wv9U38kc7xJQT1e8";
                }
                else if (location_id == 45)
                {
                    google_url = "https://maps.app.goo.gl/xaqfXfiodnX4Jz59A";
                }
                else if (location_id == 47)
                {
                    google_url = "https://maps.app.goo.gl/dLuh5gjYC7paZwjUA";
                }
                else if (location_id == 58)
                {
                    google_url = "https://maps.app.goo.gl/GrASkYy7Wbv7YT5k8";
                }
                else if (location_id == 59)
                {
                    google_url = "https://maps.app.goo.gl/NiDDJSYdgHq5Snon8";
                }
                else
                {
                    google_url = "https://maps.app.goo.gl/CTXM6gieNB9mvx5S9";
                }
            }

            return google_url;
        }
    }
}
