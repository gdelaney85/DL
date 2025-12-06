using System;
using UnityEngine;

// Token: 0x020009AB RID: 2475
public class BossIntroduction : MonoBehaviour
{
	// Token: 0x0600487D RID: 18557 RVA: 0x0013FEC8 File Offset: 0x0013E0C8
	private void Start()
	{
		this._startPoint = base.transform.position;
		base.transform.position = this._startPoint + this.dummyEndPoint.transform.position.y * Vector3.up;
	}

	// Token: 0x0600487E RID: 18558 RVA: 0x0013FF20 File Offset: 0x0013E120
	private void Update()
	{
		if (!this._activate)
		{
			return;
		}
		if (this._delta > this.kTime)
		{
			this._activate = false;
			iTween.ShakePosition(Camera.main.gameObject, Vector3.one * 0.2f, this.TimeShakeAppear);
			this._lI.ExecuteCallback();
		}
		else
		{
			this._delta += Time.deltaTime;
			float num = this._delta / this.kTime;
			Vector3 vector = Vector3.Lerp(this._startPoint, this.dummyEndPoint.transform.position, Mathf.Sin(num * 3.1415927f * 0.5f));
			vector += Mathf.Sin(3.1415927f * (this._delta / (this.kTime * 2f) + 0.5f)) * Vector3.up * this.MaxHeight;
			base.transform.position = vector;
		}
	}

	// Token: 0x0600487F RID: 18559 RVA: 0x00140020 File Offset: 0x0013E220
	public void ActivateKinematic()
	{
		this._activate = true;
	}

	// Token: 0x06004880 RID: 18560 RVA: 0x0014002C File Offset: 0x0013E22C
	public void ThrowCages()
	{
		base.GetComponentInChildren<Animator>().SetTrigger("ATTACK");
	}

	// Token: 0x06004881 RID: 18561 RVA: 0x00140040 File Offset: 0x0013E240
	public void ChangeTransition()
	{
		base.GetComponentInChildren<Animator>().SetTrigger("ATTACK02");
	}

	// Token: 0x06004882 RID: 18562 RVA: 0x00140054 File Offset: 0x0013E254
	private void OnDrawGizmos()
	{
		if (this.dummyEndPoint == null)
		{
			return;
		}
		float num = 0f;
		Vector3 to = base.transform.position;
		Vector3 vector = base.transform.position;
		while (num < this.kTime)
		{
			num += Time.fixedDeltaTime;
			to = vector;
			float num2 = num / this.kTime;
			vector = Vector3.Lerp(base.transform.position, this.dummyEndPoint.transform.position, Mathf.Sin(num2 * 3.1415927f * 0.5f));
			vector += Mathf.Sin(3.1415927f * (num / (this.kTime * 2f) + 0.5f)) * Vector3.up * this.MaxHeight;
			Gizmos.DrawLine(vector, to);
		}
	}

	// Token: 0x0400389C RID: 14492
	public float kTime = 1f;

	// Token: 0x0400389D RID: 14493
	public float TimeShakeAppear = 0.5f;

	// Token: 0x0400389E RID: 14494
	public LoadIntroduction _lI;

	// Token: 0x0400389F RID: 14495
	public GameObject dummyEndPoint;

	// Token: 0x040038A0 RID: 14496
	public GameObject leftHand;

	// Token: 0x040038A1 RID: 14497
	public GameObject rightHand;

	// Token: 0x040038A2 RID: 14498
	public float MaxHeight = 5f;

	// Token: 0x040038A3 RID: 14499
	private float _delta;

	// Token: 0x040038A4 RID: 14500
	private Vector3 _startPoint = Vector3.zero;

	// Token: 0x040038A5 RID: 14501
	private bool _activate;
}
