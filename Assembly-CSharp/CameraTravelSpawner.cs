using System;
using UnityEngine;

// Token: 0x020008B5 RID: 2229
public class CameraTravelSpawner : MonoBehaviour
{
	// Token: 0x06003F3E RID: 16190 RVA: 0x0010E8F0 File Offset: 0x0010CAF0
	private void Start()
	{
		this.EnableMainCamera(false);
		this.StartPoint = base.transform.position;
		this.StartRotation = base.transform.rotation;
	}

	// Token: 0x06003F3F RID: 16191 RVA: 0x0010E928 File Offset: 0x0010CB28
	private void EnableMainCamera(bool enabled)
	{
		if (CameraController.Instance)
		{
			CameraController.Instance.EnableCameraController(enabled);
		}
		else
		{
			Camera.main.GetComponent<CameraOrientativeTrigger>().enabled = enabled;
		}
	}

	// Token: 0x06003F40 RID: 16192 RVA: 0x0010E964 File Offset: 0x0010CB64
	private void Update()
	{
		this._deltaTime += Time.deltaTime;
		switch (this._phase)
		{
		case CameraTravelSpawner.PhaseCam.MOVE:
		case CameraTravelSpawner.PhaseCam.RETURN:
			this.CheckMovement(this._phase == CameraTravelSpawner.PhaseCam.RETURN);
			break;
		case CameraTravelSpawner.PhaseCam.WAIT:
			base.transform.position = this.EndPoint;
			base.transform.rotation = this.EndRotation;
			if (this.OnWaitCallback != null && !this._waitCallbackCalled)
			{
				this._waitCallbackCalled = true;
				this.OnWaitCallback();
			}
			break;
		}
		if (this._deltaTime >= this.TimeMovement && this._phase != CameraTravelSpawner.PhaseCam.WAIT)
		{
			iTween.Stop(base.gameObject);
			this._deltaTime = 0f;
			this._phase = ((this._phase != CameraTravelSpawner.PhaseCam.MOVE) ? CameraTravelSpawner.PhaseCam.FINISH : CameraTravelSpawner.PhaseCam.WAIT);
			if (this._phase == CameraTravelSpawner.PhaseCam.WAIT && this.CanApplyShake)
			{
				iTween.ShakePosition(base.gameObject, iTween.Hash(new object[]
				{
					"amount",
					Vector3.one * 0.05f,
					"time",
					(this.TimeMovement + this.TimeWaiting) * 0.9f
				}));
			}
		}
		else if (this._deltaTime >= this.TimeWaiting && this._phase == CameraTravelSpawner.PhaseCam.WAIT)
		{
			iTween.Stop(base.gameObject);
			Vector3 zero = Vector3.zero;
			Quaternion identity = Quaternion.identity;
			if (!GameController.instance.Is2DLevel)
			{
				this.ForceEndPosition(ref zero, ref identity);
				this.StartPoint = zero;
				this.StartRotation = identity;
			}
			this._deltaTime = 0f;
			this._phase = CameraTravelSpawner.PhaseCam.RETURN;
		}
		if (this._phase == CameraTravelSpawner.PhaseCam.FINISH)
		{
			if (this.OnEndCallback != null)
			{
				this.OnEndCallback();
			}
			this.EnableMainCamera(true);
			Camera.main.transform.position = this.StartPoint;
			Camera.main.transform.rotation = this.StartRotation;
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06003F41 RID: 16193 RVA: 0x0010EB8C File Offset: 0x0010CD8C
	private void ForceEndPosition(ref Vector3 outPosition, ref Quaternion rotation)
	{
		if (CameraController.Instance)
		{
			CameraController.Instance.ForceEndPosition(ref outPosition, ref rotation);
		}
		else
		{
			Camera.main.GetComponent<CameraOrientativeTrigger>().ForceEndPosition(ref outPosition, ref rotation);
		}
	}

	// Token: 0x06003F42 RID: 16194 RVA: 0x0010EBCC File Offset: 0x0010CDCC
	private void CheckMovement(bool isReturn)
	{
		float t = (!isReturn) ? (this._deltaTime / this.TimeMovement) : (1f - this._deltaTime / this.TimeMovement);
		base.transform.position = Vector3.Lerp(this.StartPoint, this.EndPoint, t);
		base.transform.rotation = Quaternion.Lerp(this.StartRotation, this.EndRotation, t);
	}

	// Token: 0x0400316B RID: 12651
	public Vector3 StartPoint = Vector3.zero;

	// Token: 0x0400316C RID: 12652
	public Quaternion StartRotation = Quaternion.identity;

	// Token: 0x0400316D RID: 12653
	public Vector3 EndPoint;

	// Token: 0x0400316E RID: 12654
	public Quaternion EndRotation;

	// Token: 0x0400316F RID: 12655
	public float TimeMovement = 1f;

	// Token: 0x04003170 RID: 12656
	public float TimeWaiting = 1f;

	// Token: 0x04003171 RID: 12657
	public bool CanApplyShake = true;

	// Token: 0x04003172 RID: 12658
	public Action OnWaitCallback;

	// Token: 0x04003173 RID: 12659
	public Action OnEndCallback;

	// Token: 0x04003174 RID: 12660
	private float _deltaTime;

	// Token: 0x04003175 RID: 12661
	private CameraTravelSpawner.PhaseCam _phase;

	// Token: 0x04003176 RID: 12662
	private bool _waitCallbackCalled;

	// Token: 0x020008B6 RID: 2230
	private enum PhaseCam
	{
		// Token: 0x04003178 RID: 12664
		MOVE,
		// Token: 0x04003179 RID: 12665
		WAIT,
		// Token: 0x0400317A RID: 12666
		RETURN,
		// Token: 0x0400317B RID: 12667
		FINISH
	}
}
