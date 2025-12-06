using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000BDE RID: 3038
public class MovingObject : MonoBehaviour
{
	// Token: 0x06005B51 RID: 23377 RVA: 0x0019F618 File Offset: 0x0019D818
	private void Start()
	{
		this._startPosition = base.transform.position;
		this._canMove = true;
		if (this.pathObject)
		{
			base.StartCoroutine(this.StartConfiguration());
		}
	}

	// Token: 0x06005B52 RID: 23378 RVA: 0x0019F65C File Offset: 0x0019D85C
	private void FixedUpdate()
	{
		if (this._canMove && this.pathObject)
		{
			this._fixedDeltaTime += Time.fixedDeltaTime;
			Vector3 position = Vector3.Lerp(this._startPosition, this.pathObject.GetChild(this._idPathObject % this.pathObject.childCount).position, this._fixedDeltaTime / this.TimeM);
			base.transform.GetComponent<Rigidbody>().MovePosition(position);
		}
	}

	// Token: 0x06005B53 RID: 23379 RVA: 0x0019F6E4 File Offset: 0x0019D8E4
	private IEnumerator StartConfiguration()
	{
		yield return new WaitForSeconds(this.delay);
		base.StartCoroutine(this.NextPoint());
		yield break;
	}

	// Token: 0x06005B54 RID: 23380 RVA: 0x0019F700 File Offset: 0x0019D900
	private IEnumerator NextPoint()
	{
		this._idPathObject++;
		int index = this._idPathObject % this.pathObject.childCount;
		float t = this.pathObject.GetChild(index).GetComponent<PlatformPathNode>().Time;
		if (t != -1f)
		{
			this.TimeM = t;
		}
		float waitTime = this.pathObject.GetChild(index).GetComponent<PlatformPathNode>().WaitingTime;
		if (waitTime != -1f)
		{
			this.delay = waitTime;
		}
		this._canMove = false;
		yield return new WaitForSeconds(this.delay);
		this._canMove = true;
		this._fixedDeltaTime = 0f;
		this._startPosition = base.transform.position;
		yield return new WaitForSeconds(this.TimeM);
		yield return base.StartCoroutine(this.NextPoint());
		yield break;
	}

	// Token: 0x06005B55 RID: 23381 RVA: 0x0019F71C File Offset: 0x0019D91C
	protected void OnDrawGizmosPlatform()
	{
		if (this.pathObject && this.pathObject.childCount > 1)
		{
			bool flag = true;
			Transform transform = null;
			foreach (object obj in this.pathObject)
			{
				Transform transform2 = (Transform)obj;
				if (flag)
				{
					transform = transform2;
					flag = false;
				}
				else
				{
					Gizmos.color = Color.blue;
					if (transform != null && transform2 != null)
					{
						Gizmos.color = Color.blue;
						Gizmos.DrawLine(transform.transform.position, transform2.position);
						transform = transform2;
					}
				}
			}
		}
		if (this.pathObject != null && this.pathObject.childCount >= 3)
		{
			Gizmos.color = Color.red;
			Transform child = this.pathObject.GetChild(this.pathObject.childCount - 1);
			Gizmos.DrawLine(child.position, this.pathObject.GetChild(0).position);
		}
	}

	// Token: 0x04004BEA RID: 19434
	public Transform pathObject;

	// Token: 0x04004BEB RID: 19435
	public float TimeM = 1f;

	// Token: 0x04004BEC RID: 19436
	public float delay = 1f;

	// Token: 0x04004BED RID: 19437
	private int _idPathObject;

	// Token: 0x04004BEE RID: 19438
	private bool _canMove;

	// Token: 0x04004BEF RID: 19439
	private float _fixedDeltaTime;

	// Token: 0x04004BF0 RID: 19440
	private Vector3 _startPosition;
}
