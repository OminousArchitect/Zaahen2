using EntityStates;
using ExtraSkillSlots;
using HG;
using R2API;
using RoR2;
using UnityEngine;
using UnityEngine.Rendering;
using Zaahen.Body.OtherStates;
using Zaahen.Body.Primary;
using Zaahen.Body.Secondary;
using Zaahen.Body.Special;
using Zaahen.Body.Utility;
using Object = UnityEngine.Object;

namespace Zaahen.Body
{
	public class ZaahenAsset : Concentric, IBody, IBodyDisplay, ISurvivor, IModel, IEntityStates, ISkin, IMaster
	{
		public const string tokenPrefix = "NINES_ZAAHEN_BODY_";

		IEnumerable<Type> IEntityStates.GetEntityStates() =>
			new[] { typeof(GenericCharacterDeath), typeof(ZaahenCharacterMainState) };

		async Task<SkinDef> ISkin.BuildObject()
		{
			var icon = await LoadAsset<Sprite>("zaahenassets:LobbyIcon");
			var model = await LoadAsset<GameObject>("zaahenassets:mdlZaahen")!;
			var childLocator = model.GetComponent<ChildLocator>();

			CharacterModel.RendererInfo RenderInfoFromChild(Component child, bool dontHopoo = false)
			{
				var renderer = child.GetComponent<Renderer>();
				return new CharacterModel.RendererInfo()
				{
					renderer = renderer,
					defaultMaterial = !dontHopoo ? renderer.material.SetHopooMaterial() : renderer.material,
					ignoreOverlays = false,
					defaultShadowCastingMode = ShadowCastingMode.On
				};
			}

			var sdParams = ScriptableObject.CreateInstance<SkinDefParams>();
			sdParams.rendererInfos = new []
			{
				RenderInfoFromChild(childLocator.FindChild("Body")),
				RenderInfoFromChild(childLocator.FindChild("Weapon")),
				RenderInfoFromChild(childLocator.FindChild("Wings")),
				RenderInfoFromChild(childLocator.FindChild("WeaponFX"))
			};
			
			
			return (SkinDef)ScriptableObject.CreateInstance(typeof(SkinDef), obj =>
			{
				var skinDef = (SkinDef)obj;
				ISkin.AddDefaults(ref skinDef);
				skinDef.name = "ZaahenDefaultSkinDef";
				skinDef.nameToken = tokenPrefix + "DEFAULT_SKIN_NAME";
				skinDef.icon = icon;

				skinDef.rootObject = model;
				skinDef.skinDefParams = sdParams;

				var modelRendererInfos = sdParams.rendererInfos;
				var rendererInfos = new CharacterModel.RendererInfo[modelRendererInfos.Length];
				modelRendererInfos.CopyTo(rendererInfos, 0);
				skinDef.rendererInfos = modelRendererInfos;
			});
		}
		
		async Task<GameObject> IMaster.BuildObject()
		{
			var master = (await LoadAsset<GameObject>("RoR2/Base/Merc/MercMonsterMaster.prefab"))!.InstantiateClone(
				"NinesZaahenBodyMonsterMaster", true);
			master.GetComponent<CharacterMaster>().bodyPrefab = await this.GetBody();
			return master;
		}

		IEnumerable<Concentric> IModel.GetSkins() => new Concentric[] { this };

