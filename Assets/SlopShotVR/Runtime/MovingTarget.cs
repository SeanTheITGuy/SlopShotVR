using UnityEngine;

namespace SlopShotVR
{
    /// <summary>
    /// Moves a target back and forth along the local X axis, ping-ponging
    /// between the configured bounds. Hit handling is inherited from Target.
    /// </summary>
    public class MovingTarget : Target
    {
        [SerializeField] float m_Speed = 1.2f;
        [SerializeField] float m_Range = 1.5f;

        Vector3 m_Center;
        float m_Offset;

        void Start()
        {
            m_Center = transform.position;
        }

        void Update()
        {
            if (!gameObject.activeInHierarchy)
                return;

            m_Offset += m_Speed * Time.deltaTime;
            float x = Mathf.PingPong(m_Offset, m_Range * 2f) - m_Range;
            transform.position = new Vector3(m_Center.x + x, m_Center.y, m_Center.z);
        }
    }
}
