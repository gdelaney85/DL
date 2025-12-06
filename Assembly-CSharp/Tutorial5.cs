using System;
using UnityEngine;

// Token: 0x020002A0 RID: 672
public class Tutorial5 : MonoBehaviour
{
	// Token: 0x06001557 RID: 5463 RVA: 0x0004E4F0 File Offset: 0x0004C6F0
	public void SetDurationToCurrentProgress()
	{
		UITweener[] componentsInChildren = base.GetComponentsInChildren<UITweener>();
		foreach (UITweener uitweener in componentsInChildren)
		{
			uitweener.duration = Mathf.Lerp(2f, 0.5f, UIProgressBar.current.value);
		}
	}
}
