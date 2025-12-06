using System;
using UnityEngine;

// Token: 0x0200029A RID: 666
public class OpenURLOnClick : MonoBehaviour
{
	// Token: 0x06001545 RID: 5445 RVA: 0x0004DD98 File Offset: 0x0004BF98
	private void OnClick()
	{
		UILabel component = base.GetComponent<UILabel>();
		if (component != null)
		{
			string urlAtPosition = component.GetUrlAtPosition(UICamera.lastWorldPosition);
			if (!string.IsNullOrEmpty(urlAtPosition))
			{
				Application.OpenURL(urlAtPosition);
			}
		}
	}
}
