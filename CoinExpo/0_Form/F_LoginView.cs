using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoinExpo._0_Form
{
    public partial class F_LoginView : XtraForm
    {
        public F_LoginView()
        {
            InitializeComponent();

            Setup();
        }

        private void Setup()
        {
            AdminIdSet();

#if DEBUG
            tb_ADMIN_ID.Text = Variable.ADMIN_ID;
            tb_ADMIN_PW.Text = Variable.ADMIN_PW;
#endif
        }

        private void AdminIdSet()
        {
            var isIdSave = Properties.Settings.Default.isIdSave;

            if(isIdSave)
            {
                //Admin Id Load
                var adminId = Properties.Settings.Default.savedId;

                if(adminId != null)
                    tb_ADMIN_ID.Text = adminId;
                else
                    tb_ADMIN_ID.Text = "";

                ck_ID_SAVE.Checked = true;
            }            
            else
            {
                tb_ADMIN_ID.Text = "";
                ck_ID_SAVE.Checked = false;
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string edit_id = tb_ADMIN_ID.Text;
            string edit_pw = tb_ADMIN_PW.Text;

            if(edit_id == Variable.ADMIN_ID && edit_pw == Variable.ADMIN_PW)
            {
                Variable.ADMIN_LOGIN_STATE = true;
                MessageBox.Show("관리자로 로그인 되었습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                Variable.ADMIN_LOGIN_STATE = false;
                MessageBox.Show("관리자 아이디, 비밀번호가 일치하지 않습니다.\n관리자에게 문의하세요.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void F_LoginView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(ck_ID_SAVE.Checked)
            {
                Properties.Settings.Default.isIdSave = true;
                Properties.Settings.Default.savedId = tb_ADMIN_ID.Text;

                Properties.Settings.Default.Save();
            }
            else
            {
                Properties.Settings.Default.isIdSave = false;
                Properties.Settings.Default.savedId = "";

                Properties.Settings.Default.Save();
            }
        }
    }
}
