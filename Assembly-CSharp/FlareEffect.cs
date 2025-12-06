using System;
using UnityEngine;

// Token: 0x02000B9F RID: 2975
public class FlareEffect : MonoBehaviour
{
	// Token: 0x06005974 RID: 22900 RVA: 0x00196FD0 File Offset: 0x001951D0
	private void Start()
	{
		this.FlareTex = base.GetComponent<UISprite>();
		this.FlareTex.alpha = 0f;
	}

	// Token: 0x06005975 RID: 22901 RVA: 0x00196FF0 File Offset: 0x001951F0
	private void Update()
	{
		if (this._flareActive)
		{
			this.FlareTex.alpha = Mathf.Lerp(1f, 0f, this._flareCounter / this.kFlareFadeTime);
			this._flareCounter += Time.deltaTime;
			if (this._flareCounter > this.kFlareFadeTime)
			{
				this._flareActive = false;
			}
		}
	}

	// Token: 0x06005976 RID: 22902 RVA: 0x0019705C File Offset: 0x0019525C
	public void Flare()
	{
		this._flareActive = true;
		this._flareCounter = 0f;
	}

	// Token: 0x04004AE0 RID: 19168
	private UISprite FlareTex;

	// Token: 0x04004AE1 RID: 19169
	private bool _flareActive;

	// Token: 0x04004AE2 RID: 19170
	private float _flareCounter;

	// Token: 0x04004AE3 RID: 19171
	private float kFlareFadeTime = 0.2f;
}
