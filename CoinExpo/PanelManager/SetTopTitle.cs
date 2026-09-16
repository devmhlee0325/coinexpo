using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Drawing;

namespace CoinExpo.PanelManager
{
    class SetTopTitle
    {
        // UserControl 관리
        private static P_TopTitle ps_top;

        // PANEL 관리
        internal static Panel P_TOP;

        internal static void Init(Panel panel_top)
        {
            // TopTitle 초기화
            P_TOP = panel_top;
            ps_top = new P_TopTitle();

            // Panel 전환
            new WinFormHelper.Control.PanelHelper(Program.MAIN_FORM, panel_top, ps_top);
        }

        internal static void Move(string page = Variable.PAGE1, string menu = Variable.MENU_LST, string step = Variable.STEP1)
        {
            // Label 설정
            if (page == Variable.PAGE1) { ps_top.label_Title.Text = "소개"; ps_top.label_Path.Text = "＞시스템 소개"; }
            if (page == Variable.PAGE2)
            {
                //ps_top.label_Title.Text = ""; ps_top.label_Path.Text = "＞화학물질 정보";
                if (menu == Variable.MENU_LST) { ps_top.label_Title.Text = "화학물질 정보 조회"; ps_top.label_Path.Text = "＞화학물질 정보"; }
                if (menu == Variable.MENU_REG) { ps_top.label_Title.Text = "화학물질 정보 등록"; ps_top.label_Path.Text = "＞화학물질 정보＞등록"; }
                if (menu == Variable.MENU_EDT) { ps_top.label_Title.Text = "화학물질 정보 수정"; ps_top.label_Path.Text = "＞화학물질 정보＞수정"; }
                if (menu == Variable.MENU_VUE) { ps_top.label_Title.Text = "화학물질 정보 보기"; ps_top.label_Path.Text = "＞화학물질 정보＞보기"; }
            }
            if (page == Variable.PAGE3)
            {
                //ps_top.label_Title.Text = ""; ps_top.label_Path.Text = "＞생활화학제품 정보";
                if (menu == Variable.MENU_LST) { ps_top.label_Title.Text = "생활화학제품 정보 조회"; ps_top.label_Path.Text = "＞생활화학제품 정보"; }
                if (menu == Variable.MENU_REG) { ps_top.label_Title.Text = "생활화학제품 정보 등록"; ps_top.label_Path.Text = "＞생활화학제품 정보＞등록"; }
                if (menu == Variable.MENU_EDT) { ps_top.label_Title.Text = "생활화학제품 정보 수정"; ps_top.label_Path.Text = "＞생활화학제품 정보＞수정"; }
                if (menu == Variable.MENU_VUE) { ps_top.label_Title.Text = "생활화학제품 정보 보기"; ps_top.label_Path.Text = "＞생활화학제품 정보＞보기"; }
            }
            if (page == Variable.PAGE4)
            {
                if (menu == Variable.MENU_LST) { ps_top.label_Title.Text = "인체 흡입 노출평가 조회"; ps_top.label_Path.Text = "＞인체 흡입 노출평가"; }
                if (menu == Variable.MENU_REG) { ps_top.label_Title.Text = "인체 흡입 노출평가"; ps_top.label_Path.Text = "＞인체 흡입 노출평가 ＞등록"; }
                if (menu == Variable.MENU_EDT) { ps_top.label_Title.Text = "인체 흡입 노출평가"; ps_top.label_Path.Text = "＞인체 흡입 노출평가 ＞수정"; }
                //if (menu == Variable.MENU_VUE) { ps_top.label_Title.Text = "인체 흡입 노출평가"; ps_top.label_Path.Text = "＞인체 흡입 노출평가"; }
            }
            if (page == Variable.PAGE5)
            {
                ps_top.label_Title.Text = "제품 거동실험 분석"; ps_top.label_Path.Text = "＞제품 거동실험 분석";
            }

            // Button 설정
            ps_top.Init_Button();
            if (page == Variable.PAGE2)
            {
                if (menu == Variable.MENU_LST) { }
                if (menu == Variable.MENU_REG) { MoveEvent(ps_top.Btn_List, page, Variable.MENU_LST); SaveEvent(ps_top.Btn_Save, page, Variable.MENU_EDT); }
                if (menu == Variable.MENU_EDT) { MoveEvent(ps_top.Btn_List, page, Variable.MENU_LST); SaveEvent(ps_top.Btn_Save, page, Variable.MENU_EDT); }
                if (menu == Variable.MENU_VUE) { MoveEvent(ps_top.Btn_List, page, Variable.MENU_LST); MoveEvent(ps_top.Btn_Edit, page, Variable.MENU_EDT); }
            }
            if (page == Variable.PAGE3)
            {
                if (menu == Variable.MENU_LST) { }
                if (menu == Variable.MENU_REG) { MoveEvent(ps_top.Btn_List, page, Variable.MENU_LST); SaveEvent(ps_top.Btn_Save, page, Variable.MENU_EDT); }
                if (menu == Variable.MENU_EDT) { MoveEvent(ps_top.Btn_List, page, Variable.MENU_LST); SaveEvent(ps_top.Btn_Save, page, Variable.MENU_EDT); }
                if (menu == Variable.MENU_VUE) { MoveEvent(ps_top.Btn_List, page, Variable.MENU_LST); MoveEvent(ps_top.Btn_Edit, page, Variable.MENU_EDT); }
            }
            if (page == Variable.PAGE4)
            {
                if (menu == Variable.MENU_LST) { }
                if (menu == Variable.MENU_REG)
                {
                    MoveEvent(ps_top.Btn_List, page, Variable.MENU_LST);
                    MoveEvent(ps_top.Btn_Complete, page, Variable.MENU_LST);
                    if (step == Variable.STEP1) { } else { BackEvent(ps_top.Btn_Back, page, Variable.MENU_EDT); }
                    if (step == Variable.STEP4) { } else { NextEvent(ps_top.Btn_Next, page, Variable.MENU_EDT); }
                }
                if (menu == Variable.MENU_EDT)
                {
                    MoveEvent(ps_top.Btn_List, page, Variable.MENU_LST);
                    MoveEvent(ps_top.Btn_Complete, page, Variable.MENU_LST);
                    if (step == Variable.STEP1) { } else { BackEvent(ps_top.Btn_Back, page, Variable.MENU_EDT); }
                    if (step == Variable.STEP4) { } else { NextEvent(ps_top.Btn_Next, page, Variable.MENU_EDT); }
                }
                //if (menu == Variable.MENU_VUE) { MoveEvent(ps_top.Btn_List, page, Variable.MENU_LST); NextEvent(ps_top.Btn_Next, page, Variable.MENU_EDT); BackEvent(ps_top.Btn_Back, page, Variable.MENU_EDT); }

                if (step == Variable.STEP4)
                    ps_top.Btn_Complete.Visible = true;
                else
                    ps_top.Btn_Complete.Visible = false;
            }

            if(page != Variable.PAGE4 && page != Variable.PAGE5)
            {
                if (Variable.ADMIN_LOGIN_STATE)
                { 
                    if(menu == Variable.MENU_VUE)
                        ps_top.Btn_Edit.Visible = true; 
                    else
                        ps_top.Btn_Edit.Visible = false;
                }
                else
                    ps_top.Btn_Edit.Visible = false;
            }
        }

