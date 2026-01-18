using static Multilayer_Perceptron.ImageRecognition;
using Label = System.Windows.Forms.Label;

namespace Multilayer_Perceptron
{
    public partial class MainForm : Form
    {
        static public OutputLogForm form_2;
        public MainForm()
        {
            int verticalSpace = 20;
            int horizontalSpace = 25;

            for (int i = 0; i < 6; i++)
            {
                PictureBox pictureBox = new PictureBox();
                pictureBox.Name = "pictureBox" + (i + 1);
                pictureBox.BorderStyle = BorderStyle.FixedSingle;
                pictureBox.Size = new Size(100, 125);
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                Controls.Add(pictureBox);
            }

            for (int i = 0; i < 12; i++)
            {
                Button button = new Button();
                button.Name = "button" + (i + 1);
                button.UseVisualStyleBackColor = true;
                if (i < 6)
                {
                    button.Width = 95;
                    button.Height = 30;
                    button.Text = "Открыть";
                }

                Controls.Add(button);
            }

            Label label = new Label();
            label.Name = "label1";
            label.AutoSize = true;
            label.Location = new Point(15, 25);
            label.Text = "Изображения для обучения";
            Controls.Add(label);

            int numOfPictureBoxes = 0;
            int numOfButtons = 0;

            int pictureBoxX = Controls["label1"].Location.X;
            int pictureBoxY = Controls["label1"].Location.Y + verticalSpace;
            for (int i = 0; i < 6; i++)
            {
                if (i == 3)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Controls["button" + (numOfButtons + 1)].Location = new Point(Controls["pictureBox" + (numOfButtons + 1)].Location.X, Controls["pictureBox" + (numOfButtons + 1)].Location.Y + Controls["pictureBox" + (numOfButtons + 1)].Height + verticalSpace);
                        numOfButtons++;
                    }

                    pictureBoxX = Controls["pictureBox1"].Location.X;
                    pictureBoxY = Controls["button1"].Location.Y + Controls["button1"].Height + verticalSpace;
                }

                Controls["pictureBox" + (numOfPictureBoxes + 1)].Location = new Point(pictureBoxX, pictureBoxY);
                pictureBoxX += Controls["pictureBox" + (numOfPictureBoxes + 1)].Width + horizontalSpace;
                numOfPictureBoxes++;
            }

            for (int j = 0; j < 3; j++)
            {
                Controls["button" + (numOfButtons + 1)].Location = new Point(Controls["pictureBox" + (numOfButtons + 1)].Location.X, Controls["pictureBox" + (numOfButtons + 1)].Location.Y + Controls["pictureBox" + (numOfButtons + 1)].Height + verticalSpace);
                numOfButtons++;
            }

            /////

            Panel panel = new Panel();
            panel.Name = "panel1";
            panel.Location = new Point(Controls["pictureBox3"].Location.X + Controls["pictureBox3"].Width + horizontalSpace + horizontalSpace, Controls["pictureBox3"].Location.Y);
            panel.Width = 300;
            panel.Height = 80;
            Controls.Add(panel);

            RadioButton radioButton = new RadioButton();
            radioButton.Name = "radioButton1";
            radioButton.Checked = true;
            radioButton.AutoSize = true;
            radioButton.Text = "Обучение";
            radioButton.Location = new Point(10, 10);
            radioButton.CheckedChanged += new EventHandler(radioButton1_CheckedChanged);
            Controls["panel1"].Controls.Add(radioButton);
            
            radioButton = new RadioButton();
            radioButton.Name = "radioButton2";
            radioButton.Checked = false;
            radioButton.AutoSize = true;
            radioButton.Text = "Тестирование";
            radioButton.Location = new Point(Controls["panel1"].Controls["radioButton1"].Location.X, Controls["panel1"].Controls["radioButton1"].Location.Y + Controls["panel1"].Controls["radioButton1"].Height + verticalSpace);
            Controls["panel1"].Controls.Add(radioButton);

            Controls["button11"].Location = new Point(Controls["button4"].Location.X, Controls["button4"].Location.Y + Controls["button4"].Height + verticalSpace);
            Controls["button11"].Width = 210;
            Controls["button11"].Height = 30;
            Controls["button11"].Text = "Открыть все изображения";

            label = new Label();
            label.Name = "label4";
            label.AutoSize = true;
            label.Location = new Point(Controls["panel1"].Location.X, Controls["panel1"].Location.Y + Controls["panel1"].Height + 10);
            label.Text = "Введите количество A элементов";
            Controls.Add(label);

            TextBox textBox = new TextBox();
            textBox.Name = "textBox1";
            textBox.Width = 50;
            textBox.Location = new Point(Controls["label4"].Location.X, Controls["label4"].Location.Y + Controls["label4"].Height + 10);
            Controls.Add(textBox);

            label = new Label();
            label.Name = "label5";
            label.AutoSize = true;
            label.Location = new Point(Controls["textBox1"].Location.X, Controls["textBox1"].Location.Y + Controls["textBox1"].Height + verticalSpace+5);
            label.Text = "Введите порог для A эл.";
            Controls.Add(label);

