using EntityStates;
using RoR2.Skills;
using UnityEngine;
using Zaahen.Body.OtherStates;

namespace Zaahen.Body.Secondary;

public class XinZhaoThrustState : BaseZaahenState
{
    
}

public class XinZhaoThrust : Concentric, ISkill
{
    async Task<SkillDef> ISkill.BuildObject()
    {
        var skill = ScriptableObject.CreateInstance<SkillDef>();
        skill.icon= (await LoadAsset<Sprite>("zaahenassets:StabPull.png"));
        skill.skillName = "Secondary";
        skill.skillNameToken = ZaahenAsset.tokenPrefix + "SECONDARY1_NAME";
        skill.skillDescriptionToken = ZaahenAsset.tokenPrefix + "SECONDARY1_DESCRIPTION";
        skill.activationStateMachineName = "Weapon";
        skill.baseRechargeInterval = 4f;
        skill.beginSkillCooldownOnSkillEnd = true;
        skill.interruptPriority = InterruptPriority.Any;
        skill.mustKeyPress = true;
        skill.cancelSprintingOnActivation = false;
        skill.keywordTokens = default;
        return skill;
    }
    
    IEnumerable<Type> ISkill.GetEntityStates() => new[] { typeof(XinZhaoThrustState) };
}