using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace Spine
{
	// Token: 0x020003F8 RID: 1016
	[DebuggerDisplay("Count={Count}")]
	[Serializable]
	public class ExposedList<T> : IEnumerable, IEnumerable<T>
	{
		// Token: 0x06002169 RID: 8553 RVA: 0x0009B620 File Offset: 0x00099820
		public ExposedList()
		{
			this.Items = ExposedList<T>.EmptyArray;
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x0009B634 File Offset: 0x00099834
		public ExposedList(IEnumerable<T> collection)
		{
			this.CheckCollection(collection);
			ICollection<T> collection2 = collection as ICollection<T>;
			if (collection2 == null)
			{
				this.Items = ExposedList<T>.EmptyArray;
				this.AddEnumerable(collection);
			}
			else
			{
				this.Items = new T[collection2.Count];
				this.AddCollection(collection2);
			}
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x0009B68C File Offset: 0x0009988C
		public ExposedList(int capacity)
		{
			if (capacity < 0)
			{
				throw new ArgumentOutOfRangeException("capacity");
			}
			this.Items = new T[capacity];
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x0009B6C0 File Offset: 0x000998C0
		internal ExposedList(T[] data, int size)
		{
			this.Items = data;
			this.Count = size;
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x0009B6E8 File Offset: 0x000998E8
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x0009B6F8 File Offset: 0x000998F8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x0009B708 File Offset: 0x00099908
		public void Add(T item)
		{
			if (this.Count == this.Items.Length)
			{
				this.GrowIfNeeded(1);
			}
			this.Items[this.Count++] = item;
			this.version++;
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x0009B75C File Offset: 0x0009995C
		public void GrowIfNeeded(int newCount)
		{
			int num = this.Count + newCount;
			if (num > this.Items.Length)
			{
				this.Capacity = Math.Max(Math.Max(this.Capacity * 2, 4), num);
			}
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x0009B79C File Offset: 0x0009999C
		private void CheckRange(int idx, int count)
		{
			if (idx < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (idx + count > this.Count)
			{
				throw new ArgumentException("index and count exceed length of list");
			}
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x0009B7DC File Offset: 0x000999DC
		private void AddCollection(ICollection<T> collection)
		{
			int count = collection.Count;
			if (count == 0)
			{
				return;
			}
			this.GrowIfNeeded(count);
			collection.CopyTo(this.Items, this.Count);
			this.Count += count;
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x0009B820 File Offset: 0x00099A20
		private void AddEnumerable(IEnumerable<T> enumerable)
		{
			foreach (T item in enumerable)
			{
				this.Add(item);
			}
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x0009B880 File Offset: 0x00099A80
		public void AddRange(IEnumerable<T> collection)
		{
			this.CheckCollection(collection);
			ICollection<T> collection2 = collection as ICollection<T>;
			if (collection2 != null)
			{
				this.AddCollection(collection2);
			}
			else
			{
				this.AddEnumerable(collection);
			}
			this.version++;
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x0009B8C4 File Offset: 0x00099AC4
		public int BinarySearch(T item)
		{
			return Array.BinarySearch<T>(this.Items, 0, this.Count, item);
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x0009B8DC File Offset: 0x00099ADC
		public int BinarySearch(T item, IComparer<T> comparer)
		{
			return Array.BinarySearch<T>(this.Items, 0, this.Count, item, comparer);
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x0009B8F4 File Offset: 0x00099AF4
		public int BinarySearch(int index, int count, T item, IComparer<T> comparer)
		{
			this.CheckRange(index, count);
			return Array.BinarySearch<T>(this.Items, index, count, item, comparer);
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x0009B910 File Offset: 0x00099B10
		public void Clear(bool clearArray = true)
		{
			if (clearArray)
			{
				Array.Clear(this.Items, 0, this.Items.Length);
			}
			this.Count = 0;
			this.version++;
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x0009B944 File Offset: 0x00099B44
		public bool Contains(T item)
		{
			return Array.IndexOf<T>(this.Items, item, 0, this.Count) != -1;
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x0009B960 File Offset: 0x00099B60
		public ExposedList<TOutput> ConvertAll<TOutput>(Converter<T, TOutput> converter)
		{
			if (converter == null)
			{
				throw new ArgumentNullException("converter");
			}
			ExposedList<TOutput> exposedList = new ExposedList<TOutput>(this.Count);
			for (int i = 0; i < this.Count; i++)
			{
				exposedList.Items[i] = converter(this.Items[i]);
			}
			exposedList.Count = this.Count;
			return exposedList;
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x0009B9CC File Offset: 0x00099BCC
		public void CopyTo(T[] array)
		{
			Array.Copy(this.Items, 0, array, 0, this.Count);
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x0009B9E4 File Offset: 0x00099BE4
		public void CopyTo(T[] array, int arrayIndex)
		{
			Array.Copy(this.Items, 0, array, arrayIndex, this.Count);
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x0009B9FC File Offset: 0x00099BFC
		public void CopyTo(int index, T[] array, int arrayIndex, int count)
		{
			this.CheckRange(index, count);
			Array.Copy(this.Items, index, array, arrayIndex, count);
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x0009BA18 File Offset: 0x00099C18
		public bool Exists(Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			return this.GetIndex(0, this.Count, match) != -1;
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x0009BA34 File Offset: 0x00099C34
		public T Find(Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			int index = this.GetIndex(0, this.Count, match);
			return (index == -1) ? default(T) : this.Items[index];
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x0009BA78 File Offset: 0x00099C78
		private static void CheckMatch(Predicate<T> match)
		{
			if (match == null)
			{
				throw new ArgumentNullException("match");
			}
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x0009BA8C File Offset: 0x00099C8C
		public ExposedList<T> FindAll(Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			return this.FindAllList(match);
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x0009BA9C File Offset: 0x00099C9C
		private ExposedList<T> FindAllList(Predicate<T> match)
		{
			ExposedList<T> exposedList = new ExposedList<T>();
			for (int i = 0; i < this.Count; i++)
			{
				if (match(this.Items[i]))
				{
					exposedList.Add(this.Items[i]);
				}
			}
			return exposedList;
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x0009BAF0 File Offset: 0x00099CF0
		public int FindIndex(Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			return this.GetIndex(0, this.Count, match);
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x0009BB08 File Offset: 0x00099D08
		public int FindIndex(int startIndex, Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			this.CheckIndex(startIndex);
			return this.GetIndex(startIndex, this.Count - startIndex, match);
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x0009BB28 File Offset: 0x00099D28
		public int FindIndex(int startIndex, int count, Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			this.CheckRange(startIndex, count);
			return this.GetIndex(startIndex, count, match);
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x0009BB44 File Offset: 0x00099D44
		private int GetIndex(int startIndex, int count, Predicate<T> match)
		{
			int num = startIndex + count;
			for (int i = startIndex; i < num; i++)
			{
				if (match(this.Items[i]))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x0009BB84 File Offset: 0x00099D84
		public T FindLast(Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			int lastIndex = this.GetLastIndex(0, this.Count, match);
			return (lastIndex != -1) ? this.Items[lastIndex] : default(T);
		}

		// Token: 0x06002189 RID: 8585 RVA: 0x0009BBC8 File Offset: 0x00099DC8
		public int FindLastIndex(Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			return this.GetLastIndex(0, this.Count, match);
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x0009BBE0 File Offset: 0x00099DE0
		public int FindLastIndex(int startIndex, Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			this.CheckIndex(startIndex);
			return this.GetLastIndex(0, startIndex + 1, match);
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x0009BBFC File Offset: 0x00099DFC
		public int FindLastIndex(int startIndex, int count, Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			int num = startIndex - count + 1;
			this.CheckRange(num, count);
			return this.GetLastIndex(num, count, match);
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x0009BC28 File Offset: 0x00099E28
		private int GetLastIndex(int startIndex, int count, Predicate<T> match)
		{
			int num = startIndex + count;
			while (num != startIndex)
			{
				if (match(this.Items[--num]))
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x0009BC64 File Offset: 0x00099E64
		public void ForEach(Action<T> action)
		{
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			for (int i = 0; i < this.Count; i++)
			{
				action(this.Items[i]);
			}
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x0009BCAC File Offset: 0x00099EAC
		public ExposedList<T>.Enumerator GetEnumerator()
		{
			return new ExposedList<T>.Enumerator(this);
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x0009BCB4 File Offset: 0x00099EB4
		public ExposedList<T> GetRange(int index, int count)
		{
			this.CheckRange(index, count);
			T[] array = new T[count];
			Array.Copy(this.Items, index, array, 0, count);
			return new ExposedList<T>(array, count);
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x0009BCE8 File Offset: 0x00099EE8
		public int IndexOf(T item)
		{
			return Array.IndexOf<T>(this.Items, item, 0, this.Count);
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x0009BD00 File Offset: 0x00099F00
		public int IndexOf(T item, int index)
		{
			this.CheckIndex(index);
			return Array.IndexOf<T>(this.Items, item, index, this.Count - index);
		}

		// Token: 0x06002192 RID: 8594 RVA: 0x0009BD20 File Offset: 0x00099F20
		public int IndexOf(T item, int index, int count)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (index + count > this.Count)
			{
				throw new ArgumentOutOfRangeException("index and count exceed length of list");
			}
			return Array.IndexOf<T>(this.Items, item, index, count);
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x0009BD78 File Offset: 0x00099F78
		private void Shift(int start, int delta)
		{
			if (delta < 0)
			{
				start -= delta;
			}
			if (start < this.Count)
			{
				Array.Copy(this.Items, start, this.Items, start + delta, this.Count - start);
			}
			this.Count += delta;
			if (delta < 0)
			{
				Array.Clear(this.Items, this.Count, -delta);
			}
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x0009BDE4 File Offset: 0x00099FE4
		private void CheckIndex(int index)
		{
			if (index < 0 || index > this.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x0009BE04 File Offset: 0x0009A004
		public void Insert(int index, T item)
		{
			this.CheckIndex(index);
			if (this.Count == this.Items.Length)
			{
				this.GrowIfNeeded(1);
			}
			this.Shift(index, 1);
			this.Items[index] = item;
			this.version++;
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x0009BE58 File Offset: 0x0009A058
		private void CheckCollection(IEnumerable<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x0009BE6C File Offset: 0x0009A06C
		public void InsertRange(int index, IEnumerable<T> collection)
		{
			this.CheckCollection(collection);
			this.CheckIndex(index);
			if (collection == this)
			{
				T[] array = new T[this.Count];
				this.CopyTo(array, 0);
				this.GrowIfNeeded(this.Count);
				this.Shift(index, array.Length);
				Array.Copy(array, 0, this.Items, index, array.Length);
			}
			else
			{
				ICollection<T> collection2 = collection as ICollection<T>;
				if (collection2 != null)
				{
					this.InsertCollection(index, collection2);
				}
				else
				{
					this.InsertEnumeration(index, collection);
				}
			}
			this.version++;
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x0009BF00 File Offset: 0x0009A100
		private void InsertCollection(int index, ICollection<T> collection)
		{
			int count = collection.Count;
			this.GrowIfNeeded(count);
			this.Shift(index, count);
			collection.CopyTo(this.Items, index);
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x0009BF30 File Offset: 0x0009A130
		private void InsertEnumeration(int index, IEnumerable<T> enumerable)
		{
			foreach (T item in enumerable)
			{
				this.Insert(index++, item);
			}
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x0009BF94 File Offset: 0x0009A194
		public int LastIndexOf(T item)
		{
			return Array.LastIndexOf<T>(this.Items, item, this.Count - 1, this.Count);
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x0009BFB0 File Offset: 0x0009A1B0
		public int LastIndexOf(T item, int index)
		{
			this.CheckIndex(index);
			return Array.LastIndexOf<T>(this.Items, item, index, index + 1);
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x0009BFCC File Offset: 0x0009A1CC
		public int LastIndexOf(T item, int index, int count)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", index, "index is negative");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", count, "count is negative");
			}
			if (index - count + 1 < 0)
			{
				throw new ArgumentOutOfRangeException("count", count, "count is too large");
			}
			return Array.LastIndexOf<T>(this.Items, item, index, count);
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x0009C044 File Offset: 0x0009A244
		public bool Remove(T item)
		{
			int num = this.IndexOf(item);
			if (num != -1)
			{
				this.RemoveAt(num);
			}
			return num != -1;
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x0009C070 File Offset: 0x0009A270
		public int RemoveAll(Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			int i;
			for (i = 0; i < this.Count; i++)
			{
				if (match(this.Items[i]))
				{
					break;
				}
			}
			if (i == this.Count)
			{
				return 0;
			}
			this.version++;
			int j;
			for (j = i + 1; j < this.Count; j++)
			{
				if (!match(this.Items[j]))
				{
					this.Items[i++] = this.Items[j];
				}
			}
			if (j - i > 0)
			{
				Array.Clear(this.Items, i, j - i);
			}
			this.Count = i;
			return j - i;
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x0009C144 File Offset: 0x0009A344
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.Shift(index, -1);
			Array.Clear(this.Items, this.Count, 1);
			this.version++;
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x0009C198 File Offset: 0x0009A398
		public void RemoveRange(int index, int count)
		{
			this.CheckRange(index, count);
			if (count > 0)
			{
				this.Shift(index, -count);
				Array.Clear(this.Items, this.Count, count);
				this.version++;
			}
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x0009C1E0 File Offset: 0x0009A3E0
		public void Reverse()
		{
			Array.Reverse(this.Items, 0, this.Count);
			this.version++;
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x0009C210 File Offset: 0x0009A410
		public void Reverse(int index, int count)
		{
			this.CheckRange(index, count);
			Array.Reverse(this.Items, index, count);
			this.version++;
		}

		// Token: 0x060021A3 RID: 8611 RVA: 0x0009C238 File Offset: 0x0009A438
		public void Sort()
		{
			Array.Sort<T>(this.Items, 0, this.Count, Comparer<T>.Default);
			this.version++;
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x0009C260 File Offset: 0x0009A460
		public void Sort(IComparer<T> comparer)
		{
			Array.Sort<T>(this.Items, 0, this.Count, comparer);
			this.version++;
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x0009C284 File Offset: 0x0009A484
		public void Sort(Comparison<T> comparison)
		{
			Array.Sort<T>(this.Items, comparison);
			this.version++;
		}

		// Token: 0x060021A6 RID: 8614 RVA: 0x0009C2A0 File Offset: 0x0009A4A0
		public void Sort(int index, int count, IComparer<T> comparer)
		{
			this.CheckRange(index, count);
			Array.Sort<T>(this.Items, index, count, comparer);
			this.version++;
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x0009C2D4 File Offset: 0x0009A4D4
		public T[] ToArray()
		{
			T[] array = new T[this.Count];
			Array.Copy(this.Items, array, this.Count);
			return array;
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x0009C300 File Offset: 0x0009A500
		public void TrimExcess()
		{
			this.Capacity = this.Count;
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x0009C310 File Offset: 0x0009A510
		public bool TrueForAll(Predicate<T> match)
		{
			ExposedList<T>.CheckMatch(match);
			for (int i = 0; i < this.Count; i++)
			{
				if (!match(this.Items[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060021AA RID: 8618 RVA: 0x0009C354 File Offset: 0x0009A554
		// (set) Token: 0x060021AB RID: 8619 RVA: 0x0009C360 File Offset: 0x0009A560
		public int Capacity
		{
			get
			{
				return this.Items.Length;
			}
			set
			{
				if (value < this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				Array.Resize<T>(ref this.Items, value);
			}
		}

		// Token: 0x04001956 RID: 6486
		private const int DefaultCapacity = 4;

		// Token: 0x04001957 RID: 6487
		public T[] Items;

		// Token: 0x04001958 RID: 6488
		public int Count;

		// Token: 0x04001959 RID: 6489
		private static readonly T[] EmptyArray = new T[0];

		// Token: 0x0400195A RID: 6490
		private int version;

		// Token: 0x020003F9 RID: 1017
		[Serializable]
		public struct Enumerator : IDisposable, IEnumerator, IEnumerator<T>
		{
			// Token: 0x060021AC RID: 8620 RVA: 0x0009C380 File Offset: 0x0009A580
			internal Enumerator(ExposedList<T> l)
			{
				this.l = l;
				this.ver = l.version;
			}

			// Token: 0x060021AD RID: 8621 RVA: 0x0009C398 File Offset: 0x0009A598
			void IEnumerator.Reset()
			{
				this.VerifyState();
				this.next = 0;
			}

			// Token: 0x1700052D RID: 1325
			// (get) Token: 0x060021AE RID: 8622 RVA: 0x0009C3A8 File Offset: 0x0009A5A8
			object IEnumerator.Current
			{
				get
				{
					this.VerifyState();
					if (this.next <= 0)
					{
						throw new InvalidOperationException();
					}
					return this.current;
				}
			}

			// Token: 0x060021AF RID: 8623 RVA: 0x0009C3D0 File Offset: 0x0009A5D0
			public void Dispose()
			{
				this.l = null;
			}

			// Token: 0x060021B0 RID: 8624 RVA: 0x0009C3DC File Offset: 0x0009A5DC
			private void VerifyState()
			{
				if (this.l == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				if (this.ver != this.l.version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
			}

			// Token: 0x060021B1 RID: 8625 RVA: 0x0009C430 File Offset: 0x0009A630
			public bool MoveNext()
			{
				this.VerifyState();
				if (this.next < 0)
				{
					return false;
				}
				if (this.next < this.l.Count)
				{
					this.current = this.l.Items[this.next++];
					return true;
				}
				this.next = -1;
				return false;
			}

			// Token: 0x1700052E RID: 1326
			// (get) Token: 0x060021B2 RID: 8626 RVA: 0x0009C498 File Offset: 0x0009A698
			public T Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x0400195B RID: 6491
			private ExposedList<T> l;

			// Token: 0x0400195C RID: 6492
			private int next;

			// Token: 0x0400195D RID: 6493
			private int ver;

			// Token: 0x0400195E RID: 6494
			private T current;
		}
	}
}
