using System;
using UnityEngine;

// Token: 0x02000ADA RID: 2778
public class NGUIButtonController : MonoBehaviour
{
	// Token: 0x06005225 RID: 21029 RVA: 0x0017AF18 File Offset: 0x00179118
	public static void LockAndroidBackButton(bool lockAndroid)
	{
		if (!UIController.IsValid)
		{
			return;
		}
		if (lockAndroid)
		{
			UIController.Instance.LockBackButton();
		}
		else
		{
			UIController.Instance.UnLockBackButton();
		}
	}
}
