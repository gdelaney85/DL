using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000BC1 RID: 3009
public class CircleButtonController : MonoBehaviour
{
	// Token: 0x06005A64 RID: 23140 RVA: 0x0019BB4C File Offset: 0x00199D4C
	private void Start()
	{
		this._fingerReferences = new Dictionary<int, CircleButtonExtended>();
	}

	// Token: 0x06005A65 RID: 23141 RVA: 0x0019BB5C File Offset: 0x00199D5C
	private void Update()
	{
		this.ProcessTouches();
	}

	// Token: 0x06005A66 RID: 23142 RVA: 0x0019BB64 File Offset: 0x00199D64
	public void ResetButtons()
	{
		foreach (KeyValuePair<int, CircleButtonExtended> keyValuePair in this._fingerReferences)
		{
			keyValuePair.Value.OnButtonInteraction(false);
		}
		this._fingerReferences.Clear();
	}

	// Token: 0x06005A67 RID: 23143 RVA: 0x0019BBDC File Offset: 0x00199DDC
	private void ProcessTouches()
	{
		Touch[] touches = Input.touches;
		foreach (Touch touch in touches)
		{
			if (touch.phase == TouchPhase.Began)
			{
				CircleButtonExtended circleButtonExtended = this.ProcessTouchBegan(touch.position);
				if (circleButtonExtended != null)
				{
					circleButtonExtended.OnButtonInteraction(true);
					this._fingerReferences[touch.fingerId] = circleButtonExtended;
				}
			}
			if (touch.phase == TouchPhase.Ended && this._fingerReferences.ContainsKey(touch.fingerId) && this._fingerReferences[touch.fingerId] != null)
			{
				this._fingerReferences[touch.fingerId].OnButtonInteraction(false);
				this._fingerReferences.Remove(touch.fingerId);
			}
		}
	}

	// Token: 0x06005A68 RID: 23144 RVA: 0x0019BCC4 File Offset: 0x00199EC4
	private CircleButtonExtended ProcessTouchBegan(Vector2 screenPosition)
	{
		float num = float.PositiveInfinity;
		CircleButtonExtended result = null;
		int layerMask = 1 << LayerMask.NameToLayer("JoystickGUI") | 1 << LayerMask.NameToLayer("GUILevel7");
		Ray ray = this.InterfaceCamera.ScreenPointToRay(screenPosition);
		Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 1000f);
		RaycastHit[] array = Physics.RaycastAll(ray, 100f, layerMask);
		foreach (RaycastHit raycastHit in array)
		{
			CircleButtonExtended component = raycastHit.collider.GetComponent<CircleButtonExtended>();
			if (component)
			{
				Vector3 position = raycastHit.collider.transform.position;
				Vector3 point = raycastHit.point;
				float num2 = Vector2.Distance(new Vector2(position.x, position.y), new Vector2(point.x, point.y)) - component.ButtonRadius;
				if (num2 < num)
				{
					num = num2;
					result = component;
				}
			}
		}
		return result;
	}

	// Token: 0x04004B47 RID: 19271
	public Camera InterfaceCamera;

	// Token: 0x04004B48 RID: 19272
	private Dictionary<int, CircleButtonExtended> _fingerReferences;
}
