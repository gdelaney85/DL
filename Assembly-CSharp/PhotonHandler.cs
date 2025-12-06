using System;
using System.Collections;
using System.Diagnostics;
using ExitGames.Client.Photon;
using Photon;
using UnityEngine;

// Token: 0x0200037C RID: 892
internal class PhotonHandler : Photon.MonoBehaviour
{
	// Token: 0x06001D9A RID: 7578 RVA: 0x0008CFF4 File Offset: 0x0008B1F4
	protected void Awake()
	{
		if (PhotonHandler.SP != null && PhotonHandler.SP != this && PhotonHandler.SP.gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(PhotonHandler.SP.gameObject);
		}
		PhotonHandler.SP = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		this.updateInterval = 1000 / PhotonNetwork.sendRate;
		this.updateIntervalOnSerialize = 1000 / PhotonNetwork.sendRateOnSerialize;
		PhotonHandler.StartFallbackSendAckThread();
	}

	// Token: 0x06001D9B RID: 7579 RVA: 0x0008D080 File Offset: 0x0008B280
	protected void OnApplicationQuit()
	{
		PhotonHandler.AppQuits = true;
		PhotonHandler.StopFallbackSendAckThread();
		PhotonNetwork.Disconnect();
	}

	// Token: 0x06001D9C RID: 7580 RVA: 0x0008D094 File Offset: 0x0008B294
	protected void OnApplicationPause(bool pause)
	{
		if (PhotonNetwork.BackgroundTimeout > 0.001f)
		{
			if (PhotonHandler.timerToStopConnectionInBackground == null)
			{
				PhotonHandler.timerToStopConnectionInBackground = new Stopwatch();
			}
			PhotonHandler.timerToStopConnectionInBackground.Reset();
			if (pause)
			{
				PhotonHandler.timerToStopConnectionInBackground.Start();
			}
			else
			{
				PhotonHandler.timerToStopConnectionInBackground.Stop();
			}
		}
	}

	// Token: 0x06001D9D RID: 7581 RVA: 0x0008D0F0 File Offset: 0x0008B2F0
	protected void OnDestroy()
	{
		PhotonHandler.StopFallbackSendAckThread();
	}

	// Token: 0x06001D9E RID: 7582 RVA: 0x0008D0F8 File Offset: 0x0008B2F8
	protected void Update()
	{
		if (PhotonNetwork.networkingPeer == null)
		{
			UnityEngine.Debug.LogError("NetworkPeer broke!");
			return;
		}
		if (PhotonNetwork.connectionStateDetailed == PeerState.PeerCreated || PhotonNetwork.connectionStateDetailed == PeerState.Disconnected || PhotonNetwork.offlineMode)
		{
			return;
		}
		if (!PhotonNetwork.isMessageQueueRunning)
		{
			return;
		}
		bool flag = true;
		while (PhotonNetwork.isMessageQueueRunning && flag)
		{
			flag = PhotonNetwork.networkingPeer.DispatchIncomingCommands();
		}
		int num = (int)(Time.realtimeSinceStartup * 1000f);
		if (PhotonNetwork.isMessageQueueRunning && num > this.nextSendTickCountOnSerialize)
		{
			PhotonNetwork.networkingPeer.RunViewUpdate();
			this.nextSendTickCountOnSerialize = num + this.updateIntervalOnSerialize;
			this.nextSendTickCount = 0;
		}
		num = (int)(Time.realtimeSinceStartup * 1000f);
		if (num > this.nextSendTickCount)
		{
			bool flag2 = true;
			while (PhotonNetwork.isMessageQueueRunning && flag2)
			{
				flag2 = PhotonNetwork.networkingPeer.SendOutgoingCommands();
			}
			this.nextSendTickCount = num + this.updateInterval;
		}
	}

	// Token: 0x06001D9F RID: 7583 RVA: 0x0008D1F4 File Offset: 0x0008B3F4
	protected void OnLevelWasLoaded(int level)
	{
		PhotonNetwork.networkingPeer.NewSceneLoaded();
		PhotonNetwork.networkingPeer.SetLevelInPropsIfSynced(SceneManagerHelper.ActiveSceneName);
	}

	// Token: 0x06001DA0 RID: 7584 RVA: 0x0008D210 File Offset: 0x0008B410
	protected void OnJoinedRoom()
	{
		PhotonNetwork.networkingPeer.LoadLevelIfSynced();
	}

	// Token: 0x06001DA1 RID: 7585 RVA: 0x0008D21C File Offset: 0x0008B41C
	protected void OnCreatedRoom()
	{
		PhotonNetwork.networkingPeer.SetLevelInPropsIfSynced(SceneManagerHelper.ActiveSceneName);
	}

	// Token: 0x06001DA2 RID: 7586 RVA: 0x0008D230 File Offset: 0x0008B430
	public static void StartFallbackSendAckThread()
	{
		if (PhotonHandler.sendThreadShouldRun)
		{
			return;
		}
		PhotonHandler.sendThreadShouldRun = true;
		SupportClass.CallInBackground(new Func<bool>(PhotonHandler.FallbackSendAckThread));
	}

	// Token: 0x06001DA3 RID: 7587 RVA: 0x0008D260 File Offset: 0x0008B460
	public static void StopFallbackSendAckThread()
	{
		PhotonHandler.sendThreadShouldRun = false;
	}

