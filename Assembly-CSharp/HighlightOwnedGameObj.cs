using System;
using Photon;
using UnityEngine;

// Token: 0x020003A1 RID: 929
[RequireComponent(typeof(PhotonView))]
public class HighlightOwnedGameObj : Photon.MonoBehaviour
{
	// Token: 0x06001EF5 RID: 7925 RVA: 0x00093218 File Offset: 0x00091418
	private void Update()
	{
		if (base.photonView.isMine)
		{
			if (this.markerTransform == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.PointerPrefab);
				gameObject.transform.parent = base.gameObject.transform;
				this.markerTransform = gameObject.transform;
			}
			Vector3 position = base.gameObject.transform.position;
			this.markerTransform.position = new Vector3(position.x, position.y + this.Offset, position.z);
			this.markerTransform.rotation = Quaternion.identity;
		}
		else if (this.markerTransform != null)
		{
			UnityEngine.Object.Destroy(this.markerTransform.gameObject);
			this.markerTransform = null;
		}
	}

	// Token: 0x0400179C RID: 6044
	public GameObject PointerPrefab;

	// Token: 0x0400179D RID: 6045
	public float Offset = 0.5f;

	// Token: 0x0400179E RID: 6046
	private Transform markerTransform;
}
