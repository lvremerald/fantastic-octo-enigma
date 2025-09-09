namespace prakt1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char a = e.KeyChar;
            if (charCheck(a))
            {
                return;
            }
            else if (a == '@' && (textBox1.Text).IndexOf('@') == -1) return;
            else if (char.IsControl(a))
            {
                if (e.KeyChar == (char)Keys.Enter) button1.Focus();
                else return;
            }
            else e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email  = textBox1.Text.Trim();
            try
            {
                if (email.IndexOf('@') == -1 || email.IndexOf('@') == email.Length-1) throw new Exception("Неверный формат");
                for (int i = 0; i < email.IndexOf('@'); i++)
                {
                    if (!charCheck(email[i])) throw new Exception("Недопустимый символ");
                }
                if (!domainVerify(email.Substring(email.IndexOf('@') + 1))) throw new Exception("Неверный формат");
                MessageBox.Show("Электронная почта принята.");
            }
            catch (Exception ex) 
            {
                textBox1.BackColor = Color.Salmon;
                label1.Text = ex.Message;
            }
        }

        private bool charCheck(char a)
        {
            if ((a >= 'A' && a <= 'Z') || (a >= 'a' && a <= 'z') || (a >= '0' && a <= '9') || a == '.' || a == '_' || a == '+' || a == '-' || a == "'"[0]) return true;
            else return false;
        }

        private bool domainVerify(string a)
        {
            if (a.IndexOf('.') < 1 || a.IndexOf(".") == a.Length) return false;
            else
            {
                string beforeDot = a.Substring(0, a.IndexOf('.'));
                string afterDot = a.Substring(a.IndexOf('.')+1);
                for (int i = 0; i < beforeDot.Length;)
                {
                    if (beforeDot[i] == '-')
                    {
                        if (i > 0 && i < beforeDot.Length - 1) i++;
                        else return false;
                    }
                    else if ((beforeDot[i] >= 'A' && beforeDot[i] <= 'Z') || (beforeDot[i] >= 'a' && beforeDot[i] <= 'z') || (beforeDot[i] >= '0' && beforeDot[i] <= '9')) i++;
                    else return false;
                }
                for (int i = 0; i < afterDot.Length;)
                {
                    if ((afterDot[i] >= 'A' && afterDot[i] <= 'Z') || (afterDot[i] >= 'a' && afterDot[i] <= 'z')) i++;
                    else return false;
                }
                return true;
            }

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            textBox1.BackColor = Color.White;
            label1.Text = "Введите адрес электронной почты";
        }
    }
}