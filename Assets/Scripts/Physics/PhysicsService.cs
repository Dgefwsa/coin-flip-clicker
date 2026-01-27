using Coins;
using Services;
using UnityEngine;

namespace Physics
{
    public class PhysicsService : IPhysicsService
    {
        private ICoinsManager _coins;

        public PhysicsService(ICoinsManager coins)
        {
            _coins = coins;
        }
        
        public Coin RaycastCoin(Vector3 origin)
        {
            var ray = Camera.main.ScreenPointToRay(origin);
            var hit = UnityEngine.Physics.Raycast(ray, out RaycastHit hitInfo);
            
            var coin = _coins.GetCoin(hitInfo.colliderInstanceID);
            return coin != null ? coin : null;
        }
    }
}
