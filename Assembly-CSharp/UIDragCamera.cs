using System;
using UnityEngine;

// Token: 0x020002B3 RID: 691
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Drag Camera")]
public class UIDragCamera : MonoBehaviour
{
	// Token: 0x060015CB RID: 5579 RVA: 0x00051454 File Offset: 0x0004F654
	private void Awake()
	{
		if (this.draggableCamera == null)
		{
			this.draggableCamera = NGUITools.FindInParents<UIDraggableCamera>(base.gameObject);
		}
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x00051484 File Offset: 0x0004F684
	private void OnPress(bool isPressed)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggableCamera != null)
		{
			this.draggableCamera.Press(isPressed);
		}
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x000514CC File Offset: 0x0004F6CC
	private void OnDrag(Vector2 delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggableCamera != null)
		{
			this.draggableCamera.Drag(delta);
		}
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x00051514 File Offset: 0x0004F714
	private void OnScroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggableCamera != null)
		{
			this.draggableCamera.Scroll(delta);
		}
	}

	// Token: 0x04000F94 RID: 3988
	public UIDraggableCamera draggableCamera;
}
