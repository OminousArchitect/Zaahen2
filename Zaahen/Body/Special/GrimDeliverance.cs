using EntityStates;
using RoR2.Skills;
using UnityEngine;
using Zaahen.Body.OtherStates;

namespace Zaahen.Body.Special;

public class GrimDeliveranceState : BaseZaahenState
{
    
}

public class GrimDeliverance : Concentric, ISkill
{
    async Task<SkillDef> ISkill.BuildObject()
    {
        var skill = ScriptableObject.CreateInstance<SkillDef>();
        skill.icon= (await LoadAsset<Sprite>("zaahenassets:Ultimate.png"));
        skill.skillName = "Special";
        skill.skillNameToken = ZaahenAsset.tokenPrefix + "SPECIAL1_NAME";
        skill.skillDescriptionToken = ZaahenAsset.tokenPrefix + "SPECIAL1_DESCRIPTION";
        skill.activationStateMachineName = "Weapon";
        skill.baseRechargeInterval = 4f;
        skill.beginSkillCooldownOnSkillEnd = true;
        skill.interruptPriority = InterruptPriority.Any;
        skill.mustKeyPress = true;
        skill.cancelSprintingOnActivation = false;
        skill.keywordTokens = default;
        return skill;
    }
    
    IEnumerable<Type> ISkill.GetEntityStates() => new[] { typeof(GrimDeliveranceState) };
}