using System;
using UnityEngine;

// Token: 0x0200034B RID: 843
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/UI/Viewport Camera")]
public class UIViewport : MonoBehaviour
{
	// Token: 0x06001C4F RID: 7247 RVA: 0x0008493C File Offset: 0x00082B3C
	private void Start()
	{
		this.mCam = base.GetComponent<Camera>();
		if (this.sourceCamera == null)
		{
			this.sourceCamera = Camera.main;
		}
	}

	// Token: 0x06001C50 RID: 7248 RVA: 0x00084974 File Offset: 0x00082B74
	private void LateUpdate()
	{
		if (this.topLeft != null && this.bottomRight != null)
		{
			if (this.topLeft.gameObject.activeInHierarchy)
			{
				Vector3 vector = this.sourceCamera.WorldToScreenPoint(this.topLeft.position);
				Vector3 vector2 = this.sourceCamera.WorldToScreenPoint(this.bottomRight.position);
				Rect rect = new Rect(vector.x / (float)Screen.width, vector2.y / (float)Screen.height, (vector2.x - vector.x) / (float)Screen.width, (vector.y - vector2.y) / (float)Screen.height);
				float num = this.fullSize * rect.height;
				if (rect != this.mCam.rect)
				{
					this.mCam.rect = rect;
				}
				if (this.mCam.orthographicSize != num)
				{
					this.mCam.orthographicSize = num;
				}
				this.mCam.enabled = true;
			}
			else
			{
				this.mCam.enabled = false;
			}
		}
	}

	// Token: 0x04001504 RID: 5380
	public Camera sourceCamera;

	// Token: 0x04001505 RID: 5381
	public Transform topLeft;

	// Token: 0x04001506 RID: 5382
	public Transform bottomRight;

	// Token: 0x04001507 RID: 5383
	public float fullSize = 1f;

	// Token: 0x04001508 RID: 5384
	private Camera mCam;
}
