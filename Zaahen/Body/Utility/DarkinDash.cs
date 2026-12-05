using EntityStates;
using EntityStates.Mage;
using RoR2;
using RoR2.Skills;
using UnityEngine;
using UnityEngine.Networking;
using Zaahen.Body.OtherStates;

namespace Zaahen.Body.Utility;

class DarkinDashState : BaseZaahenState
{
		public float speedMult = 0.6f;
		public Ray flyRay;
		private Vector3 flyVector;
		public Vector3 effectPosition;
		public Vector3 rayDir;
		private float duration = 1.3f;
		public static AnimationCurve flyCurve;
		public bool wasJumpDown;
		public static GameObject blinkPrefab;
		public static GameObject muzzlePrefab;

		public override void OnEnter()
		{
			base.OnEnter();
			//Debug.Log($"{speedMult} remapped");
			if (!isAuthority) return;
			flyRay = GetAimRay();
			characterMotor.Motor.ForceUnground();
		}

		public override void OnExit()
		{
			base.OnExit();
			//log.LogDebug("dash exiting" + new StackTrace());
		}

		public override void FixedUpdate()
		{
			base.FixedUpdate();
			if (!isAuthority) return;
			if (fixedAge >= duration)
			{
				outer.SetNextStateToMain();
				return;
			}

			characterBody.isSprinting = true; //magic
			flyVector = flyRay.direction * speedMult;

			//log.LogDebug("flyVector: " + flyVector);
			characterMotor.rootMotion += flyVector * (moveSpeedStat * flyCurve.Evaluate(fixedAge / duration) * Time.deltaTime);

			//log.LogDebug("rootMotion: " + characterMotor.rootMotion);

			var motor = characterMotor as IPhysMotor;
			var motorVelocityAuthority = motor.velocityAuthority;
			motorVelocityAuthority.y = 0f;
			motor.velocityAuthority = motorVelocityAuthority;

			//log.LogDebug("Velo:" + motor.velocityAuthority);
		}

		public override InterruptPriority GetMinimumInterruptPriority() => InterruptPriority.PrioritySkill;
	}

public class DarkinDash : Concentric, ISkill
{
	public override async Task Initialize()
	{
		var curve = await LoadAsset<EntityStateConfiguration>("RoR2/Base/Mage/EntityStates.Mage.FlyUpState.asset");
		var field = typeof(DarkinDashState).GetField(nameof(DarkinDashState.flyCurve)); 
		DarkinDashState.flyCurve = (AnimationCurve) curve.serializedFieldsCollection.GetOrCreateField(nameof(FlyUpState.speedCoefficientCurve)).fieldValue.GetValue(field);
	}
	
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