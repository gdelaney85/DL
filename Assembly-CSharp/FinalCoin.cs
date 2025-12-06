using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C6E RID: 3182
public class FinalCoin : MonoBehaviour
{
	// Token: 0x06005F16 RID: 24342 RVA: 0x001B6668 File Offset: 0x001B4868
	private void Start()
	{
		if (this.shouldRaise)
		{
			this.destY = base.transform.position.y + 2f;
		}
		else
		{
			this.destY = base.transform.position.y;
		}
		if (this.applyShadow)
		{
			Shadow shadow = base.gameObject.AddComponent<Shadow>();
			shadow.shadowMaterial = (UnityEngine.Object.Instantiate(Resources.Load("shadowCoin")) as Material);
			shadow.AttachToParent = true;
			shadow.Scale = 0.5f;
			shadow.attachObject = base.transform.FindChild("Cylinder").gameObject;
			shadow.OnReload();
			shadow.RotateShadow(90f);
		}
	}

	// Token: 0x06005F17 RID: 24343 RVA: 0x001B672C File Offset: 0x001B492C
	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.L))
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position = base.transform.position + Vector3.up * 10f;
		}
		if (this._deltaParticle >= 0f)
		{
			this._deltaParticle += Time.deltaTime;
			if (this._deltaParticle >= this._maxDeltaParticle)
			{
				this._deltaParticle = -1f;
				UnityEngine.Object.Destroy(base.gameObject, 1f);
			}
		}
		else if (base.transform.position.y < this.destY)
		{
			base.transform.position = base.transform.position + Vector3.forward * Time.deltaTime;
		}
		this.UpdateShadow();
	}

	// Token: 0x06005F18 RID: 24344 RVA: 0x001B6820 File Offset: 0x001B4A20
	private void UpdateShadow()
	{
		if (this._shadow)
		{
			Vector3 position = base.transform.position;
			position.y = this._shadow.transform.position.y;
			this._shadow.transform.position = position;
			Vector3 eulerAngles = this.RenderableObject.transform.rotation.eulerAngles;
			eulerAngles.x = this._shadow.transform.rotation.eulerAngles.x;
			eulerAngles.z = this._shadow.transform.rotation.eulerAngles.z;
			eulerAngles.y += 90f;
			this._shadow.transform.rotation = Quaternion.Euler(eulerAngles);
		}
	}

	// Token: 0x06005F19 RID: 24345 RVA: 0x001B6910 File Offset: 0x001B4B10
	private void OnDestroy()
	{
		Shadow component = base.GetComponent<Shadow>();
		if (component)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x06005F1A RID: 24346 RVA: 0x001B6938 File Offset: 0x001B4B38
	private bool CanPickUpCoin()
	{
		return CameraController.Instance == null || !CameraController.Instance.IsCameraScroll() || !CameraController.Instance.IsCameraScrollTakingDamage();
	}

	// Token: 0x06005F1B RID: 24347 RVA: 0x001B6974 File Offset: 0x001B4B74
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && this._firstEnter)
		{
			if (!this.CanPickUpCoin())
			{
				return;
			}
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			if (component != null && !component.GetLifePlayer().Dead)
			{
				component.DragonCollisionController.IsInmune = true;
				if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
				{
					this.SendFunnelTracker();
				}
				MasterAudio.PlaySoundAndForget("GPBigCoinPicked", 1f, null, 0f, null);
				if (!IGameController.IGCInstance.IsMicroLevel())
				{
					IGameController.IGCInstance.ComboRewards.transform.position = component.transform.position + Vector3.forward * 2.5f + Vector3.up * 0.5f;
					IGameController.IGCInstance.ComboRewards.Coins = 25;
					IGameController.IGCInstance.ComboRewards.ThrowCoins(proxyPlayer);
				}
				this._firstEnter = false;
				base.gameObject.SetActive(false);
				GameObject obj = UnityEngine.Object.Instantiate(ResourcesEx.Load("SuperCoinSparks"), base.transform.position, Quaternion.identity) as GameObject;
				UnityEngine.Object.Destroy(obj, 5f);
				this._deltaParticle = 0f;
				if (this._shadow)
				{
					UnityEngine.Object.Destroy(this._shadow);
					this._shadow = null;
				}
				if (CameraController.Instance && CameraController.Instance.DummyPointEndAnimation)
				{
					GameController.instance.LevelComplete();
					CameraController.Instance.SetEndCamera(delegate
					{
						IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DisableShadow();
						GameController.instance.ShowEndLevel();
					});
				}
				else
				{
					CameraOrientativeTrigger component2 = Camera.main.GetComponent<CameraOrientativeTrigger>();
					SplineCamera component3 = Camera.main.GetComponent<SplineCamera>();
					if (component2 && !component2.enabled && component3 && component3.enabled)
					{
						component2.enabled = true;
						component3.enabled = false;
					}
					EventController.instance.LevelComplete(proxyPlayer);
					GameController.instance.GameMode.GameWins(4f);
				}
			}
		}
	}

	// Token: 0x06005F1C RID: 24348 RVA: 0x001B6BCC File Offset: 0x001B4DCC
	private void SendFunnelTracker()
	{
		int episodeMaxLevelReached = UserState.Instance.EpisodeMaxLevelReached;
		switch (episodeMaxLevelReached)
		{
		case 1:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectBigCoinLevel1);
			break;
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectBigCoinLevel2);
			break;
		default:
			if (episodeMaxLevelReached != 21)
			{
				if (episodeMaxLevelReached == 22)
				{
					EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectBigCoinEpisode2Level2);
				}
			}
			else
			{
				EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectBigCoinEpisode2);
			}
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectCageLevel4);
			break;
		}
	}

	// Token: 0x04004FC6 RID: 20422
	public bool shouldRaise;

	// Token: 0x04004FC7 RID: 20423
	public bool applyShadow = true;

	// Token: 0x04004FC8 RID: 20424
	public bool shadowToParent;

	// Token: 0x04004FC9 RID: 20425
	public float distanceToHeight = 10f;

	// Token: 0x04004FCA RID: 20426
	private float destY;

	// Token: 0x04004FCB RID: 20427
	private float _deltaParticle = -1f;

	// Token: 0x04004FCC RID: 20428
	private float _maxDeltaParticle = 1f;

	// Token: 0x04004FCD RID: 20429
	private bool _firstEnter = true;

	// Token: 0x04004FCE RID: 20430
	private GameObject _shadow;

	// Token: 0x04004FCF RID: 20431
	public GameObject RenderableObject;
}
