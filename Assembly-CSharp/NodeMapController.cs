using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C31 RID: 3121
public class NodeMapController : MonoBehaviour
{
	// Token: 0x17000B20 RID: 2848
	// (get) Token: 0x06005D76 RID: 23926 RVA: 0x001AC818 File Offset: 0x001AAA18
	// (set) Token: 0x06005D75 RID: 23925 RVA: 0x001AC80C File Offset: 0x001AAA0C
	public GameObject Player
	{
		get
		{
			return this._player;
		}
		set
		{
			this._player = value;
		}
	}

	// Token: 0x17000B21 RID: 2849
	// (get) Token: 0x06005D77 RID: 23927 RVA: 0x001AC820 File Offset: 0x001AAA20
	public bool NodemapUnlocked
	{
		get
		{
			CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
			return currentCampaign != null && currentCampaign.IsAvailable;
		}
	}

	// Token: 0x17000B22 RID: 2850
	// (get) Token: 0x06005D78 RID: 23928 RVA: 0x001AC848 File Offset: 0x001AAA48
	public bool NodeMapCompleted
	{
		get
		{
			CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
			return currentCampaign != null && currentCampaign.IsComplete;
		}
	}

	// Token: 0x06005D79 RID: 23929 RVA: 0x001AC870 File Offset: 0x001AAA70
	private void OnEnable()
	{
		if (GameData.Instance.GetCurrentCampaign() != null)
		{
			ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(GameData.Instance.GetCurrentCampaign().Id);
		}
	}

	// Token: 0x06005D7A RID: 23930 RVA: 0x001AC8AC File Offset: 0x001AAAAC
	public void RefreshBossTip()
	{
		foreach (KeyValuePair<int, Datanode> keyValuePair in this.nodesNormalData)
		{
			keyValuePair.Value.DrawBossTip();
		}
	}

	// Token: 0x06005D7B RID: 23931 RVA: 0x001AC918 File Offset: 0x001AAB18
	private void Awake()
	{
		SharedDataDragon.Instance.nodeMapController = this;
	}

	// Token: 0x06005D7C RID: 23932 RVA: 0x001AC928 File Offset: 0x001AAB28
	public void Init(CampaignPhaseData campaign)
	{
		if (this.currentNodeMap == null || !this.currentNodeMap.name.Equals(campaign.Nodemap))
		{
			if (this.currentNodeMap != null)
			{
				NGUITools.Destroy(this.currentNodeMap);
			}
			GameObject prefab = Resources.Load("Nodemaps/" + campaign.Nodemap) as GameObject;
			this.currentNodeMap = NGUITools.AddChild(this.nodemapContainer, prefab);
			this.currentNodeMap.GetComponent<UIWidget>().SetAnchor(this.currentNodeMap.transform.parent);
		}
		if (DownloadManager.Instance.IsInBundle(DownloadManager.Instance.GetDefinititionImage(campaign.Image)))
		{
			Texture cachedTexture = TextureReferenceController.Instance.GetCachedTexture(DownloadManager.Instance.GetDefinititionImage(campaign.Image));
			if (cachedTexture != null)
			{
				this.SetUpNodemapTexture(TextureReferenceController.Instance.GetCachedTexture(DownloadManager.Instance.GetDefinititionImage(campaign.Image)));
			}
		}
		else
		{
			TextureReferenceController.Instance.RemoveTexture();
		}
		this.UpdateInfoLevelToNodes();
		if (this.NodemapUnlocked)
		{
			this.containerPlayer = this.currentNodeMap.transform.FindChild("ContainerPlayer").gameObject;
			this.containerArrows = this.currentNodeMap.transform.FindChild("ContainerArrows").gameObject;
			this.containerPlayer.transform.GetChild(0).transform.Rotate(Vector3.up * 90f);
			this._indexCurrentLevel = this.GetPlayerLevel();
			this.CheckStartMovementDragonAnimation();
			this.UpdateStartPositionAndRotation();
			if (UserState.Instance.IsCinematicActive(GameData.Instance.CurrentEpisodeId))
			{
				this.ShowEpisodeRewardsSelector(false, false);
				this.ShowArrows(false, true);
			}
		}
		else
		{
			ProxyPadController.Instance.PadNavigation.SetDragonFocus(null);
			this.ShowArrows(false, false);
		}
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
		{
			this.SendFunnelsOpenNodeMap();
		}
		DownloadScenesInBackgroundManager.Instance.Setup(GameData.Instance.GameMode, GameData.Instance.CurrentCampaignId, UserState.Instance.EpisodeMaxLevelReached, true);
		this.currentNodeMap.GetComponent<CameraLimitsAssign>().Copy();
		this.InitFriendPictures();
	}

