using System;
using ExitGames.Client.Photon;

// Token: 0x020003B4 RID: 948
public static class ScoreExtensions
{
	// Token: 0x06001F46 RID: 8006 RVA: 0x00094B48 File Offset: 0x00092D48
	public static void SetScore(this PhotonPlayer player, int newScore)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["score"] = newScore;
		player.SetCustomProperties(hashtable, null, false);
	}

	// Token: 0x06001F47 RID: 8007 RVA: 0x00094B78 File Offset: 0x00092D78
	public static void AddScore(this PhotonPlayer player, int scoreToAddToCurrent)
	{
		int num = player.GetScore();
		num += scoreToAddToCurrent;
		Hashtable hashtable = new Hashtable();
		hashtable["score"] = num;
		player.SetCustomProperties(hashtable, null, false);
	}

	// Token: 0x06001F48 RID: 8008 RVA: 0x00094BB0 File Offset: 0x00092DB0
	public static int GetScore(this PhotonPlayer player)
	{
		object obj;
		if (player.customProperties.TryGetValue("score", out obj))
		{
			return (int)obj;
		}
		return 0;
	}
}
