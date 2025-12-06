using System;
using UnityEngine;

namespace Photon
{
	// Token: 0x02000374 RID: 884
	public class MonoBehaviour : MonoBehaviour
	{
		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001D4C RID: 7500 RVA: 0x0008C734 File Offset: 0x0008A934
		public PhotonView photonView
		{
			get
			{
				if (this.pvCache == null)
				{
					this.pvCache = PhotonView.Get(this);
				}
				return this.pvCache;
			}
		}

		// Token: 0x04001684 RID: 5764
		private PhotonView pvCache;
	}
}