	// Token: 0x06005D7D RID: 23933 RVA: 0x001ACB70 File Offset: 0x001AAD70
	private void InitFriendPictures()
	{
		int asInt = GameData.Instance.GetGlobalByKey("friends_per_episode", "0").AsInt;
		int num = 0;
		List<int> list = new List<int>();
		foreach (int item in this.nodesNormalData.Keys)
		{
			list.Add(item);
		}
		List<UserState.SocialFriend> friends = UserState.Instance.getFriends(true);
		friends.Sort(delegate(UserState.SocialFriend a, UserState.SocialFriend b)
		{
			int platform = (int)a.Platform;
			return platform.CompareTo((int)b.Platform);
		});
		if (friends != null)
		{
			int num2 = 0;
			while (num2 < friends.Count && num < asInt)
			{
				UserState.SocialFriend socialFriend = friends[num2];
				if (this.nodesNormalData.ContainsKey(socialFriend.currentNode) && list.Contains(socialFriend.currentNode))
				{
					bool flag = this.nodesNormalData[socialFriend.currentNode].AddFriendInNode(socialFriend);
					if (flag)
					{
						num++;
						list.Remove(socialFriend.currentNode);
					}
				}
				num2++;
			}
		}
	}

	// Token: 0x06005D7E RID: 23934 RVA: 0x001ACCC4 File Offset: 0x001AAEC4
	private void SetUpNodemapTexture(Texture texture)
	{
		this.currentNodeMap.GetComponent<UITexture>().mainTexture = texture;
	}

