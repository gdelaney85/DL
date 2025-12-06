using System;
using UnityEngine;

// Token: 0x02000C91 RID: 3217
public class BrickSpawner : MonoBehaviour
{
	// Token: 0x06005FBF RID: 24511 RVA: 0x001BAFCC File Offset: 0x001B91CC
	private void Start()
	{
		int currentLevel = UserState.Instance.CurrentLevel;
		if (this.HaveToShow(currentLevel))
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("Brick"), base.transform.position, base.transform.rotation) as GameObject;
			gameObject.GetComponentInChildren<Brick>().idSpawn = this.idSpawnPoint;
			if (base.transform.parent != null)
			{
				gameObject.transform.parent = base.transform.parent;
			}
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06005FC0 RID: 24512 RVA: 0x001BB064 File Offset: 0x001B9264
	private bool HaveToShow(int currentLevel)
	{
		return true;
	}

	// Token: 0x040050BC RID: 20668
	public int idSpawnPoint;
}
