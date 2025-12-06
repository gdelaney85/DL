using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000DBC RID: 3516
public class DrawGizmoAnalytic : MonoBehaviour
{
	// Token: 0x04005A9E RID: 23198
	public Dictionary<string, CoordenadeAnalytics> coordenades = new Dictionary<string, CoordenadeAnalytics>();

	// Token: 0x04005A9F RID: 23199
	public int numHits;

	// Token: 0x04005AA0 RID: 23200
	public bool Selected;

	// Token: 0x04005AA1 RID: 23201
	public Color colorMin = Color.blue;

	// Token: 0x04005AA2 RID: 23202
	public Color colorMax = Color.red;

	// Token: 0x04005AA3 RID: 23203
	public Color colorSearch = Color.yellow;

	// Token: 0x04005AA4 RID: 23204
	public int maxHitsDone = 1;

	// Token: 0x04005AA5 RID: 23205
	public bool OnlyDeath;

	// Token: 0x04005AA6 RID: 23206
	public string CubeZone = string.Empty;

	// Token: 0x04005AA7 RID: 23207
	public int SizeCubes = 5;
}
