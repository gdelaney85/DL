using System;
using UnityEngine;

// Token: 0x02000B93 RID: 2963
public class TopColliderBox : MonoBehaviour
{
	// Token: 0x0600594D RID: 22861 RVA: 0x00196314 File Offset: 0x00194514
	private void FixedUpdate()
	{
		this._collider.enabled = this.box.CanMoveOver();
		if (this._isOnBox)
		{
			Vector3 position = base.transform.parent.GetComponent<Rigidbody>().position;
			this._character.Move(position - this._lastPosition);
			this._lastPosition = position;
		}
	}

	// Token: 0x0600594E RID: 22862 RVA: 0x00196378 File Offset: 0x00194578
	private void OnTriggerStay(Collider other)
	{
		if (this.box.CanMoveOver() && !this._isOnBox && other.CompareTag("Player"))
		{
			this._isOnBox = true;
			this._character = other.GetComponent<CharacterController>();
			this._lastPosition = base.transform.parent.GetComponent<Rigidbody>().position;
		}
	}

	// Token: 0x0600594F RID: 22863 RVA: 0x001963E0 File Offset: 0x001945E0
	private void OnTriggerExit(Collider other)
	{
		if (this.box.CanMoveOver() && this._isOnBox && other.CompareTag("Player"))
		{
			this._isOnBox = false;
			this._character = null;
		}
	}

	// Token: 0x04004AB1 RID: 19121
	public BoxCollider _collider;

	// Token: 0x04004AB2 RID: 19122
	public Box box;

	// Token: 0x04004AB3 RID: 19123
	private CharacterController _character;

	// Token: 0x04004AB4 RID: 19124
	private Vector3 _lastPosition;

	// Token: 0x04004AB5 RID: 19125
	private bool _isOnBox;
}
