using EntityStates;
using RoR2;
using RoR2.Skills;
using UnityEngine;
using UnityEngine.Networking;
using Zaahen.Body.OtherStates;

namespace Zaahen.Body.Primary;
public class DarkinGlaiveState : BasicMeleeAttack, SteppedSkillDef.IStepSetter
{
	public int step;
	public float bloom;
	public static float recoilAmplitude = 1f;
	public static float baseDurationBeforeInterruptable = 0.55f;
	public static float comboFinisherhitPauseDuration = 0.12f;
	public static float comboFinisherDamageCoefficient = 4f;
	public static float comboFinisherBloom = 0.3f;
	public static float comboFinisherBaseDurationBeforeInterruptable = 1f;
	public static string slash1Sound;
	public static string slash3Sound;
	private string animationStateName;
	private float durationBeforeInterruptable;
	private bool hasGrantedBuff;
	private bool isComboFinisher => step == 2;

	void SteppedSkillDef.IStepSetter.SetStep(int i)
	{
		step = i;
	}

	public override void OnEnter()
	{
		if (isComboFinisher)
		{
			//swingEffectPrefab = comboFinisherSwingEffectPrefab;
			hitPauseDuration = comboFinisherhitPauseDuration;
			damageCoefficient = comboFinisherDamageCoefficient;
			bloom = comboFinisherBloom;
		}

		base.OnEnter();
		base.characterDirection.forward = GetAimRay().direction;
		durationBeforeInterruptable = (isComboFinisher
			? (comboFinisherBaseDurationBeforeInterruptable / attackSpeedStat)
			: (baseDurationBeforeInterruptable / attackSpeedStat));
	}

	public override void AuthorityModifyOverlapAttack(OverlapAttack overlapAttack)
	{
		base.AuthorityModifyOverlapAttack(overlapAttack);
		overlapAttack.damageType.damageSource = DamageSource.Primary;
	}

	public override void PlayAnimation()
	{
		animationStateName = "";
		string soundString = null;
		switch (step)
		{
			case 0:
				animationStateName = "Slash1";
				soundString = slash1Sound;
				break;
			case 1:
				animationStateName = "Slash2";
				soundString = slash1Sound;
				break;
			case 2:
				animationStateName = "Slash3";
				soundString = slash3Sound;
				break;
		}

		float num = Mathf.Max(duration, 0.2f);
		PlayCrossfade("Gesture, Additive", animationStateName, "Slash.playbackRate", num, 0.05f);
		PlayCrossfade("Gesture, Override", animationStateName, "Slash.playbackRate", num, 0.05f);
		Util.PlaySound(soundString, base.gameObject);
	}

	public override void OnMeleeHitAuthority()
	{
		base.OnMeleeHitAuthority();
		base.characterBody.AddSpreadBloom(bloom);
		if (!hasGrantedBuff && isComboFinisher)
		{
			hasGrantedBuff = true;
			base.characterBody.AddTimedBuffAuthority(RoR2Content.Buffs.CrocoRegen.buffIndex, 0.5f);
		}
	}

	public override void BeginMeleeAttackEffect()
	{
		swingEffectMuzzleString = animationStateName;
		AddRecoil(-0.1f * recoilAmplitude, 0.1f * recoilAmplitude, -1f * recoilAmplitude, 1f * recoilAmplitude);
		base.BeginMeleeAttackEffect();
	}

	public override void OnSerialize(NetworkWriter writer)
	{
		base.OnSerialize(writer);
		writer.Write((byte)step);
	}

	public override void OnDeserialize(NetworkReader reader)
	{
		base.OnDeserialize(reader);
		step = reader.ReadByte();
	}

	public override InterruptPriority GetMinimumInterruptPriority()
	{
		if (!(base.fixedAge < durationBeforeInterruptable))
		{
			return InterruptPriority.Skill;
		}
		return InterruptPriority.PrioritySkill;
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