            textBox = new TextBox();
            textBox.Name = "textBox2";
            textBox.Width = 50;
            textBox.Location = new Point(Controls["label5"].Location.X, Controls["label5"].Location.Y + Controls["label5"].Height + 10);
            Controls.Add(textBox);

            label = new Label();
            label.Name = "label6";
            label.AutoSize = true;
            label.Location = new Point(Controls["textBox2"].Location.X, Controls["textBox2"].Location.Y + Controls["textBox2"].Height + verticalSpace-10);
            label.Text = "Введите порог для R эл.";
            Controls.Add(label);

            textBox = new TextBox();
            textBox.Name = "textBox3";
            textBox.Width = 50;
            textBox.Location = new Point(Controls["label6"].Location.X, Controls["label6"].Location.Y + Controls["label6"].Height + 10);
            Controls.Add(textBox);

            Controls["button7"].Location = new Point(Controls["textBox3"].Location.X, Controls["textBox3"].Location.Y + Controls["textBox3"].Height + verticalSpace-10);
            Controls["button7"].Width = 200;
            Controls["button7"].Height = 30;
            Controls["button7"].Text = "Инициализировать веса А";
            numOfButtons++;

            Controls["button12"].Location = new Point(Controls["button7"].Location.X, Controls["button7"].Location.Y + Controls["button7"].Height + verticalSpace-10);
            Controls["button12"].Width = 200;
            Controls["button12"].Height = 30;
            Controls["button12"].Text = "Инициализировать веса R";
            numOfButtons++;

            Controls["button9"].Location = new Point(Controls["button12"].Location.X, Controls["button12"].Location.Y + Controls["button12"].Height + verticalSpace+5);
            Controls["button9"].Width = 110;
            Controls["button9"].Height = 30;
            Controls["button9"].Visible = true;
            Controls["button9"].Text = "Обучить сеть";
            numOfButtons++;

            Controls["button10"].Location = new Point(Controls["panel1"].Location.X, Controls["panel1"].Location.Y + Controls["panel1"].Height + verticalSpace);
            Controls["button10"].Width = 110;
            Controls["button10"].Height = 30;
            Controls["button10"].Visible = false;
            Controls["button10"].Text = "Распознать";
            numOfButtons++;

            Controls["button8"].Location = new Point(Controls["button9"].Location.X, Controls["button9"].Location.Y + Controls["button9"].Height + verticalSpace-10);
            Controls["button8"].Width = 190;
            Controls["button8"].Height = 30;
            Controls["button8"].Text = "Открыть журнал вывода";
            numOfButtons++;

            label = new Label();
            label.Name = "label3";
            label.AutoSize = true;
            label.Location = new Point(Controls["button10"].Location.X, Controls["button10"].Location.Y + Controls["button10"].Width + verticalSpace);
            label.Text = "Результат";
            label.Visible = false;
            Controls.Add(label);

            Controls["button1"].Click += button1_OnClick;
            Controls["button2"].Click += button2_OnClick;
            Controls["button3"].Click += button3_OnClick;
            Controls["button4"].Click += button4_OnClick;
            Controls["button5"].Click += button5_OnClick;
            Controls["button6"].Click += button6_OnClick;
            Controls["button7"].Click += button7_OnClick;
            Controls["button8"].Click += button8_OnClick;
            Controls["button9"].Click += button9_OnClick;
            Controls["button10"].Click += button10_OnClick;
            Controls["button11"].Click += button11_OnClick;
            Controls["button12"].Click += button12_OnClick;

            InitializeComponent();
            Size = new Size(680, 710);

