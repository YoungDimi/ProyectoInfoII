namespace Formularios
{
    partial class FlightInfo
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
            this.label1 = new System.Windows.Forms.Label();
            this.Xbox = new System.Windows.Forms.TextBox();
            this.Speedbox = new System.Windows.Forms.TextBox();
            this.Ybox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.compañiaBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.telefonoBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.emailBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(185, 11);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 52);
            this.label1.TabIndex = 0;
            this.label1.Text = "flight info";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Xbox
            // 
            this.Xbox.Location = new System.Drawing.Point(217, 102);
            this.Xbox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Xbox.Name = "Xbox";
            this.Xbox.ReadOnly = true;
            this.Xbox.Size = new System.Drawing.Size(75, 22);
            this.Xbox.TabIndex = 4;
            // 
            // Speedbox
            // 
            this.Speedbox.Location = new System.Drawing.Point(217, 144);
            this.Speedbox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Speedbox.Name = "Speedbox";
            this.Speedbox.ReadOnly = true;
            this.Speedbox.Size = new System.Drawing.Size(75, 22);
            this.Speedbox.TabIndex = 5;
            // 
            // Ybox
            // 
            this.Ybox.Location = new System.Drawing.Point(323, 102);
            this.Ybox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Ybox.Name = "Ybox";
            this.Ybox.ReadOnly = true;
            this.Ybox.Size = new System.Drawing.Size(73, 22);
            this.Ybox.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(112, 150);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Velocidad";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(112, 106);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Posicion (X,Y)";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(217, 320);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 28);
            this.button1.TabIndex = 9;
            this.button1.Text = "Close";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(112, 193);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Compañía";
            // 
            // compañiaBox
            // 
            this.compañiaBox.Location = new System.Drawing.Point(217, 190);
            this.compañiaBox.Name = "compañiaBox";
            this.compañiaBox.ReadOnly = true;
            this.compañiaBox.Size = new System.Drawing.Size(250, 22);
            this.compañiaBox.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(112, 235);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 16);
            this.label5.TabIndex = 12;
            this.label5.Text = "Teléfono";
            // 
            // telefonoBox
            // 
            this.telefonoBox.Location = new System.Drawing.Point(217, 232);
            this.telefonoBox.Name = "telefonoBox";
            this.telefonoBox.ReadOnly = true;
            this.telefonoBox.Size = new System.Drawing.Size(250, 22);
            this.telefonoBox.TabIndex = 13;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(112, 277);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 16);
            this.label6.TabIndex = 14;
            this.label6.Text = "Email";
            // 
            // emailBox
            // 
            this.emailBox.Location = new System.Drawing.Point(217, 274);
            this.emailBox.Name = "emailBox";
            this.emailBox.ReadOnly = true;
            this.emailBox.Size = new System.Drawing.Size(250, 22);
            this.emailBox.TabIndex = 15;
            // 
            // FlightInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(511, 400);
            this.Controls.Add(this.emailBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.telefonoBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.compañiaBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Ybox);
            this.Controls.Add(this.Speedbox);
            this.Controls.Add(this.Xbox);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FlightInfo";
            this.Text = "FlightInfo";
            this.Load += new System.EventHandler(this.FlightInfo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Xbox;
        private System.Windows.Forms.TextBox Speedbox;
        private System.Windows.Forms.TextBox Ybox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox compañiaBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox telefonoBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox emailBox;
    }
}