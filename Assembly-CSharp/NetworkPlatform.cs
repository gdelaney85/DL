using System;
using UnityEngine;

// Token: 0x02000C12 RID: 3090
public class NetworkPlatform : MonoBehaviour
{
	// Token: 0x06005C9C RID: 23708 RVA: 0x001A6298 File Offset: 0x001A4498
	private void Start()
	{
		this._startPosition = Vector3.one * -1f;
	}

	// Token: 0x06005C9D RID: 23709 RVA: 0x001A62B0 File Offset: 0x001A44B0
	public void setPushedButton(NetworkPlatform.TypeMovement mov)
	{
		this._movement = mov;
		if (this._startPosition.x == -1f)
		{
			this._startPosition = base.transform.position;
			this._finalDistance = base.transform.position + this.distance * base.transform.right.x;
		}
	}

	// Token: 0x06005C9E RID: 23710 RVA: 0x001A6320 File Offset: 0x001A4520
	private void FixedUpdate()
	{
		float num = Vector3.Distance(base.transform.position, this._finalDistance);
		if (this._movement != NetworkPlatform.TypeMovement.None)
		{
			if (this._movement == NetworkPlatform.TypeMovement.Go)
			{
				if (num < 0.3f)
				{
					this._previousMovement = this._movement;
					this._movement = NetworkPlatform.TypeMovement.Wait;
				}
				else
				{
					base.transform.position += this.distance * base.transform.right.x * Time.fixedDeltaTime * (1f / this.time);
				}
			}
			else if (this._movement == NetworkPlatform.TypeMovement.Wait)
			{
				this._deltaTime += Time.deltaTime;
				if (this._deltaTime > 2f)
				{
					this._deltaTime = 0f;
					if (this._previousMovement == NetworkPlatform.TypeMovement.Go)
					{
						this._movement = NetworkPlatform.TypeMovement.Return;
					}
					else
					{
						this._movement = NetworkPlatform.TypeMovement.Go;
					}
				}
			}
			else if (this._movement == NetworkPlatform.TypeMovement.ReturnToStart)
			{
				num = Vector3.Distance(base.transform.position, this._startPosition);
				if (num < 0.3f)
				{
					this._movement = NetworkPlatform.TypeMovement.None;
				}
				else
				{
					base.transform.position -= this.distance * base.transform.right.x * Time.fixedDeltaTime * (1f / this.time);
				}
			}
			else
			{
				num = Vector3.Distance(base.transform.position, this._startPosition);
				if (num < 0.3f)
				{
					this._previousMovement = this._movement;
					this._movement = NetworkPlatform.TypeMovement.Wait;
				}
				else
				{
					base.transform.position -= this.distance * base.transform.right.x * Time.fixedDeltaTime * (1f / this.time);
				}
			}
		}
	}

	// Token: 0x06005C9F RID: 23711 RVA: 0x001A6548 File Offset: 0x001A4748
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			this._dCC = other.GetComponent<DragonCharacterController>();
			this._dCC.transform.parent = base.transform;
		}
	}

	// Token: 0x06005CA0 RID: 23712 RVA: 0x001A658C File Offset: 0x001A478C
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			this._dCC.transform.parent = null;
		}
	}

	// Token: 0x04004D44 RID: 19780
	public Vector3 distance;

	// Token: 0x04004D45 RID: 19781
	public float time;

	// Token: 0x04004D46 RID: 19782
	public bool activateAutomatically;

	// Token: 0x04004D47 RID: 19783
	private float _deltaTime;

	// Token: 0x04004D48 RID: 19784
	private DragonCharacterController _dCC;

	// Token: 0x04004D49 RID: 19785
	private Vector3 _finalDistance;

	// Token: 0x04004D4A RID: 19786
	private Vector3 _startPosition;

	// Token: 0x04004D4B RID: 19787
	private NetworkPlatform.TypeMovement _movement;

	// Token: 0x04004D4C RID: 19788
	private NetworkPlatform.TypeMovement _previousMovement;

	// Token: 0x02000C13 RID: 3091
	public enum TypeMovement
	{
		// Token: 0x04004D4E RID: 19790
		None,
		// Token: 0x04004D4F RID: 19791
		Go,
		// Token: 0x04004D50 RID: 19792
		Wait,
		// Token: 0x04004D51 RID: 19793
		Return,
		// Token: 0x04004D52 RID: 19794
		ReturnToStart
	}
}
