using MonoGame.Runtime.Browser.WebGL2;
using System.Runtime.Versioning;
using System.Threading.Tasks;

namespace SnakeSurvivalGame.Web
{
    [SupportedOSPlatform("browser")]
    internal static class Program
    {
        private static async Task Main()
        {
            await BrowserGame.RunAsync(new SnakeSurvivalGame.Shared.Game1());
        }
    }
}
