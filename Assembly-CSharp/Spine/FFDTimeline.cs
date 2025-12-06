using System;

namespace Spine
{
	// Token: 0x020003DD RID: 989
	public class FFDTimeline : CurveTimeline
	{
		// Token: 0x06002008 RID: 8200 RVA: 0x000985A0 File Offset: 0x000967A0
		public FFDTimeline(int frameCount) : base(frameCount)
		{
			this.frames = new float[frameCount];
			this.frameVertices = new float[frameCount][];
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06002009 RID: 8201 RVA: 0x000985C4 File Offset: 0x000967C4
		// (set) Token: 0x0600200A RID: 8202 RVA: 0x000985CC File Offset: 0x000967CC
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

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x0600200B RID: 8203 RVA: 0x000985D8 File Offset: 0x000967D8
		// (set) Token: 0x0600200C RID: 8204 RVA: 0x000985E0 File Offset: 0x000967E0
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

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x0600200D RID: 8205 RVA: 0x000985EC File Offset: 0x000967EC
		// (set) Token: 0x0600200E RID: 8206 RVA: 0x000985F4 File Offset: 0x000967F4
		public float[][] Vertices
		{
			get
			{
				return this.frameVertices;
			}
			set
			{
				this.frameVertices = value;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x0600200F RID: 8207 RVA: 0x00098600 File Offset: 0x00096800
		// (set) Token: 0x06002010 RID: 8208 RVA: 0x00098608 File Offset: 0x00096808
		public Attachment Attachment
		{
			get
			{
				return this.attachment;
			}
			set
			{
				this.attachment = value;
			}
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x00098614 File Offset: 0x00096814
		public void SetFrame(int frameIndex, float time, float[] vertices)
		{
			this.frames[frameIndex] = time;
			this.frameVertices[frameIndex] = vertices;
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x00098628 File Offset: 0x00096828
		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha)
		{
			Slot slot = skeleton.slots.Items[this.slotIndex];
			if (slot.attachment != this.attachment)
			{
				return;
			}
			float[] array = this.frames;
			if (time < array[0])
			{
				return;
			}
			float[][] array2 = this.frameVertices;
			int num = array2[0].Length;
			float[] array3 = slot.attachmentVertices;
			if (array3.Length < num)
			{
				array3 = new float[num];
				slot.attachmentVertices = array3;
			}
			if (array3.Length != num)
			{
				alpha = 1f;
			}
			slot.attachmentVerticesCount = num;
			if (time >= array[array.Length - 1])
			{
				float[] array4 = array2[array.Length - 1];
				if (alpha < 1f)
				{
					for (int i = 0; i < num; i++)
					{
						float num2 = array3[i];
						array3[i] = num2 + (array4[i] - num2) * alpha;
					}
				}
				else
				{
					Array.Copy(array4, 0, array3, 0, num);
				}
				return;
			}
			int num3 = Animation.binarySearch(array, time);
			float num4 = array[num3];
			float num5 = 1f - (time - num4) / (array[num3 - 1] - num4);
			num5 = base.GetCurvePercent(num3 - 1, (num5 >= 0f) ? ((num5 <= 1f) ? num5 : 1f) : 0f);
			float[] array5 = array2[num3 - 1];
			float[] array6 = array2[num3];
			if (alpha < 1f)
			{
				for (int j = 0; j < num; j++)
				{
					float num6 = array5[j];
					float num7 = array3[j];
					array3[j] = num7 + (num6 + (array6[j] - num6) * num5 - num7) * alpha;
				}
			}
			else
			{
				for (int k = 0; k < num; k++)
				{
					float num8 = array5[k];
					array3[k] = num8 + (array6[k] - num8) * num5;
				}
			}
		}

		// Token: 0x04001874 RID: 6260
		internal int slotIndex;

		// Token: 0x04001875 RID: 6261
		internal float[] frames;

		// Token: 0x04001876 RID: 6262
		private float[][] frameVertices;

		// Token: 0x04001877 RID: 6263
		internal Attachment attachment;
	}
}
