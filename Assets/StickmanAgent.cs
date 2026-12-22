using UnityEngine;

public class StickmanAgent : MonoBehaviour
{
    public HingeJoint2D upperRight;
    public HingeJoint2D lowerRight;
    public HingeJoint2D upperLeft;
    public HingeJoint2D lowerLeft;
    
    public Rigidbody2D rb;
    public LayerMask groundMask;

    public float maxMotorSpeed = 200f;
    public bool isDead;
    public float fitness;
    public float maxTime = 15f;
    
    private float aliveTime;
    private float startX;
    private int lastFoot;    
    private float lastStepX;
    public int steps;
    private float timeSinceStep;

    public NeuralNetwork brain;
    private HingeJoint2D[] legs;

    private Collider2D lowerRightCol;
    private Collider2D lowerLeftCol;
    
    public string deathCause;

    public void Die(string cause = "body o testa a terra")
    {
        if (isDead) return;
        isDead = true;
        deathCause = cause;

        if (cause == "body o testa a terra" || cause == "stinco" || cause == "nessun passo")
        {
            fitness -= 3f;   // cadere costa
        }
        
        gameObject.SetActive(false);   // il morto sparisce
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (brain == null) brain = new NeuralNetwork(16, 16, 4);
        legs = new HingeJoint2D[] { upperRight, lowerRight, upperLeft, lowerLeft };
        startX = rb.position.x;

        for (int k = 0; k < legs.Length; k++)
        {
            legs[k].useMotor = true;
            JointMotor2D m = legs[k].motor;
            m.maxMotorTorque = 1000f;
            legs[k].motor = m;      // senza questa riga la modifica va persa
        }
        
        lowerRightCol = lowerRight.GetComponent<Collider2D>();
        lowerLeftCol = lowerLeft.GetComponent<Collider2D>();
        
        lastStepX = rb.position.x;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isDead) return;
        float[] inputs = GetInputs();
        float[] outputs = brain.Forward(inputs);

        float wave = Mathf.Cos(aliveTime * 2f * Mathf.PI * 1f);   // 1 ciclo al secondo

        for (int k = 0; k < legs.Length; k++)
        {
            float command = outputs[k];

            if (k == 0) command =  wave + 0.5f * outputs[k];    // anca destra
            if (k == 2) command = -wave + 0.5f * outputs[k];   // anca sinistra

            JointMotor2D m = legs[k].motor;
            m.motorSpeed = Mathf.Clamp(command, -1f, 1f) * maxMotorSpeed;
            legs[k].motor = m;
        }

        float rightShin = Mathf.Abs(Mathf.DeltaAngle(0, lowerRight.attachedRigidbody.rotation));
        float leftShin  = Mathf.Abs(Mathf.DeltaAngle(0, lowerLeft.attachedRigidbody.rotation));

        if (rightShin > 65f || leftShin > 65f) Die("stinco");

        float distance = rb.position.x - startX;
        aliveTime += Time.fixedDeltaTime;
        if (aliveTime >= maxTime) Die("tempo scaduto");

        timeSinceStep += Time.fixedDeltaTime;

        // angolo tra le due cosce: positivo se la destra è più avanti
        float diff = Mathf.DeltaAngle(legs[2].attachedRigidbody.rotation,
            legs[0].attachedRigidbody.rotation);

        if (Mathf.Abs(diff) > 25f)
        {
            int front = diff > 0f ? 1 : 2;
            if (front != lastFoot && rb.position.x - lastStepX > 0.3f)
            {
                steps++;
                lastFoot = front;
                lastStepX = rb.position.x;
                timeSinceStep = 0f;
            }
        }

        if (timeSinceStep > 3f) Die("nessun passo");

        if (!isDead) fitness = distance + 0.3f * aliveTime + 1f * steps;
    }

    float[] GetInputs()
    {
        float[] inputs = new float[16];

        for (int k = 0; k < legs.Length; k++)
        {
            var angle = legs[k].jointAngle;
            angle /= 90f;
            inputs[k] = Mathf.Clamp(angle, -1f, 1f);

            var speed = legs[k].jointSpeed;
            speed /= 360;
            inputs[4 + k] = Mathf.Clamp(speed, -1f, 1f);
        }

        inputs[8] = Mathf.DeltaAngle(0, rb.rotation) / 180;
        inputs[9] = Mathf.Clamp(rb.angularVelocity / 360, -1f, 1f);
        inputs[10] = Mathf.Clamp(rb.linearVelocityX / 5f, -1f, 1f);
        inputs[11] = Mathf.Clamp(rb.linearVelocityY / 5f, -1f, 1f);
        inputs[12] = lowerRightCol.IsTouchingLayers(groundMask) ? 1f : 0f;
        inputs[13] = lowerLeftCol.IsTouchingLayers(groundMask) ? 1f : 0f;
        
        float phase = aliveTime * 2f * Mathf.PI * 1f;   // 1 cicli al secondo
        inputs[14] = Mathf.Sin(phase);
        inputs[15] = Mathf.Cos(phase);
        
        return inputs;
    }
}
