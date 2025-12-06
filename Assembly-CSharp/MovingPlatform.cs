using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000CC0 RID: 3264
[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
	// Token: 0x0600607E RID: 24702 RVA: 0x001C0448 File Offset: 0x001BE648
	private void Start()
	{
		this._origin = 0;
		this._dest = 1;
		base.GetComponent<Rigidbody>().isKinematic = true;
	}

	// Token: 0x0600607F RID: 24703 RVA: 0x001C0464 File Offset: 0x001BE664
	private void FixedUpdate()
	{
		if (!this.Quiet)
		{
			this.Move();
		}
	}

	// Token: 0x06006080 RID: 24704 RVA: 0x001C0478 File Offset: 0x001BE678
	private void OnDrawGizmos()
	{
		if (this.MovingPositions.Count > 1)
		{
			bool flag = true;
			GameObject gameObject = null;
			foreach (GameObject gameObject2 in this.MovingPositions)
			{
				if (flag)
				{
					gameObject = gameObject2;
					flag = false;
				}
				else
				{
					Gizmos.color = Color.blue;
					Gizmos.DrawLine(gameObject.transform.position, gameObject2.transform.position);
					gameObject = gameObject2;
				}
			}
		}
	}

	// Token: 0x06006081 RID: 24705 RVA: 0x001C0524 File Offset: 0x001BE724
	private void Move()
	{
		this._timeCount += Time.fixedDeltaTime;
		float num = Vector3.Distance(this.MovingPositions[this._origin].transform.position, this.MovingPositions[this._dest].transform.position) / this.Speed;
		Vector3 position = Vector3.Lerp(this.MovingPositions[this._origin].transform.position, this.MovingPositions[this._dest].transform.position, this._timeCount / num);
		base.GetComponent<Rigidbody>().MovePosition(position);
		if (this._timeCount / num >= 1f)
		{
			base.StartCoroutine(this.changeDest());
		}
	}

	// Token: 0x06006082 RID: 24706 RVA: 0x001C05F8 File Offset: 0x001BE7F8
	private IEnumerator changeDest()
	{
		this.Quiet = true;
		yield return new WaitForSeconds(this.QuietTime);
		this._timeCount = 0f;
		this._origin = this._dest;
		this._dest = (this._dest + 1) % this.MovingPositions.Count;
		this.Quiet = false;
		yield break;
	}

	// Token: 0x0400520D RID: 21005
	public List<GameObject> MovingPositions;

	// Token: 0x0400520E RID: 21006
	public float QuietTime = 1f;

	// Token: 0x0400520F RID: 21007
	public float Speed = 1f;

	// Token: 0x04005210 RID: 21008
	public bool Quiet;

	// Token: 0x04005211 RID: 21009
	private int _origin;

	// Token: 0x04005212 RID: 21010
	private int _dest;

	// Token: 0x04005213 RID: 21011
	private float _timeCount;
}
