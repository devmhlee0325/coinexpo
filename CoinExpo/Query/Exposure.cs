using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SQLite;

namespace CoinExpo.Query
{
    class Exposure
    {
        // DB 연결
        static SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        /// <summary>
        /// 평가SEQ / MODEL 별 시나리오 조회
        /// </summary>
        /// <param name="exp_seq">평가SEQ</param>
        /// <param name="model_cd">평가모델 코드</param>
        /// <returns></returns>
        internal static string LoadScenario(string exp_seq, string model_cd)
        {
            string sql_list
                = "SELECT ES.EXP_SEQ, ES.SCNR_CD, CM.CD_DESC_RPRS "
                + "FROM " + Variable.EXP_SCNR + " ES "
                + "INNER JOIN " + Variable.CD_MST + " CM ON CM.MODULE = 'EXP_SCNR' AND CM.CD = ES.SCNR_CD AND CM.DEL_YN = 'N' "
                + "WHERE ES.EXP_SEQ = '" + exp_seq + "' AND CM.PAR_CD = '" + model_cd + "' AND ES.DEL_YN = 'N' "
                + "GROUP BY ES.EXP_SEQ, ES.SCNR_CD ";
            return sql_list;
        }

        /// <summary>
        /// 평가SEQ / 시나리오 별 노출계수 조회
        /// </summary>
        /// <param name="exp_seq">평가SEQ</param>
        /// <param name="scnr_cd">시나리오 코드</param>
        /// <returns></returns>
        internal static string LoadFactor(string exp_seq, string scnr_cd)
        {
            string sql_list = "";

            sql_list = "SELECT ES.EXP_SEQ, SC.SCNR_CD, SC.FCTR_CD, SC.FCTR_SYMB1, SC.FCTR_SYMB2, SC.FCTR_NM, "
                   + " ( CASE WHEN ES.FCTR_VAL IS NULL THEN CASE WHEN ES.FCTR_CD = 'VP' THEN SP.DTL_VAL WHEN ES.FCTR_CD = 'MW' THEN MW.DTL_VAL ELSE ES.FCTR_VAL END ELSE ES.FCTR_VAL END ) AS FCTR_VAL, "
                   + " (CASE WHEN ES.FCTR_UNIT IS NULL THEN SC.DEF_UNIT ELSE ES.FCTR_UNIT END) AS FCTR_UNIT, "
                   + " ( CASE WHEN ES.FCTR_REF IS NULL THEN CASE WHEN ES.FCTR_CD = 'VP' THEN SP.DTL_REF WHEN ES.FCTR_CD = 'MW' THEN MW.DTL_REF ELSE ES.FCTR_VAL END ELSE ES.FCTR_REF END ) AS FCTR_REF, "
                   + " SC.ORDR "
                   + "FROM " + Variable.SC_INF + " SC "
                   + "LEFT OUTER JOIN " + Variable.CD_MST + " CM ON CM.MODULE = 'EXP_SCNR' AND CM.CD = SC.SCNR_CD AND CM.DEL_YN = 'N' "
                   + "LEFT OUTER JOIN " + Variable.EXP_SCNR + " ES ON SC.SCNR_CD = ES.SCNR_CD AND SC.FCTR_CD = ES.FCTR_CD AND ES.DEL_YN = 'N' "
                   + " LEFT OUTER JOIN " + Variable.EXP_INF + " EI ON ES.EXP_SEQ = EI.EXP_SEQ "
                   + " LEFT OUTER JOIN " + Variable.SB_DTL + " MW ON EI.SUB_SEQ = MW.SUB_SEQ AND MW.DTL_CLS_B_CM = 'MOL_WEIGHT' "
                   + " LEFT OUTER JOIN " + Variable.SB_DTL + " SP ON EI.SUB_SEQ = SP.SUB_SEQ AND SP.DTL_CLS_B_CM = 'STEMA_PRESSURE' "
                   + "WHERE ES.EXP_SEQ = '" + exp_seq + "' AND ES.SCNR_CD = '" + scnr_cd + "' AND SC.DEL_YN = 'N' "
                   + "ORDER BY SC.ORDR ";

            return sql_list;
        }

