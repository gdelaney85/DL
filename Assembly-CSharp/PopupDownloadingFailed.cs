using System;
using UnityEngine;

// Token: 0x02000D28 RID: 3368
public class PopupDownloadingFailed : ViewController
{
	// Token: 0x060063F2 RID: 25586 RVA: 0x001D5374 File Offset: 0x001D3574
	public static PopupDownloadingFailed Create()
	{
		GameObject original = Resources.Load("Popups/PopupDownloadingFailed") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupDownloadingFailed component = gameObject.GetComponent<PopupDownloadingFailed>();
		component.Init();
		return component;
	}

	// Token: 0x060063F3 RID: 25587 RVA: 0x001D53A8 File Offset: 0x001D35A8
	public override void Init()
	{
		base.Init();
	}
}
