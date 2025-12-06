using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020003B5 RID: 949
public class PunTeams : MonoBehaviour
{
	// Token: 0x06001F4A RID: 8010 RVA: 0x00094BE4 File Offset: 0x00092DE4
	public void Start()
	{
		PunTeams.PlayersPerTeam = new Dictionary<PunTeams.Team, List<PhotonPlayer>>();
		Array values = Enum.GetValues(typeof(PunTeams.Team));
		foreach (object obj in values)
		{
			PunTeams.PlayersPerTeam[(PunTeams.Team)((byte)obj)] = new List<PhotonPlayer>();
		}
	}

	// Token: 0x06001F4B RID: 8011 RVA: 0x00094C74 File Offset: 0x00092E74
	public void OnJoinedRoom()
	{
		this.UpdateTeams();
	}

	// Token: 0x06001F4C RID: 8012 RVA: 0x00094C7C File Offset: 0x00092E7C
	public void OnPhotonPlayerPropertiesChanged(object[] playerAndUpdatedProps)
	{
		this.UpdateTeams();
	}

	// Token: 0x06001F4D RID: 8013 RVA: 0x00094C84 File Offset: 0x00092E84
	public void UpdateTeams()
	{
		Array values = Enum.GetValues(typeof(PunTeams.Team));
		foreach (object obj in values)
		{
			PunTeams.PlayersPerTeam[(PunTeams.Team)((byte)obj)].Clear();
		}
		for (int i = 0; i < PhotonNetwork.playerList.Length; i++)
		{
			PhotonPlayer photonPlayer = PhotonNetwork.playerList[i];
			PunTeams.Team team = photonPlayer.GetTeam();
			PunTeams.PlayersPerTeam[team].Add(photonPlayer);
		}
	}

	// Token: 0x040017D7 RID: 6103
	public const string TeamPlayerProp = "team";

	// Token: 0x040017D8 RID: 6104
	public static Dictionary<PunTeams.Team, List<PhotonPlayer>> PlayersPerTeam;

	// Token: 0x020003B6 RID: 950
	public enum Team : byte
	{
		// Token: 0x040017DA RID: 6106
		none,
		// Token: 0x040017DB RID: 6107
		red,
		// Token: 0x040017DC RID: 6108
		blue
	}
}
