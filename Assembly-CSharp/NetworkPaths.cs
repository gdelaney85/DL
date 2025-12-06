using System;
using UnityEngine;

// Token: 0x020008DD RID: 2269
public class NetworkPaths : MonoBehaviour
{
	// Token: 0x06003FD6 RID: 16342 RVA: 0x001129C4 File Offset: 0x00110BC4
	private void Awake()
	{
		NetworkPaths.Instance = this;
	}

	// Token: 0x06003FD7 RID: 16343 RVA: 0x001129CC File Offset: 0x00110BCC
	private void OnDestroy()
	{
		NetworkPaths.Instance = null;
	}

	// Token: 0x06003FD8 RID: 16344 RVA: 0x001129D4 File Offset: 0x00110BD4
	public BothPath GetBotPath(int id, int path)
	{
		switch (id)
		{
		case 1:
			if (path == 0)
			{
				return this.Bot1PathNormal;
			}
			if (path == 1)
			{
				return this.Bot1PathBoosters;
			}
			break;
		case 2:
			if (path == 0)
			{
				return this.Bot2PathNormal;
			}
			if (path == 1)
			{
				return this.Bot2PathBoosters;
			}
			break;
		case 3:
			if (path == 0)
			{
				return this.Bot3PathNormal;
			}
			if (path == 1)
			{
				return this.Bot3PathBoosters;
			}
			break;
		default:
			return null;
		}
		return null;
	}

	// Token: 0x04003261 RID: 12897
	public static NetworkPaths Instance;

	// Token: 0x04003262 RID: 12898
	public BothPath Bot1PathNormal;

	// Token: 0x04003263 RID: 12899
	public BothPath Bot1PathBoosters;

	// Token: 0x04003264 RID: 12900
	public BothPath Bot2PathNormal;

	// Token: 0x04003265 RID: 12901
	public BothPath Bot2PathBoosters;

	// Token: 0x04003266 RID: 12902
	public BothPath Bot3PathNormal;

	// Token: 0x04003267 RID: 12903
	public BothPath Bot3PathBoosters;
}
