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

    public NeuralNetwork brain;
    private HingeJoint2D[] legs;

    private Collider2D lowerRightCol;
    private Collider2D lowerLeftCol;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (brain == null) brain = new NeuralNetwork(14, 16, 4);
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
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isDead) return;
        float[] inputs = GetInputs();            
        float[] outputs = brain.Forward(inputs);   // 4 numeri tra -1 e 1

        for (int k = 0; k < legs.Length; k++)
        {
            JointMotor2D m = legs[k].motor;        // copia della struct
            m.motorSpeed = outputs[k] * maxMotorSpeed;
            legs[k].motor = m;                     // rimettila nel giunto
        }
        
        float distance = rb.position.x - startX;
        aliveTime += Time.fixedDeltaTime;
        if (aliveTime >= maxTime)
        {
            Die();
        }

        fitness = distance + 0.5f * aliveTime;
    }

    float[] GetInputs()
    {
        float[] inputs = new float[14];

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
        
        return inputs;
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        Debug.Log("Morto");
    }
}
