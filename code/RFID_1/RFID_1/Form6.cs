using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RFID_1
{
    public partial class Form6 : Form
    {
        // 存储输入的数据位数 m
        private int dataBits = 0;
        // 存储计算出的校验位位数 r
        private int parityBits = 0;
        // 存储原始输入数据串
        private string originalData = "";

        // 用于生成随机数 (包括随机错误)
        private readonly Random random = new Random();

        public Form6()
        {
            InitializeComponent();

            // --- 控件初始化和状态设置 ---

            // 清除内置默认数字
            textBox1.Clear(); // 输入位数
            textBox3.Clear(); // 输入您的数据

            // 设置只读状态
            textBox2.ReadOnly = true;  // 计算出的校验位位数 r
            textBox4.ReadOnly = true;  // 发送的数据 (海明码)
            textBox5.ReadOnly = true;  // 错误位数 (结果)
            textBox6.ReadOnly = true;  // **修改点: 接收的数据改为只读，由程序自动生成**
            textBox7.ReadOnly = true;  // 是否错误 (结果)
            textBox8.ReadOnly = true;  // 校验位 (发送前计算)
            textBox9.ReadOnly = true;  // 校验位 (接收后重新计算)

            // 绑定按钮点击事件
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
            button4.Click += button4_Click;
        }

        // --- 海明码计算逻辑方法 (保持不变) ---

        /// <summary>
        /// 根据数据位长度m，计算所需的校验位数量r。满足不等式: 2^r >= m + r + 1
        /// </summary>
        private int CalculateParityBits(int dataBits)
        {
            int r = 0;
            while (Math.Pow(2, r) < dataBits + r + 1)
            {
                r++;
            }
            return r;
        }

        /// <summary>
        /// 编码: 生成带有校验位的完整海明码
        /// </summary>
        private (string encodedData, string parityBits) Encode(string data, int r)
        {
            int m = data.Length;
            int n = m + r; // 总位数

            char[] fullData = new char[n + 1];

            int dataIndex = 0;
            for (int i = 1; i <= n; i++)
            {
                if ((i & (i - 1)) == 0)
                {
                    fullData[i] = 'p';
                }
                else
                {
                    fullData[i] = data[dataIndex++];
                }
            }

            StringBuilder parityBitsBuilder = new StringBuilder();
            for (int i = 0; i < r; i++)
            {
                int parityPosition = (int)Math.Pow(2, i);
                int parityValue = 0;
                for (int j = 1; j <= n; j++)
                {
                    if ((j & parityPosition) != 0)
                    {
                        if (fullData[j] == '1' && j != parityPosition)
                        {
                            parityValue ^= 1;
                        }
                    }
                }

                fullData[parityPosition] = (char)('0' + parityValue);
                parityBitsBuilder.Insert(0, (char)('0' + parityValue));
            }

            string encodedData = new string(fullData.Skip(1).ToArray());
            return (encodedData, parityBitsBuilder.ToString());
        }

        /// <summary>
        /// 解码: 检测和定位错误
        /// </summary>
        private (bool isError, int errorPosition, string syndrome) Decode(string receivedData)
        {
            int n = receivedData.Length;
            int r = 0;
            while (Math.Pow(2, r) <= n)
            {
                r++;
            }

            char[] fullData = (' ' + receivedData).ToArray();
            int errorPosition = 0;
            StringBuilder syndromeBuilder = new StringBuilder();

            for (int i = 0; i < r; i++)
            {
                int parityPosition = (int)Math.Pow(2, i);
                int parityValue = 0;

                for (int j = 1; j <= n; j++)
                {
                    if ((j & parityPosition) != 0)
                    {
                        if (fullData[j] == '1')
                        {
                            parityValue ^= 1;
                        }
                    }
                }

                if (parityValue == 1)
                {
                    errorPosition += parityPosition;
                    syndromeBuilder.Insert(0, '1');
                }
                else
                {
                    syndromeBuilder.Insert(0, '0');
                }
            }

            bool isError = errorPosition != 0;
            string syndrome = syndromeBuilder.ToString();

            return (isError, errorPosition, syndrome);
        }

        // --- 窗体事件处理方法 ---

        /// <summary>
        /// 确定 (输入位数) - button1
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out dataBits) && dataBits > 0)
            {
                parityBits = CalculateParityBits(dataBits);
                textBox2.Text = parityBits.ToString();
            }
            else
            {
                MessageBox.Show("请输入有效的正整数数据位数。", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataBits = 0;
                parityBits = 0;
                textBox2.Clear();
            }
        }

        /// <summary>
        /// 确定 (输入您的数据) - button2
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            originalData = textBox3.Text.Trim();

            if (dataBits == 0)
            {
                MessageBox.Show("请先确定数据位数。", "操作提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (originalData.Length != dataBits)
            {
                MessageBox.Show($"数据位数应为 {dataBits} 位。", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(originalData, "^[01]+$"))
            {
                MessageBox.Show("数据内容必须是二进制（0和1）。", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("数据输入成功。", "操作提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// 计算校验位并发送 - button3 (自动生成接收数据，有 50% 概率引入错误)
        /// </summary>
        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(originalData) || dataBits == 0)
            {
                MessageBox.Show("请先输入并确定原始数据和数据位数。", "操作提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 1. 执行编码，得到发送数据
            (string encodedData, string parityBitsStr) = Encode(originalData, parityBits);

            // 2. 显示发送数据和校验位
            textBox4.Text = encodedData;
            textBox8.Text = parityBitsStr;

            // 清除上次结果
            textBox7.Clear();
            textBox5.Clear();
            textBox9.Clear();

            // 3. **核心修改：** 自动生成接收数据 (textBox6)

            string receivedData = encodedData;
            bool errorIntroduced = false;

            // 随机数 0 或 1，控制 50% 错误率
            if (random.Next(2) == 1)
            {
                // 引入单比特错误
                int n = encodedData.Length;
                // 随机选择一个错误位置 (1-based index)
                int errorIndex = random.Next(1, n + 1);

                char[] dataChars = encodedData.ToArray();

                // 翻转该位的比特
                dataChars[errorIndex - 1] = dataChars[errorIndex - 1] == '0' ? '1' : '0';
                receivedData = new string(dataChars);
                errorIntroduced = true;
            }

            // 4. 显示自动生成的接收数据
            textBox6.Text = receivedData;

            if (errorIntroduced)
            {
                MessageBox.Show("海明码已发送。传输过程中发生了一个随机错误，请点击【接收数据】进行校验。", "发送完成 (含错误)", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("海明码已发送。数据无损到达接收端，请点击【接收数据】进行校验。", "发送完成 (无错误)", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// 接收数据 - button4 (手动点击后进行校验)
        /// </summary>

        private void button4_Click(object sender, EventArgs e) // 接收数据并校验
        {
            // 确保数据已发送
            if (string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("请先完成海明码编码和模拟发送！", "提示");
                return;
            }

            // 1. 获取接收到的数据（这里我们假设接收到的数据就是上一步注入干扰后的数据）
            // 注意：如果你的程序中是用户手动输入接收数据，则应从用户输入框获取。
            // 假设 receivedData 已经由 button3_Click 模拟干扰后存储或显示在 textBox6 中。
            string receivedData = textBox6.Text;

            if (string.IsNullOrEmpty(receivedData))
            {
                MessageBox.Show("接收数据为空，请先模拟发送并注入干扰。", "提示");
                return;
            }

            // 2. 调用 Decode 方法进行检测（获取 Sybdrome, 错误标志和位置）
            // Decode 方法基于海明码的校验矩阵计算 Sybdrome (S)
            (bool isError, int errorPosition, string syndrome) = Decode(receivedData);

            // 3. 结果显示（移除纠错逻辑）
            textBox9.Text = syndrome; // 接收到数据后计算的校验位/Syndrome

            if (isError)
            {
                // 发生错误，只检测，不纠正
                textBox7.Text = "F"; // 是否错误
                textBox5.Text = errorPosition.ToString(); // 错误位数 (即错误所在的位置序号)

                string correctionMessage = "";
                if (errorPosition > 0 && errorPosition <= receivedData.Length)
                {
                    // 只是提示发现单比特错误并指出位置，不再执行 correctedData[errorPosition - 1] = ... 的纠正操作。
                    correctionMessage = $"检测到错误！Syndrome 为 {syndrome}，指示错误位置在第 {errorPosition} 位。数据已标记为错误，**未自动纠正**。";
                }
                else
                {
                    // 多位错误或无法纠正的错误
                    correctionMessage = $"检测到错误！Syndrome 为 {syndrome}，指示错误位置代码 {errorPosition}。这可能是多位错误，数据已标记为错误，**未自动纠正**。";
                }

                // **关键点：不将纠正后的数据显示回接收框 (textBox6) **
                MessageBox.Show(correctionMessage, "错误检测（已禁用纠正）", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // 无错误
                textBox7.Text = "T"; // 是否错误
                textBox5.Text = "0"; // 错误位数 (即错误所在的位置序号)
                MessageBox.Show("数据接收正确，Syndrome 为 0。", "错误检测", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}