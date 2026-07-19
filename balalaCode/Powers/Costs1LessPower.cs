using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;



namespace balala.balalaCode.Powers;
public class Costs1LessPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars => 
        new List<DynamicVar> { new DynamicVar("Stacks", 1m) };

    // ★ 打出卡牌后触发 ★
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardModel card = cardPlay.Card;
        
        // 只处理攻击牌
        if (card.Type != CardType.Attack)
        {
            return;
        }
        
        // 层数 > 0 时减层数
        if (Amount > 0)
        {
            Amount -= 1;
            
            if (Amount <= 0)
            {
                await PowerCmd.Remove(this);
            }
        }
    }

    // ★ 修改费用：层数 > 0 时攻击牌费用 -1 ★
    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card.Type == CardType.Attack && card.Owner == Owner.Player && Amount > 0)
        {
            modifiedCost = Math.Max(0, originalCost - 1m);
            return true;
        }
        
        modifiedCost = originalCost;
        return false;
    }
        
}