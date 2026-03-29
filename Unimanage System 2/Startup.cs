using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Unimanage_System_2.Startup))]
namespace Unimanage_System_2
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