        internal static string SaveInfo(string exp_seq, string prod_seq, string sub_seq)
        {
            string sql_save
                = "INSERT OR REPLACE INTO " + Variable.EXP_INF + " "
                + "(EXP_SEQ, PROD_SEQ, SUB_SEQ, STATE, ORDR, DEL_YN, FRST_REG_DT, FRST_REF_USER, LAST_UPDT_DT, LAST_UPDT_USER) "
                + "SELECT '', '', '', '', '', 'N', "
                + " IFNULL((SELECT FRST_REG_DT FROM " + Variable.EXP_INF + " WHERE EXP_SEQ = '" + exp_seq + "'), DATE()), "
                + " IFNULL((SELECT FRST_REG_USER FROM " + Variable.EXP_INF + " WHERE EXP_SEQ = '" + exp_seq + "'), '" + Variable.SYS_USER_NAME + "'), "
                + " DATE(), '" + Variable.SYS_USER_NAME + "' ";
            return sql_save;
        }

        /// <summary>
        /// 시나리오 최초 저장
        /// </summary>
        /// <param name="exp_seq">평가SEQ</param>
        /// <param name="scnr_cd">시나리오 코드</param>
        /// <returns></returns>
        internal static string SaveFactor(string exp_seq, string scnr_cd)
        {
            string sql_save
                = "INSERT OR REPLACE INTO " + Variable.EXP_SCNR + " "
                + "(EXP_SEQ, SCNR_CD, FCTR_CD, FCTR_VAL, FCTR_UNIT, FCTR_REF, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USER, LAST_UPDT_DT, LAST_UPDT_USER) "
                + "SELECT '" + exp_seq + "', SC.SCNR_CD, SC.FCTR_CD, "
                + " IFNULL((SELECT FCTR_VAL FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD = '" + scnr_cd + "' AND FCTR_CD = SC.FCTR_CD), SC.DEF_VAL), "
                + " IFNULL((SELECT FCTR_UNIT FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD = '" + scnr_cd + "' AND FCTR_CD = SC.FCTR_CD), SC.DEF_UNIT), "
                + " IFNULL((SELECT FCTR_REF FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD = '" + scnr_cd + "' AND FCTR_CD = SC.FCTR_CD), SC.DEF_REF), "
                + " SC.ORDR, 'N', "
                + " IFNULL((SELECT FRST_REG_DT FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD = '" + scnr_cd + "' AND FCTR_CD = SC.FCTR_CD), DATE()), "
                + " IFNULL((SELECT FRST_REG_USER FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD = '" + scnr_cd + "' AND FCTR_CD = SC.FCTR_CD), '" + Variable.SYS_USER_NAME + "'), "
                + " DATE(), '" + Variable.SYS_USER_NAME + "' "
                + "FROM " + Variable.SC_INF + " SC "
                + "WHERE SC.SCNR_CD = '" + scnr_cd + "' AND SC.DEL_YN = 'N' "
                + "ORDER BY SC.ORDR ";
            return sql_save;
        }

