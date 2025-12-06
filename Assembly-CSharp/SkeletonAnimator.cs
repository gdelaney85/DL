using System;
using System.Collections.Generic;
using Spine;
using UnityEngine;

// Token: 0x02000419 RID: 1049
[RequireComponent(typeof(Animator))]
public class SkeletonAnimator : SkeletonRenderer, ISkeletonAnimation
{
	// Token: 0x14000018 RID: 24
	// (add) Token: 0x06002313 RID: 8979 RVA: 0x000A62B0 File Offset: 0x000A44B0
	// (remove) Token: 0x06002314 RID: 8980 RVA: 0x000A62CC File Offset: 0x000A44CC
	public event UpdateBonesDelegate UpdateLocal
	{
		add
		{
			this._UpdateLocal = (UpdateBonesDelegate)Delegate.Combine(this._UpdateLocal, value);
		}
		remove
		{
			this._UpdateLocal = (UpdateBonesDelegate)Delegate.Remove(this._UpdateLocal, value);
		}
	}

	// Token: 0x14000019 RID: 25
	// (add) Token: 0x06002315 RID: 8981 RVA: 0x000A62E8 File Offset: 0x000A44E8
	// (remove) Token: 0x06002316 RID: 8982 RVA: 0x000A6304 File Offset: 0x000A4504
	public event UpdateBonesDelegate UpdateWorld
	{
		add
		{
			this._UpdateWorld = (UpdateBonesDelegate)Delegate.Combine(this._UpdateWorld, value);
		}
		remove
		{
			this._UpdateWorld = (UpdateBonesDelegate)Delegate.Remove(this._UpdateWorld, value);
		}
	}

	// Token: 0x1400001A RID: 26
	// (add) Token: 0x06002317 RID: 8983 RVA: 0x000A6320 File Offset: 0x000A4520
	// (remove) Token: 0x06002318 RID: 8984 RVA: 0x000A633C File Offset: 0x000A453C
	public event UpdateBonesDelegate UpdateComplete
	{
		add
		{
			this._UpdateComplete = (UpdateBonesDelegate)Delegate.Combine(this._UpdateComplete, value);
		}
		remove
		{
			this._UpdateComplete = (UpdateBonesDelegate)Delegate.Remove(this._UpdateComplete, value);
		}
	}

	// Token: 0x1400001B RID: 27
	// (add) Token: 0x06002319 RID: 8985 RVA: 0x000A6358 File Offset: 0x000A4558
	// (remove) Token: 0x0600231A RID: 8986 RVA: 0x000A6374 File Offset: 0x000A4574
	protected event UpdateBonesDelegate _UpdateLocal;

	// Token: 0x1400001C RID: 28
	// (add) Token: 0x0600231B RID: 8987 RVA: 0x000A6390 File Offset: 0x000A4590
	// (remove) Token: 0x0600231C RID: 8988 RVA: 0x000A63AC File Offset: 0x000A45AC
	protected event UpdateBonesDelegate _UpdateWorld;

	// Token: 0x1400001D RID: 29
	// (add) Token: 0x0600231D RID: 8989 RVA: 0x000A63C8 File Offset: 0x000A45C8
	// (remove) Token: 0x0600231E RID: 8990 RVA: 0x000A63E4 File Offset: 0x000A45E4
	protected event UpdateBonesDelegate _UpdateComplete;

	// Token: 0x17000589 RID: 1417
	// (get) Token: 0x0600231F RID: 8991 RVA: 0x000A6400 File Offset: 0x000A4600
	public Skeleton Skeleton
	{
		get
		{
			return this.skeleton;
		}
	}

	// Token: 0x06002320 RID: 8992 RVA: 0x000A6408 File Offset: 0x000A4608
	public override void Reset()
	{
		base.Reset();
		if (!this.valid)
		{
			return;
		}
		this.animationTable.Clear();
		this.clipNameHashCodeTable.Clear();
		SkeletonData skeletonData = this.skeletonDataAsset.GetSkeletonData(true);
		foreach (Spine.Animation animation in skeletonData.Animations)
		{
			this.animationTable.Add(animation.Name.GetHashCode(), animation);
		}
		this.animator = base.GetComponent<Animator>();
		this.lastTime = Time.time;
	}

