using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic; 
using System.Linq;
using RFID_1; // 假设 Form5 和 Form6 也在这个命名空间下
// ... 其他 using
namespace RFID_1
{
    public partial class Form1 : Form
    {
        private List<string> originalDataList = new List<string>();
        private List<string> sendDataList = new List<string>();
        private List<string> receivedDataList = new List<string>();

        private int currentMode = 0;
        private const int DATA_COUNT = 100;
        private const int DATA_BITS = 8;
        private Random random = new Random();


        public Form1()
        {
            InitializeComponent();
            // **事件绑定 (如果设计器没有自动生成，可以在这里手动绑定)**
            btnGenerateData.Click += btnGenerateData_Click;
            btnInjectError.Click += btnInjectError_Click;
            btnCheck.Click += btnCheck_Click;
            btnOpenCRC.Click += btnOpenCRC_Click;       // 绑定到 CRC 按钮
            btnOpenHamming.Click += btnOpenHamming_Click; // 绑定到 海明码 按钮

            // 初始化时设置控件文本和状态
            this.Text = "数据校验实验 - 奇偶校验模式";
           
            AdjustListViewColumns(currentMode);
            IbIResult.Text = "请点击 '产生发送数据' 开始实验。";
        }
        private void btnOpenCRC_Click(object sender, EventArgs e)
        {
            // 创建 Form5 (CRC) 的实例
            Form5 crcForm = new Form5();
            // 显示 Form5
            crcForm.Show();
            // 如果你想隐藏 Form1，可以使用 this.Hide();
            // 但通常在主界面跳转时选择 Show()
        }

        private void btnOpenHamming_Click(object sender, EventArgs e)
        {
            // 创建 Form6 (海明码) 的实例
            Form6 hammingForm = new Form6();
            // 显示 Form6
            hammingForm.Show();
        }
        private string GenerateRandomBinaryString(int length)
        {
            string s = "";
            for (int i = 0; i < length; i++)
            {
                s += random.Next(2).ToString(); // 生成 '0' 或 '1'
            }
            return s;
        }
        private string CalculateParity(string data)
        {
            int count = 0;
            foreach (char bit in data)
            {
                if (bit == '1') count++;
            }
            return (count % 2 == 0) ? "0" : "1";
        }

        private void AdjustListViewColumns(int mode)
        {
            // 奇偶校验
            if (mode == 0)
            {
                Ivsend.Columns[2].Text = "校验位(1位)";
                Ivsend.Columns[2].Width = 80;
                IvRecv.Columns[2].Width = 60;
                IvRecv.Columns[3].Width = 80;
                IvRecv.Columns[4].Width = 80;
            }
            

            else if (mode == 1)
            {
                
                Ivsend.Columns[2].Width = 120;
                IvRecv.Columns[2].Width = 80;
                IvRecv.Columns[3].Width = 100;
                IvRecv.Columns[4].Width = 100;
            }
            // 海明校验
            else if (mode == 2)
            {
                Ivsend.Columns[2].Text = "校验位(4位)";
                Ivsend.Columns[2].Width = 120;
                IvRecv.Columns[2].Width = 80;
                IvRecv.Columns[3].Width = 100;
                IvRecv.Columns[4].Width = 100;
            }
        }

        // 辅助函数：注入随机错误
        private string InjectRandomError(string data, int numErrors)
        {
            char[] bits = data.ToCharArray();
            HashSet<int> positions = new HashSet<int>();

            while (positions.Count < numErrors)
            {
                positions.Add(random.Next(bits.Length));
            }

            foreach (int pos in positions)
            {
                bits[pos] = (bits[pos] == '0' ? '1' : '0');
            }

            return new string(bits);
        }
      
