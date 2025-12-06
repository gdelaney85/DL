using System;
using UnityEngine;

// Token: 0x02000ADB RID: 2779
public class ScreenController : ViewController
{
	// Token: 0x06005227 RID: 21031 RVA: 0x0017AF58 File Offset: 0x00179158
	private static ScreenController Create()
	{
		GameObject gameObject = new GameObject();
		ScreenController screenController = gameObject.AddComponent<ScreenController>();
		screenController.Init();
		return screenController;
	}

	// Token: 0x06005228 RID: 21032 RVA: 0x0017AF7C File Offset: 0x0017917C
	public override void Init()
	{
		base.transform.parent = UIController.Instance.sceneParent.transform;
		base.transform.localPosition = Vector3.zero;
		base.transform.localScale = Vector3.one;
		base.transform.localRotation = Quaternion.identity;
	}

	// Token: 0x06005229 RID: 21033 RVA: 0x0017AFD4 File Offset: 0x001791D4
	public override void OnClose()
	{
	}

	// Token: 0x0600522A RID: 21034 RVA: 0x0017AFD8 File Offset: 0x001791D8
	public virtual void PreActiveObjectReload()
	{
	}

	// Token: 0x0600522B RID: 21035 RVA: 0x0017AFDC File Offset: 0x001791DC
	public override void ReloadData()
	{
	}

	// Token: 0x0600522C RID: 21036 RVA: 0x0017AFE0 File Offset: 0x001791E0
	public override void Show(bool show)
	{
		base.gameObject.SetActive(show);
	}

	// Token: 0x0600522D RID: 21037 RVA: 0x0017AFF0 File Offset: 0x001791F0
	public override void Close()
	{
	}

	// Token: 0x0600522E RID: 21038 RVA: 0x0017AFF4 File Offset: 0x001791F4
	public virtual void OnBack()
	{
	}
}
