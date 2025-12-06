using System;
using SocialPoint.AppEvents;
using UnityEngine;

// Token: 0x02000D27 RID: 3367
public class PopupCloseGame : ViewController
{
	// Token: 0x060063EE RID: 25582 RVA: 0x001D531C File Offset: 0x001D351C
	public static PopupCloseGame Create()
	{
		GameObject original = Resources.Load("Popups/PopupCloseApp") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupCloseGame component = gameObject.GetComponent<PopupCloseGame>();
		component.Init();
		return component;
	}

	// Token: 0x060063EF RID: 25583 RVA: 0x001D5350 File Offset: 0x001D3550
	public void ButtonYesClicked()
	{
		ServiceLocator.Instance.AppEvents.QuitGame();
	}

	// Token: 0x060063F0 RID: 25584 RVA: 0x001D5364 File Offset: 0x001D3564
	public void ButtonNoClicked()
	{
		this.OnClose();
	}
}
