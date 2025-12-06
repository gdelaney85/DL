using System;
using UnityEngine;

// Token: 0x02000A1F RID: 2591
public class ArrowActivator : MonoBehaviour
{
	// Token: 0x06004CD6 RID: 19670 RVA: 0x00159194 File Offset: 0x00157394
	private void OnTriggerEnter(Collider other)
	{
		if (!this._activated && other.gameObject.tag == "Player")
		{
			if (this.ParentObject == null)
			{
				Debug.LogError("Don't exist ParentObject in ArrowActivator!!!");
				return;
			}
			this._activated = true;
			this._arrow = (UnityEngine.Object.Instantiate(Resources.Load("Arrow")) as GameObject);
			this._arrow.transform.position = this.ParentObject.transform.position + Vector3.up * 2f;
			TutorialArrow component = this._arrow.GetComponent<TutorialArrow>();
			component.Highlight();
		}
	}

	// Token: 0x04003C2F RID: 15407
	public GameObject ParentObject;

	// Token: 0x04003C30 RID: 15408
	private GameObject _arrow;

	// Token: 0x04003C31 RID: 15409
	private bool _activated;
}
