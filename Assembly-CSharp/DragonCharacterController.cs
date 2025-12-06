using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009B7 RID: 2487
[RequireComponent(typeof(DragonCollisionController))]
[RequireComponent(typeof(LifePlayer))]
[RequireComponent(typeof(DragonGamePlayController))]
[RequireComponent(typeof(DragonComboController))]
[RequireComponent(typeof(DragonInputsController))]
[RequireComponent(typeof(PowerUpsDragonController))]
public class DragonCharacterController : MonoBehaviour
{
	// Token: 0x170008A4 RID: 2212
	// (get) Token: 0x060048D0 RID: 18640 RVA: 0x00142018 File Offset: 0x00140218
	public PowerUpsDragonController PowerUpDragonController
	{
		get
		{
			return this._powerUpDragonController;
		}
	}

	// Token: 0x170008A5 RID: 2213
	// (get) Token: 0x060048D1 RID: 18641 RVA: 0x00142020 File Offset: 0x00140220
	public DragonInputsController DragonInputsController
	{
		get
		{
			return this._dragonInputsController;
		}
	}

	// Token: 0x170008A6 RID: 2214
	// (get) Token: 0x060048D2 RID: 18642 RVA: 0x00142028 File Offset: 0x00140228
	public PhotonView DragonPhotonView
	{
		get
		{
			return this._dragonPhotonView;
		}
	}

	// Token: 0x170008A7 RID: 2215
	// (get) Token: 0x060048D3 RID: 18643 RVA: 0x00142030 File Offset: 0x00140230
	public DragonComboController DragonComboController
	{
		get
		{
			return this._dragonComboController;
		}
	}

	// Token: 0x170008A8 RID: 2216
	// (get) Token: 0x060048D4 RID: 18644 RVA: 0x00142038 File Offset: 0x00140238
	public DragonCollisionController DragonCollisionController
	{
		get
		{
			return this._dragonCollisionController;
		}
	}

	// Token: 0x170008A9 RID: 2217
	// (get) Token: 0x060048D5 RID: 18645 RVA: 0x00142040 File Offset: 0x00140240
	public DragonGamePlayController DragonGamePlayController
	{
		get
		{
			return this._dragonGamePlayController;
		}
	}

	// Token: 0x170008AA RID: 2218
	// (get) Token: 0x060048D6 RID: 18646 RVA: 0x00142048 File Offset: 0x00140248
	public DragonMovementController DragonMovementController
	{
		get
		{
			return this._dragonMovementController;
		}
	}

	// Token: 0x170008AB RID: 2219
	// (get) Token: 0x060048D7 RID: 18647 RVA: 0x00142050 File Offset: 0x00140250
	public SafePositionDragon DragonSafePositionController
	{
		get
		{
			return this._dragonSafePositionController;
		}
	}

	// Token: 0x170008AC RID: 2220
	// (get) Token: 0x060048D8 RID: 18648 RVA: 0x00142058 File Offset: 0x00140258
	public Transform Bone
	{
		get
		{
			if (this._bone == null)
			{
				this._bone = base.transform.GetChildRecursive("Fire", false);
				if (this._bone == null)
				{
					Debug.LogError("Doesn't exist bone Fire");
					GameObject gameObject = new GameObject("Fire");
					gameObject.transform.SetParent(base.transform);
					gameObject.transform.localPosition = Vector3.up * 0.5f + base.transform.forward * 0.5f;
					this._bone = gameObject.transform;
				}
			}
			return this._bone;
		}
	}

	// Token: 0x170008AD RID: 2221
	// (get) Token: 0x060048D9 RID: 18649 RVA: 0x0014210C File Offset: 0x0014030C
	// (set) Token: 0x060048DA RID: 18650 RVA: 0x00142114 File Offset: 0x00140314
	public bool IsBot
	{
		get
		{
			return this._isBot;
		}
		set
		{
			this._isBot = value;
			if (this._isBot && this._dragonMovementController)
			{
				UnityEngine.Object.Destroy(this._dragonMovementController);
				this._dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerBot>();
			}
		}
	}