        /// <summary>
        /// 시나리오 별 노출계수 저장
        /// </summary>
        /// <param name="exp_seq">평가SEQ</param>
        /// <param name="scnr_cd">시나리오 코드</param>
        /// <param name="arr_fctr">노출계수 코드 배열</param>
        /// <param name="arr_val">노출계수 값 배열</param>
        /// <param name="arr_unit">노출계수 단위 배열</param>
        /// <param name="arr_ref">노출계수 출처 배열</param>
        /// <returns></returns>
        internal static string SaveFactor(string exp_seq, string scnr_cd, string[] arr_fctr, object[] arr_val = null, object[] arr_unit = null, object[] arr_ref = null)
        {
            string sql_save
                = "INSERT OR REPLACE INTO " + Variable.EXP_SCNR + " "
                + "(EXP_SEQ, SCNR_CD, FCTR_CD, FCTR_VAL, FCTR_UNIT, FCTR_REF, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USER, LAST_UPDT_DT, LAST_UPDT_USER) ";
            for (int row = 0; row < arr_val.Length; row++)
            {
                if (row > 0) { sql_save += "UNION ALL "; }
                sql_save
                    += "SELECT '" + exp_seq + "', SC.SCNR_CD, SC.FCTR_CD, "
                     + " '" + new Function.ArrayHelper().OutputObject(arr_val == null ? "" : arr_val[row]) + "', "
                     + " '" + new Function.ArrayHelper().OutputObject(arr_unit == null ? "" : arr_unit[row]) + "', "
                     + " '" + new Function.ArrayHelper().OutputObject(arr_ref == null ? "" : arr_ref[row]) + "', "
                     + " '" + (row + 1).ToString() + "', 'N', "
                     + " IFNULL((SELECT FRST_REG_DT FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD = '" + scnr_cd + "' AND FCTR_CD = SC.FCTR_CD), DATE()), "
                     + " IFNULL((SELECT FRST_REG_USER FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = '" + exp_seq + "' AND SCNR_CD = '" + scnr_cd + "' AND FCTR_CD = SC.FCTR_CD), '" + Variable.SYS_USER_NAME + "'), "
                     + " DATE(), '" + Variable.SYS_USER_NAME + "' "
                     + "FROM " + Variable.SC_INF + " SC "
                     + "WHERE SC.SCNR_CD = '" + scnr_cd + "' AND SC.FCTR_CD = '" + arr_fctr[row] + "' AND SC.DEL_YN = 'N' ";
            }
            return sql_save;
        }

