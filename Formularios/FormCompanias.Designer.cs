namespace Formularios
{
    partial class FormCompanias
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
            this.gridCompanias = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nombreBox = new System.Windows.Forms.TextBox();
            this.telefonoBox = new System.Windows.Forms.TextBox();
            this.emailBox = new System.Windows.Forms.TextBox();
            this.añadirButton = new System.Windows.Forms.Button();
            this.quitarButton = new System.Windows.Forms.Button();
            this.importarButton = new System.Windows.Forms.Button();
            this.quitarTodoButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridCompanias)).BeginInit();
            this.SuspendLayout();
            // 
            // gridCompanias
            // 
            this.gridCompanias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridCompanias.Location = new System.Drawing.Point(79, 39);
            this.gridCompanias.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gridCompanias.Name = "gridCompanias";
            this.gridCompanias.RowHeadersWidth = 51;
            this.gridCompanias.RowTemplate.Height = 24;
            this.gridCompanias.Size = new System.Drawing.Size(408, 161);
            this.gridCompanias.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(548, 77);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nombre";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(548, 115);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Teléfono";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(548, 153);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Email";
            // 
            // nombreBox
            // 
            this.nombreBox.Location = new System.Drawing.Point(605, 77);
            this.nombreBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nombreBox.MaxLength = 100;
            this.nombreBox.Name = "nombreBox";
            this.nombreBox.Size = new System.Drawing.Size(106, 20);
            this.nombreBox.TabIndex = 4;
            // 
            // telefonoBox
            // 
            this.telefonoBox.Location = new System.Drawing.Point(605, 115);
            this.telefonoBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.telefonoBox.MaxLength = 25;
            this.telefonoBox.Name = "telefonoBox";
            this.telefonoBox.Size = new System.Drawing.Size(106, 20);
            this.telefonoBox.TabIndex = 5;
            // 
            // emailBox
            // 
            this.emailBox.Location = new System.Drawing.Point(605, 148);
            this.emailBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.emailBox.MaxLength = 254;
            this.emailBox.Name = "emailBox";
            this.emailBox.Size = new System.Drawing.Size(106, 20);
            this.emailBox.TabIndex = 6;
            // 
            // añadirButton
            // 
            this.añadirButton.Location = new System.Drawing.Point(551, 172);
            this.añadirButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.añadirButton.Name = "añadirButton";
            this.añadirButton.Size = new System.Drawing.Size(88, 34);
            this.añadirButton.TabIndex = 7;
            this.añadirButton.Text = "Añadir compañía";
            this.añadirButton.UseVisualStyleBackColor = true;
            this.añadirButton.Click += new System.EventHandler(this.añadirButton_Click);
            // 
            // quitarButton
            // 
            this.quitarButton.Location = new System.Drawing.Point(551, 39);
            this.quitarButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.quitarButton.Name = "quitarButton";
            this.quitarButton.Size = new System.Drawing.Size(88, 34);
            this.quitarButton.TabIndex = 8;
            this.quitarButton.Text = "Quitar compañía (seleccionando fila)";
            this.quitarButton.UseVisualStyleBackColor = true;
            this.quitarButton.Click += new System.EventHandler(this.quitarButton_Click);
            // 
            // importarButton
            // 
            this.importarButton.Location = new System.Drawing.Point(551, 210);
            this.importarButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.importarButton.Name = "importarButton";
            this.importarButton.Size = new System.Drawing.Size(122, 34);
            this.importarButton.TabIndex = 9;
            this.importarButton.Text = "Importar desde archivo";
            this.importarButton.UseVisualStyleBackColor = true;
            this.importarButton.Click += new System.EventHandler(this.importarButton_Click);
            // 
            // quitarTodoButton
            // 
            this.quitarTodoButton.Location = new System.Drawing.Point(551, 0);
            this.quitarTodoButton.Name = "quitarTodoButton";
            this.quitarTodoButton.Size = new System.Drawing.Size(170, 34);
            this.quitarTodoButton.TabIndex = 10;
            this.quitarTodoButton.Text = "Borrar todas las compañias";
            this.quitarTodoButton.UseVisualStyleBackColor = true;
            this.quitarTodoButton.Click += new System.EventHandler(this.quitarTodoButton_Click);
            // 
            // FormCompanias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(726, 268);
            this.Controls.Add(this.quitarTodoButton);
            this.Controls.Add(this.importarButton);
            this.Controls.Add(this.quitarButton);
            this.Controls.Add(this.añadirButton);
            this.Controls.Add(this.emailBox);
            this.Controls.Add(this.telefonoBox);
            this.Controls.Add(this.nombreBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gridCompanias);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FormCompanias";
            this.Text = "FormCompanias";
            this.Load += new System.EventHandler(this.FormCompanias_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridCompanias)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridCompanias;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox nombreBox;
        private System.Windows.Forms.TextBox telefonoBox;
        private System.Windows.Forms.TextBox emailBox;
        private System.Windows.Forms.Button añadirButton;
        private System.Windows.Forms.Button quitarButton;
        private System.Windows.Forms.Button importarButton;
        private System.Windows.Forms.Button quitarTodoButton;
    }
}