using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using AFR.Data;

namespace AFR
{
	// Token: 0x0200006D RID: 109
	[ComVisible(false)]
	public class Batched1PortAFR
	{
		// Token: 0x060008EC RID: 2284 RVA: 0x0008E8AC File Offset: 0x0008CAAC
		public void Do_AFR(BatchedAFRCfg batchedAFRCfg_0)
		{
			short num = (short)536477696;
			switch (num)
			{
			default:
			{
				num = (short)313458688;
				int num2 = (int)((IntPtr)num);
				AutoFixtureRemoval autoFixtureRemoval;
				object obj;
				bool flag;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)924647424;
						break;
					case 1:
						goto IL_105;
					case 2:
						return;
					}
					if (this.MissionAbort)
					{
						num = (short)591780141;
						short num3 = num;
						num = (short)1443354925;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_105;
						default:
							num = (short)477233152;
							if (num == 0)
							{
							}
							num = (short)2097545218;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
					else
					{
						autoFixtureRemoval = new AutoFixtureRemoval();
						autoFixtureRemoval.FixInputsOption = SignalingModes.SingleEnded;
						autoFixtureRemoval.FixturesNumber = FixturesNumberOption.FixtureA;
						autoFixtureRemoval.CalRefZ0Option = batchedAFRCfg_0.CalRefZ0Option;
						autoFixtureRemoval.UseStdOpenFixtureA = true;
						autoFixtureRemoval.theIDN = batchedAFRCfg_0.IDN;
						autoFixtureRemoval.CreateWorker();
						obj = Batched1PortAFR.object_0;
						flag = false;
						num = (short)1663172609;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_105:
				try
				{
					for (;;)
					{
						Monitor.Enter(obj, ref flag);
						num = (short)878903303;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								string temporaryFilePathOf;
								string filepathFixtureA;
								File.Copy(temporaryFilePathOf, filepathFixtureA, true);
								num = (short)868876298;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 1:
								goto IL_2DD;
							case 2:
								goto IL_2DF;
							case 3:
								num = (short)1789526017;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
								goto IL_2E1;
							case 5:
								num = (short)1312948226;
								num2 = (int)((IntPtr)num);
								continue;
							case 6:
							{
								string filepathFixtureA;
								if (!string.IsNullOrWhiteSpace(filepathFixtureA))
								{
									num = (short)1475346432;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_15C;
							}
							case 7:
								if (this.MissionAbort)
								{
									num = (short)1401356293;
									num2 = (int)((IntPtr)num);
									continue;
								}
								autoFixtureRemoval.Worker.LoadStd(FixtureNames.FixtureA, StandardTypes.StdOpen, batchedAFRCfg_0.FilepathOpen, null);
								num = (short)380174345;
								num2 = (int)((IntPtr)num);
								continue;
							case 8:
								num = (short)1427111947;
								num2 = (int)((IntPtr)num);
								continue;
							case 9:
								if (this.MissionAbort)
								{
									num = (short)1505361921;
									if (num == 0)
									{
									}
									num = (short)1493368840;
									num2 = (int)((IntPtr)num);
									continue;
								}
								autoFixtureRemoval.Worker.Characterize();
								num = (short)134807564;
								num2 = (int)((IntPtr)num);
								continue;
							case 10:
								goto IL_15C;
							case 11:
								goto IL_2E3;
							case 12:
							{
								if (this.MissionAbort)
								{
									num = (short)1023279107;
									num2 = (int)((IntPtr)num);
									continue;
								}
								string temporaryFilePathOf = autoFixtureRemoval.Worker.GetTemporaryFilePathOf(FixtureNames.FixtureA, "");
								string filepathFixtureA = batchedAFRCfg_0.FilepathFixtureA1;
								num = (short)1531183110;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
							IL_15C:
							num = (short)1878065156;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_2DD:
					IL_2DF:
					IL_2E1:
					IL_2E3:;
				}
				finally
				{
					num = (short)1639514112;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 1:
							goto IL_33D;
						case 2:
							Monitor.Exit(obj);
							num = (short)1863254017;
							num2 = (int)((IntPtr)num);
							continue;
						}
						if (!flag)
						{
							break;
						}
						num = (short)1359675394;
						num2 = (int)((IntPtr)num);
					}
					IL_33D:;
				}
				return;
			}
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x0008EC14 File Offset: 0x0008CE14
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x0008EC84 File Offset: 0x0008CE84
		public bool MissionAbort
		{
			[CompilerGenerated]
			get
			{
				short num = (short)305281089;
				short num2 = num;
				num = (short)1299003457;
				switch (num2 == num)
				{
				default:
					num = (short)1980170240;
					if (num == 0)
					{
					}
					num = (short)1054277632;
					num = (short)609288193;
					if (num == 0)
					{
					}
					return this.bool_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1537615525;
				short num2 = num;
				num = (short)128001701;
				switch (num2 == num)
				{
				default:
					num = (short)1249312769;
					if (num == 0)
					{
					}
					num = (short)1511325696;
					num = (short)46923776;
					if (num == 0)
					{
					}
					this.bool_0 = value;
					return;
				}
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0008ECF4 File Offset: 0x0008CEF4
		// Note: this type is marked as 'beforefieldinit'.
		static Batched1PortAFR()
		{
			short num = (short)1988593160;
			short num2 = num;
			num = (short)1870890504;
			switch (num2 == num)
			{
			default:
				num = (short)651427841;
				if (num == 0)
				{
				}
				num = (short)1383989248;
				num = (short)1542651904;
				if (num == 0)
				{
				}
				Batched1PortAFR.object_0 = new object();
				return;
			}
		}

		// Token: 0x040002C0 RID: 704
		private static object object_0;

		// Token: 0x040002C1 RID: 705
		[CompilerGenerated]
		private bool bool_0;
	}
}
