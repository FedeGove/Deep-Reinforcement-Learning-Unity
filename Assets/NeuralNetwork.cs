using UnityEngine;

public class NeuralNetwork
{
    //Pesi dall'input ai neuroni nascosti
    float[,] weights1;
    //Bias dei neuroni nascosti
    float[] biases1;
    //Pesi dai neuroni nascosti all'output
    float[,] weights2;
    //Bias degli output
    float[] biases2;

    // Dimensioni dei tre strati
    public int inputSize { get; set; }
    public int hiddenSize { get; set; }
    public int outputSize { get; set; }

    public NeuralNetwork(int inputSize, int hiddenSize, int outputSize)
    {
        // "this." distingue il campo della classe dal parametro con lo stesso nome
        this.inputSize = inputSize;
        this.hiddenSize = hiddenSize;
        this.outputSize = outputSize;

        //Creazione array e matrici di pesi e bias
        weights1 = new float[inputSize, hiddenSize];
        biases1 = new float[hiddenSize];
        weights2 = new float[hiddenSize, outputSize];
        biases2 = new float[outputSize];
        
        // Cervello casuale iniziale: ogni numero tra -1 e 1
        for (int i = 0; i < inputSize; i++)
        {
            for (int j = 0; j < hiddenSize; j++)
            {
                weights1[i, j] = Random.Range(-1.0f, 1.0f);
            }
        }

        for (int i = 0; i < hiddenSize; i++)
        {
            biases1[i] = Random.Range(-1.0f, 1.0f);
        }

        for (int i = 0; i < hiddenSize; i++)
        {
            for (int j = 0; j < outputSize; j++)
            {
                weights2[i, j] = Random.Range(-1.0f, 1.0f);
            }
        }

        for (int i = 0; i < outputSize; i++)
        {
            biases2[i] = Random.Range(-1.0f, 1.0f);
        }
    }

    // Prende i numeri letti dallo stickman e restituisce le decisioni (output)
    public float[] Forward(float[] input)
    {
        // Qui salviamo i risultati di ogni strato
        float[] hidden = new float[hiddenSize];
        float[] output = new float[outputSize];

        // PRIMO STRATO: calcola ogni neurone nascosto j
        for (int j = 0; j < hiddenSize; j++)
        {
            // Si parte dal bias del neurone j
            float sum = biases1[j];

            // Si aggiunge ogni input moltiplicato per il suo peso verso il neurone j
            for (int i = 0; i < inputSize; i++)
            {
                sum += input[i] * weights1[i, j];
            }

            // tanh schiaccia il risultato tra -1 e 1
            hidden[j] = (float)System.Math.Tanh(sum);
        }

        // SECONDO STRATO: calcola ogni output j usando i nascosti come ingressi
        for (int j = 0; j < output.Length; j++)
        {
            // Bias dell'output j (Si parte da bias dell'output j)
            float sum = biases2[j];

            // Ogni neurone nascosto i, moltiplicato per il suo peso verso l'output j
            for (int i = 0; i < hiddenSize; i++)
            {
                sum += hidden[i] * weights2[i, j];
            }

            output[j] = (float)System.Math.Tanh(sum);
        }

        // Le decisioni della rete, ognuna tra -1 e 1
        return output;
    }

    public NeuralNetwork Clone()
    {
        NeuralNetwork clone = new NeuralNetwork(inputSize, hiddenSize, outputSize);

        for (int i = 0; i < inputSize; i++)
        {
            for (int j = 0; j < hiddenSize; j++)
            {
                clone.weights1[i, j] = weights1[i, j];
            }
        }

        for (int i = 0; i < hiddenSize; i++)
        {
            clone.biases1[i] = biases1[i];
        }

        for (int i = 0; i < hiddenSize; i++)
        {
            for (int j = 0; j < outputSize; j++)
            {
                clone.weights2[i, j] = weights2[i, j];
            }
        }

        for (int i = 0; i < outputSize; i++)
        {
            clone.biases2[i] = biases2[i];
        }

        return clone;
    }

    public void Mutate(float rate, float strength)
    {
        for (int i = 0; i < inputSize; i++)
        {
            for (int j = 0; j < hiddenSize; j++)
            {
                var num = Random.Range(0.0f, 1.0f);
                if (num < rate)
                {
                    weights1[i, j] += Random.Range(-strength, strength);
                }
            }
        }

        for (int i = 0; i < hiddenSize; i++)
        {
            var num = Random.Range(0.0f, 1.0f);
            if (num < rate)
            {
                biases1[i] += Random.Range(-strength, strength);
            }
        }

        for (int i = 0; i < hiddenSize; i++)
        {
            for (int j = 0; j < outputSize; j++)
            {
                var num = Random.Range(0.0f, 1.0f);
                if (num < rate)
                {
                    weights2[i, j] += Random.Range(-strength, strength);
                }
            }
        }

        for (int i = 0; i < outputSize; i++)
        {
            var num = Random.Range(0.0f, 1.0f);
            if (num < rate)
            {
                biases2[i] += Random.Range(-strength, strength);
            }
        }
    }
}