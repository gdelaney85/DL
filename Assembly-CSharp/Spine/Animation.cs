using System;

namespace Spine
{
	// Token: 0x020003D3 RID: 979
	public class Animation
	{
		// Token: 0x06001FC3 RID: 8131 RVA: 0x000975FC File Offset: 0x000957FC
		public Animation(string name, ExposedList<Timeline> timelines, float duration)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name cannot be null.");
			}
			if (timelines == null)
			{
				throw new ArgumentNullException("timelines cannot be null.");
			}
			this.name = name;
			this.timelines = timelines;
			this.duration = duration;
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x0009763C File Offset: 0x0009583C
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001FC5 RID: 8133 RVA: 0x00097644 File Offset: 0x00095844
		// (set) Token: 0x06001FC6 RID: 8134 RVA: 0x0009764C File Offset: 0x0009584C
		public ExposedList<Timeline> Timelines
		{
			get
			{
				return this.timelines;
			}
			set
			{
				this.timelines = value;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x00097658 File Offset: 0x00095858
		// (set) Token: 0x06001FC8 RID: 8136 RVA: 0x00097660 File Offset: 0x00095860
		public float Duration
		{
			get
			{
				return this.duration;
			}
			set
			{
				this.duration = value;
			}
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x0009766C File Offset: 0x0009586C
		public void Apply(Skeleton skeleton, float lastTime, float time, bool loop, ExposedList<Event> events)
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton cannot be null.");
			}
			if (loop && this.duration != 0f)
			{
				time %= this.duration;
				lastTime %= this.duration;
			}
			ExposedList<Timeline> exposedList = this.timelines;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				exposedList.Items[i].Apply(skeleton, lastTime, time, events, 1f);
				i++;
			}
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x000976EC File Offset: 0x000958EC
		public void Mix(Skeleton skeleton, float lastTime, float time, bool loop, ExposedList<Event> events, float alpha)
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton cannot be null.");
			}
			if (loop && this.duration != 0f)
			{
				time %= this.duration;
				lastTime %= this.duration;
			}
			ExposedList<Timeline> exposedList = this.timelines;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				exposedList.Items[i].Apply(skeleton, lastTime, time, events, alpha);
				i++;
			}
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x0009776C File Offset: 0x0009596C
		internal static int binarySearch(float[] values, float target, int step)
		{
			int num = 0;
			int num2 = values.Length / step - 2;
			if (num2 == 0)
			{
				return step;
			}
			int num3 = (int)((uint)num2 >> 1);
			for (;;)
			{
				if (values[(num3 + 1) * step] <= target)
				{
					num = num3 + 1;
				}
				else
				{
					num2 = num3;
				}
				if (num == num2)
				{
					break;
				}
				num3 = (int)((uint)(num + num2) >> 1);
			}
			return (num + 1) * step;
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x000977C0 File Offset: 0x000959C0
		internal static int binarySearch(float[] values, float target)
		{
			int num = 0;
			int num2 = values.Length - 2;
			if (num2 == 0)
			{
				return 1;
			}
			int num3 = (int)((uint)num2 >> 1);
			for (;;)
			{
				if (values[num3 + 1] <= target)
				{
					num = num3 + 1;
				}
				else
				{
					num2 = num3;
				}
				if (num == num2)
				{
					break;
				}
				num3 = (int)((uint)(num + num2) >> 1);
			}
			return num + 1;
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x0009780C File Offset: 0x00095A0C
		internal static int linearSearch(float[] values, float target, int step)
		{
			int i = 0;
			int num = values.Length - step;
			while (i <= num)
			{
				if (values[i] > target)
				{
					return i;
				}
				i += step;
			}
			return -1;
		}

		// Token: 0x04001854 RID: 6228
		internal ExposedList<Timeline> timelines;

		// Token: 0x04001855 RID: 6229
		internal float duration;

		// Token: 0x04001856 RID: 6230
		internal string name;
	}
}
