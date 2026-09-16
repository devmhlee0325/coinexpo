using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoinExpo.Function
{
    internal class ControlHelper
    {
        private System.Windows.Forms.Control P_ROOT;
        private const int ENTERKEY_HEIGHT = 20;

        internal void AutoConvertSize(System.Windows.Forms.Control box, System.Windows.Forms.Control root)
        {
            P_ROOT = root;
            System.Drawing.SizeF MessageSize = box.CreateGraphics().MeasureString(box.Text, box.Font, box.Width, new System.Drawing.StringFormat(0));
            if (Convert.ToInt32(MessageSize.Height) > box.Height)
            {
                //box.Width = Convert.ToInt32(MessageSize.Width);
                int heights = Convert.ToInt32(MessageSize.Height) - box.Height + box.Margin.Top + box.Margin.Bottom;
                ControlHeightParents(box, heights, root);
                box.Height = Convert.ToInt32(MessageSize.Height);
            }
            box.TextChanged += new EventHandler(textBox_TextChanged);
        }

        private void AutoConvertSizeInput(System.Windows.Forms.Control box, System.Windows.Forms.Control root)
        {
            P_ROOT = root;
            System.Drawing.SizeF MessageSize = box.CreateGraphics().MeasureString(box.Text, box.Font, box.Width, new System.Drawing.StringFormat(0));
            if (Convert.ToInt32(MessageSize.Height) + ENTERKEY_HEIGHT > box.Height)
            {
                int heights = Convert.ToInt32(MessageSize.Height) + ENTERKEY_HEIGHT - box.Height;
                ControlHeightParents(box, heights, root);
                box.Height = Convert.ToInt32(MessageSize.Height) + ENTERKEY_HEIGHT;
            }
        }

        private void ControlHeightParents(System.Windows.Forms.Control box, int height, System.Windows.Forms.Control root)
        {
            System.Windows.Forms.Control p_box = box.Parent;
            p_box.Height += height;

            // TableLayoutPanel 처리
            if (p_box.GetType() == typeof(System.Windows.Forms.TableLayoutPanel))
            {
                // 해당 Row 높이 조절
                System.Windows.Forms.TableLayoutPanelCellPosition pos = ((System.Windows.Forms.TableLayoutPanel)p_box).GetPositionFromControl(box);
                ((System.Windows.Forms.TableLayoutPanel)p_box).RowStyles[pos.Row].Height += height;
            }

            // Root 까지 Parent Control 조절 (재귀함수)
            if (p_box.Parent != null)
            {
                if (p_box.Parent.Name != root.Name)
                {
                    ControlHeightParents(p_box, height, root);
                }
            }
        }

        internal void textBox_TextChanged(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox box = (System.Windows.Forms.TextBox)sender;
            AutoConvertSizeInput(box, P_ROOT);
        }
    }
}
