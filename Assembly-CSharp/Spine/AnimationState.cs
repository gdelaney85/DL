using System;
using System.Text;

namespace Spine
{
	// Token: 0x020003E1 RID: 993
	public class AnimationState
	{
		// Token: 0x06002025 RID: 8229 RVA: 0x00098AB8 File Offset: 0x00096CB8
		public AnimationState(AnimationStateData data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data cannot be null.");
			}
			this.data = data;
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06002026 RID: 8230 RVA: 0x00098B04 File Offset: 0x00096D04
		// (remove) Token: 0x06002027 RID: 8231 RVA: 0x00098B20 File Offset: 0x00096D20
		public event AnimationState.StartEndDelegate Start;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06002028 RID: 8232 RVA: 0x00098B3C File Offset: 0x00096D3C
		// (remove) Token: 0x06002029 RID: 8233 RVA: 0x00098B58 File Offset: 0x00096D58
		public event AnimationState.StartEndDelegate End;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600202A RID: 8234 RVA: 0x00098B74 File Offset: 0x00096D74
		// (remove) Token: 0x0600202B RID: 8235 RVA: 0x00098B90 File Offset: 0x00096D90
		public event AnimationState.EventDelegate Event;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600202C RID: 8236 RVA: 0x00098BAC File Offset: 0x00096DAC
		// (remove) Token: 0x0600202D RID: 8237 RVA: 0x00098BC8 File Offset: 0x00096DC8
		public event AnimationState.CompleteDelegate Complete;

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x0600202E RID: 8238 RVA: 0x00098BE4 File Offset: 0x00096DE4
		public AnimationStateData Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x0600202F RID: 8239 RVA: 0x00098BEC File Offset: 0x00096DEC
		// (set) Token: 0x06002030 RID: 8240 RVA: 0x00098BF4 File Offset: 0x00096DF4
		public float TimeScale
		{
			get
			{
				return this.timeScale;
			}
			set
			{
				this.timeScale = value;
			}
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x00098C00 File Offset: 0x00096E00
		public void Update(float delta)
		{
			delta *= this.timeScale;
			for (int i = 0; i < this.tracks.Count; i++)
			{
				TrackEntry trackEntry = this.tracks.Items[i];
				if (trackEntry != null)
				{
					float num = delta * trackEntry.timeScale;
					float num2 = trackEntry.time + num;
					float endTime = trackEntry.endTime;
					trackEntry.time = num2;
					if (trackEntry.previous != null)
					{
						trackEntry.previous.time += num;
						trackEntry.mixTime += num;
					}
					if ((!trackEntry.loop) ? (trackEntry.lastTime < endTime && num2 >= endTime) : (trackEntry.lastTime % endTime > num2 % endTime))
					{
						int loopCount = (int)(num2 / endTime);
						trackEntry.OnComplete(this, i, loopCount);
						if (this.Complete != null)
						{
							this.Complete(this, i, loopCount);
						}
					}
					TrackEntry next = trackEntry.next;
					if (next != null)
					{
						next.time = trackEntry.lastTime - next.delay;
						if (next.time >= 0f)
						{
							this.SetCurrent(i, next);
						}
					}
					else if (!trackEntry.loop && trackEntry.lastTime >= trackEntry.endTime)
					{
						this.ClearTrack(i);
					}
				}
			}
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x00098D68 File Offset: 0x00096F68
		public void Apply(Skeleton skeleton)
		{
			ExposedList<Event> exposedList = this.events;
			for (int i = 0; i < this.tracks.Count; i++)
			{
				TrackEntry trackEntry = this.tracks.Items[i];
				if (trackEntry != null)
				{
					exposedList.Clear(true);
					float num = trackEntry.time;
					bool loop = trackEntry.loop;
					if (!loop && num > trackEntry.endTime)
					{
						num = trackEntry.endTime;
					}
					TrackEntry previous = trackEntry.previous;
					if (previous == null)
					{
						if (trackEntry.mix == 1f)
						{
							trackEntry.animation.Apply(skeleton, trackEntry.lastTime, num, loop, exposedList);
						}
						else
						{
							trackEntry.animation.Mix(skeleton, trackEntry.lastTime, num, loop, exposedList, trackEntry.mix);
						}
					}
					else
					{
						float num2 = previous.time;
						if (!previous.loop && num2 > previous.endTime)
						{
							num2 = previous.endTime;
						}
						previous.animation.Apply(skeleton, previous.lastTime, num2, previous.loop, null);
						previous.lastTime = num2;
						float num3 = trackEntry.mixTime / trackEntry.mixDuration * trackEntry.mix;
						if (num3 >= 1f)
						{
							num3 = 1f;
							trackEntry.previous = null;
						}
						trackEntry.animation.Mix(skeleton, trackEntry.lastTime, num, loop, exposedList, num3);
					}
					int j = 0;
					int count = exposedList.Count;
					while (j < count)
					{
						Event e = exposedList.Items[j];
						trackEntry.OnEvent(this, i, e);
						if (this.Event != null)
						{
							this.Event(this, i, e);
						}
						j++;
					}
					trackEntry.lastTime = trackEntry.time;
				}
			}
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x00098F34 File Offset: 0x00097134
		public void ClearTracks()
		{
			int i = 0;
			int count = this.tracks.Count;
			while (i < count)
			{
				this.ClearTrack(i);
				i++;
			}
			this.tracks.Clear(true);
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x00098F74 File Offset: 0x00097174
		public void ClearTrack(int trackIndex)
		{
			if (trackIndex >= this.tracks.Count)
			{
				return;
			}
			TrackEntry trackEntry = this.tracks.Items[trackIndex];
			if (trackEntry == null)
			{
				return;
			}
			trackEntry.OnEnd(this, trackIndex);
			if (this.End != null)
			{
				this.End(this, trackIndex);
			}
			this.tracks.Items[trackIndex] = null;
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x00098FD8 File Offset: 0x000971D8
		private TrackEntry ExpandToIndex(int index)
		{
			if (index < this.tracks.Count)
			{
				return this.tracks.Items[index];
			}
			while (index >= this.tracks.Count)
			{
				this.tracks.Add(null);
			}
			return null;
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x00099028 File Offset: 0x00097228
		private void SetCurrent(int index, TrackEntry entry)
		{
			TrackEntry trackEntry = this.ExpandToIndex(index);
			if (trackEntry != null)
			{
				TrackEntry previous = trackEntry.previous;
				trackEntry.previous = null;
				trackEntry.OnEnd(this, index);
				if (this.End != null)
				{
					this.End(this, index);
				}
				entry.mixDuration = this.data.GetMix(trackEntry.animation, entry.animation);
				if (entry.mixDuration > 0f)
				{
					entry.mixTime = 0f;
					if (previous != null && trackEntry.mixTime / trackEntry.mixDuration < 0.5f)
					{
						entry.previous = previous;
					}
					else
					{
						entry.previous = trackEntry;
					}
				}
			}
			this.tracks.Items[index] = entry;
			entry.OnStart(this, index);
			if (this.Start != null)
			{
				this.Start(this, index);
			}
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x00099108 File Offset: 0x00097308
		public TrackEntry SetAnimation(int trackIndex, string animationName, bool loop)
		{
			Animation animation = this.data.skeletonData.FindAnimation(animationName);
			if (animation == null)
			{
				throw new ArgumentException("Animation not found: " + animationName);
			}
			return this.SetAnimation(trackIndex, animation, loop);
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x00099148 File Offset: 0x00097348
		public TrackEntry SetAnimation(int trackIndex, Animation animation, bool loop)
		{
			if (animation == null)
			{
				throw new ArgumentException("animation cannot be null.");
			}
			TrackEntry trackEntry = new TrackEntry();
			trackEntry.animation = animation;
			trackEntry.loop = loop;
			trackEntry.time = 0f;
			trackEntry.endTime = animation.Duration;
			this.SetCurrent(trackIndex, trackEntry);
			return trackEntry;
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x0009919C File Offset: 0x0009739C
		public TrackEntry AddAnimation(int trackIndex, string animationName, bool loop, float delay)
		{
			Animation animation = this.data.skeletonData.FindAnimation(animationName);
			if (animation == null)
			{
				throw new ArgumentException("Animation not found: " + animationName);
			}
			return this.AddAnimation(trackIndex, animation, loop, delay);
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000991E0 File Offset: 0x000973E0
		public TrackEntry AddAnimation(int trackIndex, Animation animation, bool loop, float delay)
		{
			if (animation == null)
			{
				throw new ArgumentException("animation cannot be null.");
			}
			TrackEntry trackEntry = new TrackEntry();
			trackEntry.animation = animation;
			trackEntry.loop = loop;
			trackEntry.time = 0f;
			trackEntry.endTime = animation.Duration;
			TrackEntry trackEntry2 = this.ExpandToIndex(trackIndex);
			if (trackEntry2 != null)
			{
				while (trackEntry2.next != null)
				{
					trackEntry2 = trackEntry2.next;
				}
				trackEntry2.next = trackEntry;
			}
			else
			{
				this.tracks.Items[trackIndex] = trackEntry;
			}
			if (delay <= 0f)
			{
				if (trackEntry2 != null)
				{
					delay += trackEntry2.endTime - this.data.GetMix(trackEntry2.animation, animation);
				}
				else
				{
					delay = 0f;
				}
			}
			trackEntry.delay = delay;
			return trackEntry;
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x000992B0 File Offset: 0x000974B0
		public TrackEntry GetCurrent(int trackIndex)
		{
			if (trackIndex >= this.tracks.Count)
			{
				return null;
			}
			return this.tracks.Items[trackIndex];
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x000992E0 File Offset: 0x000974E0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			int i = 0;
			int count = this.tracks.Count;
			while (i < count)
			{
				TrackEntry trackEntry = this.tracks.Items[i];
				if (trackEntry != null)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(trackEntry.ToString());
				}
				i++;
			}
			if (stringBuilder.Length == 0)
			{
				return "<none>";
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04001880 RID: 6272
		private AnimationStateData data;

		// Token: 0x04001881 RID: 6273
		private ExposedList<TrackEntry> tracks = new ExposedList<TrackEntry>();

		// Token: 0x04001882 RID: 6274
		private ExposedList<Event> events = new ExposedList<Event>();

		// Token: 0x04001883 RID: 6275
		private float timeScale = 1f;

		// Token: 0x02000E51 RID: 3665
		// (Invoke) Token: 0x06006F02 RID: 28418
		public delegate void StartEndDelegate(AnimationState state, int trackIndex);

		// Token: 0x02000E52 RID: 3666
		// (Invoke) Token: 0x06006F06 RID: 28422
		public delegate void EventDelegate(AnimationState state, int trackIndex, Event e);

		// Token: 0x02000E53 RID: 3667
		// (Invoke) Token: 0x06006F0A RID: 28426
		public delegate void CompleteDelegate(AnimationState state, int trackIndex, int loopCount);
	}
}
