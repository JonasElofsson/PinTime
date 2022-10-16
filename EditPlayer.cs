using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IFPAupdate;
using Pinball;

namespace PinTime
{
    public partial class EditPlayer : Form
    {
        public EditPlayer()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void bGetData_Click(object sender, EventArgs e)
        {
            Player P = new Player();
            if(int.TryParse(tbIFPA.Text, out P.ifpaID) == true)
            {
                P = IFPArequest.GetIFPArank(P);
                if(P != null)
                {
                    tbName.Text = P.Name;
                    tbRank.Text = P.ifpaRanking.ToString();
                }
            }
        }
    }
}
