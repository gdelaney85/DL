using System;
using UnityEngine;

// Token: 0x0200031B RID: 795
[RequireComponent(typeof(AudioSource))]
[AddComponentMenu("NGUI/Tween/Tween Volume")]
public class TweenVolume : UITweener
{
	// Token: 0x17000348 RID: 840
	// (get) Token: 0x060019F2 RID: 6642 RVA: 0x00071C18 File Offset: 0x0006FE18
	public AudioSource audioSource
	{
		get
		{
			if (this.mSource == null)
			{
				this.mSource = base.GetComponent<AudioSource>();
				if (this.mSource == null)
				{
					this.mSource = base.GetComponent<AudioSource>();
					if (this.mSource == null)
					{
						Debug.LogError("TweenVolume needs an AudioSource to work with", this);
						base.enabled = false;
					}
				}
			}
			return this.mSource;
		}
	}

	// Token: 0x17000349 RID: 841
	// (get) Token: 0x060019F3 RID: 6643 RVA: 0x00071C88 File Offset: 0x0006FE88
	// (set) Token: 0x060019F4 RID: 6644 RVA: 0x00071C90 File Offset: 0x0006FE90
	[Obsolete("Use 'value' instead")]
	public float volume
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x1700034A RID: 842
	// (get) Token: 0x060019F5 RID: 6645 RVA: 0x00071C9C File Offset: 0x0006FE9C
	// (set) Token: 0x060019F6 RID: 6646 RVA: 0x00071CD0 File Offset: 0x0006FED0
	public float value
	{
		get
		{
			return (!(this.audioSource != null)) ? 0f : this.mSource.volume;
		}
		set
		{
			if (this.audioSource != null)
			{
				this.mSource.volume = value;
			}
		}
	}

	// Token: 0x060019F7 RID: 6647 RVA: 0x00071CF0 File Offset: 0x0006FEF0
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
		this.mSource.enabled = (this.mSource.volume > 0.01f);
	}

	// Token: 0x060019F8 RID: 6648 RVA: 0x00071D38 File Offset: 0x0006FF38
	public static TweenVolume Begin(GameObject go, float duration, float targetVolume)
	{
		TweenVolume tweenVolume = UITweener.Begin<TweenVolume>(go, duration);
		tweenVolume.from = tweenVolume.value;
		tweenVolume.to = targetVolume;
		if (targetVolume > 0f)
		{
			tweenVolume.audioSource.enabled = true;
			tweenVolume.audioSource.Play();
		}
		return tweenVolume;
	}

	// Token: 0x060019F9 RID: 6649 RVA: 0x00071D84 File Offset: 0x0006FF84
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x060019FA RID: 6650 RVA: 0x00071D94 File Offset: 0x0006FF94
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x040012EA RID: 4842
	[Range(0f, 1f)]
	public float from = 1f;

	// Token: 0x040012EB RID: 4843
	[Range(0f, 1f)]
	public float to = 1f;

	// Token: 0x040012EC RID: 4844
	private AudioSource mSource;
}
