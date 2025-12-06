using System;
using ExitGames.Client.Photon;
using UnityEngine;

// Token: 0x020003A3 RID: 931
public class InRoomRoundTimer : MonoBehaviour
{
	// Token: 0x06001EFD RID: 7933 RVA: 0x000935F8 File Offset: 0x000917F8
	private void StartRoundNow()
	{
		if (PhotonNetwork.time < 9.999999747378752E-05)
		{
			this.startRoundWhenTimeIsSynced = true;
			return;
		}
		this.startRoundWhenTimeIsSynced = false;
		Hashtable hashtable = new Hashtable();
		hashtable["st"] = PhotonNetwork.time;
		PhotonNetwork.room.SetCustomProperties(hashtable, null, false);
	}

	// Token: 0x06001EFE RID: 7934 RVA: 0x00093650 File Offset: 0x00091850
	public void OnJoinedRoom()
	{
		if (PhotonNetwork.isMasterClient)
		{
			this.StartRoundNow();
		}
		else
		{
			Debug.Log("StartTime already set: " + PhotonNetwork.room.customProperties.ContainsKey("st"));
		}
	}

	// Token: 0x06001EFF RID: 7935 RVA: 0x0009369C File Offset: 0x0009189C
	public void OnPhotonCustomRoomPropertiesChanged(Hashtable propertiesThatChanged)
	{
		if (propertiesThatChanged.ContainsKey("st"))
		{
			this.StartTime = (double)propertiesThatChanged["st"];
		}
	}

	// Token: 0x06001F00 RID: 7936 RVA: 0x000936D0 File Offset: 0x000918D0
	public void OnMasterClientSwitched(PhotonPlayer newMasterClient)
	{
		if (!PhotonNetwork.room.customProperties.ContainsKey("st"))
		{
			Debug.Log("The new master starts a new round, cause we didn't start yet.");
			this.StartRoundNow();
		}
	}

	// Token: 0x06001F01 RID: 7937 RVA: 0x000936FC File Offset: 0x000918FC
	private void Update()
	{
		if (this.startRoundWhenTimeIsSynced)
		{
			this.StartRoundNow();
		}
	}

	// Token: 0x06001F02 RID: 7938 RVA: 0x00093710 File Offset: 0x00091910
	public void OnGUI()
	{
		double num = PhotonNetwork.time - this.StartTime;
		double num2 = (double)this.SecondsPerTurn - num % (double)this.SecondsPerTurn;
		int num3 = (int)(num / (double)this.SecondsPerTurn);
		GUILayout.BeginArea(this.TextPos);
		GUILayout.Label(string.Format("elapsed: {0:0.000}", num), new GUILayoutOption[0]);
		GUILayout.Label(string.Format("remaining: {0:0.000}", num2), new GUILayoutOption[0]);
		GUILayout.Label(string.Format("turn: {0:0}", num3), new GUILayoutOption[0]);
		if (GUILayout.Button("new round", new GUILayoutOption[0]))
		{
			this.StartRoundNow();
		}
		GUILayout.EndArea();
	}

	// Token: 0x040017A6 RID: 6054
	private const string StartTimeKey = "st";

	// Token: 0x040017A7 RID: 6055
	public int SecondsPerTurn = 5;

	// Token: 0x040017A8 RID: 6056
	public double StartTime;

	// Token: 0x040017A9 RID: 6057
	public Rect TextPos = new Rect(0f, 80f, 150f, 300f);

	// Token: 0x040017AA RID: 6058
	private bool startRoundWhenTimeIsSynced;
}
