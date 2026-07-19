using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;

namespace balala.balalaCode.Powers;

public class IncreasedPowerPower : ModPowerTemplate
{
    private const string _damageIncreaseKey = "DamageIncrease";

    // ★ 能力类型：增益 ★
    public override PowerType Type => PowerType.Buff;

    // ★ 堆叠类型：计数器（可叠加层数） ★
    public override PowerStackType StackType => PowerStackType.Counter;

    // ★ 动态变量：伤害增加百分比（默认 15%） ★
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[1]
    {
        new DynamicVar("DamageIncrease", 15m)  // 15% 伤害提升
    };

    // ★ 修改伤害：增加 15% ★
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        // 只对拥有此能力的生物（玩家）造成的伤害生效
        if (Owner != dealer)
        {
            return 1m;  // 不是自己造成的伤害，不修改
        }

        // 只对能力攻击生效（或移除这个条件，让所有攻击都生效）
        // 如果需要所有攻击都生效，注释掉这个判断
        if (!props.IsPoweredAttack())
        {
            return 1m;
        }

        // ★ 伤害增加 15% ★
        // ★ 每层 +15%，多层叠加 ★
        decimal increasePerStack = DynamicVars["DamageIncrease"].BaseValue;  // 15
        decimal totalIncrease = increasePerStack * Amount;  // 15% × 层数
        return (100m + totalIncrease) / 100m;
    }
    
    
    //战斗结束移除
    public override Task AfterCombatEnd(CombatRoom _)
    {
         return PowerCmd.Remove(this); 
    }
}