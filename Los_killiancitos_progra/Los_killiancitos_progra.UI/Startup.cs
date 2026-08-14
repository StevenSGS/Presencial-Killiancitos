using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Los_killiancitos_progra.UI.Startup))]
namespace Los_killiancitos_progra.UI
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
