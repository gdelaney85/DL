using System;
using UnityEngine;

// Token: 0x02000B8E RID: 2958
public class SwitchButtonTrigger : MonoBehaviour
{
	// Token: 0x06005937 RID: 22839 RVA: 0x00195E20 File Offset: 0x00194020
	private void Start()
	{
		this.sB = base.GetComponentInParent<SwitchButton>();
	}

	// Token: 0x06005938 RID: 22840 RVA: 0x00195E30 File Offset: 0x00194030
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			this.sB.OnTriggerEnterButton(other);
		}
	}

	// Token: 0x06005939 RID: 22841 RVA: 0x00195E70 File Offset: 0x00194070
	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			this.sB.OnTriggerExitButton(other);
		}
	}

	// Token: 0x04004A9B RID: 19099
	private SwitchButton sB;
}
