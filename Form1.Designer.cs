namespace Pinball
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newGameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadGameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.playersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editPlayersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateIFPAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.machinesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editMachinesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.recalculateReplaysAndFinalsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lbMatches = new System.Windows.Forms.ListBox();
            this.lVS = new System.Windows.Forms.Label();
            this.lGame = new System.Windows.Forms.Label();
            this.lMatchesLeft = new System.Windows.Forms.Label();
            this.lbPlayedMatches = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbPlayerGroupScore = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbFinals = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lbRePlay = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.IFPAdate = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Transparent;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.playersToolStripMenuItem,
            this.machinesToolStripMenuItem,
            this.gameToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1262, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.MenuActivate += new System.EventHandler(this.menuStrip1_MenuActivate);
            this.menuStrip1.MenuDeactivate += new System.EventHandler(this.menuStrip1_MenuDeactivate);
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newGameToolStripMenuItem,
            this.loadGameToolStripMenuItem});
            this.fileToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(44, 24);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // newGameToolStripMenuItem
            // 
            this.newGameToolStripMenuItem.Name = "newGameToolStripMenuItem";
            this.newGameToolStripMenuItem.Size = new System.Drawing.Size(159, 26);
            this.newGameToolStripMenuItem.Text = "New game";
            this.newGameToolStripMenuItem.Click += new System.EventHandler(this.newGameToolStripMenuItem_Click);
            this.newGameToolStripMenuItem.MouseEnter += new System.EventHandler(this.newGameToolStripMenuItem_MouseEnter);
            this.newGameToolStripMenuItem.MouseLeave += new System.EventHandler(this.newGameToolStripMenuItem_MouseLeave);
            // 
            // loadGameToolStripMenuItem
            // 
            this.loadGameToolStripMenuItem.Name = "loadGameToolStripMenuItem";
            this.loadGameToolStripMenuItem.Size = new System.Drawing.Size(159, 26);
            this.loadGameToolStripMenuItem.Text = "Load game";
            this.loadGameToolStripMenuItem.Click += new System.EventHandler(this.loadGameToolStripMenuItem_Click);
            this.loadGameToolStripMenuItem.MouseEnter += new System.EventHandler(this.loadGameToolStripMenuItem_MouseEnter);
            this.loadGameToolStripMenuItem.MouseLeave += new System.EventHandler(this.loadGameToolStripMenuItem_MouseLeave);
            // 
            // playersToolStripMenuItem
            // 
            this.playersToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editPlayersToolStripMenuItem,
            this.updateIFPAToolStripMenuItem});
            this.playersToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.playersToolStripMenuItem.Name = "playersToolStripMenuItem";
            this.playersToolStripMenuItem.Size = new System.Drawing.Size(67, 24);
            this.playersToolStripMenuItem.Text = "Players";
            // 
            // editPlayersToolStripMenuItem
            // 
            this.editPlayersToolStripMenuItem.Name = "editPlayersToolStripMenuItem";
            this.editPlayersToolStripMenuItem.Size = new System.Drawing.Size(161, 26);
            this.editPlayersToolStripMenuItem.Text = "Edit players";
            this.editPlayersToolStripMenuItem.Click += new System.EventHandler(this.editPlayersToolStripMenuItem_Click);
            this.editPlayersToolStripMenuItem.MouseEnter += new System.EventHandler(this.editPlayersToolStripMenuItem_MouseEnter);
            this.editPlayersToolStripMenuItem.MouseLeave += new System.EventHandler(this.editPlayersToolStripMenuItem_MouseLeave);
            // 
            // updateIFPAToolStripMenuItem
            // 
            this.updateIFPAToolStripMenuItem.Name = "updateIFPAToolStripMenuItem";
            this.updateIFPAToolStripMenuItem.Size = new System.Drawing.Size(161, 26);
            this.updateIFPAToolStripMenuItem.Text = "UpdateIFPA";
            this.updateIFPAToolStripMenuItem.Click += new System.EventHandler(this.updateIFPAToolStripMenuItem_Click);
            // 
            // machinesToolStripMenuItem
            // 
            this.machinesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editMachinesToolStripMenuItem});
            this.machinesToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.machinesToolStripMenuItem.Name = "machinesToolStripMenuItem";
            this.machinesToolStripMenuItem.Size = new System.Drawing.Size(83, 24);
            this.machinesToolStripMenuItem.Text = "Machines";
            // 
            // editMachinesToolStripMenuItem
            // 
            this.editMachinesToolStripMenuItem.Name = "editMachinesToolStripMenuItem";
            this.editMachinesToolStripMenuItem.Size = new System.Drawing.Size(176, 26);
            this.editMachinesToolStripMenuItem.Text = "Edit machines";
            this.editMachinesToolStripMenuItem.Click += new System.EventHandler(this.editMachinesToolStripMenuItem_Click);
            this.editMachinesToolStripMenuItem.MouseEnter += new System.EventHandler(this.editMachinesToolStripMenuItem_MouseEnter);
            this.editMachinesToolStripMenuItem.MouseLeave += new System.EventHandler(this.editMachinesToolStripMenuItem_MouseLeave);
            // 
            // gameToolStripMenuItem
            // 
            this.gameToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.recalculateReplaysAndFinalsToolStripMenuItem});
            this.gameToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.gameToolStripMenuItem.Name = "gameToolStripMenuItem";
            this.gameToolStripMenuItem.Size = new System.Drawing.Size(60, 24);
            this.gameToolStripMenuItem.Text = "Game";
            // 
            // recalculateReplaysAndFinalsToolStripMenuItem
            // 
            this.recalculateReplaysAndFinalsToolStripMenuItem.Name = "recalculateReplaysAndFinalsToolStripMenuItem";
            this.recalculateReplaysAndFinalsToolStripMenuItem.Size = new System.Drawing.Size(285, 26);
            this.recalculateReplaysAndFinalsToolStripMenuItem.Text = "Re-calculate replays and finals";
            this.recalculateReplaysAndFinalsToolStripMenuItem.Click += new System.EventHandler(this.recalculateReplaysAndFinalsToolStripMenuItem_Click);
            this.recalculateReplaysAndFinalsToolStripMenuItem.MouseEnter += new System.EventHandler(this.recalculateReplaysAndFinalsToolStripMenuItem_MouseEnter);
            this.recalculateReplaysAndFinalsToolStripMenuItem.MouseLeave += new System.EventHandler(this.recalculateReplaysAndFinalsToolStripMenuItem_MouseLeave);
            // 
            // lbMatches
            // 
            this.lbMatches.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lbMatches.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMatches.FormattingEnabled = true;
            this.lbMatches.ItemHeight = 20;
            this.lbMatches.Location = new System.Drawing.Point(20, 103);
            this.lbMatches.Margin = new System.Windows.Forms.Padding(4);
            this.lbMatches.Name = "lbMatches";
            this.lbMatches.Size = new System.Drawing.Size(285, 564);
            this.lbMatches.TabIndex = 1;
            this.lbMatches.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lbMatches_MouseClick);
            this.lbMatches.SelectedIndexChanged += new System.EventHandler(this.lbMatches_SelectedIndexChanged);
            this.lbMatches.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbMatches_MouseDoubleClick);
            this.lbMatches.MouseHover += new System.EventHandler(this.lbMatches_MouseHover);
            this.lbMatches.MouseMove += new System.Windows.Forms.MouseEventHandler(this.lbMatches_MouseMove);
            // 
            // lVS
            // 
            this.lVS.AutoSize = true;
            this.lVS.BackColor = System.Drawing.Color.Transparent;
            this.lVS.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lVS.ForeColor = System.Drawing.SystemColors.Control;
            this.lVS.Location = new System.Drawing.Point(17, 28);
            this.lVS.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lVS.Name = "lVS";
            this.lVS.Size = new System.Drawing.Size(0, 25);
            this.lVS.TabIndex = 2;
            // 
            // lGame
            // 
            this.lGame.AutoSize = true;
            this.lGame.BackColor = System.Drawing.Color.Transparent;
            this.lGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lGame.ForeColor = System.Drawing.SystemColors.Control;
            this.lGame.Location = new System.Drawing.Point(17, 58);
            this.lGame.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lGame.Name = "lGame";
            this.lGame.Size = new System.Drawing.Size(0, 25);
            this.lGame.TabIndex = 3;
            // 
            // lMatchesLeft
            // 
            this.lMatchesLeft.AutoSize = true;
            this.lMatchesLeft.BackColor = System.Drawing.Color.Transparent;
            this.lMatchesLeft.ForeColor = System.Drawing.SystemColors.Control;
            this.lMatchesLeft.Location = new System.Drawing.Point(976, 36);
            this.lMatchesLeft.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lMatchesLeft.Name = "lMatchesLeft";
            this.lMatchesLeft.Size = new System.Drawing.Size(0, 17);
            this.lMatchesLeft.TabIndex = 5;
            // 
            // lbPlayedMatches
            // 
            this.lbPlayedMatches.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lbPlayedMatches.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayedMatches.FormattingEnabled = true;
            this.lbPlayedMatches.ItemHeight = 20;
            this.lbPlayedMatches.Location = new System.Drawing.Point(313, 104);
            this.lbPlayedMatches.Margin = new System.Windows.Forms.Padding(4);
            this.lbPlayedMatches.Name = "lbPlayedMatches";
            this.lbPlayedMatches.Size = new System.Drawing.Size(261, 564);
            this.lbPlayedMatches.TabIndex = 6;
            this.lbPlayedMatches.SelectedIndexChanged += new System.EventHandler(this.lbPlayedMatches_SelectedIndexChanged);
            this.lbPlayedMatches.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbPlayedMatches_MouseDoubleClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(313, 85);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 17);
            this.label1.TabIndex = 7;
            this.label1.Text = "Played matches:";
            // 
            // lbPlayerGroupScore
            // 
            this.lbPlayerGroupScore.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lbPlayerGroupScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayerGroupScore.FormattingEnabled = true;
            this.lbPlayerGroupScore.ItemHeight = 20;
            this.lbPlayerGroupScore.Location = new System.Drawing.Point(783, 103);
            this.lbPlayerGroupScore.Margin = new System.Windows.Forms.Padding(4);
            this.lbPlayerGroupScore.Name = "lbPlayerGroupScore";
            this.lbPlayerGroupScore.Size = new System.Drawing.Size(315, 564);
            this.lbPlayerGroupScore.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(779, 84);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 17);
            this.label2.TabIndex = 9;
            this.label2.Text = "Player group score:";
            // 
            // lbFinals
            // 
            this.lbFinals.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lbFinals.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFinals.FormattingEnabled = true;
            this.lbFinals.ItemHeight = 20;
            this.lbFinals.Location = new System.Drawing.Point(1106, 104);
            this.lbFinals.Margin = new System.Windows.Forms.Padding(4);
            this.lbFinals.Name = "lbFinals";
            this.lbFinals.Size = new System.Drawing.Size(144, 564);
            this.lbFinals.TabIndex = 10;
            this.lbFinals.SelectedIndexChanged += new System.EventHandler(this.lbFinals_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(1108, 85);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 17);
            this.label3.TabIndex = 11;
            this.label3.Text = "Finals:";
            // 
            // lbRePlay
            // 
            this.lbRePlay.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lbRePlay.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRePlay.FormattingEnabled = true;
            this.lbRePlay.ItemHeight = 16;
            this.lbRePlay.Location = new System.Drawing.Point(582, 104);
            this.lbRePlay.Margin = new System.Windows.Forms.Padding(4);
            this.lbRePlay.Name = "lbRePlay";
            this.lbRePlay.Size = new System.Drawing.Size(193, 548);
            this.lbRePlay.TabIndex = 12;
            this.lbRePlay.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbRePlay_MouseDoubleClick);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.ForeColor = System.Drawing.SystemColors.Control;
            this.label4.Location = new System.Drawing.Point(575, 84);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 17);
            this.label4.TabIndex = 13;
            this.label4.Text = "Re-Play:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(1203, 653);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 17);
            this.label5.TabIndex = 14;
            this.label5.Text = "Ver 0.9";
            // 
            // IFPAdate
            // 
            this.IFPAdate.AutoSize = true;
            this.IFPAdate.BackColor = System.Drawing.Color.Transparent;
            this.IFPAdate.ForeColor = System.Drawing.SystemColors.Control;
            this.IFPAdate.Location = new System.Drawing.Point(1014, 11);
            this.IFPAdate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.IFPAdate.Name = "IFPAdate";
            this.IFPAdate.Size = new System.Drawing.Size(63, 17);
            this.IFPAdate.TabIndex = 15;
            this.IFPAdate.Text = "No sync.";
            this.IFPAdate.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.IFPAdate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbRePlay);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lMatchesLeft);
            this.Controls.Add(this.lGame);
            this.Controls.Add(this.lVS);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lbFinals);
            this.Controls.Add(this.lbPlayerGroupScore);
            this.Controls.Add(this.lbPlayedMatches);
            this.Controls.Add(this.lbMatches);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "PinballTime";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newGameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadGameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem playersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editPlayersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem machinesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editMachinesToolStripMenuItem;
        private System.Windows.Forms.ListBox lbMatches;
        private System.Windows.Forms.Label lVS;
        private System.Windows.Forms.Label lGame;
        private System.Windows.Forms.Label lMatchesLeft;
        private System.Windows.Forms.ListBox lbPlayedMatches;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lbPlayerGroupScore;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox lbFinals;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox lbRePlay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ToolStripMenuItem gameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem recalculateReplaysAndFinalsToolStripMenuItem;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ToolStripMenuItem updateIFPAToolStripMenuItem;
        private System.Windows.Forms.Label IFPAdate;
    }
}

