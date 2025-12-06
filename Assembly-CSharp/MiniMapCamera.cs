using System;
using UnityEngine;

// Token: 0x020008FF RID: 2303
public class MiniMapCamera : MonoBehaviour
{
	// Token: 0x060040DF RID: 16607 RVA: 0x0011AB48 File Offset: 0x00118D48
	private void Start()
	{
		this._player = GameObject.FindGameObjectWithTag("Player");
	}

	// Token: 0x060040E0 RID: 16608 RVA: 0x0011AB5C File Offset: 0x00118D5C
	public void attachPlayer()
	{
		this._player = GameObject.FindGameObjectWithTag("Player");
		base.transform.parent = this._player.transform;
		base.transform.localPosition = Vector3.zero + Vector3.up * 40f;
		base.transform.localRotation = Quaternion.Euler(Vector3.right * 90f);
		base.transform.parent = null;
	}

	// Token: 0x060040E1 RID: 16609 RVA: 0x0011ABE0 File Offset: 0x00118DE0
	private void Update()
	{
		Vector3 position = base.transform.position;
		position.x = this._player.transform.position.x;
		position.z = this._player.transform.position.z;
		base.transform.position = position;
	}

	// Token: 0x040033C8 RID: 13256
	private GameObject _player;
}
