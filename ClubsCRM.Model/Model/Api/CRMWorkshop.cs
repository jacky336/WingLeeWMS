using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Api
{
     public class job_CRMWorkshopReminder
    {
        public int id { get; set; }
        public int workshop_detail_id { get; set; }
        public short attend_status { get; set; }
        public DateTime workshop_date { get; set; }
        public DateTime enroll_timestamp { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Lang { get; set; }
        public int NewsLetter { get; set; }
        public string sua_id { get; set; }
        public int change_count { get; set; }
        public string qr_code { get; set; }
        public DateTime? attend_datetime { get; set; }
        public int send_reminder { get; set; }
        public string timeslot { get; set; }
        public string title_eng { get; set; }
        public string title_tc { get; set; }
        public string address_eng { get; set; }
        public string address_tc { get; set; }
        public int location_id { get; set; }
        public string google_link_eng { get; set; }
        public string google_link_tc { get; set; }

        public int workshop_id { get; set; }
    }


}
