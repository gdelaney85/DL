using System;
using SocialPoint.Base;
using UnityEngine;

// Token: 0x02000D25 RID: 3365
public class PopupBackendInfo : ViewController
{
	// Token: 0x060063E3 RID: 25571 RVA: 0x001D4B24 File Offset: 0x001D2D24
	public static PopupBackendInfo Create()
	{
		GameObject original = Resources.Load("Popups/PopupBackendInfo") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupBackendInfo component = gameObject.GetComponent<PopupBackendInfo>();
		component.Init();
		return component;
	}

	// Token: 0x060063E4 RID: 25572 RVA: 0x001D4B58 File Offset: 0x001D2D58
	public void SetInformation(Error err)
	{
		this.information.SetKey(err.ClientLocalize, false);
	}

	// Token: 0x060063E5 RID: 25573 RVA: 0x001D4B6C File Offset: 0x001D2D6C
	public override void Close()
	{
		ServiceLocator.Instance.RestartApp();
		base.Close();
	}

	// Token: 0x04005586 RID: 21894
	public UILabel information;

	// Token: 0x04005587 RID: 21895
	public GameObject closeButton;
}