        /// <summary>
        /// 시나리오 별 노출농도, 노출량 계산
        /// </summary>
        /// <param name="exp_seq">평가SEQ</param>
        /// <returns>노출농도값</returns>
        internal static string CalcExpVal(string exp_seq)
        {
            // 노출계수 호출
            string sql_fctr = "SELECT SC.FCTR_CD FROM " + Variable.SC_INF + " SC GROUP BY SC.FCTR_CD ";
            DataTable dt_fctr = (DataTable)conn.LoadQueryTable(sql_fctr);

            // 노출농도 계산
            string sql_list = "SELECT EXP_SEQ, SCNR_CD, VAL_CAIR, "
                            + " ((VAL_CAIR*[_t]*[_n])/24) AS VAL_CINH,"
                            + " ((VAL_CAIR*[IR]*[_t]*[_n])/[BW]) AS VAL_DINH,"
                            + " (VAL_CAIR * [_t] / 60 * [FQ] / 365 / 24) AS VAL_CEM_CAIR, "
                            + " ((VAL_CAIR*[Inh]*[FQ]*[DCR]*[ED])/([BW]*[AT]*[CF2]*[CF3])) AS VAL_CEM_CADD "
                            + "FROM ("
                            + " SELECT FC.EXP_SEQ, FC.SCNR_CD, FC.*, "
                            + "  (CASE WHEN FC.SCNR_CD = 'N02' THEN (([Ae]*[Wf]*([F]/[_tr]))/([N]*[V]))*(1-pow(exp(),(-[N]*[_t]))) "                            
                            + "        WHEN FC.SCNR_CD = 'N03' THEN (([Ae]*[Wf]*([F]/[_tr]))/([N]*[V]))*(1-pow(exp(),(-[N]*[_t])))*pow(exp(),-[N]*([_t]-[_tr])) "
                            //+ "        WHEN FC.SCNR_CD = 'N04' THEN (([Ap]*[Wf]*[Fair])/[V])*pow(exp(),-[N]*[_t]) "
                            + "        WHEN FC.SCNR_CD = 'N04' THEN (([Ap]*[Wf]*[F])/[V])*pow(exp(),-[N]*[_t]) "
                            + "        WHEN FC.SCNR_CD = 'N05' THEN (([Ap]*[Wf]*[Fair])/[V])*pow(exp(),-([N]*[_vs]/[_h])*[_t]) "
                            + "        WHEN FC.SCNR_CD = 'N06' THEN (([Rs]*[Wf]*[Fair])/([V]*([N]+[_vs]/[_h])))*(1-pow(exp(),-([N]+[_vs]/[_h])*[_t])) "
                            + "        WHEN FC.SCNR_CD = 'N07' THEN (([Rs]*[Wf]*[Fair])/([V]*([N]+[_vs]/[_h])))*((1-pow(exp(),-([N]+[_vs]/[_h])*[_tr]))*pow(exp(),-([N]+[_vs]/[_h])*([_t]-[_tr]))) "
                            + "        WHEN FC.SCNR_CD = 'N08' THEN (([Ap]*[Wf]*[F])/([N]*[V]))*(1-pow(exp(),(-[N]*[_t])))/[_t] "
                            + "        WHEN FC.SCNR_CD = 'I01' THEN (([Ao]*[Wf])/[V])*(pow(exp(),(-[_q]*[_t])))  "
                            + "        WHEN FC.SCNR_CD = 'I02' THEN (([Ao]*[Wf]*([F]/[_tr]))/([_q]*[V]))*(1-pow(exp(),(-[_q]*[_t])))  "
                            + "        WHEN FC.SCNR_CD = 'I03' THEN (([Ao]*[Wf]*([F]/[_tr]))/([_q]*[V]))*(1-pow(exp(),(-[_q]*[_t])))*pow(exp(),-[_q]*([_t]-[_tr])) "
                            + "        WHEN FC.SCNR_CD = 'I04' THEN (([Rs]*[Ts]*[Wf]*[Fair])/[V])*pow(exp(),-[_q]*[_t]) "
                            + "        WHEN FC.SCNR_CD = 'I05' THEN (([Rs]*[Ts]*[Wf]*[Fair])/[V])*pow(exp(),-([_q]+[_vs]/[_h])*[_t]) "
                            + "        WHEN FC.SCNR_CD = 'I06' THEN (([Rs]*[Wf]*[Fair])/([V]*([_q]+[_vs]/[_h])))*(1-pow(exp(),-([_q]+[_vs]/[_h])*[_t])) "
                            + "        WHEN FC.SCNR_CD = 'I07' THEN (([Rs]*[Wf]*[Fair])/([V]*([_q]+[_vs]/[_h])))*((1-pow(exp(),-([_q]+[_vs]/[_h])*[Ts]))*pow(exp(),-([_q]+[_vs]/[_h])*([_t]-[Ts]))) "
                            + "        WHEN FC.SCNR_CD = 'I08' THEN ((([_k]*[S]*[M])/(([_k]*[S]*[R]*[T])+([V]*[R]*[T]*[Q]))) * (([Wf]*[Pvap])/([Wf]+((1 - [Wf])*[M]/[Mr]))) * (1-(pow(exp(),-(([_k]*[S]/[V])+[Q])*[_tr])) * (pow(exp(),-(([_k]*[S]/[V])+[Q])*([_t]-[_tr]))))) "
                            //+ "        WHEN FC.SCNR_CD = 'C01' THEN ((([M]*[_WF]*[CF1]*[_f]*(1-(CASE WHEN ([_t]-([_tstart] + [_ta])) < 0 THEN 0 ELSE 0 END)))+([M]*[_WF]*[CF1]*((1-pow(exp(), -(pow(exp(), 10)/145/pow([MW]*[VP], 0.9)/60)*([_t]-([_tstart]+[_ta]))))*(CASE WHEN ([_t]-([_tstart] + [_ta])) < 0 THEN 0 ELSE 0 END))))/[V]) "
                            + "        WHEN FC.SCNR_CD = 'E01' THEN (([Ap]*[Wf]*[Fair])/[V])*pow(exp(),-([N]*[_vs]/[_h])*[_t]) "
                            + "        WHEN FC.SCNR_CD = 'E02' THEN (([Ao]*[Wf]*([F]/[_tr]))/([_q]*[V]))*(1-pow(exp(),(-[_q]*[_t])))  "
                            + "        WHEN FC.SCNR_CD = 'E03' THEN (([Ao]*[Wf]*([F]/[_tr]))/([_q]*[V]))*(1-pow(exp(),(-[_q]*[_t])))*pow(exp(),-[_q]*([_t]-[_tr])) "
                            + "        WHEN FC.SCNR_CD = 'E04' THEN ((([_k]*[S]*[M])/(([_k]*[S]*[R]*[T])+([V]*[R]*[T]*[Q]))) * (([Wf]*[Pvap])/([Wf]+((1 - [Wf])*[M]/[Mr]))) * (1-(pow(exp(),-(([_k]*[S]/[V])+[Q])*[_tr])) * (pow(exp(),-(([_k]*[S]/[V])+[Q])*([_t]-[_tr]))))) "
                            + "  END) AS 'VAL_CAIR' "
                            + " FROM ( "
                            + "  SELECT EXP_SEQ, SCNR_CD, ";           

            for (int row = 0; row < dt_fctr.Rows.Count; row++)
            {
                string fctr_cd = dt_fctr.Rows[row]["FCTR_CD"].ToString();
                sql_list += "  (SELECT FCTR_VAL FROM " + Variable.EXP_SCNR + " WHERE EXP_SEQ = SC.EXP_SEQ AND SCNR_CD = SC.SCNR_CD AND FCTR_CD = '" + fctr_cd + "') AS '" + fctr_cd + "', ";
            }

            sql_list
                += " NULL "
                + "  FROM ( SELECT ES.EXP_SEQ, ES.SCNR_CD FROM " + Variable.EXP_SCNR + " ES WHERE ES.EXP_SEQ = '" + exp_seq + "' AND ES.DEL_YN = 'N' GROUP BY ES.EXP_SEQ, ES.SCNR_CD ) SC "
                + " ) FC "
                + ") CA ";

            return sql_list;
        }        

