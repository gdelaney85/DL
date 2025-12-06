using System;
using UnityEngine;

// Token: 0x020009B5 RID: 2485
public class DragonAnimationDeadCameraScroll : MonoBehaviour
{
	// Token: 0x060048C9 RID: 18633 RVA: 0x00141C7C File Offset: 0x0013FE7C
	private void Start()
	{
		this._startPoint = base.transform.position;
	}

	// Token: 0x060048CA RID: 18634 RVA: 0x00141C90 File Offset: 0x0013FE90
	private void Update()
	{
		this._delta += Time.deltaTime;
		if (this._delta < this.MaxTimeAnimation * 0.75f && !this.InstantDestroy)
		{
			base.transform.position = Vector3.Lerp(this._startPoint, this.endPoint, this._delta / this.MaxTimeAnimation) + Mathf.Sin(3.1415927f * this._delta / this.MaxTimeAnimation) * Vector3.up * 4f;
			base.transform.Rotate(base.transform.right * 1440f * Time.deltaTime);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(this);
		}
	}

	// Token: 0x04003917 RID: 14615
	private float _delta;

	// Token: 0x04003918 RID: 14616
	public Vector3 endPoint;

	// Token: 0x04003919 RID: 14617
	public float MaxTimeAnimation;

	// Token: 0x0400391A RID: 14618
	public bool InstantDestroy;

	// Token: 0x0400391B RID: 14619
	private Vector3 _startPoint = Vector3.zero;
}
