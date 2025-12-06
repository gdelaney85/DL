using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C6A RID: 3178
public class EnemyBomb : MonoBehaviour
{
	// Token: 0x17000B2B RID: 2859
	// (get) Token: 0x06005EF9 RID: 24313 RVA: 0x001B5B38 File Offset: 0x001B3D38
	// (set) Token: 0x06005EFA RID: 24314 RVA: 0x001B5B40 File Offset: 0x001B3D40
	public IEnemy Owner { get; set; }

	// Token: 0x06005EFB RID: 24315 RVA: 0x001B5B4C File Offset: 0x001B3D4C
	private void Start()
	{
		base.transform.rotation = Quaternion.identity;
		this._s = base.gameObject.AddComponent<Shadow>();
		this._s.AttachToParent = true;
		this._s.HaveToUpdateFloor = this.expensiveShadow;
		this._s.OnReload();
	}

	// Token: 0x06005EFC RID: 24316 RVA: 0x001B5BA4 File Offset: 0x001B3DA4
	public void DetachShadow()
	{
		if (this._s && this._s.MyShadow)
		{
			this._s.MyShadow.transform.parent = null;
			this._localScale = this._s.MyShadow.transform.localScale;
		}
	}

	// Token: 0x06005EFD RID: 24317 RVA: 0x001B5C08 File Offset: 0x001B3E08
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag.Contains("Player"))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			if (this.Owner)
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByEnemyProjectile(other.transform.position - base.transform.position, this.Owner.gameObject, 10);
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else if (PhysicsHelper.ImpactBomb(other))
		{
			this.CheckPlayer();
			this.CheckEnemy();
			this.CheckBoxes();
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position, 1f, null, 0f, null);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06005EFE RID: 24318 RVA: 0x001B5D1C File Offset: 0x001B3F1C
	private void CheckPlayer()
	{
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			DragonCharacterController dragon = IGameController.IGCInstance.ProxyPlayers[i].GetDragon();
			if (Vector3.SqrMagnitude(dragon.transform.position - base.transform.position) < this.ExplosionArea * this.ExplosionArea)
			{
				dragon.GetCollisionController().HitByEnemyProjectile(dragon.transform.position - base.transform.position, (!(this.Owner != null)) ? base.gameObject : this.Owner.gameObject, 10);
			}
		}
	}

	// Token: 0x06005EFF RID: 24319 RVA: 0x001B5DE0 File Offset: 0x001B3FE0
	private void CheckEnemy()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Enemy");
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].GetComponent<IEnemy>() && Vector3.SqrMagnitude(array[i].transform.position - base.transform.position) < this.ExplosionArea * this.ExplosionArea)
			{
				array[i].GetComponent<IEnemy>().InstantDeath();
			}
		}
	}

	// Token: 0x06005F00 RID: 24320 RVA: 0x001B5E60 File Offset: 0x001B4060
	private void CheckBoxes()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Boxes");
		for (int i = 0; i < array.Length; i++)
		{
			if (Vector3.SqrMagnitude(array[i].transform.position - base.transform.position) < this.ExplosionArea * this.ExplosionArea)
			{
				array[i].GetComponent<Box>().OnHitInBox(false);
			}
		}
	}

	// Token: 0x06005F01 RID: 24321 RVA: 0x001B5ED0 File Offset: 0x001B40D0
	private void FixedUpdate()
	{
		if (!base.transform.parent)
		{
			this._velocity += this.Acceleration * Time.deltaTime * Time.deltaTime;
			this._deltaTime += Time.deltaTime;
			base.GetComponent<Rigidbody>().MovePosition(base.transform.position + this._velocity * this._velocity * Mathf.Sign(this.Acceleration) * Vector3.up * this.Owner.GetSpeedModifierFactor());
			if (this._s && this._s.MyShadow)
			{
				this._s.MyShadow.transform.localScale = Vector3.Lerp(this._localScale, this._localScale * this.ScaleMeshShadow, this._deltaTime);
			}
		}
		base.transform.rotation = Quaternion.identity;
	}

	// Token: 0x06005F02 RID: 24322 RVA: 0x001B5FE0 File Offset: 0x001B41E0
	private void OnDrawGizmosSelected()
	{
		if (this.ExplosionArea > 0f)
		{
			Gizmos.DrawWireSphere(base.transform.position, this.ExplosionArea);
		}
	}

	// Token: 0x04004FAC RID: 20396
	public float Acceleration = -9.81f;

	// Token: 0x04004FAD RID: 20397
	public float ExplosionArea = 3f;

	// Token: 0x04004FAE RID: 20398
	public float ScaleMeshShadow = 4f;

	// Token: 0x04004FAF RID: 20399
	[HideInInspector]
	public bool expensiveShadow;

	// Token: 0x04004FB0 RID: 20400
	private float _velocity;

	// Token: 0x04004FB1 RID: 20401
	private float _deltaTime;

	// Token: 0x04004FB2 RID: 20402
	private Shadow _s;

	// Token: 0x04004FB3 RID: 20403
	private Vector3 _localScale;
}
