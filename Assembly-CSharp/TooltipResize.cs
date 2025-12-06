using System;
using UnityEngine;

// Token: 0x02000C3D RID: 3133
public class TooltipResize : MonoBehaviour
{
	// Token: 0x06005E0F RID: 24079 RVA: 0x001AF31C File Offset: 0x001AD51C
	private void Start()
	{
		if (this.cam == null)
		{
			this.cam = Camera.main;
			this.ZoomOut = GameData.Instance.GetGlobalSettingsByKey("nodemap_zoom_out", this.ZoomOut);
		}
		this._scale = base.transform.localScale;
	}

	// Token: 0x06005E10 RID: 24080 RVA: 0x001AF374 File Offset: 0x001AD574
	private void Update()
	{
		if (this.cam)
		{
			float d = 1f - this.cam.orthographicSize / this.ZoomOut;
			base.transform.localScale = this._scale - this._scale * d;
		}
	}

	// Token: 0x04004E7D RID: 20093
	private const float MaxTime = 1f;

	// Token: 0x04004E7E RID: 20094
	public Camera cam;

	// Token: 0x04004E7F RID: 20095
	private Vector3 _scale;

	// Token: 0x04004E80 RID: 20096
	public float ZoomOut = 0.45f;
}
