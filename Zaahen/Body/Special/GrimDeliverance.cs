using EntityStates;
using RoR2;
using RoR2.Projectile;
using RoR2.Skills;
using UnityEngine;
using UnityEngine.Networking;
using Zaahen.Body.OtherStates;

namespace Zaahen.Body.Special;
//BeginArrowRain : BaseBeginArrowBarrage
//ArrowRain : BaseArrowBarrage
public class GrimDeliveranceWindUpState : BaseZaahenState //BeginArrowRain : BaseBeginArrowBarrage
{
	private Transform modelTransform;
	public float blinkDuration = 0.3f;
	public float jumpCoefficient = 5f;
	private float stateDuration = 0.25f;
	public static GameObject blinkPrefab;
	private Vector3 upwardMult = new Vector3(0.5f, 0.5f, 0.5f);

	public Vector3 blinkVector = new Vector3(0f, 1f, 0f);
	private Vector3 worldBlinkVector;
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
		//PlayAnimation("FullBody, Override", BeginArrowRainStateHash, BeginArrowRainParamHash, stateDuration);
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
		if (base.fixedAge >= stateDuration && !beginBlink)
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
		if (base.fixedAge >= 0.3f + stateDuration && base.isAuthority) //0.3f coeff is base from Huntress
		{
			outer.SetNextState(new GrimDeliveranceTargetState() {} );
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
		aimRequest?.Dispose();
		base.OnExit();
	}
}

public class GrimDeliveranceTargetState : IndicatorSpellState
{
	
	public EffectManagerHelper? chargeEffectInstance;
	public static GameObject muzzleEffect;
	private Vector3 currentPosition;
	private Vector3 indicatorPosition;
	private float lerpMoveTimeCoeff;
	private MonoBehaviour behaviour;
	public override float failedCastCooldown => 1f;
	private uint soundID;

	public override void OnEnter()
	{
		base.OnEnter();
		//var muzzleTransform = FindModelChild("MuzzleCenter");
		//if (!muzzleTransform) return;
		//soundID = AkSoundEngine.PostEvent(1275107278, base.gameObject);
		//chargeEffectInstance = EffectManagerZaahen.GetAndActivatePooledEffect(muzzleEffect, muzzleTransform, true, new EffectData() { rootObject = muzzleTransform.gameObject, scale = 0.1f });
		behaviour = characterBody.GetComponent<ZaahenBehaviour>();
		if (isAuthority)
		{
			currentPosition = characterBody.corePosition;
			lerpMoveTimeCoeff = (currentPosition - indicatorPosition).magnitude;
			lerpMoveTimeCoeff = Util.Remap(lerpMoveTimeCoeff, 0f, 100f, 0.2f, 0.6f);
			characterDirection.forward = indicatorPosition;
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		characterMotor.Motor.SetPosition(this.transform.position);
		(characterMotor as IPhysMotor).velocityAuthority = Vector3.zero; //freeze in air
		 
		if (isAuthority && duration != 0 && fixedAge >= duration || inputBank.skill4.justPressed)
		{
			
			outer.SetNextState(new GrimDeliveranceZoomState()
			{
				lerpTimeCoeff = lerpMoveTimeCoeff,
				currentPos = currentPosition,
				targetPos = ummPosition
			});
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

public class GrimDeliveranceZoomState : BaseZaahenState
{
	public Vector3 currentPos;
	public Vector3 targetPos;
	public float lerpTimeCoeff;
	private bool zoomed;

	public override void OnExit()
	{
		base.OnExit();
		if (base.characterMotor)
		{
			base.characterMotor.disableAirControlUntilCollision = false; //Huntress blink uses this idk if we need it
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();

		if (base.characterMotor && base.characterDirection)
		{
			(characterMotor as IPhysMotor).velocityAuthority = Vector3.zero;

			if (!zoomed)
			{
				SetPosition(Vector3.Lerp(currentPos, targetPos, base.fixedAge / lerpTimeCoeff));
				/*if (!waterFx)
				{
					waterFx = EffectManagerKamunagi.GetAndActivatePooledEffect(Concentric.GetEffect<WaterPassageEffect>().WaitForCompletion(), vfxTransform, true,
						new EffectData() { rootObject = vfxTransform.gameObject });
				}*/
			}
		}
			
		if (fixedAge >= lerpTimeCoeff && base.isAuthority)
		{
			zoomed = true;
			outer.SetNextStateToMain();
		}
	}
	
	private void SetPosition(Vector3 newPosition)
	{
		if (characterMotor)
		{
			characterMotor.Motor.SetPositionAndRotation(newPosition, Quaternion.identity, true);
		}
	}
	public override void OnSerialize(NetworkWriter writer)
	{
		base.OnSerialize(writer);
		writer.Write(targetPos);
		writer.Write(currentPos);
	}

	public override void OnDeserialize(NetworkReader reader)
	{
		base.OnDeserialize(reader);
		targetPos = reader.ReadVector3();
		currentPos = reader.ReadVector3();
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
    
    IEnumerable<Type> ISkill.GetEntityStates() => new[]
    {
	    typeof(GrimDeliveranceWindUpState), 
	    typeof(GrimDeliveranceTargetState), 
	    typeof(GrimDeliveranceZoomState)
	    
    };
}