using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000067 RID: 103
	[ComVisible(false)]
	public class SingleEndedFixtureDataCollection
	{
		// Token: 0x060008C1 RID: 2241 RVA: 0x0000243C File Offset: 0x0000063C
		public SingleEndedFixtureDataCollection(AutoFixtureRemoval autoFixtureRemoval_1)
		{
			this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0008CAB4 File Offset: 0x0008ACB4
		public void Reset(FixtureNames[] fixNames)
		{
			for (;;)
			{
				this.list_0.Clear();
				int num = 0;
				short num2 = (short)77594625;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (num >= fixNames.Length)
						{
							num2 = (short)1100546051;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						FixtureNames fixName = fixNames[num];
						this.list_0.Add(new SingleEndedFixtureData(this.autoFixtureRemoval_0, fixName));
						num++;
						goto IL_7A;
					}
					case 1:
					{
						num2 = (short)1226702849;
						if (num2 == 0)
						{
						}
						num2 = (short)1953235;
						short num4 = num2;
						num2 = (short)1856359891;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_7A;
						default:
							num2 = (short)786628608;
							if (num2 != 0)
							{
								goto IL_06;
							}
							goto IL_06;
						}
						break;
					}
					case 2:
						goto IL_06;
					case 3:
						return;
					}
					break;
					IL_06:
					num2 = (short)649723904;
					num2 = (short)1572864000;
					num3 = (int)((IntPtr)num2);
					continue;
					IL_7A:
					num2 = (short)1170538498;
					num3 = (int)((IntPtr)num2);
				}
			}
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0008CBC0 File Offset: 0x0008ADC0
		public bool Contains(FixtureNames fixName)
		{
			short num;
			for (;;)
			{
				num = (short)1755971585;
				if (num == 0)
				{
				}
				SingleEndedFixtureDataCollection.Class11 @class = new SingleEndedFixtureDataCollection.Class11();
				@class.fixtureNames_0 = fixName;
				if (this.list_0.Find(new Predicate<SingleEndedFixtureData>(@class.method_0)) == null)
				{
					return false;
				}
				num = (short)368558634;
				short num2 = num;
				num = (short)348635690;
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
			num = (short)1534656512;
			if (num == 0)
			{
			}
			num = (short)1955921920;
			return true;
		}

		// Token: 0x170002AD RID: 685
		public SingleEndedFixtureData this[FixtureNames fixName]
		{
			get
			{
				short num = (short)1137049600;
				num = (short)618901297;
				short num2 = num;
				num = (short)2077208369;
				switch (num2 == num)
				{
				default:
				{
					num = (short)884736001;
					if (num == 0)
					{
					}
					num = (short)932315136;
					if (num == 0)
					{
					}
					SingleEndedFixtureDataCollection.Class12 @class = new SingleEndedFixtureDataCollection.Class12();
					@class.fixtureNames_0 = fixName;
					return this.list_0.Find(new Predicate<SingleEndedFixtureData>(@class.method_0));
				}
				}
			}
		}

		// Token: 0x040002AE RID: 686
		private AutoFixtureRemoval autoFixtureRemoval_0;

		// Token: 0x040002AF RID: 687
		private readonly List<SingleEndedFixtureData> list_0 = new List<SingleEndedFixtureData>();

		// Token: 0x02000068 RID: 104
		[CompilerGenerated]
		private sealed class Class11
		{
			// Token: 0x060008C6 RID: 2246 RVA: 0x0008CCE4 File Offset: 0x0008AEE4
			internal bool method_0(SingleEndedFixtureData singleEndedFixtureData_0)
			{
				short num = (short)1697447936;
				num = (short)109112629;
				short num2 = num;
				num = (short)741403957;
				switch (num2 == num)
				{
				default:
					num = (short)244711424;
					if (num == 0)
					{
					}
					num = (short)1698365441;
					if (num == 0)
					{
					}
					return singleEndedFixtureData_0.FixtureName == this.fixtureNames_0;
				}
			}

			// Token: 0x040002B0 RID: 688
			public FixtureNames fixtureNames_0;
		}

		// Token: 0x02000069 RID: 105
		[CompilerGenerated]
		private sealed class Class12
		{
			// Token: 0x060008C8 RID: 2248 RVA: 0x0008CD5C File Offset: 0x0008AF5C
			internal bool method_0(SingleEndedFixtureData singleEndedFixtureData_0)
			{
				short num = (short)1913585664;
				num = (short)1777957493;
				short num2 = num;
				num = (short)1489599093;
				switch (num2 == num)
				{
				default:
					num = (short)896401408;
					if (num == 0)
					{
					}
					num = (short)1783365633;
					if (num == 0)
					{
					}
					return singleEndedFixtureData_0.FixtureName == this.fixtureNames_0;
				}
			}

			// Token: 0x040002B1 RID: 689
			public FixtureNames fixtureNames_0;
		}
	}
}
