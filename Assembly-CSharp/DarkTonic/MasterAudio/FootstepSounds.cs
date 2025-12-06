using System;
using System.Collections.Generic;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000214 RID: 532
	[AddComponentMenu("Dark Tonic/Master Audio/Footstep Sounds")]
	public class FootstepSounds : MonoBehaviour
	{
		// Token: 0x0600111B RID: 4379 RVA: 0x000375B4 File Offset: 0x000357B4
		private void OnTriggerEnter(Collider other)
		{
			if (this.footstepEvent != FootstepSounds.FootstepTriggerMode.OnTriggerEnter)
			{
				return;
			}
			this.PlaySoundsIfMatch(other.gameObject);
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000375D0 File Offset: 0x000357D0
		private void OnCollisionEnter(Collision collision)
		{
			if (this.footstepEvent != FootstepSounds.FootstepTriggerMode.OnCollision)
			{
				return;
			}
			this.PlaySoundsIfMatch(collision.gameObject);
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x000375EC File Offset: 0x000357EC
		private void OnCollisionEnter2D(Collision2D collision)
		{
			if (this.footstepEvent != FootstepSounds.FootstepTriggerMode.OnCollision2D)
			{
				return;
			}
			this.PlaySoundsIfMatch(collision.gameObject);
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x00037608 File Offset: 0x00035808
		private void OnTriggerEnter2D(Collider2D other)
		{
			if (this.footstepEvent != FootstepSounds.FootstepTriggerMode.OnTriggerEnter2D)
			{
				return;
			}
			this.PlaySoundsIfMatch(other.gameObject);
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x00037624 File Offset: 0x00035824
		private bool CheckForRetriggerLimit()
		{
			EventSounds.RetriggerLimMode retriggerLimMode = this.retriggerLimitMode;
			if (retriggerLimMode != EventSounds.RetriggerLimMode.FrameBased)
			{
				if (retriggerLimMode == EventSounds.RetriggerLimMode.TimeBased)
				{
					if (this.triggeredLastTime > 0f && Time.time - this.triggeredLastTime < this.limitPerXSec)
					{
						return false;
					}
				}
			}
			else if (this.triggeredLastFrame > 0 && Time.frameCount - this.triggeredLastFrame < this.limitPerXFrm)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x000376A4 File Offset: 0x000358A4
		private void PlaySoundsIfMatch(GameObject go)
		{
			if (!this.CheckForRetriggerLimit())
			{
				return;
			}
			EventSounds.RetriggerLimMode retriggerLimMode = this.retriggerLimitMode;
			if (retriggerLimMode != EventSounds.RetriggerLimMode.FrameBased)
			{
				if (retriggerLimMode == EventSounds.RetriggerLimMode.TimeBased)
				{
					this.triggeredLastTime = Time.time;
				}
			}
			else
			{
				this.triggeredLastFrame = Time.frameCount;
			}
			for (int i = 0; i < this.footstepGroups.Count; i++)
			{
				FootstepGroup footstepGroup = this.footstepGroups[i];
				if (!footstepGroup.useLayerFilter || footstepGroup.matchingLayers.Contains(go.layer))
				{
					if (!footstepGroup.useTagFilter || footstepGroup.matchingTags.Contains(go.tag))
					{
						float volume = footstepGroup.volume;
						float? pitch = new float?(footstepGroup.pitch);
						if (!footstepGroup.useFixedPitch)
						{
							pitch = null;
						}
						string variationName = null;
						if (footstepGroup.variationType == EventSounds.VariationType.PlaySpecific)
						{
							variationName = footstepGroup.variationName;
						}
						switch (this.soundSpawnMode)
						{
						case MasterAudio.SoundSpawnLocationMode.MasterAudioLocation:
							MasterAudio.PlaySound(footstepGroup.soundType, volume, pitch, footstepGroup.delaySound, variationName, false, false);
							break;
						case MasterAudio.SoundSpawnLocationMode.CallerLocation:
							MasterAudio.PlaySound3DAtTransform(footstepGroup.soundType, this.Trans, volume, pitch, footstepGroup.delaySound, variationName, false, false);
							break;
						case MasterAudio.SoundSpawnLocationMode.AttachToCaller:
							MasterAudio.PlaySound3DFollowTransform(footstepGroup.soundType, this.Trans, volume, pitch, footstepGroup.delaySound, variationName, false, false);
							break;
						}
					}
				}
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06001121 RID: 4385 RVA: 0x00037834 File Offset: 0x00035A34
		private Transform Trans
		{
			get
			{
				if (this._trans != null)
				{
					return this._trans;
				}
				this._trans = base.transform;
				return this._trans;
			}
		}

		// Token: 0x04000A87 RID: 2695
		public MasterAudio.SoundSpawnLocationMode soundSpawnMode = MasterAudio.SoundSpawnLocationMode.AttachToCaller;

		// Token: 0x04000A88 RID: 2696
		public FootstepSounds.FootstepTriggerMode footstepEvent;

		// Token: 0x04000A89 RID: 2697
		public List<FootstepGroup> footstepGroups = new List<FootstepGroup>();

		// Token: 0x04000A8A RID: 2698
		public EventSounds.RetriggerLimMode retriggerLimitMode;

		// Token: 0x04000A8B RID: 2699
		public int limitPerXFrm;

		// Token: 0x04000A8C RID: 2700
		public float limitPerXSec;

		// Token: 0x04000A8D RID: 2701
		public int triggeredLastFrame = -100;

		// Token: 0x04000A8E RID: 2702
		public float triggeredLastTime = -100f;

		// Token: 0x04000A8F RID: 2703
		private Transform _trans;

		// Token: 0x02000215 RID: 533
		public enum FootstepTriggerMode
		{
			// Token: 0x04000A91 RID: 2705
			None,
			// Token: 0x04000A92 RID: 2706
			OnCollision,
			// Token: 0x04000A93 RID: 2707
			OnTriggerEnter,
			// Token: 0x04000A94 RID: 2708
			OnCollision2D,
			// Token: 0x04000A95 RID: 2709
			OnTriggerEnter2D
		}
	}
}
