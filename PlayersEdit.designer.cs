namespace Pinball
{
    partial class PlayersEdit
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
            this.lbPlayers = new System.Windows.Forms.ListBox();
            this.bAdd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbName = new System.Windows.Forms.TextBox();
            this.tbTag = new System.Windows.Forms.TextBox();
            this.cbActive = new System.Windows.Forms.CheckBox();
            this.bSavePlayer = new System.Windows.Forms.Button();
            this.bOK = new System.Windows.Forms.Button();
            this.bDelete = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.tbIFPA = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbIFPARank = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lbPlayers
            // 
            this.lbPlayers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayers.FormattingEnabled = true;
            this.lbPlayers.ItemHeight = 18;
            this.lbPlayers.Location = new System.Drawing.Point(16, 15);
            this.lbPlayers.Margin = new System.Windows.Forms.Padding(4);
            this.lbPlayers.Name = "lbPlayers";
            this.lbPlayers.Size = new System.Drawing.Size(321, 346);
            this.lbPlayers.TabIndex = 0;
            this.lbPlayers.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lbPlayers_DrawItem);
            this.lbPlayers.SelectedIndexChanged += new System.EventHandler(this.lbPlayers_SelectedIndexChanged);
            // 
            // bAdd
            // 
            this.bAdd.Location = new System.Drawing.Point(530, 301);
            this.bAdd.Margin = new System.Windows.Forms.Padding(4);
            this.bAdd.Name = "bAdd";
            this.bAdd.Size = new System.Drawing.Size(100, 28);
            this.bAdd.TabIndex = 1;
            this.bAdd.Text = "Add new";
            this.bAdd.UseVisualStyleBackColor = true;
            this.bAdd.Click += new System.EventHandler(this.bAdd_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(341, 45);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(345, 76);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tag:";
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(399, 41);
            this.tbName.Margin = new System.Windows.Forms.Padding(4);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(236, 22);
            this.tbName.TabIndex = 4;
            // 
            // tbTag
            // 
            this.tbTag.Location = new System.Drawing.Point(399, 76);
            this.tbTag.Margin = new System.Windows.Forms.Padding(4);
            this.tbTag.Name = "tbTag";
            this.tbTag.Size = new System.Drawing.Size(65, 22);
            this.tbTag.TabIndex = 5;
            // 
            // cbActive
            // 
            this.cbActive.AutoSize = true;
            this.cbActive.Location = new System.Drawing.Point(349, 195);
            this.cbActive.Margin = new System.Windows.Forms.Padding(4);
            this.cbActive.Name = "cbActive";
            this.cbActive.Size = new System.Drawing.Size(68, 21);
            this.cbActive.TabIndex = 6;
            this.cbActive.Text = "Active";
            this.cbActive.UseVisualStyleBackColor = true;
            // 
            // bSavePlayer
            // 
            this.bSavePlayer.Location = new System.Drawing.Point(530, 266);
            this.bSavePlayer.Margin = new System.Windows.Forms.Padding(4);
            this.bSavePlayer.Name = "bSavePlayer";
            this.bSavePlayer.Size = new System.Drawing.Size(100, 28);
            this.bSavePlayer.TabIndex = 7;
            this.bSavePlayer.Text = "Save player";
            this.bSavePlayer.UseVisualStyleBackColor = true;
            this.bSavePlayer.Click += new System.EventHandler(this.bSavePlayer_Click);
            // 
            // bOK
            // 
            this.bOK.Location = new System.Drawing.Point(530, 334);
            this.bOK.Margin = new System.Windows.Forms.Padding(4);
            this.bOK.Name = "bOK";
            this.bOK.Size = new System.Drawing.Size(100, 28);
            this.bOK.TabIndex = 8;
            this.bOK.Text = "OK";
            this.bOK.UseVisualStyleBackColor = true;
            this.bOK.Click += new System.EventHandler(this.bOK_Click);
            // 
            // bDelete
            // 
            this.bDelete.Location = new System.Drawing.Point(372, 335);
            this.bDelete.Margin = new System.Windows.Forms.Padding(4);
            this.bDelete.Name = "bDelete";
            this.bDelete.Size = new System.Drawing.Size(100, 28);
            this.bDelete.TabIndex = 9;
            this.bDelete.Text = "Delete";
            this.bDelete.UseVisualStyleBackColor = true;
            this.bDelete.Click += new System.EventHandler(this.bDelete_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(341, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 17);
            this.label3.TabIndex = 10;
            this.label3.Text = "label3";
            // 
            // tbIFPA
            // 
            this.tbIFPA.Location = new System.Drawing.Point(399, 112);
            this.tbIFPA.Name = "tbIFPA";
            this.tbIFPA.Size = new System.Drawing.Size(138, 22);
            this.tbIFPA.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(345, 112);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 17);
            this.label4.TabIndex = 12;
            this.label4.Text = "IFPA:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(345, 151);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 17);
            this.label5.TabIndex = 14;
            this.label5.Text = "Rank:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // tbIFPARank
            // 
            this.tbIFPARank.Location = new System.Drawing.Point(399, 151);
            this.tbIFPARank.Name = "tbIFPARank";
            this.tbIFPARank.Size = new System.Drawing.Size(138, 22);
            this.tbIFPARank.TabIndex = 13;
            this.tbIFPARank.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // PlayersEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 384);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbIFPARank);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbIFPA);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.bDelete);
            this.Controls.Add(this.bOK);
            this.Controls.Add(this.bSavePlayer);
            this.Controls.Add(this.cbActive);
            this.Controls.Add(this.tbTag);
            this.Controls.Add(this.tbName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bAdd);
            this.Controls.Add(this.lbPlayers);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "PlayersEdit";
            this.Text = "PlayersEdit";
            this.Load += new System.EventHandler(this.PlayersEdit_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.ListBox lbPlayers;
        private System.Windows.Forms.Button bAdd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.TextBox tbTag;
        private System.Windows.Forms.CheckBox cbActive;
        private System.Windows.Forms.Button bSavePlayer;
        private System.Windows.Forms.Button bOK;
        private System.Windows.Forms.Button bDelete;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbIFPA;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbIFPARank;
    }
}