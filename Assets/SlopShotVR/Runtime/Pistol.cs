using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace SlopShotVR
{
    /// <summary>
    /// Controller-mounted cartoon pistol. Polls the sibling NearFarInteractor's
    /// Select input reader (the rig uses InputActionReference bindings, not
    /// ActionBasedController) and fires a raycast from the muzzle on trigger
    /// pull, with a fire-rate limit, muzzle flash, sound and haptics.
    /// </summary>
    public class Pistol : MonoBehaviour
    {
        [SerializeField] float m_FireRate = 4f; // shots per second
        [SerializeField] float m_Range = 30f;
        [SerializeField] float m_HapticAmplitude = 0.6f;
        [SerializeField] float m_HapticDuration = 0.08f;

        Transform m_Muzzle;
        GameObject m_MuzzleFlash;
        AudioSource m_AudioSource;
        XRBaseInputInteractor m_Interactor;
        HapticImpulsePlayer m_Haptics;
        float m_NextFireTime;

        void Awake()
        {
            m_Muzzle = transform.Find("Muzzle");
            Transform flashTransform = transform.Find("MuzzleFlash");
            m_MuzzleFlash = flashTransform != null ? flashTransform.gameObject : null;
            if (m_MuzzleFlash != null)
                m_MuzzleFlash.SetActive(false);

            m_AudioSource = GetComponent<AudioSource>();
            if (m_AudioSource == null)
                m_AudioSource = gameObject.AddComponent<AudioSource>();

            // The NearFarInteractor is a sibling under the parent controller
            // GameObject (nested prefab), not an ancestor of the pistol.
            if (transform.parent != null)
                m_Interactor = transform.parent.GetComponentInChildren<XRBaseInputInteractor>();
            m_Haptics = GetComponentInParent<HapticImpulsePlayer>();
        }

        void Update()
        {
            if (m_Interactor == null)
                return;

            XRInputButtonReader select = m_Interactor.selectInput;
            if (select == null)
                return;

            // Fire while held, gated by the fire rate.
            if (select.ReadIsPerformed() && Time.time >= m_NextFireTime)
                Fire();
        }

        void Fire()
        {
            m_NextFireTime = Time.time + 1f / m_FireRate;

            if (ScoreManager.Instance != null)
                ScoreManager.Instance.RegisterShot();

            if (m_AudioSource != null)
                m_AudioSource.PlayOneShot(ProceduralAudio.ShotClip);

            if (m_Haptics != null)
                m_Haptics.SendHapticImpulse(m_HapticAmplitude, m_HapticDuration);

            if (m_MuzzleFlash != null)
                StartCoroutine(FlashMuzzle());

            Transform origin = m_Muzzle != null ? m_Muzzle : transform;
            if (Physics.Raycast(origin.position, origin.forward, out RaycastHit hit, m_Range))
            {
                Target target = hit.collider.GetComponentInParent<Target>();
                if (target != null)
                {
                    target.OnHit();
                    if (m_AudioSource != null)
                        m_AudioSource.PlayOneShot(ProceduralAudio.HitClip);
                }
            }
        }

        System.Collections.IEnumerator FlashMuzzle()
        {
            if (m_MuzzleFlash == null)
                yield break;
            m_MuzzleFlash.SetActive(true);
            yield return new WaitForSeconds(0.05f);
            m_MuzzleFlash.SetActive(false);
        }
    }
}
