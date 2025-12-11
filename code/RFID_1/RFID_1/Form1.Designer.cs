using System;
using System.Windows.Forms;
using System.Drawing;

namespace RFID_1
{
    partial class Form1

    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnGenerateData = new Button();
            label1 = new Label();
            Ivsend = new ListView();
            序号 = new ColumnHeader();
            信息位 = new ColumnHeader();
            校验位 = new ColumnHeader();
            btnInjectError = new Button();
            IvRecv = new ListView();
            序号1 = new ColumnHeader();
            信息位1 = new ColumnHeader();
            校验位1 = new ColumnHeader();
            计算结果1 = new ColumnHeader();
            计数1 = new ColumnHeader();
            btnCheck = new Button();
            IbIResult = new Label();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            label2 = new Label();
            btnOpenCRC = new Button();
            btnOpenHamming = new Button();
            SuspendLayout();
            // 
            // btnGenerateData
            // 
            btnGenerateData.Location = new Point(32, 330);
            btnGenerateData.Name = "btnGenerateData";
            btnGenerateData.Size = new Size(150, 29);
            btnGenerateData.TabIndex = 8;
            btnGenerateData.Text = "产生发送数据";
            btnGenerateData.UseVisualStyleBackColor = true;
            btnGenerateData.Click += btnGenerateData_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 9);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 7;
            label1.Text = "发送数据";
            // 
            // Ivsend
            // 
            Ivsend.BackColor = SystemColors.Info;
            Ivsend.Columns.AddRange(new ColumnHeader[] { 序号, 信息位, 校验位 });
            Ivsend.FullRowSelect = true;
            Ivsend.GridLines = true;
            Ivsend.Location = new Point(32, 32);
            Ivsend.Name = "Ivsend";
            Ivsend.Size = new Size(295, 259);
            Ivsend.TabIndex = 6;
            Ivsend.UseCompatibleStateImageBehavior = false;
            Ivsend.View = View.Details;
            Ivsend.SelectedIndexChanged += Ivsend_SelectedIndexChanged;
            // 
            // 序号
            // 
            序号.Text = "序号";
            序号.Width = 50;
            // 
            // 信息位
            // 
            信息位.Text = "信息位";
            信息位.Width = 160;
            // 
            // 校验位
            // 
            校验位.Text = "校验位";
            校验位.Width = 80;
            // 
            // btnInjectError
            // 
            btnInjectError.Location = new Point(201, 330);
            btnInjectError.Name = "btnInjectError";
            btnInjectError.Size = new Size(172, 32);
            btnInjectError.TabIndex = 4;
            btnInjectError.Text = "模拟干扰并发送数据";
            // 
            // IvRecv
            // 
            IvRecv.BackColor = SystemColors.HotTrack;
            IvRecv.Columns.AddRange(new ColumnHeader[] { 序号1, 信息位1, 校验位1, 计算结果1, 计数1 });
            IvRecv.FullRowSelect = true;
            IvRecv.GridLines = true;
            IvRecv.Location = new Point(360, 32);
            IvRecv.Name = "IvRecv";
            IvRecv.Size = new Size(415, 259);
            IvRecv.TabIndex = 3;
            IvRecv.UseCompatibleStateImageBehavior = false;
            IvRecv.View = View.Details;
            // 
            // 序号1
            // 
            序号1.Text = "序号";
            序号1.Width = 50;
            // 
            // 信息位1
            // 
            信息位1.Text = "信息位";
            信息位1.Width = 120;
            // 
            // 校验位1
            // 
            校验位1.Text = "校验位";
            // 
            // 计算结果1
            // 
            计算结果1.Text = "计算结果（原/现）";
            计算结果1.Width = 80;
            // 
            // 计数1
            // 
            计数1.Text = "计数";
            计数1.Width = 100;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(391, 328);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(111, 32);
            btnCheck.TabIndex = 2;
            btnCheck.Text = "检验";
            btnCheck.Click += btnCheck_Click_1;
            // 
            // IbIResult
            // 
            IbIResult.AutoSize = true;
            IbIResult.Location = new Point(347, 368);
            IbIResult.Name = "IbIResult";
            IbIResult.Size = new Size(69, 20);
            IbIResult.TabIndex = 1;
            IbIResult.Text = "结果显示";
            IbIResult.Click += IbIResult_Click;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Size = new Size(242, 0);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "奇偶校验";
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Size = new Size(242, 0);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "CRC";
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(242, 0);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "海明校验";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(360, 9);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 9;
            label2.Text = "接收数据";
            // 
            // btnOpenCRC
            // 
            btnOpenCRC.Location = new Point(530, 330);
            btnOpenCRC.Name = "btnOpenCRC";
            btnOpenCRC.Size = new Size(94, 29);
            btnOpenCRC.TabIndex = 10;
            btnOpenCRC.Text = "crc";
            btnOpenCRC.UseVisualStyleBackColor = true;
            // 
            // btnOpenHamming
            // 
            btnOpenHamming.Location = new Point(659, 328);
            btnOpenHamming.Name = "btnOpenHamming";
            btnOpenHamming.Size = new Size(94, 29);
            btnOpenHamming.TabIndex = 11;
            btnOpenHamming.Text = "海明码校验";
            btnOpenHamming.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            ClientSize = new Size(800, 450);
            Controls.Add(btnOpenHamming);
            Controls.Add(btnOpenCRC);
            Controls.Add(label2);
            Controls.Add(IbIResult);
            Controls.Add(btnCheck);
            Controls.Add(IvRecv);
            Controls.Add(btnInjectError);
            Controls.Add(Ivsend);
            Controls.Add(label1);
            Controls.Add(btnGenerateData);
            Name = "Form1";
            Text = "数据校验实验";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGenerateData;
        private Label label1;
        private ListView Ivsend;
        private ColumnHeader 序号;
        private ColumnHeader 信息位;
        private ColumnHeader 校验位;
        private Button btnInjectError;

        private ListView IvRecv;
        private ColumnHeader 序号1;
        private ColumnHeader 信息位1;
        private ColumnHeader 校验位1;
        private ColumnHeader 计算结果1;
        private ColumnHeader 计数1;

        private Button btnCheck;
        private Label IbIResult;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private Label label2;
        private Button btnOpenCRC;
        private Button btnOpenHamming;
    }

    

}