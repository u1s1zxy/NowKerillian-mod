using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using balala.Characters;
using balala.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using MegaCrit.Sts2.Core.Models.Characters;

namespace balala.Cards;

// 防御牌和打击一样注册到角色卡池，并作为 4 张初始卡加入角色卡组。
[RegisterCard(typeof(KerillianCardPool))]
[RegisterCharacterStarterCard(typeof(Kerillian), 4)]
public sealed class SwordAndDaggerGuard : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Skill;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Common;
    // 目标类型（Self 表示自己）。
    private const TargetType CardTarget = TargetType.Self;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;

    // ★ 静态变量：记录本回合已打出的招架牌数量 ★
    // ★ 静态变量：记录本回合已打出的 Guard 标签牌数量 ★
    private static int _guardCardsPlayedThisTurn = 0;

    public override bool GainsBlock => true;
    

    // 卡图资源。
    // 如果你按这行代码写，文件名就对应 balala/images/cards/balalaDefend.png。
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/{GetType().Name}.png");

    // 同时拥有 Defend 和 Guard 标签
    protected override HashSet<CardTag> CanonicalTags => new() 
    { 
        CardTag.Defend,
        (CardTag)Enum.Parse(typeof(CardTag), "Guard") 
    };

    // 卡牌基础数值。
    // BlockVar 会绑定到本地化里的 {Block:diff()}，升级时文本会自动显示差值。
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(9m, ValueProp.Move)
    ];

    public SwordAndDaggerGuard() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }

    // ★ 全局钩子：任何卡牌打出后都会触发，自动检测 Guard 标签 ★
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardModel playedCard = cardPlay.Card;
        
        // ★ 检测打出的卡牌是否带有 Guard 标签 ★
        if (HasGuardTag(playedCard))
        {
            _guardCardsPlayedThisTurn++;
        }
    }

    // ★ 检测卡牌是否有 Guard 标签 ★
    private bool HasGuardTag(CardModel card)
    {
        try
        {
            var guardTag = (CardTag)Enum.Parse(typeof(CardTag), "Guard");
            return card.Tags.Contains(guardTag);
        }
        catch
        {
            return false;
        }
    }

    
    // 打出时的效果逻辑，这里是获得格挡。
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获取遗物 
        var relic = Owner.GetRelic<Stamina>();
    
        // 安全检查：如果遗物不存在或计数器 < 1，卡牌无法打出
        if (relic == null || relic.GetCounter() < 1)
        {
            return;  // 无法打出，直接返回
        }
    
        // 消耗计数器（先减再生成，防止中途出错） 
        relic.DecreaseCounter(1);
        
        // 获得格挡
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    // 升级后的效果逻辑。
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
    }
    
    // ★ 修改费用：若本回合打出的 Guard（招架）牌小于1张，本牌费用为0 ★
    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card is SwordAndDaggerGuard && _guardCardsPlayedThisTurn < 1)
        {
            modifiedCost = 0;
            return true;
        }
        
        modifiedCost = originalCost;
        return false;
    }

    // ★ 每回合开始时重置计数器 ★
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature))
        {
            _guardCardsPlayedThisTurn = 0;
        }
    }
}
