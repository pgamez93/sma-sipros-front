using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Sipros.Startup))]
namespace Sipros
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            //ConfigureAuth(app);
        }
    }
}
