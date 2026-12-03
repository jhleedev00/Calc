using System.Globalization;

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
        private bool bError = false;
        private const string strWarningZerodiv = "0으로 나눌 수 없습니다.";
        private const string strWarningOverflow = "오버플로";
        private const string strWarningInvalidInput = "입력이 잘못되었습니다.";
        private List<decimal> memoryList = new List<decimal>();


        public Form1()
        {
            InitializeComponent();
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            if (bError)
            {
                btnClear_Click(sender, e);
                return;
            }

            if (Operator == "")
            {
                if (TryGetDisplayNumber(out decimal current))
                {
                    SetDisplayNumber(current);
                }
                bCalcReset = true;
                bEqualPressed = true;
                return;
            }

            if (!bEqualPressed)
            {
                if (!TryGetDisplayNumber(out decimal current))
                {
                    return;
                }
                Operand2 = current.ToString(CultureInfo.InvariantCulture);
            }

            string prevOperand1 = Operand1;
            CalcResult = Calculation(Operator);
            if (bError)
            {
                return;
            }
            SetDisplayNumber(CalcResult);
            operatingPrintLabel.Text = $"{prevOperand1} {Operator} {Operand2} =";
            Operand1 = CalcResult.ToString(CultureInfo.InvariantCulture);
            bEqualPressed = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetDisplayNumber(0);
        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            if (!TryGetDisplayNumber(out decimal current))
            {
                return;
            }
            SetDisplayNumber(current * -1);
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (bError || bEqualPressed)
            {
                ResetCalculatorState();
                SetDisplayTextFormatted("0.");
                return;
            }

            if (bCalcReset)
            {
                bCalcReset = false;
                SetDisplayTextFormatted("0.");
                return;
            }

            if (!calcResult.Text.Contains('.'))
            {
                calcResult.Text = string.IsNullOrEmpty(calcResult.Text) ? "0." : calcResult.Text + ".";
                UpdateResultFont();
            }
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            if (!TryGetDisplayNumber(out decimal currentValue))
            {
                return;
            }

            decimal percentResult;
            switch (Operator)
            {
                case "+":
                case "-":
                    if (!TryParseOperand(Operand1, out decimal baseValue))
                    {
                        return;
                    }
                    percentResult = baseValue * (currentValue / 100m);
                    break;
                case "×":
                case "÷":
                    percentResult = currentValue / 100m;
                    break;
                default:
                    percentResult = 0;
                    break;
            }

            Operand2 = percentResult.ToString(CultureInfo.InvariantCulture);
            SetDisplayNumber(percentResult);
            bCalcReset = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bError || bCalcReset || bEqualPressed)
            {
                return;
            }

            string rawText = calcResult.Text.Replace(",", "");
            if (rawText.Length <= 1 || (rawText.Length == 2 && rawText.StartsWith("-")))
            {
                SetDisplayNumber(0);
                return;
            }

            SetDisplayTextFormatted(rawText.Remove(rawText.Length - 1));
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

        private bool TryGetDisplayNumber(out decimal value)
        {
            value = 0;
            if (bError)
            {
                return false;
            }

            string raw = calcResult.Text.Replace(",", "");
            return decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static bool TryParseOperand(string text, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private void UpdateResultFont()
        {
            float fontSize = calcResult.Text.Length switch
            {
                <= 9 => 35F,
                <= 11 => 30F,
                <= 13 => 25F,
                _ => 20F
            };
            calcResult.Font = new Font("맑은 고딕", fontSize);
        }

        private void SetDisplayTextFormatted(string rawText)
        {
            calcResult.Text = FormatNumberWithCommas(rawText);
            UpdateResultFont();
        }

        private void SetDisplayNumber(decimal value)
        {
            bError = false;
            SetDisplayTextFormatted(value.ToString(CultureInfo.InvariantCulture));
        }

        private void ShowError(string message)
        {
            bError = true;
            bCalcReset = true;
            calcResult.Text = message;
            UpdateResultFont();
        }

        private void ResetCalculatorState()
        {
            Operator = "";
            Operand1 = "";
            Operand2 = "";
            CalcResult = 0;
            bCalcReset = false;
            bEqualPressed = false;
            bError = false;
            operatingPrintLabel.Text = "";
        }

        public void LabelPrint(string text)
        {
            if (bError || bEqualPressed)
            {
                ResetCalculatorState();
                calcResult.Text = "";
            }

            if (bCalcReset)
            {
                calcResult.Text = "";
                bCalcReset = false;
            }

            string rawText = calcResult.Text.Replace(",", "");
            if (rawText == "0")
            {
                rawText = "";
            }

            rawText += text;
            if (rawText.Length > 16)
            {
                rawText = rawText.Substring(0, 16);
            }

            SetDisplayTextFormatted(rawText);
        }

        public decimal Calculation(string op)
        {
            if (!TryParseOperand(Operand1, out decimal op1) || !TryParseOperand(Operand2, out decimal op2))
            {
                ShowError(strWarningInvalidInput);
                return 0;
            }

            decimal result = 0;
            try
            {
                switch (op)
                {
                    case "+":
                        result = op1 + op2;
                        break;
                    case "-":
                        result = op1 - op2;
                        break;
                    case "×":
                        result = op1 * op2;
                        break;
                    case "÷":
                        if (op2 == 0)
                        {
                            ShowError(strWarningZerodiv);
                            return 0;
                        }
                        result = op1 / op2;
                        break;
                }
                bCalcReset = true;
            }
            catch (OverflowException)
            {
                ShowError(strWarningOverflow);
                return 0;
            }
            return result;
        }

        public void OperatorClick(string op)
        {
            if (bError || !TryGetDisplayNumber(out decimal currentVal))
            {
                return;
            }

            if (bEqualPressed)
            {
                Operand1 = currentVal.ToString(CultureInfo.InvariantCulture);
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

                Operand2 = currentVal.ToString(CultureInfo.InvariantCulture);
                CalcResult = Calculation(Operator);
                if (bError)
                {
                    return;
                }
                SetDisplayNumber(CalcResult);
                Operand1 = CalcResult.ToString(CultureInfo.InvariantCulture);
                Operator = op;
                bCalcReset = true;
                operatingPrintLabel.Text = $"{Operand1} {Operator}";
                return;
            }

            Operand1 = currentVal.ToString(CultureInfo.InvariantCulture);
            Operator = op;
            bCalcReset = true;
            operatingPrintLabel.Text = $"{Operand1} {Operator}";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetCalculatorState();
            SetDisplayNumber(0);
        }

        private void btnReciprocal_Click(object sender, EventArgs e)
        {
            if (!TryGetDisplayNumber(out decimal current))
            {
                return;
            }
            if (current == 0)
            {
                ShowError(strWarningZerodiv);
                return;
            }

            try
            {
                SetDisplayNumber(1m / current);
                bCalcReset = true;
            }
            catch (OverflowException)
            {
                ShowError(strWarningOverflow);
            }
        }

        private void btnCrearEntry_Click(object sender, EventArgs e)
        {
            if (bError || bEqualPressed)
            {
                btnClear_Click(sender, e);
                return;
            }
            SetDisplayNumber(0);
            bCalcReset = false;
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
                case Keys.Oemplus | Keys.Shift:
                    OperatorClick("+");
                    return true;
                case Keys.Subtract:
                case Keys.OemMinus:
                    OperatorClick("-");
                    return true;
                case Keys.Multiply:
                case Keys.D8 | Keys.Shift:
                    OperatorClick("×");
                    return true;
                case Keys.Divide:
                case Keys.OemQuestion:
                    OperatorClick("÷");
                    return true;
                case Keys.Decimal:
                case Keys.OemPeriod:
                    btnDot_Click(this, EventArgs.Empty);
                    return true;
                case Keys.Back:
                    btnDelete_Click(this, EventArgs.Empty);
                    return true;
                case Keys.Enter:
                case Keys.Oemplus:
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
            if (!TryGetDisplayNumber(out decimal currentValue))
            {
                return;
            }

            try
            {
                SetDisplayNumber(currentValue * currentValue);
                bCalcReset = true;
            }
            catch (OverflowException)
            {
                ShowError(strWarningOverflow);
            }
        }
        private void btnSquareRoot_Click(object sender, EventArgs e)
        {
            if (!TryGetDisplayNumber(out decimal currentValue))
            {
                return;
            }

            if (currentValue < 0)
            {
                ShowError(strWarningInvalidInput);
                return;
            }

            decimal squareRootResult = (decimal)Math.Sqrt((double)currentValue);
            SetDisplayNumber(squareRootResult);
            bCalcReset = true;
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
            if (!TryGetDisplayNumber(out decimal value))
                return;

            memoryList.Insert(0, value);// index 0번에 삽입
            RefreshMemoryPanel();
            bCalcReset = true;
        }

        private void RefreshMemoryPanel()
        {
            while (flowLayoutPanel.Controls.Count > 0)
            {
                Control ctrl = flowLayoutPanel.Controls[0];
                flowLayoutPanel.Controls.RemoveAt(0);
                ctrl.Dispose();
            }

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
                    Text = FormatNumberWithCommas(val.ToString(CultureInfo.InvariantCulture)),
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
                btnMp.Click += (s, ev) =>
                {
                    if (!TryGetDisplayNumber(out decimal cur)) return;
                    try { memoryList[index] += cur; RefreshMemoryPanel(); }
                    catch (OverflowException) { ShowError(strWarningOverflow); }
                };
                btnMm.Click += (s, ev) =>
                {
                    if (!TryGetDisplayNumber(out decimal cur)) return;
                    try { memoryList[index] -= cur; RefreshMemoryPanel(); }
                    catch (OverflowException) { ShowError(strWarningOverflow); }
                };

                //메모리에 저장된 값을 CalcResult에 표시
                EventHandler recall = (s, ev) => { SetDisplayNumber(memoryList[index]); bCalcReset = true; };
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
            if (!TryGetDisplayNumber(out decimal current))
            {
                return;
            }

            try
            {
                if (memoryList.Count == 0)
                {
                    memoryList.Insert(0, current);
                }
                else
                {
                    memoryList[0] += current;
                }
                RefreshMemoryPanel();
            }
            catch (OverflowException)
            {
                ShowError(strWarningOverflow);
            }
        }

        private void btnMemoryMinus_Click(object sender, EventArgs e)
        {
            if (!TryGetDisplayNumber(out decimal current))
            {
                return;
            }

            try
            {
                if (memoryList.Count == 0)
                {
                    memoryList.Insert(0, current);
                }
                else
                {
                    memoryList[0] -= current;
                }
                RefreshMemoryPanel();
            }
            catch (OverflowException)
            {
                ShowError(strWarningOverflow);
            }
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
            SetDisplayNumber(memoryList[0]);
            bCalcReset = true;
        }
    }
}
