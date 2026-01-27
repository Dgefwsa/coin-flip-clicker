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
        public bool IsFlipping => _flipTween.IsPlaying();
        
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
            var jumpTween = transform.DOJump(transform.position, _jumpPower, 1, _jumpDuration);
            var shakeTween = transform.DOShakeRotation(_jumpDuration, 1, 1, 1);
            var rotateTween = transform.DORotate(new Vector3(0, 0, 720), _jumpDuration, RotateMode.FastBeyond360);
            var rotateSequence = DOTween.Sequence();
            rotateSequence.SetAutoKill(false);
            rotateSequence.Append(shakeTween);
            rotateSequence.Join(rotateTween);
            _flipTween.Append(jumpTween);
            _flipTween.Join(rotateSequence);
        }

        private void OnDestroy()
        {
            _flipTween.Kill();
            
            foreach (Collider collider3d in GetComponentsInChildren<Collider>(true))
                _coinManager.UnregisterCoin(collider3d.GetInstanceID());
        }

        public void DoFlip()
        {
            if (!_flipTween.IsPlaying())
                _flipTween.Play();
        }
    }
}
