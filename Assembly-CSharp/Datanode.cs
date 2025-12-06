using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C28 RID: 3112
public class Datanode : MonoBehaviour
{
	// Token: 0x06005D12 RID: 23826 RVA: 0x001A9DC8 File Offset: 0x001A7FC8
	private void Start()
	{
		this.Init();
	}

	// Token: 0x06005D13 RID: 23827 RVA: 0x001A9DD0 File Offset: 0x001A7FD0
	private void OnDisable()
	{
		if (this._friendPortrait != null)
		{
			UnityEngine.Object.Destroy(this._friendPortrait.gameObject);
			this._friendPortrait = null;
		}
		if (this._bossTipNodemap != null)
		{
			UnityEngine.Object.Destroy(this._bossTipNodemap);
		}
	}

	// Token: 0x06005D14 RID: 23828 RVA: 0x001A9E24 File Offset: 0x001A8024
	public void ChangeColor(LevelUserState levelUser)
	{
		if (levelUser.IsComplete)
		{
			LevelData levelById = GameData.Instance.GetLevelById(this._idLevel);
			if (levelById != null)
			{
				if (levelById.LevelGameType == LevelData.GameType.BOSS)
				{
					base.GetComponent<UISprite>().spriteName = "gr-node-red";
				}
				else
				{
					base.GetComponent<UISprite>().spriteName = "gr-node-green-activated";
				}
			}
			else
			{
				base.GetComponent<UISprite>().spriteName = "gr-node-green-activated";
			}
		}
		else if (levelUser.IsUnlocked)
		{
			base.GetComponent<UISprite>().spriteName = "gr-node";
		}
	}

	// Token: 0x06005D15 RID: 23829 RVA: 0x001A9EBC File Offset: 0x001A80BC
	public void ChangeColorBossNode(LevelUserState levelUser)
	{
		if (GameData.Instance.UseDefeatBossFeature() && NodeMapHelper.IsBossNode(GameData.Instance.GameMode, this._idLevel))
		{
			if (levelUser.IsComplete)
			{
				LevelData levelById = GameData.Instance.GetLevelById(this._idLevel);
				if (levelById != null && NodeMapHelper.IsBossNode(GameData.Instance.GameMode, this._idLevel))
				{
					base.GetComponent<UISprite>().spriteName = "gr-node-red";
				}
			}
			else if (levelUser.IsUnlocked)
			{
				base.GetComponent<UISprite>().spriteName = "gr-node-yellow-locked";
				this.ShowBackNode();
			}
			else
			{
				base.GetComponent<UISprite>().spriteName = "gr-node-grey-locked";
				this.ShowBackNode();
			}
		}
	}

	// Token: 0x06005D16 RID: 23830 RVA: 0x001A9F80 File Offset: 0x001A8180
	private void ShowBackNode()
	{
		this._locker = (UnityEngine.Object.Instantiate(Resources.Load("NodeMaps/BaseNode")) as GameObject);
		this._locker.transform.SetParent(base.transform.parent);
		this._locker.GetComponent<UISprite>().depth = base.GetComponent<UISprite>().depth - 1;
		this._locker.transform.position = base.transform.position;
		this._locker.transform.localPosition -= Vector3.up * 3f;
		this._locker.transform.localScale = Vector3.one;
		this._locker.layer = base.gameObject.layer;
	}

	// Token: 0x06005D17 RID: 23831 RVA: 0x001AA050 File Offset: 0x001A8250
	public void UnlockedLevel()
	{
		this._isNodeOpened = true;
	}

	// Token: 0x06005D18 RID: 23832 RVA: 0x001AA05C File Offset: 0x001A825C
	public void LoadLevel()
	{
		if (!this._nodemapBlocked && this._isNodeOpened && this._canTouch())
		{
			MasterAudio.PlaySoundAndForget("UIMapNodeButton", 1f, null, 0f, null);
			SharedDataDragon.Instance.nodeMapController.nodeClicked = base.gameObject;
			this.LoadPopUpStart();
		}
	}

	// Token: 0x06005D19 RID: 23833 RVA: 0x001AA0C8 File Offset: 0x001A82C8
	private void Init()
	{
		Transform transform = base.transform.FindChild("ContainerTouch");
		if (transform && transform.GetComponent<Collider>())
		{
			transform.GetComponent<BoxCollider>().size *= 1.5f;
		}
		this.CheckIfOpen();
	}

