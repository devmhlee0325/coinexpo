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
    public partial class P_TopButton : UserControl
    {
        public P_TopButton()
        {
            InitializeComponent();
        }

        private void P_TopButton_Load(object sender, EventArgs e)
        {
            Init_MenuImage();

            // 이벤트 설정
            Img_Logo.Click += new EventHandler(ImgMenu_Click);
            Img_Menu01.Click += new EventHandler(ImgMenu_Click);
            Img_Menu02.Click += new EventHandler(ImgMenu_Click);
            Img_Menu03.Click += new EventHandler(ImgMenu_Click);
            Img_Menu04.Click += new EventHandler(ImgMenu_Click);
            Img_Menu05.Click += new EventHandler(ImgMenu_Click);

            Img_Menu01.MouseHover += new EventHandler(Menu_MouseHover);
            Img_Menu02.MouseHover += new EventHandler(Menu_MouseHover);
            Img_Menu03.MouseHover += new EventHandler(Menu_MouseHover);
            Img_Menu04.MouseHover += new EventHandler(Menu_MouseHover);
            Img_Menu05.MouseHover += new EventHandler(Menu_MouseHover);

            Img_Menu01.MouseLeave += new EventHandler(Menu_MouseLeave);
            Img_Menu02.MouseLeave += new EventHandler(Menu_MouseLeave);
            Img_Menu03.MouseLeave += new EventHandler(Menu_MouseLeave);
            Img_Menu04.MouseLeave += new EventHandler(Menu_MouseLeave);
            Img_Menu05.MouseLeave += new EventHandler(Menu_MouseLeave);
        }

        private void Init_MenuImage()
        {
            Img_Menu01.Image = Properties.Resources.menu01;
            Img_Menu02.Image = Properties.Resources.menu03;
            Img_Menu03.Image = Properties.Resources.menu04;
            Img_Menu04.Image = Properties.Resources.menu02;
            Img_Menu05.Image = Properties.Resources.menu05;
        }
        internal byte menuPosition = 0x99;
        private void ImgMenu_Click(object sender, EventArgs e)
        {
            Init_MenuImage();

            PictureBox box = (PictureBox)sender;
            if (box.Name == Img_Menu01.Name) 
            { 
                Img_Menu01.Image = Properties.Resources.menu01_on;
                Img_Menu02.Image = Properties.Resources.menu03;
                Img_Menu03.Image = Properties.Resources.menu04;
                Img_Menu04.Image = Properties.Resources.menu02;
                Img_Menu05.Image = Properties.Resources.menu05;
                menuPosition = 0x00; 
            }
            if (box.Name == Img_Menu02.Name) 
            {
                Img_Menu01.Image = Properties.Resources.menu01;
                Img_Menu02.Image = Properties.Resources.menu03_on;
                Img_Menu03.Image = Properties.Resources.menu04;
                Img_Menu04.Image = Properties.Resources.menu02;
                Img_Menu05.Image = Properties.Resources.menu05;
                menuPosition = 0x01; 
            }
            if (box.Name == Img_Menu03.Name) 
            {
                Img_Menu01.Image = Properties.Resources.menu01;
                Img_Menu02.Image = Properties.Resources.menu03;
                Img_Menu03.Image = Properties.Resources.menu04_on;
                Img_Menu04.Image = Properties.Resources.menu02;
                Img_Menu05.Image = Properties.Resources.menu05;
                menuPosition = 0x02; 
            }
            if (box.Name == Img_Menu04.Name) 
            {
                Img_Menu01.Image = Properties.Resources.menu01;
                Img_Menu02.Image = Properties.Resources.menu03;
                Img_Menu03.Image = Properties.Resources.menu04;
                Img_Menu04.Image = Properties.Resources.menu02_on;
                Img_Menu05.Image = Properties.Resources.menu05;
                menuPosition = 0x003; 
            }
            if (box.Name == Img_Menu05.Name) 
            {
                Img_Menu01.Image = Properties.Resources.menu01;
                Img_Menu02.Image = Properties.Resources.menu03;
                Img_Menu03.Image = Properties.Resources.menu04;
                Img_Menu04.Image = Properties.Resources.menu02;
                Img_Menu05.Image = Properties.Resources.menu05_on;
                menuPosition = 0x04; 
            }
        }

        private void Menu_MouseHover(object sender, EventArgs e)
        {
            PictureBox box = (PictureBox)sender;
            if (box.Name == Img_Menu01.Name) { Img_Menu01.Image = Properties.Resources.menu01_mouseover; }
            if (box.Name == Img_Menu02.Name) { Img_Menu02.Image = Properties.Resources.menu03_mouseover; }
            if (box.Name == Img_Menu03.Name) { Img_Menu03.Image = Properties.Resources.menu04_mouseover; }
            if (box.Name == Img_Menu04.Name) { Img_Menu04.Image = Properties.Resources.menu02_mouseover; }
            if (box.Name == Img_Menu05.Name) { Img_Menu05.Image = Properties.Resources.menu05_mouseover; ; }
        }

        private void Menu_MouseLeave(object sender, EventArgs e)
        {
            PictureBox box = (PictureBox)sender;
            if (box.Name == Img_Menu01.Name) { if(menuPosition == 0x00)Img_Menu01.Image = Properties.Resources.menu01_on; else Img_Menu01.Image = Properties.Resources.menu01; }
            if (box.Name == Img_Menu02.Name) { if (menuPosition == 0x01) Img_Menu02.Image = Properties.Resources.menu03_on; else Img_Menu02.Image = Properties.Resources.menu03; }
            if (box.Name == Img_Menu03.Name) { if (menuPosition == 0x02) Img_Menu03.Image = Properties.Resources.menu04_on; else Img_Menu03.Image = Properties.Resources.menu04; }
            if (box.Name == Img_Menu04.Name) { if (menuPosition == 0x03) Img_Menu04.Image = Properties.Resources.menu02_on; else Img_Menu04.Image = Properties.Resources.menu02; }
            if (box.Name == Img_Menu05.Name) { if (menuPosition == 0x04) Img_Menu05.Image = Properties.Resources.menu05_on; else Img_Menu05.Image = Properties.Resources.menu05; }
        }
    }
}
