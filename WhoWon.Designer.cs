namespace PinTime
{
    partial class WhoWon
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
            this.lVS = new System.Windows.Forms.Label();
            this.lGame = new System.Windows.Forms.Label();
            this.bP1Won = new System.Windows.Forms.Button();
            this.bP2Won = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lVS
            // 
            this.lVS.AutoSize = true;
            this.lVS.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lVS.Location = new System.Drawing.Point(17, 16);
            this.lVS.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lVS.Name = "lVS";
            this.lVS.Size = new System.Drawing.Size(53, 20);
            this.lVS.TabIndex = 0;
            this.lVS.Text = "label1";
            // 
            // lGame
            // 
            this.lGame.AutoSize = true;
            this.lGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lGame.Location = new System.Drawing.Point(17, 43);
            this.lGame.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lGame.Name = "lGame";
            this.lGame.Size = new System.Drawing.Size(53, 20);
            this.lGame.TabIndex = 1;
            this.lGame.Text = "label1";
            // 
            // bP1Won
            // 
            this.bP1Won.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bP1Won.Location = new System.Drawing.Point(21, 75);
            this.bP1Won.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bP1Won.Name = "bP1Won";
            this.bP1Won.Size = new System.Drawing.Size(204, 28);
            this.bP1Won.TabIndex = 2;
            this.bP1Won.Text = "button1";
            this.bP1Won.UseVisualStyleBackColor = true;
            this.bP1Won.Click += new System.EventHandler(this.bP1Won_Click);
            // 
            // bP2Won
            // 
            this.bP2Won.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bP2Won.Location = new System.Drawing.Point(259, 75);
            this.bP2Won.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bP2Won.Name = "bP2Won";
            this.bP2Won.Size = new System.Drawing.Size(175, 28);
            this.bP2Won.TabIndex = 3;
            this.bP2Won.Text = "button2";
            this.bP2Won.UseVisualStyleBackColor = true;
            this.bP2Won.Click += new System.EventHandler(this.bP2Won_Click);
            // 
            // bCancel
            // 
            this.bCancel.Location = new System.Drawing.Point(462, 109);
            this.bCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(100, 28);
            this.bCancel.TabIndex = 4;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            this.bCancel.Click += new System.EventHandler(this.bCancel_Click);
            // 
            // WhoWon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(575, 150);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bP2Won);
            this.Controls.Add(this.bP1Won);
            this.Controls.Add(this.lGame);
            this.Controls.Add(this.lVS);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "WhoWon";
            this.Text = "Who won?";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label lVS;
        public System.Windows.Forms.Label lGame;
        public System.Windows.Forms.Button bP1Won;
        public System.Windows.Forms.Button bP2Won;
        private System.Windows.Forms.Button bCancel;
    }
}