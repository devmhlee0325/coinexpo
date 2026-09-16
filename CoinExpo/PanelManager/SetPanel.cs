using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Drawing;
using CoinExpo._5_Evaluation;

namespace CoinExpo.PanelManager
{
    class SetPanel
    {
        // UserControl 관리
        private static P_MainPanel pn_main;
        private static P_MainView pn_view;

        // PANEL 관리
        //internal static Panel P_MAIN;
        //internal static Panel P_SUB;
        //internal static Panel P_IMAGE;
        internal static Panel PM_MAIN;
        internal static Panel PM_SUB;
        internal static Panel PM_IMAGE;
        internal static Panel PV_MAIN;
        internal static Panel PV_SUB;

        // UserControl 관리
        public static P_StartImage IMG_MAIN;
        private static P_StartImage IMG_SUB;

        public static P_SystemIntro TAB1;
        public static P_MaterialList TAB2_0;
        public static P_MaterialEdit TAB2_1;
        public static P_MaterialEdit TAB2_2;
        public static P_ProductList TAB3_0;
        public static P_AddProduct TAB3_1;
        public static P_ViewProduct TAB3_2;
        public static P_ExposureList TAB4_0;
        public static P1_ExposureEdit TAB4_1;
        public static P_Evaluation TAB5_0;

        // 변수 관리
        private const int img_padding_top = 30;

        internal static void Init(P_MainPanel panel)
        {
            pn_main = panel;
            PM_MAIN = ((FluentForm.FM_Fluent)Program.MAIN_FORM).Panel_Main;
            PM_SUB = panel.Panel_Sub;
            PM_IMAGE = new Panel();

            if (pn_main != null)
            {
                // PANEL MAIN 초기화
                pn_main.Panel_Sub.Controls.Clear();
                pn_main.Panel_Sub.Controls.Add(Program.MAIN_VIEW);

                IMG_MAIN = new P_StartImage();
                IMG_SUB = new P_StartImage();
                IMG_SUB.btnExposureClick += btnExposureClick;
            }
        }

        internal static void Init(P_MainView panel, string[] param = null)
        {
            pn_view = panel;
            PV_MAIN = PM_SUB;
            PV_SUB = panel.Panel_Sub;

            if (pn_view != null)
            {
                // PANEL MAIN 초기화
                pn_view.Panel_Sub.Controls.Clear();

                TAB1 = new P_SystemIntro();
                TAB2_0 = new P_MaterialList();
                TAB2_1 = new P_MaterialEdit();
                TAB2_2 = new P_MaterialEdit();
                TAB3_0 = new P_ProductList();
                TAB3_1 = new P_AddProduct();
                TAB3_2 = new P_ViewProduct();
                TAB4_0 = new P_ExposureList();
                TAB4_1 = new P1_ExposureEdit();
                TAB5_0 = new P_Evaluation();
            }
        }

        internal static void Move(string page = Variable.PAGE0, string menu = Variable.MENU_LST, string[] param = null)
        {
            DevExpressHelper.Loading.Open();
            // PANEL 초기화
            Init(pn_main);
            Init(pn_view);

            // Panel 설정
            View(page, menu, param);
            DevExpressHelper.Loading.Close();
        }

