using System;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AFR.Data;

namespace AFR
{
	// Token: 0x02000096 RID: 150
	[ComVisible(false)]
	public class PortRotation
	{
		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x000A7D34 File Offset: 0x000A5F34
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x000A7DA4 File Offset: 0x000A5FA4
		private SParameterDataSet SParameterDataSet_0
		{
			[CompilerGenerated]
			get
			{
				short num = (short)240058368;
				num = (short)373593704;
				short num2 = num;
				num = (short)1180997224;
				switch (num2 == num)
				{
				default:
					num = (short)1059848193;
					if (num == 0)
					{
					}
					num = (short)2132148224;
					if (num == 0)
					{
					}
					return this.sparameterDataSet_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)2026438656;
				num = (short)1942835908;
				short num2 = num;
				num = (short)1831228100;
				switch (num2 == num)
				{
				default:
					num = (short)1444347904;
					if (num == 0)
					{
					}
					num = (short)1719205889;
					if (num == 0)
					{
					}
					this.sparameterDataSet_0 = value;
					return;
				}
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x000A7E14 File Offset: 0x000A6014
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x000A7E84 File Offset: 0x000A6084
		private SParameterDataSet dutRotated
		{
			[CompilerGenerated]
			get
			{
				short num = (short)131334144;
				num = (short)462909186;
				short num2 = num;
				num = (short)302345986;
				switch (num2 == num)
				{
				default:
					num = (short)890765313;
					if (num == 0)
					{
					}
					num = (short)2134573056;
					if (num == 0)
					{
					}
					return this.sparameterDataSet_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)997195776;
				num = (short)374810822;
				short num2 = num;
				num = (short)1191520454;
				switch (num2 == num)
				{
				default:
					num = (short)734920705;
					if (num == 0)
					{
					}
					num = (short)123273216;
					if (num == 0)
					{
					}
					this.sparameterDataSet_1 = value;
					return;
				}
			}
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x000A7EF4 File Offset: 0x000A60F4
		public void RotateRightPorts(double delayNs, string fnDut, string fnRotatedDut)
		{
			short num = (short)518773615;
			short num2 = num;
			num = (short)639884143;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_AD:
				num = (short)1019543553;
				if (num != 0)
				{
					goto IL_A3;
				}
				goto IL_A3;
			case 1:
				goto IL_3A;
			default:
				num = (short)373751808;
				goto IL_3A;
			}
			int num3;
			for (;;)
			{
				IL_91:
				switch (num3)
				{
				case 0:
					goto IL_D1;
				case 1:
					goto IL_AD;
				case 2:
					this.SParameterDataSet_0 = SParameterDataSet.a(fnDut, false, false, false);
					num = (short)232587264;
					num3 = (int)((IntPtr)num);
					continue;
				}
				goto IL_A3;
			}
			IL_D1:
			this.dutRotated = PortRotation.RotateAllPortsOnRight(this.SParameterDataSet_0, delayNs);
			cr.a(fnRotatedDut, this.dutRotated);
			return;
			IL_3A:
			num = (short)1840906240;
			if (num == 0)
			{
			}
			num = (short)1345126401;
			num3 = (int)((IntPtr)num);
			goto IL_91;
			IL_A3:
			if (File.Exists(fnDut))
			{
				num = (short)508559362;
				num3 = (int)((IntPtr)num);
				goto IL_91;
			}
			throw new Exception("File of right side network does not exist: " + fnDut);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x000A7FF0 File Offset: 0x000A61F0
		public static SParameterDataSet RotateAllPortsOnRight(SParameterDataSet datBeforeRotation, double delayNs)
		{
			short num = (short)1385824256;
			switch (num)
			{
			}
			SParameterDataSet sparameterDataSet;
			for (;;)
			{
				int num2 = datBeforeRotation.y().r();
				double[] array = datBeforeRotation.a(SParameterFrequencyUnit.MHz);
				int num3 = array.Length;
				Complex[] array2 = PortRotation.smethod_0(delayNs, array);
				Complex[] array3 = new Complex[num3];
				int num4 = 0;
				num = (short)1043267588;
				int num5 = (int)((IntPtr)num);
				for (;;)
				{
					string text;
					int num8;
					switch (num5)
					{
					case 0:
					case 9:
						num = (short)97779725;
						num5 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						int num6;
						num6++;
						num = (short)363134985;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						num = (short)1662648320;
						goto IL_1C7;
					case 3:
					case 14:
						num = (short)335740939;
						num5 = (int)((IntPtr)num);
						continue;
					case 4:
					case 15:
						num = (short)1843855366;
						num5 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_96;
					case 6:
						if (num4 >= num3)
						{
							num = (short)1197604874;
							num5 = (int)((IntPtr)num);
							continue;
						}
						array3[num4] = Complex.Zero;
						num4++;
						num = (short)1040646159;
						num5 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						if (sparameterDataSet.y().e(text))
						{
							num = (short)2072182786;
							num5 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1678884542;
						short num7 = num;
						num = (short)1482407614;
						switch ((num7 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1C7;
						default:
							num = (short)1159135232;
							if (num == 0)
							{
							}
							sparameterDataSet.a(new c6(text, array3), false);
							num = (short)1774059532;
							num5 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 8:
						goto IL_2D8;
					case 10:
					{
						sparameterDataSet = new SParameterDataSet();
						sparameterDataSet.c(new DutPortsMapping(num2));
						int num6 = 1;
						num = (short)2091974656;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					{
						if (num8 > num2)
						{
							num = (short)949616641;
							num5 = (int)((IntPtr)num);
							continue;
						}
						int num6;
						text = c6.j(num6, num8);
						num = (short)2041839623;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 12:
						num = (short)366936065;
						if (num == 0)
						{
							goto IL_96;
						}
						goto IL_96;
					case 13:
					{
						int num6;
						if (num6 > num2)
						{
							num = (short)1105985544;
							num5 = (int)((IntPtr)num);
							continue;
						}
						num8 = 1;
						num = (short)1588133902;
						num5 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_96:
					num8++;
					num = (short)2062942211;
					num5 = (int)((IntPtr)num);
					continue;
					IL_1C7:
					sparameterDataSet.a(new c6(text, array2), false);
					num = (short)1591214085;
					num5 = (int)((IntPtr)num);
				}
			}
			IL_2D8:
			SParameterDataSet sparameterDataSet2 = datBeforeRotation.z();
			cr.b(null, datBeforeRotation, sparameterDataSet, sparameterDataSet2);
			return sparameterDataSet2;
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x000A82EC File Offset: 0x000A64EC
		private static Complex[] smethod_0(double double_1, double[] double_2)
		{
			short num = (short)1822687232;
			switch (num)
			{
			}
			Complex[] array;
			for (;;)
			{
				int num2 = double_2.Length;
				array = new Complex[num2];
				int num3 = 0;
				num = (short)586219520;
				int num4 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num4)
					{
					case 0:
					case 2:
						num = (short)947781635;
						num4 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						num = (short)673017338;
						short num5 = num;
						num = (short)1658285562;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_21;
						}
						goto Block_3;
					}
					case 3:
						goto IL_21;
					}
					break;
					IL_21:
					num = (short)1143930881;
					if (num == 0)
					{
					}
					if (num3 >= num2)
					{
						num = (short)441909249;
						num4 = (int)((IntPtr)num);
					}
					else
					{
						double num6 = double_2[num3];
						double num7 = 6.283185307179586 * num6 * double_1 * 0.001;
						Complex complex = Complex.FromPolarCoordinates(1.0, -1.0 * num7);
						array[num3] = complex;
						num3++;
						num = (short)919994368;
						num = (short)642514946;
						num4 = (int)((IntPtr)num);
					}
				}
			}
			Block_3:
			num = (short)245956608;
			if (num == 0)
			{
			}
			return array;
		}

		// Token: 0x040003D5 RID: 981
		private const double double_0 = 3.141592653589793;

		// Token: 0x040003D6 RID: 982
		[CompilerGenerated]
		private SParameterDataSet sparameterDataSet_0;

		// Token: 0x040003D7 RID: 983
		[CompilerGenerated]
		private SParameterDataSet sparameterDataSet_1;
	}
}
