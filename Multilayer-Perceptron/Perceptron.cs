namespace Multilayer_Perceptron
{
    internal class Perceptron<typeOfThresholdA, typeOfThresholdR>
    {
        public int numOfANeurons, numOfSNeurons;
        Neuron[] A;
        public Neuron[] R;
        public typeOfThresholdA responseThresholdA;
        public typeOfThresholdR responseThresholdR;
        double delta, currentDelta;
        Random random = new Random();

        public Perceptron(int numOfANeurons, int numOfSNeurons, typeOfThresholdA responseThresholdA, typeOfThresholdR responseThresholdR, double delta)
        {
            this.numOfANeurons = numOfANeurons;
            this.numOfSNeurons = numOfSNeurons;
            this.responseThresholdA = responseThresholdA;
            this.responseThresholdR = responseThresholdR;
            this.delta = delta;
            A = new Neuron[numOfANeurons];
            R = new Neuron[1];

            initializeWeightsRandomly(numOfANeurons, numOfSNeurons);
        }
        void initializeWeightsRandomly(int numOfANeurons, int numOfSNeurons)
        {
            for (int i = 0; i < numOfANeurons; i++)
            {
                A[i] = new Neuron(numOfSNeurons, "A", random);
            }
            R[0] = new Neuron(numOfANeurons, "R", random);
        }
        public void updateWeightsOfARandomly()
        {
            A = new Neuron[numOfANeurons];
            for (int i = 0; i < numOfANeurons; i++)
            {
                A[i] = new Neuron(numOfSNeurons, "A", random);
            }
            R[0] = new Neuron(numOfANeurons, "R", random);
        }
        public void updateWeightsOfRRandomly()
        {
            R[0].initializeWeightsRandomly(0.1, 1, random, 100);
        }
        int sign<num_type>(num_type num)
        {
            int signValue = 0;
            if (Convert.ToInt32(num) < 0)
                signValue = -1;
            else if (Convert.ToInt32(num) > 0)
                signValue = 1;
            return signValue;
        }
        public double[] getUInputSignalsOfA(sbyte[] imageSignals)
        {
            double[] getUInputSignalsOfA = new double[numOfANeurons];
            for (int i = 0; i < numOfANeurons; i++)
                getUInputSignalsOfA[i] = A[i].getUInput(imageSignals);
            return getUInputSignalsOfA;
        }
        public sbyte[] getUOutputSignalsOfA(sbyte[] imageSignals)
        {
            sbyte[] UOutputSignalsOfA = new sbyte[numOfANeurons];
            for (int i = 0; i < numOfANeurons; i++)
                UOutputSignalsOfA[i] = A[i].getUOutput(imageSignals, responseThresholdA);
            return UOutputSignalsOfA;
        }
        double updateWeightsUsingAlphaReinforcements(sbyte[] imageSignals, sbyte desiredROutput)
        {
            sbyte[] UOutputSignalsOfA = getUOutputSignalsOfA(imageSignals);
            
            currentDelta = delta * sign(desiredROutput - R[0].getUOutput(UOutputSignalsOfA, responseThresholdR));
            
            return R[0].updateActiveWeights(UOutputSignalsOfA, currentDelta);
        }
        double updateWeightsUsingGammaReinforcements(sbyte[] imageSignals, sbyte desiredROutput)
        {
            sbyte[] UOutputSignalsOfA = getUOutputSignalsOfA(imageSignals);
            double totalChangeOfWeights = updateWeightsUsingAlphaReinforcements(imageSignals, desiredROutput);
            double changeOfWeights = Math.Abs(totalChangeOfWeights) / numOfANeurons;
            if (currentDelta == 0)
            {
                if (desiredROutput == 1) currentDelta = delta * 1;
                else if (desiredROutput == -1) currentDelta = delta * -1;
            }
            return R[0].updateWeights(UOutputSignalsOfA, currentDelta, changeOfWeights);
        }
        public int checkTrainingByOutput(sbyte[][] images, sbyte[] imagesUOutputs, ref string outputStr)
        {
            int numOfImages = images.Length;
            int UOutputOfR;
            int numOfCoincidences = 0;

            outputStr += "\r\nRequired Image Outputs: \r\n";
            for (int i = 0; i < numOfImages; i++)
                outputStr += imagesUOutputs[i] + " ";

            outputStr += "\r\nNeural Network Outputs: \r\n";
            for (int i = 0; i < numOfImages; i++)
            {
                UOutputOfR = R[0].getUOutput(getUOutputSignalsOfA(images[i]), responseThresholdR);
                if (UOutputOfR == imagesUOutputs[i]) numOfCoincidences++;
                outputStr += UOutputOfR + " ";
            }
            outputStr += "\r\nNumber of coincidences: " + numOfCoincidences + " out of " + numOfImages + "\r\n";

            return numOfCoincidences;
        }
        public int train(sbyte[][] images, sbyte[] imagesUOutputs, ref string outputStr)
        {
            int numOfImages = images.Length;
            bool trainingOver = false;
            int numOfWeightUpdates, numOfCoincidences;
            sbyte[] UOutputASignals;

            for (numOfWeightUpdates = 0; trainingOver != true; numOfWeightUpdates++)
            {
                numOfCoincidences = checkTrainingByOutput(images, imagesUOutputs, ref outputStr);
                if (numOfCoincidences == numOfImages || numOfWeightUpdates > 200) trainingOver = true;
                else
                {
                    outputStr += "\r\nTraining " + (numOfWeightUpdates + 1) + ":\r\n";

                    for (int i = 0; i < numOfImages; i++)
                    {
                        UOutputASignals = getUOutputSignalsOfA(images[i]);
                        outputStr += "\r\nImage " + (i + 1);
                        outputStr += "\r\nUOutput A signals: ";
                        for (int j = 0; j < UOutputASignals.Length; j++)
                            outputStr += UOutputASignals[j].ToString() + " ";

                        updateWeightsUsingGammaReinforcements(images[i], imagesUOutputs[i]);
                        outputStr += "\r\nCurrent Delta: " + currentDelta;
                        // outputStr += "\r\nUpdated weights for image " + (i + 1) + ":\r\n" + R[0].getWeightsStr();
                    }
                    outputStr += "\r\n\r\n";
                    for (int i = 0; i < numOfImages; i++)
                    {
                        
                        UOutputASignals = getUOutputSignalsOfA(images[i]);
                        outputStr += "UInput for image " + (i + 1) + ": " + R[0].getUInput(UOutputASignals) + "\r\n";
                    }
                }
                
            }
            return numOfWeightUpdates;
        }
    }
}
