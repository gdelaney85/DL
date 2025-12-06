using System;
using UnityEngine;

// Token: 0x020008FC RID: 2300
public class CameraVolume : MonoBehaviour
{
	// Token: 0x060040DC RID: 16604 RVA: 0x0011A880 File Offset: 0x00118A80
	private void Start()
	{
		switch (this.TypeVolumeCamera)
		{
		case CameraVolume.StateCameraVolume.ADVENTURE:
		{
			CameraOrientativeThirdPerson cameraOrientativeThirdPerson = base.gameObject.AddComponent<CameraOrientativeThirdPerson>();
			cameraOrientativeThirdPerson.speed = this.speed;
			cameraOrientativeThirdPerson.speedX = this.speedX;
			cameraOrientativeThirdPerson.offsetCamera = this.OffsetCamera;
			cameraOrientativeThirdPerson.TimeZoom = this.timeTransitionCameraDistance;
			cameraOrientativeThirdPerson.Elasticity = this.elasticity;
			cameraOrientativeThirdPerson.ElasticityTransition = this.elasticityTransition;
			cameraOrientativeThirdPerson.zoom = this.cameraDistance;
			if (this.Pivot != null)
			{
				cameraOrientativeThirdPerson.Pivot = this.Pivot;
				cameraOrientativeThirdPerson.PivotOffset = this.PivotOffset;
			}
			break;
		}
		case CameraVolume.StateCameraVolume.LATERAL_ARCADE_2D:
		{
			CameraOrientativeThirdPerson cameraOrientativeThirdPerson2 = base.gameObject.AddComponent<CameraOrientativeThirdPerson>();
			cameraOrientativeThirdPerson2.offsetCamera = this.OffsetCamera;
			cameraOrientativeThirdPerson2.TimeZoom = this.timeTransitionCameraDistance;
			cameraOrientativeThirdPerson2.Elasticity = this.elasticity;
			cameraOrientativeThirdPerson2.ElasticityTransition = this.elasticityTransition;
			cameraOrientativeThirdPerson2.zoom = this.cameraDistance;
			break;
		}
		case CameraVolume.StateCameraVolume.LATERAL:
		{
			CameraFollowOnVolume cameraFollowOnVolume = base.gameObject.AddComponent<CameraFollowOnVolume>();
			cameraFollowOnVolume.TiltDegrees = this.tiltDegrees;
			cameraFollowOnVolume.TimeZoom = this.timeTransitionCameraDistance;
			cameraFollowOnVolume.Elasticity = this.elasticity;
			cameraFollowOnVolume.LockX = this.LockX;
			cameraFollowOnVolume.LockY = this.LockY;
			cameraFollowOnVolume.LockZ = this.LockZ;
			cameraFollowOnVolume.CameraDistance = this.cameraDistance;
			cameraFollowOnVolume.ElasticityHeight = this.elasticityHeight;
			cameraFollowOnVolume.HeightOffset = this.OffsetHeight;
			break;
		}
		case CameraVolume.StateCameraVolume.RAILS:
		{
			CameraBlockedDepthTrigger cameraBlockedDepthTrigger = base.gameObject.AddComponent<CameraBlockedDepthTrigger>();
			cameraBlockedDepthTrigger.TimeZoom = this.timeTransitionCameraDistance;
			cameraBlockedDepthTrigger.Elasticity = this.elasticity;
			cameraBlockedDepthTrigger.ElasticityHeight = this.elasticityHeight;
			cameraBlockedDepthTrigger.TiltDegrees = this.tiltDegrees;
			cameraBlockedDepthTrigger.LockY = this.LockY;
			cameraBlockedDepthTrigger.HeightOffset = this.OffsetHeight;
			cameraBlockedDepthTrigger.CameraDistance = this.cameraDistance;
			break;
		}
		case CameraVolume.StateCameraVolume.AUTO_SCROLL:
		{
			CameraRailAutomaticTrigger cameraRailAutomaticTrigger = base.gameObject.AddComponent<CameraRailAutomaticTrigger>();
			cameraRailAutomaticTrigger.TimeBetweenNodes = this.timeTransitionCameraDistance;
			cameraRailAutomaticTrigger.ElasticityCamera = this.elasticity;
			cameraRailAutomaticTrigger.Route = this.route;
			cameraRailAutomaticTrigger.DownDead = this.DownDead;
			cameraRailAutomaticTrigger.LeftDead = this.LeftDead;
			cameraRailAutomaticTrigger.RightDead = this.RightDead;
			cameraRailAutomaticTrigger.UpDead = this.UpDead;
			break;
		}
		case CameraVolume.StateCameraVolume.STATIC_CAMERA_VOLUME:
			base.gameObject.AddComponent<StaticCameraVolume>();
			break;
		case CameraVolume.StateCameraVolume.HIDEN_ROOM_FORWARD_INSIDE:
		{
			CameraFollowInsideVolumeTrigger cameraFollowInsideVolumeTrigger = base.gameObject.AddComponent<CameraFollowInsideVolumeTrigger>();
			cameraFollowInsideVolumeTrigger.LockY = this.LockY;
			cameraFollowInsideVolumeTrigger.FollowX = this.LockX;
			cameraFollowInsideVolumeTrigger.OffsetHeight = this.OffsetHeight;
			break;
		}
		}
	}

