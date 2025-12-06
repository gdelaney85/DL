using System;

namespace Spine
{
	// Token: 0x020003DC RID: 988
	public class DrawOrderTimeline : Timeline
	{
		// Token: 0x06002000 RID: 8192 RVA: 0x0009846C File Offset: 0x0009666C
		public DrawOrderTimeline(int frameCount)
		{
			this.frames = new float[frameCount];
			this.drawOrders = new int[frameCount][];
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06002001 RID: 8193 RVA: 0x0009848C File Offset: 0x0009668C
		// (set) Token: 0x06002002 RID: 8194 RVA: 0x00098494 File Offset: 0x00096694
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

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06002003 RID: 8195 RVA: 0x000984A0 File Offset: 0x000966A0
		// (set) Token: 0x06002004 RID: 8196 RVA: 0x000984A8 File Offset: 0x000966A8
		public int[][] DrawOrders
		{
			get
			{
				return this.drawOrders;
			}
			set
			{
				this.drawOrders = value;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06002005 RID: 8197 RVA: 0x000984B4 File Offset: 0x000966B4
		public int FrameCount
		{
			get
			{
				return this.frames.Length;
			}
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x000984C0 File Offset: 0x000966C0
		public void SetFrame(int frameIndex, float time, int[] drawOrder)
		{
			this.frames[frameIndex] = time;
			this.drawOrders[frameIndex] = drawOrder;
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x000984D4 File Offset: 0x000966D4
		public void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha)
		{
			float[] array = this.frames;
			if (time < array[0])
			{
				return;
			}
			int num;
			if (time >= array[array.Length - 1])
			{
				num = array.Length - 1;
			}
			else
			{
				num = Animation.binarySearch(array, time) - 1;
			}
			ExposedList<Slot> drawOrder = skeleton.drawOrder;
			ExposedList<Slot> slots = skeleton.slots;
			int[] array2 = this.drawOrders[num];
			if (array2 == null)
			{
				drawOrder.Clear(true);
				int i = 0;
				int count = slots.Count;
				while (i < count)
				{
					drawOrder.Add(slots.Items[i]);
					i++;
				}
			}
			else
			{
				int j = 0;
				int num2 = array2.Length;
				while (j < num2)
				{
					drawOrder.Items[j] = slots.Items[array2[j]];
					j++;
				}
			}
		}

		// Token: 0x04001872 RID: 6258
		internal float[] frames;

		// Token: 0x04001873 RID: 6259
		private int[][] drawOrders;
	}
}
