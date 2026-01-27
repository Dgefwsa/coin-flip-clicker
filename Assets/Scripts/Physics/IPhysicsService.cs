using Coins;
using Services;
using UnityEngine;

namespace Physics
{
    public interface IPhysicsService : IService
    {
        public Coin RaycastCoin(Vector3 origin);
    }
}
