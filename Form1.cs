using System.Buffers;
using System.ComponentModel;
using System.Globalization;
using System.Reflection.Emit;

namespace Calculation
{
    public partial class Form1 : Form
    {
        private string Operator = "";
        private string Operand1 = "";
        private string Operand2 = "";
        private decimal CalcResult = 0;
        private bool bCalcReset = false;
        private bool bEqualPressed = false;
        private string strWarningZerodiv = "0으로 나눌 수 없습니다.";
        private List<decimal> memoryList = new List<decimal>();


        public Form1()
        {
            InitializeComponent();
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            NormalizeDisplayNumber();

            if (Operator == "")
            {
                bCalcReset = true;
                bEqualPressed = true;
                return;
            }

            if (!bEqualPressed)
            {
                Operand2 = calcResult.Text;
            }

            string prevOperand1 = Operand1;
            CalcResult = Calculation(Operator);
            if(isZerodivision())
            {
                return;
            }
            calcResult.Text = CalcResult.ToString();
            operatingPrintLabel.Text = $"{prevOperand1} {Operator} {Operand2} =";
            Operand1 = calcResult.Text;
            bEqualPressed = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            calcResult.Text = "0";

        }
        private void btnSign_Click(object sender, EventArgs e)
        {
            calcResult.Text = (decimal.Parse(calcResult.Text) * -1).ToString();
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (calcResult.Text.IndexOf(".") == -1)
            {
                if (calcResult.Text != "")
                {
                    calcResult.Text += ".";
                    return;
                }

            }
            return;
        }
        private void btnPercent_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(calcResult.Text, out decimal currentValue))
            {
                return;
            }

            decimal percentResult;
            switch (Operator)
            {
                case "+":
                case "-":
                    if (!decimal.TryParse(Operand1, out decimal baseValue))
                    {
                        return;
                    }
                    percentResult = baseValue * (currentValue / 100);
                    break;
                case "×":
                case "÷":
                    percentResult = currentValue / 100;
                    break;
                default:
                    percentResult = 0;
                    break;
            }

            Operand2 = percentResult.ToString();
            calcResult.Text = Operand2;
            bCalcReset = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string rawText = calcResult.Text.Replace(",", "");
            if (rawText.Length <= 1 || (rawText.Length == 2 && rawText.StartsWith("-")))
            {
                calcResult.Text = "0";
                return;
            }

