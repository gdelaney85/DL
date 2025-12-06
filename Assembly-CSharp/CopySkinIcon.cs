using System;
using UnityEngine;

// Token: 0x02000CE6 RID: 3302
public class CopySkinIcon : MonoBehaviour
{
	// Token: 0x06006181 RID: 24961 RVA: 0x001C581C File Offset: 0x001C3A1C
	private void Start()
	{
		if (GUIMain.Instance != null)
		{
			base.GetComponent<UITexture>().mainTexture = GUIMain.Instance.dragonBookController.GetComponent<UITexture>().mainTexture;
		}
	}
}
