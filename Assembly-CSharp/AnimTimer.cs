using System;

// Token: 0x02000011 RID: 17
public struct AnimTimer
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x0600007A RID: 122 RVA: 0x000058B0 File Offset: 0x00003AB0
	public bool Enabled
	{
		get
		{
			return this.enabled;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x0600007B RID: 123 RVA: 0x000058B8 File Offset: 0x00003AB8
	public bool Running
	{
		get
		{
			return this.running;
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x0600007C RID: 124 RVA: 0x000058C0 File Offset: 0x00003AC0
	public bool Completed
	{
		get
		{
			return !this.running;
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x0600007D RID: 125 RVA: 0x000058CC File Offset: 0x00003ACC
	public float Elapsed
	{
		get
		{
			return this.elapsed;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x0600007E RID: 126 RVA: 0x000058D4 File Offset: 0x00003AD4
	public float Duration
	{
		get
		{
			return this.duration;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x0600007F RID: 127 RVA: 0x000058DC File Offset: 0x00003ADC
	public float Nt
	{
		get
		{
			return this.nt;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x06000080 RID: 128 RVA: 0x000058E4 File Offset: 0x00003AE4
	public float NtPrev
	{
		get
		{
			return this.ntPrev;
		}
	}

	// Token: 0x06000081 RID: 129 RVA: 0x000058EC File Offset: 0x00003AEC
	public void Reset(float t = 0f)
	{
		this.enabled = false;
		this.running = false;
		this.elapsed = 0f;
		this.nt = t;
		this.ntPrev = t;
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00005918 File Offset: 0x00003B18
	public void Start(float duration)
	{
		this.enabled = true;
		this.running = true;
		this.nt = 0f;
		this.ntPrev = 0f;
		this.elapsed = 0f;
		this.duration = ((duration <= 0f) ? 0f : duration);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00005970 File Offset: 0x00003B70
	public void Update(float dt)
	{
		if (!this.enabled)
		{
			return;
		}
		this.ntPrev = this.nt;
		if (this.running)
		{
			this.elapsed += dt;
			if (this.elapsed > this.duration)
			{
				this.nt = 1f;
				this.running = false;
			}
			else if (this.duration > 0.0001f)
			{
				this.nt = this.elapsed / this.duration;
			}
			else
			{
				this.nt = 0f;
			}
		}
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00005A0C File Offset: 0x00003C0C
	public void Disable()
	{
		this.enabled = false;
		this.running = false;
	}

	// Token: 0x0400010D RID: 269
	private bool enabled;

	// Token: 0x0400010E RID: 270
	private bool running;

	// Token: 0x0400010F RID: 271
	private float elapsed;

	// Token: 0x04000110 RID: 272
	private float duration;

	// Token: 0x04000111 RID: 273
	private float nt;

	// Token: 0x04000112 RID: 274
	private float ntPrev;
}
