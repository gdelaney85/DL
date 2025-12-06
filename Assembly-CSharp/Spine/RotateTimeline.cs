using System;

namespace Spine
{
	// Token: 0x020003D6 RID: 982
	public class RotateTimeline : CurveTimeline
	{
		// Token: 0x06001FD7 RID: 8151 RVA: 0x00097AB0 File Offset: 0x00095CB0
		public RotateTimeline(int frameCount) : base(frameCount)
		{
			this.frames = new float[frameCount << 1];
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x00097AC8 File Offset: 0x00095CC8
		// (set) Token: 0x06001FD9 RID: 8153 RVA: 0x00097AD0 File Offset: 0x00095CD0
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

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001FDA RID: 8154 RVA: 0x00097ADC File Offset: 0x00095CDC
		// (set) Token: 0x06001FDB RID: 8155 RVA: 0x00097AE4 File Offset: 0x00095CE4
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

		// Token: 0x06001FDC RID: 8156 RVA: 0x00097AF0 File Offset: 0x00095CF0
		public void SetFrame(int frameIndex, float time, float angle)
		{
			frameIndex *= 2;
			this.frames[frameIndex] = time;
			this.frames[frameIndex + 1] = angle;
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x00097B0C File Offset: 0x00095D0C
		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha)
		{
			float[] array = this.frames;
			if (time < array[0])
			{
				return;
			}
			Bone bone = skeleton.bones.Items[this.boneIndex];
			float num;
			if (time >= array[array.Length - 2])
			{
				for (num = bone.data.rotation + array[array.Length - 1] - bone.rotation; num > 180f; num -= 360f)
				{
				}
				while (num < -180f)
				{
					num += 360f;
				}
				bone.rotation += num * alpha;
				return;
			}
			int num2 = Animation.binarySearch(array, time, 2);
			float num3 = array[num2 - 1];
			float num4 = array[num2];
			float num5 = 1f - (time - num4) / (array[num2 + -2] - num4);
			num5 = base.GetCurvePercent((num2 >> 1) - 1, (num5 >= 0f) ? ((num5 <= 1f) ? num5 : 1f) : 0f);
			for (num = array[num2 + 1] - num3; num > 180f; num -= 360f)
			{
			}
			while (num < -180f)
			{
				num += 360f;
			}
			for (num = bone.data.rotation + (num3 + num * num5) - bone.rotation; num > 180f; num -= 360f)
			{
			}
			while (num < -180f)
			{
				num += 360f;
			}
			bone.rotation += num * alpha;
		}

		// Token: 0x0400185D RID: 6237
		protected const int PREV_FRAME_TIME = -2;

		// Token: 0x0400185E RID: 6238
		protected const int FRAME_VALUE = 1;

		// Token: 0x0400185F RID: 6239
		internal int boneIndex;

		// Token: 0x04001860 RID: 6240
		internal float[] frames;
	}
}
