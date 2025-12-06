using System;
using UnityEngine;

// Token: 0x02000C58 RID: 3160
public class CollectableItemEffect : MonoBehaviour
{
	// Token: 0x06005EB0 RID: 24240 RVA: 0x001B41CC File Offset: 0x001B23CC
	private void Start()
	{
		if (this.Cam == null)
		{
			this.Cam = Camera.main;
		}
		if (GUIMain.Instance.ItemsGenericVisualContainer != null)
		{
			GUIMain.Instance.ItemsGenericVisualContainer.CheckDestroyGameObject();
		}
		this.fieldOfViewVertical = this.Cam.fieldOfView * 0.017453292f;
		this.YSizeHalved = this.ForwardCam * Mathf.Tan(this.fieldOfViewVertical * 0.5f);
		this.fieldOfViewHorizontal = 2f * Mathf.Atan(Mathf.Tan(this.fieldOfViewVertical * 0.5f) * this.Cam.aspect);
		this.XSizeHalved = this.ForwardCam * Mathf.Tan(this.fieldOfViewHorizontal * 0.5f);
	}

	// Token: 0x06005EB1 RID: 24241 RVA: 0x001B429C File Offset: 0x001B249C
	private void Update()
	{
		if (!this._finishAnimation)
		{
			this._placeUICounter += Time.deltaTime;
			Vector3 b = this.CalculateDestPosition(this._getDestPosition());
			base.transform.position = Vector3.Lerp(base.transform.position, b, this._placeUICounter / this.TimeToPlaceUI * (this._placeUICounter / this.TimeToPlaceUI));
			float num = Mathf.Lerp(this.RotationSpeed * 100f, this.RotationSpeed, this._placeUICounter / this.TimeToPlaceUI);
			base.transform.Rotate(Vector3.up, num * Time.deltaTime, Space.World);
			if (this._placeUICounter > this.TimeToPlaceUI + 0.1f)
			{
				this._finishAnimation = true;
				if (this._finishAction != null)
				{
					this._finishAction();
				}
			}
		}
	}

	// Token: 0x06005EB2 RID: 24242 RVA: 0x001B4380 File Offset: 0x001B2580
	public void SetFinishAction(OnFinishAction onFinishAction)
	{
		this._finishAction = onFinishAction;
	}

	// Token: 0x06005EB3 RID: 24243 RVA: 0x001B438C File Offset: 0x001B258C
	public void SetPositionAction(CollectableItemEffect.OnCalculateDestPosition OnDestPosition)
	{
		this._getDestPosition = OnDestPosition;
	}

	// Token: 0x06005EB4 RID: 24244 RVA: 0x001B4398 File Offset: 0x001B2598
	private Vector3 CalculateDestPosition(Vector3 viewportPos)
	{
		float d = (viewportPos.x - 0.5f) * this.XSizeHalved * 2f;
		float d2 = (viewportPos.y - 0.5f) * this.YSizeHalved * 2f;
		return this.Cam.transform.position + this.Cam.transform.forward * this.ForwardCam + this.Cam.transform.right * d + this.Cam.transform.up * d2;
	}

	// Token: 0x04004F6B RID: 20331
	private CollectableItemEffect.OnCalculateDestPosition _getDestPosition;

	// Token: 0x04004F6C RID: 20332
	private OnFinishAction _finishAction;

	// Token: 0x04004F6D RID: 20333
	public Camera Cam;

	// Token: 0x04004F6E RID: 20334
	public float ForwardCam = 19f;

	// Token: 0x04004F6F RID: 20335
	public float TimeToPlaceUI = 1.5f;

	// Token: 0x04004F70 RID: 20336
	public float RotationSpeed = 60f;

	// Token: 0x04004F71 RID: 20337
	private float XSizeHalved;

	// Token: 0x04004F72 RID: 20338
	private float YSizeHalved;

	// Token: 0x04004F73 RID: 20339
	private float fieldOfViewVertical;

	// Token: 0x04004F74 RID: 20340
	private float fieldOfViewHorizontal;

	// Token: 0x04004F75 RID: 20341
	private float _placeUICounter;

	// Token: 0x04004F76 RID: 20342
	private bool _finishAnimation;

	// Token: 0x02000E9D RID: 3741
	// (Invoke) Token: 0x06007032 RID: 28722
	public delegate Vector3 OnCalculateDestPosition();
}
