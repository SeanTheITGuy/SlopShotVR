using TMPro;
using UnityEngine;

namespace SlopShotVR
{
    /// <summary>
    /// World-space score readout mounted above the counter. Refreshes from
    /// ScoreManager every frame (cheap for a single TextMeshPro label).
    /// </summary>
    public class ScoreDisplay : MonoBehaviour
    {
        [SerializeField] TextMeshPro m_Label;

        void Awake()
        {
            if (m_Label == null)
                m_Label = GetComponent<TextMeshPro>();
        }

        void Update()
        {
            if (m_Label == null || ScoreManager.Instance == null)
                return;

            ScoreManager sm = ScoreManager.Instance;
            m_Label.text = $"SCORE {sm.Score}\nShots {sm.ShotsFired}  Hits {sm.Hits}";
        }
    }
}
