using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x0200002C RID: 44
	[ComVisible(false)]
	public class CalculatedFixtureCharacteristicsCollection
	{
		// Token: 0x060003C4 RID: 964 RVA: 0x00002384 File Offset: 0x00000584
		internal CalculatedFixtureCharacteristicsCollection(AutoFixtureRemoval autoFixtureRemoval_1)
		{
			this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000475D4 File Offset: 0x000457D4
		public CalculatedFixtureCharacteristics[] ToArray()
		{
			short num = (short)851266002;
			short num2 = num;
			num = (short)749554130;
			switch (num2 == num)
			{
			default:
				num = (short)1740963840;
				break;
			case true:
				break;
			}
			num = (short)138543104;
			if (num == 0)
			{
			}
			num = (short)576389121;
			if (num == 0)
			{
			}
			return this.list_0.ToArray();
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00047648 File Offset: 0x00045848
		public void Init(FixtureNames[] fixNames)
		{
			short num = (short)525402112;
			switch (num)
			{
			}
			List<CalculatedFixtureCharacteristics>.Enumerator enumerator;
			for (;;)
			{
				List<CalculatedFixtureCharacteristics> list = new List<CalculatedFixtureCharacteristics>(fixNames.Length);
				int num2 = 0;
				num = (short)31391748;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num = (short)2075000832;
						num = (short)1213136904;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.autoFixtureRemoval_0.UseStdSecond2XThru)
						{
							num = (short)1233387526;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_56;
					case 2:
						goto IL_56;
					case 3:
						goto IL_205;
					case 4:
					case 5:
						num = (short)1536294921;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						FixtureNames fixtureNames;
						FixtureNames fixtureName = fixtureNames + 1;
						CalculatedFixtureCharacteristics item = new CalculatedFixtureCharacteristics(this.autoFixtureRemoval_0, fixtureName);
						list.Add(item);
						num = (short)372178946;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						num = (short)1781071873;
						num3 = (int)((IntPtr)num);
						continue;
					case 8:
						if (this.autoFixtureRemoval_0.IsUseStdNPortsFixture)
						{
							num = (short)1856176135;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_56;
					case 9:
					{
						if (num2 >= fixNames.Length)
						{
							num = (short)1198063626;
							num3 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixtureNames = fixNames[num2];
						CalculatedFixtureCharacteristics item = new CalculatedFixtureCharacteristics(this.autoFixtureRemoval_0, fixtureNames);
						list.Add(item);
						num = (short)2118516747;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						this.list_0.Clear();
						enumerator = list.GetEnumerator();
						num = (short)297730051;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
						num = (short)657391617;
						if (num == 0)
						{
						}
						if (this.autoFixtureRemoval_0.IsMultiFixturesCharacterization)
						{
							num = (short)1461387264;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_56;
					}
					break;
					IL_56:
					num2++;
					num = (short)470024197;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_205:
			try
			{
				num = (short)1258684417;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1259470852;
							num3 = (int)((IntPtr)num);
							continue;
						}
						CalculatedFixtureCharacteristics item2 = enumerator.Current;
						this.list_0.Add(item2);
						num = (short)1029767171;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_2EC;
					case 3:
					{
						num = (short)440448433;
						short num4 = num;
						num = (short)866104753;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_2EC;
						default:
							num = (short)992804864;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					case 4:
						num = (short)1370619906;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1625161728;
					num3 = (int)((IntPtr)num);
				}
				IL_2EC:;
			}
			finally
			{
				((IDisposable)enumerator).Dispose();
			}
			this.Reset();
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00047968 File Offset: 0x00045B68
		public bool Contains(FixtureNames fixName)
		{
			short num = (short)1343703826;
			short num2 = num;
			num = (short)375343890;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)547160064;
				if (num == 0)
				{
				}
				CalculatedFixtureCharacteristicsCollection.Class6 @class = new CalculatedFixtureCharacteristicsCollection.Class6();
				@class.fixtureNames_0 = fixName;
				if (this.list_0.Find(new Predicate<CalculatedFixtureCharacteristics>(@class.method_0)) == null)
				{
					return false;
				}
				break;
			}
			}
			num = (short)1044709376;
			num = (short)1400504321;
			if (num == 0)
			{
			}
			return true;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x000479FC File Offset: 0x00045BFC
		public void Reset()
		{
			short num;
			using (List<CalculatedFixtureCharacteristics>.Enumerator enumerator = this.list_0.GetEnumerator())
			{
				num = (short)1394999297;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 2:
						goto IL_FF;
					case 3:
					{
						num = (short)651646068;
						short num3 = num;
						num = (short)581719156;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_FF;
						default:
							num = (short)1224278016;
							if (num == 0)
							{
							}
							num = (short)853803010;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1652621315;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)793575425;
						if (num == 0)
						{
						}
						CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = enumerator.Current;
						calculatedFixtureCharacteristics.ResetFixtureLength();
						calculatedFixtureCharacteristics.ResetImpedance();
						calculatedFixtureCharacteristics.method_0();
						num = (short)925106176;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)1795227652;
					num2 = (int)((IntPtr)num);
				}
				IL_FF:;
			}
			num = (short)13631488;
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00047B34 File Offset: 0x00045D34
		public int Count
		{
			get
			{
				short num = (short)1369688855;
				short num2 = num;
				num = (short)1116523287;
				switch (num2 == num)
				{
				default:
					num = (short)1571225600;
					break;
				case true:
					break;
				}
				num = (short)507904000;
				if (num == 0)
				{
				}
				num = (short)1125842945;
				if (num == 0)
				{
				}
				return this.list_0.Count;
			}
		}

		// Token: 0x170000CD RID: 205
		public CalculatedFixtureCharacteristics this[FixtureNames fixName]
		{
			get
			{
				short num = (short)1610425717;
				short num2 = num;
				num = (short)1415718261;
				switch (num2 == num)
				{
				default:
					num = (short)991428608;
					break;
				case true:
					break;
				}
				num = (short)337379328;
				if (num == 0)
				{
				}
				num = (short)1464008705;
				if (num == 0)
				{
				}
				CalculatedFixtureCharacteristicsCollection.Class5 @class = new CalculatedFixtureCharacteristicsCollection.Class5();
				@class.fixtureNames_0 = fixName;
				return this.list_0.Find(new Predicate<CalculatedFixtureCharacteristics>(@class.method_0));
			}
		}

		// Token: 0x170000CE RID: 206
		public CalculatedFixtureCharacteristics this[int index]
		{
			get
			{
				short num = (short)1622433992;
				short num2 = num;
				num = (short)1100701896;
				switch (num2 == num)
				{
				default:
					num = (short)1203568640;
					break;
				case true:
					break;
				}
				num = (short)1004208128;
				if (num == 0)
				{
				}
				num = (short)639303681;
				if (num == 0)
				{
				}
				return this.list_0[index];
			}
		}

		// Token: 0x040000F0 RID: 240
		private readonly AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x040000F1 RID: 241
		private readonly List<CalculatedFixtureCharacteristics> list_0 = new List<CalculatedFixtureCharacteristics>();

		// Token: 0x0200002D RID: 45
		[CompilerGenerated]
		private sealed class Class5
		{
			// Token: 0x060003CD RID: 973 RVA: 0x00047CB0 File Offset: 0x00045EB0
			internal bool method_0(CalculatedFixtureCharacteristics calculatedFixtureCharacteristics_0)
			{
				short num = (short)107973376;
				short num2 = num;
				num = (short)1148357376;
				switch (num2 == num)
				{
				default:
					num = (short)989724672;
					break;
				case true:
					break;
				}
				num = (short)1478623233;
				if (num == 0)
				{
				}
				num = (short)1470496768;
				if (num == 0)
				{
				}
				return calculatedFixtureCharacteristics_0.FixtureName == this.fixtureNames_0;
			}

			// Token: 0x040000F2 RID: 242
			public FixtureNames fixtureNames_0;
		}

		// Token: 0x0200002E RID: 46
		[CompilerGenerated]
		private sealed class Class6
		{
			// Token: 0x060003CF RID: 975 RVA: 0x00047D28 File Offset: 0x00045F28
			internal bool method_0(CalculatedFixtureCharacteristics calculatedFixtureCharacteristics_0)
			{
				short num = (short)815324326;
				short num2 = num;
				num = (short)1928125606;
				switch (num2 == num)
				{
				default:
					num = (short)846725120;
					break;
				case true:
					break;
				}
				num = (short)18284545;
				if (num == 0)
				{
				}
				num = (short)336592896;
				if (num == 0)
				{
				}
				return calculatedFixtureCharacteristics_0.FixtureName == this.fixtureNames_0;
			}

			// Token: 0x040000F3 RID: 243
			public FixtureNames fixtureNames_0;
		}
	}
}