        [SQLiteFunction("split", 2, FunctionType.Scalar)]
        public class SQLiteSplitExtension : SQLiteFunction
        {
            public override object Invoke(object[] args)
            {
                int index = Convert.ToInt32(args[1]);
                return args[0].ToString().Split('/')[index];
            }
        }
        [SQLiteFunction("splitdesc", 2, FunctionType.Scalar)]
        public class SQLiteSplitDescExtension : SQLiteFunction
        {
            public override object Invoke(object[] args)
            {
                int index = Convert.ToInt32(args[1]);
                index = (args[0].ToString().Split('/').Count() - 1) - index;
                if (index < 0) { index = 0; }
                return args[0].ToString().Split('/')[index];
            }
        }
        [SQLiteFunction("pow", 2, FunctionType.Scalar)]
        public class SQLitePowerExtension : SQLiteFunction
        {
            public override object Invoke(object[] args)
            {
                string str_num;
                string str_exp;
                if (args[0].ToString() == "") { str_num = "0"; } else { str_num = args[0].ToString(); }
                if (args[1].ToString() == "") { str_exp = "0"; } else { str_exp = args[1].ToString(); }

                double num = Convert.ToDouble(str_num);
                double exp = Convert.ToDouble(str_exp);
                return Math.Pow(num, exp);
            }
        }
        [SQLiteFunction("sqrt", 1, FunctionType.Scalar)]
        public class SQLiteSqrtExtension : SQLiteFunction
        {
            public override object Invoke(object[] args)
            {
                double num = Convert.ToDouble(args[0]);
                return Math.Sqrt(num);
            }
        }
        [SQLiteFunction("log", 1, FunctionType.Scalar)]
        public class SQLiteLogExtension : SQLiteFunction
        {
            public override object Invoke(object[] args)
            {
                double num;
                try { num = Convert.ToDouble(args[0]); } catch { return null; }
                return Math.Log(num);
            }
        }
        [SQLiteFunction("exp", 0, FunctionType.Scalar)]
        public class SQLiteExpExtension : SQLiteFunction
        {
            public override object Invoke(object[] args)
            {
                return Math.E;
            }
        }
        [SQLiteFunction("pi", 0, FunctionType.Scalar)]
        public class SQLitePIExtension : SQLiteFunction
        {
            public override object Invoke(object[] args)
            {
                return Math.PI;
            }
        }
    }
}