	// Token: 0x170008AE RID: 2222
	// (get) Token: 0x060048DB RID: 18651 RVA: 0x00142160 File Offset: 0x00140360
	public bool IsLocalPlayer
	{
		get
		{
			return !this.IsBot && (this.DragonPhotonView == null || this.DragonPhotonView.isMine);
		}
	}

	// Token: 0x170008AF RID: 2223
	// (get) Token: 0x060048DC RID: 18652 RVA: 0x0014219C File Offset: 0x0014039C
	// (set) Token: 0x060048DD RID: 18653 RVA: 0x001421B8 File Offset: 0x001403B8
	public BotData BotData
	{
		get
		{
			if (this._botData == null)
			{
				this.SetupBotData();
			}
			return this._botData;
		}
		set
		{
			this._botData = value;
		}
	}

	// Token: 0x170008B0 RID: 2224
	// (get) Token: 0x060048DE RID: 18654 RVA: 0x001421C4 File Offset: 0x001403C4
	public Vector3 center
	{
		get
		{
			return base.transform.position + Vector3.up * 0.5f;
		}
	}

	// Token: 0x170008B1 RID: 2225
	// (get) Token: 0x060048DF RID: 18655 RVA: 0x001421F0 File Offset: 0x001403F0
	public bool IsGrounded
	{
		get
		{
			return this._isGrounded;
		}
	}

	// Token: 0x060048E0 RID: 18656 RVA: 0x001421F8 File Offset: 0x001403F8
	private bool IsCollidingWithGround()
	{
		return PhysicsHelper.IsCollisionGround(base.transform, 0f);
	}

	// Token: 0x170008B2 RID: 2226
	// (get) Token: 0x060048E1 RID: 18657 RVA: 0x0014220C File Offset: 0x0014040C
	// (set) Token: 0x060048E2 RID: 18658 RVA: 0x00142214 File Offset: 0x00140414
	public bool CanThrowCoin { get; set; }

	// Token: 0x060048E3 RID: 18659 RVA: 0x00142220 File Offset: 0x00140420
	private void Awake()
	{
		PrefabReferenceComponent componentInChildren = base.GetComponentInChildren<PrefabReferenceComponent>();
		if (componentInChildren != null)
		{
			componentInChildren.PrefabInstantiateEvent += this.OnPrefabLoaded;
		}
		this._dragonSafePositionController = base.gameObject.AddComponent<SafePositionDragon>();
		this._powerUpDragonController = base.GetComponent<PowerUpsDragonController>();
		this._dragonInputsController = base.GetComponent<DragonInputsController>();
		this._dragonComboController = base.GetComponent<DragonComboController>();
		this._dragonCollisionController = base.GetComponent<DragonCollisionController>();
		this._lifePlayerController = base.GetComponent<LifePlayer>();
		this.AddMovementController();
		this._dragonPhotonView = base.GetComponent<PhotonView>();
		if (PhotonNetwork.connected && this._dragonPhotonView != null && this._dragonPhotonView.instantiationData != null)
		{
			this.playerID = (int)this._dragonPhotonView.instantiationData[0];
			this.playerName = (string)this._dragonPhotonView.instantiationData[1];
		}
		this._dragonGamePlayController = base.GetComponent<DragonGamePlayController>();
		if (!this._dragonGamePlayController)
		{
			this._dragonGamePlayController = base.gameObject.AddComponent<DragonGamePlayController>();
		}
	}

	// Token: 0x060048E4 RID: 18660 RVA: 0x0014233C File Offset: 0x0014053C
	private void Start()
	{
		this._charController = base.GetComponent<CharacterController>();
		this._lastSafeZone = base.transform.position;
		this.LoadAnimator();
		if (this.IsLocalPlayer && UserState.Instance.IsDragonOwned(this.DragonID))
		{
			this.AttackPower += (int)((float)UserState.Instance.GetDragonLevel(this.DragonID) * this.AttackGrowPerLevel);
		}
		this._shadow = (UnityEngine.Object.Instantiate(Resources.Load("ShadowDragon")) as GameObject);
		this._shadow.transform.SetParent(base.transform);
		this._shadow.transform.localPosition = Vector3.zero;
		this._shadow.transform.localRotation = Quaternion.Euler(Vector3.left * 90f);
		this._shadow.transform.localScale = Vector3.one;
	}

