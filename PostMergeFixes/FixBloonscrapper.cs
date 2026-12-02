using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Unity;

namespace UltimateCrosspathing.PostMergeFixes;

public class FixBloonscrapper : PostMergeFix
{
    public override void Apply(TowerModel model)
    {
        if (model.baseId != TowerType.Bloonscrapper) return;

        var top = model.tiers[0];
        var mid = model.tiers[1];

        // Only the top path changes these in vanilla, but merging with the bottom path can reset them
        if (top >= 4 && mid < 3 &&
            model.GetBehavior<BloonscrapperModel>() is { } scrapper &&
            Game.instance.model.GetTowerWithName($"{TowerType.Bloonscrapper}-{top}00")?.GetBehavior<BloonscrapperModel>() is { } vanilla)
        {
            scrapper.moabsBlockBloons = vanilla.moabsBlockBloons;
            scrapper.maxShredTime = vanilla.maxShredTime;
            scrapper.maxShredTimeFrames = vanilla.maxShredTimeFrames;
        }
    }
}
