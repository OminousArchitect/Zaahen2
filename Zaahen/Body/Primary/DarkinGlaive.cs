using EntityStates;
using RoR2;
using RoR2.Skills;
using UnityEngine;
using UnityEngine.Networking;
using Zaahen.Body.OtherStates;

namespace Zaahen.Body.Primary;

public class DarkinGlaiveState : MeleeAttackBase
{
    private float timer;
    private Animator animator;
    private bool comboDone;
    public override void OnEnter()
    {
        if (swingIndex == 2) isFinalSwing = true;
        hitboxGroupName = !isFinalSwing ? "PrimaryGroup" : "Q3Group";
        damageType = DamageTypeCombo.GenericPrimary;
        //damageCoefficient = HenryStaticValues.swordDamageCoefficient;
        procCoefficient = 1f;
        pushForce = 300f;
        bonusForce = Vector3.zero;
        animator = GetModelAnimator();
        comboDone = false;
        animator.SetBool("isAttacking", true);

        switch (swingIndex)
        {
            case 0:
                attackStartPercentTime = 0.35f;
                attackEndPercentTime = 0.4f;
                animator.SetInteger("animSwingIndex", 1);
                break;
            case 1:
                attackStartPercentTime = 0.35f;
                attackEndPercentTime = 0.4f;
                animator.SetInteger("animSwingIndex", 2);
                break;
            case 2:
                attackStartPercentTime = 0.35f;
                attackEndPercentTime = 0.4f;
                animator.SetInteger("animSwingIndex", 3);
                break;
        }
        //0-1 multiplier of baseduration, used to time when the hitbox is out (usually based on the run time of the animation)
        //for example, if attackStartPercentTime is 0.5, the attack will start hitting halfway through the ability. if baseduration is 3 seconds, the attack will start happening at 1.5 seconds
        attackStartPercentTime = 0.3f;
        attackEndPercentTime = 0.4f;

        //this is the point at which the attack can be interrupted by itself, continuing a combo
        earlyExitPercentTime = 0.7f;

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
        switch (swingIndex)
        {
            case 0:
                PlayAnimation("FullBody, Override", "Primary" + (1+ swingIndex), playbackRateParam, 0.7f, 0.07f);
                break;
            case 1:
                PlayAnimation("FullBody, Override", "Primary" + (1+ swingIndex), playbackRateParam, duration, 0.1f);
                break;
            case 2:
                PlayAnimation("FullBody, Override", "Primary" + (1+ swingIndex), playbackRateParam, 0.7f, 0.1f);
                break;
        }
    }

    protected override void ModifyOverlapAttack(OverlapAttack attack)
    {
        
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        timer += Time.fixedDeltaTime;
        log.LogDebug($"{timer}");
        log.LogDebug($"isAttacking is {animator.GetBool("isAttacking")}");
        log.LogDebug($"animatorSwing {animator.GetInteger("animSwingIndex")}");

        if (timer >= 0.5f)
        {
            animator.SetBool("isAttacking", false); 
        }
    }

    public override void OnExit()
    {
        base.OnExit();
    }
}

public class DarkinGlaive : Concentric, ISkill
{
    async Task<SkillDef> ISkill.BuildObject()
    {
        var skill = ScriptableObject.CreateInstance<SteppedSkillDef>();
        skill.icon= (await LoadAsset<Sprite>("zaahenassets:DarkinGlaive1.png"));
        skill.skillName = "Primary";
        skill.skillNameToken = ZaahenAsset.tokenPrefix + "PRIMARY1_NAME";
        skill.skillDescriptionToken = ZaahenAsset.tokenPrefix + "PRIMARY1_DESCRIPTION";
        skill.activationStateMachineName = "Weapon";
        skill.baseRechargeInterval = 0f;
        skill.beginSkillCooldownOnSkillEnd = true;
        skill.interruptPriority = InterruptPriority.Any;
        skill.mustKeyPress = false;
        skill.cancelSprintingOnActivation = false;
        skill.keywordTokens = default;
        skill.stepCount = 3;
        return skill;
    }
    
    IEnumerable<Type> ISkill.GetEntityStates() => new[] { typeof(DarkinGlaiveState) };
}