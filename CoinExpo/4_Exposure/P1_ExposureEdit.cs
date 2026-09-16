using CoinExpo._4_Exposure;
using System;
using System.Data;
using System.Windows.Forms;

namespace CoinExpo
{
    public partial class P1_ExposureEdit : UserControl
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

        private static P2_Exposure_Add SUB1;
        //private static P2_Exposure_Model SUB2;
        private static P2_Exposure_Model2 SUB2;
        private static P2_Exposure_Input SUB3;
        private static P2_Exposure_Result SUB4;

        public P1_ExposureEdit()
        {
            InitializeComponent();
        }

        private void P1_ExposureEdit_Load(object sender, EventArgs e)
        {
            // 초기화
            Init();
            string result = Init_Step();
            MoveStep(result);

            // 이벤트 선언

            if(GET_PARAM != null && GET_PARAM[0] != null && GET_PARAM[0] != "")
            {
                //완료인지 확인
                string sql = " SELECT STATE FROM " + Variable.EXP_INF + " WHERE EXP_SEQ = '" + GET_PARAM[0] + "' ";
                var table = (DataSet)conn.LoadQuery(sql);

                if(table != null && table.Tables[0].Rows.Count > 0)
                {
                    if (table.Tables[0].Rows[0]["STATE"].ToString() == "STEP4")
                    {
                        Image_Step1.Click += new EventHandler(MenuBtn_Click);
                        Image_Step2.Click += new EventHandler(MenuBtn_Click);
                        Image_Step3.Click += new EventHandler(MenuBtn_Click);
                        Image_Step4.Click += new EventHandler(MenuBtn_Click);
                    }
                }
            }

        }

        private void Init()
        {
            // PANEL 초기화
            Panel_Sub.Controls.Clear();

            Panel_Title.Visible = false;
            Panel_Sub.Visible = false;
            SUB1 = new P2_Exposure_Add(this);
            //SUB2 = new P2_Exposure_Model(this);
            SUB2 = new P2_Exposure_Model2(this);
            SUB3 = new P2_Exposure_Input(this);
            SUB4 = new P2_Exposure_Result(this);

            // Panel_Sub 초기화
            //new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB1);
            //new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB2);
            //new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB3);
            //new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB4);

            Panel_Title.Visible = true;
            Panel_Sub.Visible = true;
        }

        private string Init_Step()
        {
            string step = null;

            if (GET_PARAM != null)
            {
                string query = " SELECT STATE FROM " + Variable.EXP_INF + " WHERE EXP_SEQ = '" + GET_PARAM[0] + "' ";
                DataSet step_ds = (DataSet)conn.LoadQuery(query);

                if (step_ds != null)
                    step = step_ds.Tables[0].Rows[0]["STATE"].ToString();
            }

            if (step == null || step == "")
                step = Variable.STEP1;

            return step;
        }

