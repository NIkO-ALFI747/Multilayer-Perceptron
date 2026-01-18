namespace Multilayer_Perceptron
{
    internal class Neuron : Weights
    {
        string type;
        public Neuron(int numOfWeights, string type, Random random) : base(numOfWeights)
        {
            this.type = type;
            initializeWeightsRandomly(0.1, 1, random, 100);
        }
        public sbyte getUOutput<T, K>(K[] inputSignals, T responseThreshold)
        {
            sbyte UOutput = 0;
            if (type == "A")
            {
                if (getUInput(inputSignals) >= Convert.ToDouble(responseThreshold)) UOutput = 1;
                else UOutput = 0;
            } else if (type == "R")
            {
                if (getUInput(inputSignals) >= Convert.ToDouble(responseThreshold)) UOutput = 1;
                else UOutput = -1;
            }
            return UOutput;
        }
    }
}
