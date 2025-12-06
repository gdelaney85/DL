using System;
using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

// Token: 0x0200031D RID: 797
public abstract class UITweener : MonoBehaviour
{
	// Token: 0x1700034E RID: 846
	// (get) Token: 0x06001A08 RID: 6664 RVA: 0x00071FC0 File Offset: 0x000701C0
	public float amountPerDelta
	{
		get
		{
			if (this.mDuration != this.duration)
			{
				this.mDuration = this.duration;
				this.mAmountPerDelta = Mathf.Abs((this.duration <= 0f) ? 1000f : (1f / this.duration)) * Mathf.Sign(this.mAmountPerDelta);
			}
			return this.mAmountPerDelta;
		}
	}

	// Token: 0x1700034F RID: 847
	// (get) Token: 0x06001A09 RID: 6665 RVA: 0x00072030 File Offset: 0x00070230
	// (set) Token: 0x06001A0A RID: 6666 RVA: 0x00072038 File Offset: 0x00070238
	public float tweenFactor
	{
		get
		{
			return this.mFactor;
		}
		set
		{
			this.mFactor = Mathf.Clamp01(value);
		}
	}

	// Token: 0x17000350 RID: 848
	// (get) Token: 0x06001A0B RID: 6667 RVA: 0x00072048 File Offset: 0x00070248
	public Direction direction
	{
		get
		{
			return (this.amountPerDelta >= 0f) ? Direction.Forward : Direction.Reverse;
		}
	}

	// Token: 0x06001A0C RID: 6668 RVA: 0x00072064 File Offset: 0x00070264
	private void Reset()
	{
		if (!this.mStarted)
		{
			this.SetStartToCurrentValue();
			this.SetEndToCurrentValue();
		}
	}

	// Token: 0x06001A0D RID: 6669 RVA: 0x00072080 File Offset: 0x00070280
	protected virtual void Start()
	{
		this.Update();
	}

