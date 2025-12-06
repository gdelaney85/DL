using System;
using UnityEngine;

// Token: 0x020003BB RID: 955
public class ShowStatusWhenConnecting : MonoBehaviour
{
	// Token: 0x06001F58 RID: 8024 RVA: 0x0009506C File Offset: 0x0009326C
	private void OnGUI()
	{
		if (this.Skin != null)
		{
			GUI.skin = this.Skin;
		}
		float num = 400f;
		float num2 = 100f;
		Rect screenRect = new Rect(((float)Screen.width - num) / 2f, ((float)Screen.height - num2) / 2f, num, num2);
		GUILayout.BeginArea(screenRect, GUI.skin.box);
		GUILayout.Label("Connecting" + this.GetConnectingDots(), GUI.skin.customStyles[0], new GUILayoutOption[0]);
		GUILayout.Label("Status: " + PhotonNetwork.connectionStateDetailed, new GUILayoutOption[0]);
		GUILayout.EndArea();
		if (PhotonNetwork.connectionStateDetailed == PeerState.Joined)
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001F59 RID: 8025 RVA: 0x00095134 File Offset: 0x00093334
	private string GetConnectingDots()
	{
		string text = string.Empty;
		int num = Mathf.FloorToInt(Time.timeSinceLevelLoad * 3f % 4f);
		for (int i = 0; i < num; i++)
		{
			text += " .";
		}
		return text;
	}

	// Token: 0x040017E2 RID: 6114
	public GUISkin Skin;
}
