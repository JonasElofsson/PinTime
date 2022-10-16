using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using PinTime;
using IFPAupdate;
using System.Timers;
using System.Drawing;
using System.IO;
using Pinball;

namespace Pinball
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //menuStrip1.Renderer = new BlueRenderer();

            GD = new GameData();
            GD.LoadMachines();
            GD.LoadPlayers();
            
        }

        public List<Match> MatchListKeeper;
        public List<Match> PlayedMatchListKeeper;

        public GameData GD;

        private void loadGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GD = new GameData();
            GD = GD.LoadCurrentGame();
            UpdateGame();
        }

        private void editPlayersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GD == null)
            {
                GD = new GameData();
                GD.StartNewGame();
            }

            EditPlayers2 PE = new EditPlayers2();

            PE.Players = GD.Players;

            PE.FillData();

            PE.ShowDialog();

            if(PE.DialogResult == DialogResult.OK)
            {
                GD.Players = PE.Players;
                GD.SavePlayers();
                GD.SaveCurrentGame();
            }
        }

        private void editMachinesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GD == null)
            {
                GD = new GameData();
                GD.StartNewGame();
            }

            MachinesEdit2 ME = new MachinesEdit2();

            ME.Machines = GD.Machines;

            ME.FillData();

            ME.ShowDialog();

            if (ME.DialogResult == DialogResult.OK)
            {
                GD.Machines = ME.Machines;
                GD.SaveMachines();
                GD.SaveCurrentGame();
                GD.CheckBrokenMachines();
                GD.SaveCurrentGame();
                GD.TraverseGame();
                UpdateGame();
            }
        }

        private void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GD == null) GD = new GameData();

            GD.StartNewGame();
            UpdateGame();
            GD.SaveCurrentGame();
        }

        public void GenerateImage(int X, int Y, string FileName)
        {
            try
            {

                int CurrentY = Y / 20;
                int FontSize = X / 35;
                int FontSize2 = Y / 45;
                if (FontSize2 < FontSize) FontSize = FontSize2;
                int YStep = FontSize;

                Bitmap BM = new Bitmap(X, Y);
                Graphics G = Graphics.FromImage(BM);

                Brush B = new SolidBrush(System.Drawing.Color.Black);
                Font F = new Font("Arial", FontSize, FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
                Font BF = new Font("Arial", FontSize * 3, FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);

                string CompName = GD.GameFile;
                CompName = Path.GetFileNameWithoutExtension(CompName);

                SizeF CompName_size = G.MeasureString(CompName, BF);
                int CN_size = (int)CompName_size.Width;

                G.DrawString(CompName, BF, B, (X / 2) - (CN_size / 2), CurrentY);
                CurrentY += (int)(CompName_size.Height);

                G.DrawString("Current standings with " + MatchesLeft() + " matches left:", F, B, X / 25, CurrentY);
                CurrentY += YStep;

                int FinalsY = CurrentY;

                int PlayerX = X * 5 / 100;
                G.DrawString("Player", F, B, PlayerX - YStep, CurrentY);

                int PointsX = X * 15 / 100;
                G.DrawString("Points", F, B, PointsX - YStep, CurrentY);

                int DWX = X * 25 / 100;
                G.DrawString("D.Wins", F, B, DWX - YStep, CurrentY);

                int IPX = X * 35 / 100;
                G.DrawString("I.Points", F, B, IPX - YStep, CurrentY);

                int PlayedX = X * 45 / 100;
                G.DrawString("Played", F, B, PlayedX - YStep, CurrentY);

                int LeftX = X * 55 / 100;
                G.DrawString("Left", F, B, LeftX - YStep, CurrentY);

                CurrentY += YStep;

                int DividorX = X * 60 / 100;
                G.DrawLine(new Pen(B), DividorX, CurrentY, DividorX, Y * 90 / 100);

                for (int g = 0; g < GD.Groups; g++)
                {
                    G.DrawString("Group " + (g + 1).ToString(), F, B, X / 25, CurrentY);
                    CurrentY += YStep;
                    List<Player> LP = GD.GetPlayerTopList(GD.GroupPlayers[g].List);

                    foreach (Player P in LP)
                    {
                        G.DrawString(P.Tag, F, B, PlayerX, CurrentY);
                        G.DrawString(P.Points.ToString(), F, B, PointsX, CurrentY);
                        G.DrawString(P.DoubleWins.ToString(), F, B, DWX, CurrentY);
                        G.DrawString(P.IndividualPoints.ToString(), F, B, IPX, CurrentY);
                        G.DrawString(P.MatchesPlayed.ToString(), F, B, PlayedX, CurrentY);
                        G.DrawString(P.MatchesLeft.ToString(), F, B, LeftX, CurrentY);
                        CurrentY += YStep;
                    }
                }

                int FinalsX = X * 65 / 100;
                G.DrawString("Finals:", F, B, FinalsX - YStep, FinalsY);
                FinalsY += YStep;
                char c = 'A';

                foreach (GroupList GL in GD.FinalsPlayers)
                {
                    G.DrawString(c + ":", F, B, FinalsX - YStep, FinalsY);
                    FinalsY += YStep;

                    foreach (Player P in GL.List)
                    {
                        G.DrawString(P.Tag + " (" + P.Points.ToString() + ")", F, B, FinalsX, FinalsY);
                        FinalsY += YStep;
                    }
                    c++;
                }

                G.Flush();

                BM.Save(FileName, System.Drawing.Imaging.ImageFormat.Png);
            }
            catch
            { }
        }

        public void UpdateGame()
        {
            if (GD == null) return;

            GD.TraverseGame();

            GD.SaveCurrentGame();
            //Add all match lines

            GenerateImage(1920, 1080, "c:\\MiniWeb\\htdocs\\1920x1080.PNG");
            GenerateImage(1080, 1920, "c:\\MiniWeb\\htdocs\\1080x1920.PNG");

            lbMatches.Items.Clear();
            lbPlayedMatches.Items.Clear();
            lbRePlay.Items.Clear();
            MatchListKeeper = new List<Match>();
            PlayedMatchListKeeper = new List<Match>();

            if (GD.GroupMatches == null) GD.GroupMatches = new List<Match>();

            foreach(Match M in GD.GroupMatches)
            {
                if(M.PMachine != null && M.Winner == null)
                {
                    lbMatches.Items.Add(M.P1.Tag + " vs " + M.P2.Tag + ", " + M.PMachine.ShortName);
                    
                    MatchListKeeper.Add(M);
                }

                if(M.Winner != null)
                {
                    lbPlayedMatches.Items.Add(M.P1.Tag + " vs " + M.P2.Tag + ", " + M.PMachine.ShortName + " W:" + M.Winner.Tag);
                    PlayedMatchListKeeper.Add(M);
                }
            }

            lMatchesLeft.Text = MatchesLeft().ToString() + " matches left.";

            lbPlayerGroupScore.Items.Clear();
            
            for(int g = 0; g < GD.Groups; g++)
            {
                lbPlayerGroupScore.Items.Add("Group " + (g + 1).ToString() + ":");

                List<Player> LP = GD.GetPlayerTopList(GD.GroupPlayers[g].List);

                foreach (Player P in LP)
                {
                    lbPlayerGroupScore.Items.Add(" " + P.Tag + " " + P.Points.ToString() + " DW:" + P.DoubleWins + " IP:" + P.IndividualPoints + " Played:" + P.MatchesPlayed + " Left:" + P.MatchesLeft);
                }
            }
            //PJ: här byggs lbFinals
            lbFinals.Items.Clear();
            char c = 'A';
            //PJ
            if (GD.FinalsPlayers == null) GD.FinalsPlayers = new List<GroupList>();

            foreach (GroupList GL in GD.FinalsPlayers)
            {
                lbFinals.Items.Add(c + ":");
                foreach(Player P in GL.List)
                {
                    lbFinals.Items.Add(" " + P.Tag + " " + P.Points + " (" + P.DoubleWins + ") [" + P.IndividualPoints + "]");
                }
                c++;
            }

            lbRePlay.Items.Clear();

            if (GD.RePlayMatches != null)
            {
                foreach (RePlayMatch RPM in GD.RePlayMatches)
                {
                    string s = RPM.P1.Tag;
                    if (RPM.P2 != null) s += ", " + RPM.P2.Tag;
                    if (RPM.P3 != null) s += ", " + RPM.P3.Tag;
                    if (RPM.P4 != null) s += ", " + RPM.P4.Tag;

                    s += " " + RPM.PMachine.ShortName;

                    lbRePlay.Items.Add(s);
                }
            }
        }

        private void lbMatches_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbMatches.SelectedIndex >= 0)
            {
                Match M = MatchListKeeper[lbMatches.SelectedIndex];
                lVS.Text = M.P1.Tag + " (" + M.P1.Name + ") vs " + M.P2.Tag + " (" + M.P2.Name + ")";
                lGame.Text = M.PMachine.ShortName + " (" + M.PMachine.LongName + ")";

                /*ToolTip TT = new ToolTip();
                TT.SetToolTip(lbMatches, M.P1.Tag + " (" + M.P1.Name + ") vs " + M.P2.Tag + " (" + M.P2.Name + ") on " + M.PMachine.ShortName + "(" + M.PMachine.LongName + ")");*/
            }
        }

        private void lbMatches_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            WhoWon WW = new WhoWon();

            if (lbMatches.SelectedIndex < 0) return;

            Match M = MatchListKeeper[lbMatches.SelectedIndex];
            WW.lVS.Text = M.P1.Tag + " (" + M.P1.Name + ") vs " + M.P2.Tag + " (" + M.P2.Name + ")";
            WW.lGame.Text = M.PMachine.ShortName + " (" + M.PMachine.LongName + ")";
            WW.bP1Won.Text = M.P1.Tag + " won!";
            WW.bP2Won.Text = M.P2.Tag + " won!";

            WW.ShowDialog();

            if(WW.DialogResult == DialogResult.OK)
            {
                if(WW.PlayerWon == 1)
                {
                    M.Winner = M.P1;
                }
                else
                {
                    M.Winner = M.P2;
                }

                M.P1.isPlaying = false;
                M.P2.isPlaying = false;
                M.PMachine.Busy = false;
            }
            
            UpdateGame();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GD.GroupPlayDone = false;
            UpdateGame();
        }

        public int MatchesLeft()
        {
            int i = 0;

            if (GD.GroupMatches == null) return 0;

            foreach(Match M in GD.GroupMatches)
            {
                if (M.Winner == null) i++;
            }

            return i;
        }

        private void lbPlayedMatches_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            WhoWon WW = new WhoWon();

            if (lbPlayedMatches.SelectedIndex < 0) return;

            Match M = PlayedMatchListKeeper[lbPlayedMatches.SelectedIndex];
            WW.lVS.Text = M.P1.Tag + " (" + M.P1.Name + ") vs " + M.P2.Tag + " (" + M.P2.Name + ")";
            WW.lGame.Text = M.PMachine.ShortName + " (" + M.PMachine.LongName + ")";
            WW.bP1Won.Text = M.P1.Tag + " won!";
            WW.bP2Won.Text = M.P2.Tag + " won!";

            WW.ShowDialog();

            if (WW.DialogResult == DialogResult.OK)
            {
                if (WW.PlayerWon == 1)
                {
                    M.Winner = M.P1;
                }
                else
                {
                    M.Winner = M.P2;
                }
            }

            UpdateGame();
        }

        private void lbRePlay_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            RePlay RP = new RePlay();

            if (lbRePlay.SelectedIndex < 0) return;

            RePlayMatch RPM = GD.RePlayMatches[lbRePlay.SelectedIndex];

            RP.lP1.Text = RPM.P1.Tag;
            RP.tbP1.Text = RPM.P1.ReplayScore.ToString();

            if (RPM.P2 != null)
            {
                RP.lP2.Text = RPM.P2.Tag;
                RP.tbP2.Text = RPM.P2.ReplayScore.ToString();
            }
            else
            {
                RP.lP2.Visible = false;
                RP.tbP2.Visible = false;
            }

            if (RPM.P3 != null)
            {
                RP.lP3.Text = RPM.P3.Tag;
                RP.tbP3.Text = RPM.P3.ReplayScore.ToString();
            }
            else
            {
                RP.lP3.Visible = false;
                RP.tbP3.Visible = false;
            }

            if (RPM.P4 != null)
            {
                RP.lP4.Text = RPM.P4.Tag;
                RP.tbP4.Text = RPM.P4.ReplayScore.ToString();
            }
            else
            {
                RP.lP4.Visible = false;
                RP.tbP4.Visible = false;
            }

            RP.ShowDialog();

            if(RP.DialogResult == DialogResult.OK)
            {
                int.TryParse(RP.tbP1.Text, out RPM.P1.ReplayScore);
                if(RPM.P2 != null) int.TryParse(RP.tbP2.Text, out RPM.P2.ReplayScore);
                if(RPM.P3 != null) int.TryParse(RP.tbP3.Text, out RPM.P3.ReplayScore);
                if(RPM.P4 != null) int.TryParse(RP.tbP4.Text, out RPM.P4.ReplayScore);

                UpdateGame();
            }
        }

        private void recalculateReplaysAndFinalsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GD == null) return;

            GD.GroupPlayDone = false;
            UpdateGame();
        }

        private void lbMatches_MouseHover(object sender, EventArgs e)
        {
            //ToolTip TT = new ToolTip();
            //TT.SetToolTip(lbMatches, "Hej!");
        }

        private void lbMatches_MouseMove(object sender, MouseEventArgs e)
        {
            //ToolTip TT = new ToolTip();
            //if(TT.GetToolTip(lbMatches) != "Hej!") TT.SetToolTip(lbMatches, "Hej!");
        }

        private void lbMatches_MouseClick(object sender, MouseEventArgs e)
        {
            //ToolTip TT = new ToolTip();
            //TT.SetToolTip(lbMatches, "Hej!");
        }

        private void lbPlayedMatches_SelectedIndexChanged(object sender, EventArgs e)
        {
           /* if (lbPlayedMatches.SelectedIndex >= 0)
            {
                Match M = PlayedMatchListKeeper[lbPlayedMatches.SelectedIndex];
                
                ToolTip TT = new ToolTip();
                
                TT.SetToolTip(lbPlayedMatches, M.P1.Tag + " (" + M.P1.Name + ") vs " + M.P2.Tag + " (" + M.P2.Name + ") on " + M.PMachine.ShortName + "(" + M.PMachine.LongName + ") Winner:" + M.Winner.Tag);
            }*/
        }

        private void lbFinals_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void menuStrip1_MenuActivate(object sender, EventArgs e)
        {
            menuStrip1.Renderer = new BlueRenderer();
            fileToolStripMenuItem.ForeColor = Color.Black;
            playersToolStripMenuItem.ForeColor = Color.Black;
            machinesToolStripMenuItem.ForeColor = Color.Black;
            gameToolStripMenuItem.ForeColor = Color.Black;
        }

        private void menuStrip1_MenuDeactivate(object sender, EventArgs e)
        {
            menuStrip1.Renderer = new YellowRenderer();
            fileToolStripMenuItem.ForeColor = Color.White;
            machinesToolStripMenuItem.ForeColor = Color.White;
            gameToolStripMenuItem.ForeColor = Color.White;
            playersToolStripMenuItem.ForeColor = Color.White;
        }

        private void newGameToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {
            newGameToolStripMenuItem.ForeColor = Color.Blue;
        }

        private void newGameToolStripMenuItem_MouseLeave(object sender, EventArgs e)
        {
            newGameToolStripMenuItem.ForeColor = Color.Black;
        }

        private void loadGameToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {
            loadGameToolStripMenuItem.ForeColor = Color.Blue;
        }

        private void loadGameToolStripMenuItem_MouseLeave(object sender, EventArgs e)
        {
            loadGameToolStripMenuItem.ForeColor = Color.Black;
        }

        private void editPlayersToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {
            editPlayersToolStripMenuItem.ForeColor = Color.Blue;
        }

        private void editPlayersToolStripMenuItem_MouseLeave(object sender, EventArgs e)
        {
            editPlayersToolStripMenuItem.ForeColor = Color.Black;
        }

        private void editMachinesToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {
            editMachinesToolStripMenuItem.ForeColor = Color.Blue;
        }

        private void editMachinesToolStripMenuItem_MouseLeave(object sender, EventArgs e)
        {
            editMachinesToolStripMenuItem.ForeColor = Color.Black;
        }

        private void recalculateReplaysAndFinalsToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {
            recalculateReplaysAndFinalsToolStripMenuItem.ForeColor = Color.Blue;
        }

        private void recalculateReplaysAndFinalsToolStripMenuItem_MouseLeave(object sender, EventArgs e)
        {
            recalculateReplaysAndFinalsToolStripMenuItem.ForeColor = Color.Black;
        }

        private void updateIFPAToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int pindex = 0;
            int? pRank = null;

            int updatedPlayers = 0;
            int noIFPAidPlayers = 0;
            int numPlayers = GD.Players.Count;

            foreach (Player P in GD.Players)
            {
                if (P.ifpaID > 0)
                {
                    pRank = IFPArequest.GetIFPArank(P).ifpaRanking;
                    if (pRank != null) //GetRank returns null if error. A bir crude but hey ;-)
                    {
                        GD.Players[pindex].ifpaRanking = pRank;
                        updatedPlayers++;
                    }


                }
                else if (P.ifpaID == 0)
                {
                    GD.Players[pindex].ifpaRanking = 50000;
                    noIFPAidPlayers++;
                }
                pindex++;

            }
            pindex = 0;
            GD.SavePlayers();
            MessageBox.Show("IFPA sync: " + updatedPlayers + " / " + numPlayers + " noid: " + noIFPAidPlayers);
            IFPAdate.Text = "IFPAsync: " + DateTime.Now.ToString();
        }
    }

    

    class BlueRenderer : ToolStripProfessionalRenderer
    {
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle rc = new Rectangle(Point.Empty, e.Item.Size);
            Color c = Color.LightGray;
            using (SolidBrush brush = new SolidBrush(c))
                e.Graphics.FillRectangle(brush, rc);
        }
    }

    class YellowRenderer : ToolStripProfessionalRenderer
    {
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle rc = new Rectangle(Point.Empty, e.Item.Size);
            Color c = Color.Transparent;
            using (SolidBrush brush = new SolidBrush(c))
                e.Graphics.FillRectangle(brush, rc);
        }
    }
}