	// Token: 0x06005D1A RID: 23834 RVA: 0x001AA124 File Offset: 0x001A8324
	private void LoadPopUpStart()
	{
		LevelData levelById = GameData.Instance.GetLevelById(this._idLevel);
		if (levelById.CanBeLoadedByVersion())
		{
			SharedDataDragon.Instance.nodeMapPopUpController.clickLoadNodeLevel(this._idLevel);
		}
		else
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowUpgradeLevelPopup();
		}
	}

	// Token: 0x06005D1B RID: 23835 RVA: 0x001AA178 File Offset: 0x001A8378
	public void SetIdLevel(int idLevel, bool nodemapBlocked)
	{
		this._idLevel = idLevel;
		this._nodemapBlocked = nodemapBlocked;
	}

	// Token: 0x06005D1C RID: 23836 RVA: 0x001AA188 File Offset: 0x001A8388
	public bool NodeIsOpen()
	{
		return this._isNodeOpened;
	}

	// Token: 0x06005D1D RID: 23837 RVA: 0x001AA190 File Offset: 0x001A8390
	public void SetCanTouch(NodeMapController.canTouch canTouch)
	{
		this._canTouch = canTouch;
	}

	// Token: 0x06005D1E RID: 23838 RVA: 0x001AA19C File Offset: 0x001A839C
	public int GetCurrentLevel()
	{
		return this._idLevel;
	}

	// Token: 0x06005D1F RID: 23839 RVA: 0x001AA1A4 File Offset: 0x001A83A4
	public int GetCurrentLevelLabel()
	{
		UILabel componentInChildren = base.GetComponentInChildren<UILabel>();
		if (componentInChildren != null)
		{
			return int.Parse(componentInChildren.text);
		}
		return 0;
	}

	// Token: 0x06005D20 RID: 23840 RVA: 0x001AA1D4 File Offset: 0x001A83D4
	public void CheckIfOpen()
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(this._idLevel);
		if (levelUserStateById == null)
		{
			return;
		}
		this._isNodeOpened = !levelUserStateById.IsLocked;
		if (this._isNodeOpened && !this._nodemapBlocked)
		{
			this.ChangeColor(levelUserStateById);
		}
		if (!levelUserStateById.IsUnlocked)
		{
			this.DrawPath();
		}
		this.DrawLocker();
		this.ChangeColorBossNode(levelUserStateById);
		this.DrawBossTip();
		this.DrawElement3D();
	}

	// Token: 0x06005D21 RID: 23841 RVA: 0x001AA250 File Offset: 0x001A8450
	protected void DrawPath()
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(this._idLevel);
		if (levelUserStateById.IsComplete)
		{
			PathSpriteReference componentInChildren = base.GetComponentInChildren<PathSpriteReference>();
			if (componentInChildren != null)
			{
				if (UserState.Instance.IsCompletedLevelAnimationRequired(this._idLevel))
				{
					UserState.Instance.ProcessNextLevelUnlocked();
					componentInChildren.AnimatePath();
				}
				else
				{
					componentInChildren.DrawPath();
				}
			}
		}
	}

	// Token: 0x06005D22 RID: 23842 RVA: 0x001AA2BC File Offset: 0x001A84BC
	protected void DrawLocker()
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(this._idLevel);
		if (levelUserStateById == null)
		{
			return;
		}
		if (NodeMapHelper.IsRequiredToSpendKeys(this._idLevel))
		{
			if (levelUserStateById.IsUnlocked)
			{
				base.GetComponent<UISprite>().spriteName = "gr-node-yellow-locked";
			}
			else
			{
				base.GetComponent<UISprite>().spriteName = "gr-node-grey-locked";
			}
			this.ShowBackNode();
		}
	}

	// Token: 0x06005D23 RID: 23843 RVA: 0x001AA328 File Offset: 0x001A8528
	public void DrawElement3D()
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(this._idLevel);
		if (levelUserStateById == null || levelUserStateById.IsComplete)
		{
			return;
		}
		LevelData levelById = GameData.Instance.GetLevelById(this._idLevel);
		if (levelById == null || levelById.Elements3D.Count == 0)
		{
			return;
		}
		Transform transform = base.transform.FindChild("Container3D");
		if (transform != null)
		{
			if (transform.childCount == 0)
			{
				string text = levelById.Elements3D[0];
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				this.InstantiateElement3D(transform, text);
			}
			else
			{
				for (int i = 0; i < transform.childCount; i++)
				{
					Transform child = transform.GetChild(i);
					if (!(child == null) && child.childCount == 0)
					{
						string text2 = (levelById.Elements3D.Count <= i) ? null : levelById.Elements3D[i];
						if (!string.IsNullOrEmpty(text2))
						{
							if (i == 0)
							{
								text2 = ResourcesFolderPathHelper.GetFullPath(text2, ResourcesFolderPathHelper.ENEMY);
							}
							GameObject gameObject = this.InstantiateElement3D(child, text2);
							if (child.name.Contains("Cage") && GameData.Instance.GetDragonToUnlockInGameMode(GameData.Instance.GameMode, -1, true) && GameData.Instance.HasDragonToUnlockInCampaign(GameData.Instance.GetCurrentCampaign()) && GameData.Instance.GetGlobalByKey("show_introduction", "0") != null && GameData.Instance.GetGlobalByKey("show_introduction", "0").AsBool && !this._panel)
							{
								GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load("DialogNodeMapCage")) as GameObject;
								this._panel = new GameObject("Panel");
								UIPanel uipanel = this._panel.AddComponent<UIPanel>();
								uipanel.depth = 42;
								this._panel.transform.SetParent(gameObject.transform);
								this._panel.transform.localPosition = Vector3.zero;
								this._panel.transform.localScale = Vector3.one;
								gameObject2.transform.SetParent(this._panel.transform);
								gameObject2.transform.localPosition = Vector3.zero;
								gameObject2.transform.localScale = Vector3.one;
								gameObject2.transform.position = child.transform.position + Vector3.up * 0.1f - Vector3.forward * 0.25f;
								gameObject2.transform.localScale = Vector3.one;
								this._panel.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2Dynamic"));
								gameObject2.GetComponentInChildren<UILabel>().SetKey("tid_nodemap_dragon_in_cage", false);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06005D24 RID: 23844 RVA: 0x001AA630 File Offset: 0x001A8830
	public void DrawBossTip()
	{
		if (GameData.Instance.UseDefeatBossFeature() && NodeMapHelper.IsBossNode(GameData.Instance.GameMode, this._idLevel))
		{
			CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
			if (!currentCampaign.BossUnlocked)
			{
				Transform transform = base.transform.FindChild("Container3DResourceTip");
				if (transform != null)
				{
					this._bossTipNodemap = (UnityEngine.Object.Instantiate(Resources.Load("BossTipNodemap")) as GameObject);
					if (this._bossTipNodemap != null)
					{
						this._bossTipNodemap.transform.parent = transform.transform;
						this._bossTipNodemap.transform.localPosition = Vector3.zero;
						this._bossTipNodemap.transform.localScale = Vector3.one * 0.8f;
						NodemapBossTip component = this._bossTipNodemap.GetComponent<NodemapBossTip>();
						if (component != null)
						{
							component.Initialize(this._idLevel);
						}
					}
				}
			}
			else if (this._bossTipNodemap != null)
			{
				UnityEngine.Object.Destroy(this._bossTipNodemap);
			}
		}
	}

	// Token: 0x06005D25 RID: 23845 RVA: 0x001AA754 File Offset: 0x001A8954
	public bool CanShowMostValuableNotPickedResource()
	{
		LevelData levelById = GameData.Instance.GetLevelById(this._idLevel);
		if (levelById == null)
		{
			return false;
		}
		if (levelById.LevelGameType == LevelData.GameType.BOSS || levelById.LevelGameType == LevelData.GameType.REWARD)
		{
			LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(this._idLevel);
			return levelUserStateById != null && levelUserStateById.IsComplete;
		}
		return true;
	}

	// Token: 0x06005D26 RID: 23846 RVA: 0x001AA7B8 File Offset: 0x001A89B8
	public GameObject ShowMostValuableNotPickedResource(GameResourcesManager.ResourceType type)
	{
		GameObject result = null;
		Transform transform = base.transform.FindChild("Container3DResource");
		if (transform != null)
		{
			result = this.InstantiateElement3DMovingFromNode(transform, GameResourcesManager.GetUIPrefab(type, 0), Vector3.forward * 1f + Vector3.up * 1f, 0.1f, true, true);
		}
		return result;
	}

	// Token: 0x06005D27 RID: 23847 RVA: 0x001AA820 File Offset: 0x001A8A20
	private GameObject InstantiateElement3D(Transform parentTransform, string prefabName)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(prefabName)) as GameObject;
		if (gameObject.name.Contains("Dragon"))
		{
			SkinEffect componentInChildren = gameObject.GetComponentInChildren<SkinEffect>();
			if (componentInChildren)
			{
				componentInChildren.LoadDefaultShader = true;
			}
		}
		if (gameObject != null)
		{
			gameObject.transform.parent = parentTransform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer2Dynamic);
		}
		return gameObject;
	}

	// Token: 0x06005D28 RID: 23848 RVA: 0x001AA8C8 File Offset: 0x001A8AC8
	private GameObject InstantiateElement3DMovingFromNode(Transform parentTransform, string prefabName, Vector3 offset, float scale, bool addRotation = false, bool originalRotation = true)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(prefabName)) as GameObject;
		if (gameObject != null)
		{
			gameObject.transform.parent = parentTransform;
			gameObject.transform.localPosition = Vector3.zero + Vector3.forward * 1f;
			if (!originalRotation)
			{
				gameObject.transform.localRotation = Quaternion.identity;
			}
			gameObject.transform.localScale = Vector3.one * scale;
			gameObject.transform.ChangeLayerAndChildrens(parentTransform.gameObject.layer);
			if (addRotation)
			{
				RotateCollectable rotateCollectable = gameObject.AddComponent<RotateCollectable>();
				if (rotateCollectable != null)
				{
					rotateCollectable.AngularSpeed = 60f;
				}
			}
			iTween.MoveTo(gameObject, iTween.Hash(new object[]
			{
				"position",
				Vector3.zero + offset,
				"islocal",
				true,
				"time",
				0.2f,
				"easetype",
				"easeOutCubic"
			}));
			iTween.ScaleTo(gameObject, iTween.Hash(new object[]
			{
				"scale",
				Vector3.one,
				"time",
				0.2f,
				"easetype",
				"easeOutCubic"
			}));
		}
		return gameObject;
	}

	// Token: 0x06005D29 RID: 23849 RVA: 0x001AAA3C File Offset: 0x001A8C3C
	public virtual void Reload()
	{
		if (!NodeMapHelper.IsRequiredToSpendKeys(this._idLevel))
		{
			base.GetComponent<UISprite>().spriteName = "gr-node";
			if (this._locker)
			{
				UnityEngine.Object.Destroy(this._locker);
			}
		}
	}

	// Token: 0x06005D2A RID: 23850 RVA: 0x001AAA7C File Offset: 0x001A8C7C
	public bool AddFriendInNode(UserState.SocialFriend friend)
	{
		if (!friend.isFake() && this._friendPortrait != null)
		{
			UnityEngine.Object.Destroy(this._friendPortrait.gameObject);
			this._friendPortrait = null;
		}
		if (this._friendPortrait == null)
		{
			this._friendPortrait = ((GameObject)UnityEngine.Object.Instantiate(Resources.Load("FriendPortrait"))).GetComponent<FriendPortrait>();
			this._friendPortrait.name = "FriendPortrait" + friend.name;
			this._friendPortrait.transform.parent = base.transform;
			this._friendPortrait.transform.localScale = Vector3.one;
			this._friendPortrait.transform.position = base.transform.position + Vector3.right * 0.05f;
			this._friendPortrait.SetFriend(friend);
			return true;
		}
		return false;
	}

	// Token: 0x04004DED RID: 19949
	private const float kScaleNode = 1.4f;

	// Token: 0x04004DEE RID: 19950
	protected const string nameBackgroundNode = "BackgroundNode";

	// Token: 0x04004DEF RID: 19951
	protected const string labelNode = "LabelNode";

	// Token: 0x04004DF0 RID: 19952
	protected const string labelContainerStar = "ContainerStars";

	// Token: 0x04004DF1 RID: 19953
	protected int _idLevel = -1;

	// Token: 0x04004DF2 RID: 19954
	protected bool _nodemapBlocked;

	// Token: 0x04004DF3 RID: 19955
	protected NodeMapController.canTouch _canTouch;

	// Token: 0x04004DF4 RID: 19956
	protected bool _isNodeOpened;

	// Token: 0x04004DF5 RID: 19957
	protected GameObject _locker;

	// Token: 0x04004DF6 RID: 19958
	private GameObject _panel;

	// Token: 0x04004DF7 RID: 19959
	private GameObject _bossTipNodemap;

	// Token: 0x04004DF8 RID: 19960
	protected FriendPortrait _friendPortrait;
}
