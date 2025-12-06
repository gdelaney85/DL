using System;
using UnityEngine;

// Token: 0x02000C92 RID: 3218
public class SpikeStick : MonoBehaviour
{
	// Token: 0x06005FC2 RID: 24514 RVA: 0x001BB0C4 File Offset: 0x001B92C4
	private void Start()
	{
		this.sSR = base.GetComponentInChildren<SpikeStickRotation>();
		this.sSR.TimeRotation = this.TimeRotation;
		this._existDelay = (this.DelayStart > 0f);
		if (this.UseReverse)
		{
			this.sSR._signRotation *= -1f;
		}
		if (this.Route == null || this.Route.childCount < 2)
		{
			UnityEngine.Object.Destroy(this);
		}
		else
		{
			this.childCount = this.Route.childCount;
			if (this.StartPoint)
			{
				this._startPosition = this.StartPoint.position;
				this._id = this.GetIdInRoute(this.StartPoint);
				this._startRotation = this.StartPoint.rotation;
				this._endPosition = this.Route.GetChild(this._id).position;
			}
			else
			{
				this._startPosition = this.Route.GetChild(this._id - 1).position;
				this._endPosition = this.Route.GetChild(this._id).position;
				this._startRotation = this.Route.GetChild(0).rotation;
			}
			float num = Vector3.Distance(this._startPosition, this._endPosition);
			this._velocity = num / this.TimeBetweenPoints;
			Vector3 normalized = (this._endPosition - this._startPosition).normalized;
			Quaternion endRotation = Quaternion.LookRotation(normalized);
			this._endRotation = endRotation;
			if (this.Route.childCount > 2)
			{
				normalized = (this._startPosition - this.Route.GetChild(this.Route.childCount - 1).transform.position).normalized;
				Vector3 eulerAngles = Quaternion.LookRotation(normalized).eulerAngles;
				eulerAngles.z = (eulerAngles.x = 0f);
				this._startRotation = Quaternion.Euler(eulerAngles);
			}
			base.transform.position = this._startPosition;
			if (!this.FreezeRotation)
			{
				base.transform.rotation = this._startRotation;
			}
		}
	}

	// Token: 0x06005FC3 RID: 24515 RVA: 0x001BB308 File Offset: 0x001B9508
	private int GetIdInRoute(Transform children)
	{
		for (int i = 0; i < this.Route.childCount; i++)
		{
			if (this.Route.GetChild(i) == children)
			{
				return i + 1;
			}
		}
		return 0;
	}

	// Token: 0x06005FC4 RID: 24516 RVA: 0x001BB350 File Offset: 0x001B9550
	private void FixedUpdate()
	{
		this._deltaTime += Time.deltaTime;
		if (this._existDelay)
		{
			if (this._deltaTime < this.DelayStart)
			{
				return;
			}
			this._deltaTime = Time.deltaTime;
			this._existDelay = false;
		}
		if (this._deltaTime > this.TimeBetweenPoints)
		{
			this._deltaTime = Time.deltaTime;
			base.transform.GetComponent<Rigidbody>().MovePosition(this._endPosition);
			if (this.Route != null && this.Route.childCount > 2 && !this.FreezeRotation)
			{
				base.transform.GetComponent<Rigidbody>().MoveRotation(this._endRotation);
			}
			this._id++;
			this._startPosition = base.transform.position;
			this._endPosition = this.Route.GetChild(this._id % this.childCount).position;
			this._startRotation = base.transform.rotation;
			Vector3 normalized = (this._endPosition - this._startPosition).normalized;
			Quaternion endRotation = Quaternion.LookRotation(normalized);
			if (this._endPosition.x != this._startPosition.x && this._endPosition.z != this._startPosition.z)
			{
				this._endRotation = endRotation;
			}
			Vector3 eulerAngles = this._endRotation.eulerAngles;
			eulerAngles.x = (eulerAngles.z = 0f);
			this._endRotation = Quaternion.Euler(eulerAngles);
			float num = Vector3.Distance(this._startPosition, this._endPosition);
			this.TimeBetweenPoints = num / this._velocity;
			this.TimeBetweenPoints += 0.01f;
			this.TimeBetweenPoints = Mathf.Round(this.TimeBetweenPoints * 10f) / 10f;
		}
		else
		{
			base.transform.GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(this._startPosition, this._endPosition, this._deltaTime / this.TimeBetweenPoints));
			if (this.Route != null && this.Route.childCount > 2 && !this.FreezeRotation)
			{
				base.transform.GetComponent<Rigidbody>().MoveRotation(Quaternion.Slerp(this._startRotation, this._endRotation, this._deltaTime / this.TimeBetweenPoints));
			}
		}
	}

	// Token: 0x040050BD RID: 20669
	public float TimeRotation = 3f;

	// Token: 0x040050BE RID: 20670
	public float TimeBetweenPoints = 4f;

	// Token: 0x040050BF RID: 20671
	public bool UseReverse;

	// Token: 0x040050C0 RID: 20672
	public Transform Route;

	// Token: 0x040050C1 RID: 20673
	public Transform StartPoint;

	// Token: 0x040050C2 RID: 20674
	public float DelayStart;

	// Token: 0x040050C3 RID: 20675
	public bool FreezeRotation;

	// Token: 0x040050C4 RID: 20676
	private bool _existDelay;

	// Token: 0x040050C5 RID: 20677
	private SpikeStickRotation sSR;

	// Token: 0x040050C6 RID: 20678
	private int _id = 1;

	// Token: 0x040050C7 RID: 20679
	private int childCount;

	// Token: 0x040050C8 RID: 20680
	private float _deltaTime;

	// Token: 0x040050C9 RID: 20681
	private float _velocity;

	// Token: 0x040050CA RID: 20682
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x040050CB RID: 20683
	private Vector3 _endPosition = Vector3.zero;

	// Token: 0x040050CC RID: 20684
	private Quaternion _startRotation = Quaternion.identity;

	// Token: 0x040050CD RID: 20685
	private Quaternion _endRotation = Quaternion.identity;
}
