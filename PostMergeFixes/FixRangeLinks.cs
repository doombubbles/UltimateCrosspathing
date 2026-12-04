using System.Collections.Generic;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Projectiles;

namespace UltimateCrosspathing.PostMergeFixes;

/// <summary>
/// Merging can leave stray LinkProjectileRadiusToTowerRangeModels when their names include the tower name
/// </summary>
public class FixRangeLinks : PostMergeFix
{
    protected override int Order => 3;

    public override void Apply(TowerModel model)
    {
        var links = model.GetBehaviors<LinkProjectileRadiusToTowerRangeModel>().ToList();
        if (links.Count <= 1) return;

        var projectileNames = model.behaviors
            .Where(behavior => !behavior.IsType<LinkProjectileRadiusToTowerRangeModel>())
            .SelectMany(behavior => behavior.GetDescendants<ProjectileModel>().ToList())
            .Select(projectile => projectile.name)
            .ToHashSet();

        var seen = new HashSet<(string, float, float)>();
        var kept = new List<LinkProjectileRadiusToTowerRangeModel>();
        foreach (var link in links)
        {
            if (seen.Add((link.projectileModel.name, link.projectileRadiusOffset, link.displayRadius)))
            {
                kept.Add(link);
            }
            else
            {
                model.RemoveBehavior(link);
            }
        }

        foreach (var link in kept.Where(link => !projectileNames.Contains(link.projectileModel.name)))
        {
            if (kept.Any(other => projectileNames.Contains(other.projectileModel.name) &&
                                  other.projectileRadiusOffset == link.projectileRadiusOffset))
            {
                model.RemoveBehavior(link);
            }
        }
    }
}
