using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B92 RID: 2962
public class SwitchGenericButtonTrigger : MonoBehaviour
{
	// Token: 0x17000AE2 RID: 2786
	// (get) Token: 0x06005945 RID: 22853 RVA: 0x001961FC File Offset: 0x001943FC
	// (set) Token: 0x06005944 RID: 22852 RVA: 0x001961F0 File Offset: 0x001943F0
	public Action CalbackEnter { get; set; }

	// Token: 0x17000AE3 RID: 2787
	// (get) Token: 0x06005947 RID: 22855 RVA: 0x00196210 File Offset: 0x00194410
	// (set) Token: 0x06005946 RID: 22854 RVA: 0x00196204 File Offset: 0x00194404
	public Action CallbackRelease { get; set; }

	// Token: 0x06005948 RID: 22856 RVA: 0x00196218 File Offset: 0x00194418
	private void OnTriggerEnter(Collider other)
	{
		if ((other.CompareTag("Player") || other.CompareTag("Enemy")) && !this._charactersInside.Contains(other.gameObject))
		{
			if (this._charactersInside.Count == 0 && this.CalbackEnter != null)
			{
				this.CalbackEnter();
			}
			this._charactersInside.Add(other.gameObject);
		}
	}

	// Token: 0x06005949 RID: 22857 RVA: 0x00196294 File Offset: 0x00194494
	private void OnTriggerExit(Collider other)
	{
		this.ExitButton(other.gameObject);
	}

	// Token: 0x0600594A RID: 22858 RVA: 0x001962A4 File Offset: 0x001944A4
	private void ExitButton(GameObject other)
	{
		if (this._charactersInside.Contains(other.gameObject))
		{
			this._charactersInside.Remove(other.gameObject);
			if (this._charactersInside.Count == 0 && this.CallbackRelease != null)
			{
				this.CallbackRelease();
			}
		}
	}

	// Token: 0x0600594B RID: 22859 RVA: 0x00196300 File Offset: 0x00194500
	public void CheckDeathEnemies(GameObject enemy)
	{
		this.ExitButton(enemy);
	}

	// Token: 0x04004AAE RID: 19118
	private List<GameObject> _charactersInside = new List<GameObject>();
}
