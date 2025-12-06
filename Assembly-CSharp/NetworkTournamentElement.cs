using System;
using UnityEngine;

// Token: 0x02000C1A RID: 3098
public class NetworkTournamentElement : MonoBehaviour
{
	// Token: 0x06005CC1 RID: 23745 RVA: 0x001A7628 File Offset: 0x001A5828
	private void Start()
	{
		if (this.CategoriesAllowed != null && NetworkGameInfo.Instance != null)
		{
			MPCategory currentCategory = NetworkGameInfo.Instance.Category;
			base.gameObject.SetActive(Array.Exists<MPCategory>(this.CategoriesAllowed, (MPCategory element) => element == currentCategory));
		}
	}

	// Token: 0x04004D77 RID: 19831
	public MPCategory[] CategoriesAllowed;
}
