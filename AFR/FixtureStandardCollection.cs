using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000081 RID: 129
	[ComVisible(false)]
	public class FixtureStandardCollection
	{
		// Token: 0x0600092E RID: 2350 RVA: 0x000024A4 File Offset: 0x000006A4
		public FixtureStandardCollection(AutoFixtureRemoval autoFixtureRemoval_1)
		{
			this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x00092674 File Offset: 0x00090874
		public int Count
		{
			get
			{
				short num = (short)1963084965;
				short num2 = num;
				num = (short)2032487589;
				switch (num2 == num)
				{
				default:
					num = (short)1762852864;
					break;
				case true:
					break;
				}
				num = (short)1413152769;
				if (num == 0)
				{
				}
				num = (short)697892864;
				if (num == 0)
				{
				}
				return this.list_0.Count;
			}
		}

		// Token: 0x170002CC RID: 716
		public FixtureStandard this[int index]
		{
			get
			{
				short num = (short)854934640;
				short num2 = num;
				num = (short)2141209712;
				switch (num2 == num)
				{
				default:
					num = (short)1798832128;
					break;
				case true:
					break;
				}
				num = (short)1172766721;
				if (num == 0)
				{
				}
				num = (short)475004928;
				if (num == 0)
				{
				}
				return this.list_0[index];
			}
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00092760 File Offset: 0x00090960
		public void Add(FixtureStandard fixtureStandard_0)
		{
			short num = (short)657457153;
			if (num == 0)
			{
			}
			num = (short)1462829056;
			num = (short)257488557;
			short num2 = num;
			num = (short)206173869;
			switch (num2 == num)
			{
			default:
				num = (short)841416704;
				if (num == 0)
				{
				}
				this.list_0.Add(fixtureStandard_0);
				return;
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x000927D8 File Offset: 0x000909D8
		public void Clear()
		{
			short num = (short)813181161;
			short num2 = num;
			num = (short)2017994985;
			switch (num2 == num)
			{
			default:
				num = (short)1814691840;
				break;
			case true:
				break;
			}
			num = (short)505872385;
			if (num == 0)
			{
			}
			num = (short)622395392;
			if (num == 0)
			{
			}
			this.list_0.Clear();
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0009284C File Offset: 0x00090A4C
		public bool Contains(FixtureNames fixName, StandardTypes stdType)
		{
			FixtureStandardCollection.Class14 @class = new FixtureStandardCollection.Class14();
			@class.fixtureNames_0 = fixName;
			@class.standardTypes_0 = stdType;
			if (this.list_0.Find(new Predicate<FixtureStandard>(@class.method_0)) == null)
			{
				short num = (short)924123136;
				num = (short)1485835720;
				short num2 = num;
				num = (short)1724517832;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1081081856;
					if (num == 0)
					{
					}
					num = (short)265486337;
					if (num == 0)
					{
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x000928E8 File Offset: 0x00090AE8
		public FixtureStandard Find(FixtureNames fixName, StandardTypes stdType)
		{
			short num = (short)743374849;
			if (num == 0)
			{
			}
			num = (short)599064576;
			num = (short)301806457;
			short num2 = num;
			num = (short)1386558329;
			switch (num2 == num)
			{
			default:
			{
				num = (short)2040725504;
				if (num == 0)
				{
				}
				FixtureStandardCollection.Class13 @class = new FixtureStandardCollection.Class13();
				@class.fixtureNames_0 = fixName;
				@class.standardTypes_0 = stdType;
				return this.list_0.Find(new Predicate<FixtureStandard>(@class.method_0));
			}
			}
		}

		// Token: 0x0400034A RID: 842
		private AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x0400034B RID: 843
		private readonly List<FixtureStandard> list_0 = new List<FixtureStandard>();

		// Token: 0x02000082 RID: 130
		[CompilerGenerated]
		private sealed class Class13
		{
			// Token: 0x06000936 RID: 2358 RVA: 0x0009297C File Offset: 0x00090B7C
			internal bool method_0(FixtureStandard fixtureStandard_0)
			{
				short num = (short)324665345;
				if (num == 0)
				{
				}
				num = (short)1585446912;
				if (fixtureStandard_0.FixtureName == this.fixtureNames_0)
				{
					num = (short)286676222;
					short num2 = num;
					num = (short)525292798;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)247988224;
						if (num == 0)
						{
						}
						return fixtureStandard_0.StandardType == this.standardTypes_0;
					}
				}
				return false;
			}

			// Token: 0x0400034C RID: 844
			public FixtureNames fixtureNames_0;

			// Token: 0x0400034D RID: 845
			public StandardTypes standardTypes_0;
		}

		// Token: 0x02000083 RID: 131
		[CompilerGenerated]
		private sealed class Class14
		{
			// Token: 0x06000938 RID: 2360 RVA: 0x00092A04 File Offset: 0x00090C04
			internal bool method_0(FixtureStandard fixtureStandard_0)
			{
				if (fixtureStandard_0.FixtureName == this.fixtureNames_0)
				{
					short num = (short)2144206848;
					num = (short)1922140517;
					short num2 = num;
					num = (short)21727589;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)698482689;
						if (num == 0)
						{
						}
						num = (short)1570832384;
						if (num == 0)
						{
						}
						return fixtureStandard_0.StandardType == this.standardTypes_0;
					}
				}
				return false;
			}

			// Token: 0x0400034E RID: 846
			public FixtureNames fixtureNames_0;

			// Token: 0x0400034F RID: 847
			public StandardTypes standardTypes_0;
		}
	}
}
