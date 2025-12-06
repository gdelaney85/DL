using System;
using UnityEngine;

// Token: 0x02000CCA RID: 3274
public class PlatformDynamicRadial : Platform
{
	// Token: 0x060060C7 RID: 24775 RVA: 0x001C1C80 File Offset: 0x001BFE80
	private void Start()
	{
		PlatformDynamicRadialParameters componentInParent = base.transform.GetComponentInParent<PlatformDynamicRadialParameters>();
		if (componentInParent)
		{
			this.HaveTriggerAsigned = componentInParent.HaveTriggerAsigned;
			this.time = componentInParent.time;
			this.parentPath = componentInParent.ParentPath;
			this.PlayerCanPositioned = componentInParent.PlayerCanPositioned;
			this.UpOrForward = componentInParent.UpOrForward;
			this.Radius = componentInParent.Radius;
			this.StartDegrees = componentInParent.StartDegrees;
			this.Speed = componentInParent.Speed;
		}
		this._center = base.transform.position;
		this.OnEnablePlatform();
	}

	// Token: 0x060060C8 RID: 24776 RVA: 0x001C1D1C File Offset: 0x001BFF1C
	private void OnEnable()
	{
		this.OnEnablePlatform();
	}

	// Token: 0x060060C9 RID: 24777 RVA: 0x001C1D24 File Offset: 0x001BFF24
	private void FixedUpdate()
	{
		base.UpdateTime();
		base.OnMovementPlatform();
	}

	// Token: 0x060060CA RID: 24778 RVA: 0x001C1D34 File Offset: 0x001BFF34
	protected override void OnEnablePlatform()
	{
		base.OnEnablePlatform();
		this._canMove = true;
	}

	// Token: 0x060060CB RID: 24779 RVA: 0x001C1D44 File Offset: 0x001BFF44
	protected override Vector3 GetMoveNewPosition(int pathIndex, float DeltaStartTime)
	{
		Vector3 vector = this._center;
		if (this.UpOrForward)
		{
			vector += base.transform.right * Mathf.Sin(this._fixedDeltaTime * this.Speed + this.StartDegrees * 0.017453292f) * this.Radius;
			vector += base.transform.forward * Mathf.Cos(this._fixedDeltaTime * this.Speed + this.StartDegrees * 0.017453292f) * this.Radius;
		}
		else
		{
			vector += base.transform.right * Mathf.Sin(this._fixedDeltaTime * this.Speed + this.StartDegrees * 0.017453292f) * this.Radius;
			vector += base.transform.up * Mathf.Cos(this._fixedDeltaTime * this.Speed + this.StartDegrees * 0.017453292f) * this.Radius;
		}
		return vector;
	}

	// Token: 0x060060CC RID: 24780 RVA: 0x001C1E70 File Offset: 0x001C0070
	private void OnDrawGizmosSelected()
	{
		for (int i = 0; i < 360; i += 10)
		{
			float f = (float)i * 0.017453292f;
			Vector3 vector = base.transform.position;
			if (this.UpOrForward)
			{
				vector += base.transform.right * Mathf.Sin(f) * this.Radius;
				vector += base.transform.forward * Mathf.Cos(f) * this.Radius;
			}
			else
			{
				vector += base.transform.right * Mathf.Sin(f) * this.Radius;
				vector += base.transform.up * Mathf.Cos(f) * this.Radius;
			}
			Gizmos.DrawSphere(vector, 0.2f);
		}
	}

	// Token: 0x060060CD RID: 24781 RVA: 0x001C1F64 File Offset: 0x001C0164
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			base.OnTriggerEnterPlatform(true, other);
		}
	}

	// Token: 0x060060CE RID: 24782 RVA: 0x001C1F80 File Offset: 0x001C0180
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			base.OnTriggerEnterPlatform(false, other);
		}
	}

	// Token: 0x04005265 RID: 21093
	public bool UpOrForward;

	// Token: 0x04005266 RID: 21094
	public float Radius;

	// Token: 0x04005267 RID: 21095
	public float StartDegrees;

	// Token: 0x04005268 RID: 21096
	public float Speed = 1f;

	// Token: 0x04005269 RID: 21097
	private Vector3 _center;
}
