using System;
using UnityEngine;

// Token: 0x02000023 RID: 35
[Serializable]
public class TouchZone : TouchableControl
{
	// Token: 0x06000166 RID: 358 RVA: 0x0000AD1C File Offset: 0x00008F1C
	private TouchZone.Finger GetFinger(int i)
	{
		return (i != 0) ? ((i != 1) ? null : this.fingerB) : this.fingerA;
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0000AD50 File Offset: 0x00008F50
	public bool Pressed(int fingerId, bool trueOnMidFramePress, bool falseOnMidFrameRelease)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return finger.Pressed(trueOnMidFramePress, falseOnMidFrameRelease);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x0000AD80 File Offset: 0x00008F80
	public bool Pressed(int fingerId)
	{
		return this.Pressed(fingerId, false, false);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0000AD8C File Offset: 0x00008F8C
	public bool UniPressed(bool trueOnMidFramePress, bool falseOnMidFrameRelease)
	{
		return (this.uniCur || (trueOnMidFramePress && this.uniMidFramePressed)) && (!falseOnMidFrameRelease || !this.uniMidFrameReleased);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0000ADC0 File Offset: 0x00008FC0
	public bool UniPressed()
	{
		return this.UniPressed(false, false);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x0000ADCC File Offset: 0x00008FCC
	public bool MultiPressed(bool trueOnMidFramePress, bool falseOnMidFrameRelease)
	{
		return (this.multiCur || (trueOnMidFramePress && this.multiMidFramePressed)) && (!falseOnMidFrameRelease || !this.multiMidFrameReleased);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x0000AE00 File Offset: 0x00009000
	public bool MultiPressed()
	{
		return this.MultiPressed(false, false);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x0000AE0C File Offset: 0x0000900C
	public bool JustPressed(int fingerId, bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return finger.JustPressed(trueOnMidFramePress, trueOnMidFrameRelease);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x0000AE3C File Offset: 0x0000903C
	public bool JustPressed(int fingerId)
	{
		return this.JustPressed(fingerId, false, false);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x0000AE48 File Offset: 0x00009048
	public bool JustUniPressed(bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		return (!this.uniPrev && this.uniCur) || (trueOnMidFramePress && this.uniMidFramePressed) || (trueOnMidFrameRelease && this.uniMidFrameReleased);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x0000AE84 File Offset: 0x00009084
	public bool JustUniPressed()
	{
		return this.JustUniPressed(false, false);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x0000AE90 File Offset: 0x00009090
	public bool JustMultiPressed(bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		return (!this.multiPrev && this.multiCur) || (trueOnMidFramePress && this.multiMidFramePressed) || (trueOnMidFrameRelease && this.multiMidFrameReleased);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x0000AECC File Offset: 0x000090CC
	public bool JustMultiPressed()
	{
		return this.JustMultiPressed(false, false);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x0000AED8 File Offset: 0x000090D8
	public bool JustReleased(int fingerId, bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return finger.JustPressed(trueOnMidFramePress, trueOnMidFrameRelease);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x0000AF08 File Offset: 0x00009108
	public bool JustReleased(int fingerId)
	{
		return this.JustReleased(fingerId, false, false);
	}

	// Token: 0x06000175 RID: 373 RVA: 0x0000AF14 File Offset: 0x00009114
	public bool JustUniReleased(bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		return (this.uniPrev && !this.uniCur) || (trueOnMidFramePress && this.uniMidFramePressed) || (trueOnMidFrameRelease && this.uniMidFrameReleased);
	}

	// Token: 0x06000176 RID: 374 RVA: 0x0000AF50 File Offset: 0x00009150
	public bool JustUniReleased()
	{
		return this.JustUniReleased(false, false);
	}

	// Token: 0x06000177 RID: 375 RVA: 0x0000AF5C File Offset: 0x0000915C
	public bool JustMultiReleased(bool trueOnMidFramePress, bool trueOnMidFrameRelease)
	{
		return (this.multiPrev && !this.multiCur) || (trueOnMidFramePress && this.multiMidFramePressed) || (trueOnMidFrameRelease && this.multiMidFrameReleased);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x0000AF98 File Offset: 0x00009198
	public bool JustMultiReleased()
	{
		return this.JustMultiReleased(false, false);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x0000AFA4 File Offset: 0x000091A4
	public bool JustMidFramePressed(int fingerId)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return finger.midFramePressed;
	}

	// Token: 0x0600017A RID: 378 RVA: 0x0000AFD0 File Offset: 0x000091D0
	public bool JustMidFrameReleased(int fingerId)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return finger.midFrameReleased;
	}

	// Token: 0x0600017B RID: 379 RVA: 0x0000AFFC File Offset: 0x000091FC
	public bool JustMidFrameUniPressed()
	{
		return this.uniMidFramePressed;
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0000B004 File Offset: 0x00009204
	public bool JustMidFrameUniReleased()
	{
		return this.uniMidFrameReleased;
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0000B00C File Offset: 0x0000920C
	public bool JustMidFrameMultiPressed()
	{
		return this.multiMidFramePressed;
	}

	// Token: 0x0600017E RID: 382 RVA: 0x0000B014 File Offset: 0x00009214
	public bool JustMidFrameMultiReleased()
	{
		return this.multiMidFrameReleased;
	}

	// Token: 0x0600017F RID: 383 RVA: 0x0000B01C File Offset: 0x0000921C
	public float GetTouchDuration(int fingerId)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return (!finger.curState) ? 0f : (this.joy.curTime - finger.startTime);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x0000B06C File Offset: 0x0000926C
	public float GetUniTouchDuration()
	{
		return (!this.uniCur) ? 0f : (this.joy.curTime - this.uniStartTime);
	}

	// Token: 0x06000181 RID: 385 RVA: 0x0000B098 File Offset: 0x00009298
	public float GetMultiTouchDuration()
	{
		return (!this.multiCur) ? 0f : (this.joy.curTime - this.multiStartTime);
	}

	// Token: 0x06000182 RID: 386 RVA: 0x0000B0C4 File Offset: 0x000092C4
	public Vector2 GetPos(int fingerId, TouchCoordSys cs)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return this.TransformPos(finger.posCur, cs, false);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x0000B0F8 File Offset: 0x000092F8
	public Vector2 GetPos(int fingerId)
	{
		return this.GetPos(fingerId, TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x0000B104 File Offset: 0x00009304
	public Vector2 GetUniPos(TouchCoordSys cs)
	{
		return this.TransformPos(this.uniPosCur, cs, false);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x0000B114 File Offset: 0x00009314
	public Vector2 GetUniPos()
	{
		return this.GetUniPos(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x06000186 RID: 390 RVA: 0x0000B120 File Offset: 0x00009320
	public Vector2 GetMultiPos(TouchCoordSys cs)
	{
		return this.TransformPos(this.multiPosCur, cs, false);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x0000B130 File Offset: 0x00009330
	public Vector2 GetMultiPos()
	{
		return this.GetMultiPos(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000B13C File Offset: 0x0000933C
	public Vector2 GetStartPos(int fingerId, TouchCoordSys cs)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return this.TransformPos(finger.startPos, cs, false);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000B170 File Offset: 0x00009370
	public Vector2 GetStartPos(int fingerId)
	{
		return this.GetStartPos(fingerId, TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x0000B17C File Offset: 0x0000937C
	public Vector2 GetUniStartPos(TouchCoordSys cs)
	{
		return this.TransformPos(this.uniPosStart, cs, false);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x0000B18C File Offset: 0x0000938C
	public Vector2 GetUniStartPos()
	{
		return this.GetUniStartPos(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x0000B198 File Offset: 0x00009398
	public Vector2 GetMultiStartPos(TouchCoordSys cs)
	{
		return this.TransformPos(this.multiPosStart, cs, false);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x0000B1A8 File Offset: 0x000093A8
	public Vector2 GetMultiStartPos()
	{
		return this.GetMultiStartPos(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0000B1B4 File Offset: 0x000093B4
	public Vector2 GetDragVec(int fingerId, TouchCoordSys cs, bool raw)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		if (!raw && !finger.moved)
		{
			return Vector2.zero;
		}
		return this.TransformPos(finger.posCur - finger.startPos, cs, true);
	}

	// Token: 0x0600018F RID: 399 RVA: 0x0000B20C File Offset: 0x0000940C
	public Vector2 GetDragVec(int fingerId)
	{
		return this.GetDragVec(fingerId, TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x0000B218 File Offset: 0x00009418
	public Vector2 GetDragVec(int fingerId, TouchCoordSys cs)
	{
		return this.GetDragVec(fingerId, cs, false);
	}

	// Token: 0x06000191 RID: 401 RVA: 0x0000B224 File Offset: 0x00009424
	public Vector2 GetDragVec(int fingerId, bool raw)
	{
		return this.GetDragVec(fingerId, TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x06000192 RID: 402 RVA: 0x0000B230 File Offset: 0x00009430
	public Vector2 GetDragVecRaw(int fingerId)
	{
		return this.GetDragVec(fingerId, TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x0000B23C File Offset: 0x0000943C
	public Vector2 GetDragVecRaw(int fingerId, TouchCoordSys cs)
	{
		return this.GetDragVec(fingerId, cs, true);
	}

	// Token: 0x06000194 RID: 404 RVA: 0x0000B248 File Offset: 0x00009448
	public Vector2 GetUniDragVec(TouchCoordSys cs, bool raw)
	{
		if (!raw && !this.uniMoved)
		{
			return Vector2.zero;
		}
		return this.TransformPos(this.uniTotalDragCur, cs, true);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x0000B270 File Offset: 0x00009470
	public Vector2 GetUniDragVec()
	{
		return this.GetUniDragVec(TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x0000B27C File Offset: 0x0000947C
	public Vector2 GetUniDragVec(TouchCoordSys cs)
	{
		return this.GetUniDragVec(cs, false);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x0000B288 File Offset: 0x00009488
	public Vector2 GetUniDragVec(bool raw)
	{
		return this.GetUniDragVec(TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x0000B294 File Offset: 0x00009494
	public Vector2 GetUniDragVecRaw()
	{
		return this.GetUniDragVec(TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x06000199 RID: 409 RVA: 0x0000B2A0 File Offset: 0x000094A0
	public Vector2 GetUniDragVecRaw(TouchCoordSys cs)
	{
		return this.GetUniDragVec(cs, true);
	}

	// Token: 0x0600019A RID: 410 RVA: 0x0000B2AC File Offset: 0x000094AC
	public Vector2 GetMultiDragVec(TouchCoordSys cs, bool raw)
	{
		if (!raw && !this.uniMoved)
		{
			return Vector2.zero;
		}
		return this.TransformPos(this.multiPosCur - this.multiPosStart, cs, true);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0000B2EC File Offset: 0x000094EC
	public Vector2 GetMultiDragVec()
	{
		return this.GetMultiDragVec(TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x0600019C RID: 412 RVA: 0x0000B2F8 File Offset: 0x000094F8
	public Vector2 GetMultiDragVec(TouchCoordSys cs)
	{
		return this.GetMultiDragVec(cs, false);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x0000B304 File Offset: 0x00009504
	public Vector2 GetMultiDragVec(bool raw)
	{
		return this.GetMultiDragVec(TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x0600019E RID: 414 RVA: 0x0000B310 File Offset: 0x00009510
	public Vector2 GetMultiDragVecRaw()
	{
		return this.GetMultiDragVec(TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x0000B31C File Offset: 0x0000951C
	public Vector2 GetMultiDragVecRaw(TouchCoordSys cs)
	{
		return this.GetMultiDragVec(cs, true);
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000B328 File Offset: 0x00009528
	public Vector2 GetDragDelta(int fingerId, TouchCoordSys cs, bool raw)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		if (!raw && !finger.moved)
		{
			return Vector2.zero;
		}
		return this.TransformPos((raw || !finger.justMoved) ? (finger.posCur - finger.posPrev) : (finger.posCur - finger.startPos), cs, true);
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000B3A8 File Offset: 0x000095A8
	public Vector2 GetDragDelta(int fingerId)
	{
		return this.GetDragDelta(fingerId, TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x0000B3B4 File Offset: 0x000095B4
	public Vector2 GetDragDelta(int fingerId, TouchCoordSys cs)
	{
		return this.GetDragDelta(fingerId, cs, false);
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x0000B3C0 File Offset: 0x000095C0
	public Vector2 GetDragDelta(int fingerId, bool raw)
	{
		return this.GetDragDelta(fingerId, TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000B3CC File Offset: 0x000095CC
	public Vector2 GetDragDeltaRaw(int fingerId)
	{
		return this.GetDragDelta(fingerId, TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000B3D8 File Offset: 0x000095D8
	public Vector2 GetDragDeltaRaw(int fingerId, TouchCoordSys cs)
	{
		return this.GetDragDelta(fingerId, cs, true);
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x0000B3E4 File Offset: 0x000095E4
	public Vector2 GetUniDragDelta(TouchCoordSys cs, bool raw)
	{
		if (!raw && !this.uniMoved)
		{
			return Vector2.zero;
		}
		return this.TransformPos((raw || !this.uniJustMoved) ? (this.uniTotalDragCur - this.uniTotalDragPrev) : this.uniTotalDragCur, cs, true);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0000B440 File Offset: 0x00009640
	public Vector2 GetUniDragDelta()
	{
		return this.GetUniDragDelta(TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000B44C File Offset: 0x0000964C
	public Vector2 GetUniDragDelta(TouchCoordSys cs)
	{
		return this.GetUniDragDelta(cs, false);
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000B458 File Offset: 0x00009658
	public Vector2 GetUniDragDelta(bool raw)
	{
		return this.GetUniDragDelta(TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x0000B464 File Offset: 0x00009664
	public Vector2 GetUniDragDeltaRaw()
	{
		return this.GetUniDragDelta(TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x060001AB RID: 427 RVA: 0x0000B470 File Offset: 0x00009670
	public Vector2 GetUniDragDeltaRaw(TouchCoordSys cs)
	{
		return this.GetUniDragDelta(cs, true);
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000B47C File Offset: 0x0000967C
	public Vector2 GetMultiDragDelta(TouchCoordSys cs, bool raw)
	{
		if (!raw && !this.multiMoved)
		{
			return Vector2.zero;
		}
		return this.TransformPos((raw || !this.multiJustMoved) ? (this.multiPosCur - this.multiPosPrev) : (this.multiPosCur - this.multiPosStart), cs, true);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x0000B4E0 File Offset: 0x000096E0
	public Vector2 GetMultiDragDelta()
	{
		return this.GetMultiDragDelta(TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000B4EC File Offset: 0x000096EC
	public Vector2 GetMultiDragDelta(TouchCoordSys cs)
	{
		return this.GetMultiDragDelta(cs, false);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000B4F8 File Offset: 0x000096F8
	public Vector2 GetMultiDragDelta(bool raw)
	{
		return this.GetMultiDragDelta(TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0000B504 File Offset: 0x00009704
	public Vector2 GetMultiDragDeltaRaw()
	{
		return this.GetMultiDragDelta(TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000B510 File Offset: 0x00009710
	public Vector2 GetMultiDragDeltaRaw(TouchCoordSys cs)
	{
		return this.GetMultiDragDelta(cs, true);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000B51C File Offset: 0x0000971C
	public bool Dragged(int fingerId)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return finger.curState && finger.moved;
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x0000B558 File Offset: 0x00009758
	public bool UniDragged()
	{
		return this.uniCur && this.uniMoved;
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000B570 File Offset: 0x00009770
	public bool MultiDragged()
	{
		return this.multiCur && this.multiMoved;
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x0000B588 File Offset: 0x00009788
	public bool JustDragged(int fingerId)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return finger.curState && finger.justMoved;
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000B5C4 File Offset: 0x000097C4
	public bool JustUniDragged()
	{
		return this.uniCur && this.uniJustMoved;
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x0000B5DC File Offset: 0x000097DC
	public bool JustMultiDragged()
	{
		return this.multiCur && this.multiJustMoved;
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000B5F4 File Offset: 0x000097F4
	public Vector2 GetDragVel(int fingerId, TouchCoordSys cs)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return this.TransformPos(finger.dragVel, cs, true);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0000B628 File Offset: 0x00009828
	public Vector2 GetDragVel(int fingerId)
	{
		return this.GetDragVel(fingerId, TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x0000B634 File Offset: 0x00009834
	public Vector2 GetUniDragVel(TouchCoordSys cs)
	{
		return this.TransformPos(this.uniDragVel, cs, true);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x0000B644 File Offset: 0x00009844
	public Vector2 GetUniDragVel()
	{
		return this.GetUniDragVel(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x0000B650 File Offset: 0x00009850
	public Vector2 GetMultiDragVel(TouchCoordSys cs)
	{
		return this.TransformPos(this.multiDragVel, cs, true);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x0000B660 File Offset: 0x00009860
	public Vector2 GetMultiDragVel()
	{
		return this.GetMultiDragVel(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x0000B66C File Offset: 0x0000986C
	public bool Twisted()
	{
		return this.twistMoved;
	}

	// Token: 0x060001BF RID: 447 RVA: 0x0000B674 File Offset: 0x00009874
	public bool JustTwisted()
	{
		return this.twistJustMoved;
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x0000B67C File Offset: 0x0000987C
	public float GetTwistVel()
	{
		return this.twistVel;
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x0000B684 File Offset: 0x00009884
	public float GetTotalTwist(bool raw)
	{
		if (!raw && !this.twistMoved)
		{
			return 0f;
		}
		return this.twistCur;
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x0000B6A4 File Offset: 0x000098A4
	public float GetTotalTwist()
	{
		return this.GetTotalTwist(false);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000B6B0 File Offset: 0x000098B0
	public float GetTotalTwistRaw()
	{
		return this.GetTotalTwist(true);
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000B6BC File Offset: 0x000098BC
	public float GetTwistDelta(bool raw)
	{
		if (!raw && this.twistJustMoved)
		{
			return this.twistCur;
		}
		return Mathf.DeltaAngle(this.twistPrev, this.twistCur);
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x0000B6E8 File Offset: 0x000098E8
	public float GetTwistDelta()
	{
		return this.GetTwistDelta(false);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x0000B6F4 File Offset: 0x000098F4
	public float GetTwistDeltaRaw()
	{
		return this.GetTwistDelta(true);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x0000B700 File Offset: 0x00009900
	public bool Pinched()
	{
		return this.pinchMoved;
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x0000B708 File Offset: 0x00009908
	public bool JustPinched()
	{
		return this.pinchJustMoved;
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x0000B710 File Offset: 0x00009910
	public float GetPinchDist(TouchCoordSys cs, bool raw)
	{
		if (!this.multiCur || (!raw && !this.pinchMoved))
		{
			return 0f;
		}
		return this.TransformPos(this.pinchCurDist, cs);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x0000B744 File Offset: 0x00009944
	public float GetPinchDist()
	{
		return this.GetPinchDist(TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x0000B750 File Offset: 0x00009950
	public float GetPinchDist(TouchCoordSys cs)
	{
		return this.GetPinchDist(cs, false);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000B75C File Offset: 0x0000995C
	public float GetPinchDist(bool raw)
	{
		return this.GetPinchDist(TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000B768 File Offset: 0x00009968
	public float GetPinchDistRaw()
	{
		return this.GetPinchDist(TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000B774 File Offset: 0x00009974
	public float GetPinchDistRaw(TouchCoordSys cs)
	{
		return this.GetPinchDist(cs, true);
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0000B780 File Offset: 0x00009980
	public float GetPinchDistDelta(TouchCoordSys cs, bool raw)
	{
		if (!this.multiCur || (!raw && !this.pinchMoved))
		{
			return 0f;
		}
		return this.TransformPos(this.pinchCurDist - ((raw || !this.pinchJustMoved) ? this.pinchPrevDist : this.pinchDistStart), cs);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0000B7E0 File Offset: 0x000099E0
	public float GetPinchDistDelta()
	{
		return this.GetPinchDistDelta(TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x0000B7EC File Offset: 0x000099EC
	public float GetPinchDistDelta(TouchCoordSys cs)
	{
		return this.GetPinchDistDelta(cs, false);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0000B7F8 File Offset: 0x000099F8
	public float GetPinchDistDelta(bool raw)
	{
		return this.GetPinchDistDelta(TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x0000B804 File Offset: 0x00009A04
	public float GetPinchDistDeltaRaw()
	{
		return this.GetPinchDistDelta(TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x0000B810 File Offset: 0x00009A10
	public float GetPinchDistDeltaRaw(TouchCoordSys cs)
	{
		return this.GetPinchDistDelta(cs, true);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0000B81C File Offset: 0x00009A1C
	public float GetPinchScale(bool raw)
	{
		if (!this.multiCur || (!raw && !this.pinchMoved))
		{
			return 1f;
		}
		return this.pinchCurDist / this.pinchDistStart;
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0000B850 File Offset: 0x00009A50
	public float GetPinchScale()
	{
		return this.GetPinchScale(false);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000B85C File Offset: 0x00009A5C
	public float GetPinchScaleRaw()
	{
		return this.GetPinchScale(true);
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x0000B868 File Offset: 0x00009A68
	public float GetPinchRelativeScale(bool raw)
	{
		if (!this.multiCur || (!raw && !this.pinchMoved))
		{
			return 1f;
		}
		return this.pinchCurDist / ((raw || !this.pinchJustMoved) ? this.pinchPrevDist : this.pinchDistStart);
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0000B8C0 File Offset: 0x00009AC0
	public float GetPinchRelativeScale()
	{
		return this.GetPinchRelativeScale(false);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000B8CC File Offset: 0x00009ACC
	public float GetPinchRelativeScaleRaw()
	{
		return this.GetPinchRelativeScale(true);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x0000B8D8 File Offset: 0x00009AD8
	public float GetPinchDistVel()
	{
		return this.pinchDistVel;
	}

	// Token: 0x060001DC RID: 476 RVA: 0x0000B8E0 File Offset: 0x00009AE0
	public bool JustTapped()
	{
		return this.fingerA.JustTapped(false);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x0000B8F0 File Offset: 0x00009AF0
	public bool JustMultiTapped()
	{
		return this.justMultiTapped;
	}

	// Token: 0x060001DE RID: 478 RVA: 0x0000B8F8 File Offset: 0x00009AF8
	public bool JustSingleTapped()
	{
		return this.fingerA.JustTapped(true);
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0000B908 File Offset: 0x00009B08
	public bool JustMultiSingleTapped()
	{
		return this.justMultiDelayTapped;
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0000B910 File Offset: 0x00009B10
	public bool JustDoubleTapped()
	{
		return this.fingerA.JustDoubleTapped();
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x0000B920 File Offset: 0x00009B20
	public bool JustMultiDoubleTapped()
	{
		return this.justMultiDoubleTapped;
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0000B928 File Offset: 0x00009B28
	public Vector2 GetTapPos(TouchCoordSys cs)
	{
		return this.fingerA.GetTapPos(cs);
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0000B938 File Offset: 0x00009B38
	public Vector2 GetTapPos()
	{
		return this.GetTapPos(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000B944 File Offset: 0x00009B44
	public Vector2 GetMultiTapPos(TouchCoordSys cs)
	{
		return this.TransformPos(this.lastMultiTapPos, cs, false);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000B954 File Offset: 0x00009B54
	public Vector2 GetMultiTapPos()
	{
		return this.GetMultiTapPos(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000B960 File Offset: 0x00009B60
	public Vector2 GetReleasedStartPos(int fingerId, TouchCoordSys cs)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return this.TransformPos(finger.endedPosStart, cs, false);
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x0000B994 File Offset: 0x00009B94
	public Vector2 GetReleasedStartPos(int fingerId)
	{
		return this.GetReleasedStartPos(fingerId, TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0000B9A0 File Offset: 0x00009BA0
	public Vector2 GetReleasedUniStartPos(TouchCoordSys cs)
	{
		return this.TransformPos(this.endedUniPosStart, cs, false);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x0000B9B0 File Offset: 0x00009BB0
	public Vector2 GetReleasedUniStartPos()
	{
		return this.GetReleasedUniStartPos(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x060001EA RID: 490 RVA: 0x0000B9BC File Offset: 0x00009BBC
	public Vector2 GetReleasedMultiStartPos(TouchCoordSys cs)
	{
		return this.TransformPos(this.endedMultiPosStart, cs, false);
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0000B9CC File Offset: 0x00009BCC
	public Vector2 GetReleasedMultiStartPos()
	{
		return this.GetReleasedMultiStartPos(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x0000B9D8 File Offset: 0x00009BD8
	public Vector2 GetReleasedEndPos(int fingerId, TouchCoordSys cs)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return this.TransformPos(finger.endedPosEnd, cs, false);
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000BA0C File Offset: 0x00009C0C
	public Vector2 GetReleasedEndPos(int fingerId)
	{
		return this.GetReleasedEndPos(fingerId, TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x0000BA18 File Offset: 0x00009C18
	public Vector2 GetReleasedUniEndPos(TouchCoordSys cs)
	{
		return this.TransformPos(this.endedUniPosEnd, cs, false);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0000BA28 File Offset: 0x00009C28
	public Vector2 GetReleasedUniEndPos()
	{
		return this.GetReleasedUniEndPos(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x0000BA34 File Offset: 0x00009C34
	public Vector2 GetReleasedMultiEndPos(TouchCoordSys cs)
	{
		return this.TransformPos(this.endedMultiPosEnd, cs, false);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x0000BA44 File Offset: 0x00009C44
	public Vector2 GetReleasedMultiEndPos()
	{
		return this.GetReleasedMultiEndPos(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x0000BA50 File Offset: 0x00009C50
	public bool ReleasedDragged(int fingerId)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return finger.endedMoved;
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x0000BA7C File Offset: 0x00009C7C
	public bool ReleasedUniDragged()
	{
		return this.endedUniMoved;
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x0000BA84 File Offset: 0x00009C84
	public bool ReleasedMultiDragged()
	{
		return this.endedMultiMoved;
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x0000BA8C File Offset: 0x00009C8C
	public bool ReleasedMoved(int fingerId)
	{
		return this.ReleasedDragged(fingerId);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000BA98 File Offset: 0x00009C98
	public bool ReleasedUniMoved()
	{
		return this.ReleasedUniDragged();
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0000BAA0 File Offset: 0x00009CA0
	public bool ReleasedMultiMoved()
	{
		return this.ReleasedMultiDragged();
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x0000BAA8 File Offset: 0x00009CA8
	public Vector2 GetReleasedDragVec(int fingerId, TouchCoordSys cs, bool raw)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		if (!raw && !finger.endedMoved)
		{
			return Vector2.zero;
		}
		return this.TransformPos(finger.endedPosEnd - finger.endedPosStart, cs, true);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000BB00 File Offset: 0x00009D00
	public Vector2 GetReleasedDragVec(int fingerId)
	{
		return this.GetReleasedDragVec(fingerId, TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x060001FA RID: 506 RVA: 0x0000BB0C File Offset: 0x00009D0C
	public Vector2 GetReleasedDragVec(int fingerId, TouchCoordSys cs)
	{
		return this.GetReleasedDragVec(fingerId, cs, false);
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0000BB18 File Offset: 0x00009D18
	public Vector2 GetReleasedDragVec(int fingerId, bool raw)
	{
		return this.GetReleasedDragVec(fingerId, TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000BB24 File Offset: 0x00009D24
	public Vector2 GetReleasedDragVecRaw(int fingerId)
	{
		return this.GetReleasedDragVec(fingerId, TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000BB30 File Offset: 0x00009D30
	public Vector2 GetReleasedDragVecRaw(int fingerId, TouchCoordSys cs)
	{
		return this.GetReleasedDragVec(fingerId, cs, true);
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000BB3C File Offset: 0x00009D3C
	public Vector2 GetReleasedUniDragVec(TouchCoordSys cs, bool raw)
	{
		if (!raw && !this.endedUniMoved)
		{
			return Vector2.zero;
		}
		return this.TransformPos(this.endedUniTotalDrag, cs, true);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0000BB64 File Offset: 0x00009D64
	public Vector2 GetReleasedUniDragVec()
	{
		return this.GetReleasedUniDragVec(TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000BB70 File Offset: 0x00009D70
	public Vector2 GetReleasedUniDragVec(TouchCoordSys cs)
	{
		return this.GetReleasedUniDragVec(cs, false);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0000BB7C File Offset: 0x00009D7C
	public Vector2 GetReleasedUniDragVec(bool raw)
	{
		return this.GetReleasedUniDragVec(TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000BB88 File Offset: 0x00009D88
	public Vector2 GetReleasedUniDragVecRaw()
	{
		return this.GetReleasedUniDragVec(TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0000BB94 File Offset: 0x00009D94
	public Vector2 GetReleasedUniDragVecRaw(TouchCoordSys cs)
	{
		return this.GetReleasedUniDragVec(cs, true);
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000BBA0 File Offset: 0x00009DA0
	public Vector2 GetReleasedMultiDragVec(TouchCoordSys cs, bool raw)
	{
		if (!raw && !this.endedMultiMoved)
		{
			return Vector2.zero;
		}
		return this.TransformPos(this.endedMultiPosEnd - this.endedMultiPosStart, cs, true);
	}

	// Token: 0x06000205 RID: 517 RVA: 0x0000BBE0 File Offset: 0x00009DE0
	public Vector2 GetReleasedMultiDragVec()
	{
		return this.GetReleasedMultiDragVec(TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x0000BBEC File Offset: 0x00009DEC
	public Vector2 GetReleasedMultiDragVec(TouchCoordSys cs)
	{
		return this.GetReleasedMultiDragVec(cs, false);
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0000BBF8 File Offset: 0x00009DF8
	public Vector2 GetReleasedMultiDragVec(bool raw)
	{
		return this.GetReleasedMultiDragVec(TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0000BC04 File Offset: 0x00009E04
	public Vector2 GetReleasedMultiDragVecRaw()
	{
		return this.GetReleasedMultiDragVec(TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x0000BC10 File Offset: 0x00009E10
	public Vector2 GetReleasedMultiDragVecRaw(TouchCoordSys cs)
	{
		return this.GetReleasedMultiDragVec(cs, true);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x0000BC1C File Offset: 0x00009E1C
	public float GetReleasedDuration(int fingerId)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		return finger.endedEndTime - finger.endedStartTime;
	}

	// Token: 0x0600020B RID: 523 RVA: 0x0000BC50 File Offset: 0x00009E50
	public float GetReleasedUniDuration()
	{
		return this.endedUniEndTime - this.endedUniStartTime;
	}

	// Token: 0x0600020C RID: 524 RVA: 0x0000BC60 File Offset: 0x00009E60
	public float GetReleasedMultiDuration()
	{
		return this.endedMultiEndTime - this.endedMultiStartTime;
	}

	// Token: 0x0600020D RID: 525 RVA: 0x0000BC70 File Offset: 0x00009E70
	public Vector2 GetReleasedDragVel(int fingerId, TouchCoordSys cs, bool raw)
	{
		TouchZone.Finger finger = (fingerId != 1) ? this.fingerA : this.fingerB;
		if (!raw && !finger.endedMoved)
		{
			return Vector2.zero;
		}
		return this.TransformPos(finger.endedDragVel, cs, true);
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0000BCBC File Offset: 0x00009EBC
	public Vector2 GetReleasedDragVel(int fingerId)
	{
		return this.GetReleasedDragVel(fingerId, TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0000BCC8 File Offset: 0x00009EC8
	public Vector2 GetReleasedDragVel(int fingerId, TouchCoordSys cs)
	{
		return this.GetReleasedDragVel(fingerId, cs, false);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x0000BCD4 File Offset: 0x00009ED4
	public Vector2 GetReleasedDragVel(int fingerId, bool raw)
	{
		return this.GetReleasedDragVel(fingerId, TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x0000BCE0 File Offset: 0x00009EE0
	public Vector2 GetReleasedDragVelRaw(int fingerId)
	{
		return this.GetReleasedDragVel(fingerId, TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x06000212 RID: 530 RVA: 0x0000BCEC File Offset: 0x00009EEC
	public Vector2 GetReleasedDragVelRaw(int fingerId, TouchCoordSys cs)
	{
		return this.GetReleasedDragVel(fingerId, cs, true);
	}

	// Token: 0x06000213 RID: 531 RVA: 0x0000BCF8 File Offset: 0x00009EF8
	public Vector2 GetReleasedUniDragVel(TouchCoordSys cs, bool raw)
	{
		if (!raw && !this.endedUniMoved)
		{
			return Vector2.zero;
		}
		return this.TransformPos(this.endedUniDragVel, cs, true);
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0000BD20 File Offset: 0x00009F20
	public Vector2 GetReleasedUniDragVel()
	{
		return this.GetReleasedUniDragVel(TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x06000215 RID: 533 RVA: 0x0000BD2C File Offset: 0x00009F2C
	public Vector2 GetReleasedUniDragVel(TouchCoordSys cs)
	{
		return this.GetReleasedUniDragVel(cs, false);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0000BD38 File Offset: 0x00009F38
	public Vector2 GetReleasedUniDragVel(bool raw)
	{
		return this.GetReleasedUniDragVel(TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x06000217 RID: 535 RVA: 0x0000BD44 File Offset: 0x00009F44
	public Vector2 GetReleasedUniDragVelRaw()
	{
		return this.GetReleasedUniDragVel(TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0000BD50 File Offset: 0x00009F50
	public Vector2 GetReleasedUniDragVelRaw(TouchCoordSys cs)
	{
		return this.GetReleasedUniDragVel(cs, true);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x0000BD5C File Offset: 0x00009F5C
	public Vector2 GetReleasedMultiDragVel(TouchCoordSys cs, bool raw)
	{
		if (!raw && !this.endedMultiMoved)
		{
			return Vector2.zero;
		}
		return this.TransformPos(this.endedMultiDragVel, cs, true);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x0000BD84 File Offset: 0x00009F84
	public Vector2 GetReleasedMultiDragVel()
	{
		return this.GetReleasedMultiDragVel(TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x0600021B RID: 539 RVA: 0x0000BD90 File Offset: 0x00009F90
	public Vector2 GetReleasedMultiDragVel(TouchCoordSys cs)
	{
		return this.GetReleasedMultiDragVel(cs, false);
	}

	// Token: 0x0600021C RID: 540 RVA: 0x0000BD9C File Offset: 0x00009F9C
	public Vector2 GetReleasedMultiDragVel(bool raw)
	{
		return this.GetReleasedMultiDragVel(TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x0000BDA8 File Offset: 0x00009FA8
	public Vector2 GetReleasedMultiDragVelRaw()
	{
		return this.GetReleasedMultiDragVel(TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x0000BDB4 File Offset: 0x00009FB4
	public Vector2 GetReleasedMultiDragVelRaw(TouchCoordSys cs)
	{
		return this.GetReleasedMultiDragVel(cs, true);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x0000BDC0 File Offset: 0x00009FC0
	public bool ReleasedTwisted()
	{
		return this.endedTwistMoved;
	}

	// Token: 0x06000220 RID: 544 RVA: 0x0000BDC8 File Offset: 0x00009FC8
	public bool ReleasedTwistMoved()
	{
		return this.ReleasedTwisted();
	}

	// Token: 0x06000221 RID: 545 RVA: 0x0000BDD0 File Offset: 0x00009FD0
	public float GetReleasedTwistAngle(bool raw)
	{
		if (!raw && !this.endedTwistMoved)
		{
			return 0f;
		}
		return this.endedTwistAngle;
	}

	// Token: 0x06000222 RID: 546 RVA: 0x0000BDF0 File Offset: 0x00009FF0
	public float GetReleasedTwistAngle()
	{
		return this.GetReleasedTwistAngle(false);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x0000BDFC File Offset: 0x00009FFC
	public float GetReleasedTwistAngleRaw()
	{
		return this.GetReleasedTwistAngle(true);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x0000BE08 File Offset: 0x0000A008
	public float GetReleasedTwistVel(bool raw)
	{
		if (!raw && !this.endedTwistMoved)
		{
			return 0f;
		}
		return this.endedTwistVel;
	}

	// Token: 0x06000225 RID: 549 RVA: 0x0000BE28 File Offset: 0x0000A028
	public float GetReleasedTwistVel()
	{
		return this.GetReleasedTwistVel(false);
	}

	// Token: 0x06000226 RID: 550 RVA: 0x0000BE34 File Offset: 0x0000A034
	public float GetReleasedTwistVelRaw()
	{
		return this.GetReleasedTwistVel(true);
	}

	// Token: 0x06000227 RID: 551 RVA: 0x0000BE40 File Offset: 0x0000A040
	public bool ReleasedPinched()
	{
		return this.endedPinchMoved;
	}

	// Token: 0x06000228 RID: 552 RVA: 0x0000BE48 File Offset: 0x0000A048
	public bool ReleasedPinchMoved()
	{
		return this.ReleasedPinched();
	}

	// Token: 0x06000229 RID: 553 RVA: 0x0000BE50 File Offset: 0x0000A050
	public float GetReleasedPinchScale(bool raw)
	{
		if (!raw && !this.endedPinchMoved)
		{
			return 1f;
		}
		return this.endedPinchDistEnd / this.endedPinchDistStart;
	}

	// Token: 0x0600022A RID: 554 RVA: 0x0000BE84 File Offset: 0x0000A084
	public float GetReleasedPinchScale()
	{
		return this.GetReleasedPinchScale(false);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x0000BE90 File Offset: 0x0000A090
	public float GetReleasedPinchScaleRaw()
	{
		return this.GetReleasedPinchScale(true);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x0000BE9C File Offset: 0x0000A09C
	public float GetReleasedPinchStartDist(TouchCoordSys cs)
	{
		return this.TransformPos(this.endedPinchDistStart, cs);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x0000BEAC File Offset: 0x0000A0AC
	public float GetReleasedPinchStartDist()
	{
		return this.GetReleasedPinchStartDist(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x0000BEB8 File Offset: 0x0000A0B8
	public float GetReleasedPinchEndDist(TouchCoordSys cs)
	{
		return this.TransformPos(this.endedPinchDistEnd, cs);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x0000BEC8 File Offset: 0x0000A0C8
	public float GetReleasedPinchEndDist()
	{
		return this.GetReleasedPinchEndDist(TouchCoordSys.SCREEN_PX);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x0000BED4 File Offset: 0x0000A0D4
	public float GetReleasedPinchDistVel(TouchCoordSys cs, bool raw)
	{
		if (!raw && !this.endedPinchMoved)
		{
			return 0f;
		}
		return this.TransformPos(this.endedPinchDistVel, cs);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x0000BF08 File Offset: 0x0000A108
	public float GetReleasedPinchDistVel()
	{
		return this.GetReleasedPinchDistVel(TouchCoordSys.SCREEN_PX, false);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x0000BF14 File Offset: 0x0000A114
	public float GetReleasedPinchDistVel(TouchCoordSys cs)
	{
		return this.GetReleasedPinchDistVel(cs, false);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x0000BF20 File Offset: 0x0000A120
	public float GetReleasedPinchDistVel(bool raw)
	{
		return this.GetReleasedPinchDistVel(TouchCoordSys.SCREEN_PX, raw);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0000BF2C File Offset: 0x0000A12C
	public float GetReleasedPinchDistVelRaw()
	{
		return this.GetReleasedPinchDistVel(TouchCoordSys.SCREEN_PX, true);
	}

	// Token: 0x06000235 RID: 565 RVA: 0x0000BF38 File Offset: 0x0000A138
	public float GetReleasedPinchDistVelRaw(TouchCoordSys cs)
	{
		return this.GetReleasedPinchDistVel(cs, true);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0000BF44 File Offset: 0x0000A144
	public void TotalTakeover()
	{
		this.joy.EndTouch(this.fingerA.touchId, this);
		this.joy.EndTouch(this.fingerB.touchId, this);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x0000BF80 File Offset: 0x0000A180
	public override void Enable(bool skipAnimation)
	{
		this.enabled = true;
		this.AnimateParams((!this.overrideScale) ? this.joy.releasedZoneScale : this.releasedScale, TouchController.ScaleAlpha((!this.overrideColors) ? this.joy.defaultReleasedZoneColor : this.releasedColor, (float)((!this.visible) ? 0 : 1)), (!skipAnimation) ? ((!this.overrideAnimDuration) ? this.joy.enableAnimDuration : this.enableAnimDuration) : 0f);
	}

	// Token: 0x06000238 RID: 568 RVA: 0x0000C028 File Offset: 0x0000A228
	public override void Disable(bool skipAnim)
	{
		this.enabled = false;
		this.ReleaseTouches();
		this.AnimateParams((!this.overrideScale) ? this.joy.disabledZoneScale : this.disabledScale, TouchController.ScaleAlpha((!this.overrideColors) ? this.joy.defaultDisabledZoneColor : this.disabledColor, (float)((!this.visible) ? 0 : 1)), (!skipAnim) ? ((!this.overrideAnimDuration) ? this.joy.disableAnimDuration : this.disableAnimDuration) : 0f);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x0000C0D4 File Offset: 0x0000A2D4
	public override void Show(bool skipAnim)
	{
		this.visible = true;
		this.AnimateParams((!this.overrideScale) ? ((!this.enabled) ? this.joy.disabledZoneScale : this.joy.releasedZoneScale) : ((!this.enabled) ? this.disabledScale : this.releasedScale), (!this.overrideColors) ? ((!this.enabled) ? this.joy.defaultDisabledZoneColor : this.joy.defaultReleasedZoneColor) : ((!this.enabled) ? this.disabledColor : this.releasedColor), (!skipAnim) ? ((!this.overrideAnimDuration) ? this.joy.showAnimDuration : this.showAnimDuration) : 0f);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x0000C1C4 File Offset: 0x0000A3C4
	public override void Hide(bool skipAnim)
	{
		this.visible = false;
		this.ReleaseTouches();
		Color end = this.animColor.end;
		end.a = 0f;
		this.AnimateParams(this.animScale.end, end, (!skipAnim) ? ((!this.overrideAnimDuration) ? this.joy.hideAnimDuration : this.hideAnimDuration) : 0f);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x0000C23C File Offset: 0x0000A43C
	public void SetRect(Rect r)
	{
		if (this.screenRectPx != r)
		{
			this.screenRectPx = r;
			this.posPx = r.center;
			if (this.shape == TouchController.ControlShape.CIRCLE)
			{
				this.sizePx.x = (this.sizePx.y = Mathf.Min(r.width, r.height));
			}
			else
			{
				this.sizePx.x = r.width;
				this.sizePx.y = r.height;
			}
			this.OnReset();
		}
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0000C2D4 File Offset: 0x0000A4D4
	public override void ResetRect()
	{
		this.SetRect(this.layoutRectPx);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x0000C2E4 File Offset: 0x0000A4E4
	public Rect GetRect(bool getAutoRect)
	{
		return (!getAutoRect) ? this.screenRectPx : this.layoutRectPx;
	}

	// Token: 0x0600023E RID: 574 RVA: 0x0000C30C File Offset: 0x0000A50C
	public Rect GetRect()
	{
		return this.GetRect(false);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x0000C318 File Offset: 0x0000A518
	public Rect GetDisplayRect(bool applyScale)
	{
		Rect cenRect = this.screenRectPx;
		if (this.shape == TouchController.ControlShape.CIRCLE || this.shape == TouchController.ControlShape.RECT)
		{
			cenRect = TouchController.GetCenRect(this.posPx, this.sizePx * ((!applyScale) ? 1f : this.animScale.cur));
		}
		return cenRect;
	}

	// Token: 0x06000240 RID: 576 RVA: 0x0000C378 File Offset: 0x0000A578
	public Rect GetDisplayRect()
	{
		return this.GetDisplayRect(true);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x0000C384 File Offset: 0x0000A584
	public Color GetColor()
	{
		return this.animColor.cur;
	}

	// Token: 0x06000242 RID: 578 RVA: 0x0000C394 File Offset: 0x0000A594
	public int GetGUIDepth()
	{
		return this.joy.guiDepth + this.guiDepth + ((!this.UniPressed()) ? 0 : this.joy.guiPressedOfs);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x0000C3C8 File Offset: 0x0000A5C8
	public Texture2D GetDisplayTex()
	{
		return (!this.enabled || !this.UniPressed()) ? this.releasedImg : this.pressedImg;
	}

	// Token: 0x06000244 RID: 580 RVA: 0x0000C3F4 File Offset: 0x0000A5F4
	public bool GetKey(KeyCode key)
	{
		bool flag = false;
		return this.GetKeyEx(key, out flag);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x0000C40C File Offset: 0x0000A60C
	public bool GetKeyDown(KeyCode key)
	{
		bool flag = false;
		return this.GetKeyDownEx(key, out flag);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x0000C424 File Offset: 0x0000A624
	public bool GetKeyUp(KeyCode key)
	{
		bool flag = false;
		return this.GetKeyUpEx(key, out flag);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x0000C43C File Offset: 0x0000A63C
	public bool GetKeyEx(KeyCode key, out bool keySupported)
	{
		keySupported = false;
		if (!this.enableGetKey || key == KeyCode.None)
		{
			return false;
		}
		if (key == this.getKeyCode || key == this.getKeyCodeAlt)
		{
			keySupported = true;
			if (this.UniPressed())
			{
				return true;
			}
		}
		if (key == this.getKeyCodeMulti || key == this.getKeyCodeMultiAlt)
		{
			keySupported = true;
			if (this.MultiPressed())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000248 RID: 584 RVA: 0x0000C4B0 File Offset: 0x0000A6B0
	public bool GetKeyDownEx(KeyCode key, out bool keySupported)
	{
		keySupported = false;
		if (!this.enableGetKey || key == KeyCode.None)
		{
			return false;
		}
		if (key == this.getKeyCode || key == this.getKeyCodeAlt)
		{
			keySupported = true;
			if (this.JustUniPressed())
			{
				return true;
			}
		}
		if (key == this.getKeyCodeMulti || key == this.getKeyCodeMultiAlt)
		{
			keySupported = true;
			if (this.JustMultiPressed())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000249 RID: 585 RVA: 0x0000C524 File Offset: 0x0000A724
	public bool GetKeyUpEx(KeyCode key, out bool keySupported)
	{
		keySupported = false;
		if (!this.enableGetKey || key == KeyCode.None)
		{
			return false;
		}
		if (key == this.getKeyCode || key == this.getKeyCodeAlt)
		{
			keySupported = true;
			if (this.JustUniReleased())
			{
				return true;
			}
		}
		if (key == this.getKeyCodeMulti || key == this.getKeyCodeMultiAlt)
		{
			keySupported = true;
			if (this.JustMultiReleased())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600024A RID: 586 RVA: 0x0000C598 File Offset: 0x0000A798
	public bool GetButton(string buttonName)
	{
		bool flag = false;
		return this.GetButtonEx(buttonName, out flag);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x0000C5B0 File Offset: 0x0000A7B0
	public bool GetButtonDown(string buttonName)
	{
		bool flag = false;
		return this.GetButtonDownEx(buttonName, out flag);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0000C5C8 File Offset: 0x0000A7C8
	public bool GetButtonUp(string buttonName)
	{
		bool flag = false;
		return this.GetButtonUpEx(buttonName, out flag);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x0000C5E0 File Offset: 0x0000A7E0
	public bool GetButtonEx(string buttonName, out bool buttonSupported)
	{
		buttonSupported = false;
		if (!this.enableGetButton)
		{
			return false;
		}
		if (buttonName == this.getButtonName)
		{
			buttonSupported = true;
			if (this.UniPressed())
			{
				return true;
			}
		}
		if (buttonName == this.getButtonMultiName)
		{
			buttonSupported = true;
			if (this.MultiPressed())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600024E RID: 590 RVA: 0x0000C640 File Offset: 0x0000A840
	public bool GetButtonDownEx(string buttonName, out bool buttonSupported)
	{
		buttonSupported = false;
		if (!this.enableGetButton)
		{
			return false;
		}
		if (buttonName == this.getButtonName)
		{
			buttonSupported = true;
			if (this.JustUniPressed())
			{
				return true;
			}
		}
		if (buttonName == this.getButtonMultiName)
		{
			buttonSupported = true;
			if (this.JustMultiPressed())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600024F RID: 591 RVA: 0x0000C6A0 File Offset: 0x0000A8A0
	public bool GetButtonUpEx(string buttonName, out bool buttonSupported)
	{
		buttonSupported = false;
		if (!this.enableGetButton)
		{
			return false;
		}
		if (buttonName == this.getButtonName)
		{
			buttonSupported = true;
			if (this.JustUniReleased())
			{
				return true;
			}
		}
		if (buttonName == this.getButtonMultiName)
		{
			buttonSupported = true;
			if (this.JustMultiReleased())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000250 RID: 592 RVA: 0x0000C700 File Offset: 0x0000A900
	public float GetAxis(string axisName)
	{
		bool flag = false;
		return this.GetAxisEx(axisName, out flag);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x0000C718 File Offset: 0x0000A918
	public float GetAxisEx(string axisName, out bool supported)
	{
		if (this.enableGetAxis)
		{
			if (this.axisHorzName == axisName)
			{
				supported = true;
				return this.GetUniDragDelta(true).x * this.axisValScale * ((!this.axisHorzFlip) ? 1f : -1f);
			}
			if (this.axisVertName == axisName)
			{
				supported = true;
				return this.GetUniDragDelta(true).y * -this.axisValScale * ((!this.axisVertFlip) ? 1f : -1f);
			}
		}
		supported = false;
		return 0f;
	}

	// Token: 0x06000252 RID: 594 RVA: 0x0000C7C8 File Offset: 0x0000A9C8
	public static int GetBoxPortion(int horzSections, int vertSections, Vector2 normalizedPos)
	{
		int num = 0;
		int num2 = 0;
		if (horzSections == 2)
		{
			num = ((normalizedPos.x >= 0.5f) ? 4 : 1);
		}
		else if (horzSections >= 3)
		{
			num = ((normalizedPos.x >= 0.333f) ? ((normalizedPos.x <= 0.666f) ? 2 : 4) : 1);
		}
		if (vertSections == 2)
		{
			num2 = ((normalizedPos.y >= 0.5f) ? 32 : 8);
		}
		else if (vertSections >= 3)
		{
			num2 = ((normalizedPos.y >= 0.333f) ? ((normalizedPos.y <= 0.666f) ? 16 : 32) : 8);
		}
		return num | num2;
	}

	// Token: 0x06000253 RID: 595 RVA: 0x0000C898 File Offset: 0x0000AA98
	public override void Init(TouchController joy)
	{
		base.Init(joy);
		this.joy = joy;
		this.fingerA = new TouchZone.Finger(this);
		this.fingerB = new TouchZone.Finger(this);
		this.AnimateParams((!this.overrideScale) ? this.joy.releasedZoneScale : this.releasedScale, (!this.overrideColors) ? this.joy.defaultReleasedZoneColor : this.releasedColor, 0f);
		this.OnReset();
		if (this.initiallyDisabled)
		{
			this.Disable(true);
		}
		if (this.initiallyHidden)
		{
			this.Hide(true);
		}
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000C944 File Offset: 0x0000AB44
	public int GetFingerNum()
	{
		return ((!this.fingerA.curState) ? 0 : 1) + ((!this.fingerB.curState) ? 0 : 1);
	}

	// Token: 0x06000255 RID: 597 RVA: 0x0000C978 File Offset: 0x0000AB78
	private void AnimateParams(float scale, Color color, float duration)
	{
		if (duration <= 0f)
		{
			this.animTimer.Reset(0f);
			this.animTimer.Disable();
			this.animColor.Reset(color);
			this.animScale.Reset(scale);
		}
		else
		{
			this.animTimer.Start(duration);
			this.animScale.MoveTo(scale);
			this.animColor.MoveTo(color);
		}
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0000C9EC File Offset: 0x0000ABEC
	public override void OnReset()
	{
		this.fingerA.Reset();
		this.fingerB.Reset();
		this.multiCur = (this.multiPrev = (this.justMultiTapped = (this.justMultiDelayTapped = (this.justMultiDoubleTapped = (this.nextTapCanBeMultiDoubleTap = false)))));
		this.twistMoved = (this.twistJustMoved = (this.pinchMoved = (this.pinchJustMoved = (this.uniMoved = (this.uniJustMoved = (this.uniCur = (this.uniPrev = false)))))));
		this.multiStartTime = (this.lastMultiTapTime = (this.uniStartTime = -100f));
		this.multiPosCur = (this.multiPosPrev = (this.multiPosStart = (this.lastMultiTapPos = Vector2.zero)));
		this.multiDragVel = Vector2.zero;
		this.uniDragVel = Vector2.zero;
		this.twistVel = 0f;
		this.pinchDistVel = 0f;
		this.twistStartAbs = (this.twistCurAbs = (this.twistCur = (this.twistCurRaw = (this.twistPrevAbs = (this.twistPrev = 0f)))));
		this.twistVel = 0f;
		this.pinchDistStart = (this.pinchCurDist = (this.pinchPrevDist = (this.pinchDistVel = 0f)));
		this.uniPosCur = (this.uniPosStart = (this.uniTotalDragCur = (this.uniTotalDragPrev = Vector2.zero)));
		this.touchCanceled = false;
		this.AnimateParams((!this.overrideScale) ? this.joy.releasedZoneScale : this.releasedScale, (!this.overrideColors) ? this.joy.defaultReleasedZoneColor : this.releasedColor, 0f);
		if (!this.enabled)
		{
			this.Disable(true);
		}
		if (!this.visible)
		{
			this.Hide(true);
		}
	}

	// Token: 0x06000257 RID: 599 RVA: 0x0000CC00 File Offset: 0x0000AE00
	public override void OnPrePoll()
	{
		this.fingerA.OnPrePoll();
		this.fingerB.OnPrePoll();
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0000CC18 File Offset: 0x0000AE18
	public override void OnPostPoll()
	{
		if (this.fingerA.touchId >= 0 && !this.fingerA.touchVerified)
		{
			this.OnTouchEnd(this.fingerA.touchId, false);
		}
		if (this.fingerB.touchId >= 0 && !this.fingerB.touchVerified)
		{
			this.OnTouchEnd(this.fingerB.touchId, false);
		}
	}

	// Token: 0x06000259 RID: 601 RVA: 0x0000CC90 File Offset: 0x0000AE90
	public override void ReleaseTouches()
	{
		if (this.fingerA.touchId >= 0)
		{
			this.OnTouchEnd(this.fingerA.touchId, true);
		}
		if (this.fingerB.touchId >= 0)
		{
			this.OnTouchEnd(this.fingerB.touchId, true);
		}
	}

	// Token: 0x0600025A RID: 602 RVA: 0x0000CCE8 File Offset: 0x0000AEE8
	private void OnMultiStart(Vector2 startPos, Vector2 curPos)
	{
		this.multiCur = true;
		this.multiStartTime = this.joy.curTime;
		this.multiPosStart = startPos;
		this.multiPosCur = curPos;
		this.multiPosPrev = curPos;
		this.multiMoved = false;
		this.multiLastMoveTime = 0f;
		this.multiDragVel = Vector2.zero;
		this.multiExtremeCurVec = Vector2.zero;
		this.multiExtremeCurDist = 0f;
		this.pinchCurDist = (this.pinchPrevDist = (this.pinchDistStart = this.GetFingerDist()));
		this.pinchMoved = false;
		this.pinchJustMoved = false;
		this.pinchLastMoveTime = 0f;
		this.pinchDistVel = 0f;
		this.pinchExtremeCurDist = 0f;
		this.twistCurAbs = (this.twistPrevAbs = (this.twistStartAbs = this.GetFingerAbsAngle(0f)));
		this.twistCur = (this.twistPrev = 0f);
		this.twistMoved = false;
		this.twistJustMoved = false;
		this.twistLastMoveTime = 0f;
		this.twistVel = 0f;
		this.twistExtremeCur = 0f;
	}

	// Token: 0x0600025B RID: 603 RVA: 0x0000CE0C File Offset: 0x0000B00C
	private void OnMultiEnd(Vector2 endPos)
	{
		this.multiPosCur = endPos;
		this.UpdateMultiTouchState(true);
		this.multiCur = false;
		this.endedMultiStartTime = this.multiStartTime;
		this.endedMultiEndTime = this.joy.curTime;
		this.endedMultiPosEnd = endPos;
		this.endedMultiPosStart = this.multiPosStart;
		this.endedMultiDragVel = this.multiDragVel;
		this.endedTwistAngle = this.twistCur;
		this.endedTwistVel = this.twistVel;
		this.endedPinchDistStart = this.pinchDistStart;
		this.endedPinchDistEnd = this.pinchCurDist;
		this.endedPinchDistVel = this.pinchDistVel;
		this.endedMultiMoved = this.multiMoved;
		this.endedTwistMoved = this.twistMoved;
		this.endedPinchMoved = this.pinchMoved;
	}

	// Token: 0x0600025C RID: 604 RVA: 0x0000CECC File Offset: 0x0000B0CC
	private void OnUniStart(Vector2 startPos, Vector2 curPos)
	{
		this.uniCur = true;
		this.uniStartTime = this.joy.curTime;
		this.uniPosStart = startPos;
		this.uniPosCur = curPos;
		this.uniMoved = false;
		this.uniJustMoved = false;
		this.uniExtremeDragCurVec = Vector2.zero;
		this.uniExtremeDragCurDist = 0f;
		this.uniDragVel = Vector2.zero;
		this.uniTotalDragPrev = Vector2.zero;
		this.uniTotalDragCur = Vector2.zero;
	}

	// Token: 0x0600025D RID: 605 RVA: 0x0000CF44 File Offset: 0x0000B144
	private void OnUniEnd(Vector2 endPos, Vector2 endDeltaAccum)
	{
		this.uniTotalDragCur += endDeltaAccum;
		this.uniPosCur = endPos;
		this.UpdateUniTouchState(true);
		this.uniCur = false;
		this.endedUniPosEnd = endPos;
		this.endedUniStartTime = this.uniStartTime;
		this.endedUniEndTime = this.joy.curTime;
		this.endedUniDragVel = this.uniDragVel;
		this.endedUniPosStart = this.uniPosStart;
		this.endedUniTotalDrag = this.uniTotalDragCur;
		this.endedUniMoved = this.uniMoved;
	}

	// Token: 0x0600025E RID: 606 RVA: 0x0000CFCC File Offset: 0x0000B1CC
	private void OnPinchStart()
	{
		if (!this.pinchMoved)
		{
			this.pinchMoved = true;
			this.pinchJustMoved = true;
			if (this.startDragWhenPinching)
			{
				this.OnMultiDragStart();
			}
			if (this.startTwistWhenPinching)
			{
				this.OnTwistStart();
			}
		}
	}

	// Token: 0x0600025F RID: 607 RVA: 0x0000D00C File Offset: 0x0000B20C
	private void OnTwistStart()
	{
		if (!this.twistMoved)
		{
			this.twistMoved = true;
			this.twistJustMoved = true;
			this.twistStartRaw = this.twistCurRaw;
			this.twistCur = 0f;
			if (this.startDragWhenTwisting)
			{
				this.OnMultiDragStart();
			}
			if (this.startPinchWhenTwisting)
			{
				this.OnPinchStart();
			}
		}
	}

	// Token: 0x06000260 RID: 608 RVA: 0x0000D06C File Offset: 0x0000B26C
	private void OnMultiDragStart()
	{
		if (!this.multiMoved)
		{
			this.multiMoved = true;
			this.multiJustMoved = true;
			if (this.startTwistWhenDragging)
			{
				this.OnTwistStart();
			}
			if (this.startPinchWhenDragging)
			{
				this.OnPinchStart();
			}
		}
	}

	// Token: 0x06000261 RID: 609 RVA: 0x0000D0AC File Offset: 0x0000B2AC
	private void UpdateUniTouchState(bool lastUpdateMode = false)
	{
		if (lastUpdateMode)
		{
			return;
		}
		this.uniExtremeDragCurVec.x = Mathf.Max(Mathf.Abs(this.uniTotalDragCur.x), this.uniExtremeDragCurVec.x);
		this.uniExtremeDragCurVec.y = Mathf.Max(Mathf.Abs(this.uniTotalDragCur.y), this.uniExtremeDragCurVec.y);
		this.uniExtremeDragCurDist = Mathf.Max(this.uniTotalDragCur.magnitude, this.uniExtremeDragCurDist);
		this.uniJustMoved = false;
		if (!this.uniMoved && this.uniExtremeDragCurDist > this.joy.touchTapMaxDistPx)
		{
			this.uniMoved = true;
			this.uniJustMoved = true;
		}
		if (this.uniCur)
		{
			if (TouchZone.PxPosEquals(this.uniTotalDragCur, this.uniTotalDragPrev))
			{
				if (this.joy.curTime - this.uniLastMoveTime > this.joy.velPreserveTime)
				{
					this.uniDragVel = Vector2.zero;
				}
			}
			else
			{
				this.uniLastMoveTime = this.joy.curTime;
				this.uniDragVel = (this.uniTotalDragCur - this.uniTotalDragPrev) * this.joy.invDeltaTime;
			}
		}
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
	private void UpdateMultiTouchState(bool lastUpdateMode = false)
	{
		if (lastUpdateMode)
		{
			return;
		}
		this.multiJustMoved = false;
		this.pinchJustMoved = false;
		this.twistJustMoved = false;
		if (this.multiCur)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			Vector2 vector = this.multiPosCur - this.multiPosStart;
			this.multiExtremeCurVec.x = Mathf.Max(Mathf.Abs(vector.x), this.multiExtremeCurVec.x);
			this.multiExtremeCurVec.y = Mathf.Max(Mathf.Abs(vector.y), this.multiExtremeCurVec.y);
			this.multiExtremeCurDist = Mathf.Max(vector.magnitude, this.multiExtremeCurDist);
			if (!this.multiMoved && this.multiExtremeCurDist > this.joy.touchTapMaxDistPx)
			{
				flag = true;
			}
			this.pinchJustMoved = false;
			this.pinchCurDist = this.GetFingerDist();
			this.pinchExtremeCurDist = Mathf.Max(Mathf.Abs(this.pinchCurDist - this.pinchDistStart), this.pinchExtremeCurDist);
			if (!this.pinchMoved && this.pinchExtremeCurDist > this.joy.pinchMinDistPx)
			{
				flag2 = true;
			}
			this.twistJustMoved = false;
			this.twistCurAbs = this.GetFingerAbsAngle(this.twistPrevAbs);
			this.twistCurRaw = Mathf.DeltaAngle(this.twistCurAbs, this.twistStartAbs);
			bool flag4 = this.pinchCurDist > this.joy.twistSafeFingerDistPx;
			if (!this.twistMoved && flag4 && Mathf.Abs(this.twistCurRaw) * 0.017453292f * 2f * this.pinchCurDist > this.joy.pinchMinDistPx)
			{
				flag3 = true;
			}
			if (this.twistMoved && (flag4 || !this.freezeTwistWhenTooClose))
			{
				this.twistCur = this.twistCurRaw - this.twistStartRaw;
				this.twistExtremeCur = Mathf.Max(Mathf.Abs(this.twistCur), this.twistExtremeCur);
			}
			int num = 0;
			switch (this.gestureDetectionOrder)
			{
			case TouchZone.GestureDetectionOrder.TWIST_PINCH_DRAG:
				num = 136;
				break;
			case TouchZone.GestureDetectionOrder.TWIST_DRAG_PINCH:
				num = 80;
				break;
			case TouchZone.GestureDetectionOrder.PINCH_TWIST_DRAG:
				num = 129;
				break;
			case TouchZone.GestureDetectionOrder.PINCH_DRAG_TWIST:
				num = 17;
				break;
			case TouchZone.GestureDetectionOrder.DRAG_TWIST_PINCH:
				num = 66;
				break;
			case TouchZone.GestureDetectionOrder.DRAG_PINCH_TWIST:
				num = 10;
				break;
			}
			for (int i = 0; i < 3; i++)
			{
				switch (num >> i * 3 & 7)
				{
				case 0:
					if (this.twistMoved || flag3)
					{
						if (this.noDragAfterTwist)
						{
							flag = false;
						}
						if (this.noPinchAfterTwist)
						{
							flag2 = false;
						}
					}
					break;
				case 1:
					if (this.pinchMoved || flag2)
					{
						if (this.noDragAfterPinch)
						{
							flag = false;
						}
						if (this.noTwistAfterPinch)
						{
							flag3 = false;
						}
					}
					break;
				case 2:
					if (this.multiMoved || flag)
					{
						if (this.noTwistAfterDrag)
						{
							flag3 = false;
						}
						if (this.noPinchAfterDrag)
						{
							flag2 = false;
						}
					}
					break;
				}
			}
			if (flag)
			{
				this.OnMultiDragStart();
			}
			if (flag2)
			{
				this.OnPinchStart();
			}
			if (flag3)
			{
				this.OnTwistStart();
			}
		}
		if (this.multiCur)
		{
			if (TouchZone.PxPosEquals(this.multiPosCur, this.multiPosPrev))
			{
				if (this.joy.curTime - this.multiLastMoveTime > this.joy.velPreserveTime)
				{
					this.multiDragVel = Vector2.zero;
				}
			}
			else
			{
				this.multiLastMoveTime = this.joy.curTime;
				this.multiDragVel = (this.multiPosCur - this.multiPosPrev) * this.joy.invDeltaTime;
			}
			if (TouchZone.PxDistEquals(this.pinchCurDist, this.pinchPrevDist))
			{
				if (this.joy.curTime - this.pinchLastMoveTime > this.joy.velPreserveTime)
				{
					this.pinchDistVel = 0f;
				}
			}
			else
			{
				this.pinchLastMoveTime = this.joy.curTime;
				this.pinchDistVel = (this.pinchCurDist - this.pinchPrevDist) * this.joy.invDeltaTime;
			}
			if (TouchZone.TwistAngleEquals(this.twistCur, this.twistPrev))
			{
				if (this.joy.curTime - this.twistLastMoveTime > this.joy.velPreserveTime)
				{
					this.twistVel = 0f;
				}
			}
			else
			{
				this.twistLastMoveTime = this.joy.curTime;
				this.twistVel = (this.twistCur - this.twistPrev) * this.joy.invDeltaTime;
			}
		}
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0000D6D0 File Offset: 0x0000B8D0
	public override void OnUpdate(bool firstUpdate)
	{
		this.fingerA.PreUpdate(firstUpdate);
		this.fingerB.PreUpdate(firstUpdate);
		this.uniPrev = this.uniCur;
		this.uniTotalDragPrev = this.uniTotalDragCur;
		this.uniMidFramePressed = false;
		this.uniMidFrameReleased = false;
		if (this.uniCur && this.pollUniReleasedInitial)
		{
			this.OnUniEnd(this.pollUniPosEnd, this.pollUniDeltaAccumAtEnd);
		}
		if (this.pollUniTouched)
		{
			this.OnUniStart(this.pollUniPosStart, this.pollUniPosCur);
		}
		if ((this.fingerA.touchId >= 0 || this.fingerB.touchId >= 0) != this.uniCur)
		{
			if (this.uniCur)
			{
				this.OnUniEnd(this.pollUniPosEnd, this.pollUniDeltaAccumAtEnd);
			}
			else
			{
				this.OnUniStart(this.pollUniPosStart, this.pollUniPosCur);
			}
		}
		this.uniMidFramePressed = (!this.pollUniInitialState && this.pollUniTouched && !this.uniCur);
		this.uniMidFrameReleased = (this.pollUniInitialState && this.pollUniReleasedInitial && this.uniCur);
		if (this.uniCur)
		{
			this.uniPosCur = this.pollUniPosCur;
		}
		this.uniTotalDragCur += this.pollUniDeltaAccum;
		this.UpdateUniTouchState(false);
		this.pollUniReleasedInitial = false;
		this.pollUniReleased = false;
		this.pollUniTouched = false;
		this.pollUniInitialState = this.uniCur;
		this.pollUniPosCur = (this.pollUniPosPrev = (this.pollUniPosStart = (this.pollUniPosEnd = this.uniPosCur)));
		this.pollUniWaitForDblStart = false;
		this.pollUniWaitForDblEnd = false;
		this.pollUniDeltaAccum = (this.pollUniDblEndPos = (this.pollUniDeltaAccumAtEnd = Vector2.zero));
		this.multiPrev = this.multiCur;
		this.multiPosPrev = this.multiPosCur;
		this.pinchPrevDist = this.pinchCurDist;
		this.twistPrevAbs = this.twistCurAbs;
		this.twistPrev = this.twistCur;
		this.multiMidFramePressed = false;
		this.multiMidFrameReleased = false;
		if (this.multiCur && this.pollMultiReleasedInitial)
		{
			this.OnMultiEnd(this.pollMultiPosEnd);
		}
		if (this.pollMultiTouched)
		{
			this.OnMultiStart(this.pollMultiPosStart, this.pollMultiPosCur);
		}
		if ((this.fingerA.touchId >= 0 && this.fingerB.touchId >= 0) != this.multiCur)
		{
			if (this.multiCur)
			{
				this.OnMultiEnd(this.pollMultiPosEnd);
			}
			else
			{
				this.OnMultiStart(this.pollMultiPosStart, this.pollMultiPosCur);
			}
		}
		this.multiMidFramePressed = (!this.pollMultiInitialState && this.pollMultiTouched && !this.multiCur);
		this.multiMidFrameReleased = (this.pollMultiInitialState && this.pollMultiReleasedInitial && this.multiCur);
		if (this.multiCur)
		{
			this.multiPosCur = this.pollMultiPosCur;
		}
		this.UpdateMultiTouchState(false);
		this.pollMultiReleasedInitial = false;
		this.pollMultiReleased = false;
		this.pollMultiTouched = false;
		this.pollMultiInitialState = this.multiCur;
		this.pollMultiPosCur = (this.pollMultiPosStart = (this.pollMultiPosEnd = this.multiPosCur));
		this.justMultiDoubleTapped = false;
		this.justMultiTapped = false;
		this.justMultiDelayTapped = false;
		if (this.JustMultiReleased(true, true))
		{
			if (!this.endedMultiMoved && this.endedMultiEndTime - this.endedMultiStartTime <= this.joy.touchTapMaxTime)
			{
				bool flag = this.nextTapCanBeMultiDoubleTap && this.endedMultiStartTime - this.lastMultiTapTime <= this.joy.doubleTapMaxGapTime;
				this.waitForMultiDelyedTap = !flag;
				this.justMultiDoubleTapped = flag;
				this.justMultiTapped = true;
				this.lastMultiTapPos = this.endedMultiPosStart;
				this.lastMultiTapTime = this.joy.curTime;
				this.nextTapCanBeMultiDoubleTap = !flag;
				this.fingerA.CancelTap();
				this.fingerB.CancelTap();
			}
			else
			{
				this.waitForMultiDelyedTap = false;
				this.nextTapCanBeMultiDoubleTap = false;
			}
		}
		else if (this.JustMultiPressed(true, true))
		{
			this.waitForMultiDelyedTap = false;
		}
		else if (this.waitForMultiDelyedTap && this.joy.curTime - this.lastMultiTapTime > this.joy.doubleTapMaxGapTime)
		{
			this.justMultiDelayTapped = true;
			this.waitForMultiDelyedTap = false;
			this.nextTapCanBeMultiDoubleTap = true;
		}
		if (this.emulateMouse)
		{
			this.joy.SetInternalMousePos((!this.mousePosFromFirstFinger) ? this.GetUniPos(TouchCoordSys.SCREEN_PX) : this.GetPos(0, TouchCoordSys.SCREEN_PX), true);
		}
		if (this.uniCur != this.uniPrev && this.enabled)
		{
			if (this.uniCur)
			{
				this.AnimateParams((!this.overrideScale) ? this.joy.pressedZoneScale : this.pressedScale, (!this.overrideColors) ? this.joy.defaultPressedZoneColor : this.pressedColor, (!this.overrideAnimDuration) ? this.joy.pressAnimDuration : this.pressAnimDuration);
			}
			else
			{
				this.AnimateParams((!this.overrideScale) ? this.joy.releasedZoneScale : this.releasedScale, (!this.overrideColors) ? this.joy.defaultReleasedZoneColor : this.releasedColor, (!this.touchCanceled) ? ((!this.overrideAnimDuration) ? this.joy.releaseAnimDuration : this.releaseAnimDuration) : this.joy.cancelAnimDuration);
			}
		}
		if (this.animTimer.Enabled)
		{
			this.animTimer.Update(this.joy.deltaTime);
			float lerpt = TouchController.SlowDownEase(this.animTimer.Nt);
			this.animColor.Update(lerpt);
			this.animScale.Update(lerpt);
			if (this.animTimer.Completed)
			{
				this.animTimer.Disable();
			}
		}
	}

	// Token: 0x06000264 RID: 612 RVA: 0x0000DD44 File Offset: 0x0000BF44
	public override void OnPostUpdate(bool firstUpdate)
	{
		this.fingerA.PostUpdate(firstUpdate);
		this.fingerB.PostUpdate(firstUpdate);
	}

	// Token: 0x06000265 RID: 613 RVA: 0x0000DD60 File Offset: 0x0000BF60
	public override void OnLayoutAddContent()
	{
		if (this.shape == TouchController.ControlShape.SCREEN_REGION)
		{
			return;
		}
		TouchController.LayoutBox layoutBox = this.joy.layoutBoxes[this.layoutBoxId];
		TouchController.ControlShape controlShape = this.shape;
		if (controlShape != TouchController.ControlShape.CIRCLE)
		{
			if (controlShape == TouchController.ControlShape.RECT)
			{
				layoutBox.AddContent(this.posCm, this.sizeCm);
			}
		}
		else
		{
			layoutBox.AddContent(this.posCm, this.sizeCm.x);
		}
	}

	// Token: 0x06000266 RID: 614 RVA: 0x0000DDDC File Offset: 0x0000BFDC
	public override void OnLayout()
	{
		switch (this.shape)
		{
		case TouchController.ControlShape.CIRCLE:
		case TouchController.ControlShape.RECT:
		{
			TouchController.LayoutBox layoutBox = this.joy.layoutBoxes[this.layoutBoxId];
			this.layoutPosPx = layoutBox.GetScreenPos(this.posCm);
			this.layoutSizePx = layoutBox.GetScreenSize(this.sizeCm);
			this.layoutRectPx = new Rect(this.layoutPosPx.x - 0.5f * this.layoutSizePx.x, this.layoutPosPx.y - 0.5f * this.layoutSizePx.y, this.layoutSizePx.x, this.layoutSizePx.y);
			break;
		}
		case TouchController.ControlShape.SCREEN_REGION:
			this.layoutRectPx = this.joy.NormalizedRectToPx(this.regionRect, true);
			this.layoutPosPx = this.layoutRectPx.center;
			this.layoutSizePx.x = this.layoutRectPx.width;
			this.layoutSizePx.y = this.layoutRectPx.height;
			this.screenRectPx = this.layoutRectPx;
			break;
		}
		this.posPx = this.layoutPosPx;
		this.sizePx = this.layoutSizePx;
		this.screenRectPx = this.layoutRectPx;
		this.OnReset();
	}

	// Token: 0x06000267 RID: 615 RVA: 0x0000DF30 File Offset: 0x0000C130
	public override void DrawGUI()
	{
		if (this.disableGui)
		{
			return;
		}
		bool flag = this.UniPressed(true, false);
		Texture2D texture2D = (!flag) ? this.releasedImg : this.pressedImg;
		if (texture2D != null)
		{
			GUI.depth = this.joy.guiDepth + this.guiDepth + ((!flag) ? 0 : this.joy.guiPressedOfs);
			Rect displayRect = this.GetDisplayRect(true);
			GUI.color = TouchController.ScaleAlpha(this.animColor.cur, this.joy.GetAlpha());
			GUI.DrawTexture(displayRect, texture2D);
		}
	}

	// Token: 0x06000268 RID: 616 RVA: 0x0000DFD4 File Offset: 0x0000C1D4
	public override void TakeoverTouches(TouchableControl controlToUntouch)
	{
		if (controlToUntouch != null)
		{
			if (this.fingerA.touchId >= 0)
			{
				controlToUntouch.OnTouchEnd(this.fingerA.touchId, true);
			}
			if (this.fingerB.touchId >= 0)
			{
				controlToUntouch.OnTouchEnd(this.fingerB.touchId, true);
			}
		}
	}

	// Token: 0x06000269 RID: 617 RVA: 0x0000E030 File Offset: 0x0000C230
	public bool MultiTouchPossible()
	{
		return this.enableSecondFinger && this.fingerA.touchId >= 0 && this.fingerB.touchId < 0 && (!this.strictTwoFingerStart || this.joy.curTime - this.fingerA.startTime < this.joy.strictMultiFingerMaxTime);
	}

	// Token: 0x0600026A RID: 618 RVA: 0x0000E0A0 File Offset: 0x0000C2A0
	public override TouchController.HitTestResult HitTest(Vector2 touchPos, int touchId)
	{
		if (!this.enabled || !this.visible || (this.fingerA.touchId >= 0 && (!this.enableSecondFinger || this.fingerB.touchId >= 0 || (this.strictTwoFingerStart && !this.fingerA.pollTouched && this.joy.curTime - this.fingerA.startTime > this.joy.strictMultiFingerMaxTime))) || touchId == this.fingerA.touchId || touchId == this.fingerB.touchId)
		{
			return new TouchController.HitTestResult(false);
		}
		TouchController.HitTestResult result;
		switch (this.shape)
		{
		case TouchController.ControlShape.CIRCLE:
			result = this.joy.HitTestCircle(this.posPx, 0.5f * this.sizePx.x, touchPos, true);
			break;
		case TouchController.ControlShape.RECT:
			result = this.joy.HitTestBox(this.posPx, this.sizePx, touchPos, true);
			break;
		case TouchController.ControlShape.SCREEN_REGION:
			result = this.joy.HitTestRect(this.screenRectPx, touchPos, true);
			break;
		default:
			result = new TouchController.HitTestResult(false);
			break;
		}
		result.prio = this.prio;
		result.distScale = this.hitDistScale;
		return result;
	}

	// Token: 0x0600026B RID: 619 RVA: 0x0000E204 File Offset: 0x0000C404
	public override TouchController.EventResult OnTouchStart(int touchId, Vector2 pos)
	{
		TouchZone.Finger finger = (this.fingerA.touchId >= 0) ? ((this.fingerB.touchId >= 0) ? null : this.fingerB) : this.fingerA;
		if (finger == null)
		{
			return TouchController.EventResult.NOT_HANDLED;
		}
		this.touchCanceled = false;
		TouchZone.Finger finger2 = (finger != this.fingerA) ? this.fingerA : this.fingerB;
		finger.touchId = touchId;
		finger.touchVerified = true;
		finger.touchPos = pos;
		finger.pollTouched = true;
		finger.pollPosStart = pos;
		finger.pollPosCur = pos;
		if (finger2.touchId < 0)
		{
			this.pollUniTouched = true;
			this.pollUniPosStart = pos;
			this.pollUniPosCur = pos;
			this.pollUniWaitForDblStart = true;
			this.pollUniWaitForDblEnd = false;
			this.pollUniDeltaAccum = Vector2.zero;
		}
		else
		{
			finger2.CancelTap();
			this.pollMultiTouched = true;
			this.pollMultiPosStart = (this.pollMultiPosCur = (this.fingerA.pollPosCur + this.fingerB.pollPosCur) / 2f);
			this.pollUniPosCur = this.pollMultiPosCur;
			if (this.pollUniWaitForDblStart)
			{
				this.pollUniPosStart = this.pollUniPosCur;
				this.pollUniWaitForDblStart = false;
				this.pollUniWaitForDblEnd = true;
			}
		}
		this.pollUniPosPrev = this.pollUniPosCur;
		return (!this.nonExclusiveTouches) ? TouchController.EventResult.HANDLED : TouchController.EventResult.SHARED;
	}

	// Token: 0x0600026C RID: 620 RVA: 0x0000E374 File Offset: 0x0000C574
	public override TouchController.EventResult OnTouchEnd(int touchId, bool canceled = false)
	{
		TouchZone.Finger finger = (this.fingerA.touchId != touchId) ? ((this.fingerB.touchId != touchId) ? null : this.fingerB) : this.fingerA;
		if (finger == null)
		{
			return TouchController.EventResult.NOT_HANDLED;
		}
		TouchZone.Finger finger2 = (finger != this.fingerA) ? this.fingerA : this.fingerB;
		finger.touchId = -1;
		finger.touchVerified = true;
		if (!finger.pollReleased)
		{
			finger.pollReleased = true;
			finger.pollPosEnd = finger.pollPosCur;
			if (finger.pollInitialState)
			{
				finger.pollReleasedInitial = true;
			}
		}
		finger.pollTouched = false;
		if (finger2.touchId >= 0)
		{
			this.pollUniPosCur = finger2.pollPosCur;
			this.pollUniWaitForDblEnd = true;
			this.pollUniDblEndPos = (this.fingerA.pollPosCur + this.fingerB.pollPosCur) / 2f;
		}
		else
		{
			if (!this.pollUniReleased)
			{
				this.pollUniReleased = true;
				if (this.pollUniWaitForDblEnd)
				{
					this.pollUniPosEnd = this.pollUniDblEndPos;
					this.pollUniWaitForDblEnd = false;
				}
				else
				{
					this.pollUniPosEnd = this.pollUniPosCur;
				}
				this.pollUniDeltaAccumAtEnd = this.pollUniDeltaAccum;
				this.pollUniDeltaAccum = Vector2.zero;
				if (this.pollUniInitialState)
				{
					this.pollUniReleasedInitial = true;
				}
			}
			this.pollUniTouched = false;
		}
		this.pollUniPosPrev = this.pollUniPosCur;
		if (finger2.touchId >= 0)
		{
			if (!this.pollMultiReleased)
			{
				this.pollMultiReleased = true;
				this.pollMultiPosEnd = this.pollMultiPosCur;
				if (this.pollMultiInitialState)
				{
					this.pollMultiReleasedInitial = true;
				}
			}
			this.pollMultiTouched = false;
		}
		return (!this.nonExclusiveTouches) ? TouchController.EventResult.HANDLED : TouchController.EventResult.SHARED;
	}

	// Token: 0x0600026D RID: 621 RVA: 0x0000E548 File Offset: 0x0000C748
	public override TouchController.EventResult OnTouchMove(int touchId, Vector2 pos)
	{
		TouchZone.Finger finger = (this.fingerA.touchId != touchId) ? ((this.fingerB.touchId != touchId) ? null : this.fingerB) : this.fingerA;
		if (finger == null)
		{
			return TouchController.EventResult.NOT_HANDLED;
		}
		TouchZone.Finger finger2 = (finger != this.fingerA) ? this.fingerA : this.fingerB;
		finger.touchVerified = true;
		finger.pollPosCur = pos;
		if (finger2.touchId >= 0)
		{
			this.pollMultiPosCur = (this.fingerA.pollPosCur + this.fingerB.pollPosCur) / 2f;
			this.pollUniPosCur = this.pollMultiPosCur;
		}
		else
		{
			this.pollUniPosCur = pos;
		}
		if (this.pollUniPosCur != this.pollUniPosPrev)
		{
			this.pollUniWaitForDblEnd = false;
			this.pollUniWaitForDblStart = false;
			this.pollUniDeltaAccum += this.pollUniPosCur - this.pollUniPosPrev;
			this.pollUniPosPrev = this.pollUniPosCur;
		}
		return (!this.nonExclusiveTouches) ? TouchController.EventResult.HANDLED : TouchController.EventResult.SHARED;
	}

	// Token: 0x0600026E RID: 622 RVA: 0x0000E678 File Offset: 0x0000C878
	private Vector2 GetCenterPos()
	{
		return (this.fingerA.posCur + this.fingerB.posCur) * 0.5f;
	}

	// Token: 0x0600026F RID: 623 RVA: 0x0000E6A0 File Offset: 0x0000C8A0
	private float GetFingerDist()
	{
		return Mathf.Max(2f, Vector2.Distance(this.fingerA.posCur, this.fingerB.posCur));
	}

	// Token: 0x06000270 RID: 624 RVA: 0x0000E6C8 File Offset: 0x0000C8C8
	private float GetFingerAbsAngle(float lastAngle = 0f)
	{
		Vector2 vector = this.fingerB.posCur - this.fingerA.posCur;
		if (vector.sqrMagnitude < 1E-05f)
		{
			return lastAngle;
		}
		vector.Normalize();
		return Mathf.Atan2(vector.y, vector.x) * 57.29578f;
	}

	// Token: 0x06000271 RID: 625 RVA: 0x0000E724 File Offset: 0x0000C924
	private Vector2 TransformPos(Vector2 screenPosPx, TouchCoordSys posType, bool deltaMode)
	{
		Vector2 vector = screenPosPx;
		if (!deltaMode && (posType == TouchCoordSys.LOCAL_CM || posType == TouchCoordSys.LOCAL_INCH || posType == TouchCoordSys.LOCAL_NORMALIZED || posType == TouchCoordSys.LOCAL_PX))
		{
			vector.x -= this.screenRectPx.xMin;
			vector.y -= this.screenRectPx.yMin;
		}
		switch (posType)
		{
		case TouchCoordSys.SCREEN_PX:
		case TouchCoordSys.LOCAL_PX:
			return vector;
		case TouchCoordSys.SCREEN_NORMALIZED:
			vector.x /= this.joy.GetScreenWidth();
			vector.y /= this.joy.GetScreenHeight();
			return vector;
		case TouchCoordSys.SCREEN_CM:
		case TouchCoordSys.LOCAL_CM:
			return vector / this.joy.GetDPCM();
		case TouchCoordSys.SCREEN_INCH:
		case TouchCoordSys.LOCAL_INCH:
			return vector / this.joy.GetDPI();
		case TouchCoordSys.LOCAL_NORMALIZED:
			vector.x /= this.screenRectPx.width;
			vector.y /= this.screenRectPx.height;
			return vector;
		default:
			return vector;
		}
	}

	// Token: 0x06000272 RID: 626 RVA: 0x0000E844 File Offset: 0x0000CA44
	private float TransformPos(float screenPosPx, TouchCoordSys posType)
	{
		switch (posType)
		{
		case TouchCoordSys.SCREEN_PX:
		case TouchCoordSys.LOCAL_PX:
			return screenPosPx;
		case TouchCoordSys.SCREEN_NORMALIZED:
			return screenPosPx / Mathf.Max(this.joy.GetScreenWidth(), this.joy.GetScreenHeight());
		case TouchCoordSys.SCREEN_CM:
		case TouchCoordSys.LOCAL_CM:
			return screenPosPx / this.joy.GetDPCM();
		case TouchCoordSys.SCREEN_INCH:
		case TouchCoordSys.LOCAL_INCH:
			return screenPosPx / this.joy.GetDPI();
		case TouchCoordSys.LOCAL_NORMALIZED:
			return screenPosPx / this.screenRectPx.width;
		default:
			return screenPosPx;
		}
	}

	// Token: 0x06000273 RID: 627 RVA: 0x0000E8D0 File Offset: 0x0000CAD0
	private float TransformPosX(float screenPosPx, TouchCoordSys posType)
	{
		switch (posType)
		{
		case TouchCoordSys.SCREEN_PX:
		case TouchCoordSys.LOCAL_PX:
			return screenPosPx;
		case TouchCoordSys.SCREEN_NORMALIZED:
			return screenPosPx / this.joy.GetScreenWidth();
		case TouchCoordSys.SCREEN_CM:
		case TouchCoordSys.LOCAL_CM:
			return screenPosPx / this.joy.GetDPCM();
		case TouchCoordSys.SCREEN_INCH:
		case TouchCoordSys.LOCAL_INCH:
			return screenPosPx / this.joy.GetDPI();
		case TouchCoordSys.LOCAL_NORMALIZED:
			return screenPosPx / this.screenRectPx.width;
		default:
			return screenPosPx;
		}
	}

	// Token: 0x06000274 RID: 628 RVA: 0x0000E94C File Offset: 0x0000CB4C
	private float TransformPosY(float screenPosPx, TouchCoordSys posType)
	{
		switch (posType)
		{
		case TouchCoordSys.SCREEN_PX:
		case TouchCoordSys.LOCAL_PX:
			return screenPosPx;
		case TouchCoordSys.SCREEN_NORMALIZED:
			return screenPosPx / this.joy.GetScreenHeight();
		case TouchCoordSys.SCREEN_CM:
		case TouchCoordSys.LOCAL_CM:
			return screenPosPx / this.joy.GetDPCM();
		case TouchCoordSys.SCREEN_INCH:
		case TouchCoordSys.LOCAL_INCH:
			return screenPosPx / this.joy.GetDPI();
		case TouchCoordSys.LOCAL_NORMALIZED:
			return screenPosPx / this.screenRectPx.height;
		default:
			return screenPosPx;
		}
	}

	// Token: 0x06000275 RID: 629 RVA: 0x0000E9C8 File Offset: 0x0000CBC8
	public static bool PxPosEquals(Vector2 p0, Vector2 p1)
	{
		return (p0 - p1).sqrMagnitude < 0.1f;
	}

	// Token: 0x06000276 RID: 630 RVA: 0x0000E9EC File Offset: 0x0000CBEC
	public static bool PxDistEquals(float d0, float d1)
	{
		return Mathf.Abs(d0 - d1) < 0.1f;
	}

	// Token: 0x06000277 RID: 631 RVA: 0x0000EA00 File Offset: 0x0000CC00
	public static bool TwistAngleEquals(float a0, float a1)
	{
		return Mathf.Abs(Mathf.DeltaAngle(a0, a1)) < 0.5f;
	}

	// Token: 0x0400024C RID: 588
	private const float MIN_PINCH_DIST_PX = 2f;

	// Token: 0x0400024D RID: 589
	private const float PIXEL_POS_EPSILON_SQR = 0.1f;

	// Token: 0x0400024E RID: 590
	private const float PIXEL_DIST_EPSILON = 0.1f;

	// Token: 0x0400024F RID: 591
	private const float TWIST_ANGLE_EPSILON = 0.5f;

	// Token: 0x04000250 RID: 592
	public const int BOX_LEFT = 1;

	// Token: 0x04000251 RID: 593
	public const int BOX_CEN = 2;

	// Token: 0x04000252 RID: 594
	public const int BOX_RIGHT = 4;

	// Token: 0x04000253 RID: 595
	public const int BOX_TOP = 8;

	// Token: 0x04000254 RID: 596
	public const int BOX_MID = 16;

	// Token: 0x04000255 RID: 597
	public const int BOX_BOTTOM = 32;

	// Token: 0x04000256 RID: 598
	public const int BOX_TOP_LEFT = 9;

	// Token: 0x04000257 RID: 599
	public const int BOX_TOP_CEN = 10;

	// Token: 0x04000258 RID: 600
	public const int BOX_TOP_RIGHT = 12;

	// Token: 0x04000259 RID: 601
	public const int BOX_MID_LEFT = 17;

	// Token: 0x0400025A RID: 602
	public const int BOX_MID_CEN = 18;

	// Token: 0x0400025B RID: 603
	public const int BOX_MID_RIGHT = 20;

	// Token: 0x0400025C RID: 604
	public const int BOX_BOTTOM_LEFT = 33;

	// Token: 0x0400025D RID: 605
	public const int BOX_BOTTOM_CEN = 34;

	// Token: 0x0400025E RID: 606
	public const int BOX_BOTTOM_RIGHT = 36;

	// Token: 0x0400025F RID: 607
	public const int BOX_H_MASK = 7;

	// Token: 0x04000260 RID: 608
	public const int BOX_V_MASK = 56;

	// Token: 0x04000261 RID: 609
	public TouchController.ControlShape shape;

	// Token: 0x04000262 RID: 610
	public Vector2 posCm;

	// Token: 0x04000263 RID: 611
	public Vector2 sizeCm;

	// Token: 0x04000264 RID: 612
	public Rect regionRect;

	// Token: 0x04000265 RID: 613
	public Vector2 posPx;

	// Token: 0x04000266 RID: 614
	public Vector2 sizePx;

	// Token: 0x04000267 RID: 615
	public Vector2 layoutPosPx;

	// Token: 0x04000268 RID: 616
	public Vector2 layoutSizePx;

	// Token: 0x04000269 RID: 617
	public Rect screenRectPx;

	// Token: 0x0400026A RID: 618
	public Rect layoutRectPx;

	// Token: 0x0400026B RID: 619
	public bool enableSecondFinger;

	// Token: 0x0400026C RID: 620
	public bool nonExclusiveTouches;

	// Token: 0x0400026D RID: 621
	public bool strictTwoFingerStart;

	// Token: 0x0400026E RID: 622
	public bool freezeTwistWhenTooClose;

	// Token: 0x0400026F RID: 623
	public bool noPinchAfterDrag;

	// Token: 0x04000270 RID: 624
	public bool noPinchAfterTwist;

	// Token: 0x04000271 RID: 625
	public bool noTwistAfterDrag;

	// Token: 0x04000272 RID: 626
	public bool noTwistAfterPinch;

	// Token: 0x04000273 RID: 627
	public bool noDragAfterPinch;

	// Token: 0x04000274 RID: 628
	public bool noDragAfterTwist;

	// Token: 0x04000275 RID: 629
	public bool startPinchWhenTwisting;

	// Token: 0x04000276 RID: 630
	public bool startPinchWhenDragging;

	// Token: 0x04000277 RID: 631
	public bool startDragWhenPinching;

	// Token: 0x04000278 RID: 632
	public bool startDragWhenTwisting;

	// Token: 0x04000279 RID: 633
	public bool startTwistWhenDragging;

	// Token: 0x0400027A RID: 634
	public bool startTwistWhenPinching;

	// Token: 0x0400027B RID: 635
	public TouchZone.GestureDetectionOrder gestureDetectionOrder;

	// Token: 0x0400027C RID: 636
	public KeyCode debugKey;

	// Token: 0x0400027D RID: 637
	public Texture2D releasedImg;

	// Token: 0x0400027E RID: 638
	public Texture2D pressedImg;

	// Token: 0x0400027F RID: 639
	public bool overrideScale;

	// Token: 0x04000280 RID: 640
	public float releasedScale;

	// Token: 0x04000281 RID: 641
	public float pressedScale;

	// Token: 0x04000282 RID: 642
	public float disabledScale;

	// Token: 0x04000283 RID: 643
	public bool overrideColors;

	// Token: 0x04000284 RID: 644
	public Color releasedColor;

	// Token: 0x04000285 RID: 645
	public Color pressedColor;

	// Token: 0x04000286 RID: 646
	public Color disabledColor;

	// Token: 0x04000287 RID: 647
	public bool overrideAnimDuration;

	// Token: 0x04000288 RID: 648
	public float pressAnimDuration;

	// Token: 0x04000289 RID: 649
	public float releaseAnimDuration;

	// Token: 0x0400028A RID: 650
	public float disableAnimDuration;

	// Token: 0x0400028B RID: 651
	public float enableAnimDuration;

	// Token: 0x0400028C RID: 652
	public float showAnimDuration;

	// Token: 0x0400028D RID: 653
	public float hideAnimDuration;

	// Token: 0x0400028E RID: 654
	private AnimTimer animTimer;

	// Token: 0x0400028F RID: 655
	private TouchController.AnimFloat animScale;

	// Token: 0x04000290 RID: 656
	private TouchController.AnimColor animColor;

	// Token: 0x04000291 RID: 657
	private TouchZone.Finger fingerA;

	// Token: 0x04000292 RID: 658
	private TouchZone.Finger fingerB;

	// Token: 0x04000293 RID: 659
	private bool multiCur;

	// Token: 0x04000294 RID: 660
	private bool multiPrev;

	// Token: 0x04000295 RID: 661
	private bool multiMoved;

	// Token: 0x04000296 RID: 662
	private bool multiJustMoved;

	// Token: 0x04000297 RID: 663
	private bool multiMidFrameReleased;

	// Token: 0x04000298 RID: 664
	private bool multiMidFramePressed;

	// Token: 0x04000299 RID: 665
	private float multiStartTime;

	// Token: 0x0400029A RID: 666
	private Vector2 multiPosCur;

	// Token: 0x0400029B RID: 667
	private Vector2 multiPosPrev;

	// Token: 0x0400029C RID: 668
	private Vector2 multiPosStart;

	// Token: 0x0400029D RID: 669
	private float multiExtremeCurDist;

	// Token: 0x0400029E RID: 670
	private Vector2 multiExtremeCurVec;

	// Token: 0x0400029F RID: 671
	private float multiLastMoveTime;

	// Token: 0x040002A0 RID: 672
	private Vector2 multiDragVel;

	// Token: 0x040002A1 RID: 673
	private bool justMultiTapped;

	// Token: 0x040002A2 RID: 674
	private bool justMultiDoubleTapped;

	// Token: 0x040002A3 RID: 675
	private bool justMultiDelayTapped;

	// Token: 0x040002A4 RID: 676
	private bool waitForMultiDelyedTap;

	// Token: 0x040002A5 RID: 677
	private float lastMultiTapTime;

	// Token: 0x040002A6 RID: 678
	private bool nextTapCanBeMultiDoubleTap;

	// Token: 0x040002A7 RID: 679
	private Vector2 lastMultiTapPos;

	// Token: 0x040002A8 RID: 680
	[NonSerialized]
	private float twistStartAbs;

	// Token: 0x040002A9 RID: 681
	[NonSerialized]
	private float twistCurAbs;

	// Token: 0x040002AA RID: 682
	[NonSerialized]
	private float twistPrevAbs;

	// Token: 0x040002AB RID: 683
	[NonSerialized]
	private float twistCur;

	// Token: 0x040002AC RID: 684
	[NonSerialized]
	private float twistPrev;

	// Token: 0x040002AD RID: 685
	[NonSerialized]
	private float twistCurRaw;

	// Token: 0x040002AE RID: 686
	[NonSerialized]
	private float twistStartRaw;

	// Token: 0x040002AF RID: 687
	[NonSerialized]
	private float twistExtremeCur;

	// Token: 0x040002B0 RID: 688
	[NonSerialized]
	private float twistLastMoveTime;

	// Token: 0x040002B1 RID: 689
	[NonSerialized]
	private float twistVel;

	// Token: 0x040002B2 RID: 690
	[NonSerialized]
	private float pinchDistStart;

	// Token: 0x040002B3 RID: 691
	[NonSerialized]
	private float pinchCurDist;

	// Token: 0x040002B4 RID: 692
	[NonSerialized]
	private float pinchPrevDist;

	// Token: 0x040002B5 RID: 693
	[NonSerialized]
	private float pinchExtremeCurDist;

	// Token: 0x040002B6 RID: 694
	[NonSerialized]
	private float pinchLastMoveTime;

	// Token: 0x040002B7 RID: 695
	[NonSerialized]
	private float pinchDistVel;

	// Token: 0x040002B8 RID: 696
	private bool endedMultiMoved;

	// Token: 0x040002B9 RID: 697
	private bool endedTwistMoved;

	// Token: 0x040002BA RID: 698
	private bool endedPinchMoved;

	// Token: 0x040002BB RID: 699
	private float endedMultiStartTime;

	// Token: 0x040002BC RID: 700
	private float endedMultiEndTime;

	// Token: 0x040002BD RID: 701
	private float endedPinchDistStart;

	// Token: 0x040002BE RID: 702
	private float endedPinchDistEnd;

	// Token: 0x040002BF RID: 703
	private float endedPinchDistVel;

	// Token: 0x040002C0 RID: 704
	private float endedTwistAngle;

	// Token: 0x040002C1 RID: 705
	private float endedTwistVel;

	// Token: 0x040002C2 RID: 706
	private Vector2 endedMultiPosStart;

	// Token: 0x040002C3 RID: 707
	private Vector2 endedMultiPosEnd;

	// Token: 0x040002C4 RID: 708
	private Vector2 endedMultiDragVel;

	// Token: 0x040002C5 RID: 709
	private bool pollMultiInitialState;

	// Token: 0x040002C6 RID: 710
	private bool pollMultiReleasedInitial;

	// Token: 0x040002C7 RID: 711
	private bool pollMultiTouched;

	// Token: 0x040002C8 RID: 712
	private bool pollMultiReleased;

	// Token: 0x040002C9 RID: 713
	private Vector2 pollMultiPosEnd;

	// Token: 0x040002CA RID: 714
	private Vector2 pollMultiPosStart;

	// Token: 0x040002CB RID: 715
	private Vector2 pollMultiPosCur;

	// Token: 0x040002CC RID: 716
	private bool twistMoved;

	// Token: 0x040002CD RID: 717
	private bool twistJustMoved;

	// Token: 0x040002CE RID: 718
	private bool pinchMoved;

	// Token: 0x040002CF RID: 719
	private bool pinchJustMoved;

	// Token: 0x040002D0 RID: 720
	private bool uniMoved;

	// Token: 0x040002D1 RID: 721
	private bool uniJustMoved;

	// Token: 0x040002D2 RID: 722
	private bool uniCur;

	// Token: 0x040002D3 RID: 723
	private bool uniPrev;

	// Token: 0x040002D4 RID: 724
	private float uniStartTime;

	// Token: 0x040002D5 RID: 725
	private Vector2 uniPosCur;

	// Token: 0x040002D6 RID: 726
	private Vector2 uniPosStart;

	// Token: 0x040002D7 RID: 727
	private Vector2 uniTotalDragCur;

	// Token: 0x040002D8 RID: 728
	private Vector2 uniTotalDragPrev;

	// Token: 0x040002D9 RID: 729
	private float uniExtremeDragCurDist;

	// Token: 0x040002DA RID: 730
	private Vector2 uniExtremeDragCurVec;

	// Token: 0x040002DB RID: 731
	private float uniLastMoveTime;

	// Token: 0x040002DC RID: 732
	private Vector2 uniDragVel;

	// Token: 0x040002DD RID: 733
	private float endedUniStartTime;

	// Token: 0x040002DE RID: 734
	private float endedUniEndTime;

	// Token: 0x040002DF RID: 735
	private Vector2 endedUniPosStart;

	// Token: 0x040002E0 RID: 736
	private Vector2 endedUniPosEnd;

	// Token: 0x040002E1 RID: 737
	private Vector2 endedUniTotalDrag;

	// Token: 0x040002E2 RID: 738
	private Vector2 endedUniDragVel;

	// Token: 0x040002E3 RID: 739
	private bool endedUniMoved;

	// Token: 0x040002E4 RID: 740
	private bool uniMidFrameReleased;

	// Token: 0x040002E5 RID: 741
	private bool uniMidFramePressed;

	// Token: 0x040002E6 RID: 742
	private bool pollUniInitialState;

	// Token: 0x040002E7 RID: 743
	private bool pollUniReleasedInitial;

	// Token: 0x040002E8 RID: 744
	private bool pollUniTouched;

	// Token: 0x040002E9 RID: 745
	private bool pollUniReleased;

	// Token: 0x040002EA RID: 746
	private bool pollUniWaitForDblStart;

	// Token: 0x040002EB RID: 747
	private bool pollUniWaitForDblEnd;

	// Token: 0x040002EC RID: 748
	private Vector2 pollUniPosEnd;

	// Token: 0x040002ED RID: 749
	private Vector2 pollUniPosStart;

	// Token: 0x040002EE RID: 750
	private Vector2 pollUniPosCur;

	// Token: 0x040002EF RID: 751
	private Vector2 pollUniPosPrev;

	// Token: 0x040002F0 RID: 752
	private Vector2 pollUniDeltaAccum;

	// Token: 0x040002F1 RID: 753
	private Vector2 pollUniDblEndPos;

	// Token: 0x040002F2 RID: 754
	private Vector2 pollUniDeltaAccumAtEnd;

	// Token: 0x040002F3 RID: 755
	private bool touchCanceled;

	// Token: 0x040002F4 RID: 756
	public bool enableGetKey;

	// Token: 0x040002F5 RID: 757
	public KeyCode getKeyCode;

	// Token: 0x040002F6 RID: 758
	public KeyCode getKeyCodeAlt;

	// Token: 0x040002F7 RID: 759
	public KeyCode getKeyCodeMulti;

	// Token: 0x040002F8 RID: 760
	public KeyCode getKeyCodeMultiAlt;

	// Token: 0x040002F9 RID: 761
	public bool enableGetButton;

	// Token: 0x040002FA RID: 762
	public string getButtonName;

	// Token: 0x040002FB RID: 763
	public string getButtonMultiName;

	// Token: 0x040002FC RID: 764
	public bool emulateMouse;

	// Token: 0x040002FD RID: 765
	public bool mousePosFromFirstFinger;

	// Token: 0x040002FE RID: 766
	public bool enableGetAxis;

	// Token: 0x040002FF RID: 767
	public string axisHorzName;

	// Token: 0x04000300 RID: 768
	public string axisVertName;

	// Token: 0x04000301 RID: 769
	public bool axisHorzFlip;

	// Token: 0x04000302 RID: 770
	public bool axisVertFlip;

	// Token: 0x04000303 RID: 771
	public float axisValScale;

	// Token: 0x04000304 RID: 772
	public bool codeUniJustPressed;

	// Token: 0x04000305 RID: 773
	public bool codeUniPressed;

	// Token: 0x04000306 RID: 774
	public bool codeUniJustReleased;

	// Token: 0x04000307 RID: 775
	public bool codeUniJustDragged;

	// Token: 0x04000308 RID: 776
	public bool codeUniDragged;

	// Token: 0x04000309 RID: 777
	public bool codeUniReleasedDrag;

	// Token: 0x0400030A RID: 778
	public bool codeMultiJustPressed;

	// Token: 0x0400030B RID: 779
	public bool codeMultiPressed;

	// Token: 0x0400030C RID: 780
	public bool codeMultiJustReleased;

	// Token: 0x0400030D RID: 781
	public bool codeMultiJustDragged;

	// Token: 0x0400030E RID: 782
	public bool codeMultiDragged;

	// Token: 0x0400030F RID: 783
	public bool codeMultiReleasedDrag;

	// Token: 0x04000310 RID: 784
	public bool codeJustTwisted;

	// Token: 0x04000311 RID: 785
	public bool codeTwisted;

	// Token: 0x04000312 RID: 786
	public bool codeReleasedTwist;

	// Token: 0x04000313 RID: 787
	public bool codeJustPinched;

	// Token: 0x04000314 RID: 788
	public bool codePinched;

	// Token: 0x04000315 RID: 789
	public bool codeReleasedPinch;

	// Token: 0x04000316 RID: 790
	public bool codeSimpleTap;

	// Token: 0x04000317 RID: 791
	public bool codeSingleTap;

	// Token: 0x04000318 RID: 792
	public bool codeDoubleTap;

	// Token: 0x04000319 RID: 793
	public bool codeSimpleMultiTap;

	// Token: 0x0400031A RID: 794
	public bool codeMultiSingleTap;

	// Token: 0x0400031B RID: 795
	public bool codeMultiDoubleTap;

	// Token: 0x0400031C RID: 796
	public bool codeCustomGUI;

	// Token: 0x0400031D RID: 797
	public bool codeCustomLayout;

	// Token: 0x02000024 RID: 36
	public enum GestureDetectionOrder
	{
		// Token: 0x0400031F RID: 799
		TWIST_PINCH_DRAG,
		// Token: 0x04000320 RID: 800
		TWIST_DRAG_PINCH,
		// Token: 0x04000321 RID: 801
		PINCH_TWIST_DRAG,
		// Token: 0x04000322 RID: 802
		PINCH_DRAG_TWIST,
		// Token: 0x04000323 RID: 803
		DRAG_TWIST_PINCH,
		// Token: 0x04000324 RID: 804
		DRAG_PINCH_TWIST
	}

	// Token: 0x02000025 RID: 37
	private class Finger
	{
		// Token: 0x06000278 RID: 632 RVA: 0x0000EA18 File Offset: 0x0000CC18
		public Finger(TouchZone tzone)
		{
			this.zone = tzone;
			this.Reset();
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000EA30 File Offset: 0x0000CC30
		public bool JustPressed(bool includeMidFramePress, bool includeMidFrameRelease)
		{
			return (this.curState && !this.prevState) || (includeMidFramePress && this.midFramePressed) || (includeMidFrameRelease && this.midFrameReleased);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000EA6C File Offset: 0x0000CC6C
		public bool JustReleased(bool includeMidFramePress, bool includeMidFrameRelease)
		{
			return (!this.curState && this.prevState) || (includeMidFramePress && this.midFramePressed) || (includeMidFrameRelease && this.midFrameReleased);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000EAA8 File Offset: 0x0000CCA8
		public bool Pressed(bool includeMidFramePress, bool returnFalseOnMidFrameRelease)
		{
			return (this.curState || (includeMidFramePress && this.midFramePressed)) && (!returnFalseOnMidFrameRelease || !this.midFrameReleased);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000EADC File Offset: 0x0000CCDC
		public bool JustTapped(bool onlyOnce = false)
		{
			return (!onlyOnce) ? this.justTapped : this.justDelayTapped;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000EAF8 File Offset: 0x0000CCF8
		public bool JustDoubleTapped()
		{
			return this.justDoubleTapped;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000EB00 File Offset: 0x0000CD00
		public Vector2 GetTapPos(TouchCoordSys cs)
		{
			return this.zone.TransformPos(this.lastTapPos, cs, false);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000EB18 File Offset: 0x0000CD18
		public void OnTouchStart(Vector2 startPos, Vector2 curPos)
		{
			this.startTime = this.zone.joy.curTime;
			this.startPos = startPos;
			this.posPrev = startPos;
			this.posCur = curPos;
			this.curState = true;
			this.tapCanceled = false;
			this.moved = false;
			this.justMoved = false;
			this.lastMoveTime = 0f;
			this.dragVel = Vector2.zero;
			this.dragVel = Vector2.zero;
			this.extremeDragCurVec = (this.extremeDragPrevVec = Vector2.zero);
			this.extremeDragCurDist = (this.extremeDragPrevDist = 0f);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000EBB8 File Offset: 0x0000CDB8
		public void OnTouchEnd(Vector2 endPos)
		{
			this.posCur = endPos;
			this.UpdateState(true);
			this.endedMoved = this.moved;
			this.endedStartTime = this.startTime;
			this.endedEndTime = this.zone.joy.curTime;
			this.endedPosStart = this.startPos;
			this.endedPosEnd = endPos;
			this.endedDragVel = this.dragVel;
			this.endedExtremeDragVec = this.extremeDragCurVec;
			this.endedExtremeDragDist = this.extremeDragCurDist;
			this.endedWasTapCanceled = this.tapCanceled;
			this.curState = false;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000EC4C File Offset: 0x0000CE4C
		public void Reset()
		{
			this.touchId = -1;
			this.curState = false;
			this.prevState = false;
			this.moved = false;
			this.justMoved = false;
			this.touchVerified = true;
			this.dragVel = Vector2.zero;
			this.pollInitialState = false;
			this.pollReleasedInitial = false;
			this.pollTouched = false;
			this.pollReleased = false;
			this.tapCanceled = false;
			this.lastTapPos = Vector2.zero;
			this.lastTapTime = -100f;
			this.nextTapCanBeDoubleTap = false;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000ECD0 File Offset: 0x0000CED0
		public void OnPrePoll()
		{
			this.touchVerified = false;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000ECDC File Offset: 0x0000CEDC
		private void UpdateState(bool lastUpdateMode = false)
		{
			this.justMoved = false;
			Vector2 vector = this.posCur - this.startPos;
			this.extremeDragCurVec.x = Mathf.Max(Mathf.Abs(vector.x), this.extremeDragCurVec.x);
			this.extremeDragCurVec.y = Mathf.Max(Mathf.Abs(vector.y), this.extremeDragCurVec.y);
			this.extremeDragCurDist = Mathf.Max(vector.magnitude, this.extremeDragCurDist);
			if (!this.moved && this.extremeDragCurDist > this.zone.joy.touchTapMaxDistPx)
			{
				this.moved = true;
				this.justMoved = true;
			}
			if (lastUpdateMode)
			{
				return;
			}
			if (this.curState)
			{
				if (TouchZone.PxPosEquals(this.posCur, this.posPrev))
				{
					if (this.zone.joy.curTime - this.lastMoveTime > this.zone.joy.velPreserveTime)
					{
						this.dragVel = Vector2.zero;
					}
				}
				else
				{
					this.lastMoveTime = this.zone.joy.curTime;
					this.dragVel = (this.posCur - this.posPrev) * this.zone.joy.invDeltaTime;
				}
			}
			else
			{
				this.dragVel = Vector2.zero;
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000EE54 File Offset: 0x0000D054
		public void PreUpdate(bool firstUpdate)
		{
			this.prevState = this.curState;
			this.posPrev = this.posCur;
			this.extremeDragPrevDist = this.extremeDragCurDist;
			this.extremeDragPrevVec = this.extremeDragCurVec;
			this.midFramePressed = false;
			this.midFrameReleased = false;
			if (this.curState && this.pollReleasedInitial)
			{
				this.OnTouchEnd(this.pollPosEnd);
			}
			if (this.pollTouched && (!this.pollInitialState || this.touchId >= 0))
			{
				this.OnTouchStart(this.pollPosStart, this.pollPosCur);
			}
			if (this.touchId >= 0 != this.curState)
			{
				if (this.curState)
				{
					this.OnTouchEnd(this.pollPosEnd);
				}
				else
				{
					this.OnTouchStart(this.pollPosStart, this.pollPosCur);
				}
			}
			if (this.touchId >= 0)
			{
				this.posCur = this.pollPosCur;
			}
			this.midFramePressed = (!this.pollInitialState && this.pollTouched && !this.curState);
			this.midFrameReleased = (this.pollInitialState && this.pollReleasedInitial && this.curState);
			this.UpdateState(false);
			this.justDelayTapped = false;
			this.justTapped = false;
			this.justDoubleTapped = false;
			if (this.JustReleased(true, true))
			{
				if (!this.endedMoved && !this.endedWasTapCanceled && this.zone.joy.curTime - this.endedStartTime <= this.zone.joy.touchTapMaxTime)
				{
					bool flag = this.nextTapCanBeDoubleTap && this.endedStartTime - this.lastTapTime <= this.zone.joy.doubleTapMaxGapTime;
					this.waitForDelyedTap = !flag;
					this.justDoubleTapped = flag;
					this.justTapped = true;
					this.lastTapPos = this.endedPosStart;
					this.lastTapTime = this.zone.joy.curTime;
					this.nextTapCanBeDoubleTap = !flag;
				}
				else
				{
					this.waitForDelyedTap = false;
					this.nextTapCanBeDoubleTap = false;
				}
			}
			else if (this.JustPressed(false, false))
			{
				this.waitForDelyedTap = false;
			}
			else if (this.waitForDelyedTap && this.zone.joy.curTime - this.lastTapTime > this.zone.joy.doubleTapMaxGapTime)
			{
				this.justDelayTapped = true;
				this.waitForDelyedTap = false;
				this.nextTapCanBeDoubleTap = false;
			}
			this.pollInitialState = this.curState;
			this.pollReleasedInitial = false;
			this.pollReleased = false;
			this.pollTouched = false;
			this.pollPosCur = this.posCur;
			this.pollPosStart = this.posCur;
			this.pollPosEnd = this.posCur;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000F144 File Offset: 0x0000D344
		public void PostUpdate(bool firstUpdate)
		{
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000F148 File Offset: 0x0000D348
		public void CancelTap()
		{
			this.waitForDelyedTap = false;
			this.tapCanceled = true;
			this.nextTapCanBeDoubleTap = false;
		}

		// Token: 0x04000325 RID: 805
		private TouchZone zone;

		// Token: 0x04000326 RID: 806
		public int touchId;

		// Token: 0x04000327 RID: 807
		public bool touchVerified;

		// Token: 0x04000328 RID: 808
		public Vector2 touchPos;

		// Token: 0x04000329 RID: 809
		public Vector2 startPos;

		// Token: 0x0400032A RID: 810
		public Vector2 posPrev;

		// Token: 0x0400032B RID: 811
		public Vector2 posCur;

		// Token: 0x0400032C RID: 812
		public float startTime;

		// Token: 0x0400032D RID: 813
		public bool moved;

		// Token: 0x0400032E RID: 814
		public bool justMoved;

		// Token: 0x0400032F RID: 815
		public bool prevState;

		// Token: 0x04000330 RID: 816
		public bool curState;

		// Token: 0x04000331 RID: 817
		public Vector2 extremeDragCurVec;

		// Token: 0x04000332 RID: 818
		public Vector2 extremeDragPrevVec;

		// Token: 0x04000333 RID: 819
		public float extremeDragCurDist;

		// Token: 0x04000334 RID: 820
		public float extremeDragPrevDist;

		// Token: 0x04000335 RID: 821
		public float lastMoveTime;

		// Token: 0x04000336 RID: 822
		public Vector2 dragVel;

		// Token: 0x04000337 RID: 823
		public bool endedMoved;

		// Token: 0x04000338 RID: 824
		public bool endedWasTapCanceled;

		// Token: 0x04000339 RID: 825
		public float endedStartTime;

		// Token: 0x0400033A RID: 826
		public float endedEndTime;

		// Token: 0x0400033B RID: 827
		public Vector2 endedDragVel;

		// Token: 0x0400033C RID: 828
		public Vector2 endedPosStart;

		// Token: 0x0400033D RID: 829
		public Vector2 endedPosEnd;

		// Token: 0x0400033E RID: 830
		public Vector2 endedExtremeDragVec;

		// Token: 0x0400033F RID: 831
		public float endedExtremeDragDist;

		// Token: 0x04000340 RID: 832
		private bool justTapped;

		// Token: 0x04000341 RID: 833
		private bool justDoubleTapped;

		// Token: 0x04000342 RID: 834
		private bool justDelayTapped;

		// Token: 0x04000343 RID: 835
		private bool waitForDelyedTap;

		// Token: 0x04000344 RID: 836
		private float lastTapTime;

		// Token: 0x04000345 RID: 837
		private bool nextTapCanBeDoubleTap;

		// Token: 0x04000346 RID: 838
		private Vector2 lastTapPos;

		// Token: 0x04000347 RID: 839
		private bool tapCanceled;

		// Token: 0x04000348 RID: 840
		public bool midFrameReleased;

		// Token: 0x04000349 RID: 841
		public bool midFramePressed;

		// Token: 0x0400034A RID: 842
		public bool pollInitialState;

		// Token: 0x0400034B RID: 843
		public bool pollReleasedInitial;

		// Token: 0x0400034C RID: 844
		public bool pollTouched;

		// Token: 0x0400034D RID: 845
		public bool pollReleased;

		// Token: 0x0400034E RID: 846
		public Vector2 pollPosEnd;

		// Token: 0x0400034F RID: 847
		public Vector2 pollPosStart;

		// Token: 0x04000350 RID: 848
		public Vector2 pollPosCur;
	}
}
