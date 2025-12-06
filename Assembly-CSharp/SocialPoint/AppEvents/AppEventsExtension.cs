using System;
using System.Diagnostics;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	// Token: 0x02000442 RID: 1090
	public static class AppEventsExtension
	{
		// Token: 0x06002440 RID: 9280 RVA: 0x000AD1F4 File Offset: 0x000AB3F4
		public static void QuitGame(this IAppEvents events)
		{
			PlayerPrefs.Save();
			events.TriggerApplicationQuit();
			try
			{
				AndroidContext.CurrentActivity.Call("finishAndRemoveTask", new object[0]);
			}
			catch (Exception)
			{
			}
			Process.GetCurrentProcess().Kill();
		}
	}
}
