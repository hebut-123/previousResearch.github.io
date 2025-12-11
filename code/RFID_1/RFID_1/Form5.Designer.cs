namespace RFID_1
{
    partial class Form5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            button1 = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            button2 = new Button();
            label2 = new Label();
            textBox2 = new TextBox();
            listView1 = new ListView();
            序号 = new ColumnHeader();
            信息位 = new ColumnHeader();
            校验位 = new ColumnHeader();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            listView2 = new ListView();
            计算结果 = new ColumnHeader();
            信息位1 = new ColumnHeader();
            校验位1 = new ColumnHeader();
            序号1 = new ColumnHeader();
            计数 = new ColumnHeader();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(272, 12);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "确定";
            button1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(117, 13);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 21);
            label1.Name = "label1";
            label1.Size = new Size(99, 20);
            label1.TabIndex = 2;
            label1.Text = "您的数据位数";
            label1.Click += label1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(272, 47);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 3;
            button2.Text = "确定";
            button2.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 53);
            label2.Name = "label2";
            label2.Size = new Size(99, 20);
            label2.TabIndex = 4;
            label2.Text = "您的生成式子";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(117, 46);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 5;
            // 
            // listView1
            // 
            listView1.BackColor = SystemColors.InactiveCaption;
            listView1.Columns.AddRange(new ColumnHeader[] { 序号, 信息位, 校验位 });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(12, 79);
            listView1.Name = "listView1";
            listView1.RightToLeftLayout = true;
            listView1.Size = new Size(305, 225);
            listView1.TabIndex = 6;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // 序号
            // 
            序号.Text = "序号";
            // 
            // 信息位
            // 
            信息位.Text = "信息位";
            信息位.Width = 160;
            // 
            // 校验位
            // 
            校验位.Text = "校验位";
            校验位.Width = 70;
            // 
            // button3
            // 
            button3.Location = new Point(12, 319);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 7;
            button3.Text = "产生数据";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(117, 319);
            button4.Name = "button4";
            button4.Size = new Size(132, 29);
            button4.TabIndex = 8;
            button4.Text = "模拟干扰+发送";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(272, 319);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 9;
            button5.Text = "校验";
            button5.UseVisualStyleBackColor = true;
            // 
            // listView2
            // 
            listView2.BackColor = SystemColors.InactiveCaption;
            listView2.Columns.AddRange(new ColumnHeader[] { 计算结果, 信息位1, 校验位1, 序号1, 计数 });
            listView2.FullRowSelect = true;
            listView2.GridLines = true;
            listView2.Location = new Point(364, 79);
            listView2.Name = "listView2";
            listView2.Size = new Size(442, 225);
            listView2.TabIndex = 10;
            listView2.UseCompatibleStateImageBehavior = false;
            listView2.View = View.Details;
            listView2.SelectedIndexChanged += listView2_SelectedIndexChanged;
            // 
            // 计算结果
            // 
            计算结果.Text = "序号";
            // 
            // 信息位1
            // 
            信息位1.Text = "信息位";
            信息位1.Width = 160;
            // 
            // 校验位1
            // 
            校验位1.Text = "校验位";
            校验位1.Width = 80;
            // 
            // 序号1
            // 
            序号1.Text = "计算结果";
            // 
            // 计数
            // 
            计数.Text = "计数";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(372, 366);
            label3.Name = "label3";
            label3.Size = new Size(39, 20);
            label3.TabIndex = 11;
            label3.Text = "结果";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(812, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(333, 333);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1144, 406);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(listView2);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(listView1);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Name = "Form5";
            Text = "Form5";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBox1;
        private Label label1;
        private Button button2;
        private Label label2;
        private TextBox textBox2;
        private ListView listView1;
        private ColumnHeader 序号;
        private ColumnHeader 信息位;
        private ColumnHeader 校验位;
        private Button button3;
        private Button button4;
        private Button button5;
        private ListView listView2;
        private ColumnHeader 计算结果;
        private ColumnHeader 信息位1;
        private ColumnHeader 校验位1;
        private ColumnHeader 序号1;
        private ColumnHeader 计数;
        private Label label3;
        private PictureBox pictureBox1;
    }
}