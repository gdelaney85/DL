using System;

namespace Spine
{
	// Token: 0x020003DF RID: 991
	public class FlipXTimeline : Timeline
	{
		// Token: 0x0600201A RID: 8218 RVA: 0x0009897C File Offset: 0x00096B7C
		public FlipXTimeline(int frameCount)
		{
			this.frames = new float[frameCount << 1];
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x0600201B RID: 8219 RVA: 0x00098994 File Offset: 0x00096B94
		// (set) Token: 0x0600201C RID: 8220 RVA: 0x0009899C File Offset: 0x00096B9C
		public int BoneIndex
		{
			get
			{
				return this.boneIndex;
			}
			set
			{
				this.boneIndex = value;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x0600201D RID: 8221 RVA: 0x000989A8 File Offset: 0x00096BA8
		// (set) Token: 0x0600201E RID: 8222 RVA: 0x000989B0 File Offset: 0x00096BB0
		public float[] Frames
		{
			get
			{
				return this.frames;
			}
			set
			{
				this.frames = value;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x0600201F RID: 8223 RVA: 0x000989BC File Offset: 0x00096BBC
		public int FrameCount
		{
			get
			{
				return this.frames.Length >> 1;
			}
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x000989C8 File Offset: 0x00096BC8
		public void SetFrame(int frameIndex, float time, bool flip)
		{
			frameIndex *= 2;
			this.frames[frameIndex] = time;
			this.frames[frameIndex + 1] = (float)((!flip) ? 0 : 1);
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x000989FC File Offset: 0x00096BFC
		public void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha)
		{
			float[] array = this.frames;
			if (time < array[0])
			{
				if (lastTime > time)
				{
					this.Apply(skeleton, lastTime, 2.1474836E+09f, null, 0f);
				}
				return;
			}
			if (lastTime > time)
			{
				lastTime = -1f;
			}
			int num = ((time < array[array.Length - 2]) ? Animation.binarySearch(array, time, 2) : array.Length) - 2;
			if (array[num] < lastTime)
			{
				return;
			}
			this.SetFlip(skeleton.bones.Items[this.boneIndex], array[num + 1] != 0f);
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x00098A94 File Offset: 0x00096C94
		protected virtual void SetFlip(Bone bone, bool flip)
		{
			bone.flipX = flip;
		}

		// Token: 0x0400187E RID: 6270
		internal int boneIndex;

		// Token: 0x0400187F RID: 6271
		internal float[] frames;
	}
}
