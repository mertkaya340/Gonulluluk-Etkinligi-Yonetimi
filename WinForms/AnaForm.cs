using System;
using System.Windows.Forms;
using GonullulukYonetimi.BLL;

namespace GonullulukYonetimi
{
    public partial class AnaForm : Form
    {
        private readonly EtkinlikServisi etkinlikServisi = new EtkinlikServisi();
        private readonly GorevServisi gorevServisi = new GorevServisi();
        private readonly GonulluServisi gonulluServisi = new GonulluServisi();

        public AnaForm()
        {
            InitializeComponent();
        }

        private void EtkinliklerDugmesiTiklandi(object? sender, EventArgs e)
        {
            using (EtkinlikFormu etkinlikFormu = new EtkinlikFormu(etkinlikServisi))
            {
                etkinlikFormu.ShowDialog(this);
            }
        }

        private void GorevlerDugmesiTiklandi(object? sender, EventArgs e)
        {
            using (GorevFormu gorevFormu = new GorevFormu(etkinlikServisi, gorevServisi))
            {
                gorevFormu.ShowDialog(this);
            }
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
