using System;
using UnityEngine;

// Token: 0x02000D2A RID: 3370
public class PopupDragonDownloadingFailed : ViewController
{
	// Token: 0x060063F8 RID: 25592 RVA: 0x001D53FC File Offset: 0x001D35FC
	public static PopupDragonDownloadingFailed Create()
	{
		GameObject original = Resources.Load("Popups/PopupDownloadingDragonFailed") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupDragonDownloadingFailed component = gameObject.GetComponent<PopupDragonDownloadingFailed>();
		component.Init();
		return component;
	}

	// Token: 0x060063F9 RID: 25593 RVA: 0x001D5430 File Offset: 0x001D3630
	public override void Init()
	{
		base.Init();
	}
}
