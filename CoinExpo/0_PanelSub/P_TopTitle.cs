using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoinExpo
{
    public partial class P_TopTitle : UserControl
    {
        public P_TopTitle()
        {
            InitializeComponent();
        }

        private void P_TopTitle_Load(object sender, EventArgs e)
        {
            Init_Button();
        }

        internal void Init_Button()
        {
            // 버튼 이미지 초기화
            Btn_Edit.Controls.Clear();
            Btn_Save.Controls.Clear();
            Btn_List.Controls.Clear();
            Btn_Back.Controls.Clear();
            Btn_Next.Controls.Clear();
            Btn_Complete.Controls.Clear();

            Btn_Edit.Visible = false;
            Btn_Save.Visible = false;
            Btn_List.Visible = false;
            Btn_Back.Visible = false;
            Btn_Next.Visible = false;
            Btn_Complete.Visible = false;

            new WinFormHelper.Control.ImageButtonHelper(Btn_Edit, Resource.EDT.basic, Resource.EDT.mouse, Resource.EDT.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_Save, Resource.SAV.basic, Resource.SAV.mouse, Resource.SAV.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_List, Resource.LST.basic, Resource.LST.mouse, Resource.LST.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_Back, Resource.PRV.basic, Resource.PRV.mouse, Resource.PRV.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_Next, Resource.NXT.basic, Resource.NXT.mouse, Resource.NXT.press);
            new WinFormHelper.Control.ImageButtonHelper(Btn_Complete, Resource.COM.basic, Resource.COM.mouse, Resource.COM.press);
        }
    }
}
