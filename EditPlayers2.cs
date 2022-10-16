using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pinball;
using IFPAupdate;

namespace PinTime
{
    public partial class EditPlayers2 : Form
    {
        public List<Player> Players;

        List<CheckBox> CBoxes = new List<CheckBox>();
        List<Label> lName = new List<Label>();
        List<Label> lTag = new List<Label>();
        List<Label> lRank = new List<Label>();

        public EditPlayers2()
        {
            InitializeComponent();

            for (int i = 0; i < 15; i++)
            {
                CheckBox CB = new CheckBox();
                CB.Visible = true;
                CB.Checked = false;
                CB.Parent = gbPlayers;
                CB.Top = 35 + (i * 23);
                CB.Left = 15;
                CB.Click += CheckboxChanged;
                CBoxes.Add(CB);

                Label L = new Label();
                L.Visible = true;
                L.Text = "TAG";
                L.Parent = gbPlayers;
                L.Top = 38 + (i * 23);
                L.Left = 50;
                L.BringToFront();
                L.DoubleClick += NameOrTagDoubleClicked;
                L.MouseClick += Player_RightClicked;
                lTag.Add(L);

                L = new Label();
                L.Visible = true;
                L.Text = "Name";
                L.Parent = gbPlayers;
                L.Top = 38 + (i * 23);
                L.Left = 95;
                L.BringToFront();
                L.DoubleClick += NameOrTagDoubleClicked;
                L.MouseClick += Player_RightClicked;

                lName.Add(L);


                L = new Label();
                L.Visible = true;
                L.Text = "Rank";
                L.Parent = gbPlayers;
                L.Top = 38 + (i * 23);
                L.Left = 250;
                L.BringToFront();
                L.DoubleClick += NameOrTagDoubleClicked;
                L.MouseClick += Player_RightClicked;

                lRank.Add(L);

            }
        }

        public void FillData()
        {

        }

        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {
            if (Players.Count() <= 15)
            {
                SB.Visible = false;
                SB.Value = 0;
            }
            else
            {
                SB.Visible = true;
                SB.Minimum = 0;
                SB.Maximum = Players.Count() - 15 + 9;
            }

            int NoOfRows = 15;
            if (Players.Count() < 15) NoOfRows = Players.Count();


            for (int i = 0; i < NoOfRows; i++)
            {
                CBoxes[i].Visible = true;
                CBoxes[i].Checked = Players[i + SB.Value].Active;
                CBoxes[i].Tag = i + SB.Value;

                lTag[i].Visible = true;
                lTag[i].Text = Players[i + SB.Value].Tag.ToUpper();
                lTag[i].Tag = i + SB.Value;

                lName[i].Visible = true;
                lName[i].Text = Players[i + SB.Value].Name;
                lName[i].Tag = i + SB.Value;

                lRank[i].Visible = true;
                lRank[i].Text = Players[i + SB.Value].ifpaRanking.ToString();
                lRank[i].Tag = i + SB.Value;

            }

            for (int i = NoOfRows; i < 15; i++)
            {
                CBoxes[i].Visible = false;
                lTag[i].Visible = false;
                lName[i].Visible = false;
                lRank[i].Visible = false;
            }

        }

        private void NameOrTagDoubleClicked(object sender, EventArgs e)
        {
            EditPlayer EP = new EditPlayer();
            int P = (int)((Label)sender).Tag;

            EP.tbName.Text = Players[P].Name;
            EP.tbTag.Text = Players[P].Tag;
            EP.tbIFPA.Text = Players[P].ifpaID.ToString();
            EP.tbRank.Text = Players[P].ifpaRanking.ToString();

            EP.ShowDialog();

            if (EP.DialogResult == DialogResult.OK)
            {
                Players[P].Name = EP.tbName.Text;
                Players[P].Tag = EP.tbTag.Text.ToUpper();

                int data;
                int.TryParse(EP.tbIFPA.Text, out data);
                Players[P].ifpaID = data;
                int Rank = 0;
                int.TryParse(EP.tbRank.Text, out Rank);
                Players[P].ifpaRanking = Rank;

                gbPlayers.Invalidate();
            }
        }

        private void CheckboxChanged(object sender, EventArgs e)
        {
            int P = (int)((CheckBox)sender).Tag;
            if (((CheckBox)sender).Checked == true)
            {
                Players[P].Active = true;
            }
            else
            {
                Players[P].Active = false;
            }
        }

        private void Player_RightClicked(object sender, EventArgs e)
        {
            int P = (int)((Label)sender).Tag;

            if (((MouseEventArgs)e).Button == MouseButtons.Right)
            {
                if (MessageBox.Show("Ok to remove " + Players[P].Name + " (" + Players[P].Tag + ")?", "Woooo...!", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Players.RemoveAt(P);
                    if (SB.Value > 0) SB.Value--;
                }
            }

            gbPlayers.Invalidate();
        }

        private void SB_ValueChanged(object sender, EventArgs e)
        {
            gbPlayers.Invalidate();
        }

        private void bOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            for (int i = 0; i < Players.Count; i++)
            {
                Players[i].Tag = Players[i].Tag.ToUpper();
            }
            this.Close();
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void bAdd_Click(object sender, EventArgs e)
        {
            EditPlayer EP = new EditPlayer();

            EP.ShowDialog();

            if (EP.DialogResult == DialogResult.OK)
            {
                Player P = new Player();

                P.Name = EP.tbName.Text;
                P.Tag = EP.tbTag.Text.ToUpper();

                int data;
                int.TryParse(EP.tbIFPA.Text, out data);
                P.ifpaID = data;
                int Rank;
                int.TryParse(EP.tbRank.Text, out Rank);
                P.ifpaRanking = (int?)Rank;

                Players.Add(P);

                gbPlayers.Invalidate();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int pindex = 0;
            int? pRank = null;

            int updatedPlayers = 0;
            int noIFPAidPlayers = 0;
            int numPlayers = Players.Count;

            foreach (Player P in Players)
            {
                if (P.Active == true)
                {
                    if (P.ifpaID > 0)
                    {
                        pRank = IFPArequest.GetIFPArank(P).ifpaRanking;
                        if (pRank != null) //GetRank returns null if error. A bir crude but hey ;-)
                        {
                            Players[pindex].ifpaRanking = pRank;
                            updatedPlayers++;
                        }


                    }
                    else if (P.ifpaID == 0)
                    {
                        Players[pindex].ifpaRanking = 50000;
                        noIFPAidPlayers++;
                    }
                }

                pindex++;

            }
            pindex = 0;
            MessageBox.Show(updatedPlayers + " players updated. " + noIFPAidPlayers + " was not updated.", "Toodeloo" );
            gbPlayers.Invalidate();
        }

        private void bDeactivate_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you really sure? This can destroy a running game!", "Reality check", MessageBoxButtons.YesNo);

            if (dialogResult == DialogResult.Yes)
            {
                foreach (Player P in Players)
                {
                    P.Active = false;
                }
                gbPlayers.Invalidate();
            }
        }
    }
}
