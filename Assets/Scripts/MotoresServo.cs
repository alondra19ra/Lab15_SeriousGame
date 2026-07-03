using UnityEngine;

[System.Serializable]
public class ServoMotor
{
    public string nombre;
    public Transform brazo;

    [HideInInspector] public float anguloActual;
    [HideInInspector] public int comando;
}

public class MotoresServo : MonoBehaviour
{
    [Header("Referencia")]
    [SerializeField] private Transform vehiculo;

    [Header("Servos")]
    [SerializeField] private ServoMotor motorA;
    [SerializeField] private ServoMotor motorB;
    [SerializeField] private ServoMotor motorC;

    [Header("Configuración")]
    [SerializeField] private float limite = 45f;
    [SerializeField] private float velocidad = 90f;

    [Header("Comandos")]
    [SerializeField] private int comandoMin = 0;
    [SerializeField] private int comandoMax = 250;

    void Update()
    {
        float inclinacionX = ObtenerAngulo(vehiculo.eulerAngles.x);
        float inclinacionZ = ObtenerAngulo(vehiculo.eulerAngles.z);

        ActualizarMotor(motorA, inclinacionX);
        ActualizarMotor(motorB, inclinacionZ);
        ActualizarMotor(motorC, -inclinacionZ);
    }

    void ActualizarMotor(ServoMotor motor, float anguloEntrada)
    {
        float objetivo = Mathf.Clamp(anguloEntrada, -limite, limite);

        motor.comando = ConvertirAComando(objetivo);

        float anguloServo = ConvertirAAngulo(motor.comando);

        motor.anguloActual = Mathf.MoveTowards(
            motor.anguloActual,
            anguloServo,
            velocidad * Time.deltaTime
        );

        if (motor.brazo != null)
        {
            Vector3 rot = motor.brazo.localEulerAngles;

            motor.brazo.localRotation = Quaternion.Euler(
                rot.x,
                rot.y,
                motor.anguloActual
            );
        }
    }

    int ConvertirAComando(float angulo)
    {
        float porcentaje = Mathf.InverseLerp(-limite, limite, angulo);
        return Mathf.RoundToInt(Mathf.Lerp(comandoMin, comandoMax, porcentaje));
    }

    float ConvertirAAngulo(int comando)
    {
        float porcentaje = Mathf.InverseLerp(comandoMin, comandoMax, comando);
        return Mathf.Lerp(-limite, limite, porcentaje);
    }

    float ObtenerAngulo(float valor)
    {
        valor %= 360f;

        if (valor > 180f)
            valor -= 360f;

        return valor;
    }

    void OnDrawGizmos()
    {
        DibujarMotor(motorA, Color.red);
        DibujarMotor(motorB, Color.green);
        DibujarMotor(motorC, Color.blue);
    }

    void DibujarMotor(ServoMotor motor, Color color)
    {
        if (motor == null || motor.brazo == null)
            return;

        Gizmos.color = color;

        Gizmos.DrawSphere(motor.brazo.position, 0.03f);

        Vector3 direccion = motor.brazo.up * 0.2f;

        Gizmos.DrawLine(
            motor.brazo.position,
            motor.brazo.position + direccion
        );

        Gizmos.DrawSphere(
            motor.brazo.position + direccion,
            0.015f
        );

#if UNITY_EDITOR
        UnityEditor.Handles.color = color;

        UnityEditor.Handles.Label(
            motor.brazo.position + direccion + Vector3.up * 0.05f,
            $"{motor.nombre}\nÁngulo: {motor.anguloActual:F1}°\nCmd: {motor.comando}"
        );
#endif
    }
}