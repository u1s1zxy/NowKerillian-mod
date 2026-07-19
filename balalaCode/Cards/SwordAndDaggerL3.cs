using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using balala.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.CardPools;
using System.Linq;

namespace balala.Cards;

// RegisterCard 会把这张牌交给 RitsuLib 自动注册。
// RegisterCharacterStarterCard 会把它追加进 balalaCharacter 的初始卡组。
[RegisterCard(typeof(KerillianCardPool))]
public sealed class SwordAndDaggerL3 : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Attack;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Token;
    // 目标类型（AnyEnemy 表示任意敌人）。
    private const TargetType CardTarget = TargetType.AnyEnemy;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = false;

    // 卡图资源。
    // 如果你按这行代码写，文件名就对应 balala/images/cards/balalaStrike.png。
    // 这里的 res://balala/... 是 Godot 资源路径，对应的是你的资源文件夹名字。
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png");

    
    // CanonicalVars 翻译是“规范值”，指卡牌的基础数值。
    // 添加一个 DamageVar 意为指定卡牌的基础伤害是多少；它会自动绑定到本地化里的 {Damage:diff()} 占位符。
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3, ValueProp.Move)
    ];
    
    // 添加打击标签
    protected override HashSet<CardTag> CanonicalTags => new() { CardTag.Strike };

    public SwordAndDaggerL3() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
    
    
    // 添加消耗和虚无
    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword>
    {
        CardKeyword.Exhaust,
        CardKeyword.Ethereal
    };
    
    
    // 打出时的效果逻辑。
    // 塔2使用了 async 和 await 来控制效果逻辑顺序执行，和尖塔1的 action 类似。
    // DamageCmd.Attack 会按当前 DynamicVars.Damage 的值造成攻击伤害。
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this,cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
        
        // 生成衍生牌，这里是剑匕轻击四型
        if (CombatState != null)
        {
            ModCardTemplate? generatedCard = await SwordAndDaggerL4.CreateInHand(Owner, CombatState);
    
            // 如果剑匕轻击三型被升级了，生成的剑匕轻击四型也是升级的
            if (base.IsUpgraded && generatedCard != null)
            {
                CardCmd.Upgrade(generatedCard);
            }
        }
    }

    
    // 升级后的效果逻辑。
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1);
    }
    
    
    //被生成的调用
    public static async Task<ModCardTemplate?> CreateInHand(Player owner, ICombatState combatState)
    {
        // 直接创建单张卡牌
        ModCardTemplate card = combatState.CreateCard<SwordAndDaggerL3>(owner);
    
        // 添加到手牌
        await CardPileCmd.AddGeneratedCardsToCombat(new[] { card }, PileType.Hand, owner);
    
        return card;
    }
}
