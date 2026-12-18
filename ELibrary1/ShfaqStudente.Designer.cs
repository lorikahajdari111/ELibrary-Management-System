namespace ELibrary1
{
    partial class ShfaqStudente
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
            button1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(513, 115);
            button1.Name = "button1";
            button1.Size = new Size(135, 36);
            button1.TabIndex = 47;
            button1.Text = "Kërko ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox11
            // 
            textBox11.BackColor = Color.FloralWhite;
            textBox11.Location = new Point(331, 120);
            textBox11.Multiline = true;
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(176, 31);
            textBox11.TabIndex = 46;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.SeaShell;
            label2.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(117, 120);
            label2.Name = "label2";
            label2.Size = new Size(208, 31);
            label2.TabIndex = 45;
            label2.Text = "Numri personal:";
            label2.Click += label2_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Tan;
            label7.FlatStyle = FlatStyle.Flat;
            label7.Font = new Font("Baskerville Old Face", 27.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(263, 25);
            label7.Name = "label7";
            label7.Size = new Size(266, 43);
            label7.TabIndex = 44;
            label7.Text = "Shfaq Studentët";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Bisque;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(117, 162);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(531, 223);
            dataGridView1.TabIndex = 43;
            // 
            // ShfaqStudente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ShfaqStudent3;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(textBox11);
            Controls.Add(label2);
            Controls.Add(label7);
            Controls.Add(dataGridView1);
            Name = "ShfaqStudente";
            Text = "ShfaqStudente";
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