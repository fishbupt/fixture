using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace AFR
{
	// Token: 0x02000027 RID: 39
	public class UseFixtureNPortsStdCollection
	{
		// Token: 0x060003AE RID: 942 RVA: 0x0000234B File Offset: 0x0000054B
		public UseFixtureNPortsStdCollection(AutoFixtureRemoval autoFixtureRemoval_1)
		{
			this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00046CC0 File Offset: 0x00044EC0
		public void Clear()
		{
			short num = (short)1135107248;
			short num2 = num;
			num = (short)1050500272;
			switch (num2 == num)
			{
			default:
				num = (short)899612672;
				break;
			case true:
				break;
			}
			num = (short)36569089;
			if (num == 0)
			{
			}
			num = (short)1997668352;
			if (num == 0)
			{
			}
			this.list_0.Clear();
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00046D34 File Offset: 0x00044F34
		public void Reset(FixtureNames[] names)
		{
			for (;;)
			{
				this.Clear();
				int num = 0;
				short num2 = (short)493289472;
				num2 = (short)1545863168;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 1:
						num2 = (short)936640513;
						if (num2 == 0)
						{
						}
						num2 = (short)1017446403;
						num3 = (int)((IntPtr)num2);
						continue;
					case 2:
						return;
					case 3:
					{
						if (num >= names.Length)
						{
							num2 = (short)350289922;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						FixtureNames fixName = names[num];
						this.list_0.Add(new UseFixtureNPortsStd(this.autoFixtureRemoval_0, fixName));
						num++;
						num2 = (short)376463703;
						short num4 = num2;
						num2 = (short)282485079;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							num2 = (short)106692608;
							if (num2 == 0)
							{
							}
							num2 = (short)1008271361;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						break;
					}
					}
					break;
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00046E38 File Offset: 0x00045038
		public int Count
		{
			get
			{
				short num = (short)1898381313;
				if (num == 0)
				{
				}
				num = (short)535101440;
				num = (short)401547624;
				short num2 = num;
				num = (short)2122260840;
				switch (num2 == num)
				{
				default:
					num = (short)650641408;
					if (num == 0)
					{
					}
					return this.list_0.Count;
				}
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00046EAC File Offset: 0x000450AC
		public FixtureNames[] GetAllFixtureNames()
		{
			short num = (short)553416901;
			short num2 = num;
			num = (short)497449157;
			switch (num2 == num)
			{
			default:
				num = (short)2141716480;
				break;
			case true:
				break;
			}
			num = (short)534773761;
			if (num == 0)
			{
			}
			num = (short)901251072;
			if (num == 0)
			{
			}
			return this.list_0.Select(new Func<UseFixtureNPortsStd, FixtureNames>(UseFixtureNPortsStdCollection.<>c.<>9.method_0)).ToArray<FixtureNames>();
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00046F44 File Offset: 0x00045144
		public bool Contains(FixtureNames fixName)
		{
			short num = (short)824836097;
			if (num == 0)
			{
			}
			num = (short)456121202;
			short num2 = num;
			num = (short)1790892914;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)515047424;
				if (num == 0)
				{
				}
				UseFixtureNPortsStdCollection.Class4 @class = new UseFixtureNPortsStdCollection.Class4();
				@class.fixtureNames_0 = fixName;
				if (this.list_0.Find(new Predicate<UseFixtureNPortsStd>(@class.method_0)) == null)
				{
					num = (short)709623808;
					return false;
				}
				break;
			}
			}
			return true;
		}

		// Token: 0x170000C5 RID: 197
		public UseFixtureNPortsStd this[FixtureNames fixName]
		{
			get
			{
				short num = (short)612691658;
				short num2 = num;
				num = (short)2097016522;
				switch (num2 == num)
				{
				default:
					num = (short)978583552;
					break;
				case true:
					break;
				}
				num = (short)613941249;
				if (num == 0)
				{
				}
				num = (short)1706819584;
				if (num == 0)
				{
				}
				UseFixtureNPortsStdCollection.Class3 @class = new UseFixtureNPortsStdCollection.Class3();
				@class.fixtureNames_0 = fixName;
				return this.list_0.Find(new Predicate<UseFixtureNPortsStd>(@class.method_0));
			}
		}

		// Token: 0x170000C6 RID: 198
		public UseFixtureNPortsStd this[int index]
		{
			get
			{
				short num = (short)437897542;
				short num2 = num;
				num = (short)1848297798;
				switch (num2 == num)
				{
				default:
					num = (short)751042560;
					break;
				case true:
					break;
				}
				num = (short)1090256897;
				if (num == 0)
				{
				}
				num = (short)966000640;
				if (num == 0)
				{
				}
				return this.list_0[index];
			}
		}

		// Token: 0x040000E6 RID: 230
		private readonly AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x040000E7 RID: 231
		private readonly List<UseFixtureNPortsStd> list_0 = new List<UseFixtureNPortsStd>(32);

		// Token: 0x02000029 RID: 41
		[CompilerGenerated]
		private sealed class Class3
		{
			// Token: 0x060003BA RID: 954 RVA: 0x000471C4 File Offset: 0x000453C4
			internal bool method_0(UseFixtureNPortsStd useFixtureNPortsStd_0)
			{
				short num = (short)1147928577;
				if (num == 0)
				{
				}
				num = (short)1472069632;
				num = (short)717586972;
				short num2 = num;
				num = (short)175473180;
				switch (num2 == num)
				{
				default:
					num = (short)442433536;
					if (num == 0)
					{
					}
					return useFixtureNPortsStd_0.FixtureName == this.fixtureNames_0;
				}
			}

			// Token: 0x040000EA RID: 234
			public FixtureNames fixtureNames_0;
		}

		// Token: 0x0200002A RID: 42
		[CompilerGenerated]
		private sealed class Class4
		{
			// Token: 0x060003BC RID: 956 RVA: 0x0004723C File Offset: 0x0004543C
			internal bool method_0(UseFixtureNPortsStd useFixtureNPortsStd_0)
			{
				short num = (short)104926725;
				short num2 = num;
				num = (short)1201868293;
				switch (num2 == num)
				{
				default:
					num = (short)114950144;
					break;
				case true:
					break;
				}
				num = (short)443875329;
				if (num == 0)
				{
				}
				num = (short)1332936704;
				if (num == 0)
				{
				}
				return useFixtureNPortsStd_0.FixtureName == this.fixtureNames_0;
			}

			// Token: 0x040000EB RID: 235
			public FixtureNames fixtureNames_0;
		}
	}
}
