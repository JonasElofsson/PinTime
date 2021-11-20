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
    public partial class PlayersEdit : Form
    {
        public List<Player> Players;

        public PlayersEdit()
        {
            InitializeComponent();
        }

        public void FillData()
        {
            int i=0;
            lbPlayers.Items.Clear();

            foreach(Player P in Players)
            {
                lbPlayers.Items.Add((P.Active?"[Active] ":"") +P.Tag + ", " + P.Name);
                
                if (P.Active)
                {
                    i++;
                }
            }

            label3.Text = "Number of active players:" + i.ToString();
        }

        private void bAdd_Click(object sender, EventArgs e)
        {
            Player P = new Player();

            P.Name = tbName.Text;
            P.Tag = tbTag.Text;
            P.Points = 0;
            P.ifpaID = 0;
            P.ifpaRanking = 0;
            P.Active = cbActive.Checked;

            Players.Add(P);

            FillData();
        }

        private void lbPlayers_SelectedIndexChanged(object sender, EventArgs e)
        {
            Player P = Players[lbPlayers.SelectedIndex];

            tbName.Text = P.Name;
            tbTag.Text = P.Tag;
            tbIFPA.Text = P.ifpaID.ToString();
            tbIFPARank.Text = P.ifpaRanking.ToString();
            cbActive.Checked = P.Active;
        }

        private void bSavePlayer_Click(object sender, EventArgs e)
        {
            Player P = new Player();
            P.Active = cbActive.Checked;
            P.Name = tbName.Text;
            P.Tag = tbTag.Text;
            P.Points = 0;
            P.ifpaID = Convert.ToInt32(tbIFPA.Text);
            //P.ifpaRanking = Convert.ToInt32(tbIFPARank.Text);

            int S = lbPlayers.SelectedIndex;
            if (S >= 0)
            {
                Players.RemoveAt(S);
                Players.Insert(S, P);

                FillData();

                lbPlayers.SelectedIndex = S;
            }
        }

        private void bOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void bDelete_Click(object sender, EventArgs e)
        {
            if(lbPlayers.SelectedIndex >= 0)
            {
                Players.RemoveAt(lbPlayers.SelectedIndex);
                FillData();
            }
        }

        private void PlayersEdit_Load(object sender, EventArgs e)
        {
            lbPlayers.DrawMode = DrawMode.OwnerDrawFixed;
        }

        private void lbPlayers_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (lbPlayers.Items.Count > 0)
            {
                if (lbPlayers.Items[e.Index].ToString().Substring(0, 1) == "[")
                {
                    e.Graphics.DrawString(lbPlayers.Items[e.Index].ToString(), new Font(lbPlayers.Font.FontFamily, lbPlayers.Font.Size, FontStyle.Bold), Brushes.Black, e.Bounds);
                }
                else
                {
                    e.Graphics.DrawString(lbPlayers.Items[e.Index].ToString(), new Font(lbPlayers.Items[e.Index].ToString(), lbPlayers.Font.Size), Brushes.Black, e.Bounds);
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
