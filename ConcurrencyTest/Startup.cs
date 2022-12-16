using ConcurrencyTest;
using Microsoft.Owin;
using Owin;


[assembly: OwinStartup(typeof(ConcurrencyTest.Startup))]

namespace ConcurrencyTest
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            UnityMvcActivator.Start();
        }
    }
}