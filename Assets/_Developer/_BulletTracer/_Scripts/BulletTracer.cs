using UnityEngine;

public class BulletTracer : MonoBehaviour
{
    private Vector3 m_Target;
    private float m_Speed;

    public void Initialize(
        Vector3 target,
        float speed)
    {
        m_Target = target;
        m_Speed = speed;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            m_Target,
            m_Speed * Time.deltaTime);

        if (Vector3.Distance(
                transform.position,
                m_Target) < 0.05f)
        {
            Destroy(gameObject);
        }
    }
}