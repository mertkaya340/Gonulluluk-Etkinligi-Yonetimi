using System;
using System.Windows.Forms;

namespace GonullulukYonetimi
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void CikisDugmesiTiklandi(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
