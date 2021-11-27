namespace PinTime
{
    partial class EditMachine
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
            this.lLong = new System.Windows.Forms.Label();
            this.lShort = new System.Windows.Forms.Label();
            this.tbLong = new System.Windows.Forms.TextBox();
            this.tbShort = new System.Windows.Forms.TextBox();
            this.bOK = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lLong
            // 
            this.lLong.AutoSize = true;
            this.lLong.Location = new System.Drawing.Point(12, 22);
            this.lLong.Name = "lLong";
            this.lLong.Size = new System.Drawing.Size(60, 13);
            this.lLong.TabIndex = 0;
            this.lLong.Text = "Long name";
            // 
            // lShort
            // 
            this.lShort.AutoSize = true;
            this.lShort.Location = new System.Drawing.Point(12, 49);
            this.lShort.Name = "lShort";
            this.lShort.Size = new System.Drawing.Size(61, 13);
            this.lShort.TabIndex = 1;
            this.lShort.Text = "Short name";
            // 
            // tbLong
            // 
            this.tbLong.Location = new System.Drawing.Point(88, 22);
            this.tbLong.Name = "tbLong";
            this.tbLong.Size = new System.Drawing.Size(209, 20);
            this.tbLong.TabIndex = 2;
            // 
            // tbShort
            // 
            this.tbShort.Location = new System.Drawing.Point(88, 49);
            this.tbShort.Name = "tbShort";
            this.tbShort.Size = new System.Drawing.Size(129, 20);
            this.tbShort.TabIndex = 3;
            // 
            // bOK
            // 
            this.bOK.Location = new System.Drawing.Point(237, 86);
            this.bOK.Name = "bOK";
            this.bOK.Size = new System.Drawing.Size(75, 23);
            this.bOK.TabIndex = 4;
            this.bOK.Text = "OK";
            this.bOK.UseVisualStyleBackColor = true;
            this.bOK.Click += new System.EventHandler(this.bOK_Click);
            // 
            // bCancel
            // 
            this.bCancel.Location = new System.Drawing.Point(142, 86);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(75, 23);
            this.bCancel.TabIndex = 5;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            this.bCancel.Click += new System.EventHandler(this.bCancel_Click);
            // 
            // EditMachine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(324, 121);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bOK);
            this.Controls.Add(this.tbShort);
            this.Controls.Add(this.tbLong);
            this.Controls.Add(this.lShort);
            this.Controls.Add(this.lLong);
            this.Name = "EditMachine";
            this.Text = "EditMachine";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lLong;
        private System.Windows.Forms.Label lShort;
        public System.Windows.Forms.TextBox tbLong;
        public System.Windows.Forms.TextBox tbShort;
        private System.Windows.Forms.Button bOK;
        private System.Windows.Forms.Button bCancel;
    }
}