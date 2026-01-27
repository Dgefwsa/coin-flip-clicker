using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Coins
{
    public class CoinManager : ICoinsManager
    {
        private readonly Dictionary<int, Coin> _coins = new Dictionary<int, Coin>();

        public void RegisterCoin(Coin coin, int instanceId)
        {
            _coins.Add(instanceId, coin);
        }
        public void UnregisterCoin(int instanceId)
        {
            if(_coins.ContainsKey(instanceId))
                _coins.Remove(instanceId);
        }
        public Coin GetCoin(int instanceId = -1) => _coins.GetValueOrDefault(instanceId);
        public void FlipCoin(Coin coin)
        {
            coin.DoFlip();
        }
        public void FlipCoin()
        {
            var coins = _coins.Where(c => !c.Value.IsFlipping);
            var coin = coins.ElementAt(Random.Range(0, coins.Count() - 1)).Value; // :)
            coin.DoFlip();
        }
    }
}
