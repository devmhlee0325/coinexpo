using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoinExpo.Query
{
    internal class Material
    {
        internal static string LoadDetail(string module_cm, string sub_seq)
        {
            string sql_list
                = "SELECT SD.DTL_CLS_A_CM, SD.DTL_CLS_B_CM, SD.DTL_SEQ, SD.DTL_VAL, SD.DTL_UNIT, SD.DTL_REF, SD.REMARK "
                + "FROM " + Variable.SB_DTL + " SD "
                + "INNER JOIN " + Variable.CD_MST + " CM1 ON CM1.MODULE = 'DTL_CLS_A' AND SD.DTL_CLS_A_CM = CM1.CD "
                + "INNER JOIN " + Variable.CD_MST + " CM2 ON CM2.MODULE = 'DTL_CLS_B' AND SD.DTL_CLS_B_CM = CM2.CD AND CM1.CD = CM2.PAR_CD "
                + "WHERE SD.SUB_SEQ = '" + sub_seq + "' AND SD.DTL_CLS_A_CM = '" + module_cm + "' AND SD.DEL_YN = 'N' "
                + "ORDER BY CAST(SD.DTL_SEQ AS INTEGER), SD.ORDR";
            return sql_list;
        }

        internal static string LoadDetail(string module_cm, string sub_seq, string dtl_seq)
        {
            string sql_list
                = "SELECT SD.DTL_CLS_A_CM, SD.DTL_CLS_B_CM, SD.DTL_SEQ, SD.DTL_VAL, SD.DTL_UNIT, SD.DTL_REF, SD.REMARK "
                + "FROM " + Variable.SB_DTL + " SD "
                + "INNER JOIN " + Variable.CD_MST + " CM1 ON CM1.MODULE = 'DTL_CLS_A' AND SD.DTL_CLS_A_CM = CM1.CD "
                + "INNER JOIN " + Variable.CD_MST + " CM2 ON CM2.MODULE = 'DTL_CLS_B' AND SD.DTL_CLS_B_CM = CM2.CD AND CM1.CD = CM2.PAR_CD "
                + "WHERE SD.SUB_SEQ = '" + sub_seq + "' AND SD.DTL_CLS_A_CM = '" + module_cm + "' AND SD.DTL_SEQ = '" + dtl_seq + "' AND SD.DEL_YN = 'N' "
                + "ORDER BY CAST(SD.DTL_SEQ AS INTEGER), CM2.ORDR";
            return sql_list;
        }

        internal static string SaveDetail(string module_cm, string sub_seq, object[] arr_val, object[] arr_unit = null, object[] arr_ref = null, object[] arr_remark = null)
        {
            // 예외처리
            if (arr_val.Length == 0) { return ""; }

            string sql_save
                = "INSERT OR REPLACE INTO " + Variable.SB_DTL + " "
                + "(SUB_SEQ, DTL_CLS_A_CM, DTL_CLS_B_CM, DTL_SEQ, DTL_VAL, DTL_UNIT, DTL_REF, REMARK, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) ";
            for (int row = 0; row < arr_val.Length; row++)
            {
                if (row > 0) { sql_save += "UNION ALL "; }
                sql_save
                    += "SELECT '" + sub_seq + "',"
                     + " CM1.CD, CM2.CD, '1', "
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_val[row])) + "',"
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_unit == null ? "" : arr_unit[row])) + "',"
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_ref == null ? "" : arr_ref[row])) + "',"
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_remark == null ? "" : arr_remark[row])) + "',"
                     + " " + (row + 1).ToString() + ","
                     + " 'N',"
                     + " IFNULL((SELECT FRST_REG_DT FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + sub_seq + "' AND DTL_CLS_A_CM = CM1.MODULE AND DTL_CLS_B_CM = CM2.MODULE), DATE()),"
                     + " IFNULL((SELECT FRST_REG_USR FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + sub_seq + "' AND DTL_CLS_A_CM = CM1.MODULE AND DTL_CLS_B_CM = CM2.MODULE), '" + Variable.SYS_USER_NAME + "'),"
                     + " DATE(),"
                     + " '" + Variable.SYS_USER_NAME + "' "
                     + "FROM " + Variable.CD_MST + " CM1 "
                     + "INNER JOIN " + Variable.CD_MST + " CM2 ON CM1.CD = CM2.PAR_CD "
                     + "WHERE CM1.MODULE = 'DTL_CLS_A' AND CM1.CD = '" + module_cm + "' AND CM2.ORDR = '" + (row + 1).ToString() + "' ";
            }
            return sql_save;
        }

        internal static string SaveDetail(string module_cm, string sub_seq, string dtl_seq, object[] arr_val, object[] arr_unit = null, object[] arr_ref = null, object[] arr_remark = null)
        {
            // 예외처리
            if (arr_val.Length == 0) { return ""; }

            string sql_save
                = "INSERT OR REPLACE INTO " + Variable.SB_DTL + " "
                + "(SUB_SEQ, DTL_CLS_A_CM, DTL_CLS_B_CM, DTL_SEQ, DTL_VAL, DTL_UNIT, DTL_REF, REMARK, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) ";
            for (int row = 0; row < arr_val.Length; row++)
            {
                if (row > 0) { sql_save += "UNION ALL "; }
                sql_save
                    += "SELECT '" + sub_seq + "',"
                     + " CM1.CD, CM2.CD, '" + dtl_seq + "', "
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_val[row])) + "',"
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_unit == null ? "" : arr_unit[row])) + "',"
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_remark == null ? "" : arr_remark[row])) + "',"
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_ref == null ? "" : arr_ref[row])) + "',"
                     + " " + (row + 1).ToString() + ","
                     + " 'N',"
                     + " IFNULL((SELECT FRST_REG_DT FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + sub_seq + "' AND DTL_CLS_A_CM = CM1.MODULE AND DTL_CLS_B_CM = CM2.MODULE), DATE()),"
                     + " IFNULL((SELECT FRST_REG_USR FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + sub_seq + "' AND DTL_CLS_A_CM = CM1.MODULE AND DTL_CLS_B_CM = CM2.MODULE), '" + Variable.SYS_USER_NAME + "'),"
                     + " DATE(),"
                     + " '" + Variable.SYS_USER_NAME + "' "
                     + "FROM " + Variable.CD_MST + " CM1 "
                     + "INNER JOIN " + Variable.CD_MST + " CM2 ON CM1.CD = CM2.PAR_CD "
                     + "WHERE CM1.MODULE = 'DTL_CLS_A' AND CM1.CD = '" + module_cm + "' AND CM2.ORDR = '" + (row + 1).ToString() + "' ";
            }
            return sql_save;
        }

        internal static string SaveDetail(string module_cm, string sub_seq, int group_cnt, object[] arr_val, object[] arr_unit = null, object[] arr_ref = null, object[] arr_remark = null)
        {
            // 예외처리
            if (arr_val.Length == 0) { return ""; }

            string sql_save
                = "INSERT OR REPLACE INTO " + Variable.SB_DTL + " "
                + "(SUB_SEQ, DTL_CLS_A_CM, DTL_CLS_B_CM, DTL_SEQ, DTL_VAL, DTL_UNIT, DTL_REF, REMARK, ORDR, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) ";
            for (int row = 0; row < arr_val.Length; row++)
            {
                if (row > 0) { sql_save += "UNION ALL "; }
                sql_save 
                    += "SELECT '" + sub_seq + "',"
                     + " CM1.CD, CM2.CD, '" + ((row / group_cnt) + 1).ToString() + "', "
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_val[row])) + "',"
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_unit == null ? "" : arr_unit[row])) + "',"
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_ref == null ? "" : arr_ref[row])) + "',"
                     + " '" + new SQLiteHelper.SQLQueryOption().Insert(new Function.ArrayHelper().OutputObject(arr_remark == null ? "" : arr_remark[row])) + "',"
                     + " " + ((row % group_cnt) + 1).ToString() + ","
                     + " 'N',"
                     + " IFNULL((SELECT FRST_REG_DT FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + sub_seq + "' AND DTL_CLS_A_CM = CM1.MODULE AND DTL_CLS_B_CM = CM2.MODULE), DATE()),"
                     + " IFNULL((SELECT FRST_REG_USR FROM " + Variable.SB_DTL + " WHERE SUB_SEQ = '" + sub_seq + "' AND DTL_CLS_A_CM = CM1.MODULE AND DTL_CLS_B_CM = CM2.MODULE), '" + Variable.SYS_USER_NAME + "'),"
                     + " DATE(),"
                     + " '" + Variable.SYS_USER_NAME + "' "
                     + "FROM " + Variable.CD_MST + " CM1 "
                     + "INNER JOIN " + Variable.CD_MST + " CM2 ON CM1.CD = CM2.PAR_CD "
                     + "WHERE CM1.MODULE = 'DTL_CLS_A' AND CM1.CD = '" + module_cm + "' AND CM2.ORDR = '" + ((row % group_cnt) + 1).ToString() + "' ";
            }
            return sql_save;
        }

        internal static string DeleteDetail(string module_cm, string sub_seq)
        {
            string sql_del
                = "UPDATE " + Variable.SB_DTL + " SET DEL_YN = 'Y' "
                + "WHERE SUB_SEQ = '" + sub_seq + "' AND DTL_CLS_A_CM = '" + module_cm + "'";
            return sql_del;
        }
    }
}
