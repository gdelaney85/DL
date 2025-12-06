using System;
using UnityEngine;

// Token: 0x02000A27 RID: 2599
public class DialogBoxEffect : MonoBehaviour
{
	// Token: 0x06004D02 RID: 19714 RVA: 0x00159D48 File Offset: 0x00157F48
	private void Start()
	{
		if (this._widget)
		{
			this.Init();
		}
	}

	// Token: 0x06004D03 RID: 19715 RVA: 0x00159D60 File Offset: 0x00157F60
	public void StartEffect(bool isReverse)
	{
		this._reverse = isReverse;
		base.transform.localPosition = ((!isReverse) ? this._startPosition : this._endPosition);
		this._startEffect = true;
		this._deltaTime = 0f;
	}

	// Token: 0x06004D04 RID: 19716 RVA: 0x00159DA0 File Offset: 0x00157FA0
	private void Init()
	{
		this._widget = base.GetComponent<UIWidget>();
		this._widget.alpha = 0f;
	}

	// Token: 0x06004D05 RID: 19717 RVA: 0x00159DC0 File Offset: 0x00157FC0
	public void InitPosition()
	{
		this._startPosition = base.transform.localPosition - Vector3.up * 10f;
		this._endPosition = base.transform.localPosition;
		if (!this._widget)
		{
			this.Init();
		}
		this._widget.alpha = 0f;
	}

	// Token: 0x06004D06 RID: 19718 RVA: 0x00159E2C File Offset: 0x0015802C
	private void Update()
	{
		if (!this._startEffect)
		{
			return;
		}
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime > 0.125f)
		{
			this.EndEffect();
		}
		else
		{
			this.UpdateEffect();
		}
	}

	// Token: 0x06004D07 RID: 19719 RVA: 0x00159E78 File Offset: 0x00158078
	private void UpdateEffect()
	{
		float t = (!this._reverse) ? (this._deltaTime / 0.125f) : (1f - this._deltaTime / 0.125f);
		this._widget.alpha = Mathf.Lerp(0f, 1f, t);
		base.transform.localPosition = Vector3.Lerp(this._startPosition, this._endPosition, t);
	}

	// Token: 0x06004D08 RID: 19720 RVA: 0x00159EEC File Offset: 0x001580EC
	private void EndEffect()
	{
		this._deltaTime = 0f;
		this._startEffect = false;
		base.transform.localPosition = ((!this._reverse) ? this._endPosition : this._startPosition);
		this._widget.alpha = ((!this._reverse) ? 1f : 0f);
	}

	// Token: 0x04003C54 RID: 15444
	private const float kTimeEffect = 0.125f;

	// Token: 0x04003C55 RID: 15445
	private const float kOffsetEffect = 10f;

	// Token: 0x04003C56 RID: 15446
	private bool _reverse;

	// Token: 0x04003C57 RID: 15447
	private bool _startEffect;

	// Token: 0x04003C58 RID: 15448
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x04003C59 RID: 15449
	private Vector3 _endPosition = Vector3.zero;

	// Token: 0x04003C5A RID: 15450
	private UIWidget _widget;

	// Token: 0x04003C5B RID: 15451
	private float _deltaTime;
}
