using EntityStates;
using RoR2;
using RoR2.Skills;
using UnityEngine;
using UnityEngine.Networking;
using Zaahen.Body.OtherStates;
using Zaahen.Body.Primary;

namespace Zaahen.Body.Secondary;

public class DreadedReturnState : MeleeAttackBase
{
    private Ray ray;
    private Vector3 hitpoint;
    private float duration;
    private float stopwatch;
    private float distance = 80f;
    private float sphereSearchRadius = 5f;
    private float bufferTime = 0.85f;
    
    public (Vector3, HealthComponent)[]? enemyHurtBoxes;
    // Collect hurtboxes under authority
    // Init new state
    // new state serializes that data, and then unserializes
    
    public override void OnEnter()
    {
        base.OnEnter();
        RaycastHit raycastHit;
        ray = GetAimRay();
        if (Physics.SphereCast(ray, 3f, out raycastHit, distance, LayerIndex.world.mask | LayerIndex.entityPrecise.mask))
        {
            hitpoint = raycastHit.point;
            SearchAndDamage();
        }
        PlayAnimation("FullBody, Override", "W Thrust");
    }

    void SearchAndDamage()
    {
        enemyHurtBoxes = new SphereSearch
            {
                origin = hitpoint, 
                radius = sphereSearchRadius, 
                mask = LayerIndex.entityPrecise.mask
            }
            .RefreshCandidates()
            .FilterCandidatesByHurtBoxTeam(TeamMask.GetEnemyTeams(teamComponent.teamIndex))
            .OrderCandidatesByDistance()
            .FilterCandidatesByDistinctHurtBoxEntities()
            .GetHurtBoxes()
            .Select(x => (x.transform.position, x.healthComponent))
            .ToArray();
    }
    
    public override void FixedUpdate()
    {
        stopwatch += Time.deltaTime;

        if (stopwatch >= bufferTime)
        {
            outer.SetNextState(new DreadedReturnMoveEnemiesState()
            {
                hurtBoxes = enemyHurtBoxes
            });
        }
    }
    
    /*if (NetworkServer.active)
    {
        DamageInfo damageInfo = new DamageInfo()
        {
            attacker = base.characterBody.gameObject,
            inflictor = base.characterBody.gameObject,
            damage = base.characterBody.damage * coefficient,
            procCoefficient = 1.3f,
            damageType = DamageType.Generic,
            damageColorIndex = DamageColorIndex.Default,
            position = hurtBoxes[0].transform.position,
            rejected = false,
        };
        damageInfo.AddModdedDamageType(Prefabs.blink);
        hurtBoxes[0].healthComponent.TakeDamage(damageInfo);
    }
                
    RaycastHit raycastHit;
        if (Physics.Raycast(aimRay, out raycastHit, GlobalValues.maxBlinkDistance, LayerIndex.world.mask | LayerIndex.entityPrecise.mask))
*/
    public override void OnExit()
    {
        base.OnExit();
        log.LogDebug($"Swingindex is {swingIndex}");
    }
}

public class DreadedReturnMoveEnemiesState : BaseZaahenState
{
	public (Vector3, HealthComponent)[] hurtBoxes;
	public Vector3 forceFieldPosition;
	private float damageCoeff;
	private float forceAmount = -2f;
	private float duration = 0.6f;

	public override void OnSerialize(NetworkWriter writer)
	{
		base.OnSerialize(writer);
		writer.Write(forceFieldPosition);
		writer.Write(hurtBoxes.Length);
		foreach (var (position, healthComponent) in hurtBoxes)
		{
			writer.Write(position);
			writer.Write(healthComponent.netId);
		}
	}

	public override void OnDeserialize(NetworkReader reader)
	{
		base.OnDeserialize(reader);
		forceFieldPosition = reader.ReadVector3();
		var length = reader.ReadInt32();
		hurtBoxes = new (Vector3, HealthComponent)[length];
		for (var i = 0; i < length; i++)
		{
			hurtBoxes[i].Item1 = reader.ReadVector3();
			hurtBoxes[i].Item2 = Util.FindNetworkObject(reader.ReadNetworkId()).GetComponent<HealthComponent>();
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if (!NetworkServer.active) return;
		//AkSoundEngine.PostEvent(1404898110, base.gameObject);
		foreach (var (position, healthComponent) in hurtBoxes)
		{
			if (healthComponent == this.healthComponent || !healthComponent.body) continue;
			float mass = 0;
			var rigidMotor = healthComponent.body.GetComponent<RigidbodyMotor>();
			if (healthComponent.body.characterMotor)
			{
				mass = ((IPhysMotor)healthComponent.body.characterMotor).mass;
			}
			else if (rigidMotor)
			{
				mass = ((IPhysMotor)rigidMotor).mass;
			}

			var damageInfo = new DamageInfo();
			damageInfo.damage = damageStat * damageCoeff;
			// might need to network this too, if it feels inconsistent on multiplayer
			damageInfo.force = (healthComponent.body.footPosition - characterBody.footPosition) * mass * forceAmount;
			damageInfo.canRejectForce = false;
			damageInfo.position = position;
			damageInfo.inflictor = gameObject;
			damageInfo.canRejectForce = gameObject;
			damageInfo.crit = RollCrit();
			healthComponent.TakeDamage(damageInfo);
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (fixedAge >= duration) outer.SetNextStateToMain();
	}
}

public class DreadedReturn : Concentric, ISkill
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
    
    IEnumerable<Type> ISkill.GetEntityStates() => new[] { typeof(DreadedReturnState), typeof(DreadedReturnMoveEnemiesState) };
}