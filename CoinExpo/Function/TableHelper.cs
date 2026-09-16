using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Drawing;

namespace CoinExpo.Function
{
    internal class TableHelper
    {
        internal void AddLastRow(Panel panel, TableLayoutPanel table, List<Control> ctrls, int height_row)
        {
            panel.Height += height_row + 1;
            table.Height += height_row + 1;
            table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, height_row));
            table.RowStyles[table.RowCount - 1].Height = height_row;

            for (int col = 0; col < ctrls.Count; col++)
            {
                // 예외처리 설정
                if (ctrls[col] == null) { continue; }

                // TextBox TabIndex 설정
                if (ctrls[col].GetType() == typeof(TextBox)) { ctrls[col].TabIndex = (table.RowCount * 100) + col; }
                
                ctrls[col].Parent = table;
                table.SetCellPosition(ctrls[col], new TableLayoutPanelCellPosition(col, table.RowCount - 1));
            }
        }

        internal void AddLastRows(Panel panel, TableLayoutPanel table, List<Control> ctrls, int[] height_row, int line_cnt)
        {
            // Table Row 추가
            table.RowCount += line_cnt;
            for (int row = line_cnt; row > 0; row--)
            {
                panel.Height += height_row[line_cnt - row] + 1;
                table.Height += height_row[line_cnt - row] + 1;
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, height_row[line_cnt - row]));
                table.RowStyles[table.RowCount - row].Height = height_row[line_cnt - row];
            }

            // Column에 따른 Control 입력
            int cols = ctrls.Count / line_cnt;
            for (int row = 0; row < line_cnt; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    // control index
                    int idx = col + (row * cols);

                    // 예외처리 설정
                    if (ctrls[idx] == null) { continue; }

                    // TextBox TabIndex 설정
                    if (ctrls[col].GetType() == typeof(TextBox)) { ctrls[col].TabIndex = (table.RowCount * 100) + col; }

                    ctrls[idx].Parent = table;
                    table.SetCellPosition(ctrls[idx], new TableLayoutPanelCellPosition(col, table.RowCount - line_cnt + row));
                }
            }            
        }

        public void DeleteRow(TableLayoutPanel panel, int del_row)
        {
            // 삭제 행 높이
            int del_height = Convert.ToInt32(panel.RowStyles[del_row].Height);

            // 지정되 행 삭제
            panel.SuspendLayout();
            for (int col = 0; col < panel.ColumnCount; col++)
            {
                System.Windows.Forms.Control c = panel.GetControlFromPosition(col, del_row);
                panel.Controls.Remove(c);
                //c.Dispose();
            }
            for (int row = del_row; row < panel.RowCount - 1; row++)
            {
                for (int col = 0; col < panel.ColumnCount; col++)
                {
                    try { panel.SetRow(panel.GetControlFromPosition(col, row + 1), row); } catch { }
                }
            }
            panel.RowStyles.RemoveAt(del_row);
            panel.RowCount--;
            panel.ResumeLayout(false);
            panel.PerformLayout();

            // PANEL 높이 설정(BORDER LINE 두께 1)
            panel.Height = panel.Height - del_height - 1;
        }

        internal bool CheckRowFlag(TableLayoutPanel table, int row_header = 0, int col_ckbox = 0)
        {
            for (int row = table.RowStyles.Count - 1; row >= row_header; row--)
            {
                CheckBox box = (CheckBox)table.GetControlFromPosition(col_ckbox, row);
                if (box.Checked) { return true; }
            }
            return false;
        }

        internal void CheckRowNumber(TableLayoutPanel table, int row_header, int col_ckbox = 0, int line_cnt = 1)
        {
            int num = 1;

            // 유해성 분류 CheckBox 설정
            for (int row = row_header; row < table.RowCount; row++)
            {
                if (table.GetControlFromPosition(col_ckbox, row).GetType() == typeof(CheckBox))
                {
                    ((CheckBox)table.GetControlFromPosition(col_ckbox, row)).Text = (num/line_cnt).ToString();
                    num++;
                }
            }
        }

        internal void ControlBoxDecor(Object box)
        {
            // 예외처리 설정
            if (box == null) { return; }

            if (box.GetType() == typeof(Label))
            {
                ((Label)box).Dock = DockStyle.Fill;
                ((Label)box).Margin = new Padding(0);
                ((Label)box).Padding = new Padding(5);
                //((Label)box).Font = new Font("맑은 고딕", 9, FontStyle.Bold);
                ((Label)box).TextAlign = ContentAlignment.MiddleCenter;
            }
            if (box.GetType() == typeof(RichTextBox))
            {
                ((RichTextBox)box).Dock = DockStyle.Fill;
                ((RichTextBox)box).Margin = new Padding(0, 0, 0, 0);
                ((RichTextBox)box).Padding = new Padding(5);
                ((RichTextBox)box).MaxLength = 100;
                ((RichTextBox)box).Multiline = false;
                ((RichTextBox)box).ReadOnly = true;
                ((RichTextBox)box).BackColor = Color.White;
                ((RichTextBox)box).Margin = new Padding(0);
                ((RichTextBox)box).Font = new Font("Cambria", 13F, FontStyle.Regular);
                ((RichTextBox)box).Size = new Size(500, 20);
                ((RichTextBox)box).BorderStyle = BorderStyle.None;
                ((RichTextBox)box).ScrollBars = RichTextBoxScrollBars.None;
                //((RichTextBox)box).Cursor = Cursors.Arrow;
                ((RichTextBox)box).Enter += (sender, e) => {((RichTextBox)box).Parent.Focus(); };
            }
            if (box.GetType() == typeof(CheckBox))
            {
                //((CheckBox)box).Anchor = AnchorStyles.Left | AnchorStyles.Right;
                ((CheckBox)box).Dock = DockStyle.Fill;
                ((CheckBox)box).Margin = new Padding(0, 0, 0, 0);
                ((CheckBox)box).Padding = new Padding(5);
                ((CheckBox)box).Font = new Font("맑은 고딕", 9, FontStyle.Regular);
            }
            if (box.GetType() == typeof(TextBox))
            {
                ((TextBox)box).Anchor = AnchorStyles.Left | AnchorStyles.Right;
                ((TextBox)box).Margin = new Padding(3);
                ((TextBox)box).Padding = new Padding(5);
                ((TextBox)box).BackColor = Color.White;
                ((TextBox)box).Font = new Font("맑은 고딕", 9, FontStyle.Regular);
                ((TextBox)box).BorderStyle = BorderStyle.FixedSingle;
                ((TextBox)box).TextAlign = HorizontalAlignment.Left;
            }
            if (box.GetType() == typeof(ComboBox))
            {
                ((ComboBox)box).Anchor = AnchorStyles.Left | AnchorStyles.Right;
                ((ComboBox)box).Margin = new Padding(3);
                ((ComboBox)box).Padding = new Padding(5);
                ((ComboBox)box).BackColor = Color.White;
                ((ComboBox)box).Font = new Font("맑은 고딕", 9, FontStyle.Regular);
                ((ComboBox)box).DropDownStyle = ComboBoxStyle.DropDownList;
                ((ComboBox)box).FlatStyle = FlatStyle.Standard;
                ((ComboBox)box).FormattingEnabled = true;
            }
        }

        internal void ControlReadOnly(TableLayoutPanel table)
        {
            foreach (Control c in table.Controls)
            {
                if (c.GetType() == typeof(TableLayoutPanel) && c.Controls.Count > 0)
                {
                    ControlReadOnly((TableLayoutPanel)c);
                }
                else if (c.GetType() == typeof(TextBox))
                {
                    ((TextBox)c).BorderStyle = BorderStyle.None;
                    ((TextBox)c).BackColor = Color.White;
                    ((TextBox)c).Anchor = AnchorStyles.Left | AnchorStyles.Right;
                    ((TextBox)c).Margin = new Padding(5, ((TextBox)c).Margin.Top + 5, 5, ((TextBox)c).Margin.Bottom + 5);
                    ((TextBox)c).Enabled = false;
                }
                else if (c.GetType() == typeof(RichTextBox))
                {
                    ((RichTextBox)c).BorderStyle = BorderStyle.None;
                    ((RichTextBox)c).BackColor = Color.White;
                    ((RichTextBox)c).Anchor = AnchorStyles.Left | AnchorStyles.Right;
                    ((RichTextBox)c).Margin = new Padding(5, ((RichTextBox)c).Margin.Top + 5, 5, ((RichTextBox)c).Margin.Bottom + 5);
                    ((RichTextBox)c).Enabled = false;
                }
                else if (c.GetType() == typeof(ComboBox))
                {
                    //((ComboBox)c).DropDownStyle = ComboBoxStyle.DropDownList;
                    //((ComboBox)c).FlatStyle = FlatStyle.Flat;
                    //((ComboBox)c).BackColor = Color.White;
                    //((ComboBox)c).Anchor = AnchorStyles.Left | AnchorStyles.Right;
                    //((ComboBox)c).Enabled = false;

                    //// Label 생성
                    //Label nLabel = new Label();
                    //((ComboBox)c).Visible = false;

                    //// 기본값 입력
                    //nLabel.Parent = table;
                    //table.SetCellPosition(nLabel, table.GetCellPosition(c));
                    //if (((ComboBox)c).SelectedIndex > 0) { nLabel.Text = ((ComboBox)c).Text; }

                    //// Label Decor
                    //ControlBoxDecor(nLabel);
                    //nLabel.ForeColor = SystemColors.GrayText;
                    //nLabel.TextAlign = ContentAlignment.MiddleLeft;

                    Label nLabel = ConvertToLabel(table, c);
                    if (((ComboBox)c).SelectedIndex > 0) { nLabel.Text = ((ComboBox)c).Text; }
                    else
                        nLabel.Text = "";
                    ControlBoxDecor(nLabel);
                    nLabel.ForeColor = SystemColors.GrayText;
                    if (c.Name == "comboBox_T31V00")
                        nLabel.TextAlign = ContentAlignment.MiddleCenter;
                    else
                        nLabel.TextAlign = ContentAlignment.MiddleLeft;
                    nLabel.AutoEllipsis = true;
                }
                else if (c.GetType() == typeof(CheckBox))
                {
                    ((CheckBox)c).Enabled = false;

                    ((CheckBox)c).TextAlign = ContentAlignment.MiddleCenter;
                    ((CheckBox)c).Appearance = Appearance.Button;
                    ((CheckBox)c).FlatStyle = FlatStyle.Flat;
                    ((CheckBox)c).FlatAppearance.BorderSize = 0;
                }
                else if (c.GetType() == typeof(P3_Material_HazardCategory))
                {
                    var obj = ((P3_Material_HazardCategory)c).MainTablePanel;
                    ControlReadOnly(obj);
                }
            }
        }

        internal void CheckBoxEnable(TableLayoutPanel table)
        {
            foreach (Control c in table.Controls)
            {
                if (c.GetType() == typeof(TableLayoutPanel) && c.Controls.Count > 0)
                {
                    CheckBoxEnable((TableLayoutPanel)c);
                }
                else if (c.GetType() == typeof(CheckBox))
                {
                    ((CheckBox)c).Enabled = true;

                    ((CheckBox)c).Appearance = Appearance.Normal;
                    ((CheckBox)c).FlatStyle = FlatStyle.Standard;
                    ((CheckBox)c).FlatAppearance.BorderSize = 1;
                }
                else if (c.GetType() == typeof(P3_Material_HazardCategory))
                {
                    var obj = ((P3_Material_HazardCategory)c).MainTablePanel;
                    CheckBoxEnable(obj);
                }
            }
        }

        internal void MultiLineControlReadOnly(TableLayoutPanel table)
        {
            foreach (Control c in table.Controls)
            {
                if (c.GetType() == typeof(TableLayoutPanel) && c.Controls.Count > 0)
                {
                    ControlReadOnly((TableLayoutPanel)c);
                }
                else if (c.GetType() == typeof(TextBox))
                {
                    ((TextBox)c).BorderStyle = BorderStyle.None;
                    ((TextBox)c).BackColor = Color.White;
                    ((TextBox)c).Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
                    ((TextBox)c).Margin = new Padding(5, ((TextBox)c).Margin.Top + 5, 5, ((TextBox)c).Margin.Bottom + 5);
                    ((TextBox)c).Enabled = false;
                }
                else if (c.GetType() == typeof(RichTextBox))
                {
                    ((RichTextBox)c).BorderStyle = BorderStyle.None;
                    ((RichTextBox)c).BackColor = Color.White;
                    ((RichTextBox)c).Anchor = AnchorStyles.Left | AnchorStyles.Right;
                    ((RichTextBox)c).Margin = new Padding(5, ((RichTextBox)c).Margin.Top + 5, 5, ((RichTextBox)c).Margin.Bottom + 5);
                    ((RichTextBox)c).Enabled = false;
                }
                else if (c.GetType() == typeof(ComboBox))
                {
                    //((ComboBox)c).DropDownStyle = ComboBoxStyle.DropDownList;
                    //((ComboBox)c).FlatStyle = FlatStyle.Flat;
                    //((ComboBox)c).BackColor = Color.White;
                    //((ComboBox)c).Anchor = AnchorStyles.Left | AnchorStyles.Right;
                    //((ComboBox)c).Enabled = false;

                    //// Label 생성
                    //Label nLabel = new Label();
                    //((ComboBox)c).Visible = false;

                    //// 기본값 입력
                    //nLabel.Parent = table;
                    //table.SetCellPosition(nLabel, table.GetCellPosition(c));
                    //if (((ComboBox)c).SelectedIndex > 0) { nLabel.Text = ((ComboBox)c).Text; }

                    //// Label Decor
                    //ControlBoxDecor(nLabel);
                    //nLabel.ForeColor = SystemColors.GrayText;
                    //nLabel.TextAlign = ContentAlignment.MiddleLeft;

                    Label nLabel = ConvertToLabel(table, c);
                    if (((ComboBox)c).SelectedIndex > 0) { nLabel.Text = ((ComboBox)c).Text; }
                    else
                        nLabel.Text = "";
                    ControlBoxDecor(nLabel);
                    nLabel.ForeColor = SystemColors.GrayText;
                    nLabel.TextAlign = ContentAlignment.MiddleLeft;
                    nLabel.AutoEllipsis = true;
                }
                else if (c.GetType() == typeof(CheckBox))
                {
                    ((CheckBox)c).Enabled = false;

                    ((CheckBox)c).TextAlign = ContentAlignment.MiddleCenter;
                    ((CheckBox)c).Appearance = Appearance.Button;
                    ((CheckBox)c).FlatStyle = FlatStyle.Flat;
                    ((CheckBox)c).FlatAppearance.BorderSize = 0;
                }
                else if (c.GetType() == typeof(P3_Material_HazardCategory))
                {
                    var obj = ((P3_Material_HazardCategory)c).MainTablePanel;
                    ControlReadOnly(obj);
                }
            }
        }

        /// <summary>
        /// Factor 입력 Form
        /// </summary>
        internal void FactorTableDecor(TableLayoutPanel table, List<Control> ctrls, int rows, int startrow)
        {
            // 공통 처리
            foreach (var item in ctrls) { new Function.TableHelper().ControlBoxDecor(item); }

            if(ctrls[1].GetType() == typeof(Label))
                ((Label)ctrls[1]).TextAlign = ContentAlignment.MiddleLeft;
            if (ctrls[2].GetType() == typeof(Label))
                ((Label)ctrls[2]).TextAlign = ContentAlignment.MiddleLeft;

            if (ctrls[3] != null)
            {
                if (ctrls[3].GetType() == typeof(TextBox))
                {
                    ((TextBox)ctrls[3]).TextAlign = HorizontalAlignment.Right;
                    ((TextBox)ctrls[3]).BorderStyle = BorderStyle.None;
                }
                else if (ctrls[3].GetType() == typeof(Label))
                {
                    ((Label)ctrls[3]).TextAlign = ContentAlignment.MiddleRight;
                    ((Label)ctrls[3]).TextAlign = ContentAlignment.MiddleRight;
                    ctrls[3].BackColor = Variable.Color_BackPoint;
                }
            }

            if (ctrls[4] != null)
            {
                if (ctrls[4].GetType() == typeof(TextBox))
                {
                    ((TextBox)ctrls[4]).TextAlign = HorizontalAlignment.Left;
                    ((TextBox)ctrls[4]).BorderStyle = BorderStyle.None;
                }
                else if (ctrls[4].GetType() == typeof(Label))
                {
                    ((Label)ctrls[4]).TextAlign = ContentAlignment.MiddleLeft;
                    ((Label)ctrls[4]).TextAlign = ContentAlignment.MiddleLeft;
                    ctrls[4].BackColor = Variable.Color_BackPoint;

                    ctrls[0].BackColor = Variable.Color_BackPoint;
                    ctrls[1].BackColor = Variable.Color_BackPoint;
                    ctrls[2].BackColor = Variable.Color_BackPoint;
                }
            }



            // 상단 기본값 구분 처리
            if (rows <= startrow)
            {
                ctrls[0].BackColor = Variable.Color_BackPoint;
                ctrls[1].BackColor = Variable.Color_BackPoint;
                ctrls[2].BackColor = Variable.Color_BackPoint;

                ctrls[3].BackColor = Variable.Color_BackPoint;
                ctrls[4].BackColor = Variable.Color_BackPoint;

                //ConvertToLabel(table, ctrls[3]).BackColor = Variable.Color_BackPoint;
                //ConvertToLabel(table, ctrls[4]).BackColor = Variable.Color_BackPoint;

                ctrls[3].Enabled = false;
                ctrls[4].Enabled = false;
            }
            //else
            //{
            //    ctrls[0].BackColor = Variable.Color_BackPoint2;
            //    ctrls[1].BackColor = Variable.Color_BackPoint2;
            //    ctrls[2].BackColor = Variable.Color_BackPoint2;
            //    ctrls[3].BackColor = Variable.Color_BackPoint2;
            //    ctrls[4].BackColor = Variable.Color_BackPoint2;
            //}
        }

        internal Label ConvertToLabel(TableLayoutPanel table, Control box)
        {
            // Label 생성
            Label nLabel = new Label();
            box.Visible = false;
            nLabel.Parent = table;

            // 기본값 입력
            table.SetCellPosition(nLabel, table.GetCellPosition(box));

            // Label Decor
            nLabel.Dock = DockStyle.Fill;
            nLabel.Margin = new Padding(0);
            nLabel.Padding = new Padding(5);

            return nLabel;
        }
    }
}
