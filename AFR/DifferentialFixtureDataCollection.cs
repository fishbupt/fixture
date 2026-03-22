using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000061 RID: 97
	[ComVisible(false)]
	public class DifferentialFixtureDataCollection
	{
		// Token: 0x060007B3 RID: 1971 RVA: 0x0000240C File Offset: 0x0000060C
		public DifferentialFixtureDataCollection(AutoFixtureRemoval autoFixtureRemoval_1)
		{
			this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00080868 File Offset: 0x0007EA68
		public void Reset(FixtureNames[] fixNames)
		{
			for (;;)
			{
				this.list_0.Clear();
				int num = 0;
				short num2 = (short)1570374717;
				short num3 = num2;
				num2 = (short)1389364285;
				switch ((num3 == num2) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_94;
				default:
					goto IL_94;
				}
				int num4;
				for (;;)
				{
					IL_7C:
					switch (num4)
					{
					case 0:
						return;
					case 1:
					{
						num2 = (short)2031681537;
						if (num2 == 0)
						{
						}
						num2 = (short)285999104;
						if (num >= fixNames.Length)
						{
							num2 = (short)2050752512;
							num4 = (int)((IntPtr)num2);
							continue;
						}
						FixtureNames fixName = fixNames[num];
						this.list_0.Add(new DifferentialFixtureData(this.autoFixtureRemoval_0, fixName));
						num++;
						num2 = (short)1056571395;
						num4 = (int)((IntPtr)num2);
						continue;
					}
					case 2:
					case 3:
						num2 = (short)1667039233;
						num4 = (int)((IntPtr)num2);
						continue;
					}
					break;
				}
				continue;
				IL_94:
				num2 = (short)1805385728;
				if (num2 == 0)
				{
				}
				num2 = (short)1983053826;
				num4 = (int)((IntPtr)num2);
				goto IL_7C;
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00080970 File Offset: 0x0007EB70
		public bool Contains(FixtureNames fixName)
		{
			short num = (short)2087845889;
			if (num == 0)
			{
			}
			DifferentialFixtureDataCollection.Class9 @class = new DifferentialFixtureDataCollection.Class9();
			@class.fixtureNames_0 = fixName;
			if (this.list_0.Find(new Predicate<DifferentialFixtureData>(@class.method_0)) != null)
			{
				for (;;)
				{
					num = (short)924937264;
					short num2 = num;
					num = (short)549809200;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_68;
					}
				}
				IL_68:
				num = (short)1862795264;
				if (num == 0)
				{
				}
				return true;
			}
			num = (short)1136197632;
			return false;
		}

		// Token: 0x1700023D RID: 573
		public DifferentialFixtureData this[FixtureNames fixName]
		{
			get
			{
				short num = (short)1485061221;
				short num2 = num;
				num = (short)2078096485;
				switch (num2 == num)
				{
				default:
				{
					num = (short)1947205633;
					if (num == 0)
					{
					}
					num = (short)897646592;
					num = (short)1849688064;
					if (num == 0)
					{
					}
					DifferentialFixtureDataCollection.Class10 @class = new DifferentialFixtureDataCollection.Class10();
					@class.fixtureNames_0 = fixName;
					return this.list_0.Find(new Predicate<DifferentialFixtureData>(@class.method_0));
				}
				}
			}
		}

		// Token: 0x0400023A RID: 570
		private AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x0400023B RID: 571
		private readonly List<DifferentialFixtureData> list_0 = new List<DifferentialFixtureData>();

		// Token: 0x02000062 RID: 98
		[CompilerGenerated]
		private sealed class Class9
		{
			// Token: 0x060007B8 RID: 1976 RVA: 0x00080A94 File Offset: 0x0007EC94
			internal bool method_0(DifferentialFixtureData differentialFixtureData_0)
			{
				short num = (short)314910478;
				short num2 = num;
				num = (short)1493378830;
				switch (num2 == num)
				{
				default:
					num = (short)1956446209;
					if (num == 0)
					{
					}
					num = (short)1678180352;
					num = (short)1279787008;
					if (num == 0)
					{
					}
					return differentialFixtureData_0.FixtureName == this.fixtureNames_0;
				}
			}

			// Token: 0x0400023C RID: 572
			public FixtureNames fixtureNames_0;
		}

		// Token: 0x02000063 RID: 99
		[CompilerGenerated]
		private sealed class Class10
		{
			// Token: 0x060007BA RID: 1978 RVA: 0x00080B0C File Offset: 0x0007ED0C
			internal bool method_0(DifferentialFixtureData differentialFixtureData_0)
			{
				short num = (short)807478329;
				short num2 = num;
				num = (short)1301881913;
				switch (num2 == num)
				{
				default:
					num = (short)124780544;
					if (num == 0)
					{
					}
					num = (short)1392836608;
					num = (short)1363607553;
					if (num == 0)
					{
					}
					return differentialFixtureData_0.FixtureName == this.fixtureNames_0;
				}
			}

			// Token: 0x0400023D RID: 573
			public FixtureNames fixtureNames_0;
		}
	}
}
