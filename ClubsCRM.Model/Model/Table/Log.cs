using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("LoginRecords")]
    public class LoginRecords
    {

        [Key]
        public int id { get; set; }
        public Byte[] record_timestamp { get; set; }
        public DateTime? record_datetime { get; set; }
        public string sua_id { get; set; }
    }


    [Table("GCDM_DataLog")]
    public class GCDM_DataLog
    {

        [Key]
        public int ID { get; set; }
        public string Name { get; set; }
        public string DataId { get; set; }
        public DateTime Last_datetime { get; set; }
        public bool Is_Sub { get; set; }
        public string F1 { get; set; }
        public string F2 { get; set; }
        public string F3 { get; set; }
        public string F4 { get; set; }
        public string F5 { get; set; }
        //public string Remarks { get; set; }
    }

    [Table("SendLog")]
    public class SendLog
    {
        public int id { get; set; }
        public string Send_Type { get; set; }
        public string Message { get; set; }
        public string Receiver { get; set; }
        public DateTime RecordDateTime { get; set; }
        public int Send_By { get; set; }
        public byte[] Timestamp { get; set; }
        public string Batch_Id { get; set; }
        public string Message_Status { get; set; }

    }

    [Table("PointHistory")]
    public class PointHistory
    {
        [Key]
        public int id { get; set; }
        public int point { get; set; }
        public string description{ get; set; }
        public string related_table { get; set; }
        public int? record_id { get; set; }
        public DateTime? record_timestamp { get; set; }
        public DateTime record_datetime { get; set; }
        public string sua_id { get; set; }
        public int? point_cycle_id { get; set;}
        public string remarks { get; set; }
    }


    [Table("LikeLog")]
    public class LikeLog
    {
        [Key]
        public int id { get; set; }
        public string Category { get; set; }
        public int Category_Id { get; set; }
        public string IpAddress { get; set; }
        public DateTime LogDate { get; set; }
    }


    [Table("ClubsPointCycle")]
    public class ClubsPointCycle
    {
        [Key]
        public int id { get; set; }
        public string sua_id { get; set; }
        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }
        public short status { get; set; }
        public DateTime created_datetime { get; set; }
        public short type { get; set; }
    }

    [Table("VideoBlogViewLog")]
    public class VideoBlogViewLog
    {
        public int id { get; set; }
        public int record_id { get; set; }
        public string type { get; set; }
        public string sua_id { get; set; }
        public DateTime record_datetime { get; set; }
    }
}
