using System.Collections;
using UnityEngine;

namespace SlopShotVR
{
    /// <summary>
    /// A shootable target. On hit it flashes, pops, plays a procedural ding,
    /// awards points, then respawns after a short delay.
    /// </summary>
    public class Target : MonoBehaviour
    {
        [SerializeField] int m_Points = 10;
        [SerializeField] float m_RespawnDelay = 1.2f;
        [SerializeField] float m_PopScale = 1.35f;
        [SerializeField] float m_PopDuration = 0.12f;

        Renderer m_Renderer;
        Material m_Material;
        Color m_BaseColor;
        Vector3 m_BaseScale;
        Coroutine m_RespawnRoutine;
        bool m_Hit;

        public int Points => m_Points;

        void Awake()
        {
            m_Renderer = GetComponent<Renderer>();
            if (m_Renderer != null)
            {
                // Unique instance so flashing one target does not affect others.
                m_Material = m_Renderer.material;
                m_BaseColor = m_Material.color;
            }
            m_BaseScale = transform.localScale;
        }

        public void OnHit()
        {
            if (m_Hit)
                return;
            m_Hit = true;

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(m_Points);
                ScoreManager.Instance.RegisterHit();
            }

            if (m_RespawnRoutine != null)
                StopCoroutine(m_RespawnRoutine);
            m_RespawnRoutine = StartCoroutine(HitReaction());
        }

        IEnumerator HitReaction()
        {
            // Flash white and pop outward.
            if (m_Material != null)
                m_Material.color = Color.white;
            transform.localScale = m_BaseScale * m_PopScale;

            yield return new WaitForSeconds(m_PopDuration);

            // Hide while respawning.
            gameObject.SetActive(false);
            if (m_Material != null)
                m_Material.color = m_BaseColor;
            transform.localScale = m_BaseScale;

            yield return new WaitForSeconds(m_RespawnDelay);

            gameObject.SetActive(true);
            m_Hit = false;
            m_RespawnRoutine = null;
        }
    }
}
