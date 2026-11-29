using EntityStates;
using RoR2;

namespace Zaahen.Body.OtherStates;

public class BaseZaahenState : BaseSkillState
{
    public bool IsKeyDownAuthority()
    {
        var slot = skillLocator.FindSkillSlot(activatorSkillSlot);
        return slot == SkillSlot.None ? inputBank.interact.down : this.IsKeyDownAuthority(skillLocator, inputBank);
    }
}