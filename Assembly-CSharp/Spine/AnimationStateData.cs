using System;
using System.Collections.Generic;

namespace Spine
{
	// Token: 0x020003E3 RID: 995
	public class AnimationStateData
	{
		// Token: 0x0600205A RID: 8282 RVA: 0x000995A8 File Offset: 0x000977A8
		public AnimationStateData(SkeletonData skeletonData)
		{
			this.skeletonData = skeletonData;
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x0600205B RID: 8283 RVA: 0x000995C4 File Offset: 0x000977C4
		public SkeletonData SkeletonData
		{
			get
			{
				return this.skeletonData;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x0600205C RID: 8284 RVA: 0x000995CC File Offset: 0x000977CC
		// (set) Token: 0x0600205D RID: 8285 RVA: 0x000995D4 File Offset: 0x000977D4
		public float DefaultMix
		{
			get
			{
				return this.defaultMix;
			}
			set
			{
				this.defaultMix = value;
			}
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x000995E0 File Offset: 0x000977E0
		public void SetMix(string fromName, string toName, float duration)
		{
			Animation animation = this.skeletonData.FindAnimation(fromName);
			if (animation == null)
			{
				throw new ArgumentException("Animation not found: " + fromName);
			}
			Animation animation2 = this.skeletonData.FindAnimation(toName);
			if (animation2 == null)
			{
				throw new ArgumentException("Animation not found: " + toName);
			}
			this.SetMix(animation, animation2, duration);
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x00099640 File Offset: 0x00097840
		public void SetMix(Animation from, Animation to, float duration)
		{
			if (from == null)
			{
				throw new ArgumentNullException("from cannot be null.");
			}
			if (to == null)
			{
				throw new ArgumentNullException("to cannot be null.");
			}
			KeyValuePair<Animation, Animation> key = new KeyValuePair<Animation, Animation>(from, to);
			this.animationToMixTime.Remove(key);
			this.animationToMixTime.Add(key, duration);
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x00099694 File Offset: 0x00097894
		public float GetMix(Animation from, Animation to)
		{
			KeyValuePair<Animation, Animation> key = new KeyValuePair<Animation, Animation>(from, to);
			float result;
			if (this.animationToMixTime.TryGetValue(key, out result))
			{
				return result;
			}
			return this.defaultMix;
		}

		// Token: 0x04001898 RID: 6296
		internal SkeletonData skeletonData;

		// Token: 0x04001899 RID: 6297
		private Dictionary<KeyValuePair<Animation, Animation>, float> animationToMixTime = new Dictionary<KeyValuePair<Animation, Animation>, float>();

		// Token: 0x0400189A RID: 6298
		internal float defaultMix;
	}
}
