using BTD_Mod_Helper.Api.Data;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Api.ModOptions;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Abilities.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Unity;

namespace UltimateCrosspathing.PostMergeFixes;

/// <summary>
/// Middle path tier 3+ switches from holding Bloons to collecting scrap, which merging only half applies when another
/// path is also tier 3+. This fully applies whichever mode the setting chooses.
/// </summary>
public class FixBloonscrapperScrapMode : PostMergeFix, IModSettings
{
    public static readonly ModSettingBool BloonscrapperScrapMode = new(false)
    {
        displayName = "Bloonscrapper Scrap Mode",
        description = "When a Bloonscrapper has tier 3+ in its middle path alongside tier 3+ in another path, " +
                      "whether it collects scrap like the middle path (enabled) or holds Bloons like the other paths (disabled).",
        requiresRestart = true,
        icon = VanillaSprites.BloonscrapperIcon
    };

    private const int ScrapModeTier = 3;

    // Runs after FixBloonscrapperAirUnit
    protected override int Order => 2;

    public override void Apply(TowerModel model)
    {
        if (model.baseId != TowerType.Bloonscrapper || model.tiers[1] < ScrapModeTier) return;

        var top = model.tiers[0];
        var mid = model.tiers[1];
        var bot = model.tiers[2];

        var otherPathConflicts = top >= ScrapModeTier || bot >= ScrapModeTier;
        var scrapMode = !otherPathConflicts || BloonscrapperScrapMode;

        var gameModel = Game.instance.model;
        var baseTower = gameModel.GetTowerFromId(model.baseId);
        var modeTower = scrapMode ? gameModel.GetTower(model.baseId, 0, mid) : gameModel.GetTower(model.baseId, top);
        var bottomTower = gameModel.GetTower(model.baseId, 0, 0, bot);

        var scrapper = model.GetBehavior<BloonscrapperModel>();
        var modeScrapper = modeTower.GetBehavior<BloonscrapperModel>();
        scrapper.isScrapMode = scrapMode;
        scrapper.scrapToCashOnRoundEnd = modeScrapper.scrapToCashOnRoundEnd;
        scrapper.scrapToCashValue = modeScrapper.scrapToCashValue;
        scrapper.maxCapacity = modeScrapper.maxCapacity * bottomTower.GetBehavior<BloonscrapperModel>().maxCapacity /
                               baseTower.GetBehavior<BloonscrapperModel>().maxCapacity;
        scrapper.overfillPercentage = modeScrapper.overfillPercentage;

        var modeAddToScrapper = modeTower.GetDescendant<AddToScrapperModel>();
        foreach (var addToScrapper in model.GetDescendants<AddToScrapperModel>().ToList())
        {
            addToScrapper.isScrapMode = scrapMode;
            addToScrapper.scrapPerLayer = modeAddToScrapper.scrapPerLayer;
            addToScrapper.giveScrapOnDamage = modeAddToScrapper.giveScrapOnDamage;
            addToScrapper.ignoreTags = modeAddToScrapper.ignoreTags;
            addToScrapper.ignoreTagsArray = modeAddToScrapper.ignoreTagsArray;
        }

        if (!scrapMode)
        {
            var scrapTower = gameModel.GetTower(model.baseId, 0, mid);
            var scrapScrapper = scrapTower.GetBehavior<BloonscrapperModel>();
            var scrapCapacity = scrapScrapper.maxCapacity;
            var scrap = scrapCapacity * scrapper.maxCapacity / modeScrapper.maxCapacity;

            foreach (var ability in model.GetAbilities())
            {
                ability.RemoveBehavior<BloonscrapperAbilityBehaviorModel>();

                if (ability.GetBehavior<ScrapToCashModel>() is { } scrapToCash)
                {
                    var cash = gameModel.GetTower(TowerType.BananaFarm, 0, 5).GetDescendant<ImfLoanModel>().Duplicate();
                    cash.amount = scrap * scrapScrapper.scrapToCashValue * scrapper.cashMultiplier;
                    ability.RemoveBehavior(scrapToCash);
                    ability.AddBehavior(cash);
                }

                foreach (var scrapProjectile in ability.GetDescendants<ScrapProjectileModel>().ToList())
                {
                    scrapProjectile.preLoadedScrap = scrap;
                    scrapProjectile.maxDisplayScale = 1 + (scrapProjectile.maxDisplayScale - 1) *
                        scrapper.maxCapacity / scrapCapacity;
                }
            }
        }

        model.towerSelectionMenuThemeId = modeTower.towerSelectionMenuThemeId != baseTower.towerSelectionMenuThemeId
            ? modeTower.towerSelectionMenuThemeId
            : bottomTower.towerSelectionMenuThemeId;
    }
}