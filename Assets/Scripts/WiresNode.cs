using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Eduzo.Games.Wires
{
    public class WiresNode : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public int PairId;
        public bool IsLeft;

        public Image NodeImage;
        public Transform StartPoint;
        public TMP_Text NodeText;
        public ParticleSystem MatchParticle;

        private WiresGameManager wiresGameManager;

        public void Initialize(int pairId, string text, Sprite sprite, bool isLeft, WiresGameManager manager)
        {
            PairId = pairId;
            IsLeft = isLeft;
            NodeText.text = text;
            NodeImage.sprite = sprite;
            wiresGameManager = manager;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            wiresGameManager.StartConnection(this, eventData.position);
        }

        public void OnDrag(PointerEventData eventData)
        {
            wiresGameManager.UpdateConnection(eventData.position);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            wiresGameManager.EndConnection(eventData);
        }

        public void PlayMatchEffect()
        {
            if (MatchParticle != null)
            {
                MatchParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                MatchParticle.Play();
            }
        }
    }
}