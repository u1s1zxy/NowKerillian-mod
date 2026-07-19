using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using balala.Characters;
using balala.Relics;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace balala.Cards;

// RegisterCard 会把这张牌交给 RitsuLib 自动注册。
// RegisterCharacterStarterCard 会把它追加进 balalaCharacter 的初始卡组。
[RegisterCard(typeof(KerillianCardPool))]
[RegisterCharacterStarterCard(typeof(Kerillian), 1)]
public sealed class SwiftLongbowShot : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Common;
    // 目标类型（AnyEnemy 表示任意敌人）。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;
    
    
    // 卡图资源。
    // 如果你按这行代码写，文件名就对应 balala/images/cards/balalaStrike.png。
    // 这里的 res://balala/... 是 Godot 资源路径，对应的是你的资源文件夹名字。
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png");

    // CanonicalVars 翻译是“规范值”，指卡牌的基础数值。
    // 添加一个 DamageVar 意为指定卡牌的基础伤害是多少；它会自动绑定到本地化里的 {Damage:diff()} 占位符。
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1)
    ];

    // 添加打击标签
    protected override HashSet<CardTag> CanonicalTags => new() { CardTag.Strike };

    public SwiftLongbowShot() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    // 打出时的效果逻辑。
    // 塔2使用了 async 和 await 来控制效果逻辑顺序执行，和尖塔1的 action 类似。
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获取遗物 
        var relic = Owner.GetRelic<AmmoReserve>();
    
        // 安全检查：如果遗物不存在或计数器 < 1，卡牌无法打出
        if (relic == null || relic.GetCounter() < 1)
        {
            return;  // 无法打出，直接返回
        }
    
        // 消耗计数器（先减再生成，防止中途出错） 
        relic.DecreaseCounter(1);
        
        // 生成飞镞+，数量由 CardsVar 控制，全部升级
        for (int i = 0; i < DynamicVars.Cards.IntValue; i++)
        {
            if (CombatState != null)
            {
                var generatedCard = await SwiftArrow.CreateInHand(Owner, CombatState);
                if (generatedCard != null)
                {
                    CardCmd.Upgrade(generatedCard);
                }
                await Cmd.Wait(0.15f);
            }
        }
    }

    // 升级后的效果逻辑。
    protected override void OnUpgrade()
    {
        // 本牌减一费
        base.EnergyCost.UpgradeBy(-1);
    }
}
