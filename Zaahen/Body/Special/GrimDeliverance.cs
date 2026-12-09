using EntityStates;
using RoR2;
using RoR2.Projectile;
using RoR2.Skills;
using UnityEngine;
using Zaahen.Body.OtherStates;

namespace Zaahen.Body.Special;
//BeginArrowRain : BaseBeginArrowBarrage
//ArrowRain : BaseArrowBarrage
public class GrimDeliveranceWindUpState : BaseZaahenState //BeginArrowRain : BaseBeginArrowBarrage
{
	private Transform modelTransform;
	public float basePrepDuration = 0.25f;
	public float blinkDuration = 0.3f;
	public float jumpCoefficient = 25f;
	public static GameObject blinkPrefab;

	public Vector3 blinkVector = new Vector3(0f, 0.25f, 0f);
	private Vector3 worldBlinkVector;
	private float prepDuration;
	private bool beginBlink;
	private CharacterModel selfcharacterModel;
	private HurtBoxGroup selfhurtboxGroup;
	private GameObject arrowCluster;
	protected CameraTargetParams.AimRequest aimRequest;
	private static readonly int BeginArrowRainStateHash = Animator.StringToHash("BeginArrowRain");
	private static readonly int BeginArrowRainParamHash = Animator.StringToHash("BeginArrowRain.playbackRate");
	public override InterruptPriority GetMinimumInterruptPriority()
	{
		return InterruptPriority.Skill;
	}

	public override void OnEnter()
	{
		base.OnEnter();
		//Util.PlaySound(blinkSoundString, base.gameObject);
		modelTransform = GetModelTransform();
		if (modelTransform)
		{
			selfcharacterModel = modelTransform.GetComponent<CharacterModel>();
			selfhurtboxGroup = modelTransform.GetComponent<HurtBoxGroup>();
		}
		prepDuration = basePrepDuration / attackSpeedStat;
		PlayAnimation("FullBody, Override", BeginArrowRainStateHash, BeginArrowRainParamHash, prepDuration);
		if (base.characterMotor)
		{
			(characterMotor as IPhysMotor).velocityAuthority = Vector3.zero;
		}
		if (base.cameraTargetParams)
		{
			aimRequest = base.cameraTargetParams.RequestAimType(CameraTargetParams.AimType.Aura);
		}
		Vector3 direction = GetAimRay().direction;
		direction.y = 0f;
		direction.Normalize();
		Vector3 up = Vector3.up;
		worldBlinkVector = Matrix4x4.TRS(base.transform.position, Util.QuaternionSafeLookRotation(direction, up), new Vector3(1f, 1f, 1f)).MultiplyPoint3x4(blinkVector) - base.transform.position;
		worldBlinkVector.Normalize();
	}

