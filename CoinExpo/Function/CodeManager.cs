using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;

namespace CoinExpo.Function
{
    internal class CodeManager
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        internal string CreateKey_SubSeq()
        {
            DataTable dt_key = (DataTable)conn.LoadQueryTable("SELECT IFNULL(MAX(CAST(SUB_SEQ AS INTEGER)) + 1, 1) AS NEW_KEY FROM " + Variable.SB_INF);
            return dt_key.Rows[0]["NEW_KEY"].ToString();
        }

        internal string CreateKey_ProdSeq()
        {
            DataTable dt_key = (DataTable)conn.LoadQueryTable("SELECT IFNULL(MAX(CAST(PROD_SEQ AS INTEGER)) + 1, 1) AS NEW_KEY FROM " + Variable.PD_INF);
            return dt_key.Rows[0]["NEW_KEY"].ToString().PadLeft(6, '0');
        }

        internal string CreateKey_ExpSeq()
        {
            DataTable dt_key = (DataTable)conn.LoadQueryTable("SELECT IFNULL(MAX(CAST(EXP_SEQ AS INTEGER)) + 1, 1) AS NEW_KEY FROM " + Variable.EXP_INF);
            return dt_key.Rows[0]["NEW_KEY"].ToString().PadLeft(6, '0');
        }

        internal string LoadKey_SubSeq(string exp_seq)
        {
            DataTable dt_key = (DataTable)conn.LoadQueryTable("SELECT SUB_SEQ FROM " + Variable.EXP_INF + " WHERE EXP_SEQ = '" + exp_seq + "'");
            return dt_key.Rows[0]["SUB_SEQ"].ToString();
        }

        internal string LoadKey_ProdSeq(string exp_seq)
        {
            DataTable dt_key = (DataTable)conn.LoadQueryTable("SELECT PROD_SEQ FROM " + Variable.EXP_INF + " WHERE EXP_SEQ = '" + exp_seq + "'");
            return dt_key.Rows[0]["PROD_SEQ"].ToString();
        }
    }
}