	// Token: 0x06005D7F RID: 23935 RVA: 0x001ACCD8 File Offset: 0x001AAED8
	private void SendFunnelsOpenNodeMap()
	{
		int episodeMaxLevelReached = UserState.Instance.EpisodeMaxLevelReached;
		if (episodeMaxLevelReached != 3)
		{
			if (episodeMaxLevelReached == 4)
			{
				EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowNodeMapLevel4);
			}
		}
		else
		{
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowNodeMapLevel3);
		}
	}

	// Token: 0x06005D80 RID: 23936 RVA: 0x001ACD2C File Offset: 0x001AAF2C
	private int GetPlayerLevel()
	{
		CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
		if (currentCampaign == null)
		{
			return -1;
		}
		if (currentCampaign.CompletedLevel != -1)
		{
			LevelData anyLevelById = GameData.Instance.GetAnyLevelById(currentCampaign.CompletedLevel);
			if (anyLevelById == null)
			{
				return -1;
			}
			LevelData anyLevelById2 = GameData.Instance.GetAnyLevelById(anyLevelById.LvlNext);
			if (anyLevelById2 != null && anyLevelById.CampaignId == anyLevelById2.CampaignId)
			{
				return anyLevelById.LvlNext;
			}
		}
		return currentCampaign.CurrentLevel;
	}

	// Token: 0x06005D81 RID: 23937 RVA: 0x001ACDAC File Offset: 0x001AAFAC
	public void ShowMostValuableNotPickedResources()
	{
		this._mostValuableResourcesNotPickedObjects.Clear();
		this._mostValuableResourcesNotPicked = GameData.Instance.GetMostValuableNotPickedItemPerEpisode(GameResourcesManager.ResourceType.NONE);
		foreach (KeyValuePair<int, Datanode> keyValuePair in this.nodesNormalData)
		{
			if (keyValuePair.Value.CanShowMostValuableNotPickedResource())
			{
				GameResourcesManager.ResourceType type = GameResourcesManager.ResourceType.NONE;
				if (this._mostValuableResourcesNotPicked.TryGetValue(keyValuePair.Value.GetCurrentLevel(), out type))
				{
					GameObject gameObject = keyValuePair.Value.ShowMostValuableNotPickedResource(type);
					if (gameObject != null)
					{
						this._mostValuableResourcesNotPickedObjects.Add(gameObject);
					}
				}
			}
		}
	}

	// Token: 0x06005D82 RID: 23938 RVA: 0x001ACE80 File Offset: 0x001AB080
	public void HideMostValuableNotPickedResources()
	{
		for (int i = 0; i < this._mostValuableResourcesNotPickedObjects.Count; i++)
		{
			if (this._mostValuableResourcesNotPickedObjects[i] != null)
			{
				iTween.MoveTo(this._mostValuableResourcesNotPickedObjects[i], iTween.Hash(new object[]
				{
					"position",
					-Vector3.up * 0.1f,
					"islocal",
					true,
					"time",
					0.2f,
					"easetype",
					"easeOutCubic"
				}));
				iTween.ScaleTo(this._mostValuableResourcesNotPickedObjects[i], iTween.Hash(new object[]
				{
					"scale",
					Vector3.zero,
					"time",
					0.2f,
					"easetype",
					"easeOutCubic",
					"oncomplete",
					"DestroyGameObject",
					"oncompletetarget",
					base.gameObject,
					"oncompleteparams",
					this._mostValuableResourcesNotPickedObjects[i]
				}));
			}
		}
	}

	// Token: 0x06005D83 RID: 23939 RVA: 0x001ACFC8 File Offset: 0x001AB1C8
	private void DestroyGameObject(GameObject go)
	{
		UnityEngine.Object.Destroy(go);
	}

	// Token: 0x06005D84 RID: 23940 RVA: 0x001ACFD0 File Offset: 0x001AB1D0
	private void UpdateInfoLevelToNode(GameObject node, LevelData levelData)
	{
		Datanode datanode = node.GetComponent<Datanode>();
		bool flag = datanode != null;
		if (datanode == null)
		{
			datanode = node.AddComponent<Datanode>();
		}
		datanode.SetIdLevel(levelData.Id, !this.NodemapUnlocked);
		if (flag)
		{
			datanode.CheckIfOpen();
		}
		if (datanode)
		{
			Transform transform = datanode.transform.Find("ContainerTouch");
			if (transform)
			{
				Transform transform2 = transform;
				transform2.name += levelData.NodeId.ToString();
				UIButton component = transform.GetComponent<UIButton>();
				if (component.onClick.Count > 1)
				{
					component.onClick.RemoveAt(component.onClick.Count - 1);
				}
				component.onClick.Add(new EventDelegate(datanode, "LoadLevel"));
			}
			this.nodesNormalData[levelData.Id] = datanode;
			this.nodesNormalData[levelData.Id].SetCanTouch(new NodeMapController.canTouch(this.MoveOn));
		}
	}

	// Token: 0x06005D85 RID: 23941 RVA: 0x001AD0E4 File Offset: 0x001AB2E4
	public void ReloadNode(int levelId)
	{
		if (this.nodesNormalData.ContainsKey(levelId))
		{
			this.nodesNormalData[levelId].GetComponent<Datanode>().Reload();
		}
	}

	// Token: 0x06005D86 RID: 23942 RVA: 0x001AD110 File Offset: 0x001AB310
	private void UpdateInfoLevelToNodes()
	{
		this.nodesNormalData.Clear();
		Transform transform = this.currentNodeMap.transform.FindChild("ContainerNodes");
		if (transform != null)
		{
			Dictionary<int, LevelData> currentLevels = GameData.Instance.GetCurrentLevels();
			foreach (KeyValuePair<int, LevelData> keyValuePair in currentLevels)
			{
				Transform transform2 = transform.FindChild(keyValuePair.Value.NodeId.ToString());
				if (transform2 != null)
				{
					this.UpdateInfoLevelToNode(transform2.gameObject, keyValuePair.Value);
				}
				else
				{
					Debug.LogWarning("UpdateInfoLevelToNodes : could not find node with name " + keyValuePair.Value.NodeId);
				}
			}
		}
		else
		{
			Debug.LogError("NodeMapController : Could not find ContainerNodes");
		}
	}

	// Token: 0x06005D87 RID: 23943 RVA: 0x001AD214 File Offset: 0x001AB414
	public bool MoveOn()
	{
		return !this._moving;
	}

	// Token: 0x06005D88 RID: 23944 RVA: 0x001AD220 File Offset: 0x001AB420
	public bool MovingPlayer()
	{
		return this._moving;
	}

	// Token: 0x06005D89 RID: 23945 RVA: 0x001AD228 File Offset: 0x001AB428
	public void OnReloadDragon()
	{
		if (this.containerPlayer == null)
		{
			return;
		}
		for (int i = 0; i < this.containerPlayer.transform.GetChild(0).childCount; i++)
		{
			UnityEngine.Object.Destroy(this.containerPlayer.transform.GetChild(0).GetChild(i).gameObject);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).PrefabGUIName)) as GameObject;
		gameObject.GetComponent<SkinEffect>().LoadDefaultShader = true;
		gameObject.tag = "PlayerNodemap";
		gameObject.transform.parent = this.containerPlayer.transform.GetChild(0);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer2Dynamic);
		this._player = gameObject;
		PrefabReferenceComponent componentInChildren = gameObject.GetComponentInChildren<PrefabReferenceComponent>();
		if (componentInChildren != null)
		{
			componentInChildren.PrefabInstantiateEvent += this.LoadAnimator;
		}
	}

	// Token: 0x06005D8A RID: 23946 RVA: 0x001AD358 File Offset: 0x001AB558
	private void LoadAnimator()
	{
		if (this._player != null)
		{
			this._animator = this._player.GetComponentInChildren<Animator>();
		}
	}

	// Token: 0x06005D8B RID: 23947 RVA: 0x001AD388 File Offset: 0x001AB588
	private void CheckStartMovementDragonAnimation()
	{
		this.OnReloadDragon();
	}

	// Token: 0x06005D8C RID: 23948 RVA: 0x001AD390 File Offset: 0x001AB590
	private IEnumerator ThrowParticle(float time)
	{
		if (SharedDataDragon.Instance.IdLevelBonusUnlocked != -1 && this.nodesNormalData.ContainsKey(SharedDataDragon.Instance.IdLevelBonusUnlocked))
		{
			GameObject particle = UnityEngine.Object.Instantiate(Resources.Load("ParticleBonus"), this.nodesNormalData[SharedDataDragon.Instance.IdLevelBonusUnlocked].transform.position, Quaternion.identity) as GameObject;
			particle.transform.ChangeLayerAndChildrens(DLUIController.GUILayer2Dynamic);
			particle.transform.localScale /= 4f;
		}
		yield return new WaitForSeconds(time);
		this._moving = true;
		SharedDataDragon.Instance.IdLevelBonusUnlocked = -1;
		this.OnStartWalk();
		this.EnableArrows(false);
		if (this._animator != null)
		{
			this._animator.SetFloat("Speed", 1f);
		}
		yield break;
	}

	// Token: 0x06005D8D RID: 23949 RVA: 0x001AD3BC File Offset: 0x001AB5BC
	private void OnStartWalkDragon()
	{
		UIController.Instance.LockBackButton();
		UIController.Instance.EnableBlockScreen(true, PopUpNewWorld.isActive);
		UIController.Instance.LockCamera(true, false);
		UIController.Instance.ShowTopBlockScreen();
		if (SharedDataDragon.Instance.IdLevelBonusUnlocked != -1)
		{
			base.StartCoroutine(this.ThrowParticle(2f));
		}
		else
		{
			base.StartCoroutine(this.ThrowParticle(0f));
		}
	}

	// Token: 0x06005D8E RID: 23950 RVA: 0x001AD434 File Offset: 0x001AB634
	public void ExecuteCinematic(Action endCallback)
	{
		base.StartCoroutine(this.OnExecuteCinematic(endCallback));
	}

	// Token: 0x06005D8F RID: 23951 RVA: 0x001AD444 File Offset: 0x001AB644
	private void ShowEpisodeRewardsSelector(bool show, bool animate = false)
	{
		if (SharedDataDragon.Instance.nodeMapGUI != null)
		{
			SharedDataDragon.Instance.nodeMapGUI.ShowTreasuresPanel(show, animate);
		}
	}

	// Token: 0x06005D90 RID: 23952 RVA: 0x001AD478 File Offset: 0x001AB678
	private IEnumerator OnExecuteCinematic(Action endCallback)
	{
		NodeMapCameraEffects nmCE = Camera.main.GetComponent<NodeMapCameraEffects>();
		nmCE.SetZoom(1f);
		nmCE.FreezeCameraInCinematic();
		nmCE.transform.position = this._player.transform.position + Vector3.up;
		nmCE.LimitsCamera();
		UIController.Instance.ShowBlockScreen(false);
		yield return null;
		UserState.Instance.DisableCinematic(GameData.Instance.CurrentEpisodeId);
		GameObject gO = GameObject.Find("Container3DCage");
		GameObject dragonC = GameObject.Find("Container3DDragon");
		if (gO.transform.childCount > 0 && dragonC.transform.childCount > 0)
		{
			gO.transform.parent.GetComponentInChildren<UIPanel>().alpha = 0f;
			string borgborgPrefab = "CHR_BorgborgMesh_GUI";
			borgborgPrefab = ResourcesFolderPathHelper.GetFullPath(borgborgPrefab, ResourcesFolderPathHelper.ENEMY);
			GameObject boss = UnityEngine.Object.Instantiate(Resources.Load(borgborgPrefab), this._player.transform.position + Vector3.up, Quaternion.identity) as GameObject;
			boss.transform.SetParent(this._player.transform.parent);
			boss.transform.ChangeLayerAndChildrens(this._player.layer);
			boss.transform.Rotate(Vector3.up * 180f);
			boss.transform.localScale = Vector3.one * 0.5f;
			CoreographyBossNodeMap cBNM = boss.AddComponent<CoreographyBossNodeMap>();
			Transform cage = gO.transform.GetChild(0);
			Transform dragonCage = dragonC.transform.GetChild(0);
			cage.ChangeLayerAndChildrens(boss.layer);
			dragonCage.ChangeLayerAndChildrens(boss.layer);
			cage.SetParent(boss.transform);
			cage.localPosition = Vector3.forward * 50f - Vector3.up * 6f;
			dragonCage.SetParent(boss.transform);
			dragonCage.localPosition = Vector3.forward * 50.32f - Vector3.up * 5.76f;
			nmCE.SetBoss(boss);
			endCallback = (Action)Delegate.Combine(endCallback, new Action(delegate()
			{
				UIController.Instance.HideBlockScreen();
				UnityEngine.Object.Destroy(boss);
				this.ShowArrows(true, false);
				this.ShowEpisodeRewardsSelector(true, true);
			}));
			cBNM.Init(this._player.transform.position, gO.transform.position + Vector3.up * 0.2f, 10f, endCallback, this._player, cage.gameObject, delegate
			{
				cage.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
				cage.GetComponentInChildren<UIPanel>().alpha = 1f;
				cage.GetComponentInChildren<UIPanel>().transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2Dynamic"));
				dragonCage.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
				cage.SetParent(gO.transform);
				dragonCage.SetParent(cage.transform);
			});
		}
		else
		{
			endCallback();
		}
		yield break;
	}

	// Token: 0x06005D91 RID: 23953 RVA: 0x001AD4A4 File Offset: 0x001AB6A4
	public void StartWalkDragon()
	{
		if (UserState.Instance.IsCinematicActive(GameData.Instance.CurrentEpisodeId))
		{
			this.ExecuteCinematic(new Action(this.OnStartWalkDragon));
		}
		else
		{
			this.OnStartWalkDragon();
		}
	}

	// Token: 0x06005D92 RID: 23954 RVA: 0x001AD4E8 File Offset: 0x001AB6E8
	private int FromLevelIdToNodeId(int levelId, bool requirement)
	{
		LevelData levelData = GameData.Instance.GetLevelById(levelId);
		if (levelData == null)
		{
			Debug.LogError("NodeMapController : Level " + this._indexCurrentLevel + " not in game data");
			return -1;
		}
		if (requirement)
		{
			LevelData levelById = GameData.Instance.GetLevelById(levelData.lvlRequirement);
			if (levelById == null)
			{
				Debug.LogError("NodeMapController : Level " + levelData.lvlRequirement + " not in game data");
				return -1;
			}
			levelData = levelById;
		}
		return levelData.Id;
	}

	// Token: 0x06005D93 RID: 23955 RVA: 0x001AD570 File Offset: 0x001AB770
	private void UpdateStartPositionAndRotation()
	{
		int num = this.FromLevelIdToNodeId(this._indexCurrentLevel, SharedDataDragon.Instance.HasMoveOn);
		if (!this.nodesNormalData.ContainsKey(num))
		{
			Debug.LogError("NodeMapController : Node " + num + " not found");
			return;
		}
		this.containerPlayer.transform.position = this.GetNode(num).position;
		this.containerPlayer.transform.GetChild(0).rotation = this.GetNode(num).rotation;
		GameObject gameObject = this.nodesNormalData[num].gameObject;
		ProxyPadController.Instance.PadNavigation.SetDragonFocus(gameObject.GetComponentInChildren<UIButton>().gameObject);
	}

	// Token: 0x06005D94 RID: 23956 RVA: 0x001AD62C File Offset: 0x001AB82C
	private Transform GetNode(int levelId)
	{
		return this.GetNodeTransform(levelId);
	}

	// Token: 0x06005D95 RID: 23957 RVA: 0x001AD638 File Offset: 0x001AB838
	private Transform GetNodeTransform(int levelId)
	{
		return this.GetNodeTransform(this.nodesNormalData[levelId].transform);
	}

	// Token: 0x06005D96 RID: 23958 RVA: 0x001AD654 File Offset: 0x001AB854
	private Transform GetNodeTransform(Transform nodeTransform)
	{
		return nodeTransform.FindChild("ContainerPlayer3D");
	}

	// Token: 0x06005D97 RID: 23959 RVA: 0x001AD664 File Offset: 0x001AB864
	private Transform GetNodePath(int levelId)
	{
		return this.GetNodePath(this.nodesNormalData[levelId].transform);
	}

	// Token: 0x06005D98 RID: 23960 RVA: 0x001AD680 File Offset: 0x001AB880
	private Transform GetNodePath(Transform nodeTransform)
	{
		return nodeTransform.FindChild("Path");
	}

	// Token: 0x06005D99 RID: 23961 RVA: 0x001AD690 File Offset: 0x001AB890
	private Transform GetNodePoint(Transform root, int index)
	{
		return root.GetChild(index);
	}

	// Token: 0x06005D9A RID: 23962 RVA: 0x001AD69C File Offset: 0x001AB89C
	private void OnStartWalk()
	{
		int num = 0;
		int levelId = this.FromLevelIdToNodeId(this._indexCurrentLevel, false);
		int levelId2 = this.FromLevelIdToNodeId(this._indexCurrentLevel, true);
		this.containerPlayer.transform.position = this.GetNode(levelId2).position;
		Transform nodePath = this.GetNodePath(levelId);
		iTween.RotateTo(this.containerPlayer.transform.GetChild(0).gameObject, iTween.Hash(new object[]
		{
			"rotation",
			this.GetNodePoint(nodePath, num).rotation.eulerAngles,
			"time",
			0.5f,
			"easetype",
			"linear"
		}));
		iTween.MoveTo(this.containerPlayer, iTween.Hash(new object[]
		{
			"position",
			this.GetNodePoint(nodePath, num).position,
			"time",
			0.5f,
			"easetype",
			"linear",
			"oncomplete",
			"NextPoint",
			"oncompletetarget",
			base.gameObject,
			"oncompleteparams",
			num + 1
		}));
	}

	// Token: 0x06005D9B RID: 23963 RVA: 0x001AD7F0 File Offset: 0x001AB9F0
	private void NextPoint(int indexPoint)
	{
		int levelId = this.FromLevelIdToNodeId(this._indexCurrentLevel, false);
		Transform nodePath = this.GetNodePath(levelId);
		bool flag = nodePath.childCount == indexPoint;
		if (flag)
		{
			iTween.RotateTo(this.containerPlayer.transform.GetChild(0).gameObject, iTween.Hash(new object[]
			{
				"rotation",
				this.GetNode(levelId).rotation.eulerAngles,
				"time",
				0.5f,
				"easetype",
				"linear"
			}));
			iTween.MoveTo(this.containerPlayer, iTween.Hash(new object[]
			{
				"position",
				this.GetNode(levelId).position,
				"time",
				0.5f,
				"easetype",
				"linear",
				"oncomplete",
				"EndWalk",
				"oncompletetarget",
				base.gameObject
			}));
		}
		else
		{
			iTween.RotateTo(this.containerPlayer.transform.GetChild(0).gameObject, iTween.Hash(new object[]
			{
				"rotation",
				this.GetNodePoint(nodePath, indexPoint).rotation.eulerAngles,
				"time",
				0.5f,
				"easetype",
				"linear"
			}));
			iTween.MoveTo(this.containerPlayer, iTween.Hash(new object[]
			{
				"position",
				this.GetNodePoint(nodePath, indexPoint).position,
				"time",
				0.5f,
				"easetype",
				"linear",
				"oncomplete",
				"NextPoint",
				"oncompletetarget",
				base.gameObject,
				"oncompleteparams",
				++indexPoint
			}));
		}
	}

	// Token: 0x06005D9C RID: 23964 RVA: 0x001ADA18 File Offset: 0x001ABC18
	private void OpenPopUpAfterWalk(bool showPopUpNextLevel)
	{
		if (showPopUpNextLevel)
		{
			NodeMapCameraEffects component = Camera.main.GetComponent<NodeMapCameraEffects>();
			component.OpenedPlay();
			SharedDataDragon.Instance.nodeMapPopUpController.ShowPopUpPlayAfterEvent(this._indexCurrentLevel);
		}
	}

	// Token: 0x06005D9D RID: 23965 RVA: 0x001ADA54 File Offset: 0x001ABC54
	private IEnumerator DisableScreenBlocked()
	{
		yield return new WaitForSeconds(0.3f);
		if (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			UIController.Instance.HideTopBlockScreen();
		}
		yield break;
	}

	// Token: 0x06005D9E RID: 23966 RVA: 0x001ADA68 File Offset: 0x001ABC68
	private void EnableArrows(bool enable)
	{
	}

	// Token: 0x06005D9F RID: 23967 RVA: 0x001ADA6C File Offset: 0x001ABC6C
	private void ShowArrows(bool enable, bool animated = false)
	{
		if (this.containerArrows != null)
		{
			Transform transform = this.containerArrows.transform;
			for (int i = 0; i < transform.childCount; i++)
			{
				if (enable)
				{
					transform.GetChild(i).GetComponent<Arrow>().Reload();
					transform.GetChild(i).GetComponent<Arrow>().Enable(animated);
				}
				else
				{
					transform.GetChild(i).GetComponent<Arrow>().Disable(animated);
				}
			}
		}
	}

	// Token: 0x06005DA0 RID: 23968 RVA: 0x001ADAF0 File Offset: 0x001ABCF0
	private void EndWalk()
	{
		if (!PopUpNewWorld.isActive && !NodemapScenesController.Instance.AutoShownPopup)
		{
			UIController.Instance.EnableBlockScreen(false, false);
			UIController.Instance.UnlockCamera(false);
			UIController.Instance.UnLockBackButton();
		}
		base.StartCoroutine(this.DisableScreenBlocked());
		this._moving = false;
		SharedDataDragon.Instance.HasMoveOn = false;
		this.EnableArrows(this.NodemapUnlocked && !this.NodeMapCompleted);
		bool showPopUpNextLevel = true;
		if (NodeMapHelper.IsNormalNode(GameData.Instance.GameMode, this._indexCurrentLevel))
		{
			showPopUpNextLevel = false;
		}
		if (!PopUpNewWorld.isActive)
		{
			this.OpenPopUpAfterWalk(showPopUpNextLevel);
		}
		if (this._animator != null)
		{
			this._animator.SetFloat("Speed", 0f);
		}
	}

	// Token: 0x06005DA1 RID: 23969 RVA: 0x001ADBC8 File Offset: 0x001ABDC8
	public GameObject GetTargetAuxiliarArrow(Arrow.TypeArrow type)
	{
		int maxNormalLevel = NodeMapHelper.GetMaxNormalLevel();
		if (this.nodesNormalData != null && this.nodesNormalData.ContainsKey(maxNormalLevel) && this.nodesNormalData[maxNormalLevel] != null && this.nodesNormalData[maxNormalLevel].gameObject != null)
		{
			return this.nodesNormalData[maxNormalLevel].gameObject;
		}
		return null;
	}

	// Token: 0x06005DA2 RID: 23970 RVA: 0x001ADC40 File Offset: 0x001ABE40
	public void CheckUnlockedDragon()
	{
		for (int i = 0; i < this.treasures.Count; i++)
		{
			GameObject gameObject = this.treasures[i];
			ContainerBlockedDragon component = gameObject.GetComponent<ContainerBlockedDragon>();
			if (component)
			{
				int iddragonUnlocked = component.IDDragonUnlocked;
				if (UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(iddragonUnlocked)))
				{
					UnityEngine.Object.Destroy(component.gameObject);
				}
			}
		}
	}

	// Token: 0x06005DA3 RID: 23971 RVA: 0x001ADCB4 File Offset: 0x001ABEB4
	public int GetClickedLevel()
	{
		if (NodeMapHelper.OverrideCurrentLevel != -1)
		{
			return NodeMapHelper.OverrideCurrentLevel;
		}
		int result = 1;
		GameObject gameObject = this.nodeClicked;
		if (gameObject != null)
		{
			Datanode component = gameObject.GetComponent<Datanode>();
			if (component != null)
			{
				result = component.GetCurrentLevel();
			}
			return result;
		}
		return this._indexCurrentLevel;
	}

	// Token: 0x06005DA4 RID: 23972 RVA: 0x001ADD10 File Offset: 0x001ABF10
	public void SetCurrentLevel(int idLevel)
	{
		this._indexCurrentLevel = idLevel;
		this.nodeClicked = null;
	}

	// Token: 0x04004E35 RID: 20021
	public GameObject nodemapContainer;

	// Token: 0x04004E36 RID: 20022
	public GameObject containerPlayer;

	// Token: 0x04004E37 RID: 20023
	public GameObject nodeClicked;

	// Token: 0x04004E38 RID: 20024
	public GameObject containerArrows;

	// Token: 0x04004E39 RID: 20025
	public Dictionary<int, Datanode> nodesNormalData = new Dictionary<int, Datanode>();

	// Token: 0x04004E3A RID: 20026
	public List<GameObject> treasures = new List<GameObject>();

	// Token: 0x04004E3B RID: 20027
	private GameObject currentNodeMap;

	// Token: 0x04004E3C RID: 20028
	private int _indexCurrentLevel;

	// Token: 0x04004E3D RID: 20029
	private bool _moving;

	// Token: 0x04004E3E RID: 20030
	private Animator _animator;

	// Token: 0x04004E3F RID: 20031
	private Vector3 _dragonMapPosition;

	// Token: 0x04004E40 RID: 20032
	private GameObject _player;

	// Token: 0x04004E41 RID: 20033
	private Dictionary<int, GameResourcesManager.ResourceType> _mostValuableResourcesNotPicked;

	// Token: 0x04004E42 RID: 20034
	private List<GameObject> _mostValuableResourcesNotPickedObjects = new List<GameObject>();

	// Token: 0x04004E43 RID: 20035
	private List<GameObject> _aFriendNodes;

	// Token: 0x02000E9A RID: 3738
	// (Invoke) Token: 0x06007026 RID: 28710
	public delegate bool canTouch();
}
