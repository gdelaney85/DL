using System;

namespace Spine
{
	// Token: 0x020003E2 RID: 994
	public class TrackEntry
	{
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600203E RID: 8254 RVA: 0x00099394 File Offset: 0x00097594
		// (remove) Token: 0x0600203F RID: 8255 RVA: 0x000993B0 File Offset: 0x000975B0
		public event AnimationState.StartEndDelegate Start;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06002040 RID: 8256 RVA: 0x000993CC File Offset: 0x000975CC
		// (remove) Token: 0x06002041 RID: 8257 RVA: 0x000993E8 File Offset: 0x000975E8
		public event AnimationState.StartEndDelegate End;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06002042 RID: 8258 RVA: 0x00099404 File Offset: 0x00097604
		// (remove) Token: 0x06002043 RID: 8259 RVA: 0x00099420 File Offset: 0x00097620
		public event AnimationState.EventDelegate Event;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06002044 RID: 8260 RVA: 0x0009943C File Offset: 0x0009763C
		// (remove) Token: 0x06002045 RID: 8261 RVA: 0x00099458 File Offset: 0x00097658
		public event AnimationState.CompleteDelegate Complete;

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06002046 RID: 8262 RVA: 0x00099474 File Offset: 0x00097674
		public Animation Animation
		{
			get
			{
				return this.animation;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06002047 RID: 8263 RVA: 0x0009947C File Offset: 0x0009767C
		// (set) Token: 0x06002048 RID: 8264 RVA: 0x00099484 File Offset: 0x00097684
		public float Delay
		{
			get
			{
				return this.delay;
			}
			set
			{
				this.delay = value;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06002049 RID: 8265 RVA: 0x00099490 File Offset: 0x00097690
		// (set) Token: 0x0600204A RID: 8266 RVA: 0x00099498 File Offset: 0x00097698
		public float Time
		{
			get
			{
				return this.time;
			}
			set
			{
				this.time = value;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x0600204B RID: 8267 RVA: 0x000994A4 File Offset: 0x000976A4
		// (set) Token: 0x0600204C RID: 8268 RVA: 0x000994AC File Offset: 0x000976AC
		public float LastTime
		{
			get
			{
				return this.lastTime;
			}
			set
			{
				this.lastTime = value;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x0600204D RID: 8269 RVA: 0x000994B8 File Offset: 0x000976B8
		// (set) Token: 0x0600204E RID: 8270 RVA: 0x000994C0 File Offset: 0x000976C0
		public float EndTime
		{
			get
			{
				return this.endTime;
			}
			set
			{
				this.endTime = value;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x0600204F RID: 8271 RVA: 0x000994CC File Offset: 0x000976CC
		// (set) Token: 0x06002050 RID: 8272 RVA: 0x000994D4 File Offset: 0x000976D4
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

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x000994E0 File Offset: 0x000976E0
		// (set) Token: 0x06002052 RID: 8274 RVA: 0x000994E8 File Offset: 0x000976E8
		public float Mix
		{
			get
			{
				return this.mix;
			}
			set
			{
				this.mix = value;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06002053 RID: 8275 RVA: 0x000994F4 File Offset: 0x000976F4
		// (set) Token: 0x06002054 RID: 8276 RVA: 0x000994FC File Offset: 0x000976FC
		public bool Loop
		{
			get
			{
				return this.loop;
			}
			set
			{
				this.loop = value;
			}
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x00099508 File Offset: 0x00097708
		internal void OnStart(AnimationState state, int index)
		{
			if (this.Start != null)
			{
				this.Start(state, index);
			}
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x00099524 File Offset: 0x00097724
		internal void OnEnd(AnimationState state, int index)
		{
			if (this.End != null)
			{
				this.End(state, index);
			}
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x00099540 File Offset: 0x00097740
		internal void OnEvent(AnimationState state, int index, Event e)
		{
			if (this.Event != null)
			{
				this.Event(state, index, e);
			}
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x0009955C File Offset: 0x0009775C
		internal void OnComplete(AnimationState state, int index, int loopCount)
		{
			if (this.Complete != null)
			{
				this.Complete(state, index, loopCount);
			}
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x00099578 File Offset: 0x00097778
		public override string ToString()
		{
			return (this.animation != null) ? this.animation.name : "<none>";
		}

		// Token: 0x04001888 RID: 6280
		internal TrackEntry next;

		// Token: 0x04001889 RID: 6281
		internal TrackEntry previous;

		// Token: 0x0400188A RID: 6282
		internal Animation animation;

		// Token: 0x0400188B RID: 6283
		internal bool loop;

		// Token: 0x0400188C RID: 6284
		internal float delay;

		// Token: 0x0400188D RID: 6285
		internal float time;

		// Token: 0x0400188E RID: 6286
		internal float lastTime = -1f;

		// Token: 0x0400188F RID: 6287
		internal float endTime;

		// Token: 0x04001890 RID: 6288
		internal float timeScale = 1f;

		// Token: 0x04001891 RID: 6289
		internal float mixTime;

		// Token: 0x04001892 RID: 6290
		internal float mixDuration;

		// Token: 0x04001893 RID: 6291
		internal float mix = 1f;
	}
}
