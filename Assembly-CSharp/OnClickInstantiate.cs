using System;
using UnityEngine;

// Token: 0x020003AA RID: 938
public class OnClickInstantiate : MonoBehaviour
{
	// Token: 0x06001F23 RID: 7971 RVA: 0x00093F7C File Offset: 0x0009217C
	private void OnClick()
	{
		if (PhotonNetwork.connectionStateDetailed != PeerState.Joined)
		{
			return;
		}
		int instantiateType = this.InstantiateType;
		if (instantiateType != 0)
		{
			if (instantiateType == 1)
			{
				PhotonNetwork.InstantiateSceneObject(this.Prefab.name, InputToEvent.inputHitPos + new Vector3(0f, 5f, 0f), Quaternion.identity, 0, null);
			}
		}
		else
		{
			PhotonNetwork.Instantiate(this.Prefab.name, InputToEvent.inputHitPos + new Vector3(0f, 5f, 0f), Quaternion.identity, 0);
		}
	}

	// Token: 0x06001F24 RID: 7972 RVA: 0x00094024 File Offset: 0x00092224
	private void OnGUI()
	{
		if (this.showGui)
		{
			GUILayout.BeginArea(new Rect((float)(Screen.width - 180), 0f, 180f, 50f));
			this.InstantiateType = GUILayout.Toolbar(this.InstantiateType, this.InstantiateTypeNames, new GUILayoutOption[0]);
			GUILayout.EndArea();
		}
	}

	// Token: 0x040017BE RID: 6078
	public GameObject Prefab;

	// Token: 0x040017BF RID: 6079
	public int InstantiateType;

	// Token: 0x040017C0 RID: 6080
	private string[] InstantiateTypeNames = new string[]
	{
		"Mine",
		"Scene"
	};

	// Token: 0x040017C1 RID: 6081
	public bool showGui;
}
