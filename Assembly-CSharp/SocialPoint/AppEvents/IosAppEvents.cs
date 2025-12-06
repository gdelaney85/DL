using System;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	// Token: 0x02000443 RID: 1091
	public class IosAppEvents : BaseAppEvents
	{
		// Token: 0x06002442 RID: 9282 RVA: 0x000AD284 File Offset: 0x000AB484
		private static void SPUnityAppEvents_Init(string name)
		{
		}

		// Token: 0x06002443 RID: 9283 RVA: 0x000AD288 File Offset: 0x000AB488
		private static void SPUnityAppEvents_Flush()
		{
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x000AD28C File Offset: 0x000AB48C
		private void Awake()
		{
			base.Source = new AppSource();
			base.gameObject.name = base.GetType().ToString();
			UnityEngine.Object.DontDestroyOnLoad(this);
			IosAppEvents.SPUnityAppEvents_Init(base.gameObject.name);
		}

		// Token: 0x06002445 RID: 9285 RVA: 0x000AD2D0 File Offset: 0x000AB4D0
		private void Start()
		{
			IosAppEvents.SPUnityAppEvents_Flush();
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x000AD2D8 File Offset: 0x000AB4D8
		private void UpdateStatus(IosAppEvents.Status status)
		{
			if (!this.EventStatus.Contains(status))
			{
				this._previousStatus = status;
			}
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x000AD2F4 File Offset: 0x000AB4F4
		private void CheckApplicationSource()
		{
			base.OnOpenedFromSource(this.Source);
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x000AD304 File Offset: 0x000AB504
		private void ClearAppSource()
		{
			base.Source = new AppSource();
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x000AD314 File Offset: 0x000AB514
		private void NotifyStatus(string message)
		{
			IosAppEvents.Status status = (IosAppEvents.Status)((int)Enum.Parse(typeof(IosAppEvents.Status), message.ToUpper()));
			switch (status)
			{
			case IosAppEvents.Status.ACTIVE:
				switch (this._previousStatus)
				{
				case IosAppEvents.Status.FIRSTBOOT:
					this.CheckApplicationSource();
					break;
				case IosAppEvents.Status.WILLGOBACKGROUND:
					base.OnWasCovered();
					break;
				case IosAppEvents.Status.WILLGOFOREGROUND:
					base.OnWasOnBackground();
					this.CheckApplicationSource();
					break;
				}
				break;
			case IosAppEvents.Status.WILLGOBACKGROUND:
				base.OnWillGoBackground();
				break;
			case IosAppEvents.Status.WILLGOFOREGROUND:
				this.ClearAppSource();
				break;
			case IosAppEvents.Status.MEMORYWARNING:
				base.OnReceivedMemoryWarning();
				break;
			case IosAppEvents.Status.UPDATEDSOURCE:
			{
				string @string = PlayerPrefs.GetString("SourceApplicationKey");
				base.Source = new AppSource(@string);
				break;
			}
			}
			this.UpdateStatus(status);
		}

		// Token: 0x04001B25 RID: 6949
		private const string PlayerPrefSourceApplicationKey = "SourceApplicationKey";

		// Token: 0x04001B26 RID: 6950
		private List<IosAppEvents.Status> EventStatus = new List<IosAppEvents.Status>
		{
			IosAppEvents.Status.MEMORYWARNING,
			IosAppEvents.Status.UPDATEDSOURCE
		};

		// Token: 0x04001B27 RID: 6951
		private IosAppEvents.Status _previousStatus;

		// Token: 0x02000444 RID: 1092
		private enum Status
		{
			// Token: 0x04001B29 RID: 6953
			FIRSTBOOT,
			// Token: 0x04001B2A RID: 6954
			ACTIVE,
			// Token: 0x04001B2B RID: 6955
			BACKGROUND,
			// Token: 0x04001B2C RID: 6956
			WILLGOBACKGROUND,
			// Token: 0x04001B2D RID: 6957
			WILLGOFOREGROUND,
			// Token: 0x04001B2E RID: 6958
			MEMORYWARNING,
			// Token: 0x04001B2F RID: 6959
			UPDATEDSOURCE
		}
	}
}
