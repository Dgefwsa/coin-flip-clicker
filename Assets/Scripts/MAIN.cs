using System;
using Coins;
using DG.Tweening;
using Input;
using Services;
using UnityEngine;

public class MAIN : MonoBehaviour
{
    private IInputService _input;
    private ICoinsManager _coinsManager;
    private void Awake()
    {
        RegisterServices();

        DOTweenInit();
    }
    private void Start()
    {
        var container = AllServices.Container;
        
        
        _input = container.Single<IInputService>();
        _coinsManager = container.Single<ICoinsManager>();
    }
    private void DOTweenInit()
    {
        DOTween.Init();
        DOTween.defaultAutoPlay = AutoPlay.None;
    }
    private void RegisterServices()
    {
        ICoinsManager coinsManager = new CoinManager();
        IInputService input = new StandaloneInputService();
        
        var container = AllServices.Container;

        container.RegisterSingle(coinsManager);
        container.RegisterSingle(input);
    }

    private void Update()
    {
        if (_input.GetLeftMouseButtonDown())
        {
            var ray = Camera.main.ScreenPointToRay(_input.GetScreenMousePosition());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                var coin = _coinsManager.GetCoin(hit.colliderInstanceID);
                if (coin != null)
                {
                    _coinsManager.FlipCoin(coin);
                }
            }
        }
    }
}