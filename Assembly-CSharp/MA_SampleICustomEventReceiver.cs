using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x0200020B RID: 523
public class MA_SampleICustomEventReceiver : MonoBehaviour, ICustomEventReceiver
{
	// Token: 0x060010CE RID: 4302 RVA: 0x00034A94 File Offset: 0x00032C94
	private void Awake()
	{
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x00034A98 File Offset: 0x00032C98
	private void Start()
	{
		this.CheckForIllegalCustomEvents();
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x00034AA0 File Offset: 0x00032CA0
	private void OnEnable()
	{
		this.RegisterReceiver();
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x00034AA8 File Offset: 0x00032CA8
	private void OnDisable()
	{
		this.UnregisterReceiver();
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x00034AB0 File Offset: 0x00032CB0
	public void CheckForIllegalCustomEvents()
	{
		for (int i = 0; i < this._eventsSubscribedTo.Count; i++)
		{
			string customEventName = this._eventsSubscribedTo[i];
			if (!MasterAudio.CustomEventExists(customEventName))
			{
				Debug.LogError("Custom Event, listened to by '" + base.name + "', could not be found in MasterAudio.");
			}
		}
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x00034B0C File Offset: 0x00032D0C
	public void ReceiveEvent(string customEventName, Vector3 originPoint)
	{
		if (customEventName != null)
		{
			if (MA_SampleICustomEventReceiver.<>f__switch$map3 == null)
			{
				MA_SampleICustomEventReceiver.<>f__switch$map3 = new Dictionary<string, int>(2)
				{
					{
						"PlayerMoved",
						0
					},
					{
						"PlayerStoppedMoving",
						1
					}
				};
			}
			int num;
			if (MA_SampleICustomEventReceiver.<>f__switch$map3.TryGetValue(customEventName, out num))
			{
				if (num != 0)
				{
					if (num == 1)
					{
						Debug.Log("PlayerStoppedMoving event recieved by '" + base.name + "'.");
					}
				}
				else
				{
					Debug.Log("PlayerMoved event recieved by '" + base.name + "'.");
				}
			}
		}
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x00034BB4 File Offset: 0x00032DB4
	public bool SubscribesToEvent(string customEventName)
	{
		return !string.IsNullOrEmpty(customEventName) && this._eventsSubscribedTo.Contains(customEventName);
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x00034BD0 File Offset: 0x00032DD0
	public void RegisterReceiver()
	{
		MasterAudio.AddCustomEventReceiver(this, base.transform);
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x00034BE0 File Offset: 0x00032DE0
	public void UnregisterReceiver()
	{
		MasterAudio.RemoveCustomEventReceiver(this);
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x00034BE8 File Offset: 0x00032DE8
	public IList<AudioEventGroup> GetAllEvents()
	{
		List<AudioEventGroup> list = new List<AudioEventGroup>();
		for (int i = 0; i < this._eventsSubscribedTo.Count; i++)
		{
			list.Add(new AudioEventGroup
			{
				customEventName = this._eventsSubscribedTo[i]
			});
		}
		return list;
	}

	// Token: 0x040009C9 RID: 2505
	private readonly List<string> _eventsSubscribedTo = new List<string>
	{
		"PlayerMoved",
		"PlayerStoppedMoving"
	};
}
