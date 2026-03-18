using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Eduzo.Games.Wires
{
    public class WiresUIBubbleFlow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RectTransform bubbleContainer;
        [SerializeField] private Image bubblePrefab;

        [Header("Spawn Settings")]
        [SerializeField] private int poolSize = 20;
        [SerializeField] private float spawnInterval = 0.5f;

        [Header("Movement Settings")]
        [SerializeField] private float minSpeed = 30f;
        [SerializeField] private float maxSpeed = 80f;
        [SerializeField] private float horizontalDrift = 50f;

        [Header("Scale Settings")]
        [SerializeField] private float minScale = 0.5f;
        [SerializeField] private float maxScale = 1.2f;

        [Header("Fade Settings")]
        [SerializeField] private float fadeInTime = 0.5f;
        [SerializeField] private float fadeOutTime = 1f;

        private readonly List<BubbleData> bubblePool = new List<BubbleData>();
        private float spawnTimer;

        private float containerWidth;
        private float containerHeight;

        private struct BubbleData
        {
            public RectTransform rect;
            public Image image;
            public float speed;
            public float drift;
            public float lifetime;
            public float maxLifetime;
            public bool active;
        }

        private void Awake()
        {
            containerWidth = bubbleContainer.rect.width;
            containerHeight = bubbleContainer.rect.height;

            InitializePool();
        }

        private void InitializePool()
        {
            for (int i = 0; i < poolSize; i++)
            {
                Image bubble = Instantiate(bubblePrefab, bubbleContainer);
                bubble.gameObject.SetActive(false);

                BubbleData data = new BubbleData
                {
                    rect = bubble.rectTransform,
                    image = bubble,
                    active = false
                };

                bubblePool.Add(data);
            }
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            HandleSpawning(deltaTime);
            UpdateBubbles(deltaTime);
        }

        private void HandleSpawning(float deltaTime)
        {
            spawnTimer += deltaTime;

            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0f;
                SpawnBubble();
            }
        }

        private void SpawnBubble()
        {
            for (int i = 0; i < bubblePool.Count; i++)
            {
                if (!bubblePool[i].active)
                {
                    BubbleData data = bubblePool[i];

                    float startX = Random.Range(-containerWidth * 0.5f, containerWidth * 0.5f);
                    float startY = -containerHeight * 0.5f - 50f;

                    float scale = Random.Range(minScale, maxScale);

                    data.rect.anchoredPosition = new Vector2(startX, startY);
                    data.rect.localScale = Vector3.one * scale;

                    data.speed = Random.Range(minSpeed, maxSpeed);
                    data.drift = Random.Range(-horizontalDrift, horizontalDrift);
                    data.lifetime = 0f;
                    data.maxLifetime = containerHeight / data.speed + 2f;

                    Color c = data.image.color;
                    c.a = 0f;
                    data.image.color = c;

                    data.image.gameObject.SetActive(true);
                    data.active = true;

                    bubblePool[i] = data;
                    break;
                }
            }
        }

        private void UpdateBubbles(float deltaTime)
        {
            for (int i = 0; i < bubblePool.Count; i++)
            {
                if (!bubblePool[i].active) continue;

                BubbleData data = bubblePool[i];

                data.lifetime += deltaTime;

                Vector2 pos = data.rect.anchoredPosition;
                pos.y += data.speed * deltaTime;
                pos.x += Mathf.Sin(data.lifetime) * data.drift * deltaTime;

                data.rect.anchoredPosition = pos;

                UpdateFade(ref data);

                if (pos.y > containerHeight * 0.5f + 100f)
                {
                    data.image.gameObject.SetActive(false);
                    data.active = false;
                }

                bubblePool[i] = data;
            }
        }

        private void UpdateFade(ref BubbleData data)
        {
            Color c = data.image.color;

            if (data.lifetime < fadeInTime)
            {
                c.a = data.lifetime / fadeInTime;
            }
            else if (data.lifetime > data.maxLifetime - fadeOutTime)
            {
                float t = (data.maxLifetime - data.lifetime) / fadeOutTime;
                c.a = Mathf.Clamp01(t);
            }
            else
            {
                c.a = 1f;
            }

            data.image.color = c;
        }
    }
}