	// Token: 0x060048E5 RID: 18661 RVA: 0x00142430 File Offset: 0x00140630
	public void SetupBotData()
	{
		if (this.IsBot && MultiplayerGameController.instance != null && MultiplayerGameController.instance.IsNetWorkedGame())
		{
			BotData botData = NetworkGameInfo.Instance.GetBotData(this.playerID);
			if (botData != null)
			{
				this.BotData = botData;
			}
			else
			{
				this.BotData = GameData.Instance.GetRandomBotData(NetworkGameInfo.Instance.Category);
			}
			this.SetMinBoosterTime((float)this.BotData.MinBoosterTime);
			this.SetMaxBoosterTime((float)this.BotData.MaxBoosterTime);
		}
	}

	// Token: 0x060048E6 RID: 18662 RVA: 0x001424C8 File Offset: 0x001406C8
	public void SetMinBoosterTime(float boosterTime)
	{
		this.BotMinBoosterTime = boosterTime;
	}

	// Token: 0x060048E7 RID: 18663 RVA: 0x001424D4 File Offset: 0x001406D4
	public void SetMaxBoosterTime(float boosterTime)
	{
		this.BotMaxBoosterTime = boosterTime;
	}

	// Token: 0x060048E8 RID: 18664 RVA: 0x001424E0 File Offset: 0x001406E0
	private void FixedUpdate()
	{
		this.RefreshGrounded();
	}

	// Token: 0x060048E9 RID: 18665 RVA: 0x001424E8 File Offset: 0x001406E8
	public void RefreshGrounded()
	{
		if (!this.DragonPhotonView || this.DragonPhotonView.isMine)
		{
			this._isGrounded = (this._charController.isGrounded || this.IsCollidingWithGround());
		}
	}

	// Token: 0x060048EA RID: 18666 RVA: 0x00142534 File Offset: 0x00140734
	public void EnableShadow()
	{
		if (this._shadow != null)
		{
			this._shadow.SetActive(true);
		}
	}

	// Token: 0x060048EB RID: 18667 RVA: 0x00142554 File Offset: 0x00140754
	public void DisableShadow()
	{
		if (this._shadow != null)
		{
			this._shadow.SetActive(false);
		}
	}

	// Token: 0x060048EC RID: 18668 RVA: 0x00142574 File Offset: 0x00140774
	public bool IsEnabledShadow()
	{
		return this._shadow != null && this._shadow.activeSelf;
	}

