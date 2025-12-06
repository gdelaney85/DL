using System;
using UnityEngine;

// Token: 0x02000A0E RID: 2574
[RequireComponent(typeof(SphereCollider))]
public class PharaohSpecialAttackHitBox : MonoBehaviour
{
	// Token: 0x06004C8E RID: 19598 RVA: 0x00157B20 File Offset: 0x00155D20
	private void Start()
	{
	}

	// Token: 0x06004C8F RID: 19599 RVA: 0x00157B24 File Offset: 0x00155D24
	private void FixedUpdate()
	{
		if (this._active)
		{
			this._counter += Time.fixedDeltaTime;
			this.Collider.radius = Mathf.Lerp(this._startSize, this._endSize, this._counter / this._growTime);
			if (this._counter >= this._duration)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x06004C90 RID: 19600 RVA: 0x00157B94 File Offset: 0x00155D94
	public void SetProperties(float duration, float growTime, float startSize, float endSize)
	{
		this._startSize = startSize;
		this._endSize = endSize;
		this._duration = duration;
		this._growTime = growTime;
		this._counter = 0f;
		this._active = true;
	}

	// Token: 0x06004C91 RID: 19601 RVA: 0x00157BC8 File Offset: 0x00155DC8
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Enemy")
		{
			IEnemy component = other.GetComponent<IEnemy>();
			if (component != null)
			{
				component.InstantDeath();
				EffectDeathSpecialPharaoh effectDeathSpecialPharaoh = component.gameObject.AddComponent<EffectDeathSpecialPharaoh>();
				effectDeathSpecialPharaoh.SetEffectParams(0.5f, base.transform.position, 4f, 3f);
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("Particle Whirlwind Dead Effect")) as GameObject;
				gameObject.transform.parent = component.gameObject.transform;
				gameObject.transform.localPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x06004C92 RID: 19602 RVA: 0x00157C6C File Offset: 0x00155E6C
	private void OnDrawGizmos()
	{
		Color green = Color.green;
		green.a = 0.5f;
		Gizmos.color = green;
		Gizmos.DrawSphere(base.transform.position, this.Collider.radius);
	}

	// Token: 0x04003C02 RID: 15362
	public SphereCollider Collider;

	// Token: 0x04003C03 RID: 15363
	private float _startSize;

	// Token: 0x04003C04 RID: 15364
	private float _endSize;

	// Token: 0x04003C05 RID: 15365
	private float _duration;

	// Token: 0x04003C06 RID: 15366
	private float _growTime;

	// Token: 0x04003C07 RID: 15367
	private float _counter;

	// Token: 0x04003C08 RID: 15368
	private bool _active;
}
