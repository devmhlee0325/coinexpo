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

namespace CoinExpo._5_Evaluation
{
    public partial class F_ViewProduct : XtraForm
    {
        string ProdSeq { get; set; }

        P_ViewProduct ProdInfoPanel;

        public F_ViewProduct(string prodseq)
        {
            InitializeComponent();

            ProdSeq = prodseq;

            Setup();
        }

        private void Setup()
        {
            ProdInfoPanel = new P_ViewProduct();
            ProdInfoPanel.Panel_Title.Visible = false;
            ProdInfoPanel.GET_PARAM[0] = ProdSeq;
            ProdInfoPanel.Dock = DockStyle.Fill;
            
            MainPanel.Controls.Add(ProdInfoPanel);
            ProdInfoPanel.Show();
        }

        private void Init()
        {

        }


    }
}
