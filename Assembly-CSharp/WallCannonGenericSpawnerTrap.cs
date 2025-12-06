using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000BEF RID: 3055
public class WallCannonGenericSpawnerTrap : WallCannonTrap
{
	// Token: 0x06005BB2 RID: 23474 RVA: 0x001A0F84 File Offset: 0x0019F184
	private void Start()
	{
		this.Init();
	}

	// Token: 0x06005BB3 RID: 23475 RVA: 0x001A0F8C File Offset: 0x0019F18C
	protected override void Init()
	{
		string text = this.NameObjectToShoot;
		if (!this.ProjectileWithShadow)
		{
			text += "_noShadow";
		}
		text = ResourcesFolderPathHelper.GetFullPath(text, ResourcesFolderPathHelper.PROJECTILES);
		this.Ball = (Resources.Load(text) as GameObject);
		if (this.Ball)
		{
			this.Ball.CreatePool(1);
		}
	}

	// Token: 0x06005BB4 RID: 23476 RVA: 0x001A0FF0 File Offset: 0x0019F1F0
	private void Update()
	{
		base.CheckState();
	}

	// Token: 0x06005BB5 RID: 23477 RVA: 0x001A0FF8 File Offset: 0x0019F1F8
	protected override void SpawnFireball()
	{
		if (this.SpawnerAnchor != null && this.Ball != null)
		{
			GameObject gameObject = this.Ball.Spawn(this.SpawnerAnchor.transform.position);
			GenericProjectile component = gameObject.GetComponent<GenericProjectile>();
			if (component)
			{
				component.transform.rotation = base.transform.rotation;
				component.Direction = this.SpawnerAnchor.transform.forward;
				component.transform.localScale = Vector3.one * this.CannonBallScale;
				component.AliveTime = this.LifeTime;
				component.Speed = this.Speed;
				component.EulerRotation = this.RotationSpeed;
				component.Explosion = this.Explote;
				this.SelectSoundExplosion(component.typeExplosion);
			}
			Shadow component2 = component.GetComponent<Shadow>();
			if (component2)
			{
				component2.UpdateEveryFrames = this.BallShadowUpdateFrameRate;
				component2.DelayPositionShadow = component.DelayToAppearShadow;
			}
		}
	}

	// Token: 0x06005BB6 RID: 23478 RVA: 0x001A1104 File Offset: 0x0019F304
	private void SelectSoundExplosion(TypeExplosion typeExplosion)
	{
		if (typeExplosion != TypeExplosion.CANNON)
		{
			if (typeExplosion != TypeExplosion.SHURIKEN)
			{
			}
		}
		else
		{
			MasterAudio.PlaySound3DAtVector3AndForget("GPElementWallCannon", base.transform.position, 1f, null, 0f, null);
		}
	}

	// Token: 0x04004C42 RID: 19522
	[Tooltip(" Rotation Speed")]
	public Vector3 RotationSpeed = Vector3.up;

	// Token: 0x04004C43 RID: 19523
	[Tooltip("Explote")]
	public bool Explote = true;

	// Token: 0x04004C44 RID: 19524
	[Tooltip("Need spawn Shadow")]
	public bool ProjectileWithShadow = true;
}
