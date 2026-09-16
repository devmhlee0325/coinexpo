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
    public partial class P_MaterialEdit : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        // 외부변수 관련
        internal string[] GET_PARAM { get { return param; } set { param = value; } }
        private static string[] param = new string[1];

        internal string GET_STATE { get { return state; } set { state = value; } }
        private static string state = null;

        internal string GET_STEP { get { return step; } set { step = value; } }
        private static string step = Variable.STEP1;

        private static P2_Material_Basic SUB1;
        private static P2_Material_Content SUB2;
        private static P2_Material_Classified SUB3;
        private static P2_Material_Phychem SUB4;
        private static P2_Material_Toxic SUB5;
        private static P2_Material_Cancer SUB6;

        public P_MaterialEdit()
        {
            InitializeComponent();

            // 상태에 따른 외부변수 설정
            //if (state == Variable.VIEW_REG) { param = null; }
            //if (state == Variable.VIEW_EDT) { if (param == null) { FluentForm.FluentMessageBox.Show("코드가 없습니다", "오류"); } }
        }

        private void P_MaterialEdit_Load(object sender, EventArgs e)
        {
            // 초기화
            Init();
            MoveStep(step);

            // SUB_SEQ 설정
            if (param == null) { param = new string[1] { new Function.CodeManager().CreateKey_SubSeq() }; }

            // 이벤트 선언
            Image_Step1.Click += new EventHandler(MenuBtn_Click);
            Image_Step2.Click += new EventHandler(MenuBtn_Click);
            Image_Step3.Click += new EventHandler(MenuBtn_Click);
            Image_Step4.Click += new EventHandler(MenuBtn_Click);
            Image_Step5.Click += new EventHandler(MenuBtn_Click);
            Image_Step6.Click += new EventHandler(MenuBtn_Click);
        }

        private void Init()
        {
            // PANEL 초기화
            Panel_Sub.Controls.Clear();

            Panel_Title.Visible = false;
            Panel_Sub.Visible = false;
            SUB1 = new P2_Material_Basic(this);
            SUB2 = new P2_Material_Content(this);
            SUB3 = new P2_Material_Classified(this);
            SUB4 = new P2_Material_Phychem(this);
            SUB5 = new P2_Material_Toxic(this);
            SUB6 = new P2_Material_Cancer(this);

            // Panel_Sub 초기화
            new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB1);
            new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB2);
            new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB3);
            new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB4);
            new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB5);
            new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB6);
            Panel_Title.Visible = true;
            Panel_Sub.Visible = true;
        }

        internal void MoveStep(string step = Variable.STEP1)
        {
            //string menu = (param == null) ? Variable.MENU_EDT : Variable.MENU_VUE;
            //string menu = (state == Variable.MENU_REG) ? Variable.MENU_REG : 

            if (step == Variable.STEP1) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB1).AutoScroll(Panel_Sub); PanelManager.SetTopTitle.SubTitle(Variable.PAGE2, state, step, Image_Step1.Text); }
            if (step == Variable.STEP2) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB2).AutoScroll(Panel_Sub); PanelManager.SetTopTitle.SubTitle(Variable.PAGE2, state, step, Image_Step2.Text); }
            if (step == Variable.STEP3) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB3).AutoScroll(Panel_Sub); PanelManager.SetTopTitle.SubTitle(Variable.PAGE2, state, step, Image_Step3.Text); }
            if (step == Variable.STEP4) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB4).AutoScroll(Panel_Sub); PanelManager.SetTopTitle.SubTitle(Variable.PAGE2, state, step, Image_Step4.Text); }
            if (step == Variable.STEP5) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB5).AutoScroll(Panel_Sub); PanelManager.SetTopTitle.SubTitle(Variable.PAGE2, state, step, Image_Step5.Text); }
            if (step == Variable.STEP6) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB6).AutoScroll(Panel_Sub); PanelManager.SetTopTitle.SubTitle(Variable.PAGE2, state, step, Image_Step6.Text); }

            //Init_MenuBtn();
            //if (step == Variable.STEP1) { label_Menu1.BackColor = Color.Gray; pictureBox_Menu1.BackColor = Color.Gray; }
            //if (step == Variable.STEP2) { label_Menu2.BackColor = Color.Gray; pictureBox_Menu2.BackColor = Color.Gray; }
            //if (step == Variable.STEP3) { label_Menu3.BackColor = Color.Gray; pictureBox_Menu3.BackColor = Color.Gray; }

            Init_MenuBtn(step);
        } 

        internal void Save()
        {
            DevExpressHelper.Loading.Open();

            if(step == Variable.STEP1)
            {
                if (!SUB1.Save()) { DevExpressHelper.Loading.Close(); return; }
            }            
            if (!SUB2.Save()) { DevExpressHelper.Loading.Close(); return; }
            if (!SUB3.Save()) { DevExpressHelper.Loading.Close(); return; }
            if (!SUB4.Save()) { DevExpressHelper.Loading.Close(); return; }
            if (!SUB5.Save()) { DevExpressHelper.Loading.Close(); return; }
            if (!SUB6.Save()) { DevExpressHelper.Loading.Close(); return; }
            DevExpressHelper.Loading.Close();
            FluentForm.FluentMessageBox.Show("저장되었습니다", "알림");
        }

        private void Init_MenuBtn(string step = Variable.STEP1)
        {
            DevExpress.XtraEditors.SimpleButton box = null;

            // 버튼 초기화
            Image_Step1.Appearance.BackColor = Variable.Color_LeftBasic1; Image_Step1.Appearance.BackColor2 = Variable.Color_LeftBasic2; Image_Step1.Appearance.ForeColor = Variable.Color_ForeBasic; Image_Step1.Appearance.Font = Variable.Font_LeftBasic;
            Image_Step2.Appearance.BackColor = Variable.Color_LeftBasic1; Image_Step2.Appearance.BackColor2 = Variable.Color_LeftBasic2; Image_Step2.Appearance.ForeColor = Variable.Color_ForeBasic; Image_Step2.Appearance.Font = Variable.Font_LeftBasic;
            Image_Step3.Appearance.BackColor = Variable.Color_LeftBasic1; Image_Step3.Appearance.BackColor2 = Variable.Color_LeftBasic2; Image_Step3.Appearance.ForeColor = Variable.Color_ForeBasic; Image_Step3.Appearance.Font = Variable.Font_LeftBasic;
            Image_Step4.Appearance.BackColor = Variable.Color_LeftBasic1; Image_Step4.Appearance.BackColor2 = Variable.Color_LeftBasic2; Image_Step4.Appearance.ForeColor = Variable.Color_ForeBasic; Image_Step4.Appearance.Font = Variable.Font_LeftBasic;
            Image_Step5.Appearance.BackColor = Variable.Color_LeftBasic1; Image_Step5.Appearance.BackColor2 = Variable.Color_LeftBasic2; Image_Step5.Appearance.ForeColor = Variable.Color_ForeBasic; Image_Step5.Appearance.Font = Variable.Font_LeftBasic;
            Image_Step6.Appearance.BackColor = Variable.Color_LeftBasic1; Image_Step6.Appearance.BackColor2 = Variable.Color_LeftBasic2; Image_Step6.Appearance.ForeColor = Variable.Color_ForeBasic; Image_Step6.Appearance.Font = Variable.Font_LeftBasic;

            // 선택메뉴 이벤트 추가
            switch (step)
            {
                case Variable.STEP1: Event_StepButton(Variable.STEP1); box = Image_Step1; break;
                case Variable.STEP2: Event_StepButton(Variable.STEP2); box = Image_Step2; break;
                case Variable.STEP3: Event_StepButton(Variable.STEP3); box = Image_Step3; break;
                case Variable.STEP4: Event_StepButton(Variable.STEP4); box = Image_Step4; break;
                case Variable.STEP5: Event_StepButton(Variable.STEP5); box = Image_Step5; break;
                case Variable.STEP6: Event_StepButton(Variable.STEP6); box = Image_Step6; break;
            }

            // 선택메뉴 버튼이미지 변경
            box.Appearance.BackColor = Variable.Color_LeftPoint1;
            box.Appearance.BackColor2 = Variable.Color_LeftPoint2;
            box.Appearance.ForeColor = Variable.Color_ForePoint;
            box.Appearance.Font = Variable.Font_LeftPoint;
        }

        private void Event_StepButton(string step = Variable.STEP1)
        {
            DevExpress.XtraEditors.SimpleButton box = null;

            switch (step)
            {
                case Variable.STEP1: box = Image_Step1; break;
                case Variable.STEP2: box = Image_Step2; break;
                case Variable.STEP3: box = Image_Step3; break;
                case Variable.STEP4: box = Image_Step4; break;
                case Variable.STEP5: box = Image_Step5; break;
                case Variable.STEP6: box = Image_Step6; break;
            }
            box.Click -= new EventHandler(MenuBtn_Click);
            box.Click += new EventHandler(MenuBtn_Click);
            box.Cursor = System.Windows.Forms.Cursors.Hand;
            box.Enabled = true;
        }

        private void MenuBtn_Click(object sender, EventArgs e)
        {
            DevExpressHelper.Loading.Open();
            if (sender.GetType() == typeof(DevExpress.XtraEditors.SimpleButton))
            {
                DevExpress.XtraEditors.SimpleButton box = (DevExpress.XtraEditors.SimpleButton)sender;
                if (box.Name == Image_Step1.Name) { step = Variable.STEP1; }
                if (box.Name == Image_Step2.Name) { step = Variable.STEP2; }
                if (box.Name == Image_Step3.Name) { step = Variable.STEP3; }
                if (box.Name == Image_Step4.Name) { step = Variable.STEP4; }
                if (box.Name == Image_Step5.Name) { step = Variable.STEP5; }
                if (box.Name == Image_Step6.Name) { step = Variable.STEP6; }
                MoveStep(step);
            }
            DevExpressHelper.Loading.Close();
        }
    }
}
