using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Utilities;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Http;

namespace ClubsAPI.Controllers
{
    public class OptionController : BaseController
    {
        [HttpGet]
        [ActionName("GetOptionData")]
        public ResultMsg GetOptionData(string type)
        {
            ResultMsg result = new ResultMsg();

            try
            {
                OptionData option_data = _option_data_services.GetOptionDataByType(type);
                List<OptionModel> lst_option = new List<OptionModel>();

                if (option_data != null)
                {
                    string[] arr_desc_tc = option_data.option_text_tc.Split('|');
                    string[] arr_desc_en = option_data.option_text_eng.Split('|');


                    for(int iCounter = 0 ; iCounter < arr_desc_tc.Length ; iCounter ++)
                    {
                        OptionModel option = new OptionModel();
                        string[] desc_tc = arr_desc_tc[iCounter].Split('=');
                        string[] desc_en = arr_desc_en[iCounter].Split('=');

                        option.value = Convert.ToInt32(desc_tc[0]);
                        option.desc_hk = desc_tc[1];
                        option.desc_hk_en = desc_en[1];

                        lst_option.Add(option);
                    }
                }

                result.StatusCode = 200;
                result.Message = "Success";
                result.Data = lst_option;
                return result;
            }
            catch(Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "Fail to get record";
                return result;
            }
        }     
    }
}