	// Token: 0x06001A0E RID: 6670 RVA: 0x00072088 File Offset: 0x00070288
	private void Update()
	{
		float num = (!this.ignoreTimeScale) ? Time.deltaTime : RealTime.deltaTime;
		float num2 = (!this.ignoreTimeScale) ? Time.time : RealTime.time;
		if (!this.mStarted)
		{
			this.mStarted = true;
			this.mStartTime = num2 + this.delay;
		}
		if (num2 < this.mStartTime)
		{
			return;
		}
		this.mFactor += this.amountPerDelta * num;
		if (this.style == UITweener.Style.Loop)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor -= Mathf.Floor(this.mFactor);
			}
		}
		else if (this.style == UITweener.Style.PingPong)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor = 1f - (this.mFactor - Mathf.Floor(this.mFactor));
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
			else if (this.mFactor < 0f)
			{
				this.mFactor = -this.mFactor;
				this.mFactor -= Mathf.Floor(this.mFactor);
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
		}
		if (this.style == UITweener.Style.Once && (this.duration == 0f || this.mFactor > 1f || this.mFactor < 0f))
		{
			this.mFactor = Mathf.Clamp01(this.mFactor);
			this.Sample(this.mFactor, true);
			base.enabled = false;
			if (UITweener.current == null)
			{
				UITweener uitweener = UITweener.current;
				UITweener.current = this;
				if (this.onFinished != null)
				{
					this.mTemp = this.onFinished;
					this.onFinished = new List<EventDelegate>();
					EventDelegate.Execute(this.mTemp);
					for (int i = 0; i < this.mTemp.Count; i++)
					{
						EventDelegate eventDelegate = this.mTemp[i];
						if (eventDelegate != null && !eventDelegate.oneShot)
						{
							EventDelegate.Add(this.onFinished, eventDelegate, eventDelegate.oneShot);
						}
					}
					this.mTemp = null;
				}
				if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
				{
					this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
				}
				UITweener.current = uitweener;
			}
		}
		else
		{
			this.Sample(this.mFactor, false);
		}
	}

	// Token: 0x06001A0F RID: 6671 RVA: 0x00072324 File Offset: 0x00070524
	public void SetOnFinished(EventDelegate.Callback del)
	{
		EventDelegate.Set(this.onFinished, del);
	}

	// Token: 0x06001A10 RID: 6672 RVA: 0x00072334 File Offset: 0x00070534
	public void SetOnFinished(EventDelegate del)
	{
		EventDelegate.Set(this.onFinished, del);
	}

	// Token: 0x06001A11 RID: 6673 RVA: 0x00072344 File Offset: 0x00070544
	public void AddOnFinished(EventDelegate.Callback del)
	{
		EventDelegate.Add(this.onFinished, del);
	}

	// Token: 0x06001A12 RID: 6674 RVA: 0x00072354 File Offset: 0x00070554
	public void AddOnFinished(EventDelegate del)
	{
		EventDelegate.Add(this.onFinished, del);
	}

	// Token: 0x06001A13 RID: 6675 RVA: 0x00072364 File Offset: 0x00070564
	public void RemoveOnFinished(EventDelegate del)
	{
		if (this.onFinished != null)
		{
			this.onFinished.Remove(del);
		}
		if (this.mTemp != null)
		{
			this.mTemp.Remove(del);
		}
	}

	// Token: 0x06001A14 RID: 6676 RVA: 0x000723A4 File Offset: 0x000705A4
	private void OnDisable()
	{
		this.mStarted = false;
	}

	// Token: 0x06001A15 RID: 6677 RVA: 0x000723B0 File Offset: 0x000705B0
	public void Sample(float factor, bool isFinished)
	{
		float num = Mathf.Clamp01(factor);
		if (this.method == UITweener.Method.EaseIn)
		{
			num = 1f - Mathf.Sin(1.5707964f * (1f - num));
			if (this.steeperCurves)
			{
				num *= num;
			}
		}
		else if (this.method == UITweener.Method.EaseOut)
		{
			num = Mathf.Sin(1.5707964f * num);
			if (this.steeperCurves)
			{
				num = 1f - num;
				num = 1f - num * num;
			}
		}
		else if (this.method == UITweener.Method.EaseInOut)
		{
			num -= Mathf.Sin(num * 6.2831855f) / 6.2831855f;
			if (this.steeperCurves)
			{
				num = num * 2f - 1f;
				float num2 = Mathf.Sign(num);
				num = 1f - Mathf.Abs(num);
				num = 1f - num * num;
				num = num2 * num * 0.5f + 0.5f;
			}
		}
		else if (this.method == UITweener.Method.BounceIn)
		{
			num = this.BounceLogic(num);
		}
		else if (this.method == UITweener.Method.BounceOut)
		{
			num = 1f - this.BounceLogic(1f - num);
		}
		this.OnUpdate((this.animationCurve == null) ? num : this.animationCurve.Evaluate(num), isFinished);
	}

	// Token: 0x06001A16 RID: 6678 RVA: 0x00072504 File Offset: 0x00070704
	private float BounceLogic(float val)
	{
		if (val < 0.363636f)
		{
			val = 7.5685f * val * val;
		}
		else if (val < 0.727272f)
		{
			val = 7.5625f * (val -= 0.545454f) * val + 0.75f;
		}
		else if (val < 0.90909f)
		{
			val = 7.5625f * (val -= 0.818181f) * val + 0.9375f;
		}
		else
		{
			val = 7.5625f * (val -= 0.9545454f) * val + 0.984375f;
		}
		return val;
	}

	// Token: 0x06001A17 RID: 6679 RVA: 0x0007259C File Offset: 0x0007079C
	[Obsolete("Use PlayForward() instead")]
	public void Play()
	{
		this.Play(true);
	}

	// Token: 0x06001A18 RID: 6680 RVA: 0x000725A8 File Offset: 0x000707A8
	public void PlayForward()
	{
		this.Play(true);
	}

	// Token: 0x06001A19 RID: 6681 RVA: 0x000725B4 File Offset: 0x000707B4
	public void PlayReverse()
	{
		this.Play(false);
	}

	// Token: 0x06001A1A RID: 6682 RVA: 0x000725C0 File Offset: 0x000707C0
	public void Play(bool forward)
	{
		this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		if (!forward)
		{
			this.mAmountPerDelta = -this.mAmountPerDelta;
		}
		base.enabled = true;
		this.Update();
	}

	// Token: 0x06001A1B RID: 6683 RVA: 0x000725F4 File Offset: 0x000707F4
	public void ResetToBeginning()
	{
		this.mStarted = false;
		this.mFactor = ((this.amountPerDelta >= 0f) ? 0f : 1f);
		this.Sample(this.mFactor, false);
	}

	// Token: 0x06001A1C RID: 6684 RVA: 0x00072630 File Offset: 0x00070830
	public void Toggle()
	{
		if (this.mFactor > 0f)
		{
			this.mAmountPerDelta = -this.amountPerDelta;
		}
		else
		{
			this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		}
		base.enabled = true;
	}

	// Token: 0x06001A1D RID: 6685
	protected abstract void OnUpdate(float factor, bool isFinished);

	// Token: 0x06001A1E RID: 6686 RVA: 0x00072678 File Offset: 0x00070878
	public static T Begin<T>(GameObject go, float duration) where T : UITweener
	{
		T t = go.GetComponent<T>();
		if (t != null && t.tweenGroup != 0)
		{
			t = (T)((object)null);
			T[] components = go.GetComponents<T>();
			int i = 0;
			int num = components.Length;
			while (i < num)
			{
				t = components[i];
				if (t != null && t.tweenGroup == 0)
				{
					break;
				}
				t = (T)((object)null);
				i++;
			}
		}
		if (t == null)
		{
			t = go.AddComponent<T>();
			if (t == null)
			{
				Debug.LogError(string.Concat(new object[]
				{
					"Unable to add ",
					typeof(T),
					" to ",
					NGUITools.GetHierarchy(go)
				}), go);
				return (T)((object)null);
			}
		}
		t.mStarted = false;
		t.duration = duration;
		t.mFactor = 0f;
		t.mAmountPerDelta = Mathf.Abs(t.amountPerDelta);
		t.style = UITweener.Style.Once;
		t.animationCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f, 0f, 1f),
			new Keyframe(1f, 1f, 1f, 0f)
		});
		t.eventReceiver = null;
		t.callWhenFinished = null;
		t.enabled = true;
		return t;
	}

	// Token: 0x06001A1F RID: 6687 RVA: 0x00072848 File Offset: 0x00070A48
	public virtual void SetStartToCurrentValue()
	{
	}

	// Token: 0x06001A20 RID: 6688 RVA: 0x0007284C File Offset: 0x00070A4C
	public virtual void SetEndToCurrentValue()
	{
	}

	// Token: 0x040012F2 RID: 4850
	public static UITweener current;

	// Token: 0x040012F3 RID: 4851
	[HideInInspector]
	public UITweener.Method method;

	// Token: 0x040012F4 RID: 4852
	[HideInInspector]
	public UITweener.Style style;

	// Token: 0x040012F5 RID: 4853
	[HideInInspector]
	public AnimationCurve animationCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 1f),
		new Keyframe(1f, 1f, 1f, 0f)
	});

	// Token: 0x040012F6 RID: 4854
	[HideInInspector]
	public bool ignoreTimeScale = true;

	// Token: 0x040012F7 RID: 4855
	[HideInInspector]
	public float delay;

	// Token: 0x040012F8 RID: 4856
	[HideInInspector]
	public float duration = 1f;

	// Token: 0x040012F9 RID: 4857
	[HideInInspector]
	public bool steeperCurves;

	// Token: 0x040012FA RID: 4858
	[HideInInspector]
	public int tweenGroup;

	// Token: 0x040012FB RID: 4859
	[HideInInspector]
	public List<EventDelegate> onFinished = new List<EventDelegate>();

	// Token: 0x040012FC RID: 4860
	[HideInInspector]
	public GameObject eventReceiver;

	// Token: 0x040012FD RID: 4861
	[HideInInspector]
	public string callWhenFinished;

	// Token: 0x040012FE RID: 4862
	private bool mStarted;

	// Token: 0x040012FF RID: 4863
	private float mStartTime;

	// Token: 0x04001300 RID: 4864
	private float mDuration;

	// Token: 0x04001301 RID: 4865
	private float mAmountPerDelta = 1000f;

	// Token: 0x04001302 RID: 4866
	private float mFactor;

	// Token: 0x04001303 RID: 4867
	private List<EventDelegate> mTemp;

	// Token: 0x0200031E RID: 798
	public enum Method
	{
		// Token: 0x04001305 RID: 4869
		Linear,
		// Token: 0x04001306 RID: 4870
		EaseIn,
		// Token: 0x04001307 RID: 4871
		EaseOut,
		// Token: 0x04001308 RID: 4872
		EaseInOut,
		// Token: 0x04001309 RID: 4873
		BounceIn,
		// Token: 0x0400130A RID: 4874
		BounceOut
	}

	// Token: 0x0200031F RID: 799
	public enum Style
	{
		// Token: 0x0400130C RID: 4876
		Once,
		// Token: 0x0400130D RID: 4877
		Loop,
		// Token: 0x0400130E RID: 4878
		PingPong
	}
}
