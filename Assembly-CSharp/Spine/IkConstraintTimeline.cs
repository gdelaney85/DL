using System;

namespace Spine
{
	// Token: 0x020003DE RID: 990
	public class IkConstraintTimeline : CurveTimeline
	{
		// Token: 0x06002013 RID: 8211 RVA: 0x00098804 File Offset: 0x00096A04
		public IkConstraintTimeline(int frameCount) : base(frameCount)
		{
			this.frames = new float[frameCount * 3];
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06002014 RID: 8212 RVA: 0x0009881C File Offset: 0x00096A1C
		// (set) Token: 0x06002015 RID: 8213 RVA: 0x00098824 File Offset: 0x00096A24
		public int IkConstraintIndex
		{
			get
			{
				return this.ikConstraintIndex;
			}
			set
			{
				this.ikConstraintIndex = value;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06002016 RID: 8214 RVA: 0x00098830 File Offset: 0x00096A30
		// (set) Token: 0x06002017 RID: 8215 RVA: 0x00098838 File Offset: 0x00096A38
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

		// Token: 0x06002018 RID: 8216 RVA: 0x00098844 File Offset: 0x00096A44
		public void SetFrame(int frameIndex, float time, float mix, int bendDirection)
		{
			frameIndex *= 3;
			this.frames[frameIndex] = time;
			this.frames[frameIndex + 1] = mix;
			this.frames[frameIndex + 2] = (float)bendDirection;
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x00098878 File Offset: 0x00096A78
		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha)
		{
			float[] array = this.frames;
			if (time < array[0])
			{
				return;
			}
			IkConstraint ikConstraint = skeleton.ikConstraints.Items[this.ikConstraintIndex];
			if (time >= array[array.Length - 3])
			{
				ikConstraint.mix += (array[array.Length - 2] - ikConstraint.mix) * alpha;
				ikConstraint.bendDirection = (int)array[array.Length - 1];
				return;
			}
			int num = Animation.binarySearch(array, time, 3);
			float num2 = array[num + -2];
			float num3 = array[num];
			float num4 = 1f - (time - num3) / (array[num + -3] - num3);
			num4 = base.GetCurvePercent(num / 3 - 1, (num4 >= 0f) ? ((num4 <= 1f) ? num4 : 1f) : 0f);
			float num5 = num2 + (array[num + 1] - num2) * num4;
			ikConstraint.mix += (num5 - ikConstraint.mix) * alpha;
			ikConstraint.bendDirection = (int)array[num + -1];
		}

		// Token: 0x04001878 RID: 6264
		private const int PREV_FRAME_TIME = -3;

		// Token: 0x04001879 RID: 6265
		private const int PREV_FRAME_MIX = -2;

		// Token: 0x0400187A RID: 6266
		private const int PREV_FRAME_BEND_DIRECTION = -1;

		// Token: 0x0400187B RID: 6267
		private const int FRAME_MIX = 1;

		// Token: 0x0400187C RID: 6268
		internal int ikConstraintIndex;

		// Token: 0x0400187D RID: 6269
		internal float[] frames;
	}
}
