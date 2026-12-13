namespace Formularios
{
    partial class FormAddFlight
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
            this.idBox = new System.Windows.Forms.TextBox();
            this.companiaBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ixBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.velocidadBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.fyBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.fxBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.iyBox = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.aceptarButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Identificador";
            // 
            // idBox
            // 
            this.idBox.Location = new System.Drawing.Point(111, 56);
            this.idBox.Name = "idBox";
            this.idBox.Size = new System.Drawing.Size(146, 20);
            this.idBox.TabIndex = 1;
            // 
            // companiaBox
            // 
            this.companiaBox.Location = new System.Drawing.Point(111, 82);
            this.companiaBox.Name = "companiaBox";
            this.companiaBox.Size = new System.Drawing.Size(146, 20);
            this.companiaBox.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(49, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Compañía";
            // 
            // ixBox
            // 
            this.ixBox.Location = new System.Drawing.Point(111, 137);
            this.ixBox.Name = "ixBox";
            this.ixBox.Size = new System.Drawing.Size(146, 20);
            this.ixBox.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(62, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "X inicial";
            // 
            // velocidadBox
            // 
            this.velocidadBox.Location = new System.Drawing.Point(111, 111);
            this.velocidadBox.Name = "velocidadBox";
            this.velocidadBox.Size = new System.Drawing.Size(146, 20);
            this.velocidadBox.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(51, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Velocidad";
            // 
            // fyBox
            // 
            this.fyBox.Location = new System.Drawing.Point(111, 219);
            this.fyBox.Name = "fyBox";
            this.fyBox.Size = new System.Drawing.Size(146, 20);
            this.fyBox.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(69, 219);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Y final";
            // 
            // fxBox
            // 
            this.fxBox.Location = new System.Drawing.Point(111, 193);
            this.fxBox.Name = "fxBox";
            this.fxBox.Size = new System.Drawing.Size(146, 20);
            this.fxBox.TabIndex = 13;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(69, 196);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(36, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "X final";
            // 
            // iyBox
            // 
            this.iyBox.Location = new System.Drawing.Point(111, 164);
            this.iyBox.Name = "iyBox";
            this.iyBox.Size = new System.Drawing.Size(146, 20);
            this.iyBox.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(62, 167);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(43, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Y inicial";
            // 
            // aceptarButton
            // 
            this.aceptarButton.Location = new System.Drawing.Point(111, 256);
            this.aceptarButton.Name = "aceptarButton";
            this.aceptarButton.Size = new System.Drawing.Size(75, 23);
            this.aceptarButton.TabIndex = 16;
            this.aceptarButton.Text = "Añadir";
            this.aceptarButton.UseVisualStyleBackColor = true;
            this.aceptarButton.Click += new System.EventHandler(this.aceptarButton_Click);
            // 
            // FormAddFlight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(322, 333);
            this.Controls.Add(this.aceptarButton);
            this.Controls.Add(this.fyBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.fxBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.iyBox);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.ixBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.velocidadBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.companiaBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.idBox);
            this.Controls.Add(this.label1);
            this.Name = "FormAddFlight";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AddFlight";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox idBox;
        private System.Windows.Forms.TextBox companiaBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox ixBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox velocidadBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox fyBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox fxBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox iyBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button aceptarButton;
    }
}