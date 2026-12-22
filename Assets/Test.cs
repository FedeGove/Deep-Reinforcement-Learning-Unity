using UnityEngine;

public class Test : MonoBehaviour
{
    int passed = 0;
    int failed = 0;

    void Check(bool condition, string name)
    {
        if (condition) { passed++; Debug.Log("PASS: " + name); }
        else { failed++; Debug.LogError("FAIL: " + name); }
    }

    bool SameOutput(float[] a, float[] b)
    {
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
            if (a[i] != b[i]) return false;
        return true;
    }

    void Start()
    {
        // 1. Dimensione dell'output per reti diverse
        NeuralNetwork n1 = new NeuralNetwork(3, 4, 2);
        Check(n1.Forward(new float[] { 0.5f, -0.2f, 1f }).Length == 2, "3-4-2 restituisce 2 output");

        NeuralNetwork n2 = new NeuralNetwork(5, 3, 2);
        Check(n2.Forward(new float[] { 1, 0, -1, 0.5f, 0.2f }).Length == 2, "5-3-2 restituisce 2 output");

        NeuralNetwork n3 = new NeuralNetwork(1, 1, 1);
        Check(n3.Forward(new float[] { 0.7f }).Length == 1, "1-1-1 restituisce 1 output");

        NeuralNetwork n4 = new NeuralNetwork(10, 20, 5);
        Check(n4.Forward(new float[10]).Length == 5, "10-20-5 restituisce 5 output");

        // 2. Determinismo: stesso input, stessa rete, stesso output
        float[] input = { 0.5f, -0.2f, 1f };
        float[] a1 = n1.Forward(input);
        float[] a2 = n1.Forward(input);
        Check(SameOutput(a1, a2), "Forward e' deterministico");

        // 3. L'input non viene modificato
        Check(input[0] == 0.5f && input[1] == -0.2f && input[2] == 1f, "Forward non modifica l'input");

        // 4. Output sempre tra -1 e 1, anche con input enormi e molte reti casuali
        bool rangeOk = true;
        for (int r = 0; r < 200; r++)
        {
            NeuralNetwork net = new NeuralNetwork(3, 4, 2);
            float[] big = { Random.Range(-100f, 100f), Random.Range(-100f, 100f), Random.Range(-100f, 100f) };
            float[] o = net.Forward(big);
            for (int k = 0; k < o.Length; k++)
                if (o[k] < -1f || o[k] > 1f || float.IsNaN(o[k])) rangeOk = false;
        }
        Check(rangeOk, "Output sempre tra -1 e 1 (200 reti, input grandi)");

        // 5. Reti diverse danno output diversi (i pesi sono davvero casuali)
        NeuralNetwork other = new NeuralNetwork(3, 4, 2);
        Check(!SameOutput(n1.Forward(input), other.Forward(input)), "Due reti casuali diverse danno output diversi");

        // 6. Clone: stessi output dell'originale
        NeuralNetwork clone = n1.Clone();
        Check(SameOutput(n1.Forward(input), clone.Forward(input)), "Clone da' lo stesso output dell'originale");

        // 7. Clone e' un oggetto diverso
        Check(!ReferenceEquals(n1, clone), "Clone e' un oggetto nuovo");

        // 8. Clone con dimensioni diverse
        NeuralNetwork big2 = new NeuralNetwork(10, 20, 5);
        NeuralNetwork bigClone = big2.Clone();
        Check(SameOutput(big2.Forward(new float[10]), bigClone.Forward(new float[10])), "Clone corretto anche per 10-20-5");

        // 9. Mutate con rate 0: non cambia niente
        NeuralNetwork m0 = n1.Clone();
        m0.Mutate(0f, 1f);
        Check(SameOutput(n1.Forward(input), m0.Forward(input)), "Mutate con rate 0 non cambia la rete");

        // 10. Mutate con strength 0: non cambia niente
        NeuralNetwork ms = n1.Clone();
        ms.Mutate(1f, 0f);
        Check(SameOutput(n1.Forward(input), ms.Forward(input)), "Mutate con strength 0 non cambia la rete");

        // 11. Mutate forte: il clone cambia
        NeuralNetwork mutated = n1.Clone();
        float[] before = n1.Forward(input);
        mutated.Mutate(1f, 0.5f);
        Check(!SameOutput(before, mutated.Forward(input)), "Mutate forte cambia l'output del clone");

        // 12. L'originale non cambia dopo aver mutato il clone
        Check(SameOutput(before, n1.Forward(input)), "Mutare il clone non cambia l'originale");

        // 13. Mutazione piccola = cambiamento piccolo (la mutazione deve ritoccare, non sostituire)
        NeuralNetwork soft = n1.Clone();
        soft.Mutate(1f, 0.01f);
        float[] softOut = soft.Forward(input);
        bool small = true;
        for (int k = 0; k < softOut.Length; k++)
            if (Mathf.Abs(softOut[k] - before[k]) > 0.2f) small = false;
        Check(small, "Mutate con strength piccolo cambia l'output di poco");

        // 14. Mutazioni ripetute: la rete resta valida
        NeuralNetwork evo = n1.Clone();
        bool stable = true;
        for (int g = 0; g < 500; g++)
        {
            evo.Mutate(0.1f, 0.3f);
            float[] o = evo.Forward(input);
            for (int k = 0; k < o.Length; k++)
                if (float.IsNaN(o[k]) || o[k] < -1f || o[k] > 1f) stable = false;
        }
        Check(stable, "500 mutazioni di fila, output sempre validi");

        Debug.Log("=== RISULTATO: " + passed + " passati, " + failed + " falliti ===");
    }
}