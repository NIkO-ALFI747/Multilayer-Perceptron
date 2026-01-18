namespace Multilayer_Perceptron
{
    public partial class OutputLogForm : Form
    {
        public OutputLogForm()
        {
            TextBox textBox = new TextBox();
            textBox.Name = "textBox1";
            textBox.Location = new Point(12, 12);
            textBox.Multiline = true;
            textBox.ScrollBars = ScrollBars.Both;
            textBox.Size = new Size(350, 430);
            Controls.Add(textBox);

            InitializeComponent();
            Size = new Size(390, 500);
            FormClosing += Form2_FormClosing;
        }
        public void addTextToTextBox(string text)
        {
            Controls["textBox1"].Text = text;
        }
        public void deleteTextInTextBox()
        {
            Controls["textBox1"].Text = "";
        }
        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }
    }
}
