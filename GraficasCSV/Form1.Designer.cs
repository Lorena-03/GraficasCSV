namespace GraficasCSV
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            btnLoadFile = new Button();
            btnGraficaPastel = new Button();
            btnGraficaBarras = new Button();
            btnGraficaLineas = new Button();
            dgvDatos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // btnLoadFile
            // 
            btnLoadFile.BackColor = Color.FromArgb(0, 122, 204);
            btnLoadFile.FlatAppearance.BorderSize = 0;
            btnLoadFile.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 150, 255);
            btnLoadFile.FlatStyle = FlatStyle.Flat;
            btnLoadFile.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLoadFile.ForeColor = Color.White;
            btnLoadFile.Location = new Point(29, 58);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(136, 56);
            btnLoadFile.TabIndex = 0;
            btnLoadFile.Text = "Load File";
            btnLoadFile.UseVisualStyleBackColor = false;
            btnLoadFile.Click += btnLoadFile_Click;
            // 
            // btnGraficaPastel
            // 
            btnGraficaPastel.BackColor = Color.DeepPink;
            btnGraficaPastel.FlatStyle = FlatStyle.Flat;
            btnGraficaPastel.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGraficaPastel.ForeColor = Color.White;
            btnGraficaPastel.Location = new Point(183, 58);
            btnGraficaPastel.Name = "btnGraficaPastel";
            btnGraficaPastel.Size = new Size(175, 56);
            btnGraficaPastel.TabIndex = 1;
            btnGraficaPastel.Text = "Grafica de pastel";
            btnGraficaPastel.UseVisualStyleBackColor = false;
            btnGraficaPastel.Click += btnGraficaPastel_Click;
            // 
            // btnGraficaBarras
            // 
            btnGraficaBarras.BackColor = Color.SeaGreen;
            btnGraficaBarras.FlatStyle = FlatStyle.Flat;
            btnGraficaBarras.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGraficaBarras.ForeColor = Color.White;
            btnGraficaBarras.Location = new Point(376, 51);
            btnGraficaBarras.Name = "btnGraficaBarras";
            btnGraficaBarras.Size = new Size(183, 63);
            btnGraficaBarras.TabIndex = 2;
            btnGraficaBarras.Text = "Grafica de Barras";
            btnGraficaBarras.UseVisualStyleBackColor = false;
            btnGraficaBarras.Click += btnGraficaBarras_Click;
            // 
            // btnGraficaLineas
            // 
            btnGraficaLineas.BackColor = Color.Red;
            btnGraficaLineas.FlatStyle = FlatStyle.Flat;
            btnGraficaLineas.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGraficaLineas.ForeColor = Color.White;
            btnGraficaLineas.Location = new Point(583, 51);
            btnGraficaLineas.Name = "btnGraficaLineas";
            btnGraficaLineas.Size = new Size(194, 63);
            btnGraficaLineas.TabIndex = 3;
            btnGraficaLineas.Text = "Grafica de Lineas";
            btnGraficaLineas.UseVisualStyleBackColor = false;
            btnGraficaLineas.Click += btnGraficaLineas_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvDatos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.EnableHeadersVisualStyles = false;
            dgvDatos.GridColor = Color.LightGray;
            dgvDatos.Location = new Point(12, 127);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersVisible = false;
            dgvDatos.RowHeadersWidth = 62;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.Size = new Size(1081, 441);
            dgvDatos.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1132, 580);
            Controls.Add(dgvDatos);
            Controls.Add(btnGraficaLineas);
            Controls.Add(btnGraficaBarras);
            Controls.Add(btnGraficaPastel);
            Controls.Add(btnLoadFile);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLoadFile;
        private Button btnGraficaPastel;
        private Button btnGraficaBarras;
        private Button btnGraficaLineas;
        private DataGridView dgvDatos;
    }
}
