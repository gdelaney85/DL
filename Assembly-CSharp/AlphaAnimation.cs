using System;
using UnityEngine;

// Token: 0x02000A1C RID: 2588
public class AlphaAnimation : MonoBehaviour
{
	// Token: 0x06004CCF RID: 19663 RVA: 0x00158FB0 File Offset: 0x001571B0
	private void Start()
	{
		this._widget = base.GetComponent<UIWidget>();
		if (this.isReverse)
		{
			this._widget.alpha = 0f;
		}
		else
		{
			this._widget.alpha = 1f;
		}
	}

	// Token: 0x06004CD0 RID: 19664 RVA: 0x00158FFC File Offset: 0x001571FC
	private void Update()
	{
		if (this._end)
		{
			return;
		}
		if (!this._widget)
		{
			if (this.CallbackEnd != null)
			{
				this.CallbackEnd();
			}
			this._end = true;
			UnityEngine.Object.Destroy(this);
		}
		else
		{
			this._deltaTime += Time.deltaTime;
			this._widget.alpha = Mathf.Lerp(0f, 1f, (!this.isReverse) ? (this._deltaTime / 0.5f) : (1f - this._deltaTime / 0.5f));
			if (this._deltaTime >= 0.5f)
			{
				this._end = true;
				if (this.CallbackEnd != null)
				{
					this.CallbackEnd();
				}
				UnityEngine.Object.Destroy(this);
			}
		}
	}

	// Token: 0x04003C23 RID: 15395
	private const float kTime = 0.5f;

	// Token: 0x04003C24 RID: 15396
	public Action CallbackEnd;

	// Token: 0x04003C25 RID: 15397
	public bool isReverse;

	// Token: 0x04003C26 RID: 15398
	private float _deltaTime;

	// Token: 0x04003C27 RID: 15399
	private UIWidget _widget;

	// Token: 0x04003C28 RID: 15400
	private bool _end;
}
