using System;
using UnityEngine;

// Token: 0x02000D58 RID: 3416
public class FunnelTrigger : MonoBehaviour
{
	// Token: 0x06006566 RID: 25958 RVA: 0x001DBF38 File Offset: 0x001DA138
	private void Start()
	{
		this._id = base.gameObject.name;
	}

	// Token: 0x06006567 RID: 25959 RVA: 0x001DBF4C File Offset: 0x001DA14C
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			Vector3 positionByFunner = base.transform.InverseTransformPoint(other.transform.position);
			if (this._trackingForwardAndBackward)
			{
				this.CheckForwardAndBackward(positionByFunner);
			}
			else
			{
				this.CheckForward(positionByFunner);
			}
		}
	}

	// Token: 0x06006568 RID: 25960 RVA: 0x001DBFA4 File Offset: 0x001DA1A4
	private void CheckForward(Vector3 positionByFunner)
	{
		if (positionByFunner.z > 0f)
		{
			base.transform.GetComponentInParent<FunnelController>().CheckUpdateFunner(this._id);
		}
	}

	// Token: 0x06006569 RID: 25961 RVA: 0x001DBFD0 File Offset: 0x001DA1D0
	private void CheckForwardAndBackward(Vector3 positionByFunner)
	{
		base.transform.GetComponentInParent<FunnelController>().CheckUpdateFunnerForwardAndBackward(base.gameObject, positionByFunner.z > 0f);
	}

	// Token: 0x040056EC RID: 22252
	private bool _trackingForwardAndBackward;

	// Token: 0x040056ED RID: 22253
	private string _id;
}
