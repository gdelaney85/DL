using System;
using UnityEngine;

// Token: 0x020004B2 RID: 1202
public class CursorUI : MonoBehaviour
{
	// Token: 0x06002760 RID: 10080 RVA: 0x000BA4D0 File Offset: 0x000B86D0
	private void Update()
	{
		if (this.padNavUI && this.padNavUI.focusObject)
		{
			float num = (!(GameController.instance != null)) ? Time.deltaTime : Time.fixedDeltaTime;
			base.transform.position = Vector3.Lerp(base.transform.position, this.padNavUI.focusObject.transform.position, num * CursorUI.Kcursor);
			Vector3 vector = base.transform.rotation.eulerAngles;
			Vector3 b = vector;
			b.z = this._rotation;
			vector = Vector3.Lerp(vector, b, num * CursorUI.Kcursor);
			base.transform.rotation = Quaternion.Euler(vector);
		}
	}

	// Token: 0x06002761 RID: 10081 RVA: 0x000BA59C File Offset: 0x000B879C
	public void CheckEnabledCursor()
	{
		if (!ProxyPadController.Instance.PadControlManager.GamePadIsConnected() && (this.CursorEnabled || base.gameObject.activeSelf))
		{
			this.CursorEnabled = false;
			base.gameObject.SetActive(false);
			return;
		}
		if (base.gameObject.activeSelf != this.CursorEnabled)
		{
			base.gameObject.SetActive(this.CursorEnabled);
		}
	}

	// Token: 0x06002762 RID: 10082 RVA: 0x000BA614 File Offset: 0x000B8814
	public void EnableArrow(bool enabled, Transform focus)
	{
		if (this.CursorEnabled != enabled)
		{
			this.CursorEnabled = enabled;
			if (enabled)
			{
				base.transform.position = focus.position;
			}
		}
	}

	// Token: 0x06002763 RID: 10083 RVA: 0x000BA64C File Offset: 0x000B884C
	public void SetRotation(float rotation, UIButton b)
	{
		UIPanel componentInParent = base.GetComponentInParent<UIPanel>();
		if (componentInParent)
		{
			int layer = b.gameObject.layer;
			if (LayerMask.LayerToName(layer) == "JoystickGUI" || LayerMask.LayerToName(layer) == "GUILevel2")
			{
				layer = LayerMask.NameToLayer("GUILevel9");
			}
			componentInParent.transform.ChangeLayerAndChildrens(layer);
			componentInParent.depth = 400;
		}
		this._rotation = rotation;
	}

	// Token: 0x04001C42 RID: 7234
	private static readonly float Kcursor = 6.2f;

	// Token: 0x04001C43 RID: 7235
	[HideInInspector]
	public IPadNavigationUI padNavUI;

	// Token: 0x04001C44 RID: 7236
	[HideInInspector]
	public bool CursorEnabled;

	// Token: 0x04001C45 RID: 7237
	private float _rotation;
}
