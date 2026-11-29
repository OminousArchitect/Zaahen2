using EntityStates;
using RoR2.Skills;
using UnityEngine;
using Zaahen.Body.OtherStates;

namespace Zaahen.Body.Utility;

public class DarkinDashState : BaseZaahenState
{
    
}

public class DarkinDash : Concentric, ISkill
{
    async Task<SkillDef> ISkill.BuildObject()
    {
        var skill = ScriptableObject.CreateInstance<SkillDef>();
        skill.icon= (await LoadAsset<Sprite>("zaahenassets:DarkinDash.png"));
        skill.skillName = "Utility";
        skill.skillNameToken = ZaahenAsset.tokenPrefix + "UTILITY1_NAME";
        skill.skillDescriptionToken = ZaahenAsset.tokenPrefix + "UTILITY1_DESCRIPTION";
        skill.activationStateMachineName = "Weapon";
        skill.baseRechargeInterval = 4f;
        skill.beginSkillCooldownOnSkillEnd = true;
        skill.interruptPriority = InterruptPriority.Any;
        skill.mustKeyPress = true;
        skill.cancelSprintingOnActivation = false;
        skill.keywordTokens = default;
        return skill;
    }
    
    IEnumerable<Type> ISkill.GetEntityStates() => new[] { typeof(DarkinDashState) };
}