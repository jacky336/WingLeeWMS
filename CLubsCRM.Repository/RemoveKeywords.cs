using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLubsCRM.Repository
{
    public class FormWhereClause
    {
        public string RemoveKeywords(string sql_where)
        {
            string result = "";

            if (!String.IsNullOrEmpty(sql_where))
            {
                result = sql_where.Replace("UPDATE", "");
                result = sql_where.Replace("DELETE", "");
                result = sql_where.Replace("DROP", "");
                result = sql_where.Replace("ALTER", "");
                result = sql_where.Replace("CREATE", "");
                result = sql_where.Replace(";", "");
            }

           return result;
        }
    }
}
