using Curupira2D.ECS;
using Curupira2D.ECS.Components.Drawables;
using Curupira2D.ECS.Systems;
using Curupira2D.ECS.Systems.Attributes;
using Microsoft.Xna.Framework;
using SnakeSurvivalGame.Shared.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SnakeSurvivalGame.Shared.Systems
{
    [RequiredComponent(typeof(BlockControllerSystem), typeof(SpriteComponent))]
    public sealed class BlockControllerSystem(IEnumerable<Vector2> blocksPosition) : Curupira2D.ECS.System, ILoadable
    {
        public void LoadContent()
        {
            if (!blocksPosition?.Any() ?? true)
                return;

            var blockSource = SnakeSurvivalGameHelper.GetSnakeTextureSource(SnakeTexture.Block);

            foreach (var block in blocksPosition)
                Scene.CreateEntity($"{Guid.NewGuid()}", block, SnakeSurvivalGameHelper.BlockGroupName)
                    .AddComponent(new SpriteComponent(SnakeSurvivalGameHelper.SnakeSurvivalGameTextures, sourceRectangle: blockSource));
        }
    }
}
