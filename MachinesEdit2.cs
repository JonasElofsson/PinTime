using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PinTime;
using Pinball;

namespace PinTime
{
    public partial class MachinesEdit2 : Form
    {
        public List<Machine> Machines;

        List<CheckBox> CBInUse = new List<CheckBox>();
        List<CheckBox> CBBroken = new List<CheckBox>();
        List<Label> lName = new List<Label>();
        List<Label> lShort = new List<Label>();

        public MachinesEdit2()
        {
            InitializeComponent();

            for (int i = 0; i < 15; i++)
            {
                CheckBox CB = new CheckBox();
                CB.Visible = true;
                CB.Checked = false;
                CB.Parent = gbMachines;
                CB.Top = 35 + (i * 23);
                CB.Left = 20;
                CB.Click += InUseCheckboxChanged;
                CBInUse.Add(CB);

                CB = new CheckBox();
                CB.Visible = true;
                CB.Checked = false;
                CB.Parent = gbMachines;
                CB.Top = 35 + (i * 23);
                CB.Left = 68;
                CB.Click += BrokenCheckboxChanged;
                CB.BringToFront();
                CBBroken.Add(CB);

                Label L = new Label();
                L.Visible = true;
                L.Text = "Short";
                L.Parent = gbMachines;
                L.Top = 38 + (i * 23);
                L.Left = 110;
                L.BringToFront();
                L.DoubleClick += NameOrShortDoubleClicked;
                L.MouseClick += Machine_RightClicked;
                lShort.Add(L);

                L = new Label();
                L.Visible = true;
                L.Text = "Name";
                L.Parent = gbMachines;
                L.Top = 38 + (i * 23);
                L.Left = 220;
                L.BringToFront();
                L.DoubleClick += NameOrShortDoubleClicked;
                L.MouseClick += Machine_RightClicked;
                L.Width = 400;
                lName.Add(L);

            }

            SB.BringToFront();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            this.Close();
        }

        public void FillData()
        {

        }

        private void NameOrShortDoubleClicked(object sender, EventArgs e)
        {
            EditMachine EM = new EditMachine();
            int M = (int)((Label)sender).Tag;

            EM.tbLong.Text = Machines[M].LongName;
            EM.tbShort.Text = Machines[M].ShortName;
            
            EM.ShowDialog();

            if (EM.DialogResult == DialogResult.OK)
            {
                Machines[M].LongName = EM.tbLong.Text;
                Machines[M].ShortName = EM.tbShort.Text;
                
                gbMachines.Invalidate();
            }
        }

        private void InUseCheckboxChanged(object sender, EventArgs e)
        {
            int M = (int)((CheckBox)sender).Tag;
            if (((CheckBox)sender).Checked == true)
            {
                Machines[M].Busy = true;
            }
            else
            {
                Machines[M].Busy = false;
            }
        }

        private void BrokenCheckboxChanged(object sender, EventArgs e)
        {
            int M = (int)((CheckBox)sender).Tag;
            if (((CheckBox)sender).Checked == true)
            {
                Machines[M].OutOfOrder = true;
            }
            else
            {
                Machines[M].OutOfOrder = false;
            }
        }


        private void Machine_RightClicked(object sender, EventArgs e)
        {
            int M = (int)((Label)sender).Tag;

            if (((MouseEventArgs)e).Button == MouseButtons.Right)
            {
                if (MessageBox.Show("Ok to remove " + Machines[M].LongName + " (" + Machines[M].ShortName + ")?", "Woooo...!", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Machines.RemoveAt(M);
                    if (SB.Value > 0) SB.Value--;
                }
            }

            gbMachines.Invalidate();
        }

        private void SB_ValueChanged(object sender, EventArgs e)
        {
            gbMachines.Invalidate();
        }

        private void bOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void bAdd_Click(object sender, EventArgs e)
        {
           
        }

        private void gbMachines_Paint(object sender, PaintEventArgs e)
        {
            if (Machines.Count() <= 15)
            {
                SB.Visible = false;
                SB.Value = 0;
            }
            else
            {
                SB.Visible = true;
                SB.Minimum = 0;
                SB.Maximum = Machines.Count() - 15 + 9;
            }

            int NoOfRows = 15;
            if (Machines.Count() < 15) NoOfRows = Machines.Count();


            for (int i = 0; i < NoOfRows; i++)
            {
                CBInUse[i].Visible = true;
                CBInUse[i].Checked = Machines[i + SB.Value].Busy;
                CBInUse[i].Tag = i + SB.Value;

                CBBroken[i].Visible = true;
                CBBroken[i].Checked = Machines[i + SB.Value].OutOfOrder;
                CBBroken[i].Tag = i + SB.Value;
                
                lShort[i].Visible = true;
                lShort[i].Text = Machines[i + SB.Value].ShortName;
                lShort[i].Tag = i + SB.Value;
                
                lName[i].Visible = true;
                lName[i].Text = Machines[i + SB.Value].LongName;
                lName[i].Tag = i + SB.Value;

            }

            for (int i = NoOfRows; i < 15; i++)
            {
                CBInUse[i].Visible = false;
                CBBroken[i].Visible = false;
                lShort[i].Visible = false;
                lName[i].Visible = false;
            }

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void SB_ValueChanged_1(object sender, EventArgs e)
        {
            gbMachines.Invalidate();
        }

        private void bCancel_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void bAdd_Click_1(object sender, EventArgs e)
        {
            EditMachine EM = new EditMachine();

            EM.ShowDialog();

            if (EM.DialogResult == DialogResult.OK)
            {
                Machine M = new Machine();

                M.LongName = EM.tbLong.Text;
                M.ShortName = EM.tbShort.Text;

                Machines.Add(M);

                gbMachines.Invalidate();
            }
        }
    }

}
