using System;

namespace Spine
{
	// Token: 0x020003DB RID: 987
	public class EventTimeline : Timeline
	{
		// Token: 0x06001FF8 RID: 8184 RVA: 0x00098344 File Offset: 0x00096544
		public EventTimeline(int frameCount)
		{
			this.frames = new float[frameCount];
			this.events = new Event[frameCount];
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001FF9 RID: 8185 RVA: 0x00098364 File Offset: 0x00096564
		// (set) Token: 0x06001FFA RID: 8186 RVA: 0x0009836C File Offset: 0x0009656C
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

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001FFB RID: 8187 RVA: 0x00098378 File Offset: 0x00096578
		// (set) Token: 0x06001FFC RID: 8188 RVA: 0x00098380 File Offset: 0x00096580
		public Event[] Events
		{
			get
			{
				return this.events;
			}
			set
			{
				this.events = value;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06001FFD RID: 8189 RVA: 0x0009838C File Offset: 0x0009658C
		public int FrameCount
		{
			get
			{
				return this.frames.Length;
			}
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x00098398 File Offset: 0x00096598
		public void SetFrame(int frameIndex, float time, Event e)
		{
			this.frames[frameIndex] = time;
			this.events[frameIndex] = e;
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x000983AC File Offset: 0x000965AC
		public void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha)
		{
			if (firedEvents == null)
			{
				return;
			}
			float[] array = this.frames;
			int num = array.Length;
			if (lastTime > time)
			{
				this.Apply(skeleton, lastTime, 2.1474836E+09f, firedEvents, alpha);
				lastTime = -1f;
			}
			else if (lastTime >= array[num - 1])
			{
				return;
			}
			if (time < array[0])
			{
				return;
			}
			int i;
			if (lastTime < array[0])
			{
				i = 0;
			}
			else
			{
				i = Animation.binarySearch(array, lastTime);
				float num2 = array[i];
				while (i > 0)
				{
					if (array[i - 1] != num2)
					{
						break;
					}
					i--;
				}
			}
			while (i < num && time >= array[i])
			{
				firedEvents.Add(this.events[i]);
				i++;
			}
		}

		// Token: 0x04001870 RID: 6256
		internal float[] frames;

		// Token: 0x04001871 RID: 6257
		private Event[] events;
	}
}
