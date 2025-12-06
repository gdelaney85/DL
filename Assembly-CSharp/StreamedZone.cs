using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008D2 RID: 2258
public class StreamedZone : MonoBehaviour
{
	// Token: 0x06003FB4 RID: 16308 RVA: 0x00111F8C File Offset: 0x0011018C
	public static void SetStreamZone(GameObject streamedZone, StreamTrigger owner, bool startActive)
	{
		StreamedZone streamedZone2 = streamedZone.GetComponent<StreamedZone>();
		if (streamedZone2 == null)
		{
			streamedZone2 = streamedZone.AddComponent<StreamedZone>();
		}
		if (!streamedZone2.IsOwnedBy(owner))
		{
			streamedZone2.SetOwner(owner, startActive);
		}
		streamedZone2.UpdateState();
	}

	// Token: 0x06003FB5 RID: 16309 RVA: 0x00111FD0 File Offset: 0x001101D0
	public static void SetZoneEnabled(GameObject go, StreamTrigger owner, bool enabled)
	{
		StreamedZone component = go.GetComponent<StreamedZone>();
		if (component != null)
		{
			component.SetEnabled(owner, enabled);
			component.UpdateState();
		}
	}

	// Token: 0x06003FB6 RID: 16310 RVA: 0x00112000 File Offset: 0x00110200
	private bool IsOwnedBy(StreamTrigger streamTrigger)
	{
		foreach (StreamTrigger x in this._ownerState.Keys)
		{
			if (x == streamTrigger)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003FB7 RID: 16311 RVA: 0x0011207C File Offset: 0x0011027C
	private void SetOwner(StreamTrigger streamTrigger, bool startActive)
	{
		this._ownerState[streamTrigger] = startActive;
	}

	// Token: 0x06003FB8 RID: 16312 RVA: 0x0011208C File Offset: 0x0011028C
	private void SetEnabled(StreamTrigger owner, bool enabled)
	{
		if (this.IsOwnedBy(owner))
		{
			this._ownerState[owner] = enabled;
		}
	}

	// Token: 0x06003FB9 RID: 16313 RVA: 0x001120A8 File Offset: 0x001102A8
	private void UpdateState()
	{
		bool flag = false;
		foreach (bool flag2 in this._ownerState.Values)
		{
			flag = (flag || flag2);
		}
		if (base.gameObject.activeSelf && !flag)
		{
			base.gameObject.SetActive(false);
		}
		else if (!base.gameObject.activeSelf && flag)
		{
			base.gameObject.SetActive(true);
		}
	}

	// Token: 0x04003234 RID: 12852
	private Dictionary<StreamTrigger, bool> _ownerState = new Dictionary<StreamTrigger, bool>();
}
