using System;

namespace Spine
{
	// Token: 0x020003DA RID: 986
	public class AttachmentTimeline : Timeline
	{
		// Token: 0x06001FEE RID: 8174 RVA: 0x00098220 File Offset: 0x00096420
		public AttachmentTimeline(int frameCount)
		{
			this.frames = new float[frameCount];
			this.attachmentNames = new string[frameCount];
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001FEF RID: 8175 RVA: 0x00098240 File Offset: 0x00096440
		// (set) Token: 0x06001FF0 RID: 8176 RVA: 0x00098248 File Offset: 0x00096448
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

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001FF1 RID: 8177 RVA: 0x00098254 File Offset: 0x00096454
		// (set) Token: 0x06001FF2 RID: 8178 RVA: 0x0009825C File Offset: 0x0009645C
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

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001FF3 RID: 8179 RVA: 0x00098268 File Offset: 0x00096468
		// (set) Token: 0x06001FF4 RID: 8180 RVA: 0x00098270 File Offset: 0x00096470
		public string[] AttachmentNames
		{
			get
			{
				return this.attachmentNames;
			}
			set
			{
				this.attachmentNames = value;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001FF5 RID: 8181 RVA: 0x0009827C File Offset: 0x0009647C
		public int FrameCount
		{
			get
			{
				return this.frames.Length;
			}
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x00098288 File Offset: 0x00096488
		public void SetFrame(int frameIndex, float time, string attachmentName)
		{
			this.frames[frameIndex] = time;
			this.attachmentNames[frameIndex] = attachmentName;
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x0009829C File Offset: 0x0009649C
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
			int num = ((time < array[array.Length - 1]) ? Animation.binarySearch(array, time) : array.Length) - 1;
			if (array[num] < lastTime)
			{
				return;
			}
			string text = this.attachmentNames[num];
			skeleton.slots.Items[this.slotIndex].Attachment = ((text != null) ? skeleton.GetAttachment(this.slotIndex, text) : null);
		}

		// Token: 0x0400186D RID: 6253
		internal int slotIndex;

		// Token: 0x0400186E RID: 6254
		internal float[] frames;

		// Token: 0x0400186F RID: 6255
		private string[] attachmentNames;
	}
}
