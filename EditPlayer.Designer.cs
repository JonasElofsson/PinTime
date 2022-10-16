namespace PinTime
{
    partial class EditPlayer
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
            this.tbName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbTag = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbIFPA = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbRank = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.bGetData = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(54, 26);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(181, 20);
            this.tbName.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tag";
            // 
            // tbTag
            // 
            this.tbTag.Location = new System.Drawing.Point(54, 56);
            this.tbTag.Name = "tbTag";
            this.tbTag.Size = new System.Drawing.Size(43, 20);
            this.tbTag.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "IFPA";
            // 
            // tbIFPA
            // 
            this.tbIFPA.Location = new System.Drawing.Point(54, 86);
            this.tbIFPA.Name = "tbIFPA";
            this.tbIFPA.Size = new System.Drawing.Size(85, 20);
            this.tbIFPA.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 119);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Rank";
            // 
            // tbRank
            // 
            this.tbRank.Location = new System.Drawing.Point(54, 116);
            this.tbRank.Name = "tbRank";
            this.tbRank.Size = new System.Drawing.Size(85, 20);
            this.tbRank.TabIndex = 6;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(274, 134);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 8;
            this.button1.Text = "Okidokie";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(193, 134);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 9;
            this.button2.Text = "Cancel";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // bGetData
            // 
            this.bGetData.Location = new System.Drawing.Point(204, 75);
            this.bGetData.Name = "bGetData";
            this.bGetData.Size = new System.Drawing.Size(132, 27);
            this.bGetData.TabIndex = 10;
            this.bGetData.Text = "Get data from IFPA ID";
            this.bGetData.UseVisualStyleBackColor = true;
            this.bGetData.Click += new System.EventHandler(this.bGetData_Click);
            // 
            // EditPlayer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(361, 169);
            this.Controls.Add(this.bGetData);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbRank);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbIFPA);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbTag);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbName);
            this.Name = "EditPlayer";
            this.Text = "EditPlayer";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        public System.Windows.Forms.TextBox tbName;
        public System.Windows.Forms.TextBox tbTag;
        public System.Windows.Forms.TextBox tbIFPA;
        public System.Windows.Forms.TextBox tbRank;
        private System.Windows.Forms.Button bGetData;
    }
}