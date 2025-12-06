using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000938 RID: 2360
public class DebugChangeLanguagePanel : IDebugPanel
{
	// Token: 0x060043C7 RID: 17351 RVA: 0x001285AC File Offset: 0x001267AC
	public DebugChangeLanguagePanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060043C8 RID: 17352 RVA: 0x001285B8 File Offset: 0x001267B8
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		if (ServiceLocator.Instance.LocalizationManager != null)
		{
			for (int i = 0; i < ServiceLocator.Instance.LocalizationManager.SupportedLanguages.Length; i++)
			{
				this._buttons.Add(new IDebugPanel.DebugButtonInfo(ServiceLocator.Instance.LocalizationManager.SupportedLanguages[i], Color.white, new IDebugPanel.Function(this.SetLanguage), i));
			}
		}
	}

	// Token: 0x060043C9 RID: 17353 RVA: 0x00128634 File Offset: 0x00126834
	public override void OnDestroy()
	{
	}

	// Token: 0x060043CA RID: 17354 RVA: 0x00128638 File Offset: 0x00126838
	public override void Start()
	{
	}

	// Token: 0x060043CB RID: 17355 RVA: 0x0012863C File Offset: 0x0012683C
	public override void OnDisable()
	{
	}

	// Token: 0x060043CC RID: 17356 RVA: 0x00128640 File Offset: 0x00126840
	public override void Update()
	{
	}

	// Token: 0x060043CD RID: 17357 RVA: 0x00128644 File Offset: 0x00126844
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060043CE RID: 17358 RVA: 0x00128664 File Offset: 0x00126864
	private void SetLanguage(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.LocalizationManager.ChangeLanguage(buttonInfo.Text);
	}

	// Token: 0x04003569 RID: 13673
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
