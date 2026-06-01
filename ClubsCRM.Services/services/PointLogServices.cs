using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class PointLogSevices
    {
        private PointLogRepository _repository;

        public PointLogSevices()
        {
            this._repository = new PointLogRepository();
        }

        public List<PointHistory> GetPointLogBySuaId(string sua_id)
        {
            try
            {
                List<PointHistory> lst_point_log = _repository.GetPointLogBySuaId(sua_id);
                return lst_point_log;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<PointHistory> GetOldPointWallet(in List<PointHistory> total_point_wallet)
        {
            try
            {
                DateTime old_system_enddate = DateTime.ParseExact("2025-09-19", "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

                List<PointHistory> old_point_gain_log = total_point_wallet.Where(p => p.record_datetime < old_system_enddate && (p.related_table != "gain_product_reg" && p.related_table != "gain_bday") && p.point > 0).OrderBy(p => p.record_datetime).ToList();
                List<PointHistory> old_point_use_log = total_point_wallet.Where(p => p.point <= 0 && (p.related_table != "redeem_coupon_point" && p.related_table != "redeem_reward_point")).ToList();

                List<PointHistory> old_point_wallet = new List<PointHistory>();

                //int sum_used_product = Math.Abs(old_point_use_log.Sum(p => p.point));

                //foreach (PointHistory product_gain in old_point_gain_log)
                //{

                //    sum_used_product = sum_used_product - product_gain.point;

                //    if (sum_used_product < 0)
                //    {
                //        product_gain.point = sum_used_product * -1;
                //        sum_used_product = 0;
                //        if (product_gain.point > 0)
                //        {
                //            old_point_wallet.Add(product_gain);
                //        }
                //    }

                //}

                return old_point_wallet;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<PointHistory> GetPointWallet(in List<PointHistory> total_point_wallet, DateTime start_date, DateTime end_date,int point_cycle_id)
        {
            try
            {
                List<PointHistory> point_gain_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && p.point > 0 && p.point_cycle_id == point_cycle_id).OrderBy(p => p.record_datetime).ToList();
                List<PointHistory> point_used_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && (p.related_table == "redeem_coupon_point" || p.related_table == "redeem_reward_point") && p.point_cycle_id == point_cycle_id).OrderBy(p => p.record_datetime).ToList();

                List<PointHistory> point_wallet = new List<PointHistory>();

                int sum_point_used = Math.Abs(point_used_log.Sum(p => p.point));

                foreach (PointHistory product_gain in point_gain_log)
                {

                    sum_point_used = sum_point_used - product_gain.point;

                    if (sum_point_used < 0)
                    {
                        //product_gain.point = sum_used_product * -1;
                        PointHistory new_point_history = new PointHistory
                        {
                            point = sum_point_used * -1,
                            id = product_gain.id,
                            record_id = product_gain.record_id,
                            description = product_gain.description,
                            record_datetime = product_gain.record_datetime,
                            record_timestamp = product_gain.record_timestamp,
                            related_table = product_gain.related_table,
                            sua_id = product_gain.sua_id
                        };

                        sum_point_used = 0;
                        if (new_point_history.point > 0)
                        {

                            point_wallet.Add(new_point_history);
                        }
                    }

                }

                return point_wallet;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<PointHistory> GetValidPointWallet(in List<PointHistory> total_point_wallet, DateTime start_date, DateTime end_date)
        {
            try
            {
                List<PointHistory> valid_point_gain_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && p.point > 0).OrderBy(p => p.record_datetime).ToList();
                List<PointHistory> valid_used_point_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && p.related_table == "redeem_coupon_point" || p.related_table == "redeem_reward_point").OrderBy(p => p.record_datetime).ToList();
                int valid_product_point = 100000 - Math.Abs(valid_used_point_log.Sum(p => p.point));

                List<PointHistory> valid_product_point_wallet = new List<PointHistory>();

                int sum_used_product = Math.Abs(valid_used_point_log.Sum(p => p.point));

                foreach (PointHistory product_gain in valid_point_gain_log)
                {
                    sum_used_product = sum_used_product - product_gain.point;

                    if (sum_used_product < 0)
                    {
                        //product_gain.point = sum_used_product * -1;

                        PointHistory new_point_history = new PointHistory
                        {
                            point = sum_used_product * -1,
                            id = product_gain.id,
                            record_id = product_gain.record_id,
                            description = product_gain.description,
                            record_datetime = product_gain.record_datetime,
                            record_timestamp = product_gain.record_timestamp,
                            related_table = product_gain.related_table,
                            sua_id = product_gain.sua_id
                        };

                        sum_used_product = 0;
                        if (new_point_history.point > 0)
                        {
                            if (valid_product_point > new_point_history.point)
                            {
                                valid_product_point = valid_product_point - new_point_history.point;
                            }
                            else
                            {
                                new_point_history.point = valid_product_point;

                            }
                            valid_product_point_wallet.Add(new_point_history);
                        }
                    }

                }

                return valid_product_point_wallet;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        //public List<PointHistory> GetValidProductPointRewardsWallet(in List<PointHistory> total_point_wallet, DateTime start_date, DateTime end_date)
        //{
        //    try
        //    {
        //        List<PointHistory> valid_product_gain_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && p.related_table == "gain_product_reg").OrderBy(p => p.record_datetime).ToList();
        //        List<PointHistory> valid_used_product_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && (p.related_table == "redeem_coupon_product_reg" || p.related_table == "redeem_rewards_product_reg")).OrderBy(p => p.record_datetime).ToList();
        //        int valid_product_reward_point = 30000 - Math.Abs(valid_used_product_log.Sum(p => p.point));


        //        List<PointHistory> valid_product_point_reward_wallet = new List<PointHistory>();

        //        int sum_used_product = Math.Abs(valid_used_product_log.Sum(p => p.point));

        //        foreach (PointHistory product_gain in valid_product_gain_log)
        //        {

        //            sum_used_product = sum_used_product - product_gain.point;

        //            if (sum_used_product < 0)
        //            {
        //                //product_gain.point = sum_used_product * -1;

        //                PointHistory new_point_history = new PointHistory
        //                {
        //                    point = sum_used_product * -1,
        //                    id = product_gain.id,
        //                    record_id = product_gain.record_id,
        //                    description = product_gain.description,
        //                    record_datetime = product_gain.record_datetime,
        //                    record_timestamp = product_gain.record_timestamp,
        //                    related_table = product_gain.related_table,
        //                    sua_id = product_gain.sua_id
        //                };

        //                sum_used_product = 0;
        //                if (new_point_history.point > 0)
        //                {
        //                    if (valid_product_reward_point > new_point_history.point)
        //                    {
        //                        valid_product_reward_point = valid_product_reward_point - new_point_history.point;
        //                    }
        //                    else
        //                    {
        //                        new_point_history.point = valid_product_reward_point;

        //                    }

        //                    valid_product_point_reward_wallet.Add(new_point_history);
        //                }
        //            }

        //        }

        //        return valid_product_point_reward_wallet;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        //public List<PointHistory> GetBdayPointWallet(in List<PointHistory> total_point_wallet, DateTime start_date, DateTime end_date)
        //{
        //    try
        //    {
        //        List<PointHistory> bday_gain_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && p.related_table == "gain_bday").OrderBy(p => p.record_datetime).ToList();
        //        List<PointHistory> used_bday_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && (p.related_table == "redeem_coupon_bday" || p.related_table == "redeem_rewards_bday")).OrderBy(p => p.record_datetime).ToList();

        //        List<PointHistory> bdday_point_wallet = new List<PointHistory>();

        //        int sum_used_bday = Math.Abs(used_bday_log.Sum(p => p.point));

        //        foreach (PointHistory product_gain in bday_gain_log)
        //        {

        //            sum_used_bday = sum_used_bday - product_gain.point;

        //            if (sum_used_bday < 0)
        //            {
        //                //product_gain.point = sum_used_bday * -1;


        //                PointHistory new_point_history = new PointHistory
        //                {
        //                    point = sum_used_bday * -1,
        //                    id = product_gain.id,
        //                    record_id = product_gain.record_id,
        //                    description = product_gain.description,
        //                    record_datetime = product_gain.record_datetime,
        //                    record_timestamp = product_gain.record_timestamp,
        //                    related_table = product_gain.related_table,
        //                    sua_id = product_gain.sua_id
        //                };


        //                sum_used_bday = 0;
        //                if (new_point_history.point > 0)
        //                {
        //                    bdday_point_wallet.Add(new_point_history);
        //                }
        //            }
        //        }

        //        return bdday_point_wallet;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}


        //public List<PointHistory> GetValidBdayPointWallet(in List<PointHistory> total_point_wallet, DateTime start_date, DateTime end_date)
        //{
        //    try
        //    {
        //        List<PointHistory> valid_bday_gain_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && p.related_table == "gain_bday").OrderBy(p => p.record_datetime).ToList();
        //        List<PointHistory> valid_used_bday_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && (p.related_table == "redeem_coupon_bday" || p.related_table == "redeem_rewards_bday")).OrderBy(p => p.record_datetime).ToList();
        //        int valid_bday_reward_point = 200000 - Math.Abs(valid_used_bday_log.Sum(p => p.point));


        //        List<PointHistory> valid_bdday_point_wallet = new List<PointHistory>();

        //        int sum_used_bday = Math.Abs(valid_used_bday_log.Sum(p => p.point));

        //        foreach (PointHistory product_gain in valid_bday_gain_log)
        //        {

        //            sum_used_bday = sum_used_bday - product_gain.point;

        //            if (sum_used_bday < 0)
        //            {
        //                //product_gain.point = sum_used_bday * -1;

        //                PointHistory new_point_history = new PointHistory
        //                {
        //                    point = sum_used_bday * -1,
        //                    id = product_gain.id,
        //                    record_id = product_gain.record_id,
        //                    description = product_gain.description,
        //                    record_datetime = product_gain.record_datetime,
        //                    record_timestamp = product_gain.record_timestamp,
        //                    related_table = product_gain.related_table,
        //                    sua_id = product_gain.sua_id
        //                };

        //                sum_used_bday = 0;
        //                if (new_point_history.point > 0)
        //                {
        //                    if (valid_bday_reward_point > new_point_history.point)
        //                    {
        //                        valid_bday_reward_point = valid_bday_reward_point - new_point_history.point;
        //                    }
        //                    else
        //                    {
        //                        new_point_history.point = valid_bday_reward_point;

        //                    }

        //                    valid_bdday_point_wallet.Add(new_point_history);
        //                }
        //            }
        //        }

        //        return valid_bdday_point_wallet;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}
        public List<PointHistory> GetOldPointUsed(in List<PointHistory> total_point_wallet)
        {
            try
            {
                List<PointHistory> used_product_log = total_point_wallet.Where(p => p.record_datetime <= new DateTime(2025,09,19,0,0,0) || p.related_table == "redeem_coupon_old_point" || p.related_table == "redeem_reward_old_point").OrderBy(p => p.record_datetime).ToList();
                return used_product_log;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<PointHistory> GetPointUsed(in List<PointHistory> total_point_wallet, DateTime start_date, DateTime end_date,int point_cycle_id)
        {
            try
            {
                List<PointHistory> used_product_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && (p.related_table == "redeem_coupon_point") && p.point_cycle_id == point_cycle_id).OrderBy(p => p.record_datetime).ToList();
                return used_product_log;

            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<PointHistory> GetRewardConverted(in List<PointHistory> total_point_wallet, DateTime start_date, DateTime end_date,int point_cycle_id)
        {
            try
            {
                List<PointHistory> used_product_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && (p.related_table == "redeem_reward_point" || p.related_table == "redeem_reward_old_point") && p.point_cycle_id == point_cycle_id).OrderBy(p => p.record_datetime).ToList();
                return used_product_log;

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        //public List<PointHistory> GetBdayPointUsed(in List<PointHistory> total_point_wallet, DateTime start_date, DateTime end_date)
        //{
        //    try
        //    {
        //        List<PointHistory> used_product_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && (p.related_table == "redeem_coupon_bday")).OrderBy(p => p.record_datetime).ToList();
        //        return used_product_log;

        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        //public List<PointHistory> GetRewardProductPointConvert(in List<PointHistory> total_point_wallet, DateTime start_date, DateTime end_date)
        //{
        //    try
        //    {
        //        List<PointHistory> used_product_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && (p.related_table == "redeem_reward_product_reg")).OrderBy(p => p.record_datetime).ToList();
        //        return used_product_log;

        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}


        //public List<PointHistory> GetRewardBdayPointConvert(in List<PointHistory> total_point_wallet, DateTime start_date, DateTime end_date)
        //{
        //    try
        //    {
        //        List<PointHistory> used_product_log = total_point_wallet.Where(p => p.record_datetime >= start_date && p.record_datetime <= end_date && (p.related_table == "redeem_reward_bday")).OrderBy(p => p.record_datetime).ToList();
        //        return used_product_log;

        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}


        public bool UpdatePointHistoryRemark(int point_log_id, string remarks)
        {
            try
            {
               bool result = _repository.UpdatePointHistoryRemarks(point_log_id, remarks);
               return result;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<int> AddPointHistory(List<PointHistory> lst_point_history)
        {
            try
            {
                List<int> point_log_id = _repository.AddPointHistory(lst_point_history);
                return point_log_id;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<PointHistory> GetPointBalances(List<PointHistory> pointHistory)
        {
            List<PointHistory> pointGained = pointHistory.Where(p => p.point > 0).OrderBy(p => p.record_datetime).ToList();
            int redeemedPointSum = pointHistory.Where(p => p.point < 0).Sum(p => p.point);

            foreach (PointHistory point in pointGained)
            {
                if (redeemedPointSum + point.point >= 0)
                {
                    point.point = redeemedPointSum + point.point;
                    break;
                }
                redeemedPointSum += point.point;
                point.point = 0;

            }

            return pointGained;

        }

        public ClubsPointCycle GetValidPointCycleByType(string sua_id)
        {
            try
            {
                ClubsPointCycle point_cycle = _repository.GetPointCycle(sua_id).Where(p => p.start_date <= DateTime.Now && p.end_date >= DateTime.Now && p.status == 1 && p.type == 1).FirstOrDefault();
                return point_cycle;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public ClubsPointCycle GetValidPointCycle(string sua_id)
        {
            try
            {
                ClubsPointCycle point_cycle = _repository.GetPointCycle(sua_id).Where(p => p.start_date <= DateTime.Now && p.end_date >= DateTime.Now && p.status == 1).FirstOrDefault();
                return point_cycle;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<ClubsPointCycle> GetPointCycleBySuaId(string sua_id)
        {
            return _repository.GetPointCycle(sua_id);
        }

        public ClubsPointCycle GetPointCycleByPeriod(string sua_id,DateTime date)
        {
            try
            {
                ClubsPointCycle point_cycle = _repository.GetPointCycle(sua_id).Where(p => p.start_date <= date && p.end_date >= date && p.status == 1).FirstOrDefault();
                return point_cycle;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public ClubsPointCycle AddPointCycle(ClubsPointCycle point_cycle)
        {
            try
            {
                return _repository.AddPointCycle(point_cycle);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<PointHistory> GetPointGainBySuaId(int point_cycle_id, string sua_id)
        {
            return _repository.GetPointGainBySuaId(point_cycle_id, sua_id);
        }

    }
}