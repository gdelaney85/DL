using System;
using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000D1F RID: 3359
public class PopUpNewWorld : ViewController
{
	// Token: 0x060063C0 RID: 25536 RVA: 0x001D3C88 File Offset: 0x001D1E88
	public static PopUpNewWorld Create()
	{
		GameObject original = Resources.Load("Popups/PopupNewWorld") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpNewWorld component = gameObject.GetComponent<PopUpNewWorld>();
		component.Init();
		return component;
	}

	// Token: 0x060063C1 RID: 25537 RVA: 0x001D3CBC File Offset: 0x001D1EBC
	public override void Init()
	{
		base.Init();
		PopUpNewWorld.isActive = true;
		this.BackgroundWidget.GetComponent<UIButton>().enabled = false;
		base.StartCoroutine(this.EnableButton());
	}

	// Token: 0x060063C2 RID: 25538 RVA: 0x001D3CF4 File Offset: 0x001D1EF4
	private IEnumerator EnableButton()
	{
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(2f));
		this.BackgroundWidget.GetComponent<UIButton>().enabled = true;
		this.LabelSkip.SetKey("tid_tutorial_tap_to_skip", false);
		yield break;
	}

	// Token: 0x060063C3 RID: 25539 RVA: 0x001D3D10 File Offset: 0x001D1F10
	public override void Close()
	{
		if (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowPopUpPlay(UserState.Instance.CurrentLevel);
		}
		base.Close();
		UIController.Instance.LockCamera(false, false);
		UIController.Instance.UnlockCamera(false);
	}

	// Token: 0x060063C4 RID: 25540 RVA: 0x001D3D64 File Offset: 0x001D1F64
	private void OnDestroy()
	{
		PopUpNewWorld.isActive = false;
	}

	// Token: 0x04005553 RID: 21843
	public static bool isActive;

	// Token: 0x04005554 RID: 21844
	public UIWidget BackgroundWidget;

	// Token: 0x04005555 RID: 21845
	public UILabel LabelSkip;
}
