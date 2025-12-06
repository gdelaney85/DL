using System;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	// Token: 0x02000446 RID: 1094
	public class UnityAppEvents : BaseAppEvents
	{
		// Token: 0x06002467 RID: 9319 RVA: 0x000AD7C0 File Offset: 0x000AB9C0
		private void Awake()
		{
			base.gameObject.name = base.GetType().ToString();
			UnityEngine.Object.DontDestroyOnLoad(this);
			base.Source = new AppSource(new Dictionary<string, string>
			{
				{
					"type",
					"unity"
				}
			});
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x000AD80C File Offset: 0x000ABA0C
		private void Start()
		{
			base.OnOpenedFromSource(this.Source);
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x000AD81C File Offset: 0x000ABA1C
		private void OnApplicationFocus(bool focusStatus)
		{
			if (focusStatus)
			{
				base.OnWasCovered();
			}
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x000AD82C File Offset: 0x000ABA2C
		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				base.OnWasOnBackground();
				base.OnOpenedFromSource(this.Source);
			}
			else
			{
				base.OnWillGoBackground();
			}
		}
	}
}
