using System;
using UnityEngine;

// Token: 0x02000BB1 RID: 2993
public class PhysicsHelper
{
	// Token: 0x060059B2 RID: 22962 RVA: 0x00198190 File Offset: 0x00196390
	public static int GetDefaultCollisionLayer()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Player");
		num |= 1 << LayerMask.NameToLayer("Enemy");
		num |= 1 << LayerMask.NameToLayer("Triggers");
		num |= 1 << LayerMask.NameToLayer("Obstacles");
		num |= 1 << LayerMask.NameToLayer("Projectile");
		num |= 1 << LayerMask.NameToLayer("PlayerTrigger");
		return ~num;
	}

	// Token: 0x060059B3 RID: 22963 RVA: 0x00198210 File Offset: 0x00196410
	public static int GetDefaultGroundCollision()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Ground");
		num |= 1 << LayerMask.NameToLayer("Tree");
		return num | 1 << LayerMask.NameToLayer("Wall");
	}

	// Token: 0x060059B4 RID: 22964 RVA: 0x00198258 File Offset: 0x00196458
	public static int GetDefaultGroundAndPlatformCollision()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Ground");
		num |= 1 << LayerMask.NameToLayer("Tree");
		num |= 1 << LayerMask.NameToLayer("Wall");
		return num | 1 << LayerMask.NameToLayer("Platform");
	}

	// Token: 0x060059B5 RID: 22965 RVA: 0x001982B0 File Offset: 0x001964B0
	public static int GetTerrainCollision()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Ground");
		num |= 1 << LayerMask.NameToLayer("Tree");
		return num | 1 << LayerMask.NameToLayer("Wall");
	}

	// Token: 0x060059B6 RID: 22966 RVA: 0x001982F8 File Offset: 0x001964F8
	public static int GetWaterCollision()
	{
		int num = 0;
		return num | 1 << LayerMask.NameToLayer("Triggers");
	}

	// Token: 0x060059B7 RID: 22967 RVA: 0x0019831C File Offset: 0x0019651C
	public static int GetTriggerCollision()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Triggers");
		return num | 1 << LayerMask.NameToLayer("PlayerTrigger");
	}

	// Token: 0x060059B8 RID: 22968 RVA: 0x00198350 File Offset: 0x00196550
	public static int GetDefaultPlatformCollision()
	{
		int num = 0;
		return num | 1 << LayerMask.NameToLayer("Platform");
	}

	// Token: 0x060059B9 RID: 22969 RVA: 0x00198374 File Offset: 0x00196574
	public static Vector3 GetGroundCollision(Vector3 pos)
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(pos + Vector3.up * 0.25f, Vector3.down, out raycastHit, 30f, PhysicsHelper.GetDefaultGroundCollision()))
		{
			return raycastHit.point;
		}
		return pos;
	}

	// Token: 0x060059BA RID: 22970 RVA: 0x001983BC File Offset: 0x001965BC
	public static bool IsGroundCollision(Vector3 pos, float offset)
	{
		RaycastHit raycastHit;
		return Physics.Raycast(pos + Vector3.up * 0.25f, Vector3.down, out raycastHit, offset, PhysicsHelper.GetDefaultGroundCollision());
	}

	// Token: 0x060059BB RID: 22971 RVA: 0x001983F8 File Offset: 0x001965F8
	public static Vector3 GetGroundCollision(Vector3 pos, Vector3 forward)
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(pos + Vector3.up * 0.25f, forward, out raycastHit, 30f, PhysicsHelper.GetDefaultGroundCollision()))
		{
			return raycastHit.point;
		}
		return pos;
	}

	// Token: 0x060059BC RID: 22972 RVA: 0x0019843C File Offset: 0x0019663C
	public static Vector3 GetGroundCollision(Vector3 pos, float height, float offsetHeight = 0.25f)
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(pos + Vector3.up * offsetHeight, Vector3.down, out raycastHit, height, PhysicsHelper.GetDefaultGroundCollision()))
		{
			return raycastHit.point;
		}
		return pos;
	}

	// Token: 0x060059BD RID: 22973 RVA: 0x0019847C File Offset: 0x0019667C
	public static bool IsAnyCollisionForward(Transform transform)
	{
		int defaultCollisionLayer = PhysicsHelper.GetDefaultCollisionLayer();
		return Physics.Raycast(transform.position + Vector3.up * 0.5f, transform.forward, 2f, defaultCollisionLayer);
	}

	// Token: 0x060059BE RID: 22974 RVA: 0x001984BC File Offset: 0x001966BC
	public static bool IsTriggerExplosion()
	{
		return true;
	}

	// Token: 0x060059BF RID: 22975 RVA: 0x001984C0 File Offset: 0x001966C0
	public static bool IsCollisionGround(Transform transform, out RaycastHit hit)
	{
		Debug.DrawRay(transform.position + transform.up * 0.25f, -transform.up * 0.5f, Color.green);
		return Physics.Raycast(transform.position + transform.up * 0.25f, -transform.up, out hit, 0.5f, PhysicsHelper.GetDefaultCollisionLayer());
	}

	// Token: 0x060059C0 RID: 22976 RVA: 0x00198540 File Offset: 0x00196740
	public static bool IsCollisionTerrain(Transform transform, out RaycastHit hit, float distance)
	{
		Debug.DrawRay(transform.position + transform.up * 0.25f, -transform.up * 0.5f, Color.green);
		return Physics.Raycast(transform.position + transform.up * 0.25f, -transform.up, out hit, distance, PhysicsHelper.GetTerrainCollision());
	}

	// Token: 0x060059C1 RID: 22977 RVA: 0x001985BC File Offset: 0x001967BC
	public static bool IsCollisionWater(Transform transform, out RaycastHit hit, float distance)
	{
		Debug.DrawRay(transform.position + transform.up * 0.25f, -transform.up * 0.5f, Color.green);
		return Physics.Raycast(transform.position + transform.up * 0.25f, -transform.up, out hit, distance, PhysicsHelper.GetWaterCollision());
	}

	// Token: 0x060059C2 RID: 22978 RVA: 0x00198638 File Offset: 0x00196838
	public static bool IsCollisionTerrain(Transform transform, ref Vector3 hitPoint, float distance)
	{
		RaycastHit raycastHit;
		if (PhysicsHelper.IsCollisionTerrain(transform, out raycastHit, distance))
		{
			hitPoint = raycastHit.point;
			return true;
		}
		return false;
	}

	// Token: 0x060059C3 RID: 22979 RVA: 0x00198664 File Offset: 0x00196864
	public static bool IsCollisionTerrain(Transform transform, float threshold = 0f)
	{
		float num = 0.8f;
		RaycastHit raycastHit;
		if (transform.up.y >= num && PhysicsHelper.IsCollisionTerrain(transform, out raycastHit, 0.5f))
		{
			Vector3 vector = raycastHit.point - transform.position;
			return !raycastHit.collider.isTrigger && vector.sqrMagnitude < 0.0064f + threshold;
		}
		return false;
	}

	// Token: 0x060059C4 RID: 22980 RVA: 0x001986D8 File Offset: 0x001968D8
	public static bool IsCollisionWater(Transform transform, float threshold = 0f)
	{
		float num = 0.8f;
		RaycastHit raycastHit;
		if (transform.up.y >= num && PhysicsHelper.IsCollisionWater(transform, out raycastHit, 0.5f))
		{
			Vector3 vector = raycastHit.point - transform.position;
			return raycastHit.collider.isTrigger && raycastHit.collider.name.Contains("Water") && vector.sqrMagnitude < 0.0064f + threshold;
		}
		return false;
	}

	// Token: 0x060059C5 RID: 22981 RVA: 0x00198768 File Offset: 0x00196968
	public static bool IsCollisionGround(Transform transform, float threshold = 0f)
	{
		RaycastHit raycastHit;
		if (PhysicsHelper.IsCollisionGround(transform, out raycastHit))
		{
			Vector3 vector = raycastHit.point - transform.position;
			return !raycastHit.collider.isTrigger && vector.sqrMagnitude < 0.0064f + threshold;
		}
		return false;
	}

	// Token: 0x060059C6 RID: 22982 RVA: 0x001987BC File Offset: 0x001969BC
	public static bool IsCollisionGroundBomb(Transform transform, float threshold = 0f)
	{
		RaycastHit raycastHit;
		if (PhysicsHelper.IsCollisionGround(transform, out raycastHit) && raycastHit.collider.transform.forward.y > 0f)
		{
			Vector3 vector = raycastHit.point - transform.position;
			return !raycastHit.collider.isTrigger && vector.sqrMagnitude < 0.0064f + threshold;
		}
		return false;
	}

	// Token: 0x060059C7 RID: 22983 RVA: 0x00198834 File Offset: 0x00196A34
	public static bool IsCollisionTrapGround(Transform transform)
	{
		RaycastHit raycastHit;
		bool flag = Physics.Raycast(transform.position + Vector3.up * 0.25f, Vector3.down, out raycastHit, 5f, PhysicsHelper.GetCollisionTrapGround());
		return !flag || (flag && raycastHit.transform.gameObject.tag != "Traps");
	}

	// Token: 0x060059C8 RID: 22984 RVA: 0x001988A0 File Offset: 0x00196AA0
	public static int GetCollisionTrapGround()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Default");
		num |= 1 << LayerMask.NameToLayer("Ground");
		num |= 1 << LayerMask.NameToLayer("Projectile");
		num |= 1 << LayerMask.NameToLayer("Obstacles");
		return ~num;
	}

	// Token: 0x060059C9 RID: 22985 RVA: 0x001988FC File Offset: 0x00196AFC
	public static bool GetClickAndGoHit(Ray clickRay, out RaycastHit hit)
	{
		int num = 0;
		num |= LayerMask.NameToLayer("Trigger");
		return Physics.Raycast(clickRay, out hit, 50f, ~num);
	}

	// Token: 0x060059CA RID: 22986 RVA: 0x00198928 File Offset: 0x00196B28
	public static bool IsProjectileCollisioning(Collider other)
	{
		return other.CompareTag("Enemy") || other.CompareTag("Boxes") || other.gameObject.layer == LayerMask.NameToLayer("Wall");
	}

	// Token: 0x060059CB RID: 22987 RVA: 0x00198970 File Offset: 0x00196B70
	public static bool IsProjectileFireballCollisioning(Collider other)
	{
		return other.gameObject.layer == LayerMask.NameToLayer("Ground");
	}

	// Token: 0x060059CC RID: 22988 RVA: 0x0019898C File Offset: 0x00196B8C
	public static bool IsProjectileImpacted(Vector3 forward, Transform transform, out RaycastHit hit)
	{
		return Physics.Raycast(transform.position - forward.normalized * 1.5f, forward.normalized, out hit, 10f);
	}

	// Token: 0x060059CD RID: 22989 RVA: 0x001989C8 File Offset: 0x00196BC8
	public static bool ImpactBomb(Collider other)
	{
		return !other.isTrigger || other.CompareTag("Enemy") || other.CompareTag("Boxes");
	}

	// Token: 0x060059CE RID: 22990 RVA: 0x001989F4 File Offset: 0x00196BF4
	public static bool GetCheckFreeWayCamera(GameObject Player, Vector3 desiredPosition, out RaycastHit hit)
	{
		DragonCharacterController component = Player.GetComponent<DragonCharacterController>();
		Vector3 direction = desiredPosition - component.center;
		int defaultCollisionLayer = PhysicsHelper.GetDefaultCollisionLayer();
		return Physics.Raycast(component.center, direction, out hit, Vector3.Distance(component.center, desiredPosition), defaultCollisionLayer);
	}

	// Token: 0x060059CF RID: 22991 RVA: 0x00198A38 File Offset: 0x00196C38
	public static bool IsBlockedEnemy(Transform transform)
	{
		int layerMask = 1 << LayerMask.NameToLayer("Enemy");
		RaycastHit raycastHit;
		bool flag = Physics.SphereCast(transform.position, 2.5f, transform.forward, out raycastHit, 2.5f, layerMask);
		return flag && transform.gameObject != raycastHit.collider.gameObject;
	}

	// Token: 0x060059D0 RID: 22992 RVA: 0x00198A94 File Offset: 0x00196C94
	public static bool HaveTurnAroundBoss(Transform transform, float offset = 0.5f)
	{
		RaycastHit raycastHit;
		return !Physics.Raycast(transform.position + transform.forward * offset + Vector3.up * 0.4f, -Vector3.up, out raycastHit, 1f, PhysicsHelper.GetDefaultGroundCollision());
	}

	// Token: 0x060059D1 RID: 22993 RVA: 0x00198AF0 File Offset: 0x00196CF0
	public static bool HaveTurnAroundByWall(Transform transform, float offset = 0.5f)
	{
		RaycastHit raycastHit;
		return Physics.Raycast(transform.position + Vector3.up * offset + transform.forward * 0.25f, transform.forward, out raycastHit, offset, PhysicsHelper.GetDefaultGroundCollision()) && !raycastHit.collider.isTrigger;
	}

	// Token: 0x060059D2 RID: 22994 RVA: 0x00198B54 File Offset: 0x00196D54
	public static bool HaveTurnAround(Transform transform, bool canFall, float offset = 0.5f)
	{
		RaycastHit raycastHit;
		RaycastHit raycastHit2;
		return ((!Physics.Raycast(transform.position + transform.forward * offset + Vector3.up * 0.1f, -Vector3.up, out raycastHit, 0.3f) || raycastHit.collider.isTrigger) && !canFall) || (Physics.Raycast(transform.position + Vector3.up * offset + transform.forward * 0.25f, transform.forward, out raycastHit2, 0.3f) && !raycastHit2.collider.isTrigger && !raycastHit2.collider.tag.Contains("Player"));
	}

	// Token: 0x060059D3 RID: 22995 RVA: 0x00198C34 File Offset: 0x00196E34
	public static bool HaveFail(Transform transform)
	{
		RaycastHit raycastHit;
		return !Physics.Raycast(transform.position + Vector3.up * 0.05f, -Vector3.up, out raycastHit, 0.3f, PhysicsHelper.GetDefaultGroundCollision());
	}

	// Token: 0x060059D4 RID: 22996 RVA: 0x00198C80 File Offset: 0x00196E80
	public static Vector3 DectectVolumeCamera(Vector3 position, Vector3 forward)
	{
		Vector3 result = Vector3.zero;
		int triggerCollision = PhysicsHelper.GetTriggerCollision();
		RaycastHit[] array = Physics.RaycastAll(position, forward, 20f, triggerCollision);
		float num = 1000f;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].collider.GetComponent<CameraFollowOnVolume>())
			{
				float num2 = Vector3.Distance(position, array[i].point);
				if (num2 < num)
				{
					num = num2;
					result = array[i].point;
				}
			}
		}
		return result;
	}

	// Token: 0x060059D5 RID: 22997 RVA: 0x00198D10 File Offset: 0x00196F10
	public static Vector3 DectectVolumeRestoreCamera(Vector3 position, Vector3 forward)
	{
		Vector3 result = Vector3.zero;
		int triggerCollision = PhysicsHelper.GetTriggerCollision();
		RaycastHit[] array = Physics.RaycastAll(position, forward, 20f, triggerCollision);
		float num = 1000f;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].collider.GetComponent<CameraRestoreParametersForwardCamera>())
			{
				float num2 = Vector3.Distance(position, array[i].point);
				if (num2 < num)
				{
					num = num2;
					result = array[i].point;
				}
			}
		}
		return result;
	}

	// Token: 0x060059D6 RID: 22998 RVA: 0x00198DA0 File Offset: 0x00196FA0
	public static bool DetectShadowPosition(Transform transform, out RaycastHit hit)
	{
		int layerMask = 1 << LayerMask.NameToLayer("Ground") | 1 << LayerMask.NameToLayer("Platform");
		return Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out hit, 30f, layerMask);
	}

	// Token: 0x060059D7 RID: 22999 RVA: 0x00198DF8 File Offset: 0x00196FF8
	public static bool DectectGroundPosition(Transform transform, ref Vector3 position)
	{
		int layermask = 1 << LayerMask.NameToLayer("Ground") | 1 << LayerMask.NameToLayer("Platform");
		RaycastHit[] array = Physics.RaycastAll(transform.position, Vector3.down, 30f, layermask);
		float num = 1000f;
		for (int i = 0; i < array.Length; i++)
		{
			float num2 = Vector3.Distance(transform.position, array[i].point);
			if (num2 < num)
			{
				num = num2;
				position = array[i].point;
			}
		}
		return array.Length > 0;
	}

	// Token: 0x060059D8 RID: 23000 RVA: 0x00198E94 File Offset: 0x00197094
	public static bool CanApplyGravityForce(Transform transform)
	{
		return Physics.Raycast(transform.position, Vector3.down, 1f, PhysicsHelper.GetDefaultGroundCollision());
	}

	// Token: 0x060059D9 RID: 23001 RVA: 0x00198EBC File Offset: 0x001970BC
	public static bool IsCollisionInPlatform(Transform transform, float offsetRay, ref Vector3 hitPos)
	{
		RaycastHit raycastHit;
		bool flag = Physics.Raycast(transform.position + Vector3.up * offsetRay, Vector3.down, out raycastHit, offsetRay + 0.25f, PhysicsHelper.GetDefaultPlatformCollision());
		if (flag)
		{
			hitPos = raycastHit.point;
		}
		return flag;
	}

	// Token: 0x04004B06 RID: 19206
	public const string CharacterControllerHitLayer = "CharacterControllerHit";

	// Token: 0x04004B07 RID: 19207
	private const float kCollisionFrontDistance = 2f;

	// Token: 0x04004B08 RID: 19208
	private const float kRayCastHalfSize = 0.25f;

	// Token: 0x04004B09 RID: 19209
	private const float kRayCastSize = 0.5f;

	// Token: 0x04004B0A RID: 19210
	private const float kRayCastThreshold = 0.08f;

	// Token: 0x04004B0B RID: 19211
	private const float kMaxRayDistance = 50f;

	// Token: 0x04004B0C RID: 19212
	private const float RaycastGroundLength = 1f;
}
