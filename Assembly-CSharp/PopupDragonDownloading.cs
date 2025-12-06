using System;
using UnityEngine;

// Token: 0x02000D29 RID: 3369
public class PopupDragonDownloading : ViewController
{
	// Token: 0x060063F5 RID: 25589 RVA: 0x001D53B8 File Offset: 0x001D35B8
	public static PopupDragonDownloading Create()
	{
		GameObject original = Resources.Load("Popups/PopupDownloadingDragon") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupDragonDownloading component = gameObject.GetComponent<PopupDragonDownloading>();
		component.Init();
		return component;
	}

	// Token: 0x060063F6 RID: 25590 RVA: 0x001D53EC File Offset: 0x001D35EC
	public override void Init()
	{
		base.Init();
	}
}
