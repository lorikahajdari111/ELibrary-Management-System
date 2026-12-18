namespace ELibrary1
{
    partial class ShfletoLibra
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
            dataGridView1 = new DataGridView();
            label7 = new Label();
            textBox11 = new TextBox();
            label2 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Bisque;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 235);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(612, 208);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Tan;
            label7.FlatStyle = FlatStyle.Flat;
            label7.Font = new Font("Baskerville Old Face", 27.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(198, 61);
            label7.Name = "label7";
            label7.Size = new Size(234, 43);
            label7.TabIndex = 17;
            label7.Text = "Shfleto Libra ";
            // 
            // textBox11
            // 
            textBox11.BackColor = Color.FloralWhite;
            textBox11.Location = new Point(193, 201);
            textBox11.Multiline = true;
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(239, 33);
            textBox11.TabIndex = 41;
            textBox11.TextChanged += textBox11_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.SeaShell;
            label2.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 201);
            label2.Name = "label2";
            label2.Size = new Size(175, 31);
            label2.TabIndex = 40;
            label2.Text = "Emri i Librit:";
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(438, 200);
            button1.Name = "button1";
            button1.Size = new Size(186, 32);
            button1.TabIndex = 42;
            button1.Text = "Kërko Librin";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // ShfletoLibra
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ShfletoLibra;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1345, 695);
            Controls.Add(button1);
            Controls.Add(textBox11);
            Controls.Add(label2);
            Controls.Add(label7);
            Controls.Add(dataGridView1);
            Name = "ShfletoLibra";
            Text = "ShfletoLibra";
            Load += ShfletoLibra_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label7;
        private TextBox textBox11;
        private Label label2;
        private Button button1;
    }
}