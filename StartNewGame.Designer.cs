namespace PinTime
{
    partial class StartNewGame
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
            this.lNrOfPlayers = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nudGroups = new System.Windows.Forms.NumericUpDown();
            this.bOK = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.rbRandom = new System.Windows.Forms.RadioButton();
            this.rbRank = new System.Windows.Forms.RadioButton();
            this.rbIFPA = new System.Windows.Forms.RadioButton();
            this.nudMP = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudGroups)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMP)).BeginInit();
            this.SuspendLayout();
            // 
            // lNrOfPlayers
            // 
            this.lNrOfPlayers.AutoSize = true;
            this.lNrOfPlayers.Location = new System.Drawing.Point(12, 9);
            this.lNrOfPlayers.Name = "lNrOfPlayers";
            this.lNrOfPlayers.Size = new System.Drawing.Size(35, 13);
            this.lNrOfPlayers.TabIndex = 0;
            this.lNrOfPlayers.Text = "label1";
            this.lNrOfPlayers.Click += new System.EventHandler(this.lNrOfPlayers_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Number of groups:";
            // 
            // nudGroups
            // 
            this.nudGroups.Location = new System.Drawing.Point(114, 40);
            this.nudGroups.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudGroups.Name = "nudGroups";
            this.nudGroups.Size = new System.Drawing.Size(45, 20);
            this.nudGroups.TabIndex = 2;
            this.nudGroups.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // bOK
            // 
            this.bOK.Location = new System.Drawing.Point(214, 108);
            this.bOK.Name = "bOK";
            this.bOK.Size = new System.Drawing.Size(75, 23);
            this.bOK.TabIndex = 3;
            this.bOK.Text = "OK";
            this.bOK.UseVisualStyleBackColor = true;
            this.bOK.Click += new System.EventHandler(this.bOK_Click);
            // 
            // bCancel
            // 
            this.bCancel.Location = new System.Drawing.Point(12, 108);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(75, 23);
            this.bCancel.TabIndex = 4;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            this.bCancel.Click += new System.EventHandler(this.bCancel_Click);
            // 
            // rbRandom
            // 
            this.rbRandom.AutoSize = true;
            this.rbRandom.Location = new System.Drawing.Point(183, 13);
            this.rbRandom.Name = "rbRandom";
            this.rbRandom.Size = new System.Drawing.Size(65, 17);
            this.rbRandom.TabIndex = 5;
            this.rbRandom.Text = "Random";
            this.rbRandom.UseVisualStyleBackColor = true;
            // 
            // rbRank
            // 
            this.rbRank.AutoSize = true;
            this.rbRank.Checked = true;
            this.rbRank.Location = new System.Drawing.Point(183, 35);
            this.rbRank.Name = "rbRank";
            this.rbRank.Size = new System.Drawing.Size(51, 17);
            this.rbRank.TabIndex = 6;
            this.rbRank.TabStop = true;
            this.rbRank.Text = "Rank";
            this.rbRank.UseVisualStyleBackColor = true;
            // 
            // rbIFPA
            // 
            this.rbIFPA.AutoSize = true;
            this.rbIFPA.Location = new System.Drawing.Point(183, 58);
            this.rbIFPA.Name = "rbIFPA";
            this.rbIFPA.Size = new System.Drawing.Size(48, 17);
            this.rbIFPA.TabIndex = 7;
            this.rbIFPA.Text = "IFPA";
            this.rbIFPA.UseVisualStyleBackColor = true;
            // 
            // nudMP
            // 
            this.nudMP.Location = new System.Drawing.Point(114, 71);
            this.nudMP.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMP.Name = "nudMP";
            this.nudMP.Size = new System.Drawing.Size(45, 20);
            this.nudMP.TabIndex = 9;
            this.nudMP.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Matches/pair:";
            // 
            // StartNewGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(301, 143);
            this.Controls.Add(this.nudMP);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rbIFPA);
            this.Controls.Add(this.rbRank);
            this.Controls.Add(this.rbRandom);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bOK);
            this.Controls.Add(this.nudGroups);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lNrOfPlayers);
            this.Name = "StartNewGame";
            this.Text = "Start new game";
            ((System.ComponentModel.ISupportInitialize)(this.nudGroups)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label lNrOfPlayers;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.NumericUpDown nudGroups;
        private System.Windows.Forms.Button bOK;
        private System.Windows.Forms.Button bCancel;
        public System.Windows.Forms.RadioButton rbRank;
        public System.Windows.Forms.RadioButton rbIFPA;
        public System.Windows.Forms.RadioButton rbRandom;
        public System.Windows.Forms.NumericUpDown nudMP;
        private System.Windows.Forms.Label label2;
    }
}