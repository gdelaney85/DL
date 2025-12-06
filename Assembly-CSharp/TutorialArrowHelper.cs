using System;
using UnityEngine;

// Token: 0x02000D6D RID: 3437
public class TutorialArrowHelper : MonoBehaviour
{
	// Token: 0x06006783 RID: 26499 RVA: 0x001E4E4C File Offset: 0x001E304C
	private void Start()
	{
		this.r = this.GetRoot(base.transform);
		this.toolFake = new GameObject("ToolFake");
		this.toolFake.transform.parent = base.transform.parent;
		this.toolFake.transform.localScale = Vector3.one;
		this.toolFake.transform.position = this.toolFake.transform.position;
	}

	// Token: 0x06006784 RID: 26500 RVA: 0x001E4ECC File Offset: 0x001E30CC
	public UIRoot GetRoot(Transform t)
	{
		UIRoot component = t.GetComponent<UIRoot>();
		if (component)
		{
			return component;
		}
		return this.GetRoot(t.parent);
	}

	// Token: 0x06006785 RID: 26501 RVA: 0x001E4EFC File Offset: 0x001E30FC
	private void Update()
	{
		if (string.IsNullOrEmpty(this.nameElementToPoint))
		{
			return;
		}
		if (this.elementToPoint == null)
		{
			this.elementToPoint = GameObject.Find(this.nameElementToPoint);
			if (this.elementToPoint == null)
			{
				return;
			}
		}
		this.toolFake.transform.position = this.elementToPoint.transform.position;
		Vector3 localPosition = this.toolFake.transform.localPosition;
		Vector3 localPosition2 = base.transform.localPosition;
		float num = (localPosition2.x - localPosition.x) / (float)this.r.manualWidth;
		float num2 = (localPosition2.y - localPosition.y) / (float)this.r.manualHeight;
		Debug.LogError(string.Concat(new object[]
		{
			"X: ",
			num,
			"    Y: ",
			num2
		}));
	}

	// Token: 0x04005917 RID: 22807
	public string nameElementToPoint = string.Empty;

	// Token: 0x04005918 RID: 22808
	private UIRoot r;

	// Token: 0x04005919 RID: 22809
	private GameObject toolFake;

	// Token: 0x0400591A RID: 22810
	private GameObject elementToPoint;
}
