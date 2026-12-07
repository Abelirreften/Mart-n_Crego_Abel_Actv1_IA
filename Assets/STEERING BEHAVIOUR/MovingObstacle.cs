using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public Vector3 moveOffset = new Vector3(0f, 0f, 5f);
    public float speed = 1.4f;
    public float phaseOffset = 0f;

    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.position = startPos + moveOffset * Mathf.Sin(Time.time * speed + phaseOffset);
    }
}
