using EntityStates;
using RoR2;
using RoR2.Skills;
using UnityEngine;
using Zaahen.Body.OtherStates;
using Zaahen.Body.Primary;

namespace Zaahen.Body.Secondary;

public class XinZhaoThrustState : MeleeAttackBase
{
    public override void OnEnter()
    {
        hitboxGroupName = "SecondaryGroup";
        damageType = DamageTypeCombo.GenericSecondary | DamageType.Stun1s;
        //damageCoefficient = HenryStaticValues.swordDamageCoefficient;
        procCoefficient = 1f;
        pushForce = 300f;
        bonusForce = Vector3.zero;
        baseDuration = 1f;

        //0-1 multiplier of baseduration, used to time when the hitbox is out (usually based on the run time of the animation)
        //for example, if attackStartPercentTime is 0.5, the attack will start hitting halfway through the ability. if baseduration is 3 seconds, the attack will start happening at 1.5 seconds
        attackStartPercentTime = 0.2f;
        attackEndPercentTime = 0.4f;

        //this is the point at which the attack can be interrupted by itself, continuing a combo
        earlyExitPercentTime = 0.6f;

        hitStopDuration = 0.012f;
        attackRecoil = 0.5f;
        hitHopVelocity = 4f;

        swingSoundString = "HenrySwordSwing";
        hitSoundString = "";
        muzzleString = swingIndex % 2 == 0 ? "SwingLeft" : "SwingRight";
        playbackRateParam = "Slash.playbackRate";
        //swingEffectPrefab = HenryAssets.swordSwingEffect;
        //hitEffectPrefab = HenryAssets.swordHitImpactEffect;
        //impactSound = HenryAssets.swordHitSoundEvent.index;
        base.OnEnter();
    }

    protected override void PlayAttackAnimation()
    {
        PlayAnimation("FullBody, Override", "W Thrust", playbackRateParam, duration);
    }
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