using System;
using UnityEngine;

// Token: 0x020008D6 RID: 2262
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class CameraFog : MonoBehaviour
{
	// Token: 0x06003FCA RID: 16330 RVA: 0x00112438 File Offset: 0x00110638
	private void OnPreRender()
	{
		this.revertFogState = RenderSettings.fog;
		RenderSettings.fog = false;
	}

	// Token: 0x06003FCB RID: 16331 RVA: 0x0011244C File Offset: 0x0011064C
	private void OnPostRender()
	{
		RenderSettings.fog = this.revertFogState;
	}

	// Token: 0x0400323C RID: 12860
	private bool revertFogState;
}
