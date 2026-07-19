using balala.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace balala.Relics;

[RegisterRelic(typeof(KerillianRelicPool))]
[RegisterCharacterStarterRelic(typeof(Kerillian))]
public sealed class Stamina : ModRelicTemplate
{
    // ★ 保存数值 ★
    private int _counter = 3;  // 初始值 3
    private const int MinCounter = 0;
    private const int MaxCounter = 3;

    public override RelicRarity Rarity => RelicRarity.Starter;
    
    public override bool ShowCounter => true;
    public override int DisplayAmount => _counter;

    // 每回合开始时 +1
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature))
        {
            IncreaseCounter(1);
        }
    }

    // 战斗胜利时 +1
    public override async Task AfterCombatVictory(CombatRoom _)
    {
        if (!Owner.Creature.IsDead)
        {
            IncreaseCounter(1);
        }
    }
    
    // 增加计数器（带上限）
    public void IncreaseCounter(int amount = 1)
    {
        _counter = Math.Min(MaxCounter, _counter + amount);  // ← 加上限
        InvokeDisplayAmountChanged();
    }

    // 减少计数器（带下限）
    public void DecreaseCounter(int amount = 1)
    {
        _counter = Math.Max(MinCounter, _counter - amount);  // ← 加下限
        InvokeDisplayAmountChanged();
    }

    // 设置计数器
    public void SetCounter(int value)
    {
        _counter = value;
        InvokeDisplayAmountChanged();  // 刷新 UI
    }

    // 获取当前值
    public int GetCounter() => _counter; 
}