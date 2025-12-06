using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008D1 RID: 2257
public class StreamTrigger : MonoBehaviour
{
	// Token: 0x06003FB0 RID: 16304 RVA: 0x00111D50 File Offset: 0x0010FF50
	private void Start()
	{
		this._renderer = base.GetComponent<MeshRenderer>();
		if (this._renderer)
		{
			this._renderer.enabled = false;
		}
		if (this.parentObject == null)
		{
			this.parentObject = base.transform;
		}
		StreamedZone.SetStreamZone(this.parentObject.gameObject, this, this.StartLoaded);
		foreach (Transform transform in this.extraParentObjects)
		{
			StreamedZone.SetStreamZone(transform.gameObject, this, this.StartLoaded);
		}
	}

	// Token: 0x06003FB1 RID: 16305 RVA: 0x00111E20 File Offset: 0x00110020
	private void OnTriggerEnter(Collider other)
	{
		if (!this._isActive && other.CompareTag("Player"))
		{
			this._isActive = true;
			StreamedZone.SetZoneEnabled(this.parentObject.gameObject, this, this._isActive);
			foreach (Transform transform in this.extraParentObjects)
			{
				StreamedZone.SetZoneEnabled(transform.gameObject, this, this._isActive);
			}
		}
	}

	// Token: 0x06003FB2 RID: 16306 RVA: 0x00111ECC File Offset: 0x001100CC
	private void OnTriggerExit(Collider other)
	{
		if (this._isActive && other.CompareTag("Player"))
		{
			this._isActive = false;
			StreamedZone.SetZoneEnabled(this.parentObject.gameObject, this, this._isActive);
			foreach (Transform transform in this.extraParentObjects)
			{
				StreamedZone.SetZoneEnabled(transform.gameObject, this, this._isActive);
			}
		}
	}

	// Token: 0x0400322F RID: 12847
	public bool StartLoaded;

	// Token: 0x04003230 RID: 12848
	public Transform parentObject;

	// Token: 0x04003231 RID: 12849
	public List<Transform> extraParentObjects;

	// Token: 0x04003232 RID: 12850
	private bool _isActive;

	// Token: 0x04003233 RID: 12851
	private MeshRenderer _renderer;
}
