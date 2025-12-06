using System;
using UnityEngine;

// Token: 0x02000990 RID: 2448
public class RoamBehaviorOrientative : RoamBehavior
{
	// Token: 0x060047B2 RID: 18354 RVA: 0x0013AD48 File Offset: 0x00138F48
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._previouosPathPoint = this.CopyGameObjectTransform(base.gameObject);
		this._currentPathPoint = this.CopyGameObjectTransform(base.gameObject);
		this._distanceBetweenPathPoints = 0f;
	}

	// Token: 0x060047B3 RID: 18355 RVA: 0x0013AD8C File Offset: 0x00138F8C
	public override Vector3 GetFrameOrientation()
	{
		if (this._goToFollow != null && this._goToFollow != this._currentPathPoint)
		{
			UnityEngine.Object.Destroy(this._previouosPathPoint);
			this._previouosPathPoint = this.CopyGameObjectTransform(this._currentPathPoint);
			UnityEngine.Object.Destroy(this._currentPathPoint);
			this._currentPathPoint = this.CopyGameObjectTransform(this._goToFollow);
		}
		if (this._distanceBetweenPathPoints > 0f)
		{
			float num = Vector3.Distance(base.transform.position, this._currentPathPoint.transform.position);
			float t = num / this._distanceBetweenPathPoints;
			return Vector3.Lerp(this._currentPathPoint.transform.forward, this._previouosPathPoint.transform.forward, t);
		}
		if (this._previouosPathPoint != null)
		{
			return this._previouosPathPoint.transform.forward;
		}
		return this._movement;
	}

	// Token: 0x060047B4 RID: 18356 RVA: 0x0013AE84 File Offset: 0x00139084
	private GameObject CopyGameObjectTransform(GameObject go)
	{
		return new GameObject
		{
			transform = 
			{
				position = go.transform.position,
				rotation = go.transform.rotation,
				localScale = go.transform.localScale
			}
		};
	}

	// Token: 0x040037B6 RID: 14262
	private GameObject _previouosPathPoint;

	// Token: 0x040037B7 RID: 14263
	private GameObject _currentPathPoint;

	// Token: 0x040037B8 RID: 14264
	private float _distanceBetweenPathPoints;
}
