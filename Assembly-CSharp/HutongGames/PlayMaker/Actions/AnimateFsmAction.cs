using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005C1 RID: 1473
	public abstract class AnimateFsmAction : FsmStateAction
	{
		// Token: 0x06003284 RID: 12932 RVA: 0x000DAFD8 File Offset: 0x000D91D8
		public override void Reset()
		{
			this.finishEvent = null;
			this.realTime = false;
			this.time = new FsmFloat
			{
				UseVariable = true
			};
			this.speed = new FsmFloat
			{
				UseVariable = true
			};
			this.delay = new FsmFloat
			{
				UseVariable = true
			};
			this.ignoreCurveOffset = new FsmBool
			{
				Value = true
			};
			this.resultFloats = new float[0];
			this.fromFloats = new float[0];
			this.toFloats = new float[0];
			this.endTimes = new float[0];
			this.keyOffsets = new float[0];
			this.curves = new AnimationCurve[0];
			this.finishAction = false;
			this.start = false;
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x000DB09C File Offset: 0x000D929C
		public override void OnEnter()
		{
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.lastTime = FsmTime.RealtimeSinceStartup - this.startTime;
			this.deltaTime = 0f;
			this.currentTime = 0f;
			this.isRunning = false;
			this.finishAction = false;
			this.looping = false;
			this.delayTime = ((!this.delay.IsNone) ? (this.delayTime = this.delay.Value) : 0f);
			this.start = true;
		}

		// Token: 0x06003286 RID: 12934 RVA: 0x000DB12C File Offset: 0x000D932C
		protected void Init()
		{
			this.endTimes = new float[this.curves.Length];
			this.keyOffsets = new float[this.curves.Length];
			this.largestEndTime = 0f;
			for (int i = 0; i < this.curves.Length; i++)
			{
				if (this.curves[i] != null && this.curves[i].keys.Length > 0)
				{
					this.keyOffsets[i] = ((this.curves[i].keys.Length <= 0) ? 0f : ((!this.time.IsNone) ? (this.time.Value / this.curves[i].keys[this.curves[i].length - 1].time * this.curves[i].keys[0].time) : this.curves[i].keys[0].time));
					this.currentTime = ((!this.ignoreCurveOffset.IsNone) ? ((!this.ignoreCurveOffset.Value) ? 0f : this.keyOffsets[i]) : 0f);
					if (!this.time.IsNone)
					{
						this.endTimes[i] = this.time.Value;
					}
					else
					{
						this.endTimes[i] = this.curves[i].keys[this.curves[i].length - 1].time;
					}
					if (this.largestEndTime < this.endTimes[i])
					{
						this.largestEndTime = this.endTimes[i];
					}
					if (!this.looping)
					{
						this.looping = ActionHelpers.IsLoopingWrapMode(this.curves[i].postWrapMode);
					}
				}
				else
				{
					this.endTimes[i] = -1f;
				}
			}
			for (int j = 0; j < this.curves.Length; j++)
			{
				if (this.largestEndTime > 0f && this.endTimes[j] == -1f)
				{
					this.endTimes[j] = this.largestEndTime;
				}
				else if (this.largestEndTime == 0f && this.endTimes[j] == -1f)
				{
					if (this.time.IsNone)
					{
						this.endTimes[j] = 1f;
					}
					else
					{
						this.endTimes[j] = this.time.Value;
					}
				}
			}
			this.UpdateAnimation();
		}

		// Token: 0x06003287 RID: 12935 RVA: 0x000DB3E0 File Offset: 0x000D95E0
		public override void OnUpdate()
		{
			this.CheckStart();
			if (this.isRunning)
			{
				this.UpdateTime();
				this.UpdateAnimation();
				this.CheckFinished();
			}
		}

		// Token: 0x06003288 RID: 12936 RVA: 0x000DB408 File Offset: 0x000D9608
		private void CheckStart()
		{
			if (!this.isRunning && this.start)
			{
				if (this.delayTime >= 0f)
				{
					if (this.realTime)
					{
						this.deltaTime = FsmTime.RealtimeSinceStartup - this.startTime - this.lastTime;
						this.lastTime = FsmTime.RealtimeSinceStartup - this.startTime;
						this.delayTime -= this.deltaTime;
					}
					else
					{
						this.delayTime -= Time.deltaTime;
					}
				}
				else
				{
					this.isRunning = true;
					this.start = false;
				}
			}
		}

		// Token: 0x06003289 RID: 12937 RVA: 0x000DB4B0 File Offset: 0x000D96B0
		private void UpdateTime()
		{
			if (this.realTime)
			{
				this.deltaTime = FsmTime.RealtimeSinceStartup - this.startTime - this.lastTime;
				this.lastTime = FsmTime.RealtimeSinceStartup - this.startTime;
				if (!this.speed.IsNone)
				{
					this.currentTime += this.deltaTime * this.speed.Value;
				}
				else
				{
					this.currentTime += this.deltaTime;
				}
			}
			else if (!this.speed.IsNone)
			{
				this.currentTime += Time.deltaTime * this.speed.Value;
			}
			else
			{
				this.currentTime += Time.deltaTime;
			}
		}

		// Token: 0x0600328A RID: 12938 RVA: 0x000DB584 File Offset: 0x000D9784
		public void UpdateAnimation()
		{
			for (int i = 0; i < this.curves.Length; i++)
			{
				if (this.curves[i] != null && this.curves[i].keys.Length > 0)
				{
					if (this.calculations[i] != AnimateFsmAction.Calculation.None)
					{
						switch (this.calculations[i])
						{
						case AnimateFsmAction.Calculation.SetValue:
							if (!this.time.IsNone)
							{
								this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time);
							}
							else
							{
								this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime);
							}
							break;
						case AnimateFsmAction.Calculation.AddToValue:
							if (!this.time.IsNone)
							{
								this.resultFloats[i] = this.fromFloats[i] + this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time);
							}
							else
							{
								this.resultFloats[i] = this.fromFloats[i] + this.curves[i].Evaluate(this.currentTime);
							}
							break;
						case AnimateFsmAction.Calculation.SubtractFromValue:
							if (!this.time.IsNone)
							{
								this.resultFloats[i] = this.fromFloats[i] - this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time);
							}
							else
							{
								this.resultFloats[i] = this.fromFloats[i] - this.curves[i].Evaluate(this.currentTime);
							}
							break;
						case AnimateFsmAction.Calculation.SubtractValueFromCurve:
							if (!this.time.IsNone)
							{
								this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time) - this.fromFloats[i];
							}
							else
							{
								this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime) - this.fromFloats[i];
							}
							break;
						case AnimateFsmAction.Calculation.MultiplyValue:
							if (!this.time.IsNone)
							{
								this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time) * this.fromFloats[i];
							}
							else
							{
								this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime) * this.fromFloats[i];
							}
							break;
						case AnimateFsmAction.Calculation.DivideValue:
							if (!this.time.IsNone)
							{
								this.resultFloats[i] = ((this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time) == 0f) ? float.MaxValue : (this.fromFloats[i] / this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time)));
							}
							else
							{
								this.resultFloats[i] = ((this.curves[i].Evaluate(this.currentTime) == 0f) ? float.MaxValue : (this.fromFloats[i] / this.curves[i].Evaluate(this.currentTime)));
							}
							break;
						case AnimateFsmAction.Calculation.DivideCurveByValue:
							if (!this.time.IsNone)
							{
								this.resultFloats[i] = ((this.fromFloats[i] == 0f) ? float.MaxValue : (this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time) / this.fromFloats[i]));
							}
							else
							{
								this.resultFloats[i] = ((this.fromFloats[i] == 0f) ? float.MaxValue : (this.curves[i].Evaluate(this.currentTime) / this.fromFloats[i]));
							}
							break;
						}
					}
					else
					{
						this.resultFloats[i] = this.fromFloats[i];
					}
				}
				else
				{
					this.resultFloats[i] = this.fromFloats[i];
				}
			}
		}

		// Token: 0x0600328B RID: 12939 RVA: 0x000DBAF0 File Offset: 0x000D9CF0
		private void CheckFinished()
		{
			if (this.isRunning && !this.looping)
			{
				this.finishAction = true;
				for (int i = 0; i < this.endTimes.Length; i++)
				{
					if (this.currentTime < this.endTimes[i])
					{
						this.finishAction = false;
					}
				}
				this.isRunning = !this.finishAction;
			}
		}

		// Token: 0x040022FD RID: 8957
		[Tooltip("Define time to use your curve scaled to be stretched or shrinked.")]
		public FsmFloat time;

		// Token: 0x040022FE RID: 8958
		[Tooltip("If you define speed, your animation will be speeded up or slowed down.")]
		public FsmFloat speed;

		// Token: 0x040022FF RID: 8959
		[Tooltip("Delayed animimation start.")]
		public FsmFloat delay;

		// Token: 0x04002300 RID: 8960
		[Tooltip("Animation curve start from any time. If IgnoreCurveOffset is true the animation starts right after the state become entered.")]
		public FsmBool ignoreCurveOffset;

		// Token: 0x04002301 RID: 8961
		[Tooltip("Optionally send an Event when the animation finishes.")]
		public FsmEvent finishEvent;

		// Token: 0x04002302 RID: 8962
		[Tooltip("Ignore TimeScale. Useful if the game is paused.")]
		public bool realTime;

		// Token: 0x04002303 RID: 8963
		private float startTime;

		// Token: 0x04002304 RID: 8964
		private float currentTime;

		// Token: 0x04002305 RID: 8965
		private float[] endTimes;

		// Token: 0x04002306 RID: 8966
		private float lastTime;

		// Token: 0x04002307 RID: 8967
		private float deltaTime;

		// Token: 0x04002308 RID: 8968
		private float delayTime;

		// Token: 0x04002309 RID: 8969
		private float[] keyOffsets;

		// Token: 0x0400230A RID: 8970
		protected AnimationCurve[] curves;

		// Token: 0x0400230B RID: 8971
		protected AnimateFsmAction.Calculation[] calculations;

		// Token: 0x0400230C RID: 8972
		protected float[] resultFloats;

		// Token: 0x0400230D RID: 8973
		protected float[] fromFloats;

		// Token: 0x0400230E RID: 8974
		protected float[] toFloats;

		// Token: 0x0400230F RID: 8975
		protected bool finishAction;

		// Token: 0x04002310 RID: 8976
		protected bool isRunning;

		// Token: 0x04002311 RID: 8977
		protected bool looping;

		// Token: 0x04002312 RID: 8978
		private bool start;

		// Token: 0x04002313 RID: 8979
		private float largestEndTime;

		// Token: 0x020005C2 RID: 1474
		public enum Calculation
		{
			// Token: 0x04002315 RID: 8981
			None,
			// Token: 0x04002316 RID: 8982
			SetValue,
			// Token: 0x04002317 RID: 8983
			AddToValue,
			// Token: 0x04002318 RID: 8984
			SubtractFromValue,
			// Token: 0x04002319 RID: 8985
			SubtractValueFromCurve,
			// Token: 0x0400231A RID: 8986
			MultiplyValue,
			// Token: 0x0400231B RID: 8987
			DivideValue,
			// Token: 0x0400231C RID: 8988
			DivideCurveByValue
		}
	}
}
