using Curupira2D;
using Myra;
using SnakeSurvivalGame.Shared.Scenes;

namespace SnakeSurvivalGame.Shared
{
    public class Game1 : GameCore
    {
        public Game1()
            : base(
                  width: 360,
                  height: 648,
#if DEBUG
                  debugOptions: new Curupira2D.Diagnostics.DebugOptions { DebugActive = true },
#endif
                  disabledExit: true)
        {
            Window.IsBorderless = false;
        }

        protected override void LoadContent()
        {
            // Myra
            MyraEnvironment.Game = this;

            SetScene<MenuScene>();

            base.LoadContent();
        }
    }
}
