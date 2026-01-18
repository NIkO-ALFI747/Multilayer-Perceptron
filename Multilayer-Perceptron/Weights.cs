namespace Multilayer_Perceptron
{
    internal class Weights
    {
        double[] weights;

        public Weights(int numOfWeights) {
            weights = new double[numOfWeights];
        }
        public string initializeWeightsRandomly<T>(T minDoubleValue, T maxDoubleValue, Random random, int accuracy = 10)
        {
            string weightsStr = "";
            int minIntValue = 0, maxIntValue = 0;

            if (minDoubleValue is double || maxDoubleValue is double)
            {
                minIntValue = (int)(Convert.ToDouble(minDoubleValue) * accuracy);
                maxIntValue = (int)(Convert.ToDouble(maxDoubleValue) * accuracy);
            } else if (minDoubleValue is int && maxDoubleValue is int)
            {
                minIntValue = Convert.ToInt32(minDoubleValue);
                maxIntValue = Convert.ToInt32(maxDoubleValue);
            }
            else
            {
                MessageBox.Show("Failed to initialize weights by accident. Boundaries are not numbers.");
                return "";
            }

            for (int i = 0; i < weights.GetLength(0); i++)
            {
                weights[i] = (double)random.Next(minIntValue, maxIntValue) / accuracy;
                weightsStr += weights[i] + " ";
                if ((i + 1) % 5 == 0) weightsStr += "\r\n";
            }
            return weightsStr;
        }
        public string getWeightsStr()
        {
            string weightsStr = "";
            for (int i = 0; i < weights.GetLength(0); i++)
            {
                weightsStr += weights[i] + " ";
                if ((i + 1) % 5 == 0) weightsStr += "\r\n";
            }
            return weightsStr;
        }
        public double getUInput<T>(T[] inputSignals)
        {
            double UInput = 0;
            if (inputSignals is sbyte[])
            {
                for (int i = 0; i < weights.GetLength(0); i++)
                    UInput += Convert.ToSByte(inputSignals[i]) * weights[i];
            } else if (inputSignals is double[])
            {
                for (int i = 0; i < weights.GetLength(0); i++)
                    UInput += Convert.ToDouble(inputSignals[i]) * weights[i];
            }
            return UInput;
        }
        public double updateActiveWeights<T>(T[] UOutputSignals, double delta)
        {
            double totalChangeOfWeights = 0;
            for (int i = 0; i < weights.GetLength(0); i++)
            {
                if (Convert.ToInt32(UOutputSignals[i]) > 0)
                {
                    weights[i] += delta;
                    totalChangeOfWeights += delta;
                }
            }
            return totalChangeOfWeights;
        }
        public double updateWeights<T>(T[] UOutputSignals, double delta, double changeOfWeights)
        {
            for (int i = 0; i < weights.GetLength(0); i++)
            {
                if (delta < 0)
                    weights[i] += changeOfWeights;
                else if (delta > 0)
                    weights[i] -= changeOfWeights;
            }
            return 0;
        }
    }
}
