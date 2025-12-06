using System;
using ExitGames.Client.Photon;
using UnityEngine;

// Token: 0x020003B7 RID: 951
public static class TeamExtensions
{
	// Token: 0x06001F4E RID: 8014 RVA: 0x00094D48 File Offset: 0x00092F48
	public static PunTeams.Team GetTeam(this PhotonPlayer player)
	{
		object obj;
		if (player.customProperties.TryGetValue("team", out obj))
		{
			return (PunTeams.Team)((byte)obj);
		}
		return PunTeams.Team.none;
	}

	// Token: 0x06001F4F RID: 8015 RVA: 0x00094D74 File Offset: 0x00092F74
	public static void SetTeam(this PhotonPlayer player, PunTeams.Team team)
	{
		if (!PhotonNetwork.connectedAndReady)
		{
			Debug.LogWarning("JoinTeam was called in state: " + PhotonNetwork.connectionStateDetailed + ". Not connectedAndReady.");
		}
		PunTeams.Team team2 = PhotonNetwork.player.GetTeam();
		if (team2 != team)
		{
			PhotonNetwork.player.SetCustomProperties(new Hashtable
			{
				{
					"team",
					(byte)team
				}
			}, null, false);
		}
	}
}
