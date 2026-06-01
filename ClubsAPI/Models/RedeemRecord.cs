using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class RedeemRecordModel
    {
        public string gift_name_hk { get; set; }
        public string gift_name_hk_en { get; set; }
        public int quantity { get; set; }
        public string redeem_date { get; set; }
        public string point_used { get; set; }
        public short status { get; set; }
    }

    public class RedeemItemModel
    {
        public int id { get; set; }
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public string desc_hk { get; set; }
        public string desc_hk_en { get; set; }
        public int point_required { get; set; }
        public string start_date { get; set; }
        public string end_date { get; set; }
        public string image { get; set; }
        public int inhand_qty { get; set; }
        public int redeem_type { get; set; }
        public int display_order { get; set; }
        public int type { get; set; }
    }


    public class RedeemOfferRequest
    {
        public int redeem_item_id { get; set; }
        public int quantity { get; set; }
        public int convert_point { get; set; }
        public string sign { get; set; }
        public string access_token { get; set; }
    }

    public class GCRMRewardsBalance
    {
        public int pointBalance { get; set; }
        public long registerDateTime { get; set; }
        public string errorCode { get; set; }
        public string errorMessage { get; set; }
    }


    public class GCRMConvertRewardsRequest
    {
        public string id { get; set; }
        public string timestamp { get; set; }
        public string requestType { get; set; }
        public string contactIdOrigin { get; set; }
        public string externalObjectType { get; set; }
        public string originalTransactionId { get; set; }
        public double transactionAmount { get; set; }
        public string policyId { get; set; }
        public string product { get; set; }
    }

    public class GCRMConvertRewardsResponse
    {
        public string transactionId { get; set; }
        public float pointBalance { get; set; }
        public float exchangedAmount { get; set; }
        public string returnCode { get; set; }
        public string returnMsg { get; set; }
        public long approvalTime { get; set; }
        public long approvalId { get; set; }
        public float approvalAmount { get; set; }
        public object approvalInfo { get; set; }
        public string errorMessage { get; set; }
        public string errorCode { get; set; }
    }

}