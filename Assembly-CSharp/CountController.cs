using System;
using UnityEngine;

// Token: 0x02000AE4 RID: 2788
public class CountController : MonoBehaviour
{
	// Token: 0x0600527A RID: 21114 RVA: 0x0017C230 File Offset: 0x0017A430
	public void Reset()
	{
		this.initialized = false;
	}

	// Token: 0x0600527B RID: 21115 RVA: 0x0017C23C File Offset: 0x0017A43C
	public void Init(int initValue, int toValue, Action aCallback)
	{
		this.initialized = true;
		this.fromValue = initValue;
		this.startTime = Time.time;
		this.maxValue = toValue;
		this.callback = aCallback;
	}

	// Token: 0x0600527C RID: 21116 RVA: 0x0017C268 File Offset: 0x0017A468
	public void Init(int initValue, int toValue, string key, ResourceData res, Action aCallback)
	{
		this.initialized = true;
		this.fromValue = initValue;
		this.startTime = Time.time;
		this.maxValue = toValue;
		this.keyToLocalize = key;
		this.resource = res;
		this.callback = aCallback;
	}

	// Token: 0x0600527D RID: 21117 RVA: 0x0017C2A4 File Offset: 0x0017A4A4
	public void Init(float initValue, float toValue, float stepFloat, bool withPerc, Action aCallback)
	{
		this.initialized = true;
		this.step = stepFloat;
		this.withPercent = withPerc;
		this.fromValue = Mathf.CeilToInt(initValue / this.step);
		this.startTime = Time.time;
		this.maxValue = Mathf.CeilToInt(toValue / this.step);
		this.callback = aCallback;
	}

	// Token: 0x0600527E RID: 21118 RVA: 0x0017C300 File Offset: 0x0017A500
	public void Init(int toValue, Action aCallback)
	{
		this.Init(0, toValue, aCallback);
	}

	// Token: 0x0600527F RID: 21119 RVA: 0x0017C30C File Offset: 0x0017A50C
	private void Update()
	{
		if (!this.initialized)
		{
			return;
		}
		float t = (Time.time - this.startTime) / this.timeToCount;
		this.shownValue = Mathf.Lerp((float)this.fromValue, (float)this.maxValue, t);
		if (this.step == 1f)
		{
			this.shownValue = (float)Mathf.CeilToInt(this.shownValue);
		}
		if (this.shownValue == (float)this.maxValue)
		{
			this.initialized = false;
			if (this.callback != null)
			{
				this.callback();
			}
		}
		this.shownValue *= this.step;
		if (this.resource != null && !string.IsNullOrEmpty(this.keyToLocalize))
		{
			this.label.SetKey(this.keyToLocalize, false, new string[]
			{
				GameResourcesManager.GetResourceNameNotLocalized(this.resource, (int)this.shownValue),
				PrototypeHelper.FormatValueWithPoints(this.shownValue)
			});
		}
		else
		{
			this.label.SetText(PrototypeHelper.FormatValueWithPoints(this.shownValue) + ((!this.withPercent) ? string.Empty : "%"), false);
		}
	}

	// Token: 0x04004304 RID: 17156
	public UILabel label;

	// Token: 0x04004305 RID: 17157
	public float timeToCount = 0.4f;

	// Token: 0x04004306 RID: 17158
	private float startTime;

	// Token: 0x04004307 RID: 17159
	private int maxValue;

	// Token: 0x04004308 RID: 17160
	private bool initialized;

	// Token: 0x04004309 RID: 17161
	private float shownValue;

	// Token: 0x0400430A RID: 17162
	private int fromValue;

	// Token: 0x0400430B RID: 17163
	private string keyToLocalize = string.Empty;

	// Token: 0x0400430C RID: 17164
	private ResourceData resource;

	// Token: 0x0400430D RID: 17165
	private Action callback;

	// Token: 0x0400430E RID: 17166
	private float step = 1f;

	// Token: 0x0400430F RID: 17167
	private bool withPercent;
}
