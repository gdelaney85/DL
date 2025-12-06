using System;
using UnityEngine;

// Token: 0x02000055 RID: 85
public class NcTimerTool
{
	// Token: 0x060003EE RID: 1006 RVA: 0x000183BC File Offset: 0x000165BC
	public static float GetEngineTime()
	{
		if (Time.time == 0f)
		{
			return 1E-06f;
		}
		return Time.time;
	}

	// Token: 0x060003EF RID: 1007 RVA: 0x000183D8 File Offset: 0x000165D8
	public static float GetEngineDeltaTime()
	{
		return Time.deltaTime;
	}

	// Token: 0x060003F0 RID: 1008 RVA: 0x000183E0 File Offset: 0x000165E0
	private void InitSmoothTime()
	{
		if (this.m_fSmoothTimes == null)
		{
			this.m_fSmoothTimes = new float[this.m_nSmoothCount];
			for (int i = 0; i < this.m_nSmoothCount; i++)
			{
				this.m_fSmoothTimes[i] = Time.deltaTime;
			}
			this.m_fLastSmoothDeltaTime = Time.deltaTime;
		}
	}

	// Token: 0x060003F1 RID: 1009 RVA: 0x00018438 File Offset: 0x00016638
	private float UpdateSmoothTime(float fDeltaTime)
	{
		this.m_fSmoothTimes[this.m_nSmoothIndex++] = Mathf.Min(fDeltaTime, this.m_fLastSmoothDeltaTime * this.m_fSmoothRate);
		if (this.m_nSmoothCount <= this.m_nSmoothIndex)
		{
			this.m_nSmoothIndex = 0;
		}
		this.m_fLastSmoothDeltaTime = 0f;
		for (int i = 0; i < this.m_nSmoothCount; i++)
		{
			this.m_fLastSmoothDeltaTime += this.m_fSmoothTimes[i];
		}
		this.m_fLastSmoothDeltaTime /= (float)this.m_nSmoothCount;
		return this.m_fLastSmoothDeltaTime;
	}

	// Token: 0x060003F2 RID: 1010 RVA: 0x000184DC File Offset: 0x000166DC
	public bool IsUpdateTimer()
	{
		return this.m_fLastEngineTime != NcTimerTool.GetEngineTime();
	}

	// Token: 0x060003F3 RID: 1011 RVA: 0x000184F0 File Offset: 0x000166F0
	private float UpdateTimer()
	{
		if (this.m_bEnable)
		{
			if (this.m_fLastEngineTime != NcTimerTool.GetEngineTime())
			{
				this.m_fLastTime = this.m_fCurrentTime;
				this.m_fCurrentTime += (NcTimerTool.GetEngineTime() - this.m_fLastEngineTime) * this.GetTimeScale();
				this.m_fLastEngineTime = NcTimerTool.GetEngineTime();
				if (this.m_fSmoothTimes != null)
				{
					this.UpdateSmoothTime(this.m_fCurrentTime - this.m_fLastTime);
				}
			}
		}
		else
		{
			this.m_fLastEngineTime = NcTimerTool.GetEngineTime();
		}
		return this.m_fCurrentTime;
	}

	// Token: 0x060003F4 RID: 1012 RVA: 0x00018584 File Offset: 0x00016784
	public float GetTime()
	{
		return this.UpdateTimer();
	}

	// Token: 0x060003F5 RID: 1013 RVA: 0x0001858C File Offset: 0x0001678C
	public float GetDeltaTime()
	{
		if (!this.m_bEnable)
		{
			return 0f;
		}
		if (Time.timeScale == 0f)
		{
			return 0f;
		}
		this.UpdateTimer();
		return this.m_fCurrentTime - this.m_fLastTime;
	}

	// Token: 0x060003F6 RID: 1014 RVA: 0x000185D4 File Offset: 0x000167D4
	public float GetSmoothDeltaTime()
	{
		if (!this.m_bEnable)
		{
			return 0f;
		}
		if (Time.timeScale == 0f)
		{
			return 0f;
		}
		if (this.m_fSmoothTimes == null)
		{
			this.InitSmoothTime();
		}
		this.UpdateTimer();
		return this.m_fLastSmoothDeltaTime;
	}

	// Token: 0x060003F7 RID: 1015 RVA: 0x00018628 File Offset: 0x00016828
	public bool IsEnable()
	{
		return this.m_bEnable;
	}

	// Token: 0x060003F8 RID: 1016 RVA: 0x00018630 File Offset: 0x00016830
	public void Start()
	{
		this.m_bEnable = true;
		this.m_fCurrentTime = 0f;
		this.m_fLastEngineTime = NcTimerTool.GetEngineTime() - 1E-06f;
		this.UpdateTimer();
	}

	// Token: 0x060003F9 RID: 1017 RVA: 0x00018668 File Offset: 0x00016868
	public void Reset(float fElapsedTime)
	{
		this.m_fCurrentTime = fElapsedTime;
		this.m_fLastEngineTime = NcTimerTool.GetEngineTime() - 1E-06f;
		this.UpdateTimer();
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x0001868C File Offset: 0x0001688C
	public void Pause()
	{
		this.UpdateTimer();
		this.m_bEnable = false;
		this.UpdateTimer();
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x000186A4 File Offset: 0x000168A4
	public void Resume()
	{
		this.UpdateTimer();
		this.m_bEnable = true;
		this.UpdateTimer();
	}

	// Token: 0x060003FC RID: 1020 RVA: 0x000186BC File Offset: 0x000168BC
	public void SetTimeScale(float fTimeScale)
	{
		this.m_fTimeScale = fTimeScale;
	}

	// Token: 0x060003FD RID: 1021 RVA: 0x000186C8 File Offset: 0x000168C8
	protected virtual float GetTimeScale()
	{
		return this.m_fTimeScale;
	}

	// Token: 0x0400051C RID: 1308
	protected bool m_bEnable;

	// Token: 0x0400051D RID: 1309
	private float m_fLastEngineTime;

	// Token: 0x0400051E RID: 1310
	private float m_fCurrentTime;

	// Token: 0x0400051F RID: 1311
	private float m_fLastTime;

	// Token: 0x04000520 RID: 1312
	private float m_fTimeScale = 1f;

	// Token: 0x04000521 RID: 1313
	private int m_nSmoothCount = 10;

	// Token: 0x04000522 RID: 1314
	private int m_nSmoothIndex;

	// Token: 0x04000523 RID: 1315
	private float m_fSmoothRate = 1.3f;

	// Token: 0x04000524 RID: 1316
	private float[] m_fSmoothTimes;

	// Token: 0x04000525 RID: 1317
	private float m_fLastSmoothDeltaTime;
}
