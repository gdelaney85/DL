using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000954 RID: 2388
public class DebugSnapShotPanel : IDebugPanel
{
	// Token: 0x060045A1 RID: 17825 RVA: 0x00130148 File Offset: 0x0012E348
	public DebugSnapShotPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060045A2 RID: 17826 RVA: 0x00130154 File Offset: 0x0012E354
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Unload asset", Color.white, new IDebugPanel.Function(this.UnloadAsset), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("SnapShot Texture", Color.white, new IDebugPanel.Function(this.SnapShot), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("SnapShot Meshes", Color.white, new IDebugPanel.Function(this.SnapShot), 1));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("SnapShot Audio clip", Color.white, new IDebugPanel.Function(this.SnapShot), 2));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("SnapShot Animation clip", Color.white, new IDebugPanel.Function(this.SnapShot), 3));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("SnapShot Shaders", Color.white, new IDebugPanel.Function(this.SnapShot), 4));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("SnapShot Animator", Color.white, new IDebugPanel.Function(this.SnapShot), 5));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("RSnapshot Animation", Color.white, new IDebugPanel.Function(this.SnapShot), 6));
	}

	// Token: 0x060045A3 RID: 17827 RVA: 0x001302A4 File Offset: 0x0012E4A4
	public override void OnEnable()
	{
	}

	// Token: 0x060045A4 RID: 17828 RVA: 0x001302A8 File Offset: 0x0012E4A8
	public override void OnDestroy()
	{
		if (this._snapShotTextures != null)
		{
			this._snapShotTextures.OnDestroy();
			this._snapShotTextures = null;
		}
		if (this._snapShotMeshes != null)
		{
			this._snapShotMeshes.OnDestroy();
			this._snapShotMeshes = null;
		}
		if (this._snapShotAudioClip != null)
		{
			this._snapShotAudioClip.OnDestroy();
			this._snapShotAudioClip = null;
		}
		if (this._snapShotAnimationClip != null)
		{
			this._snapShotAnimationClip.OnDestroy();
			this._snapShotAnimationClip = null;
		}
		if (this._snapShotShader != null)
		{
			this._snapShotShader.OnDestroy();
			this._snapShotShader = null;
		}
		if (this._snapShotAnimator != null)
		{
			this._snapShotAnimator.OnDestroy();
		}
		if (this._snapShotAnimaton != null)
		{
			this._snapShotAnimaton.OnDestroy();
			this._snapShotAnimaton = null;
		}
	}

	// Token: 0x060045A5 RID: 17829 RVA: 0x0013037C File Offset: 0x0012E57C
	public override void OnDisable()
	{
		if (this._snapShotTextures != null)
		{
			this._snapShotTextures.OnDestroy();
			this._snapShotTextures = null;
		}
		if (this._snapShotMeshes != null)
		{
			this._snapShotMeshes.OnDestroy();
			this._snapShotMeshes = null;
		}
		if (this._snapShotAudioClip != null)
		{
			this._snapShotAudioClip.OnDestroy();
			this._snapShotAudioClip = null;
		}
		if (this._snapShotAnimationClip != null)
		{
			this._snapShotAnimationClip.OnDestroy();
			this._snapShotAnimationClip = null;
		}
		if (this._snapShotShader != null)
		{
			this._snapShotShader.OnDestroy();
			this._snapShotShader = null;
		}
		if (this._snapShotAnimator != null)
		{
			this._snapShotAnimator.OnDestroy();
		}
		if (this._snapShotAnimaton != null)
		{
			this._snapShotAnimaton.OnDestroy();
			this._snapShotAnimaton = null;
		}
	}

	// Token: 0x060045A6 RID: 17830 RVA: 0x00130450 File Offset: 0x0012E650
	public override void Update()
	{
	}

	// Token: 0x060045A7 RID: 17831 RVA: 0x00130454 File Offset: 0x0012E654
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060045A8 RID: 17832 RVA: 0x00130474 File Offset: 0x0012E674
	private void UnloadAsset(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		DownloadManager.Instance.UnloadHierarchy(SceneManager.GetActiveScene().name + ".assetBundle");
	}

	// Token: 0x060045A9 RID: 17833 RVA: 0x001304A4 File Offset: 0x0012E6A4
	private void SnapShot(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		switch (buttonInfo.IntParam)
		{
		case 0:
			this._snapShotTextures = new DebugSnapShotObjectPanel(this._rootPanel, this, typeof(Texture));
			this._snapShotTextures.Start();
			this._rootPanel.SetCurrentPanel(this._snapShotTextures);
			break;
		case 1:
			this._snapShotMeshes = new DebugSnapShotObjectPanel(this._rootPanel, this, typeof(Mesh));
			this._snapShotMeshes.Start();
			this._rootPanel.SetCurrentPanel(this._snapShotMeshes);
			break;
		case 2:
			this._snapShotAudioClip = new DebugSnapShotObjectPanel(this._rootPanel, this, typeof(AudioClip));
			this._snapShotAudioClip.Start();
			this._rootPanel.SetCurrentPanel(this._snapShotAudioClip);
			break;
		case 3:
			this._snapShotAnimationClip = new DebugSnapShotObjectPanel(this._rootPanel, this, typeof(AnimationClip));
			this._snapShotAnimationClip.Start();
			this._rootPanel.SetCurrentPanel(this._snapShotAnimationClip);
			break;
		case 4:
			this._snapShotShader = new DebugSnapShotObjectPanel(this._rootPanel, this, typeof(Shader));
			this._snapShotShader.Start();
			this._rootPanel.SetCurrentPanel(this._snapShotShader);
			break;
		case 5:
			this._snapShotAnimator = new DebugSnapShotObjectPanel(this._rootPanel, this, typeof(Animator));
			this._snapShotAnimator.Start();
			this._rootPanel.SetCurrentPanel(this._snapShotAnimator);
			break;
		case 6:
			this._snapShotAnimaton = new DebugSnapShotObjectPanel(this._rootPanel, this, typeof(Animation));
			this._snapShotAnimaton.Start();
			this._rootPanel.SetCurrentPanel(this._snapShotAnimaton);
			break;
		}
	}

	// Token: 0x040035DE RID: 13790
	private DebugSnapShotObjectPanel _snapShotTextures;

	// Token: 0x040035DF RID: 13791
	private DebugSnapShotObjectPanel _snapShotMeshes;

	// Token: 0x040035E0 RID: 13792
	private DebugSnapShotObjectPanel _snapShotAudioClip;

	// Token: 0x040035E1 RID: 13793
	private DebugSnapShotObjectPanel _snapShotAnimationClip;

	// Token: 0x040035E2 RID: 13794
	private DebugSnapShotObjectPanel _snapShotShader;

	// Token: 0x040035E3 RID: 13795
	private DebugSnapShotObjectPanel _snapShotAnimator;

	// Token: 0x040035E4 RID: 13796
	private DebugSnapShotObjectPanel _snapShotAnimaton;

	// Token: 0x040035E5 RID: 13797
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