	private void CreateBlinkEffect(Vector3 origin)
	{
		EffectData effectData = new EffectData();
		effectData.rotation = Util.QuaternionSafeLookRotation(worldBlinkVector);
		effectData.origin = origin;
		EffectManager.SpawnEffect(blinkPrefab, effectData, transmit: false);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.fixedAge >= prepDuration && !beginBlink)
		{
			beginBlink = true;
			CreateBlinkEffect(base.transform.position);
			if (selfcharacterModel)
			{
				selfcharacterModel.invisibilityCount++;
			}
			if (selfhurtboxGroup)
			{
				selfhurtboxGroup.hurtBoxesDeactivatorCounter++;
			}
		}
		if (beginBlink && base.characterMotor)
		{
			(characterMotor as IPhysMotor).velocityAuthority = Vector3.zero;
			base.characterMotor.rootMotion += worldBlinkVector * (base.characterBody.baseJumpPower * jumpCoefficient * GetDeltaTime());
		}
		if (base.fixedAge >= blinkDuration + prepDuration && base.isAuthority)
		{
			outer.SetNextStateToMain();
		}
	}

	public override void OnExit()
	{
		CreateBlinkEffect(base.transform.position);
		modelTransform = GetModelTransform();
		if (modelTransform)
		{
			TemporaryOverlayInstance temporaryOverlayInstance = TemporaryOverlayManager.AddOverlay(modelTransform.gameObject);
			temporaryOverlayInstance.duration = 0.6f;
			temporaryOverlayInstance.animateShaderAlpha = true;
			temporaryOverlayInstance.alphaCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
			temporaryOverlayInstance.destroyComponentOnEnd = true;
			temporaryOverlayInstance.originalMaterial = LegacyResourcesAPI.Load<Material>("Materials/matHuntressFlashBright");
			temporaryOverlayInstance.AddToCharacterModel(modelTransform.GetComponent<CharacterModel>());
			TemporaryOverlayInstance temporaryOverlayInstance2 = TemporaryOverlayManager.AddOverlay(modelTransform.gameObject);
			temporaryOverlayInstance2.duration = 0.7f;
			temporaryOverlayInstance2.animateShaderAlpha = true;
			temporaryOverlayInstance2.alphaCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
			temporaryOverlayInstance2.destroyComponentOnEnd = true;
			temporaryOverlayInstance2.originalMaterial = LegacyResourcesAPI.Load<Material>("Materials/matHuntressFlashExpanded");
			temporaryOverlayInstance2.AddToCharacterModel(modelTransform.GetComponent<CharacterModel>());
		}
		if (beginBlink)
		{
			if (selfcharacterModel)
			{
				selfcharacterModel.invisibilityCount--;
			}
			if (selfhurtboxGroup)
			{
				HurtBoxGroup hurtBoxGroup = selfhurtboxGroup;
				int hurtBoxesDeactivatorCounter = hurtBoxGroup.hurtBoxesDeactivatorCounter - 1;
				hurtBoxGroup.hurtBoxesDeactivatorCounter = hurtBoxesDeactivatorCounter;
			}
		}
		if (arrowCluster)
		{
			arrowCluster.SetActive(value: false);
		}
		aimRequest?.Dispose();
		base.OnExit();
	}
}

public class GrimDeliveranceZoomState : IndicatorSpellState
{
	public class TheGreatSealingState : IndicatorSpellState
	{
		public EffectManagerHelper? chargeEffectInstance;
		public static GameObject muzzleEffect;
		private Vector3 currentPosition;
		public override float duration => 10f;
		public override float failedCastCooldown => 1f;
		private uint soundID;
		private GameObject indicator;

		public override void Fire(Vector3 targetPosition)
		{
			base.Fire(targetPosition);
			
		}

		public override void OnEnter()
		{
			base.OnEnter();
			var muzzleTransform = FindModelChild("MuzzleCenter");
			if (!muzzleTransform) return;
			//soundID = AkSoundEngine.PostEvent(1275107278, base.gameObject);
			chargeEffectInstance = EffectManagerZaahen.GetAndActivatePooledEffect(muzzleEffect, muzzleTransform,
				true, new EffectData() { rootObject = muzzleTransform.gameObject, scale = 0.1f });
			
			if (isAuthority)
			{
				currentPosition = characterBody.corePosition;
				indicatorPosition = ballPosition;
				duration = (currentPosition - storedPosition).magnitude;
				duration = Util.Remap(duration, 0f, 100f, 0.2f, 0.6f);
				characterDirection.forward = storedPosition;
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			if (chargeEffectInstance != null) chargeEffectInstance.ReturnToPool();
			//AkSoundEngine.StopPlayingID(soundID);
			//EffectManager.SimpleMuzzleFlash(Concentric.GetEffect<SealingMuzzleFlash>().WaitForCompletion(), gameObject, "MuzzleCenter", false);
		}
	}
}

public class GrimDeliverance : Concentric, ISkill
{
	public override async Task Initialize()
	{
		await base.Initialize();
		GrimDeliveranceWindUpState.blinkPrefab = await LoadAsset<GameObject>("RoR2/Base/Huntress/HuntressDisplayBlinkEffect.prefab");
	}
	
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
    
    IEnumerable<Type> ISkill.GetEntityStates() => new[] { typeof(GrimDeliveranceWindUpState) };
}