using System;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Attack;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Attack.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Weapons;
using Il2CppAssets.Scripts.Models.Towers.Weapons.Behaviors;
using Il2CppAssets.Scripts.Unity;
using UltimateCrosspathing.Merging;

namespace UltimateCrosspathing.PostMergeFixes;

/// <summary>
/// Fix bloonscrapper attacks to all be air as long as bottom path tier 3 is purchased
/// TODO make the underlying merging algorithm actually able to do this?
/// </summary>
public class FixBloonscrapperAirUnit : PostMergeFix
{
    protected override int Order => 1;

    public override void Apply(TowerModel model)
    {
        if (model.baseId != TowerType.Bloonscrapper || !model.HasBehavior<AirUnitModel>()) return;

        var gameModel = Game.instance.model;
        var bot = model.tiers[2];

        foreach (var groundAttack in model.GetAttackModels().Where(a => !a.IsType<AttackAirUnitModel>()))
        {
            var airName = groundAttack.name.Replace(nameof(AttackModel), nameof(AttackAirUnitModel)).TrimEnd('_');

            if (gameModel.GetTower(model.baseId, 0, 0, bot).GetAttackModel(airName) is { } vanillaAirAttack)
            {
                var airAttack = model.GetAttackModel(airName);
                airAttack.SetWeapon(
                    BuildAirWeapon(model, airAttack, groundAttack, airName, vanillaAirAttack.weapons[0]));
            }
            else if (Enumerable.Range(bot + 1, 5 - bot)
                         .Select(tier => gameModel.GetTower(model.baseId, 0, 0, tier).GetAttackModel(airName))
                         .FirstOrDefault(attack => attack != null) is { } template)
            {
                model.AddBehavior(ConvertToAirUnitAttack(groundAttack, template));
            }

            model.RemoveBehavior(groundAttack);
        }

        model.UpdateTargetProviders();
    }

    private static WeaponModel BuildAirWeapon(TowerModel model, AttackModel airAttack, AttackModel groundAttack,
        string airName, WeaponModel vanillaAirWeapon)
    {
        var weapon = vanillaAirWeapon.Duplicate();

        var sameWeapon = vanillaAirWeapon.name == groundAttack.weapons[0].name;

        for (var path = 0; path < 2; path++)
        {
            var tier = model.tiers[path];
            if (tier == 0) continue;

            var crosspathTiers = new[] { 0, 0, model.tiers[2] };
            crosspathTiers[path] = Math.Min(tier, 2);
            MergeIn(model, weapon, GetVanillaWeapon(crosspathTiers, airName), vanillaAirWeapon);

            var ancestorTiers = new int[3];
            ancestorTiers[path] = crosspathTiers[path];
            while (ancestorTiers[path] < tier && GetVanillaWeapon(ancestorTiers, groundAttack.name) == null)
            {
                ancestorTiers[path]++;
            }

            if (ancestorTiers[path] < tier)
            {
                var groundTiers = new int[3];
                groundTiers[path] = tier;
                var groundTierAttack = GetVanillaAttack(groundTiers, groundAttack.name);
                var ancestorAttack = GetVanillaAttack(ancestorTiers, groundAttack.name);

                if (sameWeapon)
                {
                    MergeIn(model, weapon, groundTierAttack.weapons[0], ancestorAttack.weapons[0]);
                    MergeIgnoreTags(weapon, groundTierAttack.weapons[0], ancestorAttack.weapons[0]);
                }

                MergeFilters(airAttack, groundTierAttack, ancestorAttack);
            }
        }

        return weapon;
    }

    private static AttackModel ConvertToAirUnitAttack(AttackModel groundAttack, AttackModel template)
    {
        var templateWeapon = template.weapons[0];

        var airAttack = template.Duplicate();
        var weapon = groundAttack.weapons[0].Duplicate();

        weapon.SetEmission(templateWeapon.emission.Duplicate());
        weapon.fireWithoutTarget = templateWeapon.fireWithoutTarget;
        foreach (var behavior in templateWeapon.behaviors.Where(b => b.IsType<FireFromAirUnitModel>()))
        {
            weapon.AddBehavior(behavior.Duplicate());
        }

        airAttack.SetWeapon(weapon);
        airAttack.range = groundAttack.range;

        return airAttack;
    }

    private static void MergeIn(TowerModel model, WeaponModel target, WeaponModel right, WeaponModel ancestor)
    {
        if (right == null || ancestor == null) return;

        right = right.Duplicate();
        ancestor = ancestor.Duplicate();

        if (!right.emission.GetIl2CppType().Equals(target.emission.GetIl2CppType()))
        {
            right.SetEmission(target.emission.Duplicate());
            ancestor.SetEmission(target.emission.Duplicate());
        }

        DeepMerging.MergeMatchingModels(target, right, ancestor, model);
    }

    private static void MergeIgnoreTags(WeaponModel target, WeaponModel right, WeaponModel ancestor)
    {
        if (right.GetDescendant<AddToScrapperModel>() is not { } rightAddToScrapper ||
            ancestor.GetDescendant<AddToScrapperModel>() is not { } ancestorAddToScrapper ||
            rightAddToScrapper.ignoreTags == ancestorAddToScrapper.ignoreTags) return;

        foreach (var addToScrapper in target.GetDescendants<AddToScrapperModel>().ToList())
        {
            addToScrapper.ignoreTags = rightAddToScrapper.ignoreTags;
            addToScrapper.ignoreTagsArray = rightAddToScrapper.ignoreTagsArray;
        }
    }

    private static void MergeFilters(AttackModel target, AttackModel right, AttackModel ancestor)
    {
        var targetFilter = target.GetBehavior<AttackFilterModel>();
        var rightFilters = right.GetBehavior<AttackFilterModel>().filters;
        var ancestorFilters = ancestor.GetBehavior<AttackFilterModel>().filters;

        foreach (var removed in ancestorFilters.Where(filter => !rightFilters.Any(filter.IsEqual)))
        {
            if (targetFilter.filters.FirstOrDefault(removed.IsEqual) is { } filter)
            {
                targetFilter.RemoveFilter(filter);
            }
        }

        foreach (var added in rightFilters.Where(filter => !ancestorFilters.Any(filter.IsEqual)))
        {
            targetFilter.AddFilter(added.Duplicate());
        }
    }

    private static AttackModel GetVanillaAttack(int[] tiers, string attackName) =>
        Game.instance.model.GetTowerWithName($"{TowerType.Bloonscrapper}-{tiers.Printed()}").GetAttackModel(attackName);

    private static WeaponModel GetVanillaWeapon(int[] tiers, string attackName) =>
        GetVanillaAttack(tiers, attackName)?.weapons[0];
}