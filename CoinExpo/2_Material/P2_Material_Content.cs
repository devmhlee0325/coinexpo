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
    public partial class P2_Material_Content : UserControl
    {
        // DB 연결
        SQLiteHelper.SQLQueryExecute conn = new SQLiteHelper.SQLQueryExecute(Program.DATABASE_SOURCE);

        // 부모 Control 참조
        P_MaterialEdit p_parent;

        private P3_Material_Content[] arr_pnsub;

        public P2_Material_Content(UserControl uc_parent)
        {
            InitializeComponent();
            flowLayoutPanel1.WrapContents = false;

            // 부모 Control 참조
            p_parent = (P_MaterialEdit)uc_parent;

            // 배열 초기화
            arr_pnsub = new P3_Material_Content[] { };

            //Panel_Sub.Visible = false;
            DevExpressHelper.Loading.Text("물질번호 및 함량정보 처리중");
            Init_ContentList();
            DevExpressHelper.Loading.Text();
            //Panel_Sub.Visible = true;
        }

        private void P2_Material_Content_Load(object sender, EventArgs e)
        {
            // 보기모드 설정
            if (p_parent.GET_STATE == Variable.MENU_VUE)
            {
                flowPanel_Btn21.Visible = false;
            }

            // 이벤트 정의
            this.Btn_Add.Click += new System.EventHandler(this.Btn_Add_Click);
            this.Btn_Delete.Click += new System.EventHandler(this.Btn_Delete_Click);
            this.Btn_DeleteAll.Click += new System.EventHandler(this.Btn_DeleteAll_Click);
        }

        private void Init_ContentList()
        {
            // 예외처리 설정
            if (p_parent.GET_PARAM == null) { label_NoContents.Visible = true; return; }

            // 물질함량정보
            string sql_list = Query.Material.LoadDetail("SUB_NO_CONTENT", p_parent.GET_PARAM[0]);
            DataSet ds_list = (DataSet)conn.LoadQuery(sql_list);

            // 예외처리 설정
            if (ds_list.Tables[0].Rows.Count == 0) { label_NoContents.Visible = true; return; }

            // PANEL 호출
            var dr_list = ds_list.Tables[0].AsEnumerable().GroupBy(r => r.Field<string>("DTL_SEQ"));
            for (int row = 0; row < dr_list.Count(); row++)
            {
                AddSubPanel();
            }
        }

        private void AddSubPanel(bool flag_new = false)
        {
            int arr_idx = arr_pnsub.Length;
            Array.Resize(ref arr_pnsub, arr_idx + 1);

            arr_pnsub[arr_idx] = new P3_Material_Content(p_parent, p_parent.GET_PARAM[0], flag_new == true ? "" : (arr_idx + 1).ToString());
            //new WinFormHelper.Control.PanelSubHelper().AddVerticalPanel(Program.MAIN_FORM, Panel_Sub, arr_pnsub[arr_idx]);
            new WinFormHelper.Control.PanelSubHelper().AddFlowLayoutPanel(Program.MAIN_FORM, flowLayoutPanel1, arr_pnsub[arr_idx]);

            // TextBox MultiLine 이벤트
            new Function.ControlHelper().AutoConvertSize(arr_pnsub[arr_idx].textBox_T22V03, this.Panel_Sub);
            new Function.ControlHelper().AutoConvertSize(arr_pnsub[arr_idx].textBox_T22V04, this.Panel_Sub);
            new Function.ControlHelper().AutoConvertSize(arr_pnsub[arr_idx].textBox_T22V05, this.Panel_Sub);
            new WinFormHelper.Control.PanelSubHelper().AutoScroll(Panel_Sub);
        }

        private void DelSubPanel(bool flag_all = false)
        {
            P3_Material_Content[] arr_pnsub_new = new P3_Material_Content[] { }; // arr_pnsub 복제본
            int arr_idx = arr_pnsub.Length;

            for (int row = 0; row < arr_idx; row++)
            {
                // 체크된 Panel 삭제
                if (arr_pnsub[row].checkBox1.Checked || flag_all)
                {
                    //new WinFormHelper.Control.PanelSubHelper().DelVerticalPanel(Panel_Sub, arr_pnsub[row]); // 컨트롤 삭제
                    new WinFormHelper.Control.PanelSubHelper().DelFlowLayoutPanel(flowLayoutPanel1, arr_pnsub[row]); // 컨트롤 삭제
                    arr_pnsub[row].Controls.Clear(); // Panel 배열 삭제
                    continue;
                }

                // 체크되지 않은 Panel 복제본에 누적
                int arr_pnsub_length = arr_pnsub_new.Length;
                Array.Resize(ref arr_pnsub_new, arr_pnsub_length + 1);
                arr_pnsub_new[arr_pnsub_length] = arr_pnsub[row];

                // 체크박스 번호 처리
                arr_pnsub_new[arr_pnsub_length].checkBox1.Text = (arr_pnsub_length + 1).ToString();
            }
            arr_pnsub = (P3_Material_Content[])arr_pnsub_new.Clone();
        }

        private bool Validation_Save()
        {
            return true;
        }

        internal bool Save()
        {
            // 예외처리
            if (!Validation_Save()) { return false; }

            // 이미 존재하는 값 초기화(삭제Y 처리)
            conn.SaveQuery(Query.Material.DeleteDetail("SUB_NO_CONTENT", p_parent.GET_PARAM[0]));

            // Panel 별 저장 Function 실행
            //foreach (var pn in arr_pnsub) { pn.Save(); }
            for (int row = 0; row < arr_pnsub.Length; row++)
            {
                arr_pnsub[row].Save(row);
            }

            return true;
        }


        private void Btn_Add_Click(object sender, EventArgs e)
        {
            AddSubPanel(false);

            label_NoContents.Visible = false;
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            //  선택 된 정보가 있는지 확인
            int check_cnt = 0;
            for (int row = 0; row < arr_pnsub.Length; row++) { if (arr_pnsub[row].checkBox1.Checked) { check_cnt++; } }
            if (check_cnt == 0) { FluentForm.FluentMessageBox.Show("선택 된 정보가 없습니다", "알림"); return; }

            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("선택 된 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { DelSubPanel(); }

            if (arr_pnsub.Length == 0) { label_NoContents.Visible = true; }
        }

        private void Btn_DeleteAll_Click(object sender, EventArgs e)
        {
            // 삭제 질의
            DialogResult dr = FluentForm.FluentMessageBox.Show("모든 정보를 삭제하시겠습니까? ", "알림", FluentForm.MessageTypes.YesNo);
            if (dr == DialogResult.Yes) { DelSubPanel(true); }

            label_NoContents.Visible = true;
        }
    }
}
