using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(SistemaVentasOnline.Startup))]
namespace SistemaVentasOnline
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
