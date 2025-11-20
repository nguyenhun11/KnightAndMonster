using UnityEngine;

public class Enemies : MonoBehaviour
{
    [SerializeField] private float EnemiesSpeed;
    [SerializeField] private float Distance;
    private Vector3 StartPos;
    private bool MovingRight = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float Left = StartPos.x - Distance;
        float Right = StartPos.x + Distance;
        if (MovingRight)
        {
            transform.Translate(Vector2.right * EnemiesSpeed * Time.deltaTime);
            if (transform.position.x >= Right)
            {
                MovingRight = false;
                Flip();
            }
        }
        else
        {
            transform.Translate(Vector2.left * EnemiesSpeed * Time.deltaTime);
            if (transform.position.x <= Left)
            {
                MovingRight = true;
                Flip();
            }
        }
    }
    private void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
