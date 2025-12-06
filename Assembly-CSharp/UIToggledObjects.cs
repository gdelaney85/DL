using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002E1 RID: 737
[AddComponentMenu("NGUI/Interaction/Toggled Objects")]
public class UIToggledObjects : MonoBehaviour
{
	// Token: 0x06001731 RID: 5937 RVA: 0x0005B754 File Offset: 0x00059954
	private void Awake()
	{
		if (this.target != null)
		{
			if (this.activate.Count == 0 && this.deactivate.Count == 0)
			{
				if (this.inverse)
				{
					this.deactivate.Add(this.target);
				}
				else
				{
					this.activate.Add(this.target);
				}
			}
			else
			{
				this.target = null;
			}
		}
		UIToggle component = base.GetComponent<UIToggle>();
		EventDelegate.Add(component.onChange, new EventDelegate.Callback(this.Toggle));
	}

	// Token: 0x06001732 RID: 5938 RVA: 0x0005B7F0 File Offset: 0x000599F0
	public void Toggle()
	{
		bool value = UIToggle.current.value;
		if (base.enabled)
		{
			for (int i = 0; i < this.activate.Count; i++)
			{
				this.Set(this.activate[i], value);
			}
			for (int j = 0; j < this.deactivate.Count; j++)
			{
				this.Set(this.deactivate[j], !value);
			}
		}
	}

	// Token: 0x06001733 RID: 5939 RVA: 0x0005B874 File Offset: 0x00059A74
	private void Set(GameObject go, bool state)
	{
		if (go != null)
		{
			NGUITools.SetActive(go, state);
		}
	}

	// Token: 0x04001128 RID: 4392
	public List<GameObject> activate;

	// Token: 0x04001129 RID: 4393
	public List<GameObject> deactivate;

	// Token: 0x0400112A RID: 4394
	[SerializeField]
	[HideInInspector]
	private GameObject target;

	// Token: 0x0400112B RID: 4395
	[HideInInspector]
	[SerializeField]
	private bool inverse;
}
