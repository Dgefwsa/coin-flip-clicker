using System;
using Coins;
using DG.Tweening;
using Input;
using Physics;
using Score;
using Score.UI;
using Services;
using UnityEngine;

public class MAIN : MonoBehaviour
{
    
    [SerializeField]private ScoreUI _scoreUI;
    private IInputService _input;
    private ICoinsManager _coinsManager;
    private IPhysicsService _physics;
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
        _physics = container.Single<IPhysicsService>();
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
        IPhysicsService physics = new PhysicsService(coinsManager);
        IScoreManager score = new ScoreManager(_scoreUI);
        
        var container = AllServices.Container;

        container.RegisterSingle(coinsManager);
        container.RegisterSingle(input);
        container.RegisterSingle(physics);
        container.RegisterSingle(score);
    }

    private void Update()
    {
        if (_input.GetLeftMouseButtonDown())
        {

            var coin = _physics.RaycastCoin(_input.GetScreenMousePosition());
            
            if (coin) _coinsManager.FlipCoin(coin);
            else _coinsManager.FlipCoin();
        }
    }
}
