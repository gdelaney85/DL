using System;
using UnityEngine;

// Token: 0x02000D2D RID: 3373
public class PopupLoading : ViewController
{
	// Token: 0x06006407 RID: 25607 RVA: 0x001D567C File Offset: 0x001D387C
	public static PopupLoading Create()
	{
		GameObject original = Resources.Load("Popups/PopupLoading") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupLoading component = gameObject.GetComponent<PopupLoading>();
		component.Init();
		return component;
	}

	// Token: 0x06006408 RID: 25608 RVA: 0x001D56B0 File Offset: 0x001D38B0
	public override bool CanBeClosed()
	{
		return false;
	}
}
