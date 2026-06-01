using StackExchange.Redis;

namespace MvcApiElsatiCache.Helpers
{
    public class HelperCache
    {
        private static Lazy<ConnectionMultiplexer>
            CreateConnection = new Lazy<ConnectionMultiplexer>(() =>
            {
                return ConnectionMultiplexer.Connect("cache-coches.tri3nr.ng.0001.use1.cache.amazonaws.com:6379");
            });
        public static ConnectionMultiplexer Connection
        {
            get
            {
                return CreateConnection.Value;
            }
        }
            
    }
}
