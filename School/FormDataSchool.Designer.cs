namespace School
{
    partial class FormDataSchool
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
            textBox1 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox2 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            comboBox1 = new ComboBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            groupBox2 = new GroupBox();
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            dateTimePicker1 = new DateTimePicker();
            dgvStudents = new DataGridView();
            groupBox3 = new GroupBox();
            button4 = new Button();
            textBox8 = new TextBox();
            label1 = new Label();
            txtFind = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            textBox9 = new TextBox();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(224, 224, 224);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(6, 42);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(170, 29);
            textBox1.TabIndex = 0;
            textBox1.Text = "ID";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.FromArgb(224, 224, 224);
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Location = new Point(6, 142);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(170, 29);
            textBox3.TabIndex = 2;
            textBox3.Text = "BirthDate";
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.FromArgb(224, 224, 224);
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Location = new Point(6, 112);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(170, 24);
            textBox4.TabIndex = 3;
            textBox4.Text = "Gender";
            // 
            // textBox5
            // 
            textBox5.BackColor = Color.FromArgb(224, 224, 224);
            textBox5.BorderStyle = BorderStyle.None;
            textBox5.Location = new Point(6, 77);
            textBox5.Multiline = true;
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(170, 29);
            textBox5.TabIndex = 4;
            textBox5.Text = "Name";
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(224, 224, 224);
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Location = new Point(6, 177);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(170, 29);
            textBox2.TabIndex = 5;
            textBox2.Text = "Country";
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox6
            // 
            textBox6.BackColor = Color.White;
            textBox6.Location = new Point(182, 42);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(172, 29);
            textBox6.TabIndex = 6;
            // 
            // textBox7
            // 
            textBox7.BackColor = Color.White;
            textBox7.Location = new Point(182, 77);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(172, 29);
            textBox7.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.White;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(182, 177);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(172, 29);
            comboBox1.TabIndex = 9;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(59, 130, 246);
            button1.Location = new Point(6, 128);
            button1.Name = "button1";
            button1.Size = new Size(187, 44);
            button1.TabIndex = 11;
            button1.Text = "New";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(16, 185, 129);
            button2.Location = new Point(392, 128);
            button2.Name = "button2";
            button2.Size = new Size(181, 44);
            button2.TabIndex = 12;
            button2.Text = "Save";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(239, 68, 68);
            button3.Location = new Point(199, 128);
            button3.Name = "button3";
            button3.Size = new Size(187, 44);
            button3.TabIndex = 13;
            button3.Text = "Delete";
            button3.UseVisualStyleBackColor = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pictureBox1);
            groupBox2.Controls.Add(groupBox1);
            groupBox2.Controls.Add(radioButton2);
            groupBox2.Controls.Add(radioButton1);
            groupBox2.Controls.Add(dateTimePicker1);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(textBox5);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(textBox6);
            groupBox2.Controls.Add(comboBox1);
            groupBox2.Controls.Add(textBox7);
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            groupBox2.ForeColor = Color.Black;
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(573, 483);
            groupBox2.TabIndex = 18;
            groupBox2.TabStop = false;
            groupBox2.Text = "Student";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Silver;
            pictureBox1.Location = new Point(360, 42);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(173, 164);
            pictureBox1.TabIndex = 21;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox9);
            groupBox1.Controls.Add(button8);
            groupBox1.Controls.Add(button7);
            groupBox1.Controls.Add(button6);
            groupBox1.Controls.Add(button5);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(button2);
            groupBox1.Location = new Point(0, 305);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(567, 178);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            groupBox1.Text = "Actions";
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Segoe UI Black", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            radioButton2.ForeColor = Color.Black;
            radioButton2.Location = new Point(252, 112);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(79, 24);
            radioButton2.TabIndex = 19;
            radioButton2.TabStop = true;
            radioButton2.Text = "Female";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe UI Black", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            radioButton1.ForeColor = Color.Black;
            radioButton1.Location = new Point(182, 112);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(64, 24);
            radioButton1.TabIndex = 18;
            radioButton1.TabStop = true;
            radioButton1.Text = "Male";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(182, 142);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(172, 29);
            dateTimePicker1.TabIndex = 17;
            // 
            // dgvStudents
            // 
            dgvStudents.BackgroundColor = Color.FromArgb(64, 64, 64);
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(0, 62);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(517, 424);
            dgvStudents.TabIndex = 19;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button4);
            groupBox3.Controls.Add(textBox8);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(txtFind);
            groupBox3.Controls.Add(dgvStudents);
            groupBox3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            groupBox3.Location = new Point(591, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(517, 492);
            groupBox3.TabIndex = 20;
            groupBox3.TabStop = false;
            groupBox3.Text = "Table";
            // 
            // button4
            // 
            button4.Location = new Point(412, 24);
            button4.Name = "button4";
            button4.Size = new Size(99, 30);
            button4.TabIndex = 24;
            button4.Text = "Refreash";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(92, 24);
            textBox8.Multiline = true;
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(233, 30);
            textBox8.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 29);
            label1.Name = "label1";
            label1.Size = new Size(62, 21);
            label1.TabIndex = 22;
            label1.Text = "Search";
            label1.Click += label1_Click;
            // 
            // txtFind
            // 
            txtFind.Location = new Point(331, 24);
            txtFind.Name = "txtFind";
            txtFind.Size = new Size(75, 30);
            txtFind.TabIndex = 21;
            txtFind.Text = "Find";
            txtFind.UseVisualStyleBackColor = true;
            txtFind.Click += button5_Click;
            // 
            // button5
            // 
            button5.Location = new Point(441, 58);
            button5.Name = "button5";
            button5.Size = new Size(66, 43);
            button5.TabIndex = 14;
            button5.Text = "->>";
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(379, 58);
            button6.Name = "button6";
            button6.Size = new Size(56, 43);
            button6.TabIndex = 15;
            button6.Text = "->";
            button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(85, 58);
            button7.Name = "button7";
            button7.Size = new Size(58, 43);
            button7.TabIndex = 16;
            button7.Text = "<-";
            button7.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Location = new Point(23, 58);
            button8.Name = "button8";
            button8.Size = new Size(56, 43);
            button8.TabIndex = 17;
            button8.Text = "<<-";
            button8.UseVisualStyleBackColor = true;
            // 
            // textBox9
            // 
            textBox9.Location = new Point(149, 58);
            textBox9.Multiline = true;
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(224, 43);
            textBox9.TabIndex = 18;
            // 
            // FormDataSchool
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(1120, 507);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormDataSchool";
            Text = "School";
            Load += FormDataSchool_Load_1;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox2;
        private TextBox textBox6;
        private TextBox textBox7;
        private ComboBox comboBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private GroupBox groupBox2;
        private DateTimePicker dateTimePicker1;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private GroupBox groupBox1;
        private DataGridView dgvStudents;
        private PictureBox pictureBox1;
        private GroupBox groupBox3;
        private TextBox textBox8;
        private Label label1;
        private Button txtFind;
        private Button button4;
        private Button button8;
        private Button button7;
        private Button button6;
        private Button button5;
        private TextBox textBox9;
    }
}
