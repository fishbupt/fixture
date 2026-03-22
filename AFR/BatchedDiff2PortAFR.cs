using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using AFR.Data;

namespace AFR
{
	// Token: 0x0200006C RID: 108
	[ComVisible(false)]
	public class BatchedDiff2PortAFR : BatchedAFR
	{
		// Token: 0x060008E7 RID: 2279 RVA: 0x0008E280 File Offset: 0x0008C480
		public void Do_AFR(BatchedAFRCfg batchedAFRCfg_0)
		{
			short num = (short)767623168;
			switch (num)
			{
			default:
			{
				num = (short)466550784;
				num = (short)1511653376;
				int num2 = (int)((IntPtr)num);
				AutoFixtureRemoval autoFixtureRemoval;
				object obj;
				bool flag;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_FE;
					case 2:
						return;
					}
					if (this.MissionAbort)
					{
						num = (short)369077932;
						short num3 = num;
						num = (short)527150764;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_FE;
						default:
							num = (short)785055744;
							if (num == 0)
							{
							}
							num = (short)191889410;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
					else
					{
						autoFixtureRemoval = new AutoFixtureRemoval();
						autoFixtureRemoval.FixInputsOption = SignalingModes.Differential;
						autoFixtureRemoval.CalRefZ0Option = batchedAFRCfg_0.CalRefZ0Option;
						autoFixtureRemoval.UseStd2XThru = true;
						autoFixtureRemoval.theIDN = batchedAFRCfg_0.IDN;
						autoFixtureRemoval.CreateWorker();
						obj = BatchedDiff2PortAFR.object_0;
						flag = false;
						num = (short)1618870273;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_FE:
				num = (short)1325334529;
				if (num == 0)
				{
				}
				try
				{
					for (;;)
					{
						Monitor.Enter(obj, ref flag);
						num = (short)987824145;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							string filepathFixtureB;
							switch (num2)
							{
							case 0:
								if (!string.IsNullOrWhiteSpace(filepathFixtureB))
								{
									num = (short)1247543317;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_25F;
							case 1:
							{
								string filepathDut;
								if (!string.IsNullOrWhiteSpace(filepathDut))
								{
									num = (short)1780154371;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_2E4;
							}
							case 2:
							{
								string filepathAfredut;
								if (!string.IsNullOrWhiteSpace(filepathAfredut))
								{
									num = (short)1591476231;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_2E4;
							}
							case 3:
								num = (short)334364680;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
								goto IL_2E4;
							case 5:
								goto IL_44D;
							case 6:
								if (this.MissionAbort)
								{
									num = (short)1477574671;
									num2 = (int)((IntPtr)num);
									continue;
								}
								autoFixtureRemoval.Worker.Characterize();
								num = (short)142213140;
								num2 = (int)((IntPtr)num);
								continue;
							case 7:
							{
								string filepathDut;
								string filepathAfredut;
								string temporaryFilePathOf;
								string temporaryFilePathOf2;
								cr.a(temporaryFilePathOf, filepathDut, temporaryFilePathOf2, filepathAfredut);
								num = (short)1125318660;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 8:
							{
								string filepathDut;
								if (File.Exists(filepathDut))
								{
									num = (short)167182358;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_2E4;
							}
							case 9:
								goto IL_44F;
							case 10:
							{
								string temporaryFilePathOf;
								string filepathFixtureA;
								File.Copy(temporaryFilePathOf, filepathFixtureA, true);
								num = (short)1216282640;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 11:
								num = (short)954531852;
								num2 = (int)((IntPtr)num);
								continue;
							case 12:
								goto IL_451;
							case 13:
								num = (short)1817182213;
								num2 = (int)((IntPtr)num);
								continue;
							case 14:
								goto IL_25F;
							case 15:
								num = (short)31391763;
								num2 = (int)((IntPtr)num);
								continue;
							case 16:
								goto IL_1E1;
							case 17:
								if (this.MissionAbort)
								{
									num = (short)1568342029;
									num2 = (int)((IntPtr)num);
									continue;
								}
								autoFixtureRemoval.Worker.LoadStd2XThru(batchedAFRCfg_0.FilepathThru, null);
								num = (short)62717958;
								num2 = (int)((IntPtr)num);
								continue;
							case 18:
							{
								string filepathFixtureA;
								if (!string.IsNullOrWhiteSpace(filepathFixtureA))
								{
									num = (short)1302724618;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_1E1;
							}
							case 19:
								goto IL_453;
							case 20:
							{
								if (this.MissionAbort)
								{
									num = (short)1939013643;
									num2 = (int)((IntPtr)num);
									continue;
								}
								string temporaryFilePathOf = autoFixtureRemoval.Worker.GetTemporaryFilePathOf(FixtureNames.FixtureA, "");
								string filepathDut = batchedAFRCfg_0.FilepathDut;
								string temporaryFilePathOf2 = autoFixtureRemoval.Worker.GetTemporaryFilePathOf(FixtureNames.FixtureB, "");
								string filepathAfredut = batchedAFRCfg_0.FilepathAfredut;
								string filepathFixtureA = batchedAFRCfg_0.FilepathFixtureA1;
								num = (short)1880948754;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 21:
							{
								string temporaryFilePathOf2;
								File.Copy(temporaryFilePathOf2, filepathFixtureB, true);
								num = (short)318898190;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 22:
								num = (short)1017315330;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
							IL_1E1:
							filepathFixtureB = batchedAFRCfg_0.FilepathFixtureB1;
							num = (short)1916469248;
							num2 = (int)((IntPtr)num);
							continue;
							IL_25F:
							num = (short)1825177601;
							num2 = (int)((IntPtr)num);
							continue;
							IL_2E4:
							num = (short)854392841;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_44D:
					IL_44F:
					IL_451:
					IL_453:;
				}
				finally
				{
					num = (short)1546256384;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 1:
							goto IL_4AD;
						case 2:
							Monitor.Exit(obj);
							num = (short)862846977;
							num2 = (int)((IntPtr)num);
							continue;
						}
						if (!flag)
						{
							break;
						}
						num = (short)1325137922;
						num2 = (int)((IntPtr)num);
					}
					IL_4AD:;
				}
				return;
			}
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0008E758 File Offset: 0x0008C958
		// (set) Token: 0x060008E9 RID: 2281 RVA: 0x0008E7C8 File Offset: 0x0008C9C8
		public bool MissionAbort
		{
			[CompilerGenerated]
			get
			{
				short num = (short)137560064;
				num = (short)840236182;
				short num2 = num;
				num = (short)1688468630;
				switch (num2 == num)
				{
				default:
					num = (short)1616379905;
					if (num == 0)
					{
					}
					num = (short)9830400;
					if (num == 0)
					{
					}
					return this.bool_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1104478208;
				num = (short)1447737587;
				short num2 = num;
				num = (short)1529657587;
				switch (num2 == num)
				{
				default:
					num = (short)2104688640;
					if (num == 0)
					{
					}
					num = (short)27459585;
					if (num == 0)
					{
					}
					this.bool_0 = value;
					return;
				}
			}
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0008E838 File Offset: 0x0008CA38
		// Note: this type is marked as 'beforefieldinit'.
		static BatchedDiff2PortAFR()
		{
			short num = (short)859111424;
			num = (short)2072807545;
			short num2 = num;
			num = (short)163743865;
			switch (num2 == num)
			{
			default:
				num = (short)949551105;
				if (num == 0)
				{
				}
				num = (short)1829896192;
				if (num == 0)
				{
				}
				BatchedDiff2PortAFR.object_0 = new object();
				return;
			}
		}

		// Token: 0x040002BE RID: 702
		private static object object_0;

		// Token: 0x040002BF RID: 703
		[CompilerGenerated]
		private bool bool_0;
	}
}
