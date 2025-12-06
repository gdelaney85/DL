using System;
using UnityEngine;

// Token: 0x02000BFF RID: 3071
public class NetworkButton : MonoBehaviour
{
	// Token: 0x06005C0E RID: 23566 RVA: 0x001A2C10 File Offset: 0x001A0E10
	private void Start()
	{
		this._distanceDefault = base.transform.position.y;
	}

	// Token: 0x06005C0F RID: 23567 RVA: 0x001A2C38 File Offset: 0x001A0E38
	private void Update()
	{
		this.checkPositions();
	}

	// Token: 0x06005C10 RID: 23568 RVA: 0x001A2C40 File Offset: 0x001A0E40
	private void checkPositions()
	{
		NetworkButton.TypePressed typePressed = this._typePressed;
		if (typePressed != NetworkButton.TypePressed.up)
		{
			if (typePressed == NetworkButton.TypePressed.down)
			{
				this.updatePositionButton(true);
			}
		}
		else
		{
			this.updatePositionButton(false);
		}
	}

	// Token: 0x06005C11 RID: 23569 RVA: 0x001A2C80 File Offset: 0x001A0E80
	private void updatePositionButton(bool isDown)
	{
		if (isDown)
		{
			if (this._distanceDefault - base.transform.parent.transform.position.y >= 0.5f)
			{
				this._typePressed = NetworkButton.TypePressed.none;
			}
			else
			{
				base.transform.parent.transform.position -= Vector3.up * Time.deltaTime * 0.5f * 4f;
			}
		}
		else if (this._distanceDefault - base.transform.position.y < 0f)
		{
			this._typePressed = NetworkButton.TypePressed.none;
		}
		else
		{
			base.transform.parent.transform.position += Vector3.up * Time.deltaTime * 0.5f;
		}
	}

	// Token: 0x06005C12 RID: 23570 RVA: 0x001A2D80 File Offset: 0x001A0F80
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			this._typePressed = NetworkButton.TypePressed.down;
			this.platformActivate.GetComponent<NetworkPlatform>().setPushedButton(NetworkPlatform.TypeMovement.Go);
		}
	}

	// Token: 0x06005C13 RID: 23571 RVA: 0x001A2DB0 File Offset: 0x001A0FB0
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			this.platformActivate.GetComponent<NetworkPlatform>().setPushedButton(NetworkPlatform.TypeMovement.ReturnToStart);
			this._typePressed = NetworkButton.TypePressed.up;
		}
	}

	// Token: 0x04004CAD RID: 19629
	private const float maxTimeDown = 0.25f;

	// Token: 0x04004CAE RID: 19630
	private const float maxDistance = 0.5f;

	// Token: 0x04004CAF RID: 19631
	public GameObject platformActivate;

	// Token: 0x04004CB0 RID: 19632
	private float _distanceDefault;

	// Token: 0x04004CB1 RID: 19633
	private NetworkButton.TypePressed _typePressed;

	// Token: 0x02000C00 RID: 3072
	private enum TypePressed
	{
		// Token: 0x04004CB3 RID: 19635
		none,
		// Token: 0x04004CB4 RID: 19636
		up,
		// Token: 0x04004CB5 RID: 19637
		down
	}
}
