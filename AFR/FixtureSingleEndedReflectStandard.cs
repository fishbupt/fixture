using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x02000087 RID: 135
	[ComVisible(false)]
	public class FixtureSingleEndedReflectStandard : FixtureStandard
	{
		// Token: 0x060009B9 RID: 2489 RVA: 0x000024EE File Offset: 0x000006EE
		public FixtureSingleEndedReflectStandard(FixtureNames fixName, StandardTypes stdType) : base(fixName, stdType)
		{
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x000986BC File Offset: 0x000968BC
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x0009872C File Offset: 0x0009692C
		public Complex[] S11
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1710555137;
				if (num == 0)
				{
				}
				num = (short)659795176;
				short num2 = num;
				num = (short)1353428200;
				switch (num2 == num)
				{
				default:
					num = (short)59572224;
					if (num == 0)
					{
					}
					num = (short)2091581440;
					return this.complex_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)805511033;
				short num2 = num;
				num = (short)511516537;
				switch (num2 == num)
				{
				default:
					num = (short)1216151552;
					if (num == 0)
					{
					}
					num = (short)76283905;
					if (num == 0)
					{
					}
					num = (short)847577088;
					this.complex_0 = value;
					return;
				}
			}
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0009879C File Offset: 0x0009699C
		public override bool? IsSingleEndedParamersAvailable()
		{
			short num = (short)1868169217;
			if (num == 0)
			{
			}
			num = (short)1933538017;
			short num2 = num;
			num = (short)1304523489;
			switch (num2 == num)
			{
			default:
				num = (short)1553203200;
				if (num == 0)
				{
				}
				num = (short)336461824;
				return new bool?(this.S11 != null);
			}
		}

		// Token: 0x04000386 RID: 902
		[CompilerGenerated]
		private Complex[] complex_0;
	}
}
