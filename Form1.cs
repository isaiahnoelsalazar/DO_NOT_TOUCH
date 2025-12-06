using System.Windows.Forms;

namespace DO_NOT_TOUCH
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                Close();
            }
            else
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }
}