	// Token: 0x06001DA4 RID: 7588 RVA: 0x0008D268 File Offset: 0x0008B468
	public static bool FallbackSendAckThread()
	{
		if (PhotonHandler.sendThreadShouldRun && PhotonNetwork.networkingPeer != null)
		{
			if (PhotonHandler.timerToStopConnectionInBackground != null && PhotonNetwork.BackgroundTimeout > 0.001f && (float)PhotonHandler.timerToStopConnectionInBackground.ElapsedMilliseconds > PhotonNetwork.BackgroundTimeout * 1000f)
			{
				return PhotonHandler.sendThreadShouldRun;
			}
			PhotonNetwork.networkingPeer.SendAcksOnly();
		}
		return PhotonHandler.sendThreadShouldRun;
	}

	// Token: 0x17000432 RID: 1074
	// (get) Token: 0x06001DA5 RID: 7589 RVA: 0x0008D2D4 File Offset: 0x0008B4D4
	// (set) Token: 0x06001DA6 RID: 7590 RVA: 0x0008D308 File Offset: 0x0008B508
	internal static CloudRegionCode BestRegionCodeInPreferences
	{
		get
		{
			string @string = PlayerPrefs.GetString("PUNCloudBestRegion", string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				return Region.Parse(@string);
			}
			return CloudRegionCode.none;
		}
		set
		{
			if (value == CloudRegionCode.none)
			{
				PlayerPrefs.DeleteKey("PUNCloudBestRegion");
			}
			else
			{
				PlayerPrefs.SetString("PUNCloudBestRegion", value.ToString());
			}
		}
	}

	// Token: 0x06001DA7 RID: 7591 RVA: 0x0008D338 File Offset: 0x0008B538
	protected internal static void PingAvailableRegionsAndConnectToBest()
	{
		PhotonHandler.SP.StartCoroutine(PhotonHandler.SP.PingAvailableRegionsCoroutine(true));
	}

	// Token: 0x06001DA8 RID: 7592 RVA: 0x0008D350 File Offset: 0x0008B550
	internal IEnumerator PingAvailableRegionsCoroutine(bool connectToBest)
	{
		PhotonHandler.BestRegionCodeCurrently = CloudRegionCode.none;
		while (PhotonNetwork.networkingPeer.AvailableRegions == null)
		{
			if (PhotonNetwork.connectionStateDetailed != PeerState.ConnectingToNameServer && PhotonNetwork.connectionStateDetailed != PeerState.ConnectedToNameServer)
			{
				UnityEngine.Debug.LogError("Call ConnectToNameServer to ping available regions.");
				yield break;
			}
			UnityEngine.Debug.Log(string.Concat(new object[]
			{
				"Waiting for AvailableRegions. State: ",
				PhotonNetwork.connectionStateDetailed,
				" Server: ",
				PhotonNetwork.Server,
				" PhotonNetwork.networkingPeer.AvailableRegions ",
				PhotonNetwork.networkingPeer.AvailableRegions != null
			}));
			yield return new WaitForSeconds(0.25f);
		}
		if (PhotonNetwork.networkingPeer.AvailableRegions == null || PhotonNetwork.networkingPeer.AvailableRegions.Count == 0)
		{
			UnityEngine.Debug.LogError("No regions available. Are you sure your appid is valid and setup?");
			yield break;
		}
		PhotonPingManager pingManager = new PhotonPingManager();
		foreach (Region region in PhotonNetwork.networkingPeer.AvailableRegions)
		{
			PhotonHandler.SP.StartCoroutine(pingManager.PingSocket(region));
		}
		while (!pingManager.Done)
		{
			yield return new WaitForSeconds(0.1f);
		}
		Region best = pingManager.BestRegion;
		PhotonHandler.BestRegionCodeCurrently = best.Code;
		PhotonHandler.BestRegionCodeInPreferences = best.Code;
		UnityEngine.Debug.Log(string.Concat(new object[]
		{
			"Found best region: ",
			best.Code,
			" ping: ",
			best.Ping,
			". Calling ConnectToRegionMaster() is: ",
			connectToBest
		}));
		if (connectToBest)
		{
			PhotonNetwork.networkingPeer.ConnectToRegionMaster(best.Code);
		}
		yield break;
	}

	// Token: 0x040016A6 RID: 5798
	private const string PlayerPrefsKey = "PUNCloudBestRegion";

	// Token: 0x040016A7 RID: 5799
	public static PhotonHandler SP;

	// Token: 0x040016A8 RID: 5800
	public int updateInterval;

	// Token: 0x040016A9 RID: 5801
	public int updateIntervalOnSerialize;

	// Token: 0x040016AA RID: 5802
	private int nextSendTickCount;

	// Token: 0x040016AB RID: 5803
	private int nextSendTickCountOnSerialize;

	// Token: 0x040016AC RID: 5804
	private static bool sendThreadShouldRun;

	// Token: 0x040016AD RID: 5805
	private static Stopwatch timerToStopConnectionInBackground;

	// Token: 0x040016AE RID: 5806
	protected internal static bool AppQuits;

	// Token: 0x040016AF RID: 5807
	protected internal static Type PingImplementation;

	// Token: 0x040016B0 RID: 5808
	internal static CloudRegionCode BestRegionCodeCurrently = CloudRegionCode.none;
}
