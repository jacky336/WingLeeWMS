using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model;
using ClubsCRM.Model.Model.Api;
using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class crmWorkshopSevices
    {
        private CRMWorkshopRepository _repository;

        public crmWorkshopSevices()
        {
            this._repository = new CRMWorkshopRepository();
        }

        /// <summary>
        /// 添加會員
        /// </summary>
        /// <param name="pMember">IMembers实例</param>
        /// <returns></returns>
        public List<CRMWorkshopViewModel> SearchWorkshop(string title, string campaign_code,string status,string publish_type)
        {          
            try
            {
                if(String.IsNullOrEmpty(title))
                {
                    title = "";
                }

                if (String.IsNullOrEmpty(campaign_code))
                {
                    campaign_code = "";
                }


                List<CRMWorkshop> lstWorkshop = _repository.SearchWorkshop(title, campaign_code, Convert.ToInt32(status), publish_type);
                List<CRMWorkshopViewModel> lstWorkshopViewModel = new List<CRMWorkshopViewModel>();
                for (int iCounter = 0; iCounter < lstWorkshop.Count; iCounter++)
                {
                    CRMWorkshopViewModel WorkshopViewModel = new CRMWorkshopViewModel();
                    WorkshopViewModel.id = lstWorkshop[iCounter].id;
                    WorkshopViewModel.title = lstWorkshop[iCounter].title_tc;
                    WorkshopViewModel.campaign_code = lstWorkshop[iCounter].campaign_code;
                    WorkshopViewModel.status = lstWorkshop[iCounter].status;

                    if (lstWorkshop[iCounter].publish_type == "2")
                    {
                        WorkshopViewModel.publish_type = "Private";
                    }
                    else if (lstWorkshop[iCounter].publish_type == "3")
                    {
                        WorkshopViewModel.publish_type = "Member";
                    }
                    else
                    {
                        WorkshopViewModel.publish_type = "Public";
                    }


                    if (lstWorkshop[iCounter].waiting_list == 0)
                    {
                        WorkshopViewModel.waiting_list = "No";
                    }
                    else
                    {
                        WorkshopViewModel.waiting_list = "Yes";
                    }

                    if (status == "1")
                    {
                        if (iCounter > 0)
                        {
                            WorkshopViewModel.pre_id = lstWorkshop[iCounter - 1].id;
                        }

                        if (iCounter < lstWorkshop.Count - 1)
                        {
                            WorkshopViewModel.next_id = lstWorkshop[iCounter + 1].id;
                        }
                    }
                    lstWorkshopViewModel.Add(WorkshopViewModel);
                }

                return lstWorkshopViewModel;
            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public List<CRMWorkshopEnrollment> GetWorkshopEnrollmentByWorkshopId(int workshop_id)
        {
            try
            {
                List<CRMWorkshopEnrollment> lst_enrollment = _repository.GetWorkshopEnrollmentByWorkshopId(workshop_id);

                return lst_enrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<rpt_CRMWorkshop_fullfillment> GetWorkshopfullfillment(int workshop_id, string workshop_date, string location)
        {
            try
            {
                List<rpt_CRMWorkshop_fullfillment> rpt_workhop_fullfillment = _repository.GetWorkshopfullfillment(workshop_id);

                if(workshop_date != "*")
                {
                    rpt_workhop_fullfillment = rpt_workhop_fullfillment.Where(x => x.date == workshop_date).ToList();
                }

                if (location != "*")
                {
                    rpt_workhop_fullfillment = rpt_workhop_fullfillment.Where(x => x.location_id == Convert.ToInt32(location)).ToList();
                }

                return rpt_workhop_fullfillment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public int AddCRMWorkshop(CRMWorkshop workshop)
        {
            try
            {
                int id = _repository.AddCRMWorkShop(workshop);
                workshop.sort_order = id;
                UpdateCRMWorkshopById(workshop);
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public int AddChangeTimeslotLog(RSVP_TimeSlot_Log log)
        {
            try
            {
                int id = _repository.AddChangeTimeslotLog(log);
                log.id = id;
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public int AddWorkshopEnrollment(CRMWorkshopEnrollment enrollment)
        {
            try
            {
                int id = _repository.AddWorkshopEnrollment(enrollment);
                int update_seat = UpdateWorkshopSeatRemain(enrollment.workshop_detail_id);
                enrollment.id = id;
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public int AddRSVPExclusiveEmail(RSVP_Exclusive_Email item)
        {
            try
            {
                int id = _repository.AddRSVPExclusiveEmail(item);
                item.id = id;
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public int AddMysteryGiftGame2024List(MysteryGiftGame2024_IMEI_LIST item)
        {
            try
            {
                int id = _repository.AddMysteryGiftGame2024List(item);
                item.id = id;
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }



        public RSVP_Exclusive_Email UpdateRSVPExclusiveEmailByEmail(RSVP_Exclusive_Email item)
        {
            try
            {
                RSVP_Exclusive_Email updated_record = _repository.UpdateRSVPExclusiveEmailByEmail(item);
                return updated_record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RSVP_Exclusive_Email GetRSVPExclusiveEmailByEmail(string email)
        {
            try
            {
                RSVP_Exclusive_Email record = _repository.GetRSVPExclusiveEmailByEmail(email);
                return record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        

        public int ClearRSVPExclusiveTable()           
        {
            try
            {
                _repository.ClearRSVPExclusiveTable();
                return 1;

            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public int AddCRMWorkshopDetail(CRMWorkshopDetail workshop_detail)
        {
            try
            {
                int id = _repository.AddCRMWorkShopDetail(workshop_detail);
                workshop_detail.sort_order = id;
                id = UpdateWorkshopByDetailId(workshop_detail);
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public CRMWorkshop GetCRMWorkshopById(int id)
        {
            try
            {
                CRMWorkshop workshop = _repository.GetCRMWorkshopById(id);
                return workshop;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public CRMWorkshop GetCRMWorkshopByDetailId(int workshop_detail_id)
        {
            try
            {
                CRMWorkshop workshop = _repository.GetCRMWorkshopByDetailId(workshop_detail_id);
                return workshop;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<CRMWorkshop> GetLandingWorkShop()
        {
            try
            {
                List<CRMWorkshop> lst_workshop = _repository.GetActiveWorkshop().Where(x => x.is_landing == 1 ).ToList();
                return lst_workshop;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<CRMWorkshop> GetWorkshopList(string workshop_code)
        {
            try
            {
                int workshop_id = _repository.GetWorkshopDetail(workshop_code).Select(x => x.workshop_id).FirstOrDefault();

                List<CRMWorkshop> lst_workshop = _repository.GetActiveWorkshop().Where(x => x.id == workshop_id).ToList();
                return lst_workshop;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<CRMWorkshop> GetWorkshopList(string campaign_code, string publish_type)
        {
            try
            {
                List<int> workshop_id = _repository.GetWorkshopDetail().Select(x => x.workshop_id).ToList();

                List<CRMWorkshop> lst_workshop = _repository.GetActiveWorkshop().Where(x => x.campaign_code == campaign_code && x.publish_type == publish_type && workshop_id.Contains(x.id)).ToList();
                return lst_workshop;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<CRMWorkshop> GetWorkshopList(List<string> publish_type)
        {

            try
            {
                List<int> workshop_id = _repository.GetWorkshopDetail().Select(x => x.workshop_id).ToList();

                List<CRMWorkshop> lst_workshop = _repository.GetActiveWorkshop().Where(x => publish_type.Contains(x.publish_type) && workshop_id.Contains(x.id) && (x.close_datetime == null || x.close_datetime >= DateTime.Now)).ToList();
                return lst_workshop;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public CRMWorkshop UpdateCRMWorkshopById(CRMWorkshop workshop)
        {
            try
            {
                CRMWorkshop result = _repository.UpdateCRMWorkShopById(workshop);
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public int DeleteCRMWorkshopById(int workshop_id)
        {
            try
            {
                int result = _repository.DeleteWorkShop(workshop_id);
                return result;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public List<CRMWorkshopDetailViewModel> GetWorkshopDetailById(int workshop_id)
        {
            try
            {
                List<CRMWorkshopDetailViewModel> lst_workshop_detail = _repository.GetWorkshopDetailById(workshop_id);
                List<CRMWorkshopDetailViewModel> lst_workshop_detail_with_sort_order = new List<CRMWorkshopDetailViewModel>();
                for (int iCounter = 0; iCounter < lst_workshop_detail.Count; iCounter++)
                {
                    CRMWorkshopDetailViewModel record = new CRMWorkshopDetailViewModel();
                    record.id = lst_workshop_detail[iCounter].id;
                    record.workshop_id = lst_workshop_detail[iCounter].workshop_id;
                    record.title = lst_workshop_detail[iCounter].title;
                    record.date = lst_workshop_detail[iCounter].date;
                    record.timeslot = lst_workshop_detail[iCounter].timeslot;
                    record.quota = lst_workshop_detail[iCounter].quota;
                    record.seat_remain = lst_workshop_detail[iCounter].seat_remain;
                    record.status = lst_workshop_detail[iCounter].status;
                    record.location = lst_workshop_detail[iCounter].location;
                    record.location_id = lst_workshop_detail[iCounter].location_id;
                    record.waiting_list = lst_workshop_detail[iCounter].waiting_list;
                    if (record.status == 1)
                    {
                        if (iCounter > 0)
                        {
                            record.pre_id = lst_workshop_detail[iCounter - 1].id;
                        }

                        if (iCounter < lst_workshop_detail.Count - 1)
                        {
                            record.next_id = lst_workshop_detail[iCounter + 1].id;
                        }
                    }

                    lst_workshop_detail_with_sort_order.Add(record);
                }
                return lst_workshop_detail_with_sort_order;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<CRMWorkshopDetailViewModel> SearchWorkshopDetail(int workshop_id, int location_id, string date)
        {
            try
            {
                List<CRMWorkshopDetailViewModel> lst_workshop_detail = _repository.SearchWorkshopDetail(workshop_id, location_id, date);
                List<CRMWorkshopDetailViewModel> lst_workshop_detail_with_sort_order = new List<CRMWorkshopDetailViewModel>();
                for (int iCounter = 0; iCounter < lst_workshop_detail.Count; iCounter++)
                {
                    CRMWorkshopDetailViewModel record = new CRMWorkshopDetailViewModel();
                    record.id = lst_workshop_detail[iCounter].id;
                    record.workshop_id = lst_workshop_detail[iCounter].workshop_id;
                    record.title = lst_workshop_detail[iCounter].title;
                    record.date = lst_workshop_detail[iCounter].date;
                    record.timeslot = lst_workshop_detail[iCounter].timeslot;
                    record.quota = lst_workshop_detail[iCounter].quota;
                    record.seat_remain = lst_workshop_detail[iCounter].seat_remain;
                    record.status = lst_workshop_detail[iCounter].status;
                    record.location = lst_workshop_detail[iCounter].location;
                    record.location_id = lst_workshop_detail[iCounter].location_id;
                    record.waiting_list = lst_workshop_detail[iCounter].waiting_list;
                    if (record.status == 1)
                    {
                        if (iCounter > 0)
                        {
                            record.pre_id = lst_workshop_detail[iCounter - 1].id;
                        }

                        if (iCounter < lst_workshop_detail.Count - 1)
                        {
                            record.next_id = lst_workshop_detail[iCounter + 1].id;
                        }
                    }

                    lst_workshop_detail_with_sort_order.Add(record);
                }
                return lst_workshop_detail_with_sort_order;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public CRMWorkshopDetail GetWorkshopDetailByDetailId(int workshop_id)
        {
            try
            {
                CRMWorkshopDetail workshop_detail = _repository.GetWorkshopDetailByDetailId(workshop_id);
                return workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public CRMWorkshopDetail GetDuplicatedTimeslot(string timeslot,DateTime date,int location_id,int workshop_id)
        {
            try
            {
                CRMWorkshopDetail workshop_detail = _repository.GetDuplicatedTimeslot(timeslot, date, location_id, workshop_id);
                return workshop_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<CRMWorkshopEnrollment> GetWaitingListToConfirmList(int no_of_ppl, int workshop_detail_id)
        {
            try
            {
                List<CRMWorkshopEnrollment> lst_enrollment = _repository.GetWorkshopEnrollmentByWorkshopDetail(workshop_detail_id).Where(x => x.attend_status == 10).OrderBy(x => x.enroll_timestamp).Take(no_of_ppl).ToList();
                return lst_enrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public CRMWorkshopEnrollment UpdateCRMEnrollmentById(CRMWorkshopEnrollment enrollment)
        {
            try
            {
                CRMWorkshopEnrollment result = _repository.UpdateWorkShopEnrollmentById(enrollment);
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int UpdateWorkshopByDetailId(CRMWorkshopDetail ws)
        {
            try
            {
                List<CRMWorkshopEnrollment> lst_enrollment = GetWorkshopEnrollmentByWorkshopDetail(ws.id);
                lst_enrollment = lst_enrollment.Where(x => x.attend_status == 0 || x.attend_status == 1).ToList();
                ws.seat_remain = ws.quota - lst_enrollment.Count();
                CRMWorkshopDetail result = _repository.UpdateCRMWorkShopById(ws);
                return result.id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public int UpdateWorkshopSeatRemain(int workshop_detail_id)
        {
            try
            {
                CRMWorkshopDetail ws = GetWorkshopDetailByDetailId(workshop_detail_id);
                List<CRMWorkshopEnrollment> lst_enrollment = GetWorkshopEnrollmentByWorkshopDetail(workshop_detail_id).Where(x => x.attend_status == 0 || x.attend_status == 1).ToList();
                ws.seat_remain = ws.quota - lst_enrollment.Count();
                CRMWorkshopDetail result = _repository.UpdateCRMWorkShopById(ws);
                return result.id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public List<CRMWorkshopEnrollmentViewModel> SearchWorkshopEnrollment(string title, string email, string phone)
        {
            try
            {

                List<CRMWorkshopEnrollmentViewModel> lstWorkshopEnrollment = _repository.SearchWorkshopEnrollment(title, email, phone);
           

                return lstWorkshopEnrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<job_CRMWorkshopReminder> GetAIWorkshopRecord()
        {
            return _repository.GetAIWorkshopRecord();
        }

        public List<job_CRMWorkshopReminder> GetWorkshopEnrollmentListByCurrentDate(string job_date)
        {
            try
            {
                List<job_CRMWorkshopReminder> lstWorkshopReminder = _repository.GetWorkshopEnrollmentListByCurrentDate(job_date);

                return lstWorkshopReminder;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<job_CRMWorkshopReminder> GetWorkshopEnrollmentUnattendedListByCurrentDate(string job_date)
        {
            try
            {
                List<job_CRMWorkshopReminder> lstWorkshopReminder = _repository.GetWorkshopEnrollmentUnattendedListByCurrentDate(job_date);

                return lstWorkshopReminder;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public CRMWorkshopEnrollmentViewModel GetWorkshopEnrollmentViewModelById(int id = 0)
        {
            try
            {

                CRMWorkshopEnrollmentViewModel WorkshopEnrollment = _repository.GetWorkshopEnrollmentViewModelById(id);

                return WorkshopEnrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<CRMWorkshopEnrollmentViewModel> GetWorkshopEnrollmentViewModelListBySuaId(string sua_id)
        {
            return _repository.GetWorkshopEnrollmentViewModelList(sua_id);
        }


        public List<CRMWorkshopEnrollmentViewModel> GetWorkshopEnrollmentViewModelList(string email, string phone,string sua_id)
        {
            try
            {
                List<CRMWorkshopEnrollmentViewModel> enrollment_detail = new List<CRMWorkshopEnrollmentViewModel>();

                if (!String.IsNullOrEmpty(sua_id))
                {
                    enrollment_detail = _repository.GetWorkshopEnrollmentViewModelList(sua_id,email,phone);
                }
                else
                {
                    enrollment_detail = _repository.GetWorkshopEnrollmentViewModelList(email, phone);
                }

                return enrollment_detail;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public CRMWorkshopEnrollment GetWorkshopEnrollmentById(int id)
        {
            try
            {

                CRMWorkshopEnrollment WorkshopEnrollment = _repository.GetWorkshopEnrollmentById(id);

                return WorkshopEnrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public CRMWorkshopEnrollment GetWorkshopEnrollmentByEmail(string email)
        {
            try
            {

                CRMWorkshopEnrollment WorkshopEnrollment = _repository.GetWorkshopEnrollmentByEmail(email);

                return WorkshopEnrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public List<CRMWorkshopEnrollment> GetWorkshopEnrollmentByWorkshopDetail(int workshop_detail_id)
        {
            try
            {

                List<CRMWorkshopEnrollment> lstWorkshopEnrollment = _repository.GetWorkshopEnrollmentByWorkshopDetail(workshop_detail_id);


                return lstWorkshopEnrollment;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public CRMWorkshopEnrollment GetDuplicationSubmission(int workshop_detail_id,string email, string phone,string sua_id = "")
        {
            try
            {
                CRMWorkshopEnrollment result = new CRMWorkshopEnrollment();
                if (!String.IsNullOrEmpty(sua_id))
                {
                    result = _repository.GetWorkshopEnrollmentInSameSession(workshop_detail_id, sua_id);
                }
                else
                {
                    result = _repository.GetWorkshopEnrollmentInSameSession(email, phone, workshop_detail_id);
                }

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int UpdateWorkshopSeat(int seat_remain, int workshop_detail_id)
        {
            int workshop__detail_id = _repository.UpdateWorkshopSeat(seat_remain, workshop_detail_id);
            return workshop__detail_id;
        }

        public int GetEnrollmentSubmission(int workshop_detail_id)
        {
            try
            {
                int count = _repository.GetWorkshopEnrollmentByWorkshopDetail(workshop_detail_id).Where(x => x.attend_status == 0 || x.attend_status == 1).Count();

                return count;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public bool CheckWorkshopCampaignCodeExists(string code)
        {
            return _repository.CheckWorkshopCampaignCodeExists(code);
        }

        public List<CRMWorkShopWithLocation> GetWorkShopWithLocation(int workshop_id,string workshop_code)
        {
            try
            {
                List<CRMWorkShopWithLocation> lst_result = new List<CRMWorkShopWithLocation>();

                if (!String.IsNullOrEmpty(workshop_code))
                {
                    lst_result = _repository.GetWorkShopWithLocation(workshop_code);
                }
                else
                {
                    lst_result = _repository.GetWorkShopWithLocation(workshop_id);
                }

                return lst_result;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public CRMWorkshopEnrollment GetWorkshopEnrollmentInSameSession(string email, string phone, string sua_id,int workshop_detail_id)
        {
            try
            {
                CRMWorkshopEnrollment enrollment = new CRMWorkshopEnrollment();
                if (!String.IsNullOrEmpty(sua_id))
                {
                    enrollment = _repository.GetWorkshopEnrollmentInSameSession(workshop_detail_id,sua_id);
                }
                else
                {
                    enrollment = _repository.GetWorkshopEnrollmentInSameSession(email, phone, workshop_detail_id);
                }
                return enrollment;
            }
            catch(Exception ex)
            {
                return null;
            }
            
        }

        public int UpdateEnrollmentStatus(int enrollment_id,short status)
        {
            try
            {
                CRMWorkshopEnrollment enrollment = _repository.GetWorkshopEnrollmentById(enrollment_id);
                enrollment.attend_status = status;
                enrollment = _repository.UpdateWorkShopEnrollmentById(enrollment);
                if(enrollment != null)
                {
                    return 1;
                }
                else
                {
                    return -1;
                }
                
            }
            catch (Exception ex)
            {
                return -1;
            }

        }

        public CRMWorkshopEnrollment CancelEnrollemntInSameSection(int workshop_detail_id, string email, string phone,string sua_id = "")
        {
            CRMWorkshopEnrollment enrollement_record =  GetWorkshopEnrollmentInSameSession(email, phone, sua_id,workshop_detail_id);

            CRMWorkshopEnrollmentViewModel result_record = new CRMWorkshopEnrollmentViewModel();
            try
            {
                if (enrollement_record != null)
                {
                    int cancel_record = UpdateEnrollmentStatus(enrollement_record.id, -1);

                    CRMWorkshopDetail workshop_detail = GetWorkshopDetailByDetailId(enrollement_record.workshop_detail_id);
                    int update_result = UpdateWorkshopByDetailId(workshop_detail);

                }
                return enrollement_record;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        //public CRMWorkshopEnrollment CancelEnrollemntInSameSection(int workshop_detail_id, string sua_id)
        //{
        //    CRMWorkshopEnrollment enrollement_record = GetWorkshopEnrollmentInSameSession(workshop_detail_id, sua_id);
        //    CRMWorkshopEnrollmentViewModel result_record = new CRMWorkshopEnrollmentViewModel();
        //    try
        //    {
        //        if (enrollement_record != null)
        //        {
        //            int cancel_record = UpdateEnrollmentStatus(enrollement_record.id, -1);

        //            CRMWorkshopDetail workshop_detail = GetWorkshopDetailByDetailId(enrollement_record.workshop_detail_id);
        //            int update_result = UpdateWorkshopByDetailId(workshop_detail);

        //        }
        //        return enrollement_record;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}


        public CRMWorkshopEnrollment UpdateEnrollmentWaitingList(int workshop_detail_id)
        {
            CRMWorkshopDetail checkQuota = GetWorkshopDetailByDetailId(workshop_detail_id);
            int checkTotalSubmission = GetEnrollmentSubmission(workshop_detail_id);

            if (checkQuota.seat_remain > 0 && checkQuota.quota > checkTotalSubmission)
            {

                CRMWorkshopEnrollment waiting_enrollment = GetWaitingListToConfirmList(1, workshop_detail_id).FirstOrDefault();
                CRMWorkshopEnrollmentViewModel result_record = new CRMWorkshopEnrollmentViewModel();

                try
                {
                    if (waiting_enrollment != null)
                    {
                        waiting_enrollment.attend_status = 0;
                        waiting_enrollment = UpdateCRMEnrollmentById(waiting_enrollment);

                        CRMWorkshopDetail workshop_detail = GetWorkshopDetailByDetailId(workshop_detail_id);
                        int update_result = UpdateWorkshopByDetailId(workshop_detail);

                    }

                    return waiting_enrollment;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
    }
}
