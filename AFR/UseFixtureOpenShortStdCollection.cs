using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000022 RID: 34
	[ComVisible(false)]
	public class UseFixtureOpenShortStdCollection
	{
		// Token: 0x0600038E RID: 910 RVA: 0x00002319 File Offset: 0x00000519
		public UseFixtureOpenShortStdCollection(AutoFixtureRemoval autoFixtureRemoval_1)
		{
			this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00045930 File Offset: 0x00043B30
		public void Clear()
		{
			short num = (short)1787674054;
			short num2 = num;
			num = (short)594984390;
			switch (num2 == num)
			{
			default:
				num = (short)2018443264;
				break;
			case true:
				break;
			}
			num = (short)335413249;
			if (num == 0)
			{
			}
			num = (short)1367670784;
			if (num == 0)
			{
			}
			this.list_0.Clear();
		}

		// Token: 0x06000390 RID: 912 RVA: 0x000459A4 File Offset: 0x00043BA4
		public void Reset(FixtureNames[] names)
		{
			for (;;)
			{
				this.Clear();
				int num = 0;
				short num2 = (short)1985216512;
				num2 = (short)2140274688;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num2 = (short)445906945;
						if (num2 != 0)
						{
							goto IL_96;
						}
						goto IL_96;
					case 1:
						goto IL_96;
					case 2:
						return;
					case 3:
					{
						if (num >= names.Length)
						{
							num2 = (short)2087059458;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						FixtureNames fixName = names[num];
						this.list_0.Add(new UseFixtureOpenShortStd(this.autoFixtureRemoval_0, fixName));
						num++;
						num2 = (short)1099728375;
						short num4 = num2;
						num2 = (short)2021492215;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							num2 = (short)1547698176;
							if (num2 == 0)
							{
							}
							num2 = (short)1933901825;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						break;
					}
					}
					break;
					IL_96:
					num2 = (short)206438403;
					num3 = (int)((IntPtr)num2);
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00045AAC File Offset: 0x00043CAC
		public int Count
		{
			get
			{
				short num = (short)552862739;
				short num2 = num;
				num = (short)1244136467;
				switch (num2 == num)
				{
				default:
					num = (short)1233387520;
					break;
				case true:
					break;
				}
				num = (short)546897921;
				if (num == 0)
				{
				}
				num = (short)853737472;
				if (num == 0)
				{
				}
				return this.list_0.Count;
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00045B20 File Offset: 0x00043D20
		public FixtureNames[] GetAllFixtureNames()
		{
			short num = (short)1650259825;
			short num2 = num;
			num = (short)1244395377;
			switch (num2 == num)
			{
			default:
				num = (short)912064512;
				break;
			case true:
				break;
			}
			num = (short)907935744;
			if (num == 0)
			{
			}
			num = (short)1093730305;
			if (num == 0)
			{
			}
			return this.list_0.Select(new Func<UseFixtureOpenShortStd, FixtureNames>(UseFixtureOpenShortStdCollection.<>c.<>9.method_0)).ToArray<FixtureNames>();
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00045BB8 File Offset: 0x00043DB8
		public bool Contains(FixtureNames fixName)
		{
			short num = (short)354712464;
			short num2 = num;
			num = (short)2137160592;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)747569152;
				if (num == 0)
				{
				}
				UseFixtureOpenShortStdCollection.Class2 @class = new UseFixtureOpenShortStdCollection.Class2();
				@class.fixtureNames_0 = fixName;
				if (this.list_0.Find(new Predicate<UseFixtureOpenShortStd>(@class.method_0)) == null)
				{
					num = (short)216399873;
					if (num == 0)
					{
					}
					num = (short)394199040;
					return false;
				}
				break;
			}
			}
			return true;
		}

		// Token: 0x170000B7 RID: 183
		public UseFixtureOpenShortStd this[FixtureNames fixName]
		{
			get
			{
				short num = (short)1338100943;
				short num2 = num;
				num = (short)1818545359;
				switch (num2 == num)
				{
				default:
					num = (short)2015952896;
					break;
				case true:
					break;
				}
				num = (short)271056896;
				if (num == 0)
				{
				}
				num = (short)1161297921;
				if (num == 0)
				{
				}
				UseFixtureOpenShortStdCollection.Class1 @class = new UseFixtureOpenShortStdCollection.Class1();
				@class.fixtureNames_0 = fixName;
				return this.list_0.Find(new Predicate<UseFixtureOpenShortStd>(@class.method_0));
			}
		}

		// Token: 0x170000B8 RID: 184
		public UseFixtureOpenShortStd this[int index]
		{
			get
			{
				short num = (short)252343246;
				short num2 = num;
				num = (short)1984918478;
				switch (num2 == num)
				{
				default:
					num = (short)1225719808;
					break;
				case true:
					break;
				}
				num = (short)1447559168;
				if (num == 0)
				{
				}
				num = (short)1281425409;
				if (num == 0)
				{
				}
				return this.list_0[index];
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00045D54 File Offset: 0x00043F54
		public bool UsingAllOpenStds
		{
			get
			{
				short num = (short)528416768;
				List<UseFixtureOpenShortStd>.Enumerator enumerator = this.list_0.GetEnumerator();
				try
				{
					num = (short)1087373312;
					int num2 = (int)((IntPtr)num);
					bool result;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_BF;
						case 1:
							num = (short)1656487940;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_12D;
						case 3:
							if (!enumerator.MoveNext())
							{
								goto IL_86;
							}
							num = (short)887816198;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_12F;
						case 5:
							result = false;
							num = (short)586416130;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							if (!enumerator.Current.UseOpenStd)
							{
								num = (short)878837765;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						default:
							goto IL_BF;
						}
						IL_4F:
						num = (short)1458700291;
						num2 = (int)((IntPtr)num);
						continue;
						IL_BF:
						num = (short)1713597404;
						short num3 = num;
						num = (short)578186204;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_86:
							num = (short)614662145;
							num2 = (int)((IntPtr)num);
							break;
						default:
							num = (short)1914372096;
							if (num != 0)
							{
								goto IL_4F;
							}
							goto IL_4F;
						}
					}
					IL_12D:
					return result;
					IL_12F:;
				}
				finally
				{
					num = (short)1752039425;
					if (num == 0)
					{
					}
					((IDisposable)enumerator).Dispose();
				}
				return true;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00045ED0 File Offset: 0x000440D0
		public bool UsingAllShortStds
		{
			get
			{
				short num = (short)1045102592;
				using (List<UseFixtureOpenShortStd>.Enumerator enumerator = this.list_0.GetEnumerator())
				{
					num = (short)1860239360;
					int num2 = (int)((IntPtr)num);
					bool result;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_BF;
						case 1:
							num = (short)1014693892;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_12D;
						case 3:
							if (!enumerator.MoveNext())
							{
								goto IL_86;
							}
							num = (short)385286150;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_12F;
						case 5:
							result = false;
							num = (short)1042808834;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							if (!enumerator.Current.UseShortStd)
							{
								num = (short)773980165;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						default:
							goto IL_BF;
						}
						IL_4F:
						num = (short)1780678659;
						num2 = (int)((IntPtr)num);
						continue;
						IL_BF:
						num = (short)1117981484;
						short num3 = num;
						num = (short)1195379500;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_86:
							num = (short)226099201;
							num2 = (int)((IntPtr)num);
							break;
						default:
							num = (short)396558336;
							if (num != 0)
							{
								goto IL_4F;
							}
							goto IL_4F;
						}
					}
					IL_12D:
					return result;
					IL_12F:;
				}
				num = (short)270139393;
				if (num == 0)
				{
				}
				return true;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000398 RID: 920 RVA: 0x0004604C File Offset: 0x0004424C
		public bool UsingAnyOpenStd
		{
			get
			{
				short num = (short)2074148864;
				using (List<UseFixtureOpenShortStd>.Enumerator enumerator = this.list_0.GetEnumerator())
				{
					num = (short)735313920;
					int num2 = (int)((IntPtr)num);
					bool result;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_D3;
						case 1:
							num = (short)699596801;
							if (num == 0)
							{
							}
							num = (short)315424772;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_141;
						case 3:
							if (!enumerator.MoveNext())
							{
								goto IL_86;
							}
							num = (short)1632567302;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_143;
						case 5:
							result = true;
							num = (short)690290690;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							if (enumerator.Current.UseOpenStd)
							{
								num = (short)1643642885;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						default:
							goto IL_D3;
						}
						IL_4F:
						num = (short)102039555;
						num2 = (int)((IntPtr)num);
						continue;
						IL_D3:
						num = (short)2070814345;
						short num3 = num;
						num = (short)1590107785;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_86:
							num = (short)465502209;
							num2 = (int)((IntPtr)num);
							break;
						default:
							num = (short)144965632;
							if (num != 0)
							{
								goto IL_4F;
							}
							goto IL_4F;
						}
					}
					IL_141:
					return result;
					IL_143:;
				}
				return false;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000399 RID: 921 RVA: 0x000461CC File Offset: 0x000443CC
		public bool UsingAnyShortStd
		{
			get
			{
				short num = (short)1148387328;
				bool result;
				using (List<UseFixtureOpenShortStd>.Enumerator enumerator = this.list_0.GetEnumerator())
				{
					num = (short)290193408;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_BF;
						case 1:
							num = (short)195952644;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_12D;
						case 3:
							if (!enumerator.MoveNext())
							{
								goto IL_86;
							}
							num = (short)409337862;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_12F;
						case 5:
							result = true;
							num = (short)1966866434;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							if (enumerator.Current.UseShortStd)
							{
								num = (short)1922891781;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						default:
							goto IL_BF;
						}
						IL_4F:
						num = (short)1602945027;
						num2 = (int)((IntPtr)num);
						continue;
						IL_BF:
						num = (short)1283678514;
						short num3 = num;
						num = (short)1699963186;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_86:
							num = (short)2058616833;
							num2 = (int)((IntPtr)num);
							break;
						default:
							num = (short)203423744;
							if (num != 0)
							{
								goto IL_4F;
							}
							goto IL_4F;
						}
					}
					IL_12D:
					goto IL_141;
					IL_12F:;
				}
				return false;
				IL_141:
				num = (short)1815281665;
				if (num == 0)
				{
				}
				return result;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00046348 File Offset: 0x00044548
		public bool UsingAnyReflectStd
		{
			get
			{
				short num = (short)479985664;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_7E;
					case 2:
						if (this.UsingAnyShortStd)
						{
							num = (short)1853489153;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 3:
						return true;
					}
					num = (short)679149568;
					if (this.UsingAnyOpenStd)
					{
						num = (short)1887502339;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)747765762;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_7E:
				num = (short)793116673;
				if (num == 0)
				{
				}
				num = (short)679531462;
				short num3 = num;
				num = (short)529847238;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					num = (short)218759168;
					if (num == 0)
					{
					}
					return true;
				}
				return true;
			}
		}

		// Token: 0x040000D9 RID: 217
		private readonly AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x040000DA RID: 218
		private readonly List<UseFixtureOpenShortStd> list_0 = new List<UseFixtureOpenShortStd>(32);

		// Token: 0x02000024 RID: 36
		[CompilerGenerated]
		private sealed class Class1
		{
			// Token: 0x0600039F RID: 927 RVA: 0x00046510 File Offset: 0x00044710
			internal bool method_0(UseFixtureOpenShortStd useFixtureOpenShortStd_0)
			{
				short num = (short)1313976829;
				short num2 = num;
				num = (short)564769277;
				switch (num2 == num)
				{
				default:
					num = (short)426115072;
					break;
				case true:
					break;
				}
				num = (short)1987837952;
				if (num == 0)
				{
				}
				num = (short)1751711745;
				if (num == 0)
				{
				}
				return useFixtureOpenShortStd_0.FixtureName == this.fixtureNames_0;
			}

			// Token: 0x040000DD RID: 221
			public FixtureNames fixtureNames_0;
		}

		// Token: 0x02000025 RID: 37
		[CompilerGenerated]
		private sealed class Class2
		{
			// Token: 0x060003A1 RID: 929 RVA: 0x00046588 File Offset: 0x00044788
			internal bool method_0(UseFixtureOpenShortStd useFixtureOpenShortStd_0)
			{
				short num = (short)2051997697;
				if (num == 0)
				{
				}
				num = (short)2043215872;
				num = (short)2144186249;
				short num2 = num;
				num = (short)1680977801;
				switch (num2 == num)
				{
				default:
					num = (short)1111031808;
					if (num == 0)
					{
					}
					return useFixtureOpenShortStd_0.FixtureName == this.fixtureNames_0;
				}
			}

			// Token: 0x040000DE RID: 222
			public FixtureNames fixtureNames_0;
		}
	}
}
