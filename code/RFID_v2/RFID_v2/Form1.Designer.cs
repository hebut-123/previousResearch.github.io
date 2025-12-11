namespace RFID_v2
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
            label1 = new Label();
            IvSend = new ListView();
            序号 = new ColumnHeader();
            信息位 = new ColumnHeader();
            校验位 = new ColumnHeader();
            txtKey = new TextBox();
            btnGenerateDate = new Button();
            btnInjectError = new Button();
            lvRecv = new ListView();
            计算结果 = new ColumnHeader();
            信息位1 = new ColumnHeader();
            校验位1 = new ColumnHeader();
            序号1 = new ColumnHeader();
            计数 = new ColumnHeader();
            btnCheck = new Button();
            IbIResult = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 36);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 0;
            label1.Text = "发送数据";
            label1.Click += label1_Click;
            // 
            // IvSend
            // 
            IvSend.Columns.AddRange(new ColumnHeader[] { 序号, 信息位, 校验位 });
            IvSend.FullRowSelect = true;
            IvSend.GridLines = true;
            IvSend.Location = new Point(12, 59);
            IvSend.Name = "IvSend";
            IvSend.Size = new Size(236, 170);
            IvSend.TabIndex = 1;
            IvSend.UseCompatibleStateImageBehavior = false;
            IvSend.View = View.Details;
            // 
            // 序号
            // 
            序号.Width = 50;
            // 
            // 信息位
            // 
            信息位.Width = 120;
            // 
            // txtKey
            // 
            txtKey.Location = new Point(12, 251);
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(236, 27);
            txtKey.TabIndex = 2;
            txtKey.Text = "1";
            // 
            // btnGenerateDate
            // 
            btnGenerateDate.Location = new Point(12, 304);
            btnGenerateDate.Name = "btnGenerateDate";
            btnGenerateDate.Size = new Size(122, 29);
            btnGenerateDate.TabIndex = 3;
            btnGenerateDate.Text = "产生发送数据";
            btnGenerateDate.UseVisualStyleBackColor = true;
            // 
            // btnInjectError
            // 
            btnInjectError.Location = new Point(12, 339);
            btnInjectError.Name = "btnInjectError";
            btnInjectError.Size = new Size(94, 29);
            btnInjectError.TabIndex = 4;
            btnInjectError.Text = "模拟干扰";
            btnInjectError.UseVisualStyleBackColor = true;
            // 
            // lvRecv
            // 
            lvRecv.Columns.AddRange(new ColumnHeader[] { 计算结果, 信息位1, 校验位1, 序号1, 计数 });
            lvRecv.FullRowSelect = true;
            lvRecv.GridLines = true;
            lvRecv.Location = new Point(371, 59);
            lvRecv.Name = "lvRecv";
            lvRecv.Size = new Size(362, 121);
            lvRecv.TabIndex = 5;
            lvRecv.UseCompatibleStateImageBehavior = false;
            lvRecv.View = View.Details;
            lvRecv.SelectedIndexChanged += lvRecv_SelectedIndexChanged;
            // 
            // 计算结果
            // 
            计算结果.Width = 80;
            // 
            // 信息位1
            // 
            信息位1.Width = 120;
            // 
            // 序号1
            // 
            序号1.Width = 50;
            // 
            // 计数
            // 
            计数.Width = 50;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(639, 320);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(94, 29);
            btnCheck.TabIndex = 6;
            btnCheck.Text = "接受校验";
            btnCheck.UseVisualStyleBackColor = true;
            // 
            // IbIResult
            // 
            IbIResult.AutoSize = true;
            IbIResult.Location = new Point(355, 379);
            IbIResult.Name = "IbIResult";
            IbIResult.Size = new Size(0, 20);
            IbIResult.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(IbIResult);
            Controls.Add(btnCheck);
            Controls.Add(lvRecv);
            Controls.Add(btnInjectError);
            Controls.Add(btnGenerateDate);
            Controls.Add(txtKey);
            Controls.Add(IvSend);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListView IvSend;
        private ColumnHeader 序号;
        private ColumnHeader 信息位;
        private ColumnHeader 校验位;
        private TextBox txtKey;
        private Button btnGenerateDate;
        private Button btnInjectError;
        private ListView lvRecv;
        private ColumnHeader 计算结果;
        private ColumnHeader 信息位1;
        private ColumnHeader 校验位1;
        private ColumnHeader 序号1;
        private ColumnHeader 计数;
        private Button btnCheck;
        private Label IbIResult;
    }
}
