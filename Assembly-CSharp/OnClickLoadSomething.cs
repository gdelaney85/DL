using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020003AB RID: 939
public class OnClickLoadSomething : MonoBehaviour
{
	// Token: 0x06001F26 RID: 7974 RVA: 0x0009408C File Offset: 0x0009228C
	public void OnClick()
	{
		OnClickLoadSomething.ResourceTypeOption resourceTypeToLoad = this.ResourceTypeToLoad;
		if (resourceTypeToLoad != OnClickLoadSomething.ResourceTypeOption.Scene)
		{
			if (resourceTypeToLoad == OnClickLoadSomething.ResourceTypeOption.Web)
			{
				Application.OpenURL(this.ResourceToLoad);
			}
		}
		else
		{
			SceneManager.LoadScene(this.ResourceToLoad);
		}
	}

	// Token: 0x040017C2 RID: 6082
	public OnClickLoadSomething.ResourceTypeOption ResourceTypeToLoad;

	// Token: 0x040017C3 RID: 6083
	public string ResourceToLoad;

	// Token: 0x020003AC RID: 940
	public enum ResourceTypeOption : byte
	{
		// Token: 0x040017C5 RID: 6085
		Scene,
		// Token: 0x040017C6 RID: 6086
		Web
	}
}
