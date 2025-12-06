using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002E0 RID: 736
[ExecuteInEditMode]
[RequireComponent(typeof(UIToggle))]
[AddComponentMenu("NGUI/Interaction/Toggled Components")]
public class UIToggledComponents : MonoBehaviour
{
	// Token: 0x0600172E RID: 5934 RVA: 0x0005B620 File Offset: 0x00059820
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

	// Token: 0x0600172F RID: 5935 RVA: 0x0005B6BC File Offset: 0x000598BC
	public void Toggle()
	{
		if (base.enabled)
		{
			for (int i = 0; i < this.activate.Count; i++)
			{
				MonoBehaviour monoBehaviour = this.activate[i];
				monoBehaviour.enabled = UIToggle.current.value;
			}
			for (int j = 0; j < this.deactivate.Count; j++)
			{
				MonoBehaviour monoBehaviour2 = this.deactivate[j];
				monoBehaviour2.enabled = !UIToggle.current.value;
			}
		}
	}

	// Token: 0x04001124 RID: 4388
	public List<MonoBehaviour> activate;

	// Token: 0x04001125 RID: 4389
	public List<MonoBehaviour> deactivate;

	// Token: 0x04001126 RID: 4390
	[HideInInspector]
	[SerializeField]
	private MonoBehaviour target;

	// Token: 0x04001127 RID: 4391
	[SerializeField]
	[HideInInspector]
	private bool inverse;
}
