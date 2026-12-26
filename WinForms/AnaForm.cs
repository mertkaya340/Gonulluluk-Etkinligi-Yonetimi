using System;
using System.Windows.Forms;
using GonullulukYonetimi.BLL;

namespace GonullulukYonetimi
{
    public partial class AnaForm : Form
    {
        private readonly GonulluServisi gonulluServisi = new GonulluServisi();

        public AnaForm()
        {
            InitializeComponent();
        }

        private void GonullulerDugmesiTiklandi(object? sender, EventArgs e)
        {
            using GonulluFormu gonulluFormu = new GonulluFormu(gonulluServisi);
            gonulluFormu.ShowDialog(this);
        }

        private void CikisDugmesiTiklandi(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
