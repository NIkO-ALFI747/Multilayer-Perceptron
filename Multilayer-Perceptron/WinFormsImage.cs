namespace Multilayer_Perceptron
{
    internal class WinFormsImage
    {
        static public string imageToArr(Bitmap image, bool binaryFlag, out sbyte[,] X)
        {
            string strX = "";
            X = null;
            if (image != null)
            {
                X = new sbyte[image.Height, image.Width];
                for (int i = 0; i < image.Height; i++)
                {
                    for (int j = 0; j < image.Width; j++)
                    {
                        Color pixel = image.GetPixel(j, i);
                        if (pixel.R + pixel.G + pixel.B != 0)
                        {
                            if (!binaryFlag) X[i, j] = -1;
                            else X[i, j] = 0;
                        }
                        else X[i, j] = 1;
                        strX += X[i, j];
                    }
                    strX += "\n";
                }
            }
            return strX;
        }
        static public Bitmap zoomImage(Bitmap image, PictureBox pictureBox)
        {
            int multiplierForWidth = pictureBox.Size.Width / image.Width;
            int multiplierForHeight = pictureBox.Size.Height / image.Height;

            int zoomedImageMultiplier;
            if (multiplierForWidth > multiplierForHeight) zoomedImageMultiplier = multiplierForHeight;
            else zoomedImageMultiplier = multiplierForWidth;

            Bitmap zoomedImage = new Bitmap(image.Width * zoomedImageMultiplier, image.Height * zoomedImageMultiplier);

            int row = 0, col = 0;
            for (int i = 0; i < image.Height; i++)
            {
                for (int j = 0; j < image.Width; j++)
                {
                    row = zoomedImageMultiplier * i;
                    col = zoomedImageMultiplier * j;
                    for (int k = 0; k < zoomedImageMultiplier; k++)
                    {
                        for (int l = 0; l < zoomedImageMultiplier; l++)
                        {
                            zoomedImage.SetPixel(col, row, image.GetPixel(j, i));
                            col++;
                        }
                        col = zoomedImageMultiplier * j;
                        row++;
                    }
                }
            }
            return zoomedImage;
        }
        static public Bitmap openImage(PictureBox pictureBox, string fileName)
        {
            Bitmap inputImage = null;
            try
            {
                inputImage = new Bitmap(fileName);
                pictureBox.Image = zoomImage(inputImage, pictureBox);
                return inputImage;
            }
            catch
            {
                MessageBox.Show("Невозможно открыть выбранный файл", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return inputImage;
        }
        static public Bitmap openImage(PictureBox pictureBox)
        {
            Bitmap inputImage = null;
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files(*.BMP;*.JPG;*.GIF;*.PNG)|*.BMP;*.JPG;*.GIF;*.PNG|All files (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    inputImage = new Bitmap(ofd.FileName);
                    pictureBox.Image = zoomImage(inputImage, pictureBox);
                    return inputImage;
                }
                catch
                {
                    MessageBox.Show("Невозможно открыть выбранный файл", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return inputImage;
        }
    }
}
