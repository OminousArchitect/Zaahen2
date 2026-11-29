using EntityStates;
using RoR2;
using RoR2.Skills;
using UnityEngine;
using UnityEngine.Networking;
using Zaahen.Body.OtherStates;

namespace Zaahen.Body.Primary;

public class DarkinGlaiveState : BaseZaahenState
{
    internal float hitPauseDuration;
    internal float hopVelocity = 1f;
    internal string animParameter = "Slash.playbackRate";
    internal float hitPauseTimer;
    internal bool isInHitPause;
    internal BaseState.HitStopCachedState hitStopCachedState;
    internal Animator animator;
    internal float stopwatch;
    internal OverlapAttack attack;
    internal bool hitCallback;
    internal float theDamage;
    internal GameObject hitEffectPrefab;
    internal HitBoxGroup hitBoxGroup;
    internal DamageType damageType = DamageType.Generic;
    internal DamageColorIndex damageColor = DamageColorIndex.Default;
    internal Vector3 forceVector = Vector3.back * 100;
    internal float attackStopwatch;
    internal int maximumOverlapTargets = 100;
    
    private float duration;
    private float baseDuration = 0.65f;
    private float meleeDamage = 2.1f; 
    private float minimumSwingDelay = 0.25f;
    private Transform modelTransform;
    private GameObject hitEffect;
    private static bool hasAttacked;
    private string RightHand = "hand.r";
    private string LeftHand = "hand.l";
    private static bool slashed;
        
    public override void OnEnter()
    {
        base.OnEnter();
        animator = base.GetModelAnimator();
        modelTransform = base.GetModelTransform();
        isInHitPause = false;
        StartAimMode();
        hitPauseDuration = EntityStates.Merc.GroundLight.hitPauseDuration / base.attackSpeedStat;
        duration = baseDuration / base.attackSpeedStat;
        theDamage = meleeDamage;
        animParameter = "Slash.playbackRate";
        hitEffectPrefab = hitEffect;
        hitBoxGroup = modelTransform.GetComponent<HitBoxGroup>();
        
        attack = NewOverlapAttack();
    }
        
    internal OverlapAttack NewOverlapAttack()
    {
        var attack = new OverlapAttack();
        attack.procChainMask = default(ProcChainMask);
        attack.procCoefficient = 1.1f;
        attack.attacker = base.gameObject;
        attack.inflictor = base.gameObject;
        attack.teamIndex = base.characterBody.teamComponent.teamIndex;
        attack.damage = base.characterBody.damage * theDamage;
        attack.forceVector = forceVector; // what is this?
        attack.hitEffectPrefab = this.hitEffectPrefab;
        attack.isCrit = base.characterBody.RollCrit();
        attack.damageColorIndex = damageColor;
        attack.damageType = DamageTypeCombo.Generic;
        attack.maximumOverlapTargets = 100;
        attack.hitBoxGroup = hitBoxGroup;
        return attack;
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        this.hitPauseTimer -= Time.fixedDeltaTime;
        if (hitCallback)
        {
            if (!this.isInHitPause)
            {
                if (!base.isGrounded)
                {
                    base.SmallHop(base.characterMotor, hopVelocity);
                }
                hitStopCachedState = base.CreateHitStopCachedState(base.characterMotor, this.animator, animParameter);
                hitPauseTimer = this.hitPauseDuration / this.attackSpeedStat;
                isInHitPause = true;
            }
        }
        base.ConsumeHitStopCachedState(this.hitStopCachedState, base.characterMotor, this.animator);
        this.isInHitPause = false;
        if (!isInHitPause)
        {
            attackStopwatch += Time.fixedDeltaTime;
            stopwatch += Time.fixedDeltaTime;
            if (animator)
            {
                animator.speed = 1;
            }
        }
        else
        {
            if (animator)
            {
                animator.speed = 0;
            }
        }
    }
}

public class DarkinGlaive : Concentric, ISkill
{
    async Task<SkillDef> ISkill.BuildObject()
    {
        var skill = ScriptableObject.CreateInstance<SkillDef>();
        skill.icon= (await LoadAsset<Sprite>("zaahenassets:DarkinGlaive1.png"));
        skill.skillName = "Primary";
        skill.skillNameToken = ZaahenAsset.tokenPrefix + "PRIMARY1_NAME";
        skill.skillDescriptionToken = ZaahenAsset.tokenPrefix + "PRIMARY1_DESCRIPTION";
        skill.activationStateMachineName = "Weapon";
        skill.baseRechargeInterval = 4f;
        skill.beginSkillCooldownOnSkillEnd = true;
        skill.interruptPriority = InterruptPriority.Any;
        skill.mustKeyPress = true;
        skill.cancelSprintingOnActivation = false;
        skill.keywordTokens = default;
        return skill;
    }
    
    IEnumerable<Type> ISkill.GetEntityStates() => new[] { typeof(DarkinGlaiveState) };
}