        internal void MoveStep(string step = Variable.STEP1)
        {
            DevExpressHelper.Loading.Open();
            //string menu = (param == null) ? Variable.MENU_EDT : Variable.MENU_VUE;
            //string menu = (state == Variable.MENU_REG) ? Variable.MENU_REG : 
            GET_STEP = step;

            if (step == Variable.STEP1) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB1).AutoScroll(Panel_Sub); PanelManager.SetTopTitle.SubTitle(Variable.PAGE4, state, step, Image_Step1.Text); }
            if (step == Variable.STEP2) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB2).AutoScroll(Panel_Sub); PanelManager.SetTopTitle.SubTitle(Variable.PAGE4, state, step, Image_Step2.Text); }
            if (step == Variable.STEP3) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB3).AutoScroll(Panel_Sub); PanelManager.SetTopTitle.SubTitle(Variable.PAGE4, state, step, Image_Step3.Text); }
            if (step == Variable.STEP4) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, Panel_Sub, SUB4).AutoScroll(Panel_Sub); PanelManager.SetTopTitle.SubTitle(Variable.PAGE4, state, step, Image_Step4.Text); }

            if (step == Variable.STEP1) { SUB1.Init_ExpInfo(); }
            if (step == Variable.STEP2) { SUB2.Init_ExpModel(); }
            if (step == Variable.STEP3) { SUB3.Init_Control(); SUB3.Init_FactorList("N"); SUB3.Init_FactorList("I"); SUB3.Init_FactorList("C"); SUB3.Init_FactorList("E"); }
            if (step == Variable.STEP4) { SUB4.Init_ExpResultList(); }

            Init_MenuBtn(step);

            DevExpressHelper.Loading.Close();
        }

        internal bool Save()
        {
            DevExpressHelper.Loading.Open();

            //STEP CHECK
            switch(this.GET_STEP)
            {
                case Variable.STEP1:
                    if (!SUB1.Save()) { DevExpressHelper.Loading.Close(); return false; }
                    break;
                case Variable.STEP2:
                    if (!SUB2.Save()) { DevExpressHelper.Loading.Close(); return false; }
                    break;
                case Variable.STEP3:
                    if (!SUB3.Save()) { DevExpressHelper.Loading.Close(); return false; }
                    break;
                case Variable.STEP4:
                    if (!SUB4.Save() && !SUB4.Box2Save()) { DevExpressHelper.Loading.Close(); return false; }
                    break;
            }
            
            DevExpressHelper.Loading.Close();
            return true;
            //FluentForm.FluentMessageBox.Show("저장되었습니다", "알림");
        }

        internal bool StepSave(string step)
        {
            DevExpressHelper.Loading.Open();

            //EXP_INFO SAVE
            string sql_exp = "";
            sql_exp = "UPDATE " + Variable.EXP_INF + " SET "
                    + " STATE = '" + step + "' "
                    + " WHERE EXP_SEQ = '" + GET_PARAM[0] + "' ";
            conn.SaveQuery(sql_exp);

            DevExpressHelper.Loading.Close();
            return true;
        }

        private void Init_MenuBtn(string step = Variable.STEP1)
        {
            DevExpress.XtraEditors.SimpleButton box = null;

            // 버튼 초기화
            Image_Step1.Appearance.BackColor = Variable.Color_LeftBasic1; Image_Step1.Appearance.BackColor2 = Variable.Color_LeftBasic2; Image_Step1.Appearance.ForeColor = Variable.Color_ForeBasic; Image_Step1.Appearance.Font = Variable.Font_LeftBasic;
            Image_Step2.Appearance.BackColor = Variable.Color_LeftBasic1; Image_Step2.Appearance.BackColor2 = Variable.Color_LeftBasic2; Image_Step2.Appearance.ForeColor = Variable.Color_ForeBasic; Image_Step2.Appearance.Font = Variable.Font_LeftBasic;
            Image_Step3.Appearance.BackColor = Variable.Color_LeftBasic1; Image_Step3.Appearance.BackColor2 = Variable.Color_LeftBasic2; Image_Step3.Appearance.ForeColor = Variable.Color_ForeBasic; Image_Step3.Appearance.Font = Variable.Font_LeftBasic;
            Image_Step4.Appearance.BackColor = Variable.Color_LeftBasic1; Image_Step4.Appearance.BackColor2 = Variable.Color_LeftBasic2; Image_Step4.Appearance.ForeColor = Variable.Color_ForeBasic; Image_Step4.Appearance.Font = Variable.Font_LeftBasic;          

            // 선택메뉴 이벤트 추가
            switch (step)
            {
                case Variable.STEP1: Event_StepButton(Variable.STEP1); box = Image_Step1; break;
                case Variable.STEP2: Event_StepButton(Variable.STEP2); box = Image_Step2; break;
                case Variable.STEP3: Event_StepButton(Variable.STEP3); box = Image_Step3; break;
                case Variable.STEP4: Event_StepButton(Variable.STEP4); box = Image_Step4; break;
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

                MoveStep(step);
            }

            DevExpressHelper.Loading.Close();
        }
    }
}
