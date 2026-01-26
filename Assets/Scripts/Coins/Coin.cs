using System;
using DG.Tweening;
using Services;
using UnityEngine;

namespace Coins
{
    public class Coin : MonoBehaviour
    {
        [SerializeField] private int _jumpPower;
        [SerializeField] private int _jumpDuration;
        private ICoinsManager _coinManager;
        private Sequence _flipTween;
        private void Start()
        {
            _coinManager = AllServices.Container.Single<ICoinsManager>();

            foreach (Collider collider3d in GetComponentsInChildren<Collider>(true))
                _coinManager.RegisterCoin(this, collider3d.GetInstanceID());
            
            InitFlipTween();
        }
        private void InitFlipTween()
        {
            _flipTween = DOTween.Sequence();
            _flipTween.SetAutoKill(false);
            _flipTween.onComplete += () => _flipTween.Rewind();
            _flipTween.Append(transform.DOJump(transform.position, _jumpPower, 1, _jumpDuration, false));
        }

        private void OnDestroy()
        {
            _flipTween.Kill();
            
            foreach (Collider collider3d in GetComponentsInChildren<Collider>(true))
                _coinManager.UnregisterCoin(collider3d.GetInstanceID());
        }

        public void DoFlip()
        {
            _flipTween.Play();
        }
    }
}