        private void IvRecv_SelectedIndexChanged(object sender, EventArgs e)
        {// 如果没有选中任何项，则退出
            if (IvRecv.SelectedItems.Count == 0) return;

            // 获取选中的第一项
            ListViewItem selectedItem = IvRecv.SelectedItems[0];

            string index = selectedItem.SubItems[0].Text;
            string infoRecv = selectedItem.SubItems[1].Text;
            string checkRecv = selectedItem.SubItems[2].Text;
            string result = selectedItem.SubItems[4].Text; // 传输结果（✅正确, ❌漏检等）

            // 从原始发送数据列表中获取对应的数据进行对比 (假设 IvRecv 和 Ivsend 序号一致)
            string originalData = sendDataList[int.Parse(index) - 1];
            string originalInfo = originalData.Substring(0, DATA_BITS);

            string detail = $"【接收端】序号 {index}，状态：**{result}**\n";
            detail += $"接收信息位: {infoRecv}\n";
            detail += $"原始信息位: {originalInfo}\n";

            // 如果接收到的数据与原始数据不同，提示有实际错误
            if (originalData != (infoRecv + checkRecv))
            {
                detail += $"⚠️ 实际有错误发生。";
            }
            else
            {
                detail += $"✅ 实际传输无误。";
            }

            IbIResult.Text = detail;

        }

        private void btnCheck_Click(object sender, EventArgs e) // 模拟接收方对接收的数据进行校验
        {
            if (receivedDataList.Count == 0)
            {
                IbIResult.Text = "请先注入干扰！";
                return;
            }

            int correctTransmitCount = 0;
            int detectedErrorCount = 0;
            int undetectedErrorCount = 0;
            int falsePositiveCount = 0;

            for (int i = 0; i < DATA_COUNT; i++)
            {
                string receivedData = receivedDataList[i];
                string originalFullData = sendDataList[i];

                string calculatedResult = "N/A";
                bool errorDetected = false;

                // --- 奇偶校验逻辑 ---
                if (currentMode == 0)
                {
                    int checkBitLength = 1; // 奇偶校验位长度为1
                    string dataPart = receivedData.Substring(0, DATA_BITS);
                    string receivedParity = receivedData.Substring(DATA_BITS, checkBitLength);

                    string recalculatedParity = CalculateParity(dataPart);

                    errorDetected = (recalculatedParity != receivedParity);
                    calculatedResult = $"{receivedParity}/{recalculatedParity}";
                }
                // --- CRC 和 海明码待实现 ---
                else
                {
                    calculatedResult = "N/A";
                }

                // --- 统计 ---
                bool actualError = (receivedData != originalFullData);

                string resultText = "";

                if (!actualError && !errorDetected)
                {
                    resultText = "✅ 正确";
                    correctTransmitCount++;
                }
                else if (actualError && errorDetected)
                {
                    resultText = "⚠️ 检出错误";
                    detectedErrorCount++;
                }
                else if (actualError && !errorDetected)
                {
                    resultText = "❌ 漏检";
                    undetectedErrorCount++;
                }
                else if (!actualError && errorDetected)
                {
                    resultText = "❓ 误判";
                    falsePositiveCount++;
                }

                // 更新 IvRecv 列表项
                var item = IvRecv.Items[i];
                item.SubItems[3].Text = calculatedResult;
                item.SubItems[4].Text = resultText;

                // 可视化高亮
                item.BackColor = Color.White;
                if (resultText.Contains("检出错误")) item.BackColor = Color.LightYellow;
                else if (resultText.Contains("漏检")) item.BackColor = Color.LightCoral;
                else if (resultText.Contains("误判")) item.BackColor = Color.LightBlue;
            }

            // 统计显示
            double transmitAccuracy = (double)correctTransmitCount / DATA_COUNT * 100.0;

            string finalResult = $"**【 实验结果】**\n" +
                                 $"实际无错且检测正确: {correctTransmitCount} 个\n" +
                                 $"实际有错且被检出: {detectedErrorCount} 个\n" +
                                 $"实际有错但【漏检】: {undetectedErrorCount} 个\n" +
                                 $"实际无错但【误判】: {falsePositiveCount} 个\n" +
                                 $"**传输正确率 (无错)**: **{transmitAccuracy:F2}%**";

            IbIResult.Text = finalResult;
        }
        private void btnGenerateData_Click(object sender, EventArgs e)
        {
            originalDataList.Clear();
            sendDataList.Clear();
            Ivsend.Items.Clear();
            IvRecv.Items.Clear();

            AdjustListViewColumns(currentMode); // 每次生成前更新列宽

            for (int i = 0; i < DATA_COUNT; i++)
            {
                string infoBits = GenerateRandomBinaryString(DATA_BITS);
                originalDataList.Add(infoBits);

                string checkBits = "";

                if (currentMode == 0) // 奇偶校验
                {
                    checkBits = CalculateParity(infoBits);
                }
                

                string sendData = infoBits + checkBits;
                sendDataList.Add(sendData);

                var item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(infoBits);
                item.SubItems.Add(checkBits);
                Ivsend.Items.Add(item);
            }

            IbIResult.Text = "数据已生成，请点击 '模拟干扰'。";
        }
       