	// Token: 0x06002321 RID: 8993 RVA: 0x000A64CC File Offset: 0x000A46CC
	private void Update()
	{
		if (!this.valid)
		{
			return;
		}
		if (this.layerMixModes.Length != this.animator.layerCount)
		{
			Array.Resize<SkeletonAnimator.MixMode>(ref this.layerMixModes, this.animator.layerCount);
		}
		float num = Time.time - this.lastTime;
		this.skeleton.Update(Time.deltaTime);
		int layerCount = this.animator.layerCount;
		for (int i = 0; i < layerCount; i++)
		{
			float num2 = this.animator.GetLayerWeight(i);
			if (i == 0)
			{
				num2 = 1f;
			}
			AnimatorStateInfo currentAnimatorStateInfo = this.animator.GetCurrentAnimatorStateInfo(i);
			AnimatorStateInfo nextAnimatorStateInfo = this.animator.GetNextAnimatorStateInfo(i);
			AnimatorClipInfo[] currentAnimatorClipInfo = this.animator.GetCurrentAnimatorClipInfo(i);
			AnimatorClipInfo[] nextAnimatorClipInfo = this.animator.GetNextAnimatorClipInfo(i);
			SkeletonAnimator.MixMode mixMode = this.layerMixModes[i];
			if (mixMode == SkeletonAnimator.MixMode.AlwaysMix)
			{
				foreach (AnimatorClipInfo animatorClipInfo in currentAnimatorClipInfo)
				{
					float num3 = animatorClipInfo.weight * num2;
					if (num3 != 0f)
					{
						float num4 = currentAnimatorStateInfo.normalizedTime * animatorClipInfo.clip.length;
						this.animationTable[this.GetAnimationClipNameHashCode(animatorClipInfo.clip)].Mix(this.skeleton, Mathf.Max(0f, num4 - num), num4, currentAnimatorStateInfo.loop, null, num3);
					}
				}
				if (nextAnimatorStateInfo.fullPathHash != 0)
				{
					foreach (AnimatorClipInfo animatorClipInfo2 in nextAnimatorClipInfo)
					{
						float num5 = animatorClipInfo2.weight * num2;
						if (num5 != 0f)
						{
							float num6 = nextAnimatorStateInfo.normalizedTime * animatorClipInfo2.clip.length;
							this.animationTable[this.GetAnimationClipNameHashCode(animatorClipInfo2.clip)].Mix(this.skeleton, Mathf.Max(0f, num6 - num), num6, nextAnimatorStateInfo.loop, null, num5);
						}
					}
				}
			}
			else if (mixMode >= SkeletonAnimator.MixMode.MixNext)
			{
				int l;
				for (l = 0; l < currentAnimatorClipInfo.Length; l++)
				{
					AnimatorClipInfo animatorClipInfo3 = currentAnimatorClipInfo[l];
					float num7 = animatorClipInfo3.weight * num2;
					if (num7 != 0f)
					{
						float num8 = currentAnimatorStateInfo.normalizedTime * animatorClipInfo3.clip.length;
						this.animationTable[this.GetAnimationClipNameHashCode(animatorClipInfo3.clip)].Apply(this.skeleton, Mathf.Max(0f, num8 - num), num8, currentAnimatorStateInfo.loop, null);
						break;
					}
				}
				while (l < currentAnimatorClipInfo.Length)
				{
					AnimatorClipInfo animatorClipInfo4 = currentAnimatorClipInfo[l];
					float num9 = animatorClipInfo4.weight * num2;
					if (num9 != 0f)
					{
						float num10 = currentAnimatorStateInfo.normalizedTime * animatorClipInfo4.clip.length;
						this.animationTable[this.GetAnimationClipNameHashCode(animatorClipInfo4.clip)].Mix(this.skeleton, Mathf.Max(0f, num10 - num), num10, currentAnimatorStateInfo.loop, null, num9);
					}
					l++;
				}
				l = 0;
				if (nextAnimatorStateInfo.fullPathHash != 0)
				{
					if (mixMode == SkeletonAnimator.MixMode.SpineStyle)
					{
						while (l < nextAnimatorClipInfo.Length)
						{
							AnimatorClipInfo animatorClipInfo5 = nextAnimatorClipInfo[l];
							float num11 = animatorClipInfo5.weight * num2;
							if (num11 != 0f)
							{
								float num12 = nextAnimatorStateInfo.normalizedTime * animatorClipInfo5.clip.length;
								this.animationTable[this.GetAnimationClipNameHashCode(animatorClipInfo5.clip)].Apply(this.skeleton, Mathf.Max(0f, num12 - num), num12, nextAnimatorStateInfo.loop, null);
								break;
							}
							l++;
						}
					}
					while (l < nextAnimatorClipInfo.Length)
					{
						AnimatorClipInfo animatorClipInfo6 = nextAnimatorClipInfo[l];
						float num13 = animatorClipInfo6.weight * num2;
						if (num13 != 0f)
						{
							float num14 = nextAnimatorStateInfo.normalizedTime * animatorClipInfo6.clip.length;
							this.animationTable[this.GetAnimationClipNameHashCode(animatorClipInfo6.clip)].Mix(this.skeleton, Mathf.Max(0f, num14 - num), num14, nextAnimatorStateInfo.loop, null, num13);
						}
						l++;
					}
				}
			}
		}
		if (this._UpdateLocal != null)
		{
			this._UpdateLocal(this);
		}
		this.skeleton.UpdateWorldTransform();
		if (this._UpdateWorld != null)
		{
			this._UpdateWorld(this);
			this.skeleton.UpdateWorldTransform();
		}
		if (this._UpdateComplete != null)
		{
			this._UpdateComplete(this);
		}
		this.lastTime = Time.time;
	}

	// Token: 0x06002322 RID: 8994 RVA: 0x000A69D4 File Offset: 0x000A4BD4
	private int GetAnimationClipNameHashCode(AnimationClip clip)
	{
		int hashCode;
		if (!this.clipNameHashCodeTable.TryGetValue(clip, out hashCode))
		{
			hashCode = clip.name.GetHashCode();
			this.clipNameHashCodeTable.Add(clip, hashCode);
		}
		return hashCode;
	}

	// Token: 0x04001A36 RID: 6710
	public SkeletonAnimator.MixMode[] layerMixModes = new SkeletonAnimator.MixMode[0];

	// Token: 0x04001A37 RID: 6711
	private Dictionary<int, Spine.Animation> animationTable = new Dictionary<int, Spine.Animation>();

	// Token: 0x04001A38 RID: 6712
	private Dictionary<AnimationClip, int> clipNameHashCodeTable = new Dictionary<AnimationClip, int>();

	// Token: 0x04001A39 RID: 6713
	private Animator animator;

	// Token: 0x04001A3A RID: 6714
	private float lastTime;

	// Token: 0x0200041A RID: 1050
	public enum MixMode
	{
		// Token: 0x04001A3F RID: 6719
		AlwaysMix,
		// Token: 0x04001A40 RID: 6720
		MixNext,
		// Token: 0x04001A41 RID: 6721
		SpineStyle
	}
}