        //internal static void SubTitle(string page, string menu, string str)
        //{
        //    SetTopTitle.MoveTitle(page, menu);
        //    ps_top.label_Title.Text += " - " + str;
        //    ps_top.label_Path.Text += "＞" + str;
        //    FormResize();
        //}

        internal static void SubTitle(string page, string menu, string step, string str)
        {
            SetTopTitle.Move(page, menu, step);
            ps_top.label_Title.Text += " - " + str;
            ps_top.label_Path.Text += "＞" + str;
            FormResize();
        }

        internal static void FormResize()
        {
            // 메인 이미지 Resize
            if (ps_top == null || P_TOP == null) { return; }
            PanelResize(ps_top, P_TOP);
        }

        private static void PanelResize(UserControl uc, Panel pn)
        {
            uc.Width = pn.Width;
            uc.Height = pn.Height;
        }

        #region 버튼 이벤트 관련
        private static void MoveEvent(PictureBox box, string page, string menu, string[] param = null)
        {
            ActivateButton(box);
            box.Click += (sender, e) => { SetPanel.Move(page, menu); };
        }
        private static void SaveEvent(PictureBox box, string page, string menu)
        {
            ActivateButton(box);
            box.Click += (sender, e) => { SetPanel.Save(page, menu); };
        }
        private static void EditEvent(PictureBox box, string page, string menu)
        {
            ActivateButton(box);
            box.Click += (sender, e) => { FluentForm.FluentMessageBox.Show("수정버튼 기능 구현중입니다", "테스트"); };
        }
        private static void NextEvent(PictureBox box, string page, string menu)
        {
            ActivateButton(box);
            box.Click += (sender, e) => { SetPanel.Next(page, menu); };
        }

        private static void BackEvent(PictureBox box, string page, string menu)
        {
            ActivateButton(box);
            box.Click += (sender, e) => { SetPanel.Back(page, menu); };
        }
        private static void ActivateButton(PictureBox box)
        {
            box.Visible = true;
            RemoveClickEvent(box);
        }
        private static void RemoveClickEvent(PictureBox box)
        {
            System.Reflection.FieldInfo f1 = typeof(Control).GetField("EventClick", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            object obj = f1.GetValue(box);
            System.Reflection.PropertyInfo pi = box.GetType().GetProperty("Events", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            System.ComponentModel.EventHandlerList list = (System.ComponentModel.EventHandlerList)pi.GetValue(box, null);
            list.RemoveHandler(obj, list[obj]);
        }
        #endregion
    }
}
