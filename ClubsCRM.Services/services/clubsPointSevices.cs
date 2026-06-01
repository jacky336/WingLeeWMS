using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model;
using ClubsCRM.Model.Model.Api;
using CLubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class ClubsPointSevices
    {
        private ClubsPointRepository _repository;

        public ClubsPointSevices()
        {
            this._repository = new ClubsPointRepository();
        }

        public List<job_ClubsPointExpiryReminder> GetPointExpiryBefore30Days(string system_date)
        {
            try
            {
                DateTime last_24Month = DateTime.Today.AddMonths(-24);
                DateTime last_23Month = DateTime.Today.AddMonths(-23);
                DateTime last_24Month_firstday = new DateTime(DateTime.Today.AddMonths(-25).Year, DateTime.Today.AddMonths(-25).Month, 1);
                DateTime last_731days = DateTime.Today.AddMonths(-23).AddDays(-1);

                if (!String.IsNullOrEmpty(system_date))
                {
                     last_24Month = DateTime.Parse(system_date).AddMonths(-24);
                     last_23Month = DateTime.Parse(system_date).AddMonths(-23);
                     last_24Month_firstday = new DateTime(DateTime.Parse(system_date).AddMonths(-25).Year, DateTime.Parse(system_date).AddMonths(-25).Month, 1);
                     last_731days = DateTime.Parse(system_date).AddMonths(-23).AddDays(-1);
                }

                //DateTime last_730days = DateTime.Today.AddMonths(-23); //last 2 year
                //DateTime firstDateOfNextMonth = new DateTime(DateTime.Today.AddMonths(-23).Year, DateTime.Today.AddMonths(-23).Month, 1);
                //DateTime last_731days = DateTime.Today.AddMonths(-23).AddDays(-1); //last 2 year and 1 day
                ////string today = DateTime.Now.ToString("yyyy-MM-dd");
                //DateTime today = new DateTime(2024, 3, 17);
                List<job_ClubsPointExpiryReminder> lst_expiry_point_member = new List<job_ClubsPointExpiryReminder>();

                List<job_ClubsPointExpiryReminder> lst_point_gain = _repository.GetAllUserPointGain(last_23Month, last_23Month.AddSeconds(86399));

                foreach (job_ClubsPointExpiryReminder record in lst_point_gain)
                {
                    if (record.point > 0)
                    {
                        List<job_ClubsPointExpiryReminder> user_point = _repository.GetPointHistorydByUser(record.sua_id, last_24Month_firstday, DateTime.Now);

                        //add log
                        foreach (job_ClubsPointExpiryReminder log in user_point)
                        {
                            Console.WriteLine(log.expiry_point);
                            Console.WriteLine(log.record_datetime);
                        }

                        int point_before_30days = user_point.Where(x => x.record_datetime < last_24Month.AddSeconds(86399)).Sum(x => x.point);
                        int point_gain_today = user_point.Where(x => x.record_datetime >= last_23Month && x.record_datetime <= last_23Month.AddSeconds(86399) && x.point > 0).Sum(x => x.point);
                        //int point_used_today = user_point.Where(x => x.record_datetime >= last_23Month && x.record_datetime <= last_23Month.AddSeconds(86399) && x.point < 0).Sum(x => x.point);
                        //int point_used_after_today= user_point.Where(x => x.record_datetime > last_23Month.AddSeconds(86399) && x.point < 0).Sum(x => x.point);
                        int point_used = user_point.Where(x => x.record_datetime >= last_24Month && x.point < 0).Sum(x => x.point);


                        job_ClubsPointExpiryReminder expiry_point_member = new job_ClubsPointExpiryReminder();

                        expiry_point_member.default_language = record.default_language;
                        expiry_point_member.email = record.email;
                        expiry_point_member.first_name = record.first_name;
                        expiry_point_member.redeem_point = record.redeem_point;
                        int temp_point = 0;
                        if(point_before_30days > 0 )
                        {
                            temp_point = point_before_30days + point_used;

                            if(temp_point < 0)
                            {
                                expiry_point_member.expiry_point = point_gain_today + temp_point;
                            }
                            else
                            {
                                expiry_point_member.expiry_point = point_gain_today;
                            }
                        }
                        else
                        {
                            expiry_point_member.expiry_point = point_gain_today + point_used;
                        }

                        if (expiry_point_member.expiry_point > 0)
                        {
                            lst_expiry_point_member.Add(expiry_point_member);

                            Console.WriteLine(expiry_point_member);
                        }
                    }
                }

                return lst_expiry_point_member;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
