using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C08 RID: 3080
public class NetworkGUIPlayerLobby : MonoBehaviour
{
	// Token: 0x17000B13 RID: 2835
	// (get) Token: 0x06005C26 RID: 23590 RVA: 0x001A32EC File Offset: 0x001A14EC
	// (set) Token: 0x06005C27 RID: 23591 RVA: 0x001A32F4 File Offset: 0x001A14F4
	public PhotonPlayer Player { get; private set; }

	// Token: 0x06005C28 RID: 23592 RVA: 0x001A3300 File Offset: 0x001A1500
	public void OnEnable()
	{
		this.SetWaiting();
	}

	// Token: 0x06005C29 RID: 23593 RVA: 0x001A3308 File Offset: 0x001A1508
	public void SetWaiting()
	{
		if (this.Dragon != null || this.Player == null)
		{
			this.PlayerName.gameObject.SetActive(true);
			this.PlayerName2.gameObject.SetActive(false);
			this.badge.SetActive(false);
			this.dragonRulet.gameObject.SetActive(this.teamScreen == MatchMakingBuildTeamScreen.QUICK);
			if (this.teamScreen == MatchMakingBuildTeamScreen.QUICK)
			{
				this.PlayerName.SetKey("tid_mp_waiting_players", false);
			}
			else
			{
				this.PlayerName.SetKey("tid_mp_waiting", false);
			}
			this.Player = null;
			if (this.Dragon != null)
			{
				UnityEngine.Object.Destroy(this.Dragon);
			}
			if (this.LevelSprite != null)
			{
				this.LevelSprite.gameObject.SetActive(false);
			}
			this.Dragon = null;
		}
	}

	// Token: 0x06005C2A RID: 23594 RVA: 0x001A33F8 File Offset: 0x001A15F8
	public void SetDragon(int dragonId, int skinId, string botName, int dragonLevel, PhotonPlayer player)
	{
		if (this.Dragon != null)
		{
			return;
		}
		this.PlayerName.gameObject.SetActive(false);
		this.PlayerName2.gameObject.SetActive(true);
		this.badge.SetActive(true);
		this.dragonRulet.gameObject.SetActive(false);
		this.PlayerName2.color = Color.white;
		if (player == PhotonNetwork.player)
		{
			this.PlayerName2.SetText(HttpConnectionManager.Instance.GetUserName(), false);
			this.PlayerName2.color = Color.yellow;
		}
		else if (player != null)
		{
			this.PlayerName2.SetText(player.name, false);
		}
		else
		{
			this.PlayerName2.SetText(botName, false);
		}
		if (this.LevelSprite != null)
		{
			this.LevelSprite.gameObject.SetActive(true);
		}
		if (this.LevelLabel != null)
		{
			this.LevelLabel.SetText(dragonLevel.ToString(), false);
		}
		this.SpawnParticle = (UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn_small")) as GameObject);
		this.SpawnParticle.transform.parent = this.DragonContainer.transform;
		this.SpawnParticle.transform.localPosition = Vector3.zero;
		this.SpawnParticle.transform.localScale = Vector3.one;
		this.SpawnParticle.transform.ChangeLayerAndChildrens((this.teamScreen != MatchMakingBuildTeamScreen.QUICK) ? DLUIController.GUILayer2 : LayerMask.NameToLayer("UI"));
		UnityEngine.Object.Destroy(this.SpawnParticle, 5f);
		DragonPrefabReferenceHelper.SetupDragonAndSkin(ref dragonId, ref skinId);
		this.Dragon = (UnityEngine.Object.Instantiate(Resources.Load(GameData.Instance.GetDragonById(dragonId).PrefabGUIName)) as GameObject);
		this.Dragon.transform.parent = this.DragonContainer.transform;
		this.Dragon.transform.localPosition = Vector3.zero;
		this.Dragon.transform.localRotation = Quaternion.Euler(Vector3.up * ((this.lookDirection != MatchMakingDragonLook.Left) ? -121f : 121f));
		this.Dragon.transform.localScale = Vector3.one * 100f;
		this.Dragon.transform.ChangeLayerAndChildrens((this.teamScreen != MatchMakingBuildTeamScreen.QUICK) ? DLUIController.GUILayer2 : LayerMask.NameToLayer("UI"));
		if (this.PlayerShadow != null)
		{
			this.PlayerShadow.gameObject.SetActive(true);
		}
		SkinEffect component = this.Dragon.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			component.ApplySkin(dragonId, skinId, 1);
			if (this.LoadingSprite != null && !component.IsAssetLoaded)
			{
				this.LoadingSprite.SetActive(true);
				component.AssetLoadedEvent += this.SkinLoaded;
			}
		}
		MasterAudio.PlaySoundAndForget("UIMatchmakingDragonAppear", 1f, null, 0f, null);
		this.Player = player;
	}

	// Token: 0x06005C2B RID: 23595 RVA: 0x001A373C File Offset: 0x001A193C
	private void SkinLoaded()
	{
		if (this.LoadingSprite != null)
		{
			this.LoadingSprite.SetActive(false);
		}
	}

	// Token: 0x06005C2C RID: 23596 RVA: 0x001A375C File Offset: 0x001A195C
	private void OnDisable()
	{
		UnityEngine.Object.Destroy(this.SpawnParticle);
	}

	// Token: 0x04004CDA RID: 19674
	public MatchMakingDragonLook lookDirection;

	// Token: 0x04004CDB RID: 19675
	public MatchMakingBuildTeamScreen teamScreen;

	// Token: 0x04004CDC RID: 19676
	public UISprite dragonRulet;

	// Token: 0x04004CDD RID: 19677
	public UILabel PlayerName;

	// Token: 0x04004CDE RID: 19678
	public GameObject DragonContainer;

	// Token: 0x04004CDF RID: 19679
	public GameObject LoadingSprite;

	// Token: 0x04004CE0 RID: 19680
	public GameObject badge;

	// Token: 0x04004CE1 RID: 19681
	public UISprite LevelSprite;

	// Token: 0x04004CE2 RID: 19682
	public UILabel LevelLabel;

	// Token: 0x04004CE3 RID: 19683
	public UILabel PlayerName2;

	// Token: 0x04004CE4 RID: 19684
	public UISprite PlayerShadow;

	// Token: 0x04004CE5 RID: 19685
	private GameObject Dragon;

	// Token: 0x04004CE6 RID: 19686
	private GameObject SpawnParticle;
}
