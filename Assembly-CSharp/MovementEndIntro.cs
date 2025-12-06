using System;
using UnityEngine;

// Token: 0x02000BCA RID: 3018
public class MovementEndIntro : MonoBehaviour
{
	// Token: 0x06005AC4 RID: 23236 RVA: 0x0019D514 File Offset: 0x0019B714
	private void Start()
	{
		this._startPoint = base.transform.position;
	}

	// Token: 0x06005AC5 RID: 23237 RVA: 0x0019D528 File Offset: 0x0019B728
	private void Update()
	{
		if (!this.CanStart)
		{
			return;
		}
		this.UpdateMovement();
	}

	// Token: 0x06005AC6 RID: 23238 RVA: 0x0019D53C File Offset: 0x0019B73C
	private void UpdateMovement()
	{
		if (this._delta > this.MaxTime)
		{
			this.CanStart = false;
			this._lI.ExecuteCallback();
			UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), base.transform.position, Quaternion.identity);
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			this._delta += Time.deltaTime;
			float num = this._delta / this.MaxTime;
			Vector3 vector = Vector3.Lerp(this._startPoint, this.DummyEndPosition.transform.position, 1f - Mathf.Cos(num * 3.1415927f * 0.5f));
			vector += Mathf.Sin(3.1415927f * (this._delta / (this.MaxTime * 2f))) * Vector3.up * this.MaxHeight;
			base.transform.position = vector;
		}
	}

	// Token: 0x06005AC7 RID: 23239 RVA: 0x0019D638 File Offset: 0x0019B838
	private void OnDrawGizmos()
	{
		if (this.DummyEndPosition == null)
		{
			return;
		}
		float num = 0f;
		Vector3 to = base.transform.position;
		Vector3 vector = base.transform.position;
		while (num < this.MaxTime)
		{
			num += Time.fixedDeltaTime;
			to = vector;
			float num2 = num / this.MaxTime;
			vector = Vector3.Lerp(base.transform.position, this.DummyEndPosition.transform.position, 1f - Mathf.Cos(num2 * 3.1415927f * 0.5f));
			vector += Mathf.Sin(3.1415927f * (num / (this.MaxTime * 2f))) * Vector3.up * this.MaxHeight;
			Gizmos.DrawLine(vector, to);
		}
	}

	// Token: 0x04004B8A RID: 19338
	public LoadIntroduction _lI;

	// Token: 0x04004B8B RID: 19339
	public float MaxTime = 2f;

	// Token: 0x04004B8C RID: 19340
	public float MaxHeight = 10f;

	// Token: 0x04004B8D RID: 19341
	public GameObject DummyEndPosition;

	// Token: 0x04004B8E RID: 19342
	[HideInInspector]
	public bool CanStart;

	// Token: 0x04004B8F RID: 19343
	private Vector3 _startPoint = Vector3.zero;

	// Token: 0x04004B90 RID: 19344
	private float _delta;
}
