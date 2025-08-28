using UnityEngine;

public class Movimiento : MonoBehaviour
{
    public enum Axis { X, Y, Z }
    public Axis moveAxis = Axis.X;

    public float speed = 2f;       // m/s
    public float distance = 5f;    // recorrido total ida+vuelta

    private Vector3 startPos;
    private Vector3 axisVec;
    private float half;
    private float t = 0f;
    private int dir = 1;

    void Awake()
    {
        startPos = transform.position;
        half = distance * 0.5f;

        switch (moveAxis)
        {
            case Axis.X: axisVec = Vector3.right; break;
            case Axis.Y: axisVec = Vector3.up; break;
            case Axis.Z: axisVec = Vector3.forward; break;
        }
    }

    // Método público para mover el pez
    public void Move(float deltaTime)
    {
        t += dir * speed * deltaTime;

        if (t > half) { t = half; dir = -1; Flip(); }
        if (t < -half) { t = -half; dir = 1; Flip(); }

        transform.position = startPos + axisVec * t;
    }

    void Flip()
    {
        if (moveAxis == Axis.Y)
            transform.Rotate(180f, 0f, 0f, Space.Self);
        else
            transform.Rotate(0f, 180f, 0f, Space.Self);
    }
}