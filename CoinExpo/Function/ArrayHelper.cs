using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;

namespace CoinExpo.Function
{
    internal class ArrayHelper
    {
        internal void InputObject(object obj, string str)
        {
            if (obj == null) { return; }

            if (obj.GetType() == typeof(TextBox)) { ((TextBox)obj).Text = str; }
            if (obj.GetType() == typeof(RichTextBox)) { ((RichTextBox)obj).Text = str; }
            if (obj.GetType() == typeof(Label)) { ((Label)obj).Text = str; }
            if (obj.GetType() == typeof(ComboBox)) { ((ComboBox)obj).SelectedValue = str; }
            if (obj.GetType() == typeof(CheckBox)) { ((CheckBox)obj).Checked = str == Variable.TRUE ? true : false; }
        }

        internal string OutputObject(object obj)
        {
            if (obj == null) { return ""; }

            if (obj.GetType() == typeof(TextBox)) { return ((TextBox)obj).Text; }
            if (obj.GetType() == typeof(RichTextBox)) { return ((RichTextBox)obj).Text; }
            if (obj.GetType() == typeof(Label)) { return ((Label)obj).Text; }
            if (obj.GetType() == typeof(ComboBox)) { return ((ComboBox)obj).SelectedValue == null ? "" : ((ComboBox)obj).SelectedValue.ToString(); }
            if (obj.GetType() == typeof(CheckBox)) { return ((CheckBox)obj).Checked == true ? Variable.TRUE : Variable.FALSE; }

            return "";
        }

        internal object[] RemoveAtObjects(object[] objs, int idx)
        {
            // 1 List 변환
            List<object> objList = new List<object>(objs);

            // 2 idx위치 삭제
            if (objs[idx] == null) { return objs; }
            objList.RemoveAt(idx);

            // 3 Array 변환
            object[] new_objs = objList.ToArray();

            return new_objs;
        }
    }
}