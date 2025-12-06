using System;
using UnityEngine;

// Token: 0x020008D8 RID: 2264
public class BotPathPoint : MonoBehaviour
{
	// Token: 0x06003FD1 RID: 16337 RVA: 0x00112570 File Offset: 0x00110770
	private void OnDrawGizmos()
	{
		switch (this.PathBotAction)
		{
		case BotPathPoint.BotAction.JUMP:
			Gizmos.color = Color.black;
			break;
		case BotPathPoint.BotAction.DOUBLE_JUMP:
			Gizmos.color = Color.blue;
			break;
		case BotPathPoint.BotAction.GLIDE:
			Gizmos.color = Color.white;
			break;
		case BotPathPoint.BotAction.JUMP_GLIDE:
			Gizmos.color = Color.gray;
			break;
		case BotPathPoint.BotAction.DOUBLE_JUMP_GLIDE:
			Gizmos.color = Color.Lerp(Color.blue, Color.white, 0.5f);
			break;
		default:
			Gizmos.color = Color.green;
			break;
		}
		Gizmos.DrawSphere(base.transform.position, this.Radius);
		if (this.NextPoint)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawLine(base.transform.position, this.NextPoint.transform.position);
		}
		if (this.CollisionUp)
		{
			Gizmos.DrawLine(base.transform.position + base.transform.forward * this.Radius, base.transform.position + base.transform.forward * this.Radius + Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position - base.transform.forward * this.Radius, base.transform.position - base.transform.forward * this.Radius + Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position + base.transform.right * this.Radius, base.transform.position + base.transform.right * this.Radius + Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position - base.transform.right * this.Radius, base.transform.position - base.transform.right * this.Radius + Vector3.up * 100f);
		}
		if (this.CollisionDown)
		{
			Gizmos.DrawLine(base.transform.position + base.transform.forward * this.Radius, base.transform.position + base.transform.forward * this.Radius - Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position - base.transform.forward * this.Radius, base.transform.position - base.transform.forward * this.Radius - Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position + base.transform.right * this.Radius, base.transform.position + base.transform.right * this.Radius - Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position - base.transform.right * this.Radius, base.transform.position - base.transform.right * this.Radius - Vector3.up * 100f);
		}
	}

	// Token: 0x04003245 RID: 12869
	public float Radius = 0.3f;

	// Token: 0x04003246 RID: 12870
	public bool TheFirst;

	// Token: 0x04003247 RID: 12871
	public BotPathPoint NextPoint;

	// Token: 0x04003248 RID: 12872
	public bool CollisionUp;

	// Token: 0x04003249 RID: 12873
	public bool CollisionDown;

	// Token: 0x0400324A RID: 12874
	public BotPathPoint.BotAction PathBotAction;

	// Token: 0x0400324B RID: 12875
	public UnsafeMapElement UnsafeElement;

	// Token: 0x0400324C RID: 12876
	public bool DissapearDragon;

	// Token: 0x0400324D RID: 12877
	public bool CanThowCoins;

	// Token: 0x020008D9 RID: 2265
	public enum BotAction
	{
		// Token: 0x0400324F RID: 12879
		NONE,
		// Token: 0x04003250 RID: 12880
		JUMP,
		// Token: 0x04003251 RID: 12881
		DOUBLE_JUMP,
		// Token: 0x04003252 RID: 12882
		GLIDE,
		// Token: 0x04003253 RID: 12883
		JUMP_GLIDE,
		// Token: 0x04003254 RID: 12884
		DOUBLE_JUMP_GLIDE
	}
}
