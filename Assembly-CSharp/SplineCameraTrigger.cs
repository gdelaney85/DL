using System;
using UnityEngine;

// Token: 0x02000905 RID: 2309
public class SplineCameraTrigger : MonoBehaviour
{
	// Token: 0x06004107 RID: 16647 RVA: 0x0011BE78 File Offset: 0x0011A078
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && Camera.main.GetComponent<SplineCamera>().enabled)
		{
			string name = base.transform.name;
			string[] array = name.Split(new char[]
			{
				'_'
			});
			int index = int.Parse(array[1]);
			Camera.main.GetComponent<SplineCamera>().setIndex(index);
		}
	}
}
