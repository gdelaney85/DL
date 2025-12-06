using System;
using UnityEngine;

// Token: 0x0200003D RID: 61
public class NcEffectAniBehaviour : NcEffectBehaviour
{
	// Token: 0x06000322 RID: 802 RVA: 0x00012950 File Offset: 0x00010B50
	public void SetCallBackEndAnimation(GameObject callBackGameObj)
	{
		this.m_OnEndAniGameObject = callBackGameObj;
	}

	// Token: 0x06000323 RID: 803 RVA: 0x0001295C File Offset: 0x00010B5C
	public void SetCallBackEndAnimation(GameObject callBackGameObj, string nameFunction)
	{
		this.m_OnEndAniGameObject = callBackGameObj;
		this.m_OnEndAniFunction = nameFunction;
	}

	// Token: 0x06000324 RID: 804 RVA: 0x0001296C File Offset: 0x00010B6C
	public bool IsStartAnimation()
	{
		return this.m_Timer != null && this.m_Timer.IsEnable();
	}

	// Token: 0x06000325 RID: 805 RVA: 0x00012988 File Offset: 0x00010B88
	public bool IsEndAnimation()
	{
		return this.m_bEndAnimation;
	}

	// Token: 0x06000326 RID: 806 RVA: 0x00012990 File Offset: 0x00010B90
	protected void InitAnimationTimer()
	{
		if (this.m_Timer == null)
		{
			this.m_Timer = new NcTimerTool();
		}
		this.m_bEndAnimation = false;
		this.m_Timer.Start();
	}

	// Token: 0x06000327 RID: 807 RVA: 0x000129C8 File Offset: 0x00010BC8
	public virtual void ResetAnimation()
	{
		this.m_bEndAnimation = false;
		if (this.m_Timer != null)
		{
			this.m_Timer.Reset(0f);
		}
	}

	// Token: 0x06000328 RID: 808 RVA: 0x000129F8 File Offset: 0x00010BF8
	public virtual void PauseAnimation()
	{
		if (this.m_Timer != null)
		{
			this.m_Timer.Pause();
		}
	}

	// Token: 0x06000329 RID: 809 RVA: 0x00012A10 File Offset: 0x00010C10
	public virtual void ResumeAnimation()
	{
		if (this.m_Timer != null)
		{
			this.m_Timer.Resume();
		}
	}

	// Token: 0x0600032A RID: 810 RVA: 0x00012A28 File Offset: 0x00010C28
	public virtual void MoveAnimation(float fElapsedTime)
	{
		if (this.m_Timer != null)
		{
			this.m_Timer.Reset(fElapsedTime);
		}
	}

	// Token: 0x0600032B RID: 811 RVA: 0x00012A44 File Offset: 0x00010C44
	protected void OnEndAnimation()
	{
		this.m_bEndAnimation = true;
		if (this.m_OnEndAniGameObject != null)
		{
			this.m_OnEndAniGameObject.SendMessage(this.m_OnEndAniFunction, this, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x040003FD RID: 1021
	protected NcTimerTool m_Timer;

	// Token: 0x040003FE RID: 1022
	protected GameObject m_OnEndAniGameObject;

	// Token: 0x040003FF RID: 1023
	protected bool m_bEndAnimation;

	// Token: 0x04000400 RID: 1024
	public string m_OnEndAniFunction = "OnEndAnimation";
}
