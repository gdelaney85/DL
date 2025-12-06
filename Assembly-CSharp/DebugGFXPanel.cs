using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000943 RID: 2371
public class DebugGFXPanel : IDebugPanel
{
	// Token: 0x06004471 RID: 17521 RVA: 0x0012AD34 File Offset: 0x00128F34
	public DebugGFXPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004472 RID: 17522 RVA: 0x0012AD40 File Offset: 0x00128F40
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Shadows", Color.white, new IDebugPanel.Function(this.ToogleShadows), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Projector", Color.white, new IDebugPanel.Function(this.ToogleProjector), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Particles", Color.white, new IDebugPanel.Function(this.ToogleParticles), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Skinned Meshes", Color.white, new IDebugPanel.Function(this.ToogleSkinnedMeshes), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Ground", Color.white, new IDebugPanel.Function(this.ToogleGround), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Ground Off", Color.white, new IDebugPanel.Function(this.ToogleGroundOff), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Wall", Color.white, new IDebugPanel.Function(this.ToogleWall), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Mesh Combine", Color.white, new IDebugPanel.Function(this.ToogleMeshCombine), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Platforms", Color.white, new IDebugPanel.Function(this.TooglePlatforms), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Platforms Off", Color.white, new IDebugPanel.Function(this.TooglePlatformsOff), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Water", Color.white, new IDebugPanel.Function(this.ToogleWater), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Skybox", Color.white, new IDebugPanel.Function(this.ToogleSkybox), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Clouds", Color.white, new IDebugPanel.Function(this.ToogleClouds), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Fog", Color.white, new IDebugPanel.Function(this.ToogleFog), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Enemies", Color.white, new IDebugPanel.Function(this.ToogleEnemies), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Damage Object", Color.white, new IDebugPanel.Function(this.ToogleDameObjects), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Coins", Color.white, new IDebugPanel.Function(this.ToogleCoins), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle UI", Color.white, new IDebugPanel.Function(this.ToogleUI), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle All Renderers On", Color.white, new IDebugPanel.Function(this.ToogleRenderersOn), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle All Renderers Off", Color.white, new IDebugPanel.Function(this.ToogleRenderersOff), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Set default shader", Color.white, new IDebugPanel.Function(this.SetDefaultShader), 0));
	}

	// Token: 0x06004473 RID: 17523 RVA: 0x0012B08C File Offset: 0x0012928C
	public override void OnDestroy()
	{
	}

	// Token: 0x06004474 RID: 17524 RVA: 0x0012B090 File Offset: 0x00129290
	public override void OnEnable()
	{
	}

	// Token: 0x06004475 RID: 17525 RVA: 0x0012B094 File Offset: 0x00129294
	public override void OnDisable()
	{
	}

	// Token: 0x06004476 RID: 17526 RVA: 0x0012B098 File Offset: 0x00129298
	public override void Update()
	{
	}

	// Token: 0x06004477 RID: 17527 RVA: 0x0012B09C File Offset: 0x0012929C
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x06004478 RID: 17528 RVA: 0x0012B0BC File Offset: 0x001292BC
	private void ToogleShadows(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Shadow");
		foreach (GameObject gameObject in array)
		{
			gameObject.SetActive(!gameObject.GetActive());
		}
		Shadow[] array3 = UnityEngine.Object.FindObjectsOfType<Shadow>();
		foreach (Shadow shadow in array3)
		{
			shadow.enabled = !shadow.enabled;
		}
	}

	// Token: 0x06004479 RID: 17529 RVA: 0x0012B13C File Offset: 0x0012933C
	private void ToogleProjector(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (IGameController.IGCInstance)
		{
			foreach (ProxyPlayer proxyPlayer in IGameController.IGCInstance.ProxyPlayers)
			{
				if (proxyPlayer.GetDragon().IsEnabledShadow())
				{
					proxyPlayer.GetDragon().DisableShadow();
				}
				else
				{
					proxyPlayer.GetDragon().EnableShadow();
				}
			}
		}
	}

	// Token: 0x0600447A RID: 17530 RVA: 0x0012B1DC File Offset: 0x001293DC
	private void ToogleParticles(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		ParticleSystemRenderer[] array = UnityEngine.Object.FindObjectsOfType<ParticleSystemRenderer>();
		foreach (ParticleSystemRenderer particleSystemRenderer in array)
		{
			particleSystemRenderer.enabled = !particleSystemRenderer.enabled;
		}
	}

	// Token: 0x0600447B RID: 17531 RVA: 0x0012B218 File Offset: 0x00129418
	private void ToogleSkinnedMeshes(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SkinnedMeshRenderer[] array = UnityEngine.Object.FindObjectsOfType<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
		{
			skinnedMeshRenderer.enabled = !skinnedMeshRenderer.enabled;
		}
	}

	// Token: 0x0600447C RID: 17532 RVA: 0x0012B254 File Offset: 0x00129454
	private void ToogleGround(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject[] array = this.FindGameObjectsWithLayer(LayerMask.NameToLayer("Ground"));
		foreach (GameObject gameObject in array)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	// Token: 0x0600447D RID: 17533 RVA: 0x0012B2B4 File Offset: 0x001294B4
	private void ToogleGroundOff(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject[] array = this.FindGameObjectsWithLayer(LayerMask.NameToLayer("Ground"));
		foreach (GameObject gameObject in array)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
	}

	// Token: 0x0600447E RID: 17534 RVA: 0x0012B30C File Offset: 0x0012950C
	private void ToogleWall(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject[] array = this.FindGameObjectsWithLayer(LayerMask.NameToLayer("Wall"));
		foreach (GameObject gameObject in array)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	// Token: 0x0600447F RID: 17535 RVA: 0x0012B36C File Offset: 0x0012956C
	private void ToogleMeshCombine(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		MeshBatcher[] array = UnityEngine.Object.FindObjectsOfType<MeshBatcher>();
		foreach (MeshBatcher meshBatcher in array)
		{
			for (int j = 0; j < meshBatcher.transform.childCount; j++)
			{
				meshBatcher.transform.GetChild(j).gameObject.SetActive(!meshBatcher.transform.GetChild(j).gameObject.GetActive());
			}
		}
	}

	// Token: 0x06004480 RID: 17536 RVA: 0x0012B3EC File Offset: 0x001295EC
	private void TooglePlatforms(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject[] array = this.FindGameObjectsWithLayer(LayerMask.NameToLayer("Platform"));
		foreach (GameObject gameObject in array)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	// Token: 0x06004481 RID: 17537 RVA: 0x0012B44C File Offset: 0x0012964C
	private void TooglePlatformsOff(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject[] array = this.FindGameObjectsWithLayer(LayerMask.NameToLayer("Platform"));
		foreach (GameObject gameObject in array)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
	}

	// Token: 0x06004482 RID: 17538 RVA: 0x0012B4A4 File Offset: 0x001296A4
	private void ToogleWater(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject[] array = this.FindGameObjectsWithName("sea");
		foreach (GameObject gameObject in array)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	// Token: 0x06004483 RID: 17539 RVA: 0x0012B500 File Offset: 0x00129700
	private void ToogleSkybox(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject[] array = this.FindGameObjectsWithName("sky");
		foreach (GameObject gameObject in array)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	// Token: 0x06004484 RID: 17540 RVA: 0x0012B55C File Offset: 0x0012975C
	private void ToogleClouds(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject[] array = this.FindGameObjectsWithName("cloud");
		foreach (GameObject gameObject in array)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	// Token: 0x06004485 RID: 17541 RVA: 0x0012B5B8 File Offset: 0x001297B8
	private void ToogleFog(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		RenderSettings.fog = !RenderSettings.fog;
	}

	// Token: 0x06004486 RID: 17542 RVA: 0x0012B5C8 File Offset: 0x001297C8
	private void ToogleEnemies(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (this._gameplayStacks == null)
		{
			List<GameObject> list = new List<GameObject>();
			StackableEnemy[] array = UnityEngine.Object.FindObjectsOfType<StackableEnemy>();
			foreach (StackableEnemy stackableEnemy in array)
			{
				list.Add(stackableEnemy.gameObject);
			}
			this._gameplayStacks = list.ToArray();
		}
		foreach (GameObject gameObject in this._gameplayStacks)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(!gameObject.GetActive());
			}
		}
		if (this._enemies == null)
		{
			List<GameObject> list2 = new List<GameObject>();
			EnemyBehavior[] array3 = UnityEngine.Object.FindObjectsOfType<EnemyBehavior>();
			foreach (EnemyBehavior enemyBehavior in array3)
			{
				list2.Add(enemyBehavior.gameObject);
			}
			this._enemies = list2.ToArray();
		}
		foreach (GameObject gameObject2 in this._enemies)
		{
			if (gameObject2 != null)
			{
				gameObject2.SetActive(!gameObject2.GetActive());
			}
		}
	}

	// Token: 0x06004487 RID: 17543 RVA: 0x0012B708 File Offset: 0x00129908
	private void ToogleDameObjects(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (this._damageObjects == null)
		{
			List<GameObject> list = new List<GameObject>();
			DamageObject[] array = UnityEngine.Object.FindObjectsOfType<DamageObject>();
			foreach (DamageObject damageObject in array)
			{
				list.Add(damageObject.gameObject);
			}
			this._damageObjects = list.ToArray();
		}
		foreach (GameObject gameObject in this._damageObjects)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(!gameObject.GetActive());
			}
		}
		if (this._wallCannons == null)
		{
			List<GameObject> list2 = new List<GameObject>();
			WallCannonTrap[] array3 = UnityEngine.Object.FindObjectsOfType<WallCannonTrap>();
			foreach (WallCannonTrap wallCannonTrap in array3)
			{
				list2.Add(wallCannonTrap.gameObject);
			}
			this._wallCannons = list2.ToArray();
		}
		foreach (GameObject gameObject2 in this._wallCannons)
		{
			if (gameObject2 != null)
			{
				gameObject2.SetActive(!gameObject2.GetActive());
			}
		}
	}

	// Token: 0x06004488 RID: 17544 RVA: 0x0012B848 File Offset: 0x00129A48
	private void ToogleCoins(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (this._coins == null)
		{
			List<GameObject> list = new List<GameObject>();
			CherryPrefab[] array = UnityEngine.Object.FindObjectsOfType<CherryPrefab>();
			foreach (CherryPrefab cherryPrefab in array)
			{
				list.Add(cherryPrefab.gameObject);
			}
			this._coins = list.ToArray();
		}
		foreach (GameObject gameObject in this._coins)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(!gameObject.GetActive());
			}
		}
	}

	// Token: 0x06004489 RID: 17545 RVA: 0x0012B8EC File Offset: 0x00129AEC
	private void ToogleUI(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (this._gameUI == null)
		{
			GUIGameSceneController guigameSceneController = UnityEngine.Object.FindObjectOfType<GUIGameSceneController>();
			if (guigameSceneController != null)
			{
				this._gameUI = guigameSceneController.gameObject;
			}
		}
		if (this._gameUI != null)
		{
			this._gameUI.gameObject.SetActive(!this._gameUI.gameObject.GetActive());
		}
	}

	// Token: 0x0600448A RID: 17546 RVA: 0x0012B95C File Offset: 0x00129B5C
	private void ToogleRenderersOn(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this.ToogleRenderers(true);
	}

	// Token: 0x0600448B RID: 17547 RVA: 0x0012B968 File Offset: 0x00129B68
	private void ToogleRenderersOff(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this.ToogleRenderers(false);
	}

	// Token: 0x0600448C RID: 17548 RVA: 0x0012B974 File Offset: 0x00129B74
	private void SetDefaultShader(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this.SetShader("Unlit/Color");
	}

	// Token: 0x0600448D RID: 17549 RVA: 0x0012B984 File Offset: 0x00129B84
	private void Reset()
	{
		this._gameplayStacks = null;
		this._enemies = null;
		this._coins = null;
		this._gameUI = null;
	}

	// Token: 0x0600448E RID: 17550 RVA: 0x0012B9A4 File Offset: 0x00129BA4
	private GameObject[] FindGameObjectsWithLayer(int layer)
	{
		List<GameObject> list = new List<GameObject>();
		GameObject[] array = UnityEngine.Object.FindObjectsOfType<GameObject>();
		foreach (GameObject gameObject in array)
		{
			if (gameObject.layer == layer)
			{
				list.Add(gameObject);
			}
		}
		return list.ToArray();
	}

	// Token: 0x0600448F RID: 17551 RVA: 0x0012B9F8 File Offset: 0x00129BF8
	private GameObject[] FindGameObjectsWithName(string name)
	{
		List<GameObject> list = new List<GameObject>();
		GameObject[] array = UnityEngine.Object.FindObjectsOfType<GameObject>();
		foreach (GameObject gameObject in array)
		{
			if (gameObject.name.ToLower().Contains(name))
			{
				list.Add(gameObject);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06004490 RID: 17552 RVA: 0x0012BA54 File Offset: 0x00129C54
	private void ToogleRenderers(bool enable)
	{
		Renderer[] array = UnityEngine.Object.FindObjectsOfType<Renderer>();
		foreach (Renderer renderer in array)
		{
			renderer.enabled = enable;
		}
	}

	// Token: 0x06004491 RID: 17553 RVA: 0x0012BA88 File Offset: 0x00129C88
	private void SetShader(string name)
	{
		Material material = new Material(Shader.Find(name));
		Renderer[] array = UnityEngine.Object.FindObjectsOfType<Renderer>();
		foreach (Renderer renderer in array)
		{
			renderer.material = material;
			for (int j = 0; j < renderer.materials.Length; j++)
			{
				renderer.materials[j] = material;
			}
		}
	}

	// Token: 0x06004492 RID: 17554 RVA: 0x0012BAF4 File Offset: 0x00129CF4
	public void OnLevelWasLoaded()
	{
		this.Reset();
	}

	// Token: 0x0400358B RID: 13707
	private List<IDebugPanel.DebugButtonInfo> _buttons;

	// Token: 0x0400358C RID: 13708
	private GameObject[] _gameplayStacks;

	// Token: 0x0400358D RID: 13709
	private GameObject[] _enemies;

	// Token: 0x0400358E RID: 13710
	private GameObject[] _coins;

	// Token: 0x0400358F RID: 13711
	private GameObject[] _damageObjects;

	// Token: 0x04003590 RID: 13712
	private GameObject[] _wallCannons;

	// Token: 0x04003591 RID: 13713
	private GameObject _gameUI;
}