		async Task<GameObject> IModel.BuildObject()
		{
			var model = await LoadAsset<GameObject>("zaahenassets:mdlZaahen")!;
			var characterModel = ExtensionMethods.GetOrAddComponent<CharacterModel>(model);
			var childLocator = model.GetComponent<ChildLocator>();

			var modelHurtBoxGroup = ExtensionMethods.GetOrAddComponent<HurtBoxGroup>(model);
			var mainHurtBox = childLocator.FindChild("MainHurtbox").gameObject;
			mainHurtBox.layer = LayerIndex.entityPrecise.intVal;
			var mainHurtBoxComponent = ExtensionMethods.GetOrAddComponent<HurtBox>(mainHurtBox);
			mainHurtBoxComponent.isBullseye = true;
			modelHurtBoxGroup.hurtBoxes = new[] { mainHurtBoxComponent };
			
			// this might be why the client player was dying for hosts
			modelHurtBoxGroup.mainHurtBox = mainHurtBoxComponent;

			var primaryHitboxObject = model.transform.Find("PrimaryHitbox").gameObject; //todo this is where hitboxes are set up
			var primaryHitbox = primaryHitboxObject.AddComponent<HitBox>();
			var primaryHitBoxGroup = model.AddComponent<HitBoxGroup>();
			primaryHitBoxGroup.groupName = "PrimaryGroup";
			primaryHitBoxGroup.hitBoxes = new[] { primaryHitbox };
			
			
			var q3hitboxObject = model.transform.Find("Primary3Hitbox").gameObject;
			var q3hitbox = q3hitboxObject.AddComponent<HitBox>();
			var q3HitBoxGroup = model.AddComponent<HitBoxGroup>();
			q3HitBoxGroup.groupName = "Q3Group";
			q3HitBoxGroup.hitBoxes = new[] { q3hitbox };

			var secondaryHitboxObject = model.transform.Find("SecondaryHitbox").gameObject;
			var secondaryHitbox = secondaryHitboxObject.AddComponent<HitBox>();
			var secondaryHitboxGroup = model.AddComponent<HitBoxGroup>();
			secondaryHitboxGroup.groupName = "SecondaryGroup";
			secondaryHitboxGroup.hitBoxes = new[] { secondaryHitbox };

			return model;
		}

		async Task<GameObject> IBodyDisplay.BuildObject()
		{
			var model = await this.GetModel();
			var displayModel = model.InstantiateClone("ZaahenDisplay", false);
			displayModel.GetComponent<Animator>().runtimeAnimatorController =
				await LoadAsset<RuntimeAnimatorController>("zaahenassets:animHenryMenu");
			var destroy = displayModel.GetComponentInChildren<HurtBox>();
			UnityEngine.Object.Destroy(destroy);
			return displayModel;
		}

