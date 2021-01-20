using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PinTime
{
    public partial class WhoWon : Form
    {
        public WhoWon()
        {
            InitializeComponent();
        }

        public int PlayerWon;

        private void bCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void bP1Won_Click(object sender, EventArgs e)
        {
            PlayerWon = 1;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void bP2Won_Click(object sender, EventArgs e)
        {
            PlayerWon = 2;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
