using System;

// Token: 0x02000038 RID: 56
public class NcDelayActive : NcEffectBehaviour
{
	// Token: 0x06000309 RID: 777 RVA: 0x00011FBC File Offset: 0x000101BC
	public float GetParentDelayTime(bool bCheckStarted)
	{
		return 0f;
	}

	// Token: 0x040003E0 RID: 992
	public string NotAvailable = "This component is not available.";

	// Token: 0x040003E1 RID: 993
	public float m_fDelayTime;

	// Token: 0x040003E2 RID: 994
	public bool m_bActiveRecursively = true;

	// Token: 0x040003E3 RID: 995
	protected float m_fAliveTime;

	// Token: 0x040003E4 RID: 996
	public float m_fParentDelayTime;

	// Token: 0x040003E5 RID: 997
	protected bool m_bAddedInvoke;

	// Token: 0x040003E6 RID: 998
	protected float m_fStartedTime;
}
