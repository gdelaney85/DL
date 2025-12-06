using System;
using UnityEngine;

// Token: 0x02000C22 RID: 3106
public class CameraLimitsAssign : MonoBehaviour
{
	// Token: 0x06005CEE RID: 23790 RVA: 0x001A8E1C File Offset: 0x001A701C
	public void Copy()
	{
		NodeMapCameraEffects component = NodemapScenesController.Instance.dynamicCamera.GetComponent<NodeMapCameraEffects>();
		component.Init();
	}
}
