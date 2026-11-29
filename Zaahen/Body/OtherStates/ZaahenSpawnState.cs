using EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace Zaahen.Body.OtherStates;

public class ZaahenSpawnState : BaseState
{
    public bool earlyBufferDone;
    public bool visible;
    public static GameObject spawnEffectPrefab;
    private CharacterModel charModel;

    public override void OnEnter()
    {
        base.OnEnter();
        if (NetworkServer.active)
        {
            characterBody.AddTimedBuff(RoR2Content.Buffs.HiddenInvincibility, 3f);
        }
        charModel = GetModelTransform().GetComponent<CharacterModel>();
        if (charModel)
        {
            charModel.invisibilityCount++;
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        if (fixedAge >= 1f && !earlyBufferDone)
        {
            earlyBufferDone = true;
            //Util.PlaySound("Play_nullifier_spawn", gameObject); //Spawn sound
            //EffectManager.SimpleMuzzleFlash(spawnEffectPrefab, gameObject, "MuzzleRear", false);
        }

        if (fixedAge >= 1.3f && !visible)
        {
            visible = true;
            charModel.invisibilityCount--;
        }

        if (fixedAge >= 3.2f)
        {
            outer.SetNextStateToMain();
        }
    }

    public override InterruptPriority GetMinimumInterruptPriority() => InterruptPriority.Death;
}

public class ZaahenSpawn : Concentric, IEntityStates
{
    public IEnumerable<Type> GetEntityStates() => new[] { typeof(ZaahenSpawnState) };
    public override async Task Initialize()
    {
        await base.Initialize();
        ZaahenSpawnState.spawnEffectPrefab = await LoadAsset<GameObject>("");
    }
}