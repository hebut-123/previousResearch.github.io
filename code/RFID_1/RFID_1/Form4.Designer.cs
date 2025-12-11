using System.Diagnostics;

namespace RFID_1
{
    
    partial class Form4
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

        private void InitializeComponent()
        {
            btnGenerateData = new Button();
            label1 = new Label();
            Ivsend = new ListView();
            序号 = new ColumnHeader();
            信息位 = new ColumnHeader();
            校验位 = new ColumnHeader();
            txtKey = new TextBox();
            btnInjectError = new Button();
            IvRecv = new ListView();
            序号1 = new ColumnHeader();
            信息位1 = new ColumnHeader();
            校验位1 = new ColumnHeader();
            计算结果1 = new ColumnHeader();
            计数1 = new ColumnHeader();
            btnCheck = new Button();
            IbIResult = new Label();
            tabMode = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            button1 = new Button();
            tabMode.SuspendLayout();

            // 
            // btnGenerateData
            // 
            btnGenerateData.Location = new Point(32, 330);
            btnGenerateData.Name = "btnGenerateData";
            btnGenerateData.Size = new Size(150, 29);
            btnGenerateData.TabIndex = 8;
            btnGenerateData.Text = "产生发送数据";
            btnGenerateData.UseVisualStyleBackColor = true;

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
            Ivsend.Columns.AddRange(new ColumnHeader[] { 序号, 信息位, 校验位 });
            Ivsend.FullRowSelect = true;
            Ivsend.GridLines = true;
            Ivsend.Location = new Point(32, 32);
            Ivsend.Name = "Ivsend";
            Ivsend.Size = new Size(295, 259);
            Ivsend.TabIndex = 6;
            Ivsend.UseCompatibleStateImageBehavior = false;
            Ivsend.View = View.Details;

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
            // txtKey
            // 
            txtKey.Location = new Point(32, 297);
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(315, 27);
            txtKey.TabIndex = 5;
            txtKey.Text = "1";
            // 
            // btnInjectError
            // 
            btnInjectError.Location = new Point(201, 330);
            btnInjectError.Name = "btnInjectError";
            btnInjectError.Size = new Size(108, 32);
            btnInjectError.TabIndex = 4;
            btnInjectError.Text = "模拟干扰";
            // 
            // IvRecv
            // 
            IvRecv.Columns.AddRange(new ColumnHeader[] { 序号1, 信息位1, 校验位1, 计算结果1, 计数1 });
            IvRecv.FullRowSelect = true;
            IvRecv.GridLines = true;
            IvRecv.Location = new Point(360, 32);
            IvRecv.Name = "IvRecv";
            IvRecv.Size = new Size(372, 259);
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
            计算结果1.Text = "计算结果";
            计算结果1.Width = 80;
            // 
            // 计数1
            // 
            计数1.Text = "计数";
            计数1.Width = 50;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(384, 297);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(111, 32);
            btnCheck.TabIndex = 2;
            btnCheck.Text = "检验";

            // 
            // IbIResult
            // 
            IbIResult.AutoSize = true;
            IbIResult.Location = new Point(347, 368);
            IbIResult.Name = "IbIResult";
            IbIResult.Size = new Size(69, 20);
            IbIResult.TabIndex = 1;
            IbIResult.Text = "结果显示";
            // 
            // tabMode
            // 
            tabMode.Controls.Add(tabPage1);
            tabMode.Controls.Add(tabPage2);
            tabMode.Controls.Add(tabPage3);
            tabMode.Location = new Point(496, 339);
            tabMode.Name = "tabMode";
            tabMode.SelectedIndex = 0;
            tabMode.Size = new Size(250, 29);
            tabMode.TabIndex = 0;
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
            // button1
            // 
            button1.Location = new Point(500, 304);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 9;
            button1.Text = "CRC";
            button1.UseVisualStyleBackColor = true;

            // 
            // Form1
            // 

        }

        #endregion

        private Button btnGenerateData;
        private Label label1;
        private ListView Ivsend;
        private ColumnHeader 序号;
        private ColumnHeader 信息位;
        private ColumnHeader 校验位;

        private TextBox txtKey;
        private Button btnInjectError;

        private ListView IvRecv;
        private ColumnHeader 序号1;
        private ColumnHeader 信息位1;
        private ColumnHeader 校验位1;
        private ColumnHeader 计算结果1;
        private ColumnHeader 计数1;

        private Button btnCheck;
        private Label IbIResult;

        private TabControl tabMode;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private Button button1;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        

        #endregion
    }
}