	// Token: 0x040033AB RID: 13227
	public CameraVolume.StateCameraVolume TypeVolumeCamera = CameraVolume.StateCameraVolume.LATERAL;

	// Token: 0x040033AC RID: 13228
	public float cameraDistance = 10f;

	// Token: 0x040033AD RID: 13229
	public float timeTransitionCameraDistance = 2f;

	// Token: 0x040033AE RID: 13230
	public float speed = 8f;

	// Token: 0x040033AF RID: 13231
	public float speedX = 8f;

	// Token: 0x040033B0 RID: 13232
	public float elasticity = 0.01f;

	// Token: 0x040033B1 RID: 13233
	public float elasticityTransition = 0.1f;

	// Token: 0x040033B2 RID: 13234
	public float elasticityHeight = 0.05f;

	// Token: 0x040033B3 RID: 13235
	public float tiltDegrees = 33f;

	// Token: 0x040033B4 RID: 13236
	public float OffsetHeight = 8f;

	// Token: 0x040033B5 RID: 13237
	public Vector3 OffsetCamera = Vector3.zero;

	// Token: 0x040033B6 RID: 13238
	public bool LockZ;

	// Token: 0x040033B7 RID: 13239
	public bool LockX;

	// Token: 0x040033B8 RID: 13240
	public bool LockY;

	// Token: 0x040033B9 RID: 13241
	public Transform route;

	// Token: 0x040033BA RID: 13242
	public bool LeftDead = true;

	// Token: 0x040033BB RID: 13243
	public bool UpDead;

	// Token: 0x040033BC RID: 13244
	public bool DownDead;

	// Token: 0x040033BD RID: 13245
	public bool RightDead;

	// Token: 0x040033BE RID: 13246
	public GameObject Pivot;

	// Token: 0x040033BF RID: 13247
	public Vector3 PivotOffset = Vector3.up * 2f;

	// Token: 0x020008FD RID: 2301
	public enum StateCameraVolume
	{
		// Token: 0x040033C1 RID: 13249
		ADVENTURE,
		// Token: 0x040033C2 RID: 13250
		LATERAL_ARCADE_2D,
		// Token: 0x040033C3 RID: 13251
		LATERAL,
		// Token: 0x040033C4 RID: 13252
		RAILS,
		// Token: 0x040033C5 RID: 13253
		AUTO_SCROLL,
		// Token: 0x040033C6 RID: 13254
		STATIC_CAMERA_VOLUME,
		// Token: 0x040033C7 RID: 13255
		HIDEN_ROOM_FORWARD_INSIDE
	}
}
