using System;
using UnityEngine;

// Token: 0x02000D45 RID: 3397
public class CoinEffectMultipleSpawn : MonoBehaviour
{
	// Token: 0x060064B5 RID: 25781 RVA: 0x001D9698 File Offset: 0x001D7898
	private void Start()
	{
		this._localScale = base.transform.localScale;
		Vector3 a = base.transform.position - this.Target.GetDragon().transform.position;
		a.y = Mathf.Max(0f, a.y);
		this.FollowAntiForce = a + Vector3.up * UnityEngine.Random.Range(0.3f, 0.6f) + Vector3.right * UnityEngine.Random.Range(-0.5f, 0.5f) + Vector3.forward * UnityEngine.Random.Range(-0.5f, 0.5f);
		this.FollowAntiForce = this.FollowAntiForce.normalized * this.kAntiForce;
	}

	// Token: 0x060064B6 RID: 25782 RVA: 0x001D9774 File Offset: 0x001D7974
	private void Update()
	{
		if (this.Target == null && !this._end)
		{
			this._end = true;
			this.CherryPicked();
		}
		if (this._end)
		{
			return;
		}
		this._followTime += Time.deltaTime;
		base.transform.Rotate(Vector3.up * 900f * Time.deltaTime);
		Vector3 vector = this.Target.GetDragon().transform.position + Vector3.up * 0.5f - base.transform.position;
		Vector3 vector2 = this.FollowAntiForce;
		vector2 += vector.normalized * this._followTime * this.kFollowForce;
		vector2 *= Time.deltaTime;
		if (vector2.sqrMagnitude > vector.sqrMagnitude)
		{
			vector2 = vector;
		}
		base.transform.position += vector2;
		base.transform.localScale = Vector3.Lerp(this._localScale, Vector3.zero, Time.deltaTime * 12f);
		if (vector.sqrMagnitude < 0.5f)
		{
			this.CherryPicked();
		}
	}

	// Token: 0x060064B7 RID: 25783 RVA: 0x001D98C0 File Offset: 0x001D7AC0
	private void CherryPicked()
	{
		this._end = true;
		IGameController.IGCInstance.PlaySoundCoin();
		if (GameController.instance)
		{
			GameController.instance.CoinPicked();
		}
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.COIN, base.transform.position, -1);
		}
		UnityEngine.Object.DestroyImmediate(base.gameObject);
	}

	// Token: 0x04005683 RID: 22147
	private const float kPickDistanceSqrt = 0.5f;

	// Token: 0x04005684 RID: 22148
	private const float kMaxTime = 0.2f;

	// Token: 0x04005685 RID: 22149
	private const float kVelocityRad = 900f;

	// Token: 0x04005686 RID: 22150
	private const float kFactoryScale = 12f;

	// Token: 0x04005687 RID: 22151
	private bool _end;

	// Token: 0x04005688 RID: 22152
	private Vector3 FollowAntiForce = Vector3.zero;

	// Token: 0x04005689 RID: 22153
	private float _followTime;

	// Token: 0x0400568A RID: 22154
	private float kAntiForce = 15f;

	// Token: 0x0400568B RID: 22155
	private float kFollowForce = 200f;

	// Token: 0x0400568C RID: 22156
	private Vector3 _localScale = Vector3.one;

	// Token: 0x0400568D RID: 22157
	[HideInInspector]
	public ProxyPlayer Target;
}
