using System;
using UnityEngine;

// Token: 0x02000BDD RID: 3037
public class MovementObstacle : Obstacle
{
	// Token: 0x06005B48 RID: 23368 RVA: 0x0019F200 File Offset: 0x0019D400
	private void Start()
	{
		this._startPosition = base.transform.position;
		this._canMove = true;
		if (this.pathObject)
		{
			if (this.delay > 0f)
			{
				this._maxTimeWaiting = this.delay;
				this._callback = new Action(this.StartConfiguration);
				this._waitToNextPoint = true;
				this._canMove = false;
			}
			else
			{
				this.StartConfiguration();
			}
		}
	}

	// Token: 0x06005B49 RID: 23369 RVA: 0x0019F27C File Offset: 0x0019D47C
	private void FixedUpdate()
	{
		if (this._canMove && this.pathObject)
		{
			this._fixedDeltaTime += Time.deltaTime;
			Vector3 position = Vector3.Lerp(this._startPosition, this.pathObject.GetChild(this._idPathObject % this.pathObject.childCount).position, this._fixedDeltaTime / this.TimeM);
			base.transform.GetComponent<Rigidbody>().MovePosition(position);
			if (this._fixedDeltaTime >= this.TimeM)
			{
				base.transform.GetComponent<Rigidbody>().MovePosition(this.pathObject.GetChild(this._idPathObject % this.pathObject.childCount).position);
				this.NextPoint(false);
			}
		}
	}

	// Token: 0x06005B4A RID: 23370 RVA: 0x0019F34C File Offset: 0x0019D54C
	private void Update()
	{
		this.CheckNextPoint();
	}

	// Token: 0x06005B4B RID: 23371 RVA: 0x0019F354 File Offset: 0x0019D554
	private void CheckNextPoint()
	{
		if (this._waitToNextPoint)
		{
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime >= this._maxTimeWaiting)
			{
				this._waitToNextPoint = false;
				this._deltaTime = 0f;
				if (this._callback != null)
				{
					this._callback();
				}
			}
		}
	}

	// Token: 0x06005B4C RID: 23372 RVA: 0x0019F3B8 File Offset: 0x0019D5B8
	private void StartConfiguration()
	{
		this._canMove = true;
		this.NextPoint(true);
	}

	// Token: 0x06005B4D RID: 23373 RVA: 0x0019F3C8 File Offset: 0x0019D5C8
	private void NextPoint(bool firstPoint = false)
	{
		if (!firstPoint)
		{
			this._idPathObject++;
		}
		int index = this._idPathObject % this.pathObject.childCount;
		float time = this.pathObject.GetChild(index).GetComponent<PlatformPathNode>().Time;
		if (time != -1f)
		{
			this.TimeM = time;
		}
		float waitingTime = this.pathObject.GetChild(index).GetComponent<PlatformPathNode>().WaitingTime;
		if (waitingTime != -1f)
		{
			this.delay = waitingTime;
		}
		this._canMove = false;
		this._waitToNextPoint = true;
		this._maxTimeWaiting = this.delay;
		this._deltaTime = 0f;
		this._callback = delegate()
		{
			this._canMove = true;
			this._fixedDeltaTime = 0f;
			this._startPosition = base.transform.position;
		};
	}

	// Token: 0x06005B4E RID: 23374 RVA: 0x0019F488 File Offset: 0x0019D688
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

	// Token: 0x04004BDF RID: 19423
	public Transform pathObject;

	// Token: 0x04004BE0 RID: 19424
	public float TimeM = 1f;

	// Token: 0x04004BE1 RID: 19425
	public float delay = 1f;

	// Token: 0x04004BE2 RID: 19426
	private int _idPathObject;

	// Token: 0x04004BE3 RID: 19427
	private bool _canMove;

	// Token: 0x04004BE4 RID: 19428
	private float _fixedDeltaTime;

	// Token: 0x04004BE5 RID: 19429
	private Vector3 _startPosition;

	// Token: 0x04004BE6 RID: 19430
	private bool _waitToNextPoint;

	// Token: 0x04004BE7 RID: 19431
	private float _deltaTime;

	// Token: 0x04004BE8 RID: 19432
	private float _maxTimeWaiting;

	// Token: 0x04004BE9 RID: 19433
	private Action _callback;
}
