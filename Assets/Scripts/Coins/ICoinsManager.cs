using Services;
using UnityEngine;

namespace Coins
{
    public interface ICoinsManager : IService
    {
        public void RegisterCoin(Coin coin, int instanceId);
        public void UnregisterCoin(int instanceId);
        
        public Coin GetCoin(int instanceId = -1);

        public void FlipCoin(Coin coin);
        public void FlipCoin();
    }
}
