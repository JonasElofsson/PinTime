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
            ((System.ComponentModel.ISupportInitialize)(this.nudGroups)).BeginInit();
            this.SuspendLayout();
            // 
            // lNrOfPlayers
            // 
            this.lNrOfPlayers.AutoSize = true;
            this.lNrOfPlayers.Location = new System.Drawing.Point(16, 11);
            this.lNrOfPlayers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lNrOfPlayers.Name = "lNrOfPlayers";
            this.lNrOfPlayers.Size = new System.Drawing.Size(46, 17);
            this.lNrOfPlayers.TabIndex = 0;
            this.lNrOfPlayers.Text = "label1";
            this.lNrOfPlayers.Click += new System.EventHandler(this.lNrOfPlayers_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 49);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Number of groups:";
            // 
            // nudGroups
            // 
            this.nudGroups.Location = new System.Drawing.Point(152, 49);
            this.nudGroups.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nudGroups.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudGroups.Name = "nudGroups";
            this.nudGroups.Size = new System.Drawing.Size(60, 22);
            this.nudGroups.TabIndex = 2;
            this.nudGroups.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // bOK
            // 
            this.bOK.Location = new System.Drawing.Point(283, 96);
            this.bOK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bOK.Name = "bOK";
            this.bOK.Size = new System.Drawing.Size(100, 28);
            this.bOK.TabIndex = 3;
            this.bOK.Text = "OK";
            this.bOK.UseVisualStyleBackColor = true;
            this.bOK.Click += new System.EventHandler(this.bOK_Click);
            // 
            // bCancel
            // 
            this.bCancel.Location = new System.Drawing.Point(20, 96);
            this.bCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(100, 28);
            this.bCancel.TabIndex = 4;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            this.bCancel.Click += new System.EventHandler(this.bCancel_Click);
            // 
            // StartNewGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(401, 138);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bOK);
            this.Controls.Add(this.nudGroups);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lNrOfPlayers);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "StartNewGame";
            this.Text = "Start new game";
            ((System.ComponentModel.ISupportInitialize)(this.nudGroups)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label lNrOfPlayers;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.NumericUpDown nudGroups;
        private System.Windows.Forms.Button bOK;
        private System.Windows.Forms.Button bCancel;
    }
}