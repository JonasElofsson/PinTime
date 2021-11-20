using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Pinball
{
    public partial class MachinesEdit : Form
    {
        public List<Machine> Machines;

        public MachinesEdit()
        {
            InitializeComponent();
        }

        public void FillData()
        {
            int NumOutOfOrder = 0;
            int NumBusy = 0;
            int NumTotalMachines = 0;

            lbMachines.Items.Clear();

            foreach (Machine M in Machines)
            {
                if (M.OutOfOrder) lbMachines.Items.Add("[Out] " + M.ShortName + ", " + M.LongName);
                else if (M.Busy) lbMachines.Items.Add("[InUse] " + M.ShortName + ", " + M.LongName);
                else lbMachines.Items.Add(M.ShortName + ", " + M.LongName);
            }

            foreach (Machine M in Machines)
            {
                if (M.OutOfOrder) NumOutOfOrder++;
                if (M.Busy) NumBusy++;

                NumTotalMachines++;
            }

            label3.Text = "Avaliable: " + (NumTotalMachines - NumOutOfOrder - NumBusy) + ((NumOutOfOrder > 0) ? " Out:" + NumOutOfOrder : "") + ((NumBusy > 0) ? " InUse:" + NumBusy : "");
            
        }

        private void bNew_Click(object sender, EventArgs e)
        {
            Machine M = new Machine();

            M.LongName = tbLongName.Text;
            M.ShortName = tbShortName.Text;
            M.OutOfOrder = cbOutOfOrder.Checked;
            M.Busy = cbInUse.Checked;

            Machines.Add(M);
            FillData();
        }

        private void bOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void bSave_Click(object sender, EventArgs e)
        {
            Machine M = new Machine();

            M.Busy = cbInUse.Checked;
            M.OutOfOrder = cbOutOfOrder.Checked;
            M.ShortName = tbShortName.Text;
            M.LongName = tbLongName.Text;
            
            int S = lbMachines.SelectedIndex;
            if (S >= 0)
            {
                Machines[S].Busy = cbInUse.Checked;
                Machines[S].OutOfOrder = cbOutOfOrder.Checked;
                Machines[S].ShortName = tbShortName.Text;
                Machines[S].LongName = tbLongName.Text;


                //Machines.RemoveAt(S);
                //Machines.Insert(S, M);

                FillData();

                lbMachines.SelectedIndex = S;
            }
        }

        private void lbMachines_SelectedIndexChanged(object sender, EventArgs e)
        {
            Machine M = Machines[lbMachines.SelectedIndex];

            tbLongName.Text = M.LongName;
            tbShortName.Text = M.ShortName;
            cbOutOfOrder.Checked = M.OutOfOrder;
            cbInUse.Checked = M.Busy;
        }

        private void lbMachines_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();

            if (lbMachines.Items.Count>0)
            { 
                if (lbMachines.Items[e.Index].ToString().Substring(0, 1)!="[")
                {
                    e.Graphics.DrawString(lbMachines.Items[e.Index].ToString(), new Font(lbMachines.Font.FontFamily, lbMachines.Font.Size, FontStyle.Bold), Brushes.Black, e.Bounds);
                }
                else
                { 
                    e.Graphics.DrawString(lbMachines.Items[e.Index].ToString(), new Font(lbMachines.Items[e.Index].ToString(), lbMachines.Font.Size), Brushes.Black, e.Bounds);
                }
            }
        }

        private void MachinesEdit_Load(object sender, EventArgs e)
        {
            lbMachines.DrawMode = DrawMode.OwnerDrawFixed;
        }
    }
}