            form_2 = new OutputLogForm();
        }

        static int numOfImages = 6, k = 0;
        sbyte[][,] images = new sbyte[numOfImages][,];
        bool binaryFlag = false;
        bool initializeFlag = false;
        
        double responseThresholdA = 7.2;
        double responseThresholdR = 0.5;
        Perceptron<double, double> perceptron = null;

        private void button1_OnClick(object sender, EventArgs eventArgs)
        {
            k = 0;
            WinFormsImage.imageToArr(WinFormsImage.openImage((PictureBox)Controls["pictureBox1"]), binaryFlag, out images[k]);
        }
        private void button2_OnClick(object sender, EventArgs eventArgs)
        {
            k = 1;
            WinFormsImage.imageToArr(WinFormsImage.openImage((PictureBox)Controls["pictureBox2"]), binaryFlag, out images[k]);
        }
        private void button3_OnClick(object sender, EventArgs eventArgs)
        {
            k = 2;
            WinFormsImage.imageToArr(WinFormsImage.openImage((PictureBox)Controls["pictureBox3"]), binaryFlag, out images[k]);
        }

        private void button4_OnClick(object sender, EventArgs eventArgs)
        {
            k = 3;
            WinFormsImage.imageToArr(WinFormsImage.openImage((PictureBox)Controls["pictureBox4"]), binaryFlag, out images[k]);
        }
        private void button5_OnClick(object sender, EventArgs eventArgs)
        {
            k = 4;
            WinFormsImage.imageToArr(WinFormsImage.openImage((PictureBox)Controls["pictureBox5"]), binaryFlag, out images[k]);
        }
        private void button6_OnClick(object sender, EventArgs eventArgs)
        {
            k = 5;
            WinFormsImage.imageToArr(WinFormsImage.openImage((PictureBox)Controls["pictureBox6"]), binaryFlag, out images[k]);
        }
        private void button7_OnClick(object sender, EventArgs eventArgs)
        {
            int numOfANeurons = Convert.ToInt32(Controls["textBox1"].Text);
            if (!initializeFlag)
            {
                int numOfSNeurons = images[0].GetLength(0) * images[0].GetLength(1);
                double delta = 0.2;
                perceptron = new Perceptron<double, double>(numOfANeurons, numOfSNeurons, responseThresholdA, responseThresholdR, delta);

                string outputStr = "";
                outputStr += PerceptronIR.getUInputSignalsOfTotalA(perceptron, images);

                form_2.deleteTextInTextBox();
                form_2.addTextToTextBox(outputStr);
                initializeFlag = true;
            } else
            {
                perceptron.numOfANeurons = numOfANeurons;
                perceptron.updateWeightsOfARandomly();
                string outputStr = "";
                outputStr += PerceptronIR.getUInputSignalsOfTotalA(perceptron, images);
                form_2.addTextToTextBox(outputStr);
            }
        }
        private void button8_OnClick(object sender, EventArgs eventArgs)
        {
            form_2.Show();
        }
        private void button9_OnClick(object sender, EventArgs eventArgs)
        {
            responseThresholdA = Convert.ToDouble(Controls["textBox2"].Text);
            responseThresholdR = Convert.ToDouble(Controls["textBox3"].Text);

            string outputStr = "";
            sbyte[] imagesUOutputs = new sbyte[] { 1, 1, 1, -1, -1, -1 };
            PerceptronIR.train(perceptron, images, imagesUOutputs, responseThresholdA, responseThresholdR, ref outputStr);
            form_2.addTextToTextBox(outputStr);
        }
        private void button10_OnClick(object sender, EventArgs eventArgs)
        {
            Controls["label3"].Text = PerceptronIR.test(perceptron, images);
            Controls["label3"].Visible = true;
        }
        private void button11_OnClick(object sender, EventArgs eventArgs)
        {
            RadioButton radioButton1 = (RadioButton)Controls["panel1"].Controls["radioButton1"];
            if (radioButton1.Checked)
            {
                for (int i = 0; i < numOfImages; i++)
                {
                    WinFormsImage.imageToArr(WinFormsImage.openImage((PictureBox)Controls["pictureBox" + (i + 1)],
                        "D:\\undergraduate\\7_sem\\Neural_computers_and_networks\\labs\\3\\training_set2\\letter" + (i + 1) + ".bmp"), binaryFlag, out images[i]);
                }
            } else
            {
                for (int i = 0; i < numOfImages; i++)
                {
                    WinFormsImage.imageToArr(WinFormsImage.openImage((PictureBox)Controls["pictureBox" + (i + 1)],
                        "D:\\undergraduate\\7_sem\\Neural_computers_and_networks\\labs\\3\\test_set2\\letter" + (i + 1) + ".bmp"), binaryFlag, out images[i]);
                }
            }
        }
        private void button12_OnClick(object sender, EventArgs eventArgs)
        {
            perceptron.responseThresholdA = Convert.ToDouble(Controls["textBox2"].Text);

            perceptron.updateWeightsOfRRandomly();
            string outputStr = "Weights for R: \r\n" + perceptron.R[0].getWeightsStr() + "\r\n";
            outputStr += PerceptronIR.getUInputSignalsOfR(perceptron, images);
            form_2.addTextToTextBox(outputStr);
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs eventArgs)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked)
            {
                Controls["button12"].Visible = true;
                Controls["button9"].Visible = true;
                Controls["button10"].Visible = false;
                Controls["button7"].Visible = true;
                Controls["button8"].Visible = true;
                Controls["label3"].Visible = false;

                Controls["label4"].Visible = true;
                Controls["textBox1"].Visible = true;
                Controls["label5"].Visible = true;
                Controls["textBox2"].Visible = true;
                Controls["label6"].Visible = true;
                Controls["textBox3"].Visible = true;
                Controls["label1"].Text = "Изображения для обучения";
            } else
            {
                Controls["button12"].Visible = false;
                Controls["button10"].Visible = true;
                Controls["button9"].Visible = false;
                Controls["button7"].Visible = false;
                Controls["button8"].Visible = false;

                Controls["label4"].Visible = false;
                Controls["textBox1"].Visible = false;
                Controls["label5"].Visible = false;
                Controls["textBox2"].Visible = false;
                Controls["label6"].Visible = false;
                Controls["textBox3"].Visible = false;
                Controls["label1"].Text = "Тестовые изображения";
            }
        }
    }
}
