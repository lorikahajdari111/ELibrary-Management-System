namespace ELibrary1
{
    partial class RaportHuazimi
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
            button1 = new Button();
            textBox11 = new TextBox();
            label2 = new Label();
            label7 = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.LightGray;
            button1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(347, 302);
            button1.Name = "button1";
            button1.Size = new Size(145, 31);
            button1.TabIndex = 57;
            button1.Text = "Kërko Librin";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox11
            // 
            textBox11.BackColor = Color.Silver;
            textBox11.Location = new Point(159, 302);
            textBox11.Multiline = true;
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(182, 31);
            textBox11.TabIndex = 56;
            textBox11.TextChanged += textBox11_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Silver;
            label2.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 303);
            label2.Name = "label2";
            label2.Size = new Size(141, 26);
            label2.TabIndex = 55;
            label2.Text = "Emri Librit:";
            label2.Click += label2_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Silver;
            label7.FlatStyle = FlatStyle.Flat;
            label7.Font = new Font("Baskerville Old Face", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(519, 155);
            label7.Name = "label7";
            label7.Size = new Size(254, 36);
            label7.TabIndex = 54;
            label7.Text = "Raporti Huazimit";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ControlDarkDark;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 29);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(480, 267);
            dataGridView1.TabIndex = 53;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // RaportHuazimi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.RaportHuazimi1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(textBox11);
            Controls.Add(label2);
            Controls.Add(label7);
            Controls.Add(dataGridView1);
            Name = "RaportHuazimi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RaportHuazimi";
            Load += RaportHuazimi_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBox11;
        private Label label2;
        private Label label7;
        private DataGridView dataGridView1;
    }
}