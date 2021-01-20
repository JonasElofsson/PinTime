namespace Pinball
{
    partial class MachinesEdit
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
            this.lbMachines = new System.Windows.Forms.ListBox();
            this.bNew = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbLongName = new System.Windows.Forms.TextBox();
            this.tbShortName = new System.Windows.Forms.TextBox();
            this.cbOutOfOrder = new System.Windows.Forms.CheckBox();
            this.cbInUse = new System.Windows.Forms.CheckBox();
            this.bSave = new System.Windows.Forms.Button();
            this.bOK = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbMachines
            // 
            this.lbMachines.FormattingEnabled = true;
            this.lbMachines.ItemHeight = 16;
            this.lbMachines.Location = new System.Drawing.Point(16, 15);
            this.lbMachines.Margin = new System.Windows.Forms.Padding(4);
            this.lbMachines.Name = "lbMachines";
            this.lbMachines.Size = new System.Drawing.Size(287, 340);
            this.lbMachines.TabIndex = 0;
            this.lbMachines.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lbMachines_DrawItem);
            this.lbMachines.SelectedIndexChanged += new System.EventHandler(this.lbMachines_SelectedIndexChanged);
            // 
            // bNew
            // 
            this.bNew.Location = new System.Drawing.Point(531, 276);
            this.bNew.Margin = new System.Windows.Forms.Padding(4);
            this.bNew.Name = "bNew";
            this.bNew.Size = new System.Drawing.Size(100, 28);
            this.bNew.TabIndex = 1;
            this.bNew.Text = "New";
            this.bNew.UseVisualStyleBackColor = true;
            this.bNew.Click += new System.EventHandler(this.bNew_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(327, 63);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Long name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(326, 92);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Short name:";
            // 
            // tbLongName
            // 
            this.tbLongName.Location = new System.Drawing.Point(421, 59);
            this.tbLongName.Margin = new System.Windows.Forms.Padding(4);
            this.tbLongName.Name = "tbLongName";
            this.tbLongName.Size = new System.Drawing.Size(209, 22);
            this.tbLongName.TabIndex = 4;
            // 
            // tbShortName
            // 
            this.tbShortName.Location = new System.Drawing.Point(421, 89);
            this.tbShortName.Margin = new System.Windows.Forms.Padding(4);
            this.tbShortName.Name = "tbShortName";
            this.tbShortName.Size = new System.Drawing.Size(132, 22);
            this.tbShortName.TabIndex = 5;
            // 
            // cbOutOfOrder
            // 
            this.cbOutOfOrder.AutoSize = true;
            this.cbOutOfOrder.Location = new System.Drawing.Point(421, 121);
            this.cbOutOfOrder.Margin = new System.Windows.Forms.Padding(4);
            this.cbOutOfOrder.Name = "cbOutOfOrder";
            this.cbOutOfOrder.Size = new System.Drawing.Size(107, 21);
            this.cbOutOfOrder.TabIndex = 6;
            this.cbOutOfOrder.Text = "Out of order";
            this.cbOutOfOrder.UseVisualStyleBackColor = true;
            // 
            // cbInUse
            // 
            this.cbInUse.AutoSize = true;
            this.cbInUse.Location = new System.Drawing.Point(421, 149);
            this.cbInUse.Margin = new System.Windows.Forms.Padding(4);
            this.cbInUse.Name = "cbInUse";
            this.cbInUse.Size = new System.Drawing.Size(68, 21);
            this.cbInUse.TabIndex = 7;
            this.cbInUse.Text = "In use";
            this.cbInUse.UseVisualStyleBackColor = true;
            // 
            // bSave
            // 
            this.bSave.Location = new System.Drawing.Point(531, 241);
            this.bSave.Margin = new System.Windows.Forms.Padding(4);
            this.bSave.Name = "bSave";
            this.bSave.Size = new System.Drawing.Size(100, 28);
            this.bSave.TabIndex = 8;
            this.bSave.Text = "Save";
            this.bSave.UseVisualStyleBackColor = true;
            this.bSave.Click += new System.EventHandler(this.bSave_Click);
            // 
            // bOK
            // 
            this.bOK.Location = new System.Drawing.Point(531, 312);
            this.bOK.Margin = new System.Windows.Forms.Padding(4);
            this.bOK.Name = "bOK";
            this.bOK.Size = new System.Drawing.Size(100, 28);
            this.bOK.TabIndex = 9;
            this.bOK.Text = "OK";
            this.bOK.UseVisualStyleBackColor = true;
            this.bOK.Click += new System.EventHandler(this.bOK_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(326, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 17);
            this.label3.TabIndex = 10;
            this.label3.Text = "label3";
            // 
            // MachinesEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(667, 371);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.bOK);
            this.Controls.Add(this.bSave);
            this.Controls.Add(this.cbInUse);
            this.Controls.Add(this.cbOutOfOrder);
            this.Controls.Add(this.tbShortName);
            this.Controls.Add(this.tbLongName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bNew);
            this.Controls.Add(this.lbMachines);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MachinesEdit";
            this.Text = "MachinesEdit";
            this.Load += new System.EventHandler(this.MachinesEdit_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbMachines;
        private System.Windows.Forms.Button bNew;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbLongName;
        private System.Windows.Forms.TextBox tbShortName;
        private System.Windows.Forms.CheckBox cbOutOfOrder;
        private System.Windows.Forms.CheckBox cbInUse;
        private System.Windows.Forms.Button bSave;
        private System.Windows.Forms.Button bOK;
        private System.Windows.Forms.Label label3;
    }
}