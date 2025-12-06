using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000A05 RID: 2565
public class ParabolicMovement : MonoBehaviour
{
	// Token: 0x06004C0C RID: 19468 RVA: 0x00155594 File Offset: 0x00153794
	public void StartMovement(SpringParabolicParams spp)
	{
		this.RemoveOtherParabolicMovement();
		this._dcc = base.GetComponent<DragonCharacterController>();
		this._dcc.DragonInputsController.IgnoreInput = true;
		this._dcc.DragonCollisionController.IsInmune = true;
		this.Start = base.transform.position;
		this.Dest = spp.Dest.transform.position;
		this.Height = spp.Height;
		this.TravelTime = spp.TravelTime;
		this._time = 0f;
		this._moving = true;
	}

	// Token: 0x06004C0D RID: 19469 RVA: 0x00155628 File Offset: 0x00153828
	public void FinishMovement()
	{
		this._dcc = base.GetComponent<DragonCharacterController>();
		this._dcc.DragonInputsController.IgnoreInput = false;
		this._dcc.DragonCollisionController.IsInmune = false;
		this._dcc.DragonMovementController.SetYSpeed(0f);
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x06004C0E RID: 19470 RVA: 0x00155680 File Offset: 0x00153880
	private void FixedUpdate()
	{
		if (this._moving)
		{
			this._time += Time.deltaTime;
			if (this._time < this.TravelTime)
			{
				Vector3 pos = Vector3.Lerp(this.Start, this.Dest, this._time / this.TravelTime);
				pos.y += Mathf.Sin(3.1415927f * (this._time / this.TravelTime)) * this.Height;
				this._dcc.DragonMovementController.MoveDragonToPosition(pos);
			}
			else
			{
				this._moving = false;
				this.FinishMovement();
			}
		}
	}

	// Token: 0x06004C0F RID: 19471 RVA: 0x0015572C File Offset: 0x0015392C
	private void RemoveOtherParabolicMovement()
	{
		List<ParabolicMovement> list = base.GetComponents<ParabolicMovement>().ToList<ParabolicMovement>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != this)
			{
				UnityEngine.Object.Destroy(list[i]);
			}
		}
	}

	// Token: 0x04003BAB RID: 15275
	private DragonCharacterController _dcc;

	// Token: 0x04003BAC RID: 15276
	private Vector3 Start;

	// Token: 0x04003BAD RID: 15277
	private Vector3 Dest;

	// Token: 0x04003BAE RID: 15278
	private float Height;

	// Token: 0x04003BAF RID: 15279
	private float TravelTime;

	// Token: 0x04003BB0 RID: 15280
	private float _time;

	// Token: 0x04003BB1 RID: 15281
	private bool _moving;
}
