using System;
using System.Collections;
using System.Diagnostics;
using System.Net;
using ExitGames.Client.Photon;
using UnityEngine;

// Token: 0x02000387 RID: 903
public class PhotonPingManager
{
	// Token: 0x17000471 RID: 1137
	// (get) Token: 0x06001E80 RID: 7808 RVA: 0x00090EEC File Offset: 0x0008F0EC
	public Region BestRegion
	{
		get
		{
			Region result = null;
			int num = int.MaxValue;
			foreach (Region region in PhotonNetwork.networkingPeer.AvailableRegions)
			{
				UnityEngine.Debug.Log("BestRegion checks region: " + region);
				if (region.Ping != 0 && region.Ping < num)
				{
					num = region.Ping;
					result = region;
				}
			}
			return result;
		}
	}

	// Token: 0x17000472 RID: 1138
	// (get) Token: 0x06001E81 RID: 7809 RVA: 0x00090F88 File Offset: 0x0008F188
	public bool Done
	{
		get
		{
			return this.PingsRunning == 0;
		}
	}

	// Token: 0x06001E82 RID: 7810 RVA: 0x00090F94 File Offset: 0x0008F194
	public IEnumerator PingSocket(Region region)
	{
		region.Ping = PhotonPingManager.Attempts * PhotonPingManager.MaxMilliseconsPerPing;
		this.PingsRunning++;
		PhotonPing ping;
		if (PhotonHandler.PingImplementation == typeof(PingNativeDynamic))
		{
			UnityEngine.Debug.Log("Using constructor for new PingNativeDynamic()");
			ping = new PingNativeDynamic();
		}
		else if (PhotonHandler.PingImplementation == typeof(PingMono))
		{
			ping = new PingMono();
		}
		else
		{
			ping = (PhotonPing)Activator.CreateInstance(PhotonHandler.PingImplementation);
		}
		float rttSum = 0f;
		int replyCount = 0;
		string cleanIpOfRegion = region.HostAndPort;
		int indexOfColon = cleanIpOfRegion.LastIndexOf(':');
		if (indexOfColon > 1)
		{
			cleanIpOfRegion = cleanIpOfRegion.Substring(0, indexOfColon);
		}
		cleanIpOfRegion = PhotonPingManager.ResolveHost(cleanIpOfRegion);
		for (int i = 0; i < PhotonPingManager.Attempts; i++)
		{
			bool overtime = false;
			Stopwatch sw = new Stopwatch();
			sw.Start();
			try
			{
				ping.StartPing(cleanIpOfRegion);
			}
			catch (Exception ex)
			{
				Exception e = ex;
				UnityEngine.Debug.Log("catched: " + e);
				this.PingsRunning--;
				break;
			}
			while (!ping.Done())
			{
				if (sw.ElapsedMilliseconds >= (long)PhotonPingManager.MaxMilliseconsPerPing)
				{
					overtime = true;
					break;
				}
				yield return 0;
			}
			int rtt = (int)sw.ElapsedMilliseconds;
			if (!PhotonPingManager.IgnoreInitialAttempt || i != 0)
			{
				if (ping.Successful && !overtime)
				{
					rttSum += (float)rtt;
					replyCount++;
					region.Ping = (int)(rttSum / (float)replyCount);
				}
			}
			yield return new WaitForSeconds(0.1f);
		}
		this.PingsRunning--;
		yield return null;
		yield break;
	}

	// Token: 0x06001E83 RID: 7811 RVA: 0x00090FC0 File Offset: 0x0008F1C0
	public static string ResolveHost(string hostName)
	{
		try
		{
			IPAddress[] hostAddresses = Dns.GetHostAddresses(hostName);
			if (hostAddresses.Length == 1)
			{
				return hostAddresses[0].ToString();
			}
			foreach (IPAddress ipaddress in hostAddresses)
			{
				if (ipaddress != null)
				{
					string text = ipaddress.ToString();
					if (text.IndexOf('.') >= 0)
					{
						return text;
					}
				}
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.Log("Exception caught! " + ex.Source + " Message: " + ex.Message);
		}
		return string.Empty;
	}

	// Token: 0x04001718 RID: 5912
	public bool UseNative;

	// Token: 0x04001719 RID: 5913
	public static int Attempts = 5;

	// Token: 0x0400171A RID: 5914
	public static bool IgnoreInitialAttempt = true;

	// Token: 0x0400171B RID: 5915
	public static int MaxMilliseconsPerPing = 800;

	// Token: 0x0400171C RID: 5916
	private int PingsRunning;
}
