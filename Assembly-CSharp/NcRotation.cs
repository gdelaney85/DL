using System;
using UnityEngine;

// Token: 0x02000048 RID: 72
public class NcRotation : NcEffectBehaviour
{
	// Token: 0x06000399 RID: 921 RVA: 0x000158A8 File Offset: 0x00013AA8
	private void Update()
	{
		base.transform.Rotate(NcEffectBehaviour.GetEngineDeltaTime() * this.m_vRotationValue.x, NcEffectBehaviour.GetEngineDeltaTime() * this.m_vRotationValue.y, NcEffectBehaviour.GetEngineDeltaTime() * this.m_vRotationValue.z, (!this.m_bWorldSpace) ? Space.Self : Space.World);
	}

	// Token: 0x0600039A RID: 922 RVA: 0x00015908 File Offset: 0x00013B08
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_vRotationValue *= fSpeedRate;
	}

	// Token: 0x0400048C RID: 1164
	public bool m_bWorldSpace;

	// Token: 0x0400048D RID: 1165
	public Vector3 m_vRotationValue = new Vector3(0f, 360f, 0f);
}
