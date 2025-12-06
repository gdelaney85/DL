using System;
using UnityEngine;

// Token: 0x02000A58 RID: 2648
public class CardFlipperController : MonoBehaviour
{
	// Token: 0x06004DE9 RID: 19945 RVA: 0x0015E57C File Offset: 0x0015C77C
	private void Start()
	{
		this.ObjA.SetActive(this.Shown == ShownObj.A);
		this.ObjB.SetActive(this.Shown != ShownObj.A);
		this._ed = new EventDelegate(delegate()
		{
			this.EndFlip();
		});
	}

	// Token: 0x06004DEA RID: 19946 RVA: 0x0015E5CC File Offset: 0x0015C7CC
	public void AddFinishCallback(Action callback)
	{
		this.finishCallback = callback;
		this.finishEventDelegate = new EventDelegate(delegate()
		{
			if (this.finishCallback != null)
			{
				this.finishCallback();
			}
			this._twr.RemoveOnFinished(this.finishEventDelegate);
		});
	}

	// Token: 0x06004DEB RID: 19947 RVA: 0x0015E5EC File Offset: 0x0015C7EC
	public void RemoveCallback()
	{
		this.finishCallback = null;
	}

	// Token: 0x06004DEC RID: 19948 RVA: 0x0015E5F8 File Offset: 0x0015C7F8
	public void ForceShow(ShownObj side)
	{
		this.Shown = side;
		this.ObjA.SetActive(this.Shown == ShownObj.A);
		this.ObjB.SetActive(this.Shown != ShownObj.A);
		if (this.Shown == ShownObj.A)
		{
			this.ObjA.transform.localRotation = Quaternion.identity;
		}
		if (this.Shown == ShownObj.B)
		{
			this.ObjB.transform.localRotation = Quaternion.identity;
		}
	}

	// Token: 0x06004DED RID: 19949 RVA: 0x0015E678 File Offset: 0x0015C878
	public void FlipTo(ShownObj side)
	{
		if (side == this.Shown)
		{
			if (this.finishCallback != null)
			{
				this.finishCallback();
			}
		}
		else
		{
			this.Flip();
		}
	}

	// Token: 0x06004DEE RID: 19950 RVA: 0x0015E6A8 File Offset: 0x0015C8A8
	private Vector3 GetVector3Rotation()
	{
		if (this.Direction == FlipDirection.Horizontal)
		{
			return new Vector3(0f, 90f, 0f);
		}
		if (this.Direction == FlipDirection.Vertical)
		{
			return new Vector3(90f, 0f, 0f);
		}
		return Vector3.zero;
	}

	// Token: 0x06004DEF RID: 19951 RVA: 0x0015E6FC File Offset: 0x0015C8FC
	public void Flip()
	{
		if (this.Shown == ShownObj.A)
		{
			this.Shown = ShownObj.B;
			this._fromObj = this.ObjA;
			this._toObj = this.ObjB;
		}
		else
		{
			this.Shown = ShownObj.A;
			this._fromObj = this.ObjB;
			this._toObj = this.ObjA;
		}
		this._twr = TweenRotation.Begin(this._fromObj, this.TimeAnimation, Quaternion.Euler(Vector3.zero));
		this._twr.from = Vector3.zero;
		this._twr.to = this.GetVector3Rotation();
		this._twr.AddOnFinished(this._ed);
	}

	// Token: 0x06004DF0 RID: 19952 RVA: 0x0015E7AC File Offset: 0x0015C9AC
	private void EndFlip()
	{
		this._fromObj.SetActive(false);
		this._toObj.SetActive(true);
		this._twr.RemoveOnFinished(this._ed);
		this._twr = TweenRotation.Begin(this._toObj, this.TimeAnimation, Quaternion.Euler(this.GetVector3Rotation()));
		this._twr.from = this.GetVector3Rotation();
		this._twr.to = Vector3.zero;
		if (this.finishEventDelegate != null)
		{
			this._twr.AddOnFinished(this.finishEventDelegate);
		}
	}

	// Token: 0x04003D2D RID: 15661
	public ShownObj Shown;

	// Token: 0x04003D2E RID: 15662
	public float TimeAnimation = 0.3f;

	// Token: 0x04003D2F RID: 15663
	public FlipDirection Direction;

	// Token: 0x04003D30 RID: 15664
	public GameObject ObjA;

	// Token: 0x04003D31 RID: 15665
	public GameObject ObjB;

	// Token: 0x04003D32 RID: 15666
	private GameObject _fromObj;

	// Token: 0x04003D33 RID: 15667
	private GameObject _toObj;

	// Token: 0x04003D34 RID: 15668
	private TweenRotation _twr;

	// Token: 0x04003D35 RID: 15669
	private EventDelegate _ed;

	// Token: 0x04003D36 RID: 15670
	private Action finishCallback;

	// Token: 0x04003D37 RID: 15671
	private EventDelegate finishEventDelegate;
}