		async Task<GameObject> IBody.BuildObject()
		{
			var model = await this.GetModel();
			var bodyPrefab = (await LoadAsset<GameObject>("RoR2/Base/Loader/LoaderBody.prefab"))!
				.InstantiateClone("NinesZaahenBody");

			var bodyComponent = bodyPrefab.GetComponent<CharacterBody>();
			var bodyHealthComponent = bodyPrefab.GetComponent<HealthComponent>();
			bodyPrefab.GetComponent<CharacterBody>().vehicleIdleStateMachine = new EntityStateMachine[] { };
			bodyPrefab.AddComponent<ZaahenBehaviour>();

			//bodyHealthComponent.body = bodyComponent; this isn't actually set in the commando prefab

			bodyComponent.preferredPodPrefab = null;
			bodyComponent.baseNameToken = tokenPrefix + "NAME";
			bodyComponent.subtitleNameToken = tokenPrefix + "SUBTITLE";
			bodyComponent.bodyColor = Colors.twinsLightColor;
			bodyComponent.portraitIcon = await LoadAsset<Texture>("zaahenassets:LobbyIcon 1");
			bodyComponent._defaultCrosshairPrefab =
				await LoadAsset<GameObject>("RoR2/Base/Croco/CrocoCrosshair.prefab");

			bodyComponent.baseMaxHealth = 150f;
			bodyComponent.baseRegen = 1.5f;
			bodyComponent.baseArmor = 0f;
			bodyComponent.baseDamage = 12f;
			bodyComponent.baseCrit = 1f;
			bodyComponent.baseAttackSpeed = 1f;
			bodyComponent.baseMoveSpeed = 8f;
			bodyComponent.baseAcceleration = 80f;
			bodyComponent.baseJumpPower = 15f;

			bodyComponent.levelDamage = 2.4f;
			bodyComponent.levelMaxHealth = Mathf.Round(bodyComponent.baseMaxHealth * 0.3f);
			bodyComponent.levelMaxShield = Mathf.Round(bodyComponent.baseMaxShield * 0.3f);
			bodyComponent.levelRegen = bodyComponent.baseRegen * 0.2f;

			bodyComponent.levelMoveSpeed = 0f;
			bodyComponent.levelJumpPower = 0f;

			bodyComponent.levelAttackSpeed = 0f;
			bodyComponent.levelCrit = 0f;

			bodyComponent.levelArmor = 0f;
			bodyComponent.sprintingSpeedMultiplier = 1.45f;

			// I assume these were meant to be on?
			bodyComponent.bodyFlags |= CharacterBody.BodyFlags.ImmuneToExecutes;
			bodyComponent.bodyFlags |= CharacterBody.BodyFlags.SprintAnyDirection;

			#region Setup Model

			var bodyHurtBoxGroup = model.GetComponentInChildren<HurtBoxGroup>();
			foreach (var hurtBox in bodyHurtBoxGroup.hurtBoxes)
			{
				hurtBox.healthComponent = bodyHealthComponent;
			}

			var bodyModelLocator = bodyPrefab.GetComponent<ModelLocator>();
			Object.Destroy(bodyModelLocator.modelTransform.gameObject);
			model.transform.parent = bodyModelLocator.modelBaseTransform;
			model.GetComponent<CharacterModel>().body = bodyComponent;
			bodyModelLocator.modelTransform = model.transform;
			//bodyHealthComponent.modelLocator = bodyModelLocator; this isnt even serialized by unity, so its not set in the prefab either

			#endregion

			
			#region Setup StateMachines

			foreach (var toDestroy in bodyPrefab.GetComponents<EntityStateMachine>())
			{
				Object.Destroy(toDestroy);
			}

			var networkStateMachine = ExtensionMethods.GetOrAddComponent<NetworkStateMachine>(bodyPrefab);

			var bodyStateMachine = bodyPrefab.AddComponent<EntityStateMachine>();
			bodyStateMachine.customName = "Body";
			bodyStateMachine.initialStateType = new SerializableEntityStateType(typeof(ZaahenSpawnState));
			bodyStateMachine.mainStateType = new SerializableEntityStateType(typeof(ZaahenCharacterMainState));

			var hoverStateMachine = bodyPrefab.AddComponent<EntityStateMachine>();
			hoverStateMachine.customName = "Hover";
			hoverStateMachine.initialStateType = new SerializableEntityStateType(typeof(Idle));
			hoverStateMachine.mainStateType = hoverStateMachine.initialStateType;

			var weaponStateMachine = bodyPrefab.AddComponent<EntityStateMachine>();
			weaponStateMachine.customName = "Weapon";
			weaponStateMachine.initialStateType = new SerializableEntityStateType(typeof(Idle));
			weaponStateMachine.mainStateType = weaponStateMachine.initialStateType;

			var spellStateMachine = bodyPrefab.AddComponent<EntityStateMachine>();
			spellStateMachine.customName = "Spell";
			spellStateMachine.initialStateType = new SerializableEntityStateType(typeof(Idle));
			spellStateMachine.mainStateType = spellStateMachine.initialStateType;

			networkStateMachine.stateMachines =
				new[] { bodyStateMachine, weaponStateMachine, spellStateMachine };

			var deathBehaviour = ExtensionMethods.GetOrAddComponent<CharacterDeathBehavior>(bodyPrefab);
			deathBehaviour.deathStateMachine = bodyStateMachine;
			deathBehaviour.idleStateMachine = new[] { weaponStateMachine, hoverStateMachine };
			deathBehaviour.deathState = new SerializableEntityStateType(typeof(GenericCharacterDeath));

			#endregion

			#region Setup Skills

			foreach (var toDestroy in bodyPrefab.GetComponents<GenericSkill>())
			{
				Object.Destroy(toDestroy);
			}

			var skillLocator = bodyPrefab.GetComponent<SkillLocator>();

			var primarySkill = bodyPrefab.AddComponent<GenericSkill>();
			primarySkill.skillName = "ZaahenPrimary";
			primarySkill.loadoutTitleToken = "NINES_ZAAHEN_PRIMARY";
			primarySkill._skillFamily = await GetSkillFamily<ZaahenSkillFamilyPrimary>();
			skillLocator.primary = primarySkill;

			var secondarySkill = bodyPrefab.AddComponent<GenericSkill>();
			secondarySkill.skillName = "ZaahenSecondary";
			secondarySkill.loadoutTitleToken = "NINES_ZAAHEN_SECONDARY";
			secondarySkill._skillFamily = await GetSkillFamily<ZaahenSkillFamilySecondary>();
			skillLocator.secondary = secondarySkill;
			
			var utilitySkill = bodyPrefab.AddComponent<GenericSkill>();
			utilitySkill.skillName = "ZaahenUtility";
			utilitySkill.loadoutTitleToken = "NINES_ZAAHEN_UTILITY";
			utilitySkill._skillFamily = await GetSkillFamily<ZaahenSkillFamilyUtility>();
			skillLocator.utility = utilitySkill;
			
			var specialSkill = bodyPrefab.AddComponent<GenericSkill>();
			specialSkill.skillName = "ZaahenSpecial";
			specialSkill.loadoutTitleToken = "NINES_ZAAHEN_SPECIAL";
			specialSkill._skillFamily = await GetSkillFamily<ZaahenSkillFamilySpecial>();
			skillLocator.special = specialSkill;

			SetStateOnHurt timesweeper = bodyPrefab.GetComponent<SetStateOnHurt>();
			timesweeper.targetStateMachine = bodyStateMachine;
			timesweeper.idleStateMachine = new[] { weaponStateMachine, hoverStateMachine, spellStateMachine };

			skillLocator.passiveSkill = new SkillLocator.PassiveSkill
			{
				enabled = true,
				icon = await LoadAsset<Sprite>("zaahenassets:RebirthPassive"),
				skillDescriptionToken = tokenPrefix + "PASSIVE_DESCRIPTION",
				skillNameToken = tokenPrefix + "PASSIVE_NAME"
			};

			#endregion

			#region Setup Camera Params

			var cameraTargetParams = bodyPrefab.GetComponent<CameraTargetParams>();
			
			CharacterCameraParams cameraParams = ScriptableObject.CreateInstance<CharacterCameraParams>();
			cameraParams.name = "ccpZaahen";
			cameraParams.data.minPitch = -70;
			cameraParams.data.maxPitch = 70;
			cameraParams.data.wallCushion = 0.1f;
			cameraParams.data.pivotVerticalOffset = 1.38f;
			cameraParams.data.idealLocalCameraPos = new Vector3(0, 0, -9.5f);

			cameraTargetParams.cameraParams = cameraParams;
			#endregion
			
			return bodyPrefab;
		}

		async Task<SurvivorDef> ISurvivor.BuildObject()
		{
			var survivor = ScriptableObject.CreateInstance<SurvivorDef>();
			survivor.primaryColor = Colors.twinsLightColor;
			survivor.displayNameToken = tokenPrefix + "NAME";
			survivor.descriptionToken = tokenPrefix + "DESCRIPTION";
			survivor.outroFlavorToken = tokenPrefix + "OUTRO_FLAVOR";
			survivor.mainEndingEscapeFailureFlavorToken = tokenPrefix + "OUTRO_FAILURE";
			survivor.desiredSortPosition = 100f;

			survivor.bodyPrefab = await this.GetBody();
			survivor.displayPrefab = await this.GetBodyDisplay();

			return survivor;
		}
	}
}