	// Token: 0x060048ED RID: 18669 RVA: 0x00142594 File Offset: 0x00140794
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(this._lastSafeZone, 1f);
	}

	// Token: 0x060048EE RID: 18670 RVA: 0x001425A8 File Offset: 0x001407A8
	private void AddMovementController()
	{
		if (!this._dragonMovementController)
		{
			switch (GameData.Instance.GetDragonById(this.DragonID).SpecialSkillId)
			{
			case 0:
				this._dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerGlide>();
				break;
			case 1:
				this._dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerWallClimb>();
				break;
			case 2:
				this._dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerWallJump>();
				break;
			case 3:
				this._dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerFlapWings>();
				break;
			case 4:
				this._dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerClaw>();
				break;
			case 5:
				this._dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerStomp>();
				break;
			case 6:
				this._dragonMovementController = base.gameObject.AddComponent<DragonMovementControllerDash>();
				break;
			default:
				this._dragonMovementController = base.gameObject.AddComponent<DragonMovementController>();
				break;
			}
		}
	}

	// Token: 0x060048EF RID: 18671 RVA: 0x001426B4 File Offset: 0x001408B4
	private void OnPrefabLoaded()
	{
		this.LoadAnimator();
	}

	// Token: 0x060048F0 RID: 18672 RVA: 0x001426BC File Offset: 0x001408BC
	private void LoadAnimator()
	{
		this._animator = base.GetComponentInChildren<Animator>();
		this.InitAnimator();
	}

	// Token: 0x060048F1 RID: 18673 RVA: 0x001426D0 File Offset: 0x001408D0
	private void InitAnimator()
	{
		if (this._animator != null && this._animator.isInitialized)
		{
			this._animator.SetBool("live", true);
		}
	}

	// Token: 0x060048F2 RID: 18674 RVA: 0x00142710 File Offset: 0x00140910
	public void ShoutReadyToStart()
	{
		if (this._dragonPhotonView != null)
		{
			this._dragonPhotonView.RPC("ReadyToStart", PhotonTargets.Others, new object[]
			{
				PhotonNetwork.player.customProperties["DL_ID"]
			});
		}
	}

	// Token: 0x060048F3 RID: 18675 RVA: 0x0014275C File Offset: 0x0014095C
	public void CommandTeleport(Vector3 position, bool isVictim)
	{
		if (this._dragonPhotonView != null)
		{
			this._dragonPhotonView.RPC("TeleportTo", PhotonTargets.All, new object[]
			{
				position,
				isVictim
			});
		}
	}

	// Token: 0x060048F4 RID: 18676 RVA: 0x001427A4 File Offset: 0x001409A4
	[PunRPC]
	private void ReadyToStart(int id)
	{
		UnityEngine.Object.FindObjectOfType<NetworkManager>().OpponentReady(id);
	}

	// Token: 0x060048F5 RID: 18677 RVA: 0x001427B4 File Offset: 0x001409B4
	[PunRPC]
	private void TeleportTo(Vector3 position, bool isVictim)
	{
		if (this._dragonPhotonView.isMine)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_TELEPORT_START, base.transform.position, base.transform.rotation, -1);
			base.transform.position = position;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_TELEPORT_END, base.transform.position, base.transform.rotation, base.transform, -1);
			if (this.IsBot)
			{
				base.GetComponent<DragonMovementControllerBot>().ResetPathInPosition();
			}
			if (!this.IsBot && isVictim)
			{
				GUIMultiplayerMessages.instance.ShowBadNotification("tid_teleported_back");
			}
		}
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterTeleport", base.transform.position, 1f, null, 0f, null);
	}

	// Token: 0x060048F6 RID: 18678 RVA: 0x0014288C File Offset: 0x00140A8C
	public void TeleportToPosition(Vector3 position, bool isVictim)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_TELEPORT_START, base.transform.position, base.transform.rotation, -1);
		base.transform.position = position;
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_TELEPORT_END, base.transform.position, base.transform.rotation, base.transform, -1);
		if (this.IsBot)
		{
			base.GetComponent<DragonMovementControllerBot>().ResetPathInPosition();
		}
		if (!this.IsBot && isVictim)
		{
			GUIMultiplayerMessages.instance.ShowBadNotification("tid_teleported_back");
		}
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterTeleport", base.transform.position, 1f, null, 0f, null);
	}

	// Token: 0x060048F7 RID: 18679 RVA: 0x00142954 File Offset: 0x00140B54
	public int GetAttackPower()
	{
		return this.AttackPower;
	}

	// Token: 0x060048F8 RID: 18680 RVA: 0x0014295C File Offset: 0x00140B5C
	public void SetSafeZone(Vector3 position)
	{
		this._lastSafeZone = position;
	}

	// Token: 0x060048F9 RID: 18681 RVA: 0x00142968 File Offset: 0x00140B68
	public void ChangeAnimationGrounded(bool grounded)
	{
		this.SetAnimatorBool("Grounded", grounded);
	}

	// Token: 0x060048FA RID: 18682 RVA: 0x00142978 File Offset: 0x00140B78
	public void SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation type)
	{
		if (base.GetComponent<NetworkDragon>())
		{
			base.GetComponent<NetworkDragon>().setTriggerAnimation(type);
		}
	}

	// Token: 0x060048FB RID: 18683 RVA: 0x00142998 File Offset: 0x00140B98
	public void NetworkPowerUpPicked(NetworkPowerUp networkPowerUp)
	{
		this.PowerUpDragonController.PowerUpControllerRef.NetworlPowerUpPicked(networkPowerUp);
		if (this == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			if (MultiplayerGameController.instance.IsNetWorkedGame())
			{
				GUIMainMultiplayer.Instance.SetCurrentPowerUp(networkPowerUp);
			}
			else
			{
				GUIMain.Instance.SetMultiplayerCurrentPowerUp(networkPowerUp);
			}
			base.GetComponent<DragonInputsController>().GetJoystickController().EnableAttackButtonMultiplayer(networkPowerUp);
		}
		if (this.CanUseBoosters())
		{
			base.StartCoroutine(this.UseNetworkPowerUpIn(UnityEngine.Random.Range(this.BotMinBoosterTime, this.BotMaxBoosterTime)));
		}
	}

	// Token: 0x060048FC RID: 18684 RVA: 0x00142A34 File Offset: 0x00140C34
	private bool CanUseBoosters()
	{
		return this.IsBot && ((PhotonNetwork.connected && PhotonNetwork.isMasterClient) || MultiplayerGameController.instance != null);
	}

	// Token: 0x060048FD RID: 18685 RVA: 0x00142A74 File Offset: 0x00140C74
	public void UseNetworkPowerUp()
	{
		if (this.PowerUpDragonController.PowerUpControllerRef.HasNetworkPowerUp() && !this.GetInputController().IgnoreInput)
		{
			NetworkPowerUp networkPowerUp = this.PowerUpDragonController.PowerUpControllerRef.GetNetworkPowerUp();
			if (IGameController.IGCInstance != null)
			{
				if (MultiplayerGameController.instance.IsNetWorkedGame())
				{
					this.DragonPhotonView.RPC("UseBooster", PhotonTargets.All, new object[]
					{
						(int)networkPowerUp.GetBoosterType()
					});
				}
				else
				{
					NetworkPowerUp networkPowerUp2 = new NetworkPowerUp(networkPowerUp.GetBoosterType());
					networkPowerUp2.UsePowerUp(IGameController.IGCInstance.GetProxyPlayer(this));
				}
			}
			this.PowerUpDragonController.PowerUpControllerRef.NetworkPowerUpUsed();
			if (IGameController.IGCInstance != null && this == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
			{
				bool flag = false;
				if (MultiplayerGameController.instance != null && MultiplayerGameController.instance.IsNetWorkedGame() && NetworkGameInfo.Instance != null)
				{
					foreach (KeyValuePair<string, MPTournamentGoalData> keyValuePair in GameData.Instance.GetTournamentsGoals().GetGoalsData())
					{
						if (keyValuePair.Value.IsActive && (keyValuePair.Value.TypeGoal == TypeTournamentGoal.USE_BOOSTER || keyValuePair.Value.TypeGoal == TypeTournamentGoal.USE_SPEC_BOOSTER))
						{
							flag = true;
							GameData.Instance.UpdateTournamentGoalProgress(keyValuePair.Key, 1, networkPowerUp.GetBoosterType());
						}
					}
					if (flag)
					{
						GameData.Instance.GetTournamentsGoals().SendTournamentGoalsProgressToBackend();
					}
				}
				this.DragonInputsController.GetJoystickController().DisableAttackButtonMultiplayer();
				if (MultiplayerGameController.instance.IsNetWorkedGame())
				{
					GUIMainMultiplayer.Instance.SetCurrentPowerUpEmpty();
				}
				else
				{
					GUIMain.Instance.SetMultiplayerCurrentPowerUpEmpty();
				}
			}
		}
	}

	// Token: 0x060048FE RID: 18686 RVA: 0x00142C7C File Offset: 0x00140E7C
	private IEnumerator UseNetworkPowerUpIn(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (this.GetInputController().IgnoreInput)
		{
			base.StartCoroutine(this.UseNetworkPowerUpIn(1f));
		}
		else
		{
			this.UseNetworkPowerUp();
		}
		yield break;
	}

	// Token: 0x060048FF RID: 18687 RVA: 0x00142CA8 File Offset: 0x00140EA8
	public void DropBomb()
	{
		if (MultiplayerGameController.instance.IsNetWorkedGame())
		{
			PhotonNetwork.Instantiate("NetworkBomb", base.transform.position + Vector3.up * 0.5f - base.transform.forward, Quaternion.identity, 0);
		}
		else
		{
			UnityEngine.Object.Instantiate(Resources.Load("NetworkBomb"), base.transform.position + Vector3.up * 0.5f - base.transform.forward, Quaternion.identity);
		}
	}

	// Token: 0x06004900 RID: 18688 RVA: 0x00142D50 File Offset: 0x00140F50
	public void DropSpikeBall()
	{
		if (MultiplayerGameController.instance.IsNetWorkedGame())
		{
			PhotonNetwork.Instantiate("NetworkSpikeBall", base.transform.position + Vector3.up - base.transform.forward * 2.5f, Quaternion.identity, 0);
		}
		else
		{
			UnityEngine.Object.Instantiate(Resources.Load("NetworkSpikeBall"), base.transform.position + Vector3.up - base.transform.forward * 2.5f, Quaternion.identity);
		}
	}

	// Token: 0x06004901 RID: 18689 RVA: 0x00142DF8 File Offset: 0x00140FF8
	public DragonInputsController GetInputController()
	{
		return this._dragonInputsController;
	}

	// Token: 0x06004902 RID: 18690 RVA: 0x00142E00 File Offset: 0x00141000
	public DragonComboController GetComboController()
	{
		return this._dragonComboController;
	}

	// Token: 0x06004903 RID: 18691 RVA: 0x00142E08 File Offset: 0x00141008
	public DragonCollisionController GetCollisionController()
	{
		return this._dragonCollisionController;
	}

	// Token: 0x06004904 RID: 18692 RVA: 0x00142E10 File Offset: 0x00141010
	public LifePlayer GetLifePlayer()
	{
		return this._lifePlayerController;
	}

	// Token: 0x06004905 RID: 18693 RVA: 0x00142E18 File Offset: 0x00141018
	public DragonGamePlayController GetGamePlayController()
	{
		return this._dragonGamePlayController;
	}

	// Token: 0x06004906 RID: 18694 RVA: 0x00142E20 File Offset: 0x00141020
	public void SetAnimatorBool(string name, bool value)
	{
		if (this._animator != null)
		{
			this._animator.SetBool(name, value);
		}
	}

	// Token: 0x06004907 RID: 18695 RVA: 0x00142E40 File Offset: 0x00141040
	public void SetAnimatorFloat(string name, float value)
	{
		if (this._animator != null)
		{
			this._animator.SetFloat(name, value);
		}
	}

	// Token: 0x06004908 RID: 18696 RVA: 0x00142E60 File Offset: 0x00141060
	public void SetAnimationSpeed(float value)
	{
		if (this._animator != null)
		{
			this._animator.speed = value;
		}
	}

	// Token: 0x06004909 RID: 18697 RVA: 0x00142E80 File Offset: 0x00141080
	public void SetAnimatorTrigger(string name)
	{
		if (this._animator != null)
		{
			this._animator.SetTrigger(name);
		}
	}

	// Token: 0x0600490A RID: 18698 RVA: 0x00142EA0 File Offset: 0x001410A0
	public void ResetAnimatorTrigger(string name)
	{
		if (this._animator != null)
		{
			this._animator.ResetTrigger(name);
		}
	}

	// Token: 0x0600490B RID: 18699 RVA: 0x00142EC0 File Offset: 0x001410C0
	public void Dead()
	{
		this.SetAnimatorTrigger("Death");
		this.SetAnimatorBool("live", false);
	}

	// Token: 0x0600490C RID: 18700 RVA: 0x00142EDC File Offset: 0x001410DC
	public float GetTimeAnimation()
	{
		if (this._animator != null)
		{
			AnimationClip clip = this._animator.GetCurrentAnimatorClipInfo(0)[0].clip;
			return Mathf.Max(1.5f, clip.length);
		}
		return 0f;
	}

	// Token: 0x0600490D RID: 18701 RVA: 0x00142F28 File Offset: 0x00141128
	public void ThrowGreenShell()
	{
		PhotonNetwork.Instantiate("NetworkGreenShell", base.transform.position + Vector3.up * 0.5f + base.transform.forward * 1.5f, base.transform.rotation, 0);
	}

	// Token: 0x0600490E RID: 18702 RVA: 0x00142F88 File Offset: 0x00141188
	public SpecialSkillData GetSpecialSkillData()
	{
		return GameData.Instance.GetSpecialSkillByDragonId(this.DragonID);
	}

	// Token: 0x04003921 RID: 14625
	private CharacterController _charController;

	// Token: 0x04003922 RID: 14626
	private PowerUpsDragonController _powerUpDragonController;

	// Token: 0x04003923 RID: 14627
	private DragonInputsController _dragonInputsController;

	// Token: 0x04003924 RID: 14628
	private PhotonView _dragonPhotonView;

	// Token: 0x04003925 RID: 14629
	private DragonComboController _dragonComboController;

	// Token: 0x04003926 RID: 14630
	private DragonCollisionController _dragonCollisionController;

	// Token: 0x04003927 RID: 14631
	private DragonGamePlayController _dragonGamePlayController;

	// Token: 0x04003928 RID: 14632
	private DragonMovementController _dragonMovementController;

	// Token: 0x04003929 RID: 14633
	private SafePositionDragon _dragonSafePositionController;

	// Token: 0x0400392A RID: 14634
	private LifePlayer _lifePlayerController;

	// Token: 0x0400392B RID: 14635
	private Animator _animator;

	// Token: 0x0400392C RID: 14636
	private Vector3 _lastSafeZone;

	// Token: 0x0400392D RID: 14637
	public int DragonID;

	// Token: 0x0400392E RID: 14638
	public int AttackPower = 5;

	// Token: 0x0400392F RID: 14639
	public float AttackGrowPerLevel = 0.2f;

	// Token: 0x04003930 RID: 14640
	public bool TutorialNoGravity;

	// Token: 0x04003931 RID: 14641
	public bool _ignoreActions;

	// Token: 0x04003932 RID: 14642
	public TutorialFlyController TutorialFly;

	// Token: 0x04003933 RID: 14643
	public TutorialClimbController TutorialClimb;

	// Token: 0x04003934 RID: 14644
	public TutorialDoubleJumpController TutorialDoubleJump;

	// Token: 0x04003935 RID: 14645
	[HideInInspector]
	public int BreakBoxes;

	// Token: 0x04003936 RID: 14646
	[HideInInspector]
	public int GlideAcumNoDying;

	// Token: 0x04003937 RID: 14647
	[HideInInspector]
	public float DistanceAcumGlideNoDying;

	// Token: 0x04003938 RID: 14648
	[HideInInspector]
	public int NumUsesPowerUpNetwork;

	// Token: 0x04003939 RID: 14649
	private GameObject _shadow;

	// Token: 0x0400393A RID: 14650
	private Transform _bone;

	// Token: 0x0400393B RID: 14651
	private bool _isBot;

	// Token: 0x0400393C RID: 14652
	private BotData _botData;

	// Token: 0x0400393D RID: 14653
	private float BotMinBoosterTime;

	// Token: 0x0400393E RID: 14654
	private float BotMaxBoosterTime;

	// Token: 0x0400393F RID: 14655
	public string playerName = "NONE";

	// Token: 0x04003940 RID: 14656
	public int playerID;

	// Token: 0x04003941 RID: 14657
	private bool _isGrounded = true;
}
