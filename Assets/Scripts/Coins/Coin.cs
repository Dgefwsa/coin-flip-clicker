using System;
using DG.Tweening;
using Services;
using UnityEngine;

namespace Coins
{
    public class Coin : MonoBehaviour
    {
        private ICoinsManager _coinManager;
        private Sequence _flipTween;
        private void Start()
        {
            _coinManager = AllServices.Container.Single<ICoinsManager>();

            foreach (Collider collider3d in GetComponentsInChildren<Collider>(true))
                _coinManager.RegisterCoin(this, collider3d.GetInstanceID());
            
            _flipTween = DOTween.Sequence();
            _flipTween.SetAutoKill(false);
            _flipTween.Append(transform.DOJump(transform.position, 4, 1, 2f, false));
        }

        private void OnDestroy()
        {
            foreach (Collider collider3d in GetComponentsInChildren<Collider>(true))
                _coinManager.UnregisterCoin(collider3d.GetInstanceID());
        }

        public void DoFlip()
        {
            _flipTween.Play();
        }
    }
}