            calcResult.Text = FormatNumberWithCommas(rawText.Remove(rawText.Length - 1));
        }

        private static string FormatNumberWithCommas(string rawText)
        {
            if (string.IsNullOrEmpty(rawText))
            {
                return rawText;
            }

            string sign = "";
            if (rawText.StartsWith("-"))
            {
                sign = "-";
                rawText = rawText.Substring(1);
            }

            int dotIndex = rawText.IndexOf('.');
            string intPart = dotIndex >= 0 ? rawText.Substring(0, dotIndex) : rawText;
            string fracPart = dotIndex >= 0 ? rawText.Substring(dotIndex) : "";

            if (decimal.TryParse(intPart, NumberStyles.None, CultureInfo.InvariantCulture, out decimal intValue))
            {
                intPart = intValue.ToString("N0", CultureInfo.InvariantCulture);
            }

            return sign + intPart + fracPart;
        }

        public void LabelPrint(string text)
        {
            if (bEqualPressed)
            {
                Operator = "";
                Operand1 = "";
                Operand2 = "";
                bEqualPressed = false;
                operatingPrintLabel.Text = "";
            }

            if (bCalcReset == true)
            {
                calcResult.Text = "";
                bCalcReset = false;
            }

            string rawText = calcResult.Text.Replace(",", "");
            if ((rawText.IndexOf("0") == 0) && (rawText.IndexOf(".") == -1) || isZerodivision())
            {
                rawText = "";
            }

            rawText += text;
            if (rawText.Length > 16)
            {
                rawText = rawText.Substring(0, 16);
            }

            calcResult.Text = FormatNumberWithCommas(rawText);

            float fontSize = calcResult.Text.Length switch
            {
                <= 9 => 35F,
                <= 11 => 30F,
                <= 13 => 25F,
                _ => 20F
            };
            calcResult.Font = new Font("맑은 고딕", fontSize);
        }

        public decimal Calculation(string op)
        {
            decimal result = 0;
            switch (op)
            {
                case "+":
                    result = decimal.Parse(Operand1) + decimal.Parse(Operand2);
                    bCalcReset = true;
                    break;
                case "-":
                    result = decimal.Parse(Operand1) - decimal.Parse(Operand2);
                    bCalcReset = true;
                    break;
                case "×":
                    result = decimal.Parse(Operand1) * decimal.Parse(Operand2);
                    bCalcReset = true;
                    break;
                case "÷":
                    try
                    {
                        result = decimal.Parse(Operand1) / decimal.Parse(Operand2);
                    }
                    catch
                    {
                        calcResult.Text = strWarningZerodiv;
                    }
                    bCalcReset = true;
                    break;
            }
            return result;
        }
        private void NormalizeDisplayNumber()
        {
            if (decimal.TryParse(calcResult.Text, out decimal parsedValue))
            {
                calcResult.Text = parsedValue.ToString();
            }
        }

        public void OperatorClick(string op)
        {
            NormalizeDisplayNumber();

            if (bEqualPressed)
            {
                Operand1 = calcResult.Text;
                Operator = op;
                bEqualPressed = false;
                bCalcReset = true;
                operatingPrintLabel.Text = $"{Operand1} {Operator}";
                return;
            }

            if (Operand1 != "" && Operator != "")
            {
                if (bCalcReset)
                {
                    Operator = op;
                    operatingPrintLabel.Text = $"{Operand1} {Operator}";
                    return;
                }

                Operand2 = calcResult.Text;
                CalcResult = Calculation(Operator);
                if (isZerodivision())
                {
                    return;
                }
                calcResult.Text = CalcResult.ToString();
                Operand1 = calcResult.Text;
                Operator = op;
                operatingPrintLabel.Text = $"{Operand1} {Operator}";
                return;
            }
            Operand1 = calcResult.Text;
            Operator = op;
            calcResult.Text = calcResult.Text;
            bCalcReset = true;
            operatingPrintLabel.Text = $"{Operand1} {Operator}";
            return;

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            calcResult.Text = "0";
            Operator = "";
            Operand1 = "";
            Operand2 = "";
            CalcResult = 0;
            bCalcReset = false;
            bEqualPressed = false;
            operatingPrintLabel.Text = "";
        }
        private void btnReciprocal_Click(object sender, EventArgs e)
        {
            if (decimal.Parse(calcResult.Text) == 0 || calcResult.Text == "")
            {
                calcResult.Text = strWarningZerodiv;
                return;
            }
            decimal calc = 1 / decimal.Parse(calcResult.Text);
            calcResult.Text = calc.ToString();
        }

        private void btnCrearEntry_Click(object sender, EventArgs e)
        {
            calcResult.Text = "0";
        }

        private bool isZerodivision()
        {
            if (calcResult.Text == strWarningZerodiv)
            {
                return true;
            }
            return false;
        }

        private void CommonButton_Click(object sender, EventArgs e)
        {
            //decimal calc;
            if (sender is Button clickedButton)
            {
                // 방법 B: 버튼의 Name이나 Tag로 분기 처리
                switch (clickedButton.Name)
                {
                    case "btnSquare": btnSquare_Click(this, EventArgs.Empty); break;
                    case "btnSquareRoot": btnSquareRoot_Click(this, EventArgs.Empty); break;
                    case "btn1": LabelPrint("1"); break;
                    case "btn2": LabelPrint("2"); break;
                    case "btn3": LabelPrint("3"); break;
                    case "btn4": LabelPrint("4"); break;
                    case "btn5": LabelPrint("5"); break;
                    case "btn6": LabelPrint("6"); break;
                    case "btn7": LabelPrint("7"); break;
                    case "btn8": LabelPrint("8"); break;
                    case "btn9": LabelPrint("9"); break;
                    case "btnZero": LabelPrint("0"); break;
                    case "btnDot": btnDot_Click(this, EventArgs.Empty); break;
                    case "btnSign": btnSign_Click(this, EventArgs.Empty); break;
                    case "btnPlus": OperatorClick("+"); break;
                    case "btnMinus": OperatorClick("-"); break;
                    case "btnMulti": OperatorClick("×"); break;
                    case "btnDivision": OperatorClick("÷"); break;
                    case "btnPercent": btnPercent_Click(this, EventArgs.Empty); break;
                    case "btnEqual": btnEqual_Click(this, EventArgs.Empty); break;
                    case "btnDelete": btnDelete_Click(this, EventArgs.Empty); break;
                    case "btnClear": btnClear_Click(this, EventArgs.Empty); break;
                    case "btnCrearEntry": btnCrearEntry_Click(this, EventArgs.Empty); break;
                    case "btnReciprocal": btnReciprocal_Click(this, EventArgs.Empty); break;
                    default:
                        calcResult.Text = "기능이 없습니다.";
                        break;
                }
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch(keyData)
            {
                case Keys.D0:
                case Keys.NumPad0:
                    LabelPrint("0");
                    return true;
                case Keys.D1:
                case Keys.NumPad1:
                    LabelPrint("1");
                    return true;
                case Keys.D2:
                case Keys.NumPad2:
                    LabelPrint("2");
                    return true;
                case Keys.D3:
                case Keys.NumPad3:
                    LabelPrint("3");
                    return true;
                case Keys.D4:
                case Keys.NumPad4:
                    LabelPrint("4");
                    return true;
                case Keys.D5:
                case Keys.NumPad5:
                    LabelPrint("5");
                    return true;
                case Keys.D6:
                case Keys.NumPad6:
                    LabelPrint("6");
                    return true;
                case Keys.D7:
                case Keys.NumPad7:
                    LabelPrint("7");
                    return true;
                case Keys.D8:
                case Keys.NumPad8:
                    LabelPrint("8");
                    return true;
                case Keys.D9:
                case Keys.NumPad9:
                    LabelPrint("9");
                    return true;
                case Keys.Add:
                    OperatorClick("+");
                    return true;
                case Keys.Subtract:
                    OperatorClick("-");
                    return true;
                case Keys.Multiply:
                    OperatorClick("×");
                    return true;
                case Keys.Divide:
                    OperatorClick("÷");
                    return true;
                case Keys.Decimal:
                    btnDot_Click(this, EventArgs.Empty);
                    return true;
                case Keys.Enter:
                    btnEqual_Click(this, EventArgs.Empty);
                    return true;
                case Keys.Escape:
                    btnClear_Click(this, EventArgs.Empty);
                    return true;
            }

            // ★ 필수: 나머지 키(Tab 이동, Alt 메뉴, 일반 입력 등)는 원래 Form의 기본 기능대로 동작하도록 넘김
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void btnSquare_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(calcResult.Text, out decimal currentValue))
            {
                decimal squareResult;
                try
                {
                    squareResult = currentValue * currentValue;//System.OverflowException
                    calcResult.Text = squareResult.ToString();
                }
                catch
                { 
                    calcResult.Text = "오버플로";
                }
                bCalcReset = true;
            }
        }
        private void btnSquareRoot_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(calcResult.Text, out decimal currentValue))
            {
                decimal squareRootResult = (decimal)Math.Sqrt((double)currentValue);
                calcResult.Text = squareRootResult.ToString();
                bCalcReset = true;
            }
        }

        private void btnMemoryVIew_Click(object sender, EventArgs e)
        {
            if (!panelMemory.Visible)
            {
                panelMemory.BringToFront(); // 키패드(tableLayoutPanel2) 위로 올림
                panelMemory.Visible = true;
            }
            else
            {
                panelMemory.Visible = false;
            }
        }

        private void btnMemorySet_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(calcResult.Text, out decimal value))
                return;

            memoryList.Insert(0, value);// index 0번에 삽입
            RefreshMemoryPanel();
            bCalcReset = true;
        }

        private void RefreshMemoryPanel()
        {
            flowLayoutPanel.Controls.Clear(); // 기존 항목(디자이너의 panel1 포함) 비우기

            int itemWidth = flowLayoutPanel.Width - 18;

            for (int i = 0; i < memoryList.Count; i++)
            {
                int index = i;
                decimal val = memoryList[i];

                Panel itemPanel = new Panel
                {
                    Width = itemWidth,
                    Height = 75,
                    Margin = new Padding(0, 2, 0, 2),
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand
                };

                System.Windows.Forms.Label lbl = new System.Windows.Forms.Label
                {
                    Text = val.ToString(),
                    Font = new Font("맑은 고딕", 16F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleRight,
                    Dock = DockStyle.Top,
                    Height = 38,
                    Padding = new Padding(0, 0, 10, 0)
                };

                Button btnMc = new Button { Text = "MC", Size = new Size(40, 25), Location = new Point(itemPanel.Width - 135, 42), Visible = true };
                Button btnMp = new Button { Text = "M+", Size = new Size(40, 25), Location = new Point(itemPanel.Width - 90, 42), Visible = true };
                Button btnMm = new Button { Text = "M-", Size = new Size(40, 25), Location = new Point(itemPanel.Width - 45, 42), Visible = true };

                btnMc.Click += (s, ev) => { memoryList.RemoveAt(index); RefreshMemoryPanel(); };
                btnMp.Click += (s, ev) => { if (decimal.TryParse(calcResult.Text, out decimal cur)) { memoryList[index] += cur; RefreshMemoryPanel(); } };
                btnMm.Click += (s, ev) => { if (decimal.TryParse(calcResult.Text, out decimal cur)) { memoryList[index] -= cur; RefreshMemoryPanel(); } };

                //메모리에 저장된 값을 CalcResult에 표시
                EventHandler recall = (s, ev) => { calcResult.Text = memoryList[index].ToString(); bCalcReset = true; };
                itemPanel.Click += recall;
                lbl.Click += recall;

                itemPanel.Controls.Add(lbl);
                itemPanel.Controls.Add(btnMc);
                itemPanel.Controls.Add(btnMp);
                itemPanel.Controls.Add(btnMm);

                flowLayoutPanel.Controls.Add(itemPanel);
            }

        }
        private void btnMemoryPlus_Click(object sender, EventArgs e)
        {
            if (memoryList.Count == 0)
            {
                memoryList.Add(decimal.Parse(calcResult.Text));
                RefreshMemoryPanel();
                return;
            }
            memoryList[0] += decimal.Parse(calcResult.Text);
            RefreshMemoryPanel();
        }

        private void btnMemoryMinus_Click(object sender, EventArgs e)
        {
            if (memoryList.Count == 0)
            {
                memoryList.Add(decimal.Parse(calcResult.Text));
                RefreshMemoryPanel();
                return;
            }
            memoryList[0] -= decimal.Parse(calcResult.Text);
            RefreshMemoryPanel();
        }

        private void btnMemoryClear_Click(object sender, EventArgs e)
        {
            if (memoryList.Count == 0) { return; }
            memoryList.Clear();
            RefreshMemoryPanel();
        }

        private void btnMemoryRead_Click(object sender, EventArgs e)
        {
            if (memoryList.Count == 0) { return; }
            calcResult.Text = memoryList[0].ToString();
            bCalcReset = false;
        }
    }
}
