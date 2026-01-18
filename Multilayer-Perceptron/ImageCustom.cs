namespace Multilayer_Perceptron
{
    internal class ImageCustom
    {
        static public sbyte[] convert2Dto1DArr(sbyte[,] array2D)
        {
            sbyte[] array = new sbyte[array2D.GetLength(0) * array2D.GetLength(1)];
            for (int i = 0; i < array2D.GetLength(0); i++)
            {
                for (int j = 0; j < array2D.GetLength(1); j++)
                {
                    array[i * array2D.GetLength(0) + j] = array2D[i, j];
                }
            }
            return array;
        }
        public class ImageClass
        {
            public sbyte[] X;
            public int numOfRows, numOfCols;
            public ImageClass(sbyte[,] X)
            {
                numOfRows = X.GetLength(0);
                numOfCols = X.GetLength(1);
                this.X = convert2Dto1DArr(X);
            }
            public string print()
            {
                string img = "";
                for (int i = 0; i < numOfRows; i++)
                {
                    for (int j = 0; j < numOfCols; j++)
                    {
                        img += X[i * numOfRows + j];
                    }
                    img += "\n";
                }
                return img;
            }
        }
        public class ImageWithLabeling : ImageClass
        {
            public sbyte UOutput;
            public ImageWithLabeling(sbyte[,] X, sbyte UOutput) : base(X)
            {
                this.UOutput = UOutput;
            }
        }
        public class ImageWithLabelingVector : ImageClass
        {
            public sbyte[] UOutput = null;
            public ImageWithLabelingVector(sbyte[,] X) : base(X)
            {
            }
            public void setU(sbyte[] UOutput)
            {
                this.UOutput = new sbyte[UOutput.Length];
                UOutput.CopyTo(this.UOutput, 0);
            }
        }
    }
}