        private void btnInjectError_Click(object sender, EventArgs e) // 模拟数据传输中的干扰
        {
            if (sendDataList.Count == 0)
            {
                IbIResult.Text = "请先产生发送数据！";
                return;
            }
            receivedDataList.Clear();
            IvRecv.Items.Clear();

            // 随机选择要干扰的数据包数量 (现在增加到 40% 到 70% 以降低正确率)
            int minError = DATA_COUNT * 4 / 10;
            int maxError = DATA_COUNT * 7 / 10;
            int errorCount = random.Next(minError, maxError + 1); // 增加干扰包的比例 

            HashSet<int> errorIndices = new HashSet<int>();
            while (errorIndices.Count < errorCount)
            {
                errorIndices.Add(random.Next(DATA_COUNT));
            }

            int checkBitLength = sendDataList[0].Length - DATA_BITS;
            for (int i = 0; i < DATA_COUNT; i++)
            {
                string data = sendDataList[i];

                if (errorIndices.Contains(i))
                {
                    // --- 调整奇偶校验的错误注入逻辑 ---
                    if (currentMode == 0)
                    {
                        // 奇偶校验模式下，随机选择注入 1 位错误 (可检测) 或 2 位错误 (不可检测/漏检)
                        // 约 50% 的几率注入 2 位错误，以制造大量漏检，将正确率降至 50% 左右。
                        int numErrors = random.Next(100) < 50 ? 2 : 1;
                        data = InjectRandomError(data, numErrors); // 调用注入随机错误辅助函数 [cite: 290]
                    }
                    else // 其他模式 (CRC, 海明) 保持原有多位错误模拟
                    {
                        int numErrors = random.Next(1, 4); // 随机注入 1 到 3 位错误 [cite: 289]
                        data = InjectRandomError(data, numErrors);
                    }
                }

                receivedDataList.Add(data);
                var item = new ListViewItem((i + 1).ToString());
                string infoBitsRecv = data.Substring(0, DATA_BITS);
                string checkBitsRecv = data.Substring(DATA_BITS, checkBitLength);
                item.SubItems.Add(infoBitsRecv);
                item.SubItems.Add(checkBitsRecv);
                item.SubItems.Add("");
                item.SubItems.Add("");
                IvRecv.Items.Add(item);
            }
            IbIResult.Text = $"已向 {errorIndices.Count} 个数据包随机注入干扰。请点击 '检验'。"; // [cite: 302]
        }
        private void Ivsend_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 如果没有选中任何项，则退出
            if (Ivsend.SelectedItems.Count == 0) return;

            // 获取选中的第一项
            ListViewItem selectedItem = Ivsend.SelectedItems[0];

            string index = selectedItem.SubItems[0].Text;
            string info = selectedItem.SubItems[1].Text;
            string check = selectedItem.SubItems[2].Text;

            IbIResult.Text = $"【发送端】序号 {index}：\n信息位: {info}\n校验位: {check}";
        }

        private void btnCheck_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void IbIResult_Click(object sender, EventArgs e)
        {

        }
        
    }
}