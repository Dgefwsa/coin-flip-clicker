namespace Services
{
    public class AllServices
    {
        private static AllServices _instance;
        public static AllServices Container => _instance ??= new AllServices();
        
        public void RegisterSingle<TService>(TService impl) where TService : IService =>
        Impl<TService>.ServiceInstance = impl;
        
        public TService Single<TService>() where TService : IService =>
        Impl<TService>.ServiceInstance;
        
        private class Impl<TService> where TService : IService
        {
            public static TService ServiceInstance;
        }

    }
}
