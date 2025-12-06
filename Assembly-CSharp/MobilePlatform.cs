using System;
using UnityEngine;

// Token: 0x02000CBC RID: 3260
public class MobilePlatform : MonoBehaviour
{
	// Token: 0x0600606A RID: 24682 RVA: 0x001BF91C File Offset: 0x001BDB1C
	private void Start()
	{
		this._player = GameObject.FindGameObjectWithTag("Player");
		Vector3 direction = this.getDirection();
		iTween.MoveTo(base.gameObject, iTween.Hash(new object[]
		{
			"position",
			direction * this.movement + base.transform.position,
			"time",
			this.time,
			"delay",
			3f,
			"looptype",
			"pingPong",
			"easetype",
			"easeInOutQuart"
		}));
	}

	// Token: 0x0600606B RID: 24683 RVA: 0x001BF9D0 File Offset: 0x001BDBD0
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && this._firstEnter)
		{
			this._firstEnter = false;
			this._player.transform.parent = base.transform;
		}
	}

	// Token: 0x0600606C RID: 24684 RVA: 0x001BFA18 File Offset: 0x001BDC18
	private void OnTriggerExit(Collider other)
	{
		if (this._player.transform.parent)
		{
			this._firstEnter = true;
			this._player.transform.parent = null;
		}
	}

	// Token: 0x0600606D RID: 24685 RVA: 0x001BFA58 File Offset: 0x001BDC58
	private Vector3 getDirection()
	{
		Vector3 result = Vector3.zero;
		switch (this.directionType)
		{
		case MobilePlatform.typeDirection.Forward:
			result = base.transform.forward;
			break;
		case MobilePlatform.typeDirection.Right:
			result = base.transform.right;
			break;
		case MobilePlatform.typeDirection.Up:
			result = base.transform.up;
			break;
		}
		return result;
	}

	// Token: 0x040051EA RID: 20970
	public MobilePlatform.typeDirection directionType;

	// Token: 0x040051EB RID: 20971
	public float movement = 5f;

	// Token: 0x040051EC RID: 20972
	public float time = 3f;

	// Token: 0x040051ED RID: 20973
	private GameObject _player;

	// Token: 0x040051EE RID: 20974
	private bool _firstEnter = true;

	// Token: 0x02000CBD RID: 3261
	public enum typeDirection
	{
		// Token: 0x040051F0 RID: 20976
		Forward,
		// Token: 0x040051F1 RID: 20977
		Right,
		// Token: 0x040051F2 RID: 20978
		Up
	}
}
