using System;
using SocialPoint.Login;
using UnityEngine;

// Token: 0x02000D63 RID: 3427
public class ExternalPlatformPopupManager : MonoBehaviour
{
	// Token: 0x140000AC RID: 172
	// (add) Token: 0x06006631 RID: 26161 RVA: 0x001E031C File Offset: 0x001DE51C
	// (remove) Token: 0x06006632 RID: 26162 RVA: 0x001E0338 File Offset: 0x001DE538
	public event EventHandler<ExternalPlatromConfirmLinkResult> ExternalPlarformLinkResult;

	// Token: 0x140000AD RID: 173
	// (add) Token: 0x06006633 RID: 26163 RVA: 0x001E0354 File Offset: 0x001DE554
	// (remove) Token: 0x06006634 RID: 26164 RVA: 0x001E0370 File Offset: 0x001DE570
	public event EventHandler<CommandErrorResult> CommandErrorResult;

	// Token: 0x17000B6F RID: 2927
	// (get) Token: 0x06006635 RID: 26165 RVA: 0x001E038C File Offset: 0x001DE58C
	public static ExternalPlatformPopupManager Instance
	{
		get
		{
			if (ExternalPlatformPopupManager._instance == null)
			{
				GameObject gameObject = new GameObject("ExternalPlatformPopupManager");
				ExternalPlatformPopupManager._instance = gameObject.AddComponent<ExternalPlatformPopupManager>();
			}
			return ExternalPlatformPopupManager._instance;
		}
	}

	// Token: 0x06006636 RID: 26166 RVA: 0x001E03C4 File Offset: 0x001DE5C4
	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06006637 RID: 26167 RVA: 0x001E03D4 File Offset: 0x001DE5D4
	public void UseExternalPlatform(bool use)
	{
		if (this.ExternalPlarformLinkResult != null)
		{
			this.ExternalPlarformLinkResult(this, new ExternalPlatromConfirmLinkResult(use));
		}
	}

	// Token: 0x06006638 RID: 26168 RVA: 0x001E03F4 File Offset: 0x001DE5F4
	public void ShowPopupExternalPlatform(LinkConfirmType type)
	{
		if (TutorialManager.Instance.IsTutorialRunningOnTopOfExternalPlatform() && !UnityEngine.Object.FindObjectOfType<GUIStart>())
		{
			TutorialManager.Instance.SetSpecialCallbackAfterTutorial(delegate
			{
				this.ShowExternalPlatormPopup(type);
			});
		}
		else
		{
			this.ShowExternalPlatormPopup(type);
		}
	}

	// Token: 0x06006639 RID: 26169 RVA: 0x001E045C File Offset: 0x001DE65C
	private void ShowExternalPlatormPopup(LinkConfirmType type)
	{
		if (SharedDataDragon.Instance.nodeMapPopUpController != null)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowExternalPlatormPopup(type);
		}
	}

	// Token: 0x0600663A RID: 26170 RVA: 0x001E0490 File Offset: 0x001DE690
	public void ShowPopUpConnection(PopUpEffectInformation.TypeInformation info)
	{
		if (SharedDataDragon.Instance.nodeMapPopUpController != null)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(info);
		}
	}

	// Token: 0x0600663B RID: 26171 RVA: 0x001E04C4 File Offset: 0x001DE6C4
	public void ShowPopupExternalPlatformAlreadyLinkedAccount()
	{
		if (SharedDataDragon.Instance.nodeMapPopUpController != null)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowPopupExternalPlatformAlreadyLinkedAccount();
		}
	}

	// Token: 0x0600663C RID: 26172 RVA: 0x001E04F8 File Offset: 0x001DE6F8
	public void CommandErrorConnection(bool connected)
	{
		if (this.CommandErrorResult != null)
		{
			this.CommandErrorResult(this, new CommandErrorResult(connected));
		}
	}

	// Token: 0x040058A3 RID: 22691
	private static ExternalPlatformPopupManager _instance;
}
