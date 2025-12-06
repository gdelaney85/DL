using System;
using UnityEngine;

// Token: 0x02000AAB RID: 2731
public class LoadAssetsNodeMap : MonoBehaviour
{
	// Token: 0x060050D4 RID: 20692 RVA: 0x00173014 File Offset: 0x00171214
	private void Awake()
	{
		if (this.EpisodeName != string.Empty)
		{
			this.nodeMapToUnload.mainTexture = (Resources.Load(this.EpisodeName) as Texture);
		}
	}

	// Token: 0x060050D5 RID: 20693 RVA: 0x00173054 File Offset: 0x00171254
	private void OnDestroy()
	{
		if (this.nodeMapToUnload != null && this.EpisodeName == string.Empty)
		{
			Resources.UnloadAsset(this.nodeMapToUnload.mainTexture);
		}
	}

	// Token: 0x060050D6 RID: 20694 RVA: 0x00173098 File Offset: 0x00171298
	private void OnDisable()
	{
		Resources.UnloadAsset(this.pathToUnload.atlas.texture);
	}

	// Token: 0x04004104 RID: 16644
	public UISprite pathToUnload;

	// Token: 0x04004105 RID: 16645
	public UITexture nodeMapToUnload;

	// Token: 0x04004106 RID: 16646
	public string EpisodeName;
}
