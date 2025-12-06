using System;

namespace Spine
{
	// Token: 0x020003D9 RID: 985
	public class ColorTimeline : CurveTimeline
	{
		// Token: 0x06001FE7 RID: 8167 RVA: 0x00097FD8 File Offset: 0x000961D8
		public ColorTimeline(int frameCount) : base(frameCount)
		{
			this.frames = new float[frameCount * 5];
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06001FE8 RID: 8168 RVA: 0x00097FF0 File Offset: 0x000961F0
		// (set) Token: 0x06001FE9 RID: 8169 RVA: 0x00097FF8 File Offset: 0x000961F8
		public int SlotIndex
		{
			get
			{
				return this.slotIndex;
			}
			set
			{
				this.slotIndex = value;
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001FEA RID: 8170 RVA: 0x00098004 File Offset: 0x00096204
		// (set) Token: 0x06001FEB RID: 8171 RVA: 0x0009800C File Offset: 0x0009620C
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

		// Token: 0x06001FEC RID: 8172 RVA: 0x00098018 File Offset: 0x00096218
		public void SetFrame(int frameIndex, float time, float r, float g, float b, float a)
		{
			frameIndex *= 5;
			this.frames[frameIndex] = time;
			this.frames[frameIndex + 1] = r;
			this.frames[frameIndex + 2] = g;
			this.frames[frameIndex + 3] = b;
			this.frames[frameIndex + 4] = a;
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x00098058 File Offset: 0x00096258
		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha)
		{
			float[] array = this.frames;
			if (time < array[0])
			{
				return;
			}
			float num2;
			float num3;
			float num4;
			float num5;
			if (time >= array[array.Length - 5])
			{
				int num = array.Length - 1;
				num2 = array[num - 3];
				num3 = array[num - 2];
				num4 = array[num - 1];
				num5 = array[num];
			}
			else
			{
				int num6 = Animation.binarySearch(array, time, 5);
				float num7 = array[num6 - 4];
				float num8 = array[num6 - 3];
				float num9 = array[num6 - 2];
				float num10 = array[num6 - 1];
				float num11 = array[num6];
				float num12 = 1f - (time - num11) / (array[num6 + -5] - num11);
				num12 = base.GetCurvePercent(num6 / 5 - 1, (num12 >= 0f) ? ((num12 <= 1f) ? num12 : 1f) : 0f);
				num2 = num7 + (array[num6 + 1] - num7) * num12;
				num3 = num8 + (array[num6 + 2] - num8) * num12;
				num4 = num9 + (array[num6 + 3] - num9) * num12;
				num5 = num10 + (array[num6 + 4] - num10) * num12;
			}
			Slot slot = skeleton.slots.Items[this.slotIndex];
			if (alpha < 1f)
			{
				slot.r += (num2 - slot.r) * alpha;
				slot.g += (num3 - slot.g) * alpha;
				slot.b += (num4 - slot.b) * alpha;
				slot.a += (num5 - slot.a) * alpha;
			}
			else
			{
				slot.r = num2;
				slot.g = num3;
				slot.b = num4;
				slot.a = num5;
			}
		}

		// Token: 0x04001866 RID: 6246
		protected const int PREV_FRAME_TIME = -5;

		// Token: 0x04001867 RID: 6247
		protected const int FRAME_R = 1;

		// Token: 0x04001868 RID: 6248
		protected const int FRAME_G = 2;

		// Token: 0x04001869 RID: 6249
		protected const int FRAME_B = 3;

		// Token: 0x0400186A RID: 6250
		protected const int FRAME_A = 4;

		// Token: 0x0400186B RID: 6251
		internal int slotIndex;

		// Token: 0x0400186C RID: 6252
		internal float[] frames;
	}
}
