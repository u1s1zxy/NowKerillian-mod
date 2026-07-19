using balala.balalaCode.Powers;
using balala.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;


namespace balala.balalaCode.Cards;

// RegisterCard 会把这张牌交给 RitsuLib 自动注册。
// RegisterCharacterStarterCard 会把它追加进 balalaCharacter 的初始卡组。
[RegisterCard(typeof(KerillianCardPool))]
public class IncreasedPower : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Power;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    // 目标类型
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;
    
    // 卡图资源。
    // 如果你按这行代码写，文件名就对应 balala/images/cards/balalaStrike.png。
    // 这里的 res://balala/... 是 Godot 资源路径，对应的是你的资源文件夹名字。
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png");

    // ★ 使用 DynamicVar 替代 MagicVar ★
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Magic", 1m)  // 层数：1 层
    ];

    public IncreasedPower() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 引入buff
        await PowerCmd.Apply<IncreasedPowerPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // 本牌减一费
        EnergyCost.UpgradeBy(-1);
    }
}