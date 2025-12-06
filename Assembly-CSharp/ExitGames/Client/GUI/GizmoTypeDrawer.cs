using System;
using UnityEngine;

namespace ExitGames.Client.GUI
{
	// Token: 0x0200035B RID: 859
	public class GizmoTypeDrawer
	{
		// Token: 0x06001C76 RID: 7286 RVA: 0x00085710 File Offset: 0x00083910
		public static void Draw(Vector3 center, GizmoType type, Color color, float size)
		{
			Gizmos.color = color;
			switch (type)
			{
			case GizmoType.WireSphere:
				Gizmos.DrawWireSphere(center, size * 0.5f);
				break;
			case GizmoType.Sphere:
				Gizmos.DrawSphere(center, size * 0.5f);
				break;
			case GizmoType.WireCube:
				Gizmos.DrawWireCube(center, Vector3.one * size);
				break;
			case GizmoType.Cube:
				Gizmos.DrawCube(center, Vector3.one * size);
				break;
			}
		}
	}
}
