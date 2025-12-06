using System;
using System.Collections.Generic;
using Photon;
using UnityEngine;

// Token: 0x020003A2 RID: 930
[RequireComponent(typeof(PhotonView))]
public class InRoomChat : Photon.MonoBehaviour
{
	// Token: 0x06001EF8 RID: 7928 RVA: 0x00093358 File Offset: 0x00091558
	public void Start()
	{
		if (this.AlignBottom)
		{
			this.GuiRect.y = (float)Screen.height - this.GuiRect.height;
		}
	}

	// Token: 0x06001EF9 RID: 7929 RVA: 0x00093390 File Offset: 0x00091590
	public void OnGUI()
	{
		if (!this.IsVisible || PhotonNetwork.connectionStateDetailed != PeerState.Joined)
		{
			return;
		}
		if (Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.KeypadEnter || Event.current.keyCode == KeyCode.Return))
		{
			if (!string.IsNullOrEmpty(this.inputLine))
			{
				base.photonView.RPC("Chat", PhotonTargets.All, new object[]
				{
					this.inputLine
				});
				this.inputLine = string.Empty;
				GUI.FocusControl(string.Empty);
				return;
			}
			GUI.FocusControl("ChatInput");
		}
		GUI.SetNextControlName(string.Empty);
		GUILayout.BeginArea(this.GuiRect);
		this.scrollPos = GUILayout.BeginScrollView(this.scrollPos, new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		for (int i = this.messages.Count - 1; i >= 0; i--)
		{
			GUILayout.Label(this.messages[i], new GUILayoutOption[0]);
		}
		GUILayout.EndScrollView();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUI.SetNextControlName("ChatInput");
		this.inputLine = GUILayout.TextField(this.inputLine, new GUILayoutOption[0]);
		if (GUILayout.Button("Send", new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false)
		}))
		{
			base.photonView.RPC("Chat", PhotonTargets.All, new object[]
			{
				this.inputLine
			});
			this.inputLine = string.Empty;
			GUI.FocusControl(string.Empty);
		}
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
	}

	// Token: 0x06001EFA RID: 7930 RVA: 0x00093530 File Offset: 0x00091730
	[PunRPC]
	public void Chat(string newLine, PhotonMessageInfo mi)
	{
		string str = "anonymous";
		if (mi != null && mi.sender != null)
		{
			if (!string.IsNullOrEmpty(mi.sender.name))
			{
				str = mi.sender.name;
			}
			else
			{
				str = "player " + mi.sender.ID;
			}
		}
		this.messages.Add(str + ": " + newLine);
	}

	// Token: 0x06001EFB RID: 7931 RVA: 0x000935AC File Offset: 0x000917AC
	public void AddLine(string newLine)
	{
		this.messages.Add(newLine);
	}

	// Token: 0x0400179F RID: 6047
	public Rect GuiRect = new Rect(0f, 0f, 250f, 300f);

	// Token: 0x040017A0 RID: 6048
	public bool IsVisible = true;

	// Token: 0x040017A1 RID: 6049
	public bool AlignBottom;

	// Token: 0x040017A2 RID: 6050
	public List<string> messages = new List<string>();

	// Token: 0x040017A3 RID: 6051
	private string inputLine = string.Empty;

	// Token: 0x040017A4 RID: 6052
	private Vector2 scrollPos = Vector2.zero;

	// Token: 0x040017A5 RID: 6053
	public static readonly string ChatRPC = "Chat";
}
