using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000956 RID: 2390
public class DebugTestLevelsPanel : IDebugPanel
{
	// Token: 0x060045B1 RID: 17841 RVA: 0x00130A90 File Offset: 0x0012EC90
	public DebugTestLevelsPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060045B2 RID: 17842 RVA: 0x00130A9C File Offset: 0x0012EC9C
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
	}

	// Token: 0x060045B3 RID: 17843 RVA: 0x00130AAC File Offset: 0x0012ECAC
	public override void OnDestroy()
	{
	}

	// Token: 0x060045B4 RID: 17844 RVA: 0x00130AB0 File Offset: 0x0012ECB0
	public override void OnEnable()
	{
		this._buttons.Clear();
		List<string> testLevels = GameData.Instance.GetTestLevels();
		for (int i = 0; i < testLevels.Count; i++)
		{
			this._buttons.Add(new IDebugPanel.DebugButtonInfo(testLevels[i], Color.white, new IDebugPanel.Function(this.LoadTestLevel), i));
		}
	}

	// Token: 0x060045B5 RID: 17845 RVA: 0x00130B14 File Offset: 0x0012ED14
	public override void OnDisable()
	{
	}

	// Token: 0x060045B6 RID: 17846 RVA: 0x00130B18 File Offset: 0x0012ED18
	public override void Update()
	{
	}

	// Token: 0x060045B7 RID: 17847 RVA: 0x00130B1C File Offset: 0x0012ED1C
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 300, 40);
	}

	// Token: 0x060045B8 RID: 17848 RVA: 0x00130B3C File Offset: 0x0012ED3C
	private void LoadTestLevel(IDebugPanel.DebugButtonInfo button)
	{
		string text = GameData.Instance.GetTestLevels()[button.IntParam];
		if (text.Substring(0, 3) == "chg")
		{
			GameObject gameObject = new GameObject();
			gameObject.name = "MicroLevelLoader";
			AdminLoadChallengeLevel adminLoadChallengeLevel = gameObject.AddComponent<AdminLoadChallengeLevel>();
			adminLoadChallengeLevel.SceneName = text;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
		ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle(text, false);
	}

	// Token: 0x040035E9 RID: 13801
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
