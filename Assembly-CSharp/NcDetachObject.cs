using System;
using UnityEngine;

// Token: 0x02000039 RID: 57
public class NcDetachObject : NcEffectBehaviour
{
	// Token: 0x0600030B RID: 779 RVA: 0x00011FCC File Offset: 0x000101CC
	public static NcDetachObject Create(GameObject parentObj, GameObject linkObject)
	{
		NcDetachObject ncDetachObject = parentObj.AddComponent<NcDetachObject>();
		ncDetachObject.m_LinkGameObject = linkObject;
		return ncDetachObject;
	}

	// Token: 0x0600030C RID: 780 RVA: 0x00011FE8 File Offset: 0x000101E8
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		if (bRuntime)
		{
			NsEffectManager.AdjustSpeedRuntime(this.m_LinkGameObject, fSpeedRate);
		}
	}

	// Token: 0x0600030D RID: 781 RVA: 0x00011FFC File Offset: 0x000101FC
	public override void OnSetActiveRecursively(bool bActive)
	{
		if (this.m_LinkGameObject != null)
		{
			NsEffectManager.SetActiveRecursively(this.m_LinkGameObject, bActive);
		}
	}

	// Token: 0x040003E7 RID: 999
	public GameObject m_LinkGameObject;
}
