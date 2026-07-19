using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using balala.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace balala.Relics;

// RegisterRelic 会把遗物注册进指定遗物池。
// RegisterCharacterStarterRelic 会把它作为 balalaCharacter 的初始遗物。
[RegisterRelic(typeof(KerillianRelicPool))]
[RegisterCharacterStarterRelic(typeof(Kerillian))]
public sealed class AmarantosFlower : ModRelicTemplate
{
    // 需要五回合
    public const int turnsThreshold = 5;
    private const string _turnsKey = "Turns";
    private const string _hpThresholdKey = "HpThreshold";

    // 是否激活播放动画
    private bool _isActivating;
    private int _turnsSeen;
    
    // 稀有度
    public override RelicRarity Rarity => RelicRarity.Starter;
    
    // UI显示计数
    public override bool ShowCounter => true;

    // 显示数值
    public override int DisplayAmount
    {
        get
        {
            if (!IsActivating)
            {
                return TurnsSeen;
            }
            return DynamicVars["Turns"].IntValue;
        }
    }

    // 遗物动态数值
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[3]
    {
        new HealVar(3),
        new DynamicVar("Turns", 5m),
        new DynamicVar("HpThreshold", 50m)
    };
    
    // 刷新UI
    private bool IsActivating
    {
        get
        {
            return _isActivating;
        }
        set
        {
            AssertMutable();
            _isActivating = value;
            InvokeDisplayAmountChanged();
        }
    }
    
    // SL时记录数值
    [SavedProperty]
    public int TurnsSeen
    {
        get
        {
            return _turnsSeen;
        }
        set
        {
            AssertMutable();
            _turnsSeen = value;
            InvokeDisplayAmountChanged();
        }
    }

    // ★ 检查是否满足半血条件 ★
    private bool IsBelowHalfHealth()
    {
        Creature creature = Owner.Creature;
        int thresholdPercent = (int)DynamicVars["HpThreshold"].BaseValue;  // 50
        int thresholdHp = (int)((decimal)creature.MaxHp * (thresholdPercent / 100m));
        return creature.CurrentHp <= thresholdHp;
    }

    // 行动代码：添加半血检测
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        // 检查是否轮到当前玩家
        if (participants.Contains(Owner.Creature))
        {
            // 只有生命低于 50% 时才计数 
            if (IsBelowHalfHealth())
            {
                TurnsSeen = (TurnsSeen + 1) % DynamicVars["Turns"].IntValue;
                base.Status = ((TurnsSeen == DynamicVars["Turns"].IntValue - 1) ? RelicStatus.Active : RelicStatus.Normal);
                
                if (TurnsSeen == 0)
                {
                    _ = TaskHelper.RunSafely(DoActivateVisuals());
                    await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
                }
            }
            else
            {
                // 生命不低于 50% 时，重置计数器，不发光
                TurnsSeen = 0;
                Status = RelicStatus.Normal;
            }
        }
    }

    // 激活动画
    private async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Cmd.Wait(1f);
        IsActivating = false;
    }
    
    // 生命值变化时检查状态
    public override Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (creature != Owner.Creature)
        {
            return Task.CompletedTask;
        }
        if (!CombatManager.Instance.IsInProgress)
        {
            return Task.CompletedTask;
        }
        
        // 如果生命低于 50%，且计数器在累计中，显示 Active
        if (IsBelowHalfHealth() && TurnsSeen > 0)
        {
            Status = RelicStatus.Active;
        }
        else
        {
            Status = RelicStatus.Normal;
        }
        
        return Task.CompletedTask;
    }
    


    // 图片资源统一放在 AssetProfile 里配置。
    // 三个路径可以先指向同一张图。后续有高清图或轮廓图时再拆开。
    public override RelicAssetProfile AssetProfile => new(
        // 小图标（原版 85x85）。
        IconPath: $"{Entry.ResPath}/images/relics/{GetType().Name}.png",
        // 轮廓图标（原版 85x85）。
        IconOutlinePath: $"{Entry.ResPath}/images/relics/{GetType().Name}.png",
        // 大图标（原版 256x256）。
        BigIconPath: $"{Entry.ResPath}/images/relics/{GetType().Name}.png");
}
