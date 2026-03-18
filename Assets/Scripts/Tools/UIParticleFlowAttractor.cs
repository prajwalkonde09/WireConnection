using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class UIParticleFlowAttractor : MonoBehaviour
{
    private ParticleSystem ps;
    private ParticleSystem.Particle[] particles;

    public RectTransform startTarget;
    public RectTransform endTarget;

    public float speed = 6f;
    public bool loop = true;

    private int aliveCount;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
    }

    void LateUpdate()
    {
        if (startTarget == null || endTarget == null)
            return;

        if (particles == null || particles.Length < ps.main.maxParticles)
            particles = new ParticleSystem.Particle[ps.main.maxParticles];

        aliveCount = ps.GetParticles(particles);

        float step = speed * Time.deltaTime;

        // Convert world → LOCAL of particle system
        RectTransform parentRect = transform as RectTransform;

        Vector2 startLocal;
        Vector2 endLocal;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            RectTransformUtility.WorldToScreenPoint(null, startTarget.position),
            null,
            out startLocal
        );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            RectTransformUtility.WorldToScreenPoint(null, endTarget.position),
            null,
            out endLocal
        );

        for (int i = 0; i < aliveCount; i++)
        {
            particles[i].position = Vector3.LerpUnclamped(
                particles[i].position,
                endLocal,
                step
            );

            Vector3 dir = (endLocal - startLocal).normalized;

            // Force direction (removes drift)
            particles[i].velocity = dir * speed * 50f;

            // Loop back for continuous current
            if (loop && Vector3.Distance(particles[i].position, endLocal) < 2f)
            {
                particles[i].position = startLocal;
            }
        }

        ps.SetParticles(particles, aliveCount);
    }

    public void Initialize(RectTransform start, RectTransform end)
    {
        startTarget = start;
        endTarget = end;

        ps.Clear();
        ps.Play();
    }

    public void Stop()
    {
        ps.Stop();
    }
}