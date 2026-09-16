using System.Windows.Forms;

namespace CoinExpo
{
    class Fn_InputFormulaImage
    {
        public Fn_InputFormulaImage(PictureBox picturebox, string sc_group)
        {
            if (sc_group == "I01") { picturebox.Image = Properties.Resources.SC_I01; }
            if (sc_group == "I02") { picturebox.Image = Properties.Resources.SC_I02; }
            if (sc_group == "I03") { picturebox.Image = Properties.Resources.SC_I03; }
            if (sc_group == "I04") { picturebox.Image = Properties.Resources.SC_I04; }
            if (sc_group == "I05") { picturebox.Image = Properties.Resources.SC_I05; }
            if (sc_group == "I06") { picturebox.Image = Properties.Resources.SC_I06; }
            if (sc_group == "I07") { picturebox.Image = Properties.Resources.SC_I07; }
            if (sc_group == "I08") { picturebox.Image = Properties.Resources.SC_I08; }
            
            //if (sc_group == "N01") { picturebox.Image = Properties.Resources.SC_N01; }
            if (sc_group == "N02") { picturebox.Image = Properties.Resources.SC_N02; }
            if (sc_group == "N03") { picturebox.Image = Properties.Resources.SC_N03; }
            if (sc_group == "N04") { picturebox.Image = Properties.Resources.SC_N04; }
            if (sc_group == "N05") { picturebox.Image = Properties.Resources.SC_N05; }
            if (sc_group == "N06") { picturebox.Image = Properties.Resources.SC_N06; }
            if (sc_group == "N07") { picturebox.Image = Properties.Resources.SC_N07; }
            if (sc_group == "N08") { picturebox.Image = Properties.Resources.SC_N08; }

            if (sc_group == "C01") { picturebox.Image = Properties.Resources.SC_C01; }

            if (sc_group == "E01") { picturebox.Image = Properties.Resources.SC_E01; }
            if (sc_group == "E02") { picturebox.Image = Properties.Resources.SC_I02; }
            if (sc_group == "E03") { picturebox.Image = Properties.Resources.SC_I03; }
            if (sc_group == "E04") { picturebox.Image = Properties.Resources.SC_I08; }

            // 크기에 따른 PictureBox 사이즈 지정
            if (picturebox.Width > picturebox.Image.Width && picturebox.Height > picturebox.Image.Height)
            {
                picturebox.SizeMode = PictureBoxSizeMode.CenterImage;
            }
            //else if (sc_group == "C01") { picturebox.SizeMode = PictureBoxSizeMode.StretchImage; }
            else { picturebox.SizeMode = PictureBoxSizeMode.Zoom; }
        }
    }
}
