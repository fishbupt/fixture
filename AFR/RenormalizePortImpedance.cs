using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using MathNet.Numerics.LinearAlgebra.Complex;
using MathNet.Numerics.LinearAlgebra.Generic;

namespace AFR
{
	// Token: 0x02000097 RID: 151
	[ComVisible(false)]
	public class RenormalizePortImpedance
	{
		// Token: 0x06000AC9 RID: 2761 RVA: 0x00002571 File Offset: 0x00000771
		public RenormalizePortImpedance(int portsNum)
		{
			this.object_0 = new object[portsNum * portsNum];
			this.portsNum = portsNum;
			this.portsNum = portsNum;
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x000A843C File Offset: 0x000A663C
		public void SetSParameter(int int_0, int int_1, Complex[] parameter)
		{
			short num = (short)1758330880;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_104;
				case 1:
				{
					num = (short)1122819647;
					short num3 = num;
					num = (short)232185407;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_F1;
					}
					goto Block_4;
				}
				case 2:
					num = (short)1666580484;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)51707910;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					num = (short)1703870465;
					if (num == 0)
					{
					}
					if (int_0 > this.portsNum)
					{
						num = (short)828768257;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)754974725;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (int_1 >= 1)
					{
						num = (short)1698103299;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_14E;
				case 6:
					if (int_1 > this.portsNum)
					{
						num = (short)1621295111;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_162;
				case 7:
					goto IL_14E;
				default:
					goto IL_104;
				}
				IL_F1:
				num = (short)1841233922;
				num2 = (int)((IntPtr)num);
				continue;
				IL_104:
				if (int_0 >= 1)
				{
					goto IL_F1;
				}
				goto IL_143;
			}
			Block_4:
			num = (short)1320681472;
			if (num == 0)
			{
			}
			IL_143:
			throw new ArgumentException("Row is 1-Based.");
			IL_14E:
			num = (short)1700200448;
			throw new ArgumentException("Column is 1-Based.");
			IL_162:
			int num4 = (int_0 - 1) * this.portsNum + int_1 - 1;
			this.object_0[num4] = parameter;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x000A85C4 File Offset: 0x000A67C4
		public Complex[] GetSParameter(int int_0, int int_1)
		{
			short num = (short)209125376;
			int num2 = (int)((IntPtr)num);
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_18B;
				case 2:
					if (int_0 > this.portsNum)
					{
						num = (short)1854341127;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1961099270;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
				{
					if (int_1 > this.portsNum)
					{
						num = (short)1953497097;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num3 = (int_0 - 1) * this.portsNum + int_1 - 1;
					num = (short)202156011;
					short num4 = num;
					num = (short)1233364971;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)496173056;
						if (num == 0)
						{
						}
						num = (short)2089811973;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 4:
					num = (short)846790658;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (num3 >= this.object_0.Length)
					{
						num = (short)1584201729;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1AC;
				case 6:
					if (int_1 >= 1)
					{
						num = (short)185794561;
						if (num == 0)
						{
						}
						num = (short)1143209992;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1A1;
				case 7:
					goto IL_18D;
				case 8:
					num = (short)147456003;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					goto IL_198;
				}
				if (int_0 < 1)
				{
					goto IL_18D;
				}
				num = (short)703660036;
				num2 = (int)((IntPtr)num);
			}
			IL_18B:
			return null;
			IL_18D:
			throw new ArgumentException("Row is 1-Based.");
			IL_198:
			num = (short)618266624;
			IL_1A1:
			throw new ArgumentException("Column is 1-Based.");
			IL_1AC:
			return this.object_0[num3] as Complex[];
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x000A878C File Offset: 0x000A698C
		public void SetPortImpedanceTransform(int portNum, Complex Zn, Complex Znbefore)
		{
			short num = (short)1934818283;
			short num2 = num;
			num = (short)507182059;
			int num3;
			Tuple<int, Complex, Complex> tuple;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				for (;;)
				{
					IL_B5:
					switch (num3)
					{
					case 0:
						return;
					case 1:
						if (tuple == null)
						{
							num = (short)1217986562;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 2:
						tuple = new Tuple<int, Complex, Complex>(portNum, Zn, Znbefore);
						this.list_0.Add(tuple);
						num = (short)1804468224;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				goto IL_9C;
			case 1:
				break;
			default:
				num = (short)813170688;
				break;
			}
			num = (short)1197539329;
			if (num == 0)
			{
			}
			num = (short)2025259008;
			if (num != 0)
			{
			}
			IL_9C:
			tuple = this.method_2(portNum);
			num = (short)73793537;
			num3 = (int)((IntPtr)num);
			goto IL_B5;
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x000A8864 File Offset: 0x000A6A64
		public void Normalize()
		{
			short num = (short)1311244288;
			switch (num)
			{
			}
			for (;;)
			{
				int num2 = this.GetSParameter(1, 1).Length;
				int num3 = this.portsNum;
				DenseMatrix denseMatrix = new DenseMatrix(num3);
				DenseMatrix denseMatrix2 = new DenseMatrix(num3);
				DenseMatrix denseMatrix3 = new DenseMatrix(num3);
				int num4 = 0;
				num = (short)1133314050;
				int num5 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num5)
					{
					case 0:
					{
						num = (short)1768147807;
						short num6 = num;
						num = (short)1482804063;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_6C;
						default:
							num = (short)170786816;
							if (num != 0)
							{
								goto IL_336;
							}
							goto IL_336;
						}
						break;
					}
					case 1:
					case 19:
						goto IL_6C;
					case 2:
					case 9:
						num = (short)1023934482;
						num5 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						int num7;
						if (num7 >= num3)
						{
							num = (short)848232455;
							num5 = (int)((IntPtr)num);
							continue;
						}
						int num8 = 0;
						num = (short)1897725953;
						if (num == 0)
						{
						}
						num = (short)2028863507;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_336;
					case 5:
					{
						int num9;
						num9++;
						num = (short)1805385745;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						int num8;
						if (num8 >= num3)
						{
							num = (short)333840392;
							num5 = (int)((IntPtr)num);
							continue;
						}
						int num7;
						int num9;
						DenseMatrix denseMatrix4;
						denseMatrix4[num7, num8] = this.method_0(num7 + 1, num8 + 1, num9);
						num8++;
						num = (short)1405943809;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 7:
					{
						DenseMatrix denseMatrix4;
						Matrix<Complex> matrix2;
						Matrix<Complex> matrix = matrix2 * (denseMatrix4 - denseMatrix) * (denseMatrix3 - denseMatrix * denseMatrix4).Inverse() * denseMatrix2;
						int num10 = 0;
						num = (short)1507852292;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						int num7;
						num7++;
						num = (short)1847263252;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						int num10;
						if (num10 >= num3)
						{
							num = (short)1676148741;
							num5 = (int)((IntPtr)num);
							continue;
						}
						int num11 = 0;
						num = (short)40501270;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 11:
					case 20:
						num = (short)1791885315;
						num5 = (int)((IntPtr)num);
						continue;
					case 12:
					case 22:
						num = (short)1014890512;
						num5 = (int)((IntPtr)num);
						continue;
					case 13:
					case 17:
						num = (short)996278287;
						num5 = (int)((IntPtr)num);
						continue;
					case 14:
					{
						Matrix<Complex> matrix2 = denseMatrix2.Inverse();
						DenseMatrix denseMatrix4 = new DenseMatrix(num3);
						int num9 = 0;
						num = (short)1822883853;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						num = (short)1155989504;
						int num9;
						if (num9 >= num2)
						{
							num = (short)814350357;
							num5 = (int)((IntPtr)num);
							continue;
						}
						int num7 = 0;
						num = (short)1922826251;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 16:
					{
						int num11;
						if (num11 >= num3)
						{
							num = (short)577437719;
							num5 = (int)((IntPtr)num);
							continue;
						}
						int num9;
						Matrix<Complex> matrix;
						int num10;
						this.method_1(num10 + 1, num11 + 1, num9, matrix[num10, num11]);
						num11++;
						num = (short)1474101260;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 18:
					{
						if (num4 >= num3)
						{
							num = (short)367722510;
							num5 = (int)((IntPtr)num);
							continue;
						}
						Complex left = this.method_3(num4 + 1);
						Complex right = this.method_4(num4 + 1);
						denseMatrix[num4, num4] = (left - right) / (left + right);
						denseMatrix2[num4, num4] = Complex.Sqrt(Complex.One - denseMatrix[num4, num4] * Complex.Conjugate(denseMatrix[num4, num4]));
						denseMatrix3[num4, num4] = 1;
						num4++;
						num = (short)1376190473;
						num5 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						return;
					case 23:
					{
						int num10;
						num10++;
						num = (short)2140143616;
						num5 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_6C:
					num = (short)1538064390;
					num5 = (int)((IntPtr)num);
					continue;
					IL_336:
					num = (short)867500042;
					num5 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x000A8CF4 File Offset: 0x000A6EF4
		private Complex method_0(int int_0, int int_1, int int_2)
		{
			Complex[] sparameter;
			short num;
			for (;;)
			{
				sparameter = this.GetSParameter(int_0, int_1);
				num = (short)1959067648;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (sparameter == null)
						{
							num = (short)507772931;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1384841217;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						num = (short)1810863640;
						short num3 = num;
						num = (short)1262065176;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_D7;
						default:
							num = (short)702414848;
							if (num == 0)
							{
							}
							if (int_2 >= sparameter.Length)
							{
								num = (short)721289218;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_12F;
						}
						break;
					}
					case 2:
						goto IL_BD;
					case 3:
						goto IL_113;
					}
					break;
				}
			}
			IL_BD:
			num = (short)278265857;
			if (num == 0)
			{
			}
			num = (short)1645281280;
			IL_D7:
			throw new Exception(string.Format("Can NOT get S-Parameter {0},{1}; index overflow, index is {2}, data length is {3}.", new object[]
			{
				int_0,
				int_1,
				int_2,
				sparameter.Length
			}));
			IL_113:
			throw new Exception(string.Format("Can NOT get S-Parameter {0},{1}", int_0, int_1));
			IL_12F:
			return sparameter[int_2];
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x000A8E38 File Offset: 0x000A7038
		private void method_1(int int_0, int int_1, int int_2, Complex complex_0)
		{
			Complex[] sparameter;
			short num;
			for (;;)
			{
				sparameter = this.GetSParameter(int_0, int_1);
				num = (short)1958150146;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_CE;
					case 1:
						goto IL_10A;
					case 2:
					{
						num = (short)517996545;
						if (num == 0)
						{
						}
						num = (short)1507861567;
						short num3 = num;
						num = (short)1204954175;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_10A;
						default:
							num = (short)1571880960;
							if (num == 0)
							{
							}
							if (sparameter == null)
							{
								num = (short)1391788033;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)2102984707;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						if (int_2 >= sparameter.Length)
						{
							num = (short)905510912;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12F;
					}
					break;
				}
			}
			IL_CE:
			throw new Exception(string.Format("Can NOT get S-Parameter {0},{1}; index overflow, index is {2}, data length is {3}.", new object[]
			{
				int_0,
				int_1,
				int_2,
				sparameter.Length
			}));
			IL_10A:
			num = (short)1791754240;
			throw new Exception(string.Format("Can NOT get S-Parameter {0},{1}", int_0, int_1));
			IL_12F:
			sparameter[int_2] = complex_0;
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x000A8F80 File Offset: 0x000A7180
		private Tuple<int, Complex, Complex> method_2(int int_0)
		{
			short num = (short)1541565144;
			short num2 = num;
			num = (short)1349085912;
			Tuple<int, Complex, Complex> result;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1024196609;
				if (num == 0)
				{
				}
				num = (short)368312320;
				if (num == 0)
				{
				}
				result = null;
				using (List<Tuple<int, Complex, Complex>>.Enumerator enumerator = this.list_0.GetEnumerator())
				{
					num = (short)1662189573;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							Tuple<int, Complex, Complex> tuple;
							if (tuple.Item1 == int_0)
							{
								num = (short)856752130;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 1:
							goto IL_12A;
						case 2:
						{
							Tuple<int, Complex, Complex> tuple;
							result = tuple;
							num = (short)192020486;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)442892292;
								num3 = (int)((IntPtr)num);
								continue;
							}
							Tuple<int, Complex, Complex> tuple = enumerator.Current;
							num = (short)284753920;
							num3 = (int)((IntPtr)num);
							continue;
						}
						case 4:
							num = (short)961740801;
							num3 = (int)((IntPtr)num);
							continue;
						case 6:
							goto IL_12C;
						}
						num = (short)1113260035;
						num3 = (int)((IntPtr)num);
					}
					IL_12A:
					IL_12C:;
				}
				break;
			}
			num = (short)147324928;
			return result;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x000A90E4 File Offset: 0x000A72E4
		private Complex method_3(int int_0)
		{
			Tuple<int, Complex, Complex> tuple = this.method_2(int_0);
			short num;
			if (tuple != null)
			{
				num = (short)533371887;
				short num2 = num;
				num = (short)388144111;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1053425664;
					num = (short)1266810880;
					if (num == 0)
					{
					}
					return tuple.Item2;
				}
			}
			num = (short)681705473;
			if (num == 0)
			{
			}
			return 50.0;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x000A9170 File Offset: 0x000A7370
		private Complex method_4(int int_0)
		{
			Tuple<int, Complex, Complex> tuple = this.method_2(int_0);
			if (tuple != null)
			{
				short num = (short)158278558;
				short num2 = num;
				num = (short)1402086302;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)432996352;
					if (num == 0)
					{
					}
					num = (short)792199168;
					num = (short)1170145281;
					if (num == 0)
					{
					}
					return tuple.Item3;
				}
			}
			return 50.0;
		}

		// Token: 0x040003D8 RID: 984
		private object[] object_0;

		// Token: 0x040003D9 RID: 985
		private int portsNum;

		// Token: 0x040003DA RID: 986
		private int portsNum;

		// Token: 0x040003DB RID: 987
		private List<Tuple<int, Complex, Complex>> list_0 = new List<Tuple<int, Complex, Complex>>();
	}
}
