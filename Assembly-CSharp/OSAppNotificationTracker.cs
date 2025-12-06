using System;
using UnityEngine;

// Token: 0x02000D68 RID: 3432
public class OSAppNotificationTracker : MonoBehaviour
{
	// Token: 0x06006703 RID: 26371 RVA: 0x001E36B8 File Offset: 0x001E18B8
	private void Awake()
	{
		if (OSAppNotificationTracker.Instance)
		{
			Debug.LogError("OSAppNotificationTracker instance already exists");
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			OSAppNotificationTracker.Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	// Token: 0x06006704 RID: 26372 RVA: 0x001E3700 File Offset: 0x001E1900
	private void OnApplicationPause(bool pauseStatus)
	{
		if (!pauseStatus)
		{
			this.OnWillReturnFromPause();
		}
		else
		{
			this.OnWillGoPause();
		}
	}

	// Token: 0x06006705 RID: 26373 RVA: 0x001E371C File Offset: 0x001E191C
	private void OnWillGoPause()
	{
		if (this.ReadyToPlayVideo)
		{
			this.ReadyToPlayVideo = false;
			this._playingVideo = true;
			ServiceLocator.Instance.Breadcrumbs.Log("Load video tutorial.");
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventStartVideo);
		}
	}

	// Token: 0x06006706 RID: 26374 RVA: 0x001E3768 File Offset: 0x001E1968
	private void OnWillReturnFromPause()
	{
		if (this._playingVideo)
		{
			ServiceLocator.Instance.Breadcrumbs.Log("Finish video tutorial.");
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventEndVideo);
			this._playingVideo = false;
		}
	}

	// Token: 0x040058EC RID: 22764
	public static OSAppNotificationTracker Instance;

	// Token: 0x040058ED RID: 22765
	public bool ReadyToPlayVideo;

	// Token: 0x040058EE RID: 22766
	private bool _playingVideo;
}