        private static void View(string page = Variable.PAGE0, string menu = Variable.MENU_LST, string[] param = null)
        {
            // MainImage 닫기
            //MainImage(false);

            DevExpressHelper.Loading.Open();

            //SetTopTitle.Move(page, menu);
            if (page == Variable.PAGE0) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_main.Panel_Sub, IMG_SUB); }
            else
            {
                if (page == Variable.PAGE1) { new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_view.Panel_Sub, TAB1); }
                if (page == Variable.PAGE2)
                {
                    if (menu == Variable.MENU_LST) { InitTitleView(TAB2_0.Panel_Title, page, menu); new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_view.Panel_Sub, TAB2_0); }
                    if (menu == Variable.MENU_REG || menu == Variable.MENU_EDT)
                    {
                        InitTitleView(TAB2_1.Panel_Title, page, menu);
                        TAB2_1.GET_STATE = menu;
                        new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_view.Panel_Sub, TAB2_1);
                    }
                    if (menu == Variable.MENU_VUE)
                    {
                        InitTitleView(TAB2_2.Panel_Title, page, menu);
                        TAB2_2.GET_STATE = menu;
                        new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_view.Panel_Sub, TAB2_2);
                    }
                }
                if (page == Variable.PAGE3)
                {
                    if (menu == Variable.MENU_LST) { InitTitleView(TAB3_0.Panel_Title, page, menu); new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_view.Panel_Sub, TAB3_0); }
                    if (menu == Variable.MENU_REG || menu == Variable.MENU_EDT) 
                    {
                        TAB3_1.GET_STATE = menu;
                        new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_view.Panel_Sub, TAB3_1);
                        InitTitleView(TAB3_1.Panel_Title, page, menu);                        
                    }
                    if (menu == Variable.MENU_VUE) 
                    {
                        new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_view.Panel_Sub, TAB3_2);
                        InitTitleView(TAB3_2.Panel_Title, page, menu);                        
                    }
                }
                if (page == Variable.PAGE4)
                {
                    if (menu == Variable.MENU_LST) { InitTitleView(TAB4_0.Panel_Title, page, menu); new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_view.Panel_Sub, TAB4_0); }
                    if (menu == Variable.MENU_REG)
                    {
                        InitTitleView(TAB4_1.Panel_Title, page, menu);
                        TAB4_1.GET_STATE = menu;
                        TAB4_1.GET_STEP = Variable.STEP1;
                        new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_view.Panel_Sub, TAB4_1);
                    }
                    if (menu == Variable.MENU_EDT)
                    {
                        InitTitleView(TAB4_1.Panel_Title, page, menu, TAB4_1.GET_STEP);
                        TAB4_1.GET_STATE = menu;
                        new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_view.Panel_Sub, TAB4_1);
                    }
                }
                if(page == Variable.PAGE5)
                {
                    InitTitleView(TAB5_0.Panel_Title, page, menu);
                    new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, pn_view.Panel_Sub, TAB5_0);
                }
            }

            DevExpressHelper.Loading.Close();

            // 최초 1회 Resize 진행
            FormResize();
            SetTopTitle.FormResize();
        }

        private static void InitTitleView(Panel pn_title, string page, string menu, string step = Variable.STEP1)
        {
            SetTopTitle.Init(pn_title);
            SetTopTitle.Move(page, menu, step);
            SetTopTitle.FormResize();
        }

        internal static void Save(string page = Variable.PAGE0, string menu = null, string[] param = null)
        {
            if (page == Variable.PAGE2)
            {
                if (menu == Variable.MENU_EDT) { TAB2_1.Save(); /*View(page, Variable.MENU_VUE);*/ }
            }

            if (page == Variable.PAGE3) 
            {
                if (menu == Variable.MENU_EDT) { if (TAB3_1.Save()) { View(page, Variable.MENU_LST); } }
            }

            if (page == Variable.PAGE4)
            {
                if (menu == Variable.MENU_EDT) { if (TAB4_1.Save()) { View(page, Variable.MENU_LST); } }
                //STEP Back, Next
            }
        }

        internal static void Next(string page = Variable.PAGE0, string menu = Variable.MENU_LST, string[] param = null)
        {
            if (page == Variable.PAGE4)
            {
                if (TAB4_1.GET_STEP == Variable.STEP1) { if (TAB4_1.Save()) { TAB4_1.MoveStep(Variable.STEP2); TAB4_1.StepSave(Variable.STEP2); return; } }
                if (TAB4_1.GET_STEP == Variable.STEP2) { if (TAB4_1.Save()) { TAB4_1.MoveStep(Variable.STEP3); TAB4_1.StepSave(Variable.STEP3); return; } }
                if (TAB4_1.GET_STEP == Variable.STEP3) { if (TAB4_1.Save()) { TAB4_1.MoveStep(Variable.STEP4); TAB4_1.StepSave(Variable.STEP4); return; } }                
            }
        }

        internal static void Back(string page = Variable.PAGE0, string menu = Variable.MENU_LST, string[] param = null)
        {
            if (page == Variable.PAGE4)
            {
                if (TAB4_1.GET_STEP == Variable.STEP4) { TAB4_1.MoveStep(Variable.STEP3); TAB4_1.StepSave(Variable.STEP3); return; }
                if (TAB4_1.GET_STEP == Variable.STEP3) { TAB4_1.MoveStep(Variable.STEP2); TAB4_1.StepSave(Variable.STEP2); return; }
                if (TAB4_1.GET_STEP == Variable.STEP2) { TAB4_1.MoveStep(Variable.STEP1); TAB4_1.StepSave(Variable.STEP1); return; }
            }
        }

        internal static void FormResize()
        {
            // 메인 이미지 Resize
            if (PM_IMAGE != null)
            {
                PM_IMAGE.Width = Program.MAIN_FORM.Width;
                PM_IMAGE.Height = Program.MAIN_FORM.Height;
            }

            // 현재 페이지 Resize
            pn_main.Width = PM_MAIN.Width;
            pn_main.Height = PM_MAIN.Height;
            pn_view.Width = PV_MAIN.Width;
            pn_view.Height = PV_MAIN.Height;

            // NULL 예외처리
            if (IMG_MAIN != null) { try { PanelResize(IMG_MAIN, PM_IMAGE); IMG_MAIN.Height = PM_IMAGE.Height - img_padding_top; } catch { } }
            if (IMG_SUB != null) { try { PanelResize(IMG_SUB, PM_SUB); } catch { } }
        }

        private static void PanelResize(UserControl uc, Panel pn)
        {
            uc.Width = pn.Width;
            uc.Height = pn.Height;
        }

        internal static void FlowPanel_SizeChanged(object sender, EventArgs e)
        {
            FlowLayoutPanel panel = (FlowLayoutPanel)sender;

            // Child Controls
            foreach (var item in panel.Controls)
            {
                if (item.GetType() == typeof(UserControl))
                {
                    ((UserControl)item).Width = panel.Width;
                }
                if (item.GetType() == typeof(Panel))
                {
                    ((Panel)item).Width = panel.Width;
                }
            }
        }

        internal static void MainImage(bool flag = true)
        {
            if (flag)
            {
                // 메인이미지 설정
                PM_IMAGE.Parent = Program.MAIN_FORM;
                PM_IMAGE.Width = Program.FORM_WIDTH;
                PM_IMAGE.Height = Program.FORM_HEIGHT - img_padding_top;
                PM_IMAGE.Location = new Point(0, img_padding_top);
                PM_IMAGE.Controls.Clear();
                PM_IMAGE.Controls.Add(IMG_MAIN);
                PM_IMAGE.BringToFront();
                FormResize();
            }
            else { PM_IMAGE.Visible = false; }
        }

        internal static void btnExposureClick(object sender, EventArgs e)
        {
            Move(Variable.PAGE4);
        }
    }
}
