namespace Multilayer_Perceptron
{
    internal class ImageRecognition
    {
        public static sbyte[] convert2Dto1DArr(sbyte[,] array2D)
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
        public class PerceptronIR
        {
            public static int train<typeOfThresholdA, typeOfThresholdR>(Perceptron<typeOfThresholdA, typeOfThresholdR> perceptron, sbyte[][,] inputImages, sbyte[] imagesUOutputs, typeOfThresholdA responseThresholdA, typeOfThresholdR responseThresholdR, ref string outputStr)
            {
                sbyte[][] images = new sbyte[inputImages.Length][];
                for (int i = 0; i < inputImages.Length; i++)
                    images[i] = convert2Dto1DArr(inputImages[i]);

                perceptron.responseThresholdA = responseThresholdA;
                perceptron.responseThresholdR = responseThresholdR;
                return perceptron.train(images, imagesUOutputs, ref outputStr); ;
            }
            public static string test(Perceptron<double, double> perceptron, sbyte[][,] inputImages)
            {
                sbyte[] UOutputASignals;
                sbyte result;
                string outputStr = "It's ";
                for (int i = 0; i < inputImages.Length; i++)
                {
                    UOutputASignals = perceptron.getUOutputSignalsOfA(convert2Dto1DArr(inputImages[i]));
                    result = perceptron.R[0].getUOutput(UOutputASignals, perceptron.responseThresholdR);
                    if (result == 1) outputStr += "M ";
                    else outputStr += "E ";
                }
                return outputStr;
            }
            public static string getUInputSignalsOfTotalA(Perceptron<double, double> perceptron, sbyte[][,] inputImages)
            {
                string outputStr = "UInput Signals Of A\r\n";
                double[] UInputSignals;
                for (int i = 0; i < inputImages.Length; i++)
                {
                    UInputSignals = perceptron.getUInputSignalsOfA(convert2Dto1DArr(inputImages[i]));
                    for (int j = 0; j < UInputSignals.Length; j++)
                        outputStr += UInputSignals[j].ToString() + " ";
                }
                return outputStr;
            }
            public static string getUInputSignalsOfR(Perceptron<double, double> perceptron, sbyte[][,] inputImages)
            {
                string outputStr = "UInput Signals Of R\r\n";
                sbyte[] UOutputASignals;
                double UInputSignal;
                
                for (int i = 0; i < inputImages.Length; i++)
                {
                    UOutputASignals = perceptron.getUOutputSignalsOfA(convert2Dto1DArr(inputImages[i]));
                    UInputSignal = perceptron.R[0].getUInput(UOutputASignals);
                    outputStr += "Image " + i + ": ";
                    outputStr += UInputSignal.ToString() + " ";
                    
                    outputStr += "\r\n";
                }
                return outputStr;
            }
        }
    }
}
