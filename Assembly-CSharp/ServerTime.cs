using System;
using UnityEngine;

// Token: 0x020003B9 RID: 953
public class ServerTime : MonoBehaviour
{
	// Token: 0x06001F53 RID: 8019 RVA: 0x00094E04 File Offset: 0x00093004
	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect((float)(Screen.width / 2 - 100), 0f, 200f, 30f));
		GUILayout.Label(string.Format("Time Offset: {0}", PhotonNetwork.ServerTimestamp - Environment.TickCount), new GUILayoutOption[0]);
		if (GUILayout.Button("fetch", new GUILayoutOption[0]))
		{
			PhotonNetwork.FetchServerTimestamp();
		}
		GUILayout.EndArea();
	}
}
