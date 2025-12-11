using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RFID_1
{
    public partial class Form5 : Form
    {
        // 用户输入的参数
        private int dataBitLength = 0; // a: 数据信息位长度
        private string generatorPolynomialStr = ""; // 生成多项式的二进制字符串 (例如 "10011")
        private int crcBitLength = 0; // r: 校验码长度 (G(x)的最高幂次)

        // 存储 100 个数据包的列表
        // DataToSend: 原始信息位 + 校验码
        // DataReceived: DataToSend 经过模拟干扰后的数据
        private List<string> dataToSendList = new List<string>();
        private List<string> dataReceivedList = new List<string>();

        // 统计结果
        private int totalPackages = 100; 

        public Form5()
        {
            InitializeComponent(); 
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button1.Click += button1_Click; // 确定数据位数
            button2.Click += button2_Click; // 确定生成式子
            button3.Click += button3_Click; // 产生数据
            button4.Click += button4_Click; // 模拟干扰+发送
            button5.Click += button5_Click; // 校验
        }
       
        private string CalculateCRC(string data, string generator)
        {
            int generatorLength = generator.Length;

            // 创建一个可变的 StringBuilder 存储被除数，便于操作
            StringBuilder dividend = new StringBuilder(data);

            // 循环直到被除数的当前最高位 i 无法再容纳整个生成多项式
            // 循环边界 i < data.Length - generatorLength + 1
            // 即 i <= data.Length - generatorLength
            for (int i = 0; i <= data.Length - generatorLength; i++)
            {
                // 只有当当前位是 '1' 时才进行 XOR
                if (dividend[i] == '1')
                {
                    // 对 generatorLength 范围内的位进行 XOR
                    for (int j = 0; j < generatorLength; j++)
                    {
                        // dividend[i+j] ^= generator[j] 的逻辑
                        // Get the bit from the generator (G(x))
                        char gBit = generator[j];
                        // Get the bit from the current dividend
                        char dBit = dividend[i + j];

                        // XOR operation: 0^0=0, 1^1=0, 0^1=1, 1^0=1
                        if (dBit == gBit)
                        {
                            dividend[i + j] = '0';
                        }
                        else
                        {
                            dividend[i + j] = '1';
                        }
                    }
                }
            }

            // 余数是最后 crcBitLength 位的字符 (长度 r = N - 1)
            // data.Length - crcBitLength 是余数开始的索引
            // substring(startIndex, length)
            // 这里的 crcBitLength 已经由 button2_Click 确定为 G(x)长度 - 1
            return dividend.ToString().Substring(data.Length - crcBitLength, crcBitLength);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int length) && length > 0)
            {
                dataBitLength = length;
                // 可以给用户一个提示，或启用下一步的控件
                MessageBox.Show($"数据位数已确定为 {dataBitLength} 位。", "成功");
            }
            else
            {
                MessageBox.Show("请输入有效的正整数作为数据位数。", "错误");
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string poly = textBox2.Text.Trim();
            // 检查是否为合法的二进制串，且最高位必须是 1
            if (!string.IsNullOrEmpty(poly) && System.Text.RegularExpressions.Regex.IsMatch(poly, "^1[01]*$"))
            {
                generatorPolynomialStr = poly;
                // CRC 校验码长度 r = G(x)的长度 - 1
                crcBitLength = poly.Length - 1;
                MessageBox.Show($"生成多项式已确定，校验位长度 r = {crcBitLength} 位。", "成功");

                // 启用“产生数据”按钮
                button3.Enabled = true;
            }
            else
            {
                MessageBox.Show("请输入一个以 '1' 开头的有效二进制串（如 10011）。", "错误");
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataBitLength <= 0 || crcBitLength <= 0)
            {
                MessageBox.Show("请先确定数据位数和生成式子。", "错误");
                return;
            }

            dataToSendList.Clear();
            listView1.Items.Clear();
            Random rand = new Random();

            for (int i = 0; i < totalPackages; i++)
            {
                // 1. 随机生成信息位 M (dataBitLength 位)
                string infoBits = "";
                for (int j = 0; j < dataBitLength; j++)
                {
                    infoBits += rand.Next(2); // 0 或 1
                }

                // 2. 构造被除数：M 后面添加 r 个 0 (r = crcBitLength)
                string paddedData = infoBits + new string('0', crcBitLength);

                // 3. 计算 CRC 校验码 (余数)
                string remainder = CalculateCRC(paddedData, generatorPolynomialStr);

                // 4. 组成发送数据帧 T
                string transmissionFrame = infoBits + remainder;
                dataToSendList.Add(transmissionFrame);

                // 5. 显示在左侧列表 (listView1)
                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(infoBits);  // 信息位
                item.SubItems.Add(remainder); // 校验位
                listView1.Items.Add(item);
            }

            button4.Enabled = true; // 启用下一步
            MessageBox.Show($"已成功产生 {totalPackages} 个数据帧，等待模拟干扰。", "完成");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataReceivedList.Clear();
            Random rand = new Random();
            int frameLength = dataBitLength + crcBitLength;

            for (int i = 0; i < totalPackages; i++)
            {
                string originalFrame = dataToSendList[i];
                string receivedFrame = originalFrame;

                // 假设随机 20% 的数据包发生干扰
                if (rand.NextDouble() < 0.60)
                {
                    // 模拟干扰：随机翻转 1 到 3 个位
                    int errorBitsCount = rand.Next(1, 4);
                    char[] tempFrame = originalFrame.ToCharArray();

                    for (int k = 0; k < errorBitsCount; k++)
                    {
                        // 随机选择一个位置翻转
                        int errorPosition = rand.Next(frameLength);
                        tempFrame[errorPosition] = (tempFrame[errorPosition] == '0') ? '1' : '0';
                    }
                    receivedFrame = new string(tempFrame);
                }

                dataReceivedList.Add(receivedFrame);

                // 此时可以将接收到的数据（包含干扰）显示在右侧的 listView2
                // 为了后续校验的清晰，可以先不显示结果位
                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(receivedFrame.Substring(0, dataBitLength)); // 接收信息位
                item.SubItems.Add(receivedFrame.Substring(dataBitLength));    // 接收校验位
                                                                              // 这里的 '计算结果' 列可以留空，留给 Button5 填充
                listView2.Items.Add(item);
            }

            button5.Enabled = true; // 启用下一步
            MessageBox.Show("模拟干扰和数据发送已完成，数据已到达接收端，等待校验。", "完成");
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (dataReceivedList.Count == 0)
            {
                MessageBox.Show("请先完成数据产生和模拟发送。", "错误");
                return;
            }

            int correctCount = 0; // 校验通过的数量
            int errorDetectedCount = 0; // 校验未通过的数量
            int frameLength = dataBitLength + crcBitLength;

            // 清空右侧列表 (ListView2) 的现有内容，准备显示校验结果
            listView2.Items.Clear();

            for (int i = 0; i < totalPackages; i++)
            {
                string receivedFrame = dataReceivedList[i];

                // 1. 进行模 2 除法 (使用整个接收到的数据帧 T')
                // 注意：这里不需要补 0，因为整个帧已经包含了校验码
                string remainder = CalculateCRC(receivedFrame, generatorPolynomialStr);

                // 2. 判断校验结果
                bool checkPassed = remainder.All(c => c == '0');
                string resultStr = checkPassed ? "正确 (余数 0)" : "错误 (余数非 0)";

                if (checkPassed)
                {
                    correctCount++;
                }
                else
                {
                    errorDetectedCount++;
                }

                // 3. 更新右侧列表 (listView2) 的显示
                ListViewItem item = new ListViewItem((i + 1).ToString()); // 序号
                item.SubItems.Add(resultStr); // 计算结果
                item.SubItems.Add(receivedFrame.Substring(0, dataBitLength)); // 信息位
                item.SubItems.Add(receivedFrame.Substring(dataBitLength));    // 校验位
                item.SubItems.Add(remainder); // 计数 (可显示余数)
                listView2.Items.Add(item);
            }

            // 4. 计算并显示最终统计结果
            double accuracy = (double)correctCount / totalPackages * 100.0;
            string resultText = $"总包数：{totalPackages} 个\n" +
                                $"校验通过数：{correctCount} 个\n" +
                                $"校验失败数：{errorDetectedCount} 个\n" +
                                $"**正确率 (校验通过率)：{accuracy:F2}%**";

            label3.Text = resultText; // 将结果输出到 Label3
        }
        private void label1_Click(object sender, EventArgs e) { }
        private void listView2_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
