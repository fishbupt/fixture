using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using AFR.Data;
using AFR.UI;

namespace AFR
{
	// Token: 0x0200001F RID: 31
	[ClassInterface(ClassInterfaceType.None)]
	[Guid("260EC43D-A46E-41D1-B2C5-47735AF20369")]
	[ComVisible(true)]
	[ComDefaultInterface(typeof(IAutoFixtureRemoval))]
	[ProgId("AFR.AutoFixtureRemoval")]
	public class AutoFixtureRemoval : IAutoFixtureRemoval, INotifyPropertyChanged
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600021F RID: 543 RVA: 0x0002CC44 File Offset: 0x0002AE44
		// (remove) Token: 0x06000220 RID: 544 RVA: 0x0002CD28 File Offset: 0x0002AF28
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					short num = (short)168886272;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_20;
						case 1:
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = (short)1906245634;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_20;
						}
						case 2:
							return;
						}
						break;
						IL_20:
						num = (short)1256377830;
						short num3 = num;
						num = (short)841403878;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)1435959297;
							if (num == 0)
							{
							}
							num = (short)313262080;
							num = (short)1907032064;
							if (num == 0)
							{
							}
							PropertyChangedEventHandler propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
							break;
						}
						}
						num = (short)1299841025;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					short num = (short)340525056;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_20;
						case 1:
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = (short)13172738;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_20;
						}
						case 2:
							return;
						}
						break;
						IL_20:
						num = (short)953286657;
						if (num == 0)
						{
						}
						num = (short)1846306260;
						short num3 = num;
						num = (short)747136468;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)106364928;
							num = (short)226951168;
							if (num == 0)
							{
							}
							PropertyChangedEventHandler propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
							break;
						}
						}
						num = (short)1710817281;
						num2 = (int)((IntPtr)num);
					}
				}
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0002CE0C File Offset: 0x0002B00C
		protected void NotifyPropertyChanged(string info)
		{
			short num = (short)446955520;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_4C;
				case 1:
					break;
				case 2:
					return;
				default:
					goto IL_4C;
				}
				IL_16:
				num = (short)348651521;
				if (num == 0)
				{
				}
				this.propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(info));
				num = (short)916979714;
				num2 = (int)((IntPtr)num);
				continue;
				IL_4C:
				if (this.propertyChangedEventHandler_0 == null)
				{
					break;
				}
				num = (short)2004222904;
				short num3 = num;
				num = (short)2018313144;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_16;
				default:
					num = (short)1666973696;
					if (num == 0)
					{
					}
					num = (short)415367168;
					num = (short)1943207937;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0002CEE0 File Offset: 0x0002B0E0
		public AutoFixtureRemoval()
		{
			this.calculatedFixtureCharacteristicsCollection_0 = new CalculatedFixtureCharacteristicsCollection(this);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0002CFEC File Offset: 0x0002B1EC
		public void ShowWizard(string name = "")
		{
			short num;
			try
			{
				num = (short)1583808512;
				switch (num)
				{
				}
				for (;;)
				{
					this.ConnectPNA(name);
					this.PNAConnected();
					this.CheckOption();
					for (;;)
					{
						IL_433:
						num = (short)1305542678;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							string[] array;
							switch (num2)
							{
							case 0:
							case 14:
								num = (short)942080015;
								num2 = (int)((IntPtr)num);
								continue;
							case 1:
								if (this.MainWnd == null)
								{
									num = (short)656867349;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_16B;
							case 2:
							{
								num = (short)1940946707;
								short num3 = num;
								num = (short)1035435795;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_433;
								default:
								{
									num = (short)854327296;
									if (num == 0)
									{
									}
									StringBuilder stringBuilder = new StringBuilder();
									stringBuilder.AppendLine("AFR could hang your instrument for below reasons. Do you want to disconnect AFR and your instrument?");
									stringBuilder.AppendLine(" ");
									stringBuilder.AppendLine("Possible Reasons:");
									int num4 = 0;
									num = (short)871366670;
									num2 = (int)((IntPtr)num);
									continue;
								}
								}
								break;
							}
							case 3:
								goto IL_12C;
							case 4:
								this.thePna = null;
								num = (short)1897988114;
								num2 = (int)((IntPtr)num);
								continue;
							case 5:
								num = (short)1513226263;
								num2 = (int)((IntPtr)num);
								continue;
							case 6:
								this.MainWnd.LoadSettingsFromPresetFile(AFRUserPreset.Instance.FilePath);
								num = (short)973537283;
								num2 = (int)((IntPtr)num);
								continue;
							case 7:
								goto IL_45F;
							case 8:
								goto IL_16B;
							case 9:
								if (File.Exists(AFRUserPreset.Instance.FilePath))
								{
									num = (short)429916166;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_12C;
							case 10:
								num = (short)928776201;
								num2 = (int)((IntPtr)num);
								continue;
							case 11:
								if (array.Length != 0)
								{
									num = (short)1446838274;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_C4;
							case 12:
								if (array != null)
								{
									num = (short)732954637;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_C4;
							case 13:
								num = (short)1598947339;
								num2 = (int)((IntPtr)num);
								continue;
							case 15:
							{
								int num4;
								if (num4 >= array.Length)
								{
									num = (short)1384579096;
									num2 = (int)((IntPtr)num);
									continue;
								}
								StringBuilder stringBuilder;
								stringBuilder.AppendLine(string.Format("{0}. {1}", num4 + 1, array[num4]));
								num4++;
								num = (short)2076442624;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 16:
								this.MainWnd.Topmost = false;
								new WindowInteropHelper(this.MainWnd).Owner = new IntPtr(this.OwnerHWnd);
								num = (short)1972895752;
								num2 = (int)((IntPtr)num);
								continue;
							case 17:
								if (this.OwnerHWnd > 0L)
								{
									num = (short)1068433424;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_16B;
							case 18:
								goto IL_C4;
							case 19:
								if (UserSettings.Instance.Tweaks.EnableUserPreset)
								{
									num = (short)1244921866;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_12C;
							case 20:
							{
								StringBuilder stringBuilder;
								if (MessageBox.Show(stringBuilder.ToString(), "AFR Wizard", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
								{
									num = (short)1797783556;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_C4;
							}
							case 21:
								this.method_2();
								this.MainWnd = new WizardWindow(this);
								num = (short)1836384273;
								num2 = (int)((IntPtr)num);
								continue;
							case 22:
								if (!this.method_0())
								{
									num = (short)1843003397;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)290848769;
								num2 = (int)((IntPtr)num);
								continue;
							case 23:
								goto IL_461;
							case 24:
								num = (short)962068500;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto Block_12;
							IL_C4:
							this.MainWnd.Show();
							double top = this.MainWnd.Top;
							this.MainWnd.Top = top;
							this.ResetSelectedStandards();
							num = (short)1040252947;
							num2 = (int)((IntPtr)num);
							continue;
							IL_12C:
							num = (short)277872647;
							num2 = (int)((IntPtr)num);
							continue;
							IL_16B:
							array = this.method_1();
							num = (short)1826816012;
							num2 = (int)((IntPtr)num);
						}
					}
					Block_12:;
				}
				IL_45F:
				IL_461:;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			num = (short)134021120;
			num = (short)215678977;
			if (num == 0)
			{
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0002D4A0 File Offset: 0x0002B6A0
		private bool method_0()
		{
			short num;
			bool result;
			for (;;)
			{
				num = (short)1001979904;
				switch (num)
				{
				default:
				{
					num = (short)1135017985;
					if (num == 0)
					{
					}
					result = true;
					try
					{
						for (;;)
						{
							CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
							CultureInfo cultureInfo = new CultureInfo("en-US", false);
							num = (short)1769474;
							int num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_F1;
								case 1:
								{
									CultureInfo cultureInfo2 = currentCulture.Clone() as CultureInfo;
									cultureInfo2.NumberFormat = cultureInfo.NumberFormat;
									Thread.CurrentThread.CurrentCulture = cultureInfo2;
									num = (short)1923678211;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 2:
									if (currentCulture.NumberFormat.NumberDecimalSeparator != cultureInfo.NumberFormat.NumberDecimalSeparator)
									{
										num = (short)39190529;
										num2 = (int)((IntPtr)num);
										continue;
									}
									goto IL_35;
								case 3:
									goto IL_35;
								}
								break;
								IL_35:
								num = (short)1915682816;
								num2 = (int)((IntPtr)num);
							}
						}
						IL_F1:;
					}
					catch (Exception)
					{
						result = false;
						MessageBox.Show("Cannot support current number decimal separator setting. Please change to default and restart the application.", "Error");
					}
					num = (short)1191776898;
					short num3 = num;
					num = (short)53351042;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_139;
					}
					break;
				}
				}
			}
			IL_139:
			num = (short)39256064;
			num = (short)79691776;
			if (num == 0)
			{
			}
			return result;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0002D614 File Offset: 0x0002B814
		public void AFR_INITialize()
		{
			short num = (short)604897280;
			num = (short)1582866671;
			short num2 = num;
			num = (short)753443055;
			switch (num2 == num)
			{
			default:
				num = (short)1558773760;
				if (num == 0)
				{
				}
				num = (short)19660801;
				if (num == 0)
				{
				}
				this.method_0();
				this.VnaScpiArg.Init();
				return;
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0002D690 File Offset: 0x0002B890
		public void AFR_FIXTure_INPuts(int int_4)
		{
			if (int_4 != 1)
			{
				short num = (short)1660956713;
				short num2 = num;
				num = (short)1772433449;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)936771585;
					if (num == 0)
					{
					}
					num = (short)169803776;
					num = (short)1046675456;
					if (num == 0)
					{
					}
					this.VnaScpiArg.FixtureInputs = SignalingModes.SingleEnded;
					return;
				}
			}
			this.VnaScpiArg.FixtureInputs = SignalingModes.Differential;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0002D718 File Offset: 0x0002B918
		public int AFR_FIXTure_INPuts_q()
		{
			short num;
			if (this.VnaScpiArg.FixtureInputs != SignalingModes.Differential)
			{
				num = (short)1309942797;
				short num2 = num;
				num = (short)424223757;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)396165120;
					num = (short)926351360;
					if (num == 0)
					{
					}
					return 0;
				}
			}
			num = (short)1116012545;
			if (num == 0)
			{
			}
			return 1;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0002D794 File Offset: 0x0002B994
		public void AFR_FIXTure_MEASurement(int int_4)
		{
			short num = (short)1460989470;
			short num2 = num;
			num = (short)530116126;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)1218772992;
				num = (short)1182859264;
				if (num == 0)
				{
				}
				num = (short)108593154;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_EB;
					case 1:
						goto IL_CF;
					case 3:
						if (int_4 < 4)
						{
							num = (short)1612251137;
							if (num == 0)
							{
							}
							num = (short)31522816;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DC;
					}
					if (this.VnaScpiArg.FixtureInputs == SignalingModes.SingleEnded)
					{
						num = (short)1619132417;
						num3 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1933377539;
						num3 = (int)((IntPtr)num);
					}
				}
				IL_CF:
				this.VnaScpiArg.FixtureCount = int_4;
				return;
				IL_DC:
				this.VnaScpiArg.FixtureCount = int_4 / 2;
				return;
			}
			}
			IL_EB:
			this.VnaScpiArg.FixtureCount = 1;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0002D898 File Offset: 0x0002BA98
		public int AFR_FIXTure_MEASurement_q()
		{
			short num;
			if (this.VnaScpiArg.FixtureInputs != SignalingModes.SingleEnded)
			{
				num = (short)795164927;
				short num2 = num;
				num = (short)116670719;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)682164224;
					num = (short)1682767872;
					if (num == 0)
					{
					}
					return 2 * this.VnaScpiArg.FixtureCount;
				}
			}
			num = (short)65536001;
			if (num == 0)
			{
			}
			return this.VnaScpiArg.FixtureCount;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0002D928 File Offset: 0x0002BB28
		public void AFR_FIXTure_REFZ(int int_4, double double_5)
		{
			short num = (short)1925251072;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)462880769;
					if (num == 0)
					{
						goto IL_143;
					}
					goto IL_143;
				case 1:
				{
					num = (short)525870982;
					short num3 = num;
					num = (short)908339078;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1077477376;
						if (num == 0)
						{
						}
						if (int_4 == 2)
						{
							num = (short)1740505092;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.VnaScpiArg.FixtureRefZ = CalibrationReferenceZ0Option.SystemZ0;
						num = (short)1119682567;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					return;
				case 3:
					goto IL_1A0;
				case 4:
					break;
				case 5:
					if (UserSettings.Instance.Tweaks.AutoIterateIfRefZ0Set)
					{
						num = (short)547094536;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 6:
					this.VnaScpiArg.ImMethod = ImpedanceMethod.Auto;
					num = (short)669384706;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					if (UserSettings.Instance.Tweaks.AutoIterateIfRefZ0Set)
					{
						num = (short)287637510;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 8:
					goto IL_1AE;
				default:
					goto IL_143;
				}
				this.VnaScpiArg.FixtureRefZ = CalibrationReferenceZ0Option.SpecifiedZ0;
				this.VnaScpiArg.FixtureRefZValue = double_5;
				num = (short)1000538117;
				num2 = (int)((IntPtr)num);
				continue;
				IL_143:
				if (int_4 == 1)
				{
					num = (short)474677248;
					num = (short)1661468675;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1441005569;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_1A0:
			this.VnaScpiArg.FixtureRefZ = CalibrationReferenceZ0Option.MeasuredFixtureZ0;
			return;
			IL_1AE:
			this.VnaScpiArg.ImMethod = ImpedanceMethod.Auto;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0002DAF0 File Offset: 0x0002BCF0
		public int AFR_FIXTure_REFZ_SELect_q()
		{
			short num;
			for (;;)
			{
				for (;;)
				{
					CalibrationReferenceZ0Option fixtureRefZ = this.VnaScpiArg.FixtureRefZ;
					num = (short)1526726656;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (fixtureRefZ != CalibrationReferenceZ0Option.MeasuredFixtureZ0)
							{
								num = (short)1143013379;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_E2;
						case 1:
							num = (short)292421636;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						{
							if (fixtureRefZ == CalibrationReferenceZ0Option.SpecifiedZ0)
							{
								return 2;
							}
							num = (short)1028501870;
							short num3 = num;
							num = (short)1261089134;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								num = (short)775094272;
								if (num == 0)
								{
								}
								num = (short)1139081217;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							num = (short)1191444480;
							num = (short)354025474;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							return 0;
						}
						break;
					}
				}
			}
			IL_E2:
			num = (short)1915355137;
			if (num == 0)
			{
			}
			return 1;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0002DBF8 File Offset: 0x0002BDF8
		public double AFR_FIXTure_REFZ_VALue_q()
		{
			short num;
			if (this.VnaScpiArg.FixtureRefZ != CalibrationReferenceZ0Option.SpecifiedZ0)
			{
				num = (short)1029336550;
				short num2 = num;
				num = (short)367947238;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1259143168;
					num = (short)524419072;
					if (num == 0)
					{
					}
					return 0.0;
				}
			}
			num = (short)1696727041;
			if (num == 0)
			{
			}
			return this.VnaScpiArg.FixtureRefZValue;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0002DC88 File Offset: 0x0002BE88
		public void AFR_FIXTure_CMATch(bool bool_23)
		{
			short num = (short)662044672;
			num = (short)1703475985;
			short num2 = num;
			num = (short)337902353;
			switch (num2 == num)
			{
			default:
				num = (short)1046413313;
				if (num == 0)
				{
				}
				num = (short)1763311616;
				if (num == 0)
				{
				}
				this.VnaScpiArg.FixtureCorrectMatch = bool_23;
				return;
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0002DD00 File Offset: 0x0002BF00
		public bool AFR_FIXTure_CMATch_q()
		{
			short num = (short)414187520;
			num = (short)1645226553;
			short num2 = num;
			num = (short)1598827065;
			switch (num2 == num)
			{
			default:
				num = (short)850132992;
				if (num == 0)
				{
				}
				num = (short)1501298689;
				if (num == 0)
				{
				}
				return this.VnaScpiArg.FixtureCorrectMatch;
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0002DD74 File Offset: 0x0002BF74
		public void AFR_FIXTure_CLENgth(bool bool_23)
		{
			short num = (short)1866989568;
			num = (short)1482311878;
			short num2 = num;
			num = (short)1089423558;
			switch (num2 == num)
			{
			default:
				num = (short)1568473089;
				if (num == 0)
				{
				}
				num = (short)1960837120;
				if (num == 0)
				{
				}
				this.VnaScpiArg.FixtureCorrectLength = bool_23;
				return;
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0002DDEC File Offset: 0x0002BFEC
		public bool AFR_FIXTure_CLENgth_q()
		{
			short num = (short)1078198272;
			num = (short)1076369872;
			short num2 = num;
			num = (short)1559239120;
			switch (num2 == num)
			{
			default:
				num = (short)556859393;
				if (num == 0)
				{
				}
				num = (short)1626669056;
				if (num == 0)
				{
				}
				return this.VnaScpiArg.FixtureCorrectLength;
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0002DE60 File Offset: 0x0002C060
		public void AFR_FIXTure_BLIMited(bool bool_23)
		{
			short num = (short)500891648;
			num = (short)1320377886;
			short num2 = num;
			num = (short)1944083998;
			switch (num2 == num)
			{
			default:
				num = (short)500891648;
				if (num == 0)
				{
				}
				num = (short)337707009;
				if (num == 0)
				{
				}
				this.VnaScpiArg.FixtureBandLimited = bool_23;
				return;
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0002DED8 File Offset: 0x0002C0D8
		public bool AFR_FIXTure_BLIMited_q()
		{
			short num = (short)1480327168;
			num = (short)1825431244;
			short num2 = num;
			num = (short)1280368332;
			switch (num2 == num)
			{
			default:
				num = (short)1206190081;
				if (num == 0)
				{
				}
				num = (short)541130752;
				if (num == 0)
				{
				}
				return this.VnaScpiArg.FixtureBandLimited;
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0002DF4C File Offset: 0x0002C14C
		public void AFR_FIXTure_CDUT(bool bool_23)
		{
			short num = (short)1460797440;
			num = (short)649666454;
			short num2 = num;
			num = (short)1908416406;
			switch (num2 == num)
			{
			default:
				num = (short)892862464;
				if (num == 0)
				{
				}
				num = (short)1729953793;
				if (num == 0)
				{
				}
				this.VnaScpiArg.FixtureUseDut = bool_23;
				return;
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0002DFC4 File Offset: 0x0002C1C4
		public bool AFR_FIXTure_CDUT_q()
		{
			short num = (short)843644928;
			num = (short)344612238;
			short num2 = num;
			num = (short)2089180558;
			switch (num2 == num)
			{
			default:
				num = (short)1339621377;
				if (num == 0)
				{
				}
				num = (short)1899429888;
				if (num == 0)
				{
				}
				return this.VnaScpiArg.FixtureUseDut;
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0002E038 File Offset: 0x0002C238
		public void AFR_STANdard_USE(int stan, bool bool_23)
		{
			short num;
			for (;;)
			{
				num = (short)989462529;
				if (num == 0)
				{
				}
				num = (short)309329921;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_BA;
					case 2:
						num = (short)232062976;
						num = (short)970326016;
						num2 = (int)((IntPtr)num);
						continue;
					}
					switch (stan)
					{
					case 0:
						goto IL_D0;
					case 1:
						goto IL_DD;
					case 2:
						goto IL_EA;
					case 3:
						goto IL_F7;
					case 4:
						goto IL_104;
					case 5:
						goto IL_87;
					case 6:
						goto IL_12F;
					default:
						num = (short)152436738;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_87:
				num = (short)1991843969;
				short num3 = num;
				num = (short)1270030465;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			goto IL_111;
			IL_BA:
			throw new Exception(string.Format("Unknown standard name, index = {0}.", stan));
			IL_D0:
			this.VnaScpiArg.Use2XThru = bool_23;
			return;
			IL_DD:
			this.VnaScpiArg.Use2nd2XThru = bool_23;
			return;
			IL_EA:
			this.VnaScpiArg.UseFixturedDut = bool_23;
			return;
			IL_F7:
			this.VnaScpiArg.UseOpenA1 = bool_23;
			return;
			IL_104:
			this.VnaScpiArg.UseOpenB1 = bool_23;
			return;
			IL_111:
			num = (short)1916338176;
			if (num == 0)
			{
			}
			this.VnaScpiArg.UseShortA1 = bool_23;
			return;
			IL_12F:
			this.VnaScpiArg.UseShortB1 = bool_23;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0002E180 File Offset: 0x0002C380
		public string AFR_STANdard_USE_q()
		{
			List<string> list;
			for (;;)
			{
				list = new List<string>(8);
				short num = (short)1961558023;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)702021633;
						if (num == 0)
						{
						}
						list.Add("BSHort");
						num = (short)1770520585;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						list.Add("FDUT");
						num = (short)1896022032;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						list.Add("THRU");
						num = (short)2011824150;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)576061466;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						if (this.VnaScpiArg.UseShortA1)
						{
							num = (short)2052849682;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1D2;
					case 5:
						goto IL_19B;
					case 6:
						if (this.VnaScpiArg.UseOpenB1)
						{
							num = (short)612630538;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DA;
					case 7:
					{
						num = (short)466456300;
						short num3 = num;
						num = (short)1866829548;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_100;
						default:
							num = (short)729546752;
							if (num == 0)
							{
							}
							if (this.VnaScpiArg.Use2XThru)
							{
								num = (short)1915682818;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_8A;
						}
						break;
					}
					case 8:
						if (this.VnaScpiArg.Use2nd2XThru)
						{
							num = (short)1197342741;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19B;
					case 9:
						goto IL_406;
					case 10:
						num = (short)794034196;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (this.VnaScpiArg.UseFixturedDut)
						{
							num = (short)460390401;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_158;
					case 12:
						goto IL_1D2;
					case 13:
						goto IL_DA;
					case 14:
						list.Add("AOPen");
						num = (short)308936728;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						if (this.VnaScpiArg.FixtureCount > 1)
						{
							num = (short)1260191761;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19B;
					case 16:
						goto IL_158;
					case 17:
						list.Add("STHRu");
						num = (short)1370292229;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						list.Add("ASHort");
						num = (short)1731264524;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						if (this.VnaScpiArg.UseOpenA1)
						{
							goto IL_100;
						}
						goto IL_53;
					case 20:
						if (this.VnaScpiArg.FixtureCount > 1)
						{
							num = (short)1775697943;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DA;
					case 21:
						num = (short)394133519;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
						goto IL_8A;
					case 23:
						list.Add("BOPen");
						num = (short)627113997;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						goto IL_53;
					case 25:
						if (this.VnaScpiArg.UseShortB1)
						{
							num = (short)105447427;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_406;
					case 26:
						if (this.VnaScpiArg.FixtureCount > 1)
						{
							num = (short)292880384;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_406;
					}
					break;
					IL_53:
					num = (short)1531707398;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8A:
					num = (short)502530056;
					num2 = (int)((IntPtr)num);
					continue;
					IL_DA:
					num = (short)1691156484;
					num2 = (int)((IntPtr)num);
					continue;
					IL_100:
					num = (short)232456206;
					num2 = (int)((IntPtr)num);
					continue;
					IL_158:
					num = (short)1310720;
					num = (short)538705939;
					num2 = (int)((IntPtr)num);
					continue;
					IL_19B:
					num = (short)1591541771;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1D2:
					num = (short)1123221529;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_406:
			return string.Join(",", list.ToArray());
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0002E5A4 File Offset: 0x0002C7A4
		public void AFR_STANdard_ALLOpen(bool bool_23)
		{
			short num = (short)803995648;
			for (;;)
			{
				this.VnaScpiArg.UseOpenA1 = bool_23;
				this.VnaScpiArg.UseOpenB1 = bool_23;
				num = (short)249036801;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (this.VnaScpiArg.FixtureCount < 2)
						{
							num = (short)1084686338;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 2:
					{
						num = (short)688153492;
						short num3 = num;
						num = (short)560096148;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)365428737;
							if (num == 0)
							{
							}
							num = (short)1609039872;
							if (num == 0)
							{
							}
							this.VnaScpiArg.UseOpenB1 = false;
							break;
						}
						num = (short)1584201728;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0002E690 File Offset: 0x0002C890
		public bool AFR_STANdard_ALLOpen_q()
		{
			short num = (short)485064488;
			short num2 = num;
			num = (short)362970920;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_101:
				if (this.VnaScpiArg.FixtureCount == 1)
				{
					num = (short)971833348;
					num3 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1765801985;
					num3 = (int)((IntPtr)num);
				}
				break;
			default:
				num = (short)192479233;
				if (num == 0)
				{
				}
				num = (short)1271005184;
				if (num == 0)
				{
				}
				num = (short)668598272;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 1:
					if (this.VnaScpiArg.FixtureCount == 2)
					{
						num = (short)2115764226;
						num3 = (int)((IntPtr)num);
						continue;
					}
					return false;
				case 2:
					num = (short)1633419267;
					num3 = (int)((IntPtr)num);
					continue;
				case 3:
					if (this.VnaScpiArg.UseOpenA1)
					{
						num = (short)1108541445;
						num3 = (int)((IntPtr)num);
						continue;
					}
					return false;
				case 4:
					goto IL_118;
				case 5:
					goto IL_12D;
				}
				break;
			}
			goto IL_101;
			IL_118:
			num = (short)2097152000;
			return this.VnaScpiArg.UseOpenA1;
			IL_12D:
			return this.VnaScpiArg.UseOpenB1;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0002E7D8 File Offset: 0x0002C9D8
		public void AFR_STANdard_ALLShort(bool bool_23)
		{
			short num = (short)783482880;
			for (;;)
			{
				this.VnaScpiArg.UseShortA1 = bool_23;
				this.VnaScpiArg.UseShortB1 = bool_23;
				num = (short)296747009;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (this.VnaScpiArg.FixtureCount < 2)
						{
							num = (short)360251394;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 2:
					{
						num = (short)1696308300;
						short num3 = num;
						num = (short)660905036;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)335872001;
							if (num == 0)
							{
							}
							num = (short)322371584;
							if (num == 0)
							{
							}
							this.VnaScpiArg.UseShortB1 = false;
							break;
						}
						num = (short)1874591744;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0002E8C4 File Offset: 0x0002CAC4
		public bool AFR_STANdard_ALLShort_q()
		{
			short num = (short)47617271;
			short num2 = num;
			num = (short)1034786039;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_F0:
				if (this.VnaScpiArg.FixtureCount == 1)
				{
					num = (short)1647116292;
					num3 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1216413697;
					num3 = (int)((IntPtr)num);
				}
				break;
			default:
				num = (short)206897152;
				if (num == 0)
				{
				}
				num = (short)5963776;
				num3 = (int)((IntPtr)num);
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 1:
					if (this.VnaScpiArg.FixtureCount == 2)
					{
						num = (short)617545730;
						num3 = (int)((IntPtr)num);
						continue;
					}
					return false;
				case 2:
					num = (short)192151555;
					num3 = (int)((IntPtr)num);
					continue;
				case 3:
					if (this.VnaScpiArg.UseShortA1)
					{
						num = (short)614203397;
						num3 = (int)((IntPtr)num);
						continue;
					}
					return false;
				case 4:
					goto IL_107;
				case 5:
					goto IL_124;
				}
				break;
			}
			goto IL_F0;
			IL_107:
			num = (short)1932787713;
			if (num == 0)
			{
			}
			return this.VnaScpiArg.UseShortA1;
			IL_124:
			num = (short)441843712;
			return this.VnaScpiArg.UseShortB1;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0002EA0C File Offset: 0x0002CC0C
		public void AFR_STANdard_THRU(int int_4, double double_5)
		{
			if (int_4 != 0)
			{
				short num = (short)1652014232;
				short num2 = num;
				num = (short)25345176;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1642987521;
					if (num == 0)
					{
					}
					num = (short)452067328;
					num = (short)516816896;
					if (num == 0)
					{
					}
					this.VnaScpiArg.InFixtureThruType = ThruTypesBetweenFixtures.UnknownThruUseReflects;
					return;
				}
			}
			this.VnaScpiArg.InFixtureThruType = ThruTypesBetweenFixtures.KnownThru;
			this.VnaScpiArg.InFixtureThruLen = double_5;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0002EAA0 File Offset: 0x0002CCA0
		public int AFR_STANdard_THRU_TYPE_q()
		{
			if (this.VnaScpiArg.InFixtureThruType != ThruTypesBetweenFixtures.KnownThru)
			{
				short num = (short)715178845;
				short num2 = num;
				num = (short)1879950173;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)684654593;
					if (num == 0)
					{
					}
					num = (short)1603928064;
					num = (short)188284928;
					if (num == 0)
					{
					}
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0002EB1C File Offset: 0x0002CD1C
		public double AFR_STANdard_THRU_DELay_q()
		{
			short num;
			if (this.VnaScpiArg.InFixtureThruType != ThruTypesBetweenFixtures.KnownThru)
			{
				num = (short)1454795088;
				short num2 = num;
				num = (short)418605392;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)803340288;
					num = (short)966197248;
					if (num == 0)
					{
					}
					return 0.0;
				}
			}
			num = (short)889126913;
			if (num == 0)
			{
			}
			return this.VnaScpiArg.InFixtureThruLen;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0002EBA8 File Offset: 0x0002CDA8
		public void AFR_STANdard_LOAD(int stan, string filename, int int_4, int int_5, int int_6, int int_7)
		{
			short num = (short)1954873346;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_36B;
				case 1:
					if (int_4 == 0)
					{
						num = (short)585826311;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_381;
				case 3:
					goto IL_A12;
				case 4:
					if (int_4 == 0)
					{
						num = (short)1009123331;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_A1F;
				case 5:
					goto IL_A34;
				case 6:
					goto IL_A41;
				case 7:
					goto IL_A4E;
				case 8:
					num = (short)769523712;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					goto IL_A5B;
				case 10:
					if (int_4 == 0)
					{
						num = (short)1115881487;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_A68;
				case 11:
					if (int_4 == 0)
					{
						num = (short)1856110598;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_A7D;
				case 12:
					if (int_4 == 0)
					{
						num = (short)2069626885;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_A92;
				case 13:
					if (int_4 == 0)
					{
						num = (short)352124944;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_AA7;
				case 14:
					num = (short)1795227649;
					if (num == 0)
					{
					}
					if (int_4 == 0)
					{
						num = (short)1624571913;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_ABC;
				case 15:
					goto IL_AD1;
				case 16:
					goto IL_ADE;
				}
				switch (stan)
				{
				case 0:
					this.VnaScpiArg.File2XThru = filename;
					num = (short)1727135756;
					num2 = (int)((IntPtr)num);
					break;
				case 1:
					this.VnaScpiArg.File2nd2XThru = filename;
					num = (short)323223553;
					num2 = (int)((IntPtr)num);
					break;
				case 2:
					this.VnaScpiArg.FileFixturedDut = filename;
					num = (short)423231501;
					num2 = (int)((IntPtr)num);
					break;
				case 3:
					this.VnaScpiArg.FileOpenA1 = filename;
					num = (short)806617102;
					num2 = (int)((IntPtr)num);
					break;
				case 4:
					this.VnaScpiArg.FileOpenB1 = filename;
					num = (short)1070006272;
					num = (short)447348747;
					num2 = (int)((IntPtr)num);
					break;
				case 5:
					this.VnaScpiArg.FileShortA1 = filename;
					num = (short)492109834;
					num2 = (int)((IntPtr)num);
					break;
				case 6:
					this.VnaScpiArg.FileShortB1 = filename;
					num = (short)2034630660;
					num2 = (int)((IntPtr)num);
					break;
				case 7:
					goto IL_396;
				case 8:
					goto IL_3AE;
				case 9:
					goto IL_3C6;
				case 10:
					goto IL_3DE;
				case 11:
					goto IL_3F7;
				case 12:
					goto IL_410;
				case 13:
					goto IL_429;
				case 14:
					goto IL_442;
				case 15:
					goto IL_45B;
				case 16:
					goto IL_474;
				case 17:
					goto IL_48D;
				case 18:
					goto IL_4A6;
				case 19:
					goto IL_4BF;
				case 20:
					goto IL_4D8;
				case 21:
					goto IL_4F1;
				case 22:
					goto IL_646;
				case 23:
					goto IL_50A;
				case 24:
					goto IL_523;
				case 25:
					goto IL_53C;
				case 26:
					goto IL_555;
				case 27:
					goto IL_56E;
				case 28:
					goto IL_587;
				case 29:
					goto IL_5A0;
				case 30:
					goto IL_5B9;
				case 31:
					goto IL_5D2;
				case 32:
					goto IL_5EB;
				case 33:
					goto IL_65F;
				case 34:
					goto IL_678;
				case 35:
					goto IL_691;
				case 36:
					goto IL_6AA;
				case 37:
					goto IL_6C3;
				case 38:
					goto IL_6DC;
				case 39:
					goto IL_6F5;
				case 40:
					goto IL_70D;
				case 41:
					goto IL_725;
				case 42:
					goto IL_73D;
				case 43:
					goto IL_756;
				case 44:
					goto IL_76F;
				case 45:
					goto IL_788;
				case 46:
					goto IL_7A1;
				case 47:
					goto IL_7BA;
				case 48:
					goto IL_7D3;
				case 49:
					goto IL_7EC;
				case 50:
					goto IL_805;
				case 51:
					goto IL_81E;
				case 52:
					goto IL_837;
				case 53:
					goto IL_850;
				case 54:
					goto IL_869;
				case 55:
					goto IL_882;
				case 56:
					goto IL_89B;
				case 57:
					goto IL_8B4;
				case 58:
					goto IL_8CD;
				case 59:
					goto IL_8E6;
				case 60:
					goto IL_8FF;
				case 61:
					goto IL_918;
				case 62:
					goto IL_931;
				case 63:
					goto IL_94A;
				case 64:
					goto IL_963;
				case 65:
					goto IL_97C;
				case 66:
					goto IL_995;
				case 67:
					goto IL_9AE;
				case 68:
					goto IL_9C7;
				case 69:
					goto IL_9E0;
				case 70:
					goto IL_9F9;
				default:
					num = (short)494141448;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
			IL_36B:
			throw new Exception(string.Format("Unknown standard name, index = {0}.", stan));
			IL_381:
			this.VnaScpiArg.SetupRemap(StandardNames.Std2nd2XThru, filename, int_4, int_5, int_6, int_7);
			return;
			IL_396:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA1].FilePath = filename;
			return;
			IL_3AE:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA2].FilePath = filename;
			return;
			IL_3C6:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA3].FilePath = filename;
			return;
			IL_3DE:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA4].FilePath = filename;
			return;
			IL_3F7:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA5].FilePath = filename;
			return;
			IL_410:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA6].FilePath = filename;
			return;
			IL_429:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA7].FilePath = filename;
			return;
			IL_442:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA8].FilePath = filename;
			return;
			IL_45B:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA9].FilePath = filename;
			return;
			IL_474:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA10].FilePath = filename;
			return;
			IL_48D:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA11].FilePath = filename;
			return;
			IL_4A6:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA12].FilePath = filename;
			return;
			IL_4BF:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA13].FilePath = filename;
			return;
			IL_4D8:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA14].FilePath = filename;
			return;
			IL_4F1:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA15].FilePath = filename;
			return;
			IL_50A:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA17].FilePath = filename;
			return;
			IL_523:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA18].FilePath = filename;
			return;
			IL_53C:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA19].FilePath = filename;
			return;
			IL_555:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA20].FilePath = filename;
			return;
			IL_56E:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA21].FilePath = filename;
			return;
			IL_587:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA22].FilePath = filename;
			return;
			IL_5A0:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA23].FilePath = filename;
			return;
			IL_5B9:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA24].FilePath = filename;
			return;
			IL_5D2:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA25].FilePath = filename;
			return;
			IL_5EB:
			num = (short)19727401;
			short num3 = num;
			num = (short)1607599145;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_646:
				this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA16].FilePath = filename;
				return;
			default:
				num = (short)1408892928;
				if (num == 0)
				{
				}
				this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA26].FilePath = filename;
				return;
			}
			IL_65F:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA27].FilePath = filename;
			return;
			IL_678:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA28].FilePath = filename;
			return;
			IL_691:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA29].FilePath = filename;
			return;
			IL_6AA:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA30].FilePath = filename;
			return;
			IL_6C3:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA31].FilePath = filename;
			return;
			IL_6DC:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureA32].FilePath = filename;
			return;
			IL_6F5:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB1].FilePath = filename;
			return;
			IL_70D:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB2].FilePath = filename;
			return;
			IL_725:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB3].FilePath = filename;
			return;
			IL_73D:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB4].FilePath = filename;
			return;
			IL_756:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB5].FilePath = filename;
			return;
			IL_76F:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB6].FilePath = filename;
			return;
			IL_788:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB7].FilePath = filename;
			return;
			IL_7A1:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB8].FilePath = filename;
			return;
			IL_7BA:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB9].FilePath = filename;
			return;
			IL_7D3:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB10].FilePath = filename;
			return;
			IL_7EC:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB11].FilePath = filename;
			return;
			IL_805:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB12].FilePath = filename;
			return;
			IL_81E:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB13].FilePath = filename;
			return;
			IL_837:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB14].FilePath = filename;
			return;
			IL_850:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB15].FilePath = filename;
			return;
			IL_869:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB16].FilePath = filename;
			return;
			IL_882:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB17].FilePath = filename;
			return;
			IL_89B:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB18].FilePath = filename;
			return;
			IL_8B4:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB19].FilePath = filename;
			return;
			IL_8CD:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB20].FilePath = filename;
			return;
			IL_8E6:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB21].FilePath = filename;
			return;
			IL_8FF:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB22].FilePath = filename;
			return;
			IL_918:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB23].FilePath = filename;
			return;
			IL_931:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB24].FilePath = filename;
			return;
			IL_94A:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB25].FilePath = filename;
			return;
			IL_963:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB26].FilePath = filename;
			return;
			IL_97C:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB27].FilePath = filename;
			return;
			IL_995:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB28].FilePath = filename;
			return;
			IL_9AE:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB29].FilePath = filename;
			return;
			IL_9C7:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB30].FilePath = filename;
			return;
			IL_9E0:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB31].FilePath = filename;
			return;
			IL_9F9:
			this.VnaScpiArg.UseStdNPortsFixtureCollection[FixtureNames.FixtureB32].FilePath = filename;
			return;
			IL_A12:
			this.VnaScpiArg.PortRemapShortB1 = null;
			return;
			IL_A1F:
			this.VnaScpiArg.SetupRemap(StandardNames.StdShortB1, filename, int_4, int_5, int_6, int_7);
			return;
			IL_A34:
			this.VnaScpiArg.PortRemap2XThru = null;
			return;
			IL_A41:
			this.VnaScpiArg.PortRemapOpenB1 = null;
			return;
			IL_A4E:
			this.VnaScpiArg.PortRemap2nd2XThru = null;
			return;
			IL_A5B:
			this.VnaScpiArg.PortRemapOpenA1 = null;
			return;
			IL_A68:
			this.VnaScpiArg.SetupRemap(StandardNames.StdShortA1, filename, int_4, int_5, int_6, int_7);
			return;
			IL_A7D:
			this.VnaScpiArg.SetupRemap(StandardNames.StdOpenB1, filename, int_4, int_5, int_6, int_7);
			return;
			IL_A92:
			this.VnaScpiArg.SetupRemap(StandardNames.Std2XThru, filename, int_4, int_5, int_6, int_7);
			return;
			IL_AA7:
			this.VnaScpiArg.SetupRemap(StandardNames.StdFixturedDut, filename, int_4, int_5, int_6, int_7);
			return;
			IL_ABC:
			this.VnaScpiArg.SetupRemap(StandardNames.StdOpenA1, filename, int_4, int_5, int_6, int_7);
			return;
			IL_AD1:
			this.VnaScpiArg.PortRemapShortA1 = null;
			return;
			IL_ADE:
			this.VnaScpiArg.PortRemapFixturedDut = null;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0002F6A0 File Offset: 0x0002D8A0
		public string AFR_STANdard_LOAD_q(int stan)
		{
			short num;
			for (;;)
			{
				num = (short)552927233;
				if (num == 0)
				{
				}
				num = (short)2137260033;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_BA;
					case 2:
						num = (short)695861248;
						num = (short)371785728;
						num2 = (int)((IntPtr)num);
						continue;
					}
					switch (stan)
					{
					case 0:
						goto IL_D0;
					case 1:
						goto IL_DC;
					case 2:
						goto IL_E8;
					case 3:
						goto IL_F4;
					case 4:
						goto IL_100;
					case 5:
						goto IL_87;
					case 6:
						goto IL_129;
					default:
						num = (short)102694914;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_87:
				num = (short)1460624620;
				short num3 = num;
				num = (short)325016812;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			goto IL_10C;
			IL_BA:
			throw new Exception(string.Format("Unknown standard name, index = {0}.", stan));
			IL_D0:
			return this.VnaScpiArg.File2XThru;
			IL_DC:
			return this.VnaScpiArg.File2nd2XThru;
			IL_E8:
			return this.VnaScpiArg.FileFixturedDut;
			IL_F4:
			return this.VnaScpiArg.FileOpenA1;
			IL_100:
			return this.VnaScpiArg.FileOpenB1;
			IL_10C:
			num = (short)1663827968;
			if (num == 0)
			{
			}
			return this.VnaScpiArg.FileShortA1;
			IL_129:
			return this.VnaScpiArg.FileShortB1;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0002F7E4 File Offset: 0x0002D9E4
		public void AFR_STANdard_EDIT_IMPedance_METHod(int meth)
		{
			short num = (short)804203968;
			short num2 = num;
			num = (short)733425088;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)1299447808;
				num = (short)743374848;
				if (num == 0)
				{
				}
				num = (short)1202126850;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_CF;
					case 1:
						goto IL_B5;
					case 3:
						if (meth == 2)
						{
							num = (short)1935015936;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_C2;
					}
					if (meth == 1)
					{
						num = (short)473432065;
						num3 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1350303747;
						num3 = (int)((IntPtr)num);
					}
				}
				IL_B5:
				this.VnaScpiArg.ImMethod = ImpedanceMethod.Auto;
				return;
				IL_C2:
				this.VnaScpiArg.ImMethod = ImpedanceMethod.Default;
				return;
			}
			}
			IL_CF:
			num = (short)1836384257;
			if (num == 0)
			{
			}
			this.VnaScpiArg.ImMethod = ImpedanceMethod.User;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0002F8E0 File Offset: 0x0002DAE0
		public int AFR_STANdard_EDIT_IMPedance_METHod_q()
		{
			short num = (short)2136651570;
			short num2 = num;
			num = (short)1076672306;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)1626865664;
				num = (short)1682309120;
				if (num == 0)
				{
				}
				num = (short)2130968578;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return 2;
					case 1:
						goto IL_C9;
					case 3:
						if (this.VnaScpiArg.ImMethod == ImpedanceMethod.User)
						{
							num = (short)994312192;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return 0;
					}
					if (this.VnaScpiArg.ImMethod == ImpedanceMethod.Auto)
					{
						num = (short)1580466177;
						num3 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1220673539;
						num3 = (int)((IntPtr)num);
					}
				}
				IL_C9:
				num = (short)739311617;
				if (num == 0)
				{
				}
				return 1;
			}
			}
			return 2;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0002F9CC File Offset: 0x0002DBCC
		public void AFR_STANdard_EDIT_IMPedance(int stan, double double_5)
		{
			short num = (short)1923874819;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (stan == 5)
					{
						num = (short)1855193090;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_196;
				case 1:
					goto IL_1AC;
				case 2:
					goto IL_1B9;
				case 3:
					goto IL_120;
				case 4:
					num = (short)1109721088;
					if (stan == 3)
					{
						num = (short)781058057;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 5:
					num = (short)1916403713;
					if (num == 0)
					{
					}
					if (stan == 4)
					{
						num = (short)1525678090;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1239678976;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					if (stan == 2)
					{
						num = (short)389611527;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1981022212;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					goto IL_1C6;
				case 8:
					if (stan == 1)
					{
						num = (short)888274955;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1755250694;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
				{
					num = (short)1628574672;
					short num3 = num;
					num = (short)1588663248;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4C;
					}
					goto Block_1;
				}
				case 10:
					goto IL_1F1;
				case 11:
					goto IL_1FE;
				default:
					goto IL_120;
				}
				IL_4C:
				num = (short)1564409861;
				num2 = (int)((IntPtr)num);
				continue;
				IL_120:
				if (stan == 0)
				{
					num = (short)360185857;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1068498952;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			goto IL_1D3;
			IL_196:
			throw new Exception(string.Format("Unknown impedance profile name, index = {0}.", stan));
			IL_1AC:
			this.VnaScpiArg.ZASingleEnded = double_5;
			return;
			IL_1B9:
			this.VnaScpiArg.ZBCommonMode = double_5;
			return;
			IL_1C6:
			this.VnaScpiArg.ZADifferential = double_5;
			return;
			IL_1D3:
			num = (short)1654390784;
			if (num == 0)
			{
			}
			this.VnaScpiArg.ZBDifferential = double_5;
			return;
			IL_1F1:
			this.VnaScpiArg.ZACommonMode = double_5;
			return;
			IL_1FE:
			this.VnaScpiArg.ZBSingleEnded = double_5;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0002FBE4 File Offset: 0x0002DDE4
		public double AFR_STANdard_EDIT_IMPedance_q(int stan)
		{
			short num = (short)736236790;
			short num2 = num;
			num = (short)948180214;
			switch (num2 == num)
			{
			default:
				num = (short)2073296896;
				break;
			case true:
				break;
			}
			num = (short)1314127873;
			if (num == 0)
			{
			}
			num = (short)1957232640;
			if (num == 0)
			{
			}
			return 0.0;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0002FC58 File Offset: 0x0002DE58
		public void AFR_STANdard_EDIT_GATE(int stan, double double_5)
		{
			short num = (short)529399810;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)2081751041;
				if (num != 0)
				{
				}
				num = (short)411369472;
				switch (num2)
				{
				case 0:
				{
					num = (short)696840384;
					short num3 = num;
					num = (short)1237446848;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)2086535168;
						if (num == 0)
						{
						}
						if (stan == 1)
						{
							num = (short)206241795;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D0;
					}
					break;
				}
				case 1:
					goto IL_E6;
				case 2:
					goto IL_90;
				case 3:
					goto IL_F8;
				default:
					goto IL_90;
				}
				IL_93:
				num = (short)23461889;
				num2 = (int)((IntPtr)num);
				continue;
				IL_90:
				if (stan == 0)
				{
					goto IL_93;
				}
				num = (short)1715273728;
				num2 = (int)((IntPtr)num);
			}
			IL_D0:
			throw new Exception(string.Format("Unknown fixture name, index = {0}.", stan));
			IL_E6:
			this.VnaScpiArg.FixtureAGate = new double?(double_5);
			return;
			IL_F8:
			this.VnaScpiArg.FixtureBGate = new double?(double_5);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0002FD70 File Offset: 0x0002DF70
		public double AFR_STANdard_EDIT_GATE_q(int stan)
		{
			short num = (short)1349634423;
			short num2 = num;
			num = (short)1423952247;
			switch (num2 == num)
			{
			default:
				num = (short)727842816;
				break;
			case true:
				break;
			}
			num = (short)1477181441;
			if (num == 0)
			{
			}
			num = (short)892862464;
			if (num == 0)
			{
			}
			return this.VnaScpiArg.AFR_STANdard_EDIT_GATE_q(stan);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0002FDE8 File Offset: 0x0002DFE8
		public void AFR_STANdard_EDIT_FLENgth(int stan, double double_5)
		{
			short num = (short)1361379336;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1948188677;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					num = (short)1159790595;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					goto IL_17B;
				case 3:
					if (stan == 1)
					{
						num = (short)761397255;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_18D;
				case 4:
				{
					if (stan != 0)
					{
						num = (short)477691904;
						num = (short)1666252806;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1350820538;
					short num3 = num;
					num = (short)430629562;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_83;
					default:
						num = (short)1462566912;
						if (num == 0)
						{
						}
						num = (short)1602027522;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 5:
					if (stan != 0)
					{
						goto IL_83;
					}
					goto IL_1B9;
				case 6:
					if (stan == 1)
					{
						num = (short)1219756041;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1A3;
				case 7:
					goto IL_1B9;
				case 9:
					goto IL_1C7;
				}
				num = (short)1393819649;
				if (num == 0)
				{
				}
				if (this.VnaScpiArg.Use2XThru)
				{
					num = (short)1966866432;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)1450442756;
				num2 = (int)((IntPtr)num);
				continue;
				IL_83:
				num = (short)1328021505;
				num2 = (int)((IntPtr)num);
			}
			IL_17B:
			this.VnaScpiArg.FixtureALength = new double?(double_5);
			return;
			IL_18D:
			throw new Exception(string.Format("Unknown fixture name, index = {0}.", stan));
			IL_1A3:
			throw new Exception(string.Format("Unknown fixture name, index = {0}.", stan));
			IL_1B9:
			this.VnaScpiArg.AFR_STANdard_CALCulate_FLENgth(stan, double_5);
			return;
			IL_1C7:
			this.VnaScpiArg.FixtureBLength = new double?(double_5);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0002FFD0 File Offset: 0x0002E1D0
		public double AFR_STANdard_EDIT_FLENgth_q(int stan)
		{
			short num = (short)1804016740;
			short num2 = num;
			num = (short)65084516;
			switch (num2 == num)
			{
			default:
				num = (short)1737228288;
				break;
			case true:
				break;
			}
			num = (short)987103233;
			if (num == 0)
			{
			}
			num = (short)718405632;
			if (num == 0)
			{
			}
			return this.VnaScpiArg.AFR_STANdard_EDIT_FLENgth_q(stan);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00030048 File Offset: 0x0002E248
		public void AFR_SAVE_TYPE(int int_4)
		{
			short num = (short)1542848514;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)523297044;
					short num3 = num;
					num = (short)5431572;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)431226880;
						if (num == 0)
						{
						}
						if (int_4 == 2)
						{
							num = (short)923271171;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CC;
					}
					break;
				}
				case 1:
					goto IL_D9;
				case 2:
					goto IL_16;
				case 3:
					goto IL_E6;
				default:
					goto IL_16;
				}
				IL_23:
				num = (short)604569601;
				if (num == 0)
				{
				}
				num = (short)698875905;
				num2 = (int)((IntPtr)num);
				continue;
				IL_16:
				num = (short)499777536;
				if (int_4 == 1)
				{
					goto IL_23;
				}
				num = (short)1530003456;
				num2 = (int)((IntPtr)num);
			}
			IL_CC:
			this.VnaScpiArg.SaveFileType = DataFileTypes.TouchStone;
			return;
			IL_D9:
			this.VnaScpiArg.SaveFileType = DataFileTypes.TouchStone2;
			return;
			IL_E6:
			this.VnaScpiArg.SaveFileType = DataFileTypes.Citifile;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00030148 File Offset: 0x0002E348
		public int AFR_SAVE_TYPE_q()
		{
			short num = (short)1418199042;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)1975874027;
					short num3 = num;
					num = (short)1930523115;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1230962688;
						if (num == 0)
						{
						}
						if (this.VnaScpiArg.SaveFileType == DataFileTypes.Citifile)
						{
							num = (short)1122697219;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CF;
					}
					break;
				}
				case 1:
					return 1;
				case 2:
					goto IL_16;
				case 3:
					return 2;
				default:
					goto IL_16;
				}
				IL_2D:
				num = (short)1015349249;
				num2 = (int)((IntPtr)num);
				continue;
				IL_16:
				num = (short)1722155008;
				if (this.VnaScpiArg.SaveFileType == DataFileTypes.TouchStone2)
				{
					goto IL_2D;
				}
				num = (short)620036096;
				num2 = (int)((IntPtr)num);
			}
			IL_CF:
			num = (short)1096679425;
			if (num == 0)
			{
			}
			return 0;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0003023C File Offset: 0x0002E43C
		public void AFR_SAVE_PORTs(int int_4)
		{
			short num = (short)643039234;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)1531189999;
					short num3 = num;
					num = (short)2131237615;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1133707264;
						if (num == 0)
						{
						}
						if (int_4 == 2)
						{
							num = (short)2038693891;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BA;
					}
					break;
				}
				case 1:
					goto IL_C7;
				case 2:
					goto IL_16;
				case 3:
					goto IL_E5;
				default:
					goto IL_16;
				}
				IL_22:
				num = (short)447021057;
				num2 = (int)((IntPtr)num);
				continue;
				IL_16:
				num = (short)706412544;
				if (int_4 == 0)
				{
					goto IL_22;
				}
				num = (short)1388642304;
				num2 = (int)((IntPtr)num);
			}
			IL_BA:
			this.VnaScpiArg.SaveFilePortsOrient = FixtureFilePortOrientationOption.PNA;
			return;
			IL_C7:
			num = (short)512294913;
			if (num == 0)
			{
			}
			this.VnaScpiArg.SaveFilePortsOrient = FixtureFilePortOrientationOption.PLTS;
			return;
			IL_E5:
			this.VnaScpiArg.SaveFilePortsOrient = FixtureFilePortOrientationOption.ADS;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0003033C File Offset: 0x0002E53C
		public int AFR_SAVE_PORTs_q()
		{
			short num = (short)382730242;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)1194177287;
					short num3 = num;
					num = (short)919581447;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1039335425;
						if (num == 0)
						{
						}
						num = (short)1236402176;
						if (num == 0)
						{
						}
						if (this.VnaScpiArg.SaveFilePortsOrient == FixtureFilePortOrientationOption.ADS)
						{
							num = (short)1259012099;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return 1;
					}
					break;
				}
				case 1:
					return 0;
				case 2:
					goto IL_16;
				case 3:
					return 2;
				default:
					goto IL_16;
				}
				IL_2C:
				num = (short)1411121153;
				num2 = (int)((IntPtr)num);
				continue;
				IL_16:
				num = (short)1334444032;
				if (this.VnaScpiArg.SaveFilePortsOrient == FixtureFilePortOrientationOption.PLTS)
				{
					goto IL_2C;
				}
				num = (short)1236467712;
				num2 = (int)((IntPtr)num);
			}
			return 1;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00030430 File Offset: 0x0002E630
		public void AFR_SAVE_FILename(string string_10, string string_11)
		{
			short num = (short)1477836816;
			short num2 = num;
			num = (short)1293680656;
			switch (num2 == num)
			{
			default:
				num = (short)125632512;
				break;
			case true:
				break;
			}
			num = (short)754647041;
			if (num == 0)
			{
			}
			num = (short)219611136;
			if (num == 0)
			{
			}
			this.VnaScpiArg.FixtureAFile = string_10;
			this.VnaScpiArg.FixtureBFile = string_11;
			this.VnaScpiArg.IDN = this.theIDN;
			this.AFR_FIXTure_PREView();
			this.VnaScpiArg.SaveFixtureFiles();
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000304D4 File Offset: 0x0002E6D4
		public string AFR_SAVE_FILename_q(int fixt)
		{
			short num = (short)1937637382;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)1808832256;
					short num3 = num;
					num = (short)835163904;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_98;
					}
					goto Block_5;
				}
				case 1:
					if (fixt == 1)
					{
						num = (short)1135476736;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_16D;
				case 2:
					num = (short)717553665;
					if (num == 0)
					{
					}
					num = (short)1463287812;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_98;
				case 4:
					if (fixt == 0)
					{
						num = (short)621019143;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_3E;
				case 5:
					if (!string.IsNullOrWhiteSpace(this.VnaScpiArg.FixtureBFile))
					{
						num = (short)1327890435;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_16D;
				case 7:
					goto IL_173;
				}
				if (!string.IsNullOrWhiteSpace(this.VnaScpiArg.FixtureAFile))
				{
					num = (short)954335234;
					num2 = (int)((IntPtr)num);
					continue;
				}
				IL_3E:
				num = (short)319881221;
				num2 = (int)((IntPtr)num);
				continue;
				IL_98:
				num = (short)1743388672;
				num = (short)873725953;
				num2 = (int)((IntPtr)num);
			}
			Block_5:
			num = (short)588906496;
			if (num == 0)
			{
			}
			return this.VnaScpiArg.FixtureBFile;
			IL_16D:
			return "";
			IL_173:
			return this.VnaScpiArg.FixtureAFile;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00030660 File Offset: 0x0002E860
		public void SetIDN(string string_10)
		{
			short num = (short)1135353280;
			short num2 = num;
			num = (short)373497280;
			switch (num2 == num)
			{
			default:
				num = (short)375521280;
				break;
			case true:
				break;
			}
			num = (short)1090125825;
			if (num == 0)
			{
			}
			num = (short)698810368;
			if (num == 0)
			{
			}
			this.theIDN = string_10;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000306D0 File Offset: 0x0002E8D0
		public void SetInstalledAfrOptions(string opts)
		{
			short num = (short)600066580;
			short num2 = num;
			num = (short)1369590292;
			switch (num2 == num)
			{
			default:
				num = (short)196935680;
				break;
			case true:
				break;
			}
			num = (short)1702035457;
			if (num == 0)
			{
			}
			num = (short)1792802816;
			if (num == 0)
			{
			}
			this.theInstalledAfrOptions = opts;
			ScpiAfr.CallbackVNAOPT = new Func<string>(this.method_20);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00030754 File Offset: 0x0002E954
		public void SetInstalledAfrSupportContracts(string supportContracts)
		{
			short num = (short)43435484;
			short num2 = num;
			num = (short)1863828956;
			switch (num2 == num)
			{
			default:
				num = (short)825425920;
				break;
			case true:
				break;
			}
			num = (short)1764818944;
			if (num == 0)
			{
			}
			num = (short)1351614465;
			if (num == 0)
			{
			}
			this.theInstalledAfrSupportContracts = supportContracts;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000251 RID: 593 RVA: 0x000307C4 File Offset: 0x0002E9C4
		// (set) Token: 0x06000252 RID: 594 RVA: 0x00030834 File Offset: 0x0002EA34
		private string theInstalledAfrOptions
		{
			[CompilerGenerated]
			get
			{
				short num = (short)969382492;
				short num2 = num;
				num = (short)547330652;
				switch (num2 == num)
				{
				default:
					num = (short)1309736960;
					break;
				case true:
					break;
				}
				num = (short)96534529;
				if (num == 0)
				{
				}
				num = (short)1649737728;
				if (num == 0)
				{
				}
				return this.string_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)935336138;
				short num2 = num;
				num = (short)652155082;
				switch (num2 == num)
				{
				default:
					num = (short)495910912;
					break;
				case true:
					break;
				}
				num = (short)1742667777;
				if (num == 0)
				{
				}
				num = (short)81788928;
				if (num == 0)
				{
				}
				this.string_0 = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000253 RID: 595 RVA: 0x000308A4 File Offset: 0x0002EAA4
		// (set) Token: 0x06000254 RID: 596 RVA: 0x00030914 File Offset: 0x0002EB14
		private string theInstalledAfrSupportContracts
		{
			[CompilerGenerated]
			get
			{
				short num = (short)335712927;
				short num2 = num;
				num = (short)1585091231;
				switch (num2 == num)
				{
				default:
					num = (short)1755709440;
					break;
				case true:
					break;
				}
				num = (short)1067581440;
				if (num == 0)
				{
				}
				num = (short)1932460033;
				if (num == 0)
				{
				}
				return this.string_1;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)516779300;
				short num2 = num;
				num = (short)124611876;
				switch (num2 == num)
				{
				default:
					num = (short)994967552;
					break;
				case true:
					break;
				}
				num = (short)1160773633;
				if (num == 0)
				{
				}
				num = (short)1791623168;
				if (num == 0)
				{
				}
				this.string_1 = value;
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00030984 File Offset: 0x0002EB84
		public void AFR_FIXTure_PREView()
		{
			short num = (short)1547458611;
			short num2 = num;
			num = (short)1473534003;
			switch (num2 == num)
			{
			default:
				num = (short)184090624;
				break;
			case true:
				break;
			}
			num = (short)811335681;
			if (num == 0)
			{
			}
			num = (short)1286209536;
			if (num == 0)
			{
			}
			this.VnaScpiArg.Characterize();
		}

		// Token: 0x06000256 RID: 598 RVA: 0x000309F8 File Offset: 0x0002EBF8
		public void AFR_STANdard_DATA_IMPedance_q(int stan, int name, [In] [Out] ref float[] xyPairs)
		{
			short num = (short)864092161;
			if (num == 0)
			{
			}
			num = (short)2108162048;
			num = (short)656501313;
			short num2 = num;
			num = (short)1930390081;
			switch (num2 == num)
			{
			default:
				num = (short)2061172736;
				if (num == 0)
				{
				}
				this.VnaScpiArg.AFR_STANdard_DATA_IMPedance_q(stan, name, ref xyPairs);
				return;
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00030A70 File Offset: 0x0002EC70
		public double AFR_STANdard_DATA_IMPedance_MARKer_Y_q(int stan, int name, double double_5)
		{
			short num = (short)2096934244;
			short num2 = num;
			num = (short)932425060;
			switch (num2 == num)
			{
			default:
				num = (short)1451950080;
				break;
			case true:
				break;
			}
			num = (short)537526273;
			if (num == 0)
			{
			}
			num = (short)1467351040;
			if (num == 0)
			{
			}
			return this.VnaScpiArg.AFR_STANdard_DATA_IMPedance_MARKer_Y_q(stan, name, double_5);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00030AE8 File Offset: 0x0002ECE8
		public void AFR_FIXTure_PREView_DATA_IMPedance_q(int name, [In] [Out] ref float[] xyPairs)
		{
			short num = (short)509804545;
			if (num == 0)
			{
			}
			num = (short)1089732608;
			num = (short)20502248;
			short num2 = num;
			num = (short)1049155304;
			switch (num2 == num)
			{
			default:
				num = (short)1511063552;
				if (num == 0)
				{
				}
				this.VnaScpiArg.AFR_FIXTure_PREView_DATA_IMPedance_q(name, ref xyPairs);
				return;
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00030B60 File Offset: 0x0002ED60
		public double AFR_FIXTure_PREView_DATA_IMPedance_MARKer_Y_q(int name, double double_5)
		{
			short num = (short)1366401059;
			short num2 = num;
			num = (short)1240637475;
			switch (num2 == num)
			{
			default:
				num = (short)628490240;
				break;
			case true:
				break;
			}
			num = (short)1503264768;
			if (num == 0)
			{
			}
			num = (short)586219521;
			if (num == 0)
			{
			}
			return this.VnaScpiArg.AFR_FIXTure_PREView_DATA_IMPedance_MARKer_Y_q(name, double_5);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00030BD8 File Offset: 0x0002EDD8
		public void AFR_STANdard_MEASure(int stan, int int_4, int int_5, int int_6, int int_7)
		{
			short num = (short)503513090;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (stan > 6)
					{
						num = (short)901447683;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_E5;
				case 1:
				{
					num = (short)2104819690;
					short num3 = num;
					num = (short)47841258;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16;
					default:
						num = (short)1769603072;
						num = (short)1434845184;
						if (num == 0)
						{
						}
						num = (short)1234829312;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					goto IL_16;
				case 3:
					goto IL_CF;
				}
				IL_27:
				if (stan >= 0)
				{
					num = (short)1096548353;
					num2 = (int)((IntPtr)num);
					continue;
				}
				break;
				IL_16:
				num = (short)292159489;
				if (num == 0)
				{
					goto IL_27;
				}
				goto IL_27;
			}
			IL_CF:
			throw new Exception(string.Format("Unknown standard name, index = {0}.", stan));
			IL_E5:
			this.VnaScpiArg.AFR_STANdard_MEASure((StandardNames)stan, int_4, int_5, int_6, int_7);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00030CE0 File Offset: 0x0002EEE0
		private static FixtureNames smethod_0(int int_4, int int_5)
		{
			short num = (short)765788170;
			int num2 = (int)((IntPtr)num);
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					FixtureNames result;
					return result;
				}
				case 1:
					num = (short)1110769669;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					if (int_4 == 1)
					{
						num = (short)1107820550;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1D1;
				case 3:
				case 7:
				{
					num = (short)1667825664;
					char c;
					text = string.Format("Fixture{0}{1}", c, int_5);
					num = (short)2020737028;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 4:
				{
					num = (short)1267365430;
					short num3 = num;
					num = (short)724792886;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1F2;
					default:
					{
						num = (short)67305472;
						if (num == 0)
						{
						}
						FixtureNames result;
						if (Enum.TryParse<FixtureNames>(text, out result))
						{
							num = (short)974192640;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E1;
					}
					}
					break;
				}
				case 5:
					num = (short)1061945345;
					if (num == 0)
					{
					}
					if (int_5 > 32)
					{
						num = (short)1421082633;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1889992712;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
				{
					char c = 'B';
					num = (short)1517748231;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 8:
					if (int_4 == 0)
					{
						num = (short)603324427;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)712900610;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					goto IL_1F2;
				case 11:
				{
					char c = 'A';
					num = (short)615055363;
					num2 = (int)((IntPtr)num);
					continue;
				}
				}
				if (int_5 < 0)
				{
					goto IL_1F2;
				}
				num = (short)1397096449;
				num2 = (int)((IntPtr)num);
			}
			IL_1D1:
			throw new ArgumentException("Side number must be 0 (A) or 1 (B).", "fixtSelect");
			IL_1E1:
			throw new ArgumentException("Invalid fixture name: " + text);
			IL_1F2:
			throw new ArgumentOutOfRangeException("fixtureNum", "Fixture number must be between 0 and 32.");
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00030EF0 File Offset: 0x0002F0F0
		public NPortStandardTypes ConvertToNPortStandardType(int standardType)
		{
			if (!Enum.IsDefined(typeof(NPortStandardTypes), standardType))
			{
				short num;
				for (;;)
				{
					num = (short)1170472961;
					if (num != 0)
					{
					}
					num = (short)1289158656;
					num = (short)426707959;
					short num2 = num;
					num = (short)698485751;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				num = (short)1688797184;
				if (num == 0)
				{
				}
				throw new ArgumentOutOfRangeException("standardType", "Invalid standard type value.");
			}
			return (NPortStandardTypes)standardType;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00030F88 File Offset: 0x0002F188
		public void AFR_STANdard_NPORt_LOAD(int fixtSelect, int fixtureNum, int standardType, string fileName, int int_4, int int_5, int int_6, int int_7)
		{
			short num;
			FixtureNames fixName;
			for (;;)
			{
				NPortStandardTypes nportStandardTypes = this.ConvertToNPortStandardType(standardType);
				num = (short)2078146560;
				num = (short)1440874500;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IL_BE:
					switch (num2)
					{
					case 0:
						num = (short)1212809218;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_100;
					case 2:
						if (nportStandardTypes != NPortStandardTypes.StdShort)
						{
							num = (short)213778437;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_62;
					case 3:
						if (nportStandardTypes == NPortStandardTypes.StdOpen)
						{
							num = (short)1346895873;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13A;
					case 4:
						while (nportStandardTypes != NPortStandardTypes.StdOpen)
						{
							num = (short)530805648;
							short num3 = num;
							num = (short)238384016;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							num = (short)1826095104;
							if (num == 0)
							{
							}
							num = (short)1165557760;
							num2 = (int)((IntPtr)num);
							goto IL_BE;
						}
						goto IL_62;
					case 5:
						goto IL_12A;
					}
					break;
					IL_62:
					fixName = AutoFixtureRemoval.smethod_0(fixtSelect, fixtureNum);
					num = (short)727646211;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_100:
			num = (short)287309825;
			if (num == 0)
			{
			}
			this.VnaScpiArg.UseStdOpenShortFixtureA1B16[fixName].OpenFilePath = fileName;
			return;
			IL_12A:
			throw new ArgumentException("Only StdOpen or StdShort is supported.", "standardType");
			IL_13A:
			this.VnaScpiArg.UseStdOpenShortFixtureA1B16[fixName].ShortFilePath = fileName;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x000310E8 File Offset: 0x0002F2E8
		public string AFR_STANdard_NPORt_LOAD_q(int fixtSelect, int fixtureNum, int standardType)
		{
			FixtureNames fixName;
			for (;;)
			{
				NPortStandardTypes nportStandardTypes = this.ConvertToNPortStandardType(standardType);
				short num = (short)1576927232;
				num = (short)2084700164;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IL_CF:
					switch (num2)
					{
					case 0:
						num = (short)260177921;
						if (num == 0)
						{
						}
						num = (short)254279682;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_111;
					case 2:
						if (nportStandardTypes != NPortStandardTypes.StdShort)
						{
							num = (short)377815045;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_62;
					case 3:
						if (nportStandardTypes == NPortStandardTypes.StdOpen)
						{
							num = (short)1762197505;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_138;
					case 4:
						while (nportStandardTypes != NPortStandardTypes.StdOpen)
						{
							num = (short)107569327;
							short num3 = num;
							num = (short)1613914287;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							num = (short)1415249920;
							if (num == 0)
							{
							}
							num = (short)45547520;
							num2 = (int)((IntPtr)num);
							goto IL_CF;
						}
						goto IL_62;
					case 5:
						goto IL_128;
					}
					break;
					IL_62:
					fixName = AutoFixtureRemoval.smethod_0(fixtSelect, fixtureNum);
					num = (short)1844903939;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_111:
			return this.VnaScpiArg.UseStdOpenShortFixtureA1B16[fixName].OpenFilePath;
			IL_128:
			throw new ArgumentException("Only StdOpen or StdShort is supported.", "standardType");
			IL_138:
			return this.VnaScpiArg.UseStdOpenShortFixtureA1B16[fixName].ShortFilePath;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00031244 File Offset: 0x0002F444
		public void AFR_StANdard_NPORt_MEASure(int fixtSelect, int fixtureNum, int standardType, int int_4, int int_5, int int_6, int int_7)
		{
			short num = (short)1749090304;
			switch (num)
			{
			}
			FixtureNames fixtureNames;
			string text;
			for (;;)
			{
				NPortStandardTypes nportStandardTypes = this.ConvertToNPortStandardType(standardType);
				num = (short)2027618320;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int[] pnaTestPorts;
					int[] array2;
					switch (num2)
					{
					case 0:
						goto IL_2CC;
					case 1:
						if (int_4 == 0)
						{
							num = (short)133365767;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1132265487;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						text = this.VnaScpiArg.MeasureNPortStandard(fixtureNames, (nportStandardTypes == NPortStandardTypes.StdOpen) ? StandardTypes.StdOpen : StandardTypes.StdShort, pnaTestPorts);
						num = (short)1092288516;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					case 9:
						goto IL_68;
					case 4:
						if (nportStandardTypes == NPortStandardTypes.StdOpen)
						{
							num = (short)995819537;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2DC;
					case 5:
					{
						int[] array = new int[2];
						array[0] = 1;
						array2 = array;
						array[1] = 2;
						goto IL_183;
					}
					case 6:
						if (nportStandardTypes != NPortStandardTypes.StdShort)
						{
							num = (short)902692864;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A1;
					case 7:
						num = (short)372113420;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						num = (short)764936197;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						(array2 = new int[1])[0] = 1;
						goto IL_183;
					case 11:
						pnaTestPorts = new int[]
						{
							int_4
						};
						num = (short)1771372553;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						if (this.VnaScpiArg.FixtureInputs != SignalingModes.SingleEnded)
						{
							num = (short)1595080712;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)584646666;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						goto IL_57;
					case 14:
						num = (short)942735366;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						if (int_5 == 0)
						{
							num = (short)1594687499;
							num2 = (int)((IntPtr)num);
							continue;
						}
						pnaTestPorts = new int[]
						{
							int_4,
							int_5
						};
						num = (short)1392115712;
						num = (short)1870594061;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						if (nportStandardTypes != NPortStandardTypes.StdOpen)
						{
							num = (short)1074921486;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A1;
					case 17:
					{
						num = (short)511149262;
						short num3 = num;
						num = (short)377128142;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_57;
						}
						goto Block_2;
					}
					}
					break;
					IL_68:
					fixtureNames = AutoFixtureRemoval.smethod_0(fixtSelect, fixtureNum);
					num = (short)694419458;
					num2 = (int)((IntPtr)num);
					continue;
					IL_57:
					num = (short)844300289;
					if (num == 0)
					{
						goto IL_68;
					}
					goto IL_68;
					IL_A1:
					num = (short)602865665;
					num2 = (int)((IntPtr)num);
					continue;
					IL_183:
					pnaTestPorts = array2;
					num = (short)1918304259;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_2:
			goto IL_2F4;
			IL_2CC:
			throw new ArgumentException("Only StdOpen or StdShort is supported.", "standardType");
			IL_2DC:
			this.VnaScpiArg.UseStdOpenShortFixtureA1B16[fixtureNames].ShortFilePath = text;
			return;
			IL_2F4:
			num = (short)313131008;
			if (num == 0)
			{
			}
			this.VnaScpiArg.UseStdOpenShortFixtureA1B16[fixtureNames].OpenFilePath = text;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00031570 File Offset: 0x0002F770
		public void AFR_StANdard_NPORt_USE(int fixtSelect, int fixtureNum, int standardType, bool isOn)
		{
			FixtureNames fixName;
			for (;;)
			{
				NPortStandardTypes nportStandardTypes = this.ConvertToNPortStandardType(standardType);
				short num = (short)1373503488;
				num = (short)545259524;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IL_CF:
					switch (num2)
					{
					case 0:
						num = (short)984743938;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_111;
					case 2:
						num = (short)634716161;
						if (num == 0)
						{
						}
						if (nportStandardTypes != NPortStandardTypes.StdShort)
						{
							num = (short)1420034053;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_62;
					case 3:
						if (nportStandardTypes == NPortStandardTypes.StdOpen)
						{
							num = (short)60686337;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13A;
					case 4:
						while (nportStandardTypes != NPortStandardTypes.StdOpen)
						{
							num = (short)1353399509;
							short num3 = num;
							num = (short)4472021;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							num = (short)1915944960;
							if (num == 0)
							{
							}
							num = (short)1103888384;
							num2 = (int)((IntPtr)num);
							goto IL_CF;
						}
						goto IL_62;
					case 5:
						goto IL_12A;
					}
					break;
					IL_62:
					fixName = AutoFixtureRemoval.smethod_0(fixtSelect, fixtureNum);
					num = (short)635830275;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_111:
			this.VnaScpiArg.UseStdOpenShortFixtureA1B16[fixName].UseOpenStd = isOn;
			return;
			IL_12A:
			throw new ArgumentException("Only StdOpen or StdShort is supported.", "standardType");
			IL_13A:
			this.VnaScpiArg.UseStdOpenShortFixtureA1B16[fixName].UseShortStd = isOn;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000316D0 File Offset: 0x0002F8D0
		public bool AFR_StANdard_NPORt_USE_q(int fixtSelect, int fixtureNum, int standardType)
		{
			short num = (short)574750721;
			if (num != 0)
			{
			}
			FixtureNames fixName;
			for (;;)
			{
				num = (short)1437138944;
				NPortStandardTypes nportStandardTypes = this.ConvertToNPortStandardType(standardType);
				num = (short)1127415812;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IL_D1:
					switch (num2)
					{
					case 0:
						num = (short)785317890;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_113;
					case 2:
						if (nportStandardTypes != NPortStandardTypes.StdShort)
						{
							num = (short)238682117;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_75;
					case 3:
						if (nportStandardTypes == NPortStandardTypes.StdOpen)
						{
							num = (short)39059457;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_13A;
					case 4:
						while (nportStandardTypes != NPortStandardTypes.StdOpen)
						{
							num = (short)2100087449;
							short num3 = num;
							num = (short)969788057;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							num = (short)1226702848;
							if (num == 0)
							{
							}
							num = (short)548143104;
							num2 = (int)((IntPtr)num);
							goto IL_D1;
						}
						goto IL_75;
					case 5:
						goto IL_12A;
					}
					break;
					IL_75:
					fixName = AutoFixtureRemoval.smethod_0(fixtSelect, fixtureNum);
					num = (short)2069626883;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_113:
			return this.VnaScpiArg.UseStdOpenShortFixtureA1B16[fixName].UseOpenStd;
			IL_12A:
			throw new ArgumentException("Only StdOpen or StdShort is supported.", "standardType");
			IL_13A:
			return this.VnaScpiArg.UseStdOpenShortFixtureA1B16[fixName].UseShortStd;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00031830 File Offset: 0x0002FA30
		public string AFR_StANdard_NPORt_USE_CATalog_q()
		{
			short num = (short)1011679232;
			switch (num)
			{
			}
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				int count = this.VnaScpiArg.UseStdOpenShortFixtureA1B16.Count;
				int num2 = 0;
				num = (short)334954509;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					string text;
					switch (num3)
					{
					case 0:
						goto IL_1EC;
					case 1:
						if (this.VnaScpiArg.UseStdOpenShortFixtureA1B16[num2].UseOpenStd)
						{
							num = (short)930086926;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1121845250;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_151;
					case 3:
						if (!this.VnaScpiArg.UseStdOpenShortFixtureA1B16[num2].UseOpenStd)
						{
							num = (short)1386610693;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1EC;
					case 4:
						text += "Short";
						num = (short)346488844;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)234291209;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						if (num2 >= count)
						{
							num = (short)183435274;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1155695534;
						short num4 = num;
						num = (short)1751548846;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_151;
						default:
							num = (short)1275658241;
							if (num == 0)
							{
							}
							num = (short)658833408;
							if (num == 0)
							{
							}
							num = (short)2063335427;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
						goto IL_4D;
					case 8:
					case 12:
						goto IL_64;
					case 9:
						if (this.VnaScpiArg.UseStdOpenShortFixtureA1B16[num2].UseShortStd)
						{
							num = (short)219545600;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_82;
					case 10:
						goto IL_2E5;
					case 11:
						goto IL_82;
					case 13:
						num = (short)1713700864;
						goto IL_4D;
					case 14:
						text += "Open";
						num = (short)1869086728;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_4D:
					num = (short)522846214;
					num3 = (int)((IntPtr)num);
					continue;
					IL_64:
					list.Add(text);
					num = (short)244580363;
					num3 = (int)((IntPtr)num);
					continue;
					IL_151:
					if (this.VnaScpiArg.UseStdOpenShortFixtureA1B16[num2].UseShortStd)
					{
						num = (short)1548550148;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_64;
					IL_82:
					num2++;
					num = (short)1649737735;
					num3 = (int)((IntPtr)num);
					continue;
					IL_1EC:
					text = this.VnaScpiArg.UseStdOpenShortFixtureA1B16[num2].FixtureName.ToString();
					text = text.Replace("Fixture", "");
					num = (short)970850305;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_2E5:
			return string.Join(",", list.ToArray());
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00031B34 File Offset: 0x0002FD34
		public void AFR_SAVE_IMPedance_NORMalize(bool bool_23)
		{
			short num = (short)923074560;
			num = (short)349484724;
			short num2 = num;
			num = (short)666875572;
			switch (num2 == num)
			{
			default:
				num = (short)1584136193;
				if (num == 0)
				{
				}
				num = (short)1883373568;
				if (num == 0)
				{
				}
				this.VnaScpiArg.NormalizePortZ = bool_23;
				return;
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00031BAC File Offset: 0x0002FDAC
		public bool AFR_SAVE_IMPedance_NORMalize_q()
		{
			short num = (short)289931264;
			num = (short)47972353;
			if (num == 0)
			{
			}
			num = (short)1788274497;
			short num2 = num;
			num = (short)834660161;
			switch (num2 == num)
			{
			default:
				num = (short)2009989120;
				if (num == 0)
				{
				}
				return this.VnaScpiArg.NormalizePortZ;
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00031C20 File Offset: 0x0002FE20
		public void AFR_FIXTure_SET_SYSZ(bool bool_23)
		{
			short num = (short)1850933248;
			num = (short)589239619;
			short num2 = num;
			num = (short)391779651;
			switch (num2 == num)
			{
			default:
				num = (short)272957441;
				if (num == 0)
				{
				}
				num = (short)550895616;
				if (num == 0)
				{
				}
				this.VnaScpiArg.SetSysZ = bool_23;
				return;
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00031C98 File Offset: 0x0002FE98
		public bool AFR_FIXTure_SET_SYSZ_q()
		{
			short num = (short)1425014784;
			num = (short)149051397;
			short num2 = num;
			num = (short)1222137861;
			switch (num2 == num)
			{
			default:
				num = (short)90046464;
				if (num == 0)
				{
				}
				num = (short)1884225537;
				if (num == 0)
				{
				}
				return this.VnaScpiArg.SetSysZ;
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00031D0C File Offset: 0x0002FF0C
		public void AFR_ADVanced_MCONversion(bool bool_23)
		{
			short num = (short)405667840;
			num = (short)922025985;
			if (num == 0)
			{
			}
			num = (short)1025331288;
			short num2 = num;
			num = (short)698306648;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1599864832;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.ModeConversionOn = bool_23;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00031D98 File Offset: 0x0002FF98
		public bool AFR_ADVanced_MCONversion_q()
		{
			short num = (short)254738432;
			num = (short)2021358435;
			short num2 = num;
			num = (short)1224047459;
			switch (num2 == num)
			{
			default:
				num = (short)1807941633;
				if (num == 0)
				{
				}
				num = (short)1355612160;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.ModeConversionOn;
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00031E10 File Offset: 0x00030010
		public void AFR_ADVanced_TIME_STARt(double startTime)
		{
			short num = (short)907673600;
			num = (short)481673832;
			short num2 = num;
			num = (short)1007862376;
			switch (num2 == num)
			{
			default:
			{
				num = (short)642318337;
				if (num == 0)
				{
				}
				num = (short)167116800;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				UserSettingsTweaks tweaks = instance.Tweaks;
				tweaks.ManualStartStopTimeOn = true;
				tweaks.ManualStartTimeNs = startTime;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00031EA0 File Offset: 0x000300A0
		public double AFR_ADVanced_TIME_STARt_q()
		{
			short num = (short)1022820352;
			num = (short)98451073;
			short num2 = num;
			num = (short)2072723073;
			switch (num2 == num)
			{
			default:
				num = (short)1439301633;
				if (num == 0)
				{
				}
				num = (short)1668612096;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.ManualStartTimeNs;
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00031F18 File Offset: 0x00030118
		public void AFR_ADVanced_TIME_STOP(double stopTime)
		{
			short num = (short)655360000;
			num = (short)1299770275;
			short num2 = num;
			num = (short)205450147;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1082589185;
				if (num == 0)
				{
				}
				num = (short)1317011456;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				UserSettingsTweaks tweaks = instance.Tweaks;
				tweaks.ManualStartStopTimeOn = true;
				tweaks.ManualStopTimeNs = stopTime;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00031FA8 File Offset: 0x000301A8
		public double AFR_ADVanced_TIME_STOP_q()
		{
			short num = (short)1476132864;
			num = (short)2128281601;
			if (num == 0)
			{
			}
			num = (short)61736337;
			short num2 = num;
			num = (short)1707083153;
			switch (num2 == num)
			{
			default:
				num = (short)1716781056;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.ManualStopTimeNs;
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00032020 File Offset: 0x00030220
		public void AFR_FIXTure_USE_THRUs(bool bool_23)
		{
			short num = (short)1647247360;
			num = (short)1697316865;
			if (num == 0)
			{
			}
			num = (short)1516887013;
			short num2 = num;
			num = (short)57990117;
			switch (num2 == num)
			{
			default:
				num = (short)1890451456;
				if (num == 0)
				{
				}
				this.VnaScpiArg.Tab1UseThrus = bool_23;
				return;
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00032098 File Offset: 0x00030298
		public bool AFR_FIXTure_USE_THRUs_q()
		{
			short num = (short)1267728384;
			num = (short)1032807299;
			short num2 = num;
			num = (short)2013946755;
			switch (num2 == num)
			{
			default:
				num = (short)1843986433;
				if (num == 0)
				{
				}
				num = (short)155320320;
				if (num == 0)
				{
				}
				return this.VnaScpiArg.Tab1UseThrus;
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0003210C File Offset: 0x0003030C
		public void AFR_ADVanced_Window_Manual(bool bool_23)
		{
			short num = (short)2085552128;
			num = (short)197388328;
			short num2 = num;
			num = (short)1743317032;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1922170881;
				if (num == 0)
				{
				}
				num = (short)781778944;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.ManualWindowCoefOn = bool_23;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00032198 File Offset: 0x00030398
		public bool AFR_ADVanced_Window_Manual_q()
		{
			short num = (short)907804672;
			num = (short)742326273;
			if (num == 0)
			{
			}
			num = (short)366968460;
			short num2 = num;
			num = (short)605257356;
			switch (num2 == num)
			{
			default:
				num = (short)904265728;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.ManualWindowCoefOn;
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00032210 File Offset: 0x00030410
		public void AFR_ADVanced_WINDow_COEFficient(int int_4)
		{
			short num = (short)71565312;
			num = (short)1292061411;
			short num2 = num;
			num = (short)376457955;
			switch (num2 == num)
			{
			default:
			{
				num = (short)349831169;
				if (num == 0)
				{
				}
				num = (short)485818368;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.ManualWindowCoefIndex = int_4;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0003229C File Offset: 0x0003049C
		public int AFR_ADVanced_WINDow_COEFficient_q()
		{
			short num = (short)38338560;
			num = (short)1833170619;
			short num2 = num;
			num = (short)1782576827;
			switch (num2 == num)
			{
			default:
				num = (short)2144993280;
				if (num == 0)
				{
				}
				num = (short)821952513;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.ManualWindowCoefIndex;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00032314 File Offset: 0x00030514
		public void AFR_ADVanced_DUTGate_Manual(bool bool_23)
		{
			short num = (short)1576140800;
			num = (short)397486337;
			short num2 = num;
			num = (short)1534470401;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1433796609;
				if (num == 0)
				{
				}
				num = (short)1174732800;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.DUTFinalGate.FinalDutGating = bool_23;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x000323A4 File Offset: 0x000305A4
		public bool AFR_ADVanced_DUTGate_Manual_q()
		{
			short num = (short)1442119680;
			num = (short)272650373;
			short num2 = num;
			num = (short)118968453;
			switch (num2 == num)
			{
			default:
				num = (short)2083586049;
				if (num == 0)
				{
				}
				num = (short)406126592;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.DUTFinalGate.FinalDutGating;
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00032424 File Offset: 0x00030624
		public void AFR_ADVanced_DUTGate_COEFficient(double double_5)
		{
			short num = (short)179503104;
			num = (short)1626108298;
			short num2 = num;
			num = (short)1112961418;
			switch (num2 == num)
			{
			default:
			{
				num = (short)663224321;
				if (num == 0)
				{
				}
				num = (short)597032960;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.DUTFinalGate.FinalDutGatingCoef = (float)double_5;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x000324B4 File Offset: 0x000306B4
		public double AFR_ADVanced_DUTGate_COEFficient_q()
		{
			short num = (short)1493565440;
			num = (short)1613164488;
			short num2 = num;
			num = (short)417656776;
			switch (num2 == num)
			{
			default:
				num = (short)1907556352;
				if (num == 0)
				{
				}
				num = (short)2113667073;
				if (num == 0)
				{
				}
				return (double)UserSettings.Instance.Tweaks.DUTFinalGate.FinalDutGatingCoef;
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00032534 File Offset: 0x00030734
		public void AFR_ADVanced_DUTGate_REFLection_Manual(bool bool_23)
		{
			short num = (short)1701576704;
			num = (short)1626068365;
			short num2 = num;
			num = (short)623498637;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1234698241;
				if (num == 0)
				{
				}
				num = (short)826540032;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.DUTFinalGate.FinalDutGatingOnlyRL = bool_23;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x000325C4 File Offset: 0x000307C4
		public bool AFR_ADVanced_DUTGate_REFLection_Manual_q()
		{
			short num = (short)341573632;
			num = (short)337530096;
			short num2 = num;
			num = (short)611142896;
			switch (num2 == num)
			{
			default:
				num = (short)847446017;
				if (num == 0)
				{
				}
				num = (short)51445760;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.DUTFinalGate.FinalDutGatingOnlyRL;
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00032644 File Offset: 0x00030844
		public void AFR_ADVanced_RESet()
		{
			short num = (short)41549824;
			num = (short)550594155;
			short num2 = num;
			num = (short)1072260715;
			switch (num2 == num)
			{
			default:
			{
				num = (short)155123712;
				if (num == 0)
				{
				}
				num = (short)735772673;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.TwoPortsCharacterization.Reset();
				instance.Tweaks.OnePortCharacterization.Reset();
				instance.Tweaks.ResetMeasuredFixtureZ0Iteration();
				instance.Tweaks.ResetTimeDomainSettings();
				instance.Tweaks.ResetModeConversion();
				instance.Misc.Reset();
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00032710 File Offset: 0x00030910
		public void AFR_ADVanced_DUTGate_DOMain(int domain)
		{
			short num = (short)1467875328;
			num = (short)175586830;
			short num2 = num;
			num = (short)531119630;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1685061633;
				if (num == 0)
				{
				}
				num = (short)1540489216;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.DUTFinalGate.FinalDutGatingDomainIndex = domain;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x000327A0 File Offset: 0x000309A0
		public int AFR_ADVanced_DUTGate_DOMain_q()
		{
			int result;
			for (;;)
			{
				short num = (short)243531777;
				if (num != 0)
				{
				}
				result = 0;
				num = (short)746192898;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return result;
					case 1:
						result = 1;
						num = (short)581632000;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (UserSettings.Instance.Tweaks.DUTFinalGate.FinalDutGatingDomainIndex == 1)
						{
							num = (short)816337052;
							short num3 = num;
							num = (short)946032796;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							case 1:
								break;
							default:
								num = (short)673382400;
								break;
							}
							num = (short)856686592;
							if (num == 0)
							{
							}
							num = (short)1729363969;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00032884 File Offset: 0x00030A84
		public void AFR_ADVanced_DUTGate_ILFitting_MANual(bool bool_23)
		{
			short num = (short)1568407552;
			num = (short)1810286988;
			short num2 = num;
			num = (short)119392652;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1598095361;
				if (num == 0)
				{
				}
				num = (short)518455296;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.DUTFinalGate.FinalDutILFitting = bool_23;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00032914 File Offset: 0x00030B14
		public bool AFR_ADVanced_DUTGate_ILFitting_MANual_q()
		{
			short num = (short)310575104;
			num = (short)2115792004;
			short num2 = num;
			num = (short)1878682756;
			switch (num2 == num)
			{
			default:
				num = (short)527040513;
				if (num == 0)
				{
				}
				num = (short)69074944;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.DUTFinalGate.FinalDutILFitting;
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00032994 File Offset: 0x00030B94
		public void AFR_ADVanced_FIXTure_IMPedance_FTUNe_STATe(bool bool_23)
		{
			short num = (short)1203961856;
			num = (short)1320161388;
			short num2 = num;
			num = (short)458887276;
			switch (num2 == num)
			{
			default:
			{
				num = (short)728301569;
				if (num == 0)
				{
				}
				num = (short)1165164544;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.IsFineTuningEnabled = bool_23;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00032A20 File Offset: 0x00030C20
		public bool AFR_ADVanced_FIXTure_IMPedance_FTUNe_STATe_q()
		{
			short num = (short)1416691712;
			num = (short)453275012;
			short num2 = num;
			num = (short)1532784004;
			switch (num2 == num)
			{
			default:
				num = (short)135725057;
				if (num == 0)
				{
				}
				num = (short)1729626112;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.IsFineTuningEnabled;
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00032A98 File Offset: 0x00030C98
		public void AFR_ADVanced_AUTO_ITERate_METHod_CHECk(bool bool_23)
		{
			short num = (short)1984823296;
			num = (short)298324284;
			short num2 = num;
			num = (short)530190652;
			switch (num2 == num)
			{
			default:
			{
				num = (short)600965121;
				if (num == 0)
				{
				}
				num = (short)2120744960;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.MeasuredFixtureZ0IsAutoIteration = bool_23;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00032B24 File Offset: 0x00030D24
		public bool AFR_ADVanced_AUTO_ITERate_METHod_CHECk_q()
		{
			short num = (short)792985600;
			num = (short)1534629409;
			short num2 = num;
			num = (short)310679073;
			switch (num2 == num)
			{
			default:
				num = (short)248512513;
				if (num == 0)
				{
				}
				num = (short)952303616;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.MeasuredFixtureZ0IsAutoIteration;
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00032B9C File Offset: 0x00030D9C
		public void AFR_ADVanced_AUTO_ITERate_REFZ_SET(bool bool_23)
		{
			short num = (short)2029322240;
			num = (short)679179826;
			short num2 = num;
			num = (short)1634498098;
			switch (num2 == num)
			{
			default:
			{
				num = (short)384892928;
				if (num == 0)
				{
				}
				num = (short)398589953;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.AutoIterateIfRefZ0Set = bool_23;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00032C28 File Offset: 0x00030E28
		public bool AFR_ADVanced_AUTO_ITERate_REFZ_SET_q()
		{
			short num = (short)548143104;
			num = (short)441660790;
			short num2 = num;
			num = (short)1420965238;
			switch (num2 == num)
			{
			default:
				num = (short)747700225;
				if (num == 0)
				{
				}
				num = (short)90570752;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.AutoIterateIfRefZ0Set;
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00032CA0 File Offset: 0x00030EA0
		public string AFR_ADVanced_VERSion()
		{
			short num = (short)437518336;
			num = (short)1903165441;
			if (num == 0)
			{
			}
			num = (short)1528763217;
			short num2 = num;
			num = (short)238818129;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1479081984;
				if (num == 0)
				{
				}
				if (this.IsRunningOnPNA)
				{
					return Assembly.GetExecutingAssembly().GetName().Version.ToString();
				}
				break;
			}
			return UserSettings.AFRVersion;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00032D2C File Offset: 0x00030F2C
		public void AFR_ADVanced_REFLection_GATing_MODE(int mode)
		{
			short num = (short)290979840;
			UserSettings instance;
			for (;;)
			{
				instance = UserSettings.Instance;
				UserSettingsTweaks tweaks = instance.Tweaks;
				num = (short)2088239105;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)817325835;
					short num3 = num;
					num = (short)1902077707;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_156;
					}
					num = (short)271974400;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
					case 2:
					case 4:
						goto IL_156;
					case 1:
						switch (mode)
						{
						case 0:
							tweaks.OnePortCharacterization.Gating.Mode = OnePortAfrGatingPositionMode.normal;
							num = (short)2014511108;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							tweaks.OnePortCharacterization.Gating.Mode = OnePortAfrGatingPositionMode.minimum;
							num = (short)1421148162;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							tweaks.OnePortCharacterization.Gating.Mode = OnePortAfrGatingPositionMode.custom;
							num = (short)740884480;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1382088709;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 3:
						goto IL_13A;
					case 5:
						num = (short)1051852803;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			IL_13A:
			num = (short)1848967169;
			if (num == 0)
			{
			}
			throw new Exception("The input parameter is invalid.");
			IL_156:
			instance.Flush();
			UserSettings.Instance.SyncAdvSettings();
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00032EA0 File Offset: 0x000310A0
		public int AFR_ADVanced_REFLection_GATing_MODE_q()
		{
			short num = (short)349241344;
			for (;;)
			{
				OnePortAfrGatingPositionMode mode = UserSettings.Instance.Tweaks.OnePortCharacterization.Gating.Mode;
				num = (short)831520770;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return 1;
					case 1:
					{
						num = (short)170524673;
						if (num == 0)
						{
						}
						num = (short)980443858;
						short num3 = num;
						num = (short)1810522834;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return 0;
						default:
							num = (short)1585250304;
							if (num == 0)
							{
							}
							num = (short)1397030912;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						switch (mode)
						{
						case OnePortAfrGatingPositionMode.normal:
							return 0;
						case OnePortAfrGatingPositionMode.minimum:
							return 1;
						case OnePortAfrGatingPositionMode.custom:
							return 2;
						default:
							num = (short)1402339329;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					break;
				}
			}
			return 1;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00032F8C File Offset: 0x0003118C
		public void AFR_ADVanced_REFLection_GATing_MODE_MINinum_NVALue(double nval)
		{
			short num = (short)38666240;
			num = (short)366456985;
			short num2 = num;
			num = (short)647868569;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1853227009;
				if (num == 0)
				{
				}
				num = (short)1356988416;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.OnePortCharacterization.Gating.N = nval;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00033020 File Offset: 0x00031220
		public double AFR_ADVanced_REFLection_GATing_MODE_MINinum_NVALue_q()
		{
			short num = (short)992542720;
			num = (short)1011237463;
			short num2 = num;
			num = (short)1089225303;
			switch (num2 == num)
			{
			default:
				num = (short)1142226945;
				if (num == 0)
				{
				}
				num = (short)1763901440;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.OnePortCharacterization.Gating.N;
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x000330A4 File Offset: 0x000312A4
		public void AFR_ADVanced_REFLection_GATing_MODE_CUSTom_POSition(int posNum, double double_5)
		{
			short num = (short)1426784256;
			num = (short)408668273;
			short num2 = num;
			num = (short)1253427313;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)190185472;
				if (num == 0)
				{
				}
				num = (short)1588199425;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)946274305;
					if (num != 0)
					{
					}
					switch (num3)
					{
					case 0:
						goto IL_108;
					default:
						if (posNum > 0)
						{
							num = (short)921960453;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 2:
						break;
					case 3:
						if (posNum >= 3)
						{
							num = (short)1927479298;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1305018368;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_FD;
					case 5:
						num = (short)237174787;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1708261380;
					num3 = (int)((IntPtr)num);
				}
				IL_FD:
				throw new Exception("Invalid position number encountered.");
			}
			}
			IL_108:
			UserSettings instance = UserSettings.Instance;
			UserSettingsTweaks tweaks = instance.Tweaks;
			if (posNum == 1)
			{
				tweaks.OnePortCharacterization.Gating.Position1 = double_5;
			}
			else if (posNum == 2)
			{
				tweaks.OnePortCharacterization.Gating.Position2 = double_5;
			}
			instance.Flush();
			UserSettings.Instance.SyncAdvSettings();
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00033200 File Offset: 0x00031400
		public double AFR_ADVanced_REFLection_GATing_MODE_CUSTom_POSition_q(int posNum)
		{
			short num = (short)676140859;
			short num2 = num;
			num = (short)1110054715;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_E5:
				num = (short)925237248;
				num3 = (int)((IntPtr)num);
				break;
			case 1:
				goto IL_3A;
			default:
				num = (short)2046427136;
				goto IL_3A;
			}
			for (;;)
			{
				IL_C5:
				switch (num3)
				{
				case 0:
					if (posNum == 1)
					{
						num = (short)1204813828;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_F8;
				case 2:
					goto IL_112;
				case 3:
					if (posNum >= 3)
					{
						num = (short)496893954;
						num3 = (int)((IntPtr)num);
						continue;
					}
					goto IL_E5;
				case 4:
					goto IL_11D;
				case 5:
					num = (short)400949251;
					num3 = (int)((IntPtr)num);
					continue;
				}
				if (posNum <= 0)
				{
					goto IL_112;
				}
				num = (short)1893793797;
				num3 = (int)((IntPtr)num);
			}
			IL_F8:
			return UserSettings.Instance.Tweaks.OnePortCharacterization.Gating.Position2;
			IL_112:
			throw new Exception("Invalid position number encountered.");
			IL_11D:
			return UserSettings.Instance.Tweaks.OnePortCharacterization.Gating.Position1;
			IL_3A:
			num = (short)2064252929;
			if (num == 0)
			{
			}
			num = (short)536870912;
			if (num == 0)
			{
			}
			num = (short)839319553;
			num3 = (int)((IntPtr)num);
			goto IL_C5;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00033344 File Offset: 0x00031544
		public void AFR_ADVanced_REFLection_GATing_SPIKe_TOLerance(double double_5)
		{
			short num = (short)1277820928;
			num = (short)1452911292;
			short num2 = num;
			num = (short)1231661756;
			switch (num2 == num)
			{
			default:
			{
				num = (short)16842753;
				if (num == 0)
				{
				}
				num = (short)1509031936;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.OnePortCharacterization.SpikeTolerantParameter = double_5;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x000333D4 File Offset: 0x000315D4
		public double AFR_ADVanced_REFLection_GATing_SPIKe_TOLerance_q()
		{
			short num = (short)478674944;
			num = (short)1138694577;
			short num2 = num;
			num = (short)1339693489;
			switch (num2 == num)
			{
			default:
				num = (short)663289856;
				if (num == 0)
				{
				}
				num = (short)989003777;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.OnePortCharacterization.SpikeTolerantParameter;
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00033454 File Offset: 0x00031654
		public void AFR_ADVanced_REFLection_ILFitting_LOW_STARt(double start)
		{
			short num = (short)795279360;
			num = (short)1506311838;
			short num2 = num;
			num = (short)1246133918;
			switch (num2 == num)
			{
			default:
			{
				num = (short)375455745;
				if (num == 0)
				{
				}
				num = (short)1188823040;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.OnePortCharacterization.ILFitting.LowFreqs.Begin = start;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x000334EC File Offset: 0x000316EC
		public double AFR_ADVanced_REFLection_ILFitting_LOW_STARt_q()
		{
			short num = (short)2038562816;
			num = (short)652584914;
			short num2 = num;
			num = (short)137734098;
			switch (num2 == num)
			{
			default:
				num = (short)705298433;
				if (num == 0)
				{
				}
				num = (short)396886016;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.OnePortCharacterization.ILFitting.LowFreqs.Begin;
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00033574 File Offset: 0x00031774
		public void AFR_ADVanced_REFLection_ILFitting_LOW_STOP(double stop)
		{
			short num = (short)1947729920;
			num = (short)1584921346;
			short num2 = num;
			num = (short)575601410;
			switch (num2 == num)
			{
			default:
			{
				num = (short)428670976;
				if (num == 0)
				{
				}
				num = (short)1361707009;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.OnePortCharacterization.ILFitting.LowFreqs.End = stop;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0003360C File Offset: 0x0003180C
		public double AFR_ADVanced_REFLection_ILFitting_LOW_STOP_q()
		{
			short num = (short)969539584;
			num = (short)133643424;
			short num2 = num;
			num = (short)1902066848;
			switch (num2 == num)
			{
			default:
				num = (short)1178140673;
				if (num == 0)
				{
				}
				num = (short)581828608;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.OnePortCharacterization.ILFitting.LowFreqs.End;
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00033694 File Offset: 0x00031894
		public void AFR_ADVanced_REFLection_ILFitting_LOW_MPOint(double mpoint)
		{
			short num = (short)174784512;
			num = (short)1650661313;
			short num2 = num;
			num = (short)615192513;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1719271425;
				if (num == 0)
				{
				}
				num = (short)1976303616;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.OnePortCharacterization.ILFitting.LowFreqs.MergePoint = mpoint;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0003372C File Offset: 0x0003192C
		public double AFR_ADVanced_REFLection_ILFitting_LOW_MPOint_q()
		{
			short num = (short)811073536;
			num = (short)921499561;
			short num2 = num;
			num = (short)925235113;
			switch (num2 == num)
			{
			default:
				num = (short)1449656321;
				if (num == 0)
				{
				}
				num = (short)631046144;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.OnePortCharacterization.ILFitting.LowFreqs.MergePoint;
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000337B4 File Offset: 0x000319B4
		public void AFR_ADVanced_REFLection_ILFitting_LOW_MSPan(double mspan)
		{
			short num = (short)1435697152;
			num = (short)1397161985;
			if (num == 0)
			{
			}
			num = (short)351125779;
			short num2 = num;
			num = (short)589938963;
			switch (num2 == num)
			{
			default:
			{
				num = (short)140836864;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.OnePortCharacterization.ILFitting.LowFreqs.MergeSpan = mspan;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0003384C File Offset: 0x00031A4C
		public double AFR_ADVanced_REFLection_ILFitting_LOW_MSPan_q()
		{
			short num = (short)1897136128;
			num = (short)1860960257;
			if (num == 0)
			{
			}
			num = (short)1346600148;
			short num2 = num;
			num = (short)348880084;
			switch (num2 == num)
			{
			default:
				num = (short)1016004608;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.OnePortCharacterization.ILFitting.LowFreqs.MergeSpan;
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x000338D4 File Offset: 0x00031AD4
		public void AFR_ADVanced_REFLection_ILFitting_HIGH_STARt(double start)
		{
			short num = (short)698810368;
			num = (short)174536621;
			short num2 = num;
			num = (short)981546925;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1679294464;
				if (num == 0)
				{
				}
				num = (short)845348865;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.OnePortCharacterization.ILFitting.HighFreqs.Begin = start;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0003396C File Offset: 0x00031B6C
		public double AFR_ADVanced_REFLection_ILFitting_HIGH_STARt_q()
		{
			short num = (short)1931935744;
			num = (short)2112880641;
			if (num == 0)
			{
			}
			num = (short)1150497864;
			short num2 = num;
			num = (short)897070152;
			switch (num2 == num)
			{
			default:
				num = (short)1242759168;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.OnePortCharacterization.ILFitting.HighFreqs.Begin;
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x000339F4 File Offset: 0x00031BF4
		public void AFR_ADVanced_REFLection_ILFitting_HIGH_STOP(double stop)
		{
			short num = (short)791019520;
			num = (short)1749338955;
			short num2 = num;
			num = (short)503368523;
			switch (num2 == num)
			{
			default:
			{
				num = (short)453574657;
				if (num == 0)
				{
				}
				num = (short)1398210560;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.OnePortCharacterization.ILFitting.HighFreqs.End = stop;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00033A8C File Offset: 0x00031C8C
		public double AFR_ADVanced_REFLection_ILFitting_HIGH_STOP_q()
		{
			short num = (short)1407320064;
			num = (short)1599265489;
			short num2 = num;
			num = (short)936499921;
			switch (num2 == num)
			{
			default:
				num = (short)1683292161;
				if (num == 0)
				{
				}
				num = (short)2111766528;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.OnePortCharacterization.ILFitting.HighFreqs.End;
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00033B14 File Offset: 0x00031D14
		public void AFR_ADVanced_REFLection_ILFitting_HIGH_MPOint(double mpoint)
		{
			short num = (short)350683136;
			num = (short)65973792;
			short num2 = num;
			num = (short)799387168;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1269628928;
				if (num == 0)
				{
				}
				num = (short)680001537;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.OnePortCharacterization.ILFitting.HighFreqs.MergePoint = mpoint;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00033BAC File Offset: 0x00031DAC
		public double AFR_ADVanced_REFLection_ILFitting_HIGH_MPOint_q()
		{
			short num = (short)48889856;
			num = (short)1278306756;
			short num2 = num;
			num = (short)517106116;
			switch (num2 == num)
			{
			default:
				num = (short)1519058945;
				if (num == 0)
				{
				}
				num = (short)1001455616;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.OnePortCharacterization.ILFitting.HighFreqs.MergePoint;
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00033C34 File Offset: 0x00031E34
		public void AFR_ADVanced_REFLection_ILFitting_HIGH_MSPan(double mspan)
		{
			short num = (short)1039597568;
			num = (short)495878357;
			short num2 = num;
			num = (short)493584597;
			switch (num2 == num)
			{
			default:
			{
				num = (short)473759745;
				if (num == 0)
				{
				}
				num = (short)1192034304;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.OnePortCharacterization.ILFitting.HighFreqs.MergeSpan = mspan;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00033CCC File Offset: 0x00031ECC
		public double AFR_ADVanced_REFLection_ILFitting_HIGH_MSPan_q()
		{
			short num = (short)490078208;
			num = (short)971112449;
			if (num == 0)
			{
			}
			num = (short)595515188;
			short num2 = num;
			num = (short)1839060788;
			switch (num2 == num)
			{
			default:
				num = (short)1573584896;
				if (num == 0)
				{
				}
				return UserSettings.Instance.Tweaks.OnePortCharacterization.ILFitting.HighFreqs.MergeSpan;
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00033D54 File Offset: 0x00031F54
		public void AFR_ADVanced_THRU_GATE_ALGorithm(int int_4)
		{
			short num = (short)1279918080;
			num = (short)201262952;
			short num2 = num;
			num = (short)112723816;
			switch (num2 == num)
			{
			default:
			{
				num = (short)1631453184;
				if (num == 0)
				{
				}
				num = (short)1558708225;
				if (num == 0)
				{
				}
				UserSettings instance = UserSettings.Instance;
				instance.Tweaks.TwoPortsCharacterization.GateAlgorithm = (GatingAlgorithm)int_4;
				instance.Flush();
				UserSettings.Instance.SyncAdvSettings();
				return;
			}
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00033DE4 File Offset: 0x00031FE4
		public int AFR_ADVanced_THRU_GATE_ALGorithm_q()
		{
			int result;
			for (;;)
			{
				result = 0;
				short num = (short)1338441730;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return result;
					case 1:
						result = 1;
						num = (short)995360768;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						if (UserSettings.Instance.Tweaks.TwoPortsCharacterization.GateAlgorithm != GatingAlgorithm.const_1)
						{
							return result;
						}
						num = (short)1323337420;
						short num3 = num;
						num = (short)1587316428;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							num = (short)4653056;
							num = (short)1338179584;
							if (num == 0)
							{
							}
							num = (short)2099642369;
							if (num == 0)
							{
							}
							num = (short)1998651393;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00033EBC File Offset: 0x000320BC
		private ScpiAfr VnaScpiArg
		{
			get
			{
				for (;;)
				{
					IL_00:
					short num = (short)189464576;
					num = (short)238616578;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_C8;
						case 1:
							this.scpiAfr_0 = new ScpiAfr();
							this.scpiAfr_0.Init();
							num = (short)2752512;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						{
							num = (short)1895829215;
							short num3 = num;
							num = (short)1184173791;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)214171649;
								if (num == 0)
								{
								}
								num = (short)1109327872;
								if (num == 0)
								{
								}
								break;
							}
							break;
						}
						}
						if (this.scpiAfr_0 != null)
						{
							goto IL_C8;
						}
						num = (short)586612737;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_C8:
				return this.scpiAfr_0;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00033F98 File Offset: 0x00032198
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x00034008 File Offset: 0x00032208
		public WizardWindow MainWnd
		{
			[CompilerGenerated]
			get
			{
				short num = (short)450035712;
				num = (short)1247851004;
				short num2 = num;
				num = (short)1707323900;
				switch (num2 == num)
				{
				default:
					num = (short)187432961;
					if (num == 0)
					{
					}
					num = (short)2085748736;
					if (num == 0)
					{
					}
					return this.wizardWindow_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)111804416;
				num = (short)1217450237;
				short num2 = num;
				num = (short)1476972797;
				switch (num2 == num)
				{
				default:
					num = (short)1411317761;
					if (num == 0)
					{
					}
					num = (short)1234173952;
					if (num == 0)
					{
					}
					this.wizardWindow_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00034078 File Offset: 0x00032278
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x000340E8 File Offset: 0x000322E8
		public long OwnerHWnd
		{
			[CompilerGenerated]
			get
			{
				short num = (short)632225792;
				num = (short)1543232103;
				short num2 = num;
				num = (short)1330764391;
				switch (num2 == num)
				{
				default:
					num = (short)975568896;
					if (num == 0)
					{
					}
					num = (short)1021837313;
					if (num == 0)
					{
					}
					return this.long_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)821559296;
				num = (short)242249583;
				short num2 = num;
				num = (short)1026846575;
				switch (num2 == num)
				{
				default:
					num = (short)1198194688;
					if (num == 0)
					{
					}
					num = (short)1188954113;
					if (num == 0)
					{
					}
					this.long_0 = value;
					return;
				}
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060002A4 RID: 676 RVA: 0x00034158 File Offset: 0x00032358
		// (remove) Token: 0x060002A5 RID: 677 RVA: 0x00034238 File Offset: 0x00032438
		public event Action Exited
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					Action action = this.action_0;
					short num = (short)1285685250;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						Action action2;
						switch (num2)
						{
						case 0:
							return;
						case 1:
							if (action == action2)
							{
								num = (short)226426880;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_17;
						case 2:
							num = (short)1042415617;
							if (num == 0)
							{
								goto IL_17;
							}
							goto IL_17;
						}
						break;
						IL_17:
						num = 26034;
						short num3 = num;
						num = (short)482895282;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						case 1:
							break;
						default:
							num = (short)899940352;
							break;
						}
						num = (short)161611776;
						if (num == 0)
						{
						}
						action2 = action;
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
						num = (short)1640693761;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				for (;;)
				{
					Action action = this.action_0;
					short num = (short)1975582722;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						Action action2;
						switch (num2)
						{
						case 0:
							return;
						case 1:
							if (action == action2)
							{
								num = (short)1391722496;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_17;
						case 2:
							num = (short)433389569;
							if (num == 0)
							{
								goto IL_17;
							}
							goto IL_17;
						}
						break;
						IL_17:
						num = (short)1359097356;
						short num3 = num;
						num = (short)165883404;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						case 1:
							break;
						default:
							num = (short)643170304;
							break;
						}
						num = (short)122028032;
						if (num == 0)
						{
						}
						action2 = action;
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
						num = (short)996999169;
						num2 = (int)((IntPtr)num);
					}
				}
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00034318 File Offset: 0x00032518
		public void Exit()
		{
			short num;
			try
			{
				num = (short)497931478;
				short num2 = num;
				num = (short)1089656022;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_131:
					if (this.action_0 == null)
					{
						goto IL_58;
					}
					num = (short)1214447621;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)30015488;
					if (num == 0)
					{
					}
					num = (short)1632501761;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					IL_FA:
					switch (num3)
					{
					case 0:
						goto IL_131;
					case 1:
						goto IL_E1;
					case 2:
					{
						bool displayAutomationErrors = this.thePna.DisplayAutomationErrors;
						this.thePna.DisplayAutomationErrors = false;
						this.thePna.ResumeAllChannels();
						this.thePna.DisplayAutomationErrors = displayAutomationErrors;
						num = (short)1193082884;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						goto IL_13E;
					case 4:
						break;
					case 5:
						this.action_0();
						num = (short)649330694;
						num3 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_58;
					default:
						goto IL_E1;
					}
					IL_8C:
					num = (short)931856384;
					num3 = (int)((IntPtr)num);
					continue;
					IL_E1:
					if (this.thePna == null)
					{
						goto IL_8C;
					}
					num = (short)529334274;
					num3 = (int)((IntPtr)num);
				}
				IL_13E:
				goto IL_15C;
				IL_58:
				num = (short)592510979;
				num3 = (int)((IntPtr)num);
				goto IL_FA;
			}
			catch
			{
			}
			finally
			{
				num = (short)869138433;
				if (num == 0)
				{
				}
				this.MainWnd = null;
			}
			IL_15C:
			num = (short)1123090432;
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x000344C0 File Offset: 0x000326C0
		public RunningModeOption RunningMode
		{
			get
			{
				short num = (short)1918566400;
				num = (short)482875264;
				short num2 = num;
				num = (short)403117952;
				switch (num2 == num)
				{
				default:
					num = (short)87228416;
					if (num == 0)
					{
					}
					num = (short)253624321;
					if (num == 0)
					{
					}
					return AutoFixtureRemoval._runningMode;
				}
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x00034530 File Offset: 0x00032730
		public bool IsRunningOnPLTS
		{
			get
			{
				short num = (short)1557463040;
				num = (short)1203628049;
				short num2 = num;
				num = (short)996468753;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)293666816;
					if (num == 0)
					{
					}
					num = (short)1536229377;
					if (num == 0)
					{
					}
					if (this.RunningMode == RunningModeOption.OnPLTS)
					{
						return true;
					}
					break;
				}
				return false;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x000345A4 File Offset: 0x000327A4
		public bool IsRunningOnPNA
		{
			get
			{
				short num = (short)729350144;
				num = (short)1507411490;
				short num2 = num;
				num = (short)1128154658;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)794361857;
					if (num == 0)
					{
					}
					num = (short)1674772480;
					if (num == 0)
					{
					}
					if (this.RunningMode == RunningModeOption.OnPNA)
					{
						return true;
					}
					break;
				}
				return false;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0003461C File Offset: 0x0003281C
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0003468C File Offset: 0x0003288C
		public PnaSession thePna
		{
			get
			{
				short num = (short)1453588480;
				num = (short)1227744938;
				short num2 = num;
				num = (short)137094826;
				switch (num2 == num)
				{
				default:
					num = (short)1558577153;
					if (num == 0)
					{
					}
					num = (short)283836416;
					if (num == 0)
					{
					}
					return this.pnaSession_0;
				}
			}
			set
			{
				short num = (short)276103168;
				num = (short)310216723;
				short num2 = num;
				num = (short)241600531;
				switch (num2 == num)
				{
				default:
					num = (short)2041643009;
					if (num == 0)
					{
					}
					num = (short)796393472;
					if (num == 0)
					{
					}
					this.pnaSession_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002AC RID: 684 RVA: 0x000346FC File Offset: 0x000328FC
		// (set) Token: 0x060002AD RID: 685 RVA: 0x000348A0 File Offset: 0x00032AA0
		public string theIDN
		{
			get
			{
				short num = (short)426835968;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_14D;
					case 1:
						if (this.thePna != null)
						{
							num = (short)184549378;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 2:
					{
						this.string_2 = this.thePna.IDN;
						num = (short)1698650702;
						short num3 = num;
						num = (short)1828870734;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_11C;
						default:
							num = (short)1485504512;
							if (num == 0)
							{
							}
							num = (short)671809539;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						break;
					case 4:
						num = (short)539426817;
						if (num == 0)
						{
						}
						num = (short)998178823;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_18B;
					case 6:
						num = (short)554172416;
						num = (short)151781377;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (this.IsRunningOnPNA)
						{
							num = (short)738918406;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 8:
						if (!string.IsNullOrWhiteSpace(this.string_2))
						{
							num = (short)243335173;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_192;
					default:
						goto IL_14D;
					}
					IL_5A:
					num = (short)168755208;
					num2 = (int)((IntPtr)num);
					continue;
					IL_14D:
					if (!string.IsNullOrWhiteSpace(this.string_2))
					{
						goto IL_5A;
					}
					IL_11C:
					num = (short)893452292;
					num2 = (int)((IntPtr)num);
				}
				IL_18B:
				return this.string_2;
				IL_192:
				return "Keysight Technologies,N00000,MY00000000,A.00.00.00";
			}
			set
			{
				short num = (short)1057441036;
				short num2 = num;
				num = (short)1660044556;
				switch (num2 == num)
				{
				default:
					num = (short)535166976;
					if (num == 0)
					{
					}
					num = (short)695271424;
					num = (short)194183169;
					if (num == 0)
					{
					}
					this.string_2 = value;
					return;
				}
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00034910 File Offset: 0x00032B10
		public void ConnectPNA(string name)
		{
			short num = (short)1894055938;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_53;
				case 1:
					goto IL_6E;
				}
				if (this.thePna != null)
				{
					num = (short)2121072640;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)683409409;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_53:
			num = (short)1850540032;
			num = (short)1192558593;
			if (num == 0)
			{
			}
			return;
			IL_6E:
			try
			{
				num = (short)1439825925;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)111000539;
						short num3 = num;
						num = (short)749321179;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_CF;
						default:
						{
							num = (short)673644544;
							if (num == 0)
							{
							}
							PnaCom pnaCom = new PnaCom();
							pnaCom.ConnectLocal(name);
							this.thePna = pnaCom;
							num = (short)2108162049;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 1:
						goto IL_A3;
					case 2:
						goto IL_CF;
					case 3:
						num = (short)1673854978;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_175;
					}
					if (this.RunningMode != RunningModeOption.OnPLTS)
					{
						num = (short)211681283;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_A3:
					num = (short)193462276;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CF:
					if (this.RunningMode != RunningModeOption.OnPNA)
					{
						goto IL_A3;
					}
					num = (short)27459584;
					num2 = (int)((IntPtr)num);
				}
				IL_175:;
			}
			catch (Exception ex)
			{
				if (this.RunningMode == RunningModeOption.OnPNA)
				{
					throw new Exception(string.Format("Can NOT find an instrument: {0}", ex.Message));
				}
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00034AD4 File Offset: 0x00032CD4
		public void PNAConnected()
		{
			if (this.pnaSession_0 == null)
			{
				short num = (short)1965542993;
				short num2 = num;
				num = (short)255381073;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1663107073;
					if (num == 0)
					{
					}
					num = (short)1269301248;
					if (num == 0)
					{
					}
					num = (short)213254144;
					break;
				}
				return;
			}
			this.thePna.HoldAllChannels();
			this.method_3();
			this.method_4();
			this.SystemZ0 = this.thePna.SystemZ0;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00034B70 File Offset: 0x00032D70
		private string[] method_1()
		{
			short num = (short)588234392;
			short num2 = num;
			num = (short)314097304;
			switch (num2 == num)
			{
			default:
				num = (short)217055233;
				if (num == 0)
				{
				}
				num = (short)717750272;
				num = (short)1835532288;
				if (num == 0)
				{
				}
				return null;
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060002B1 RID: 689 RVA: 0x00034BDC File Offset: 0x00032DDC
		// (remove) Token: 0x060002B2 RID: 690 RVA: 0x00034CC0 File Offset: 0x00032EC0
		public event Func<string> CallbackPLTSOPT
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					Func<string> func = this.func_0;
					short num = (short)1270284290;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						Func<string> func2;
						switch (num2)
						{
						case 0:
						{
							num = (short)516440843;
							short num3 = num;
							num = (short)2013545227;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06;
							default:
								num = (short)1391067136;
								num = (short)1410859009;
								if (num == 0)
								{
								}
								num = (short)1259929600;
								if (num == 0)
								{
								}
								if (func == func2)
								{
									num = (short)366608385;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_06;
							}
							break;
						}
						case 1:
							return;
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						func2 = func;
						Func<string> value2 = (Func<string>)Delegate.Combine(func2, value);
						func = Interlocked.CompareExchange<Func<string>>(ref this.func_0, value2, func2);
						num = (short)1362690048;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				short num;
				for (;;)
				{
					Func<string> func = this.func_0;
					num = (short)330563586;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						Func<string> func2;
						switch (num2)
						{
						case 0:
						{
							num = (short)709759996;
							short num3 = num;
							num = (short)1867584508;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06;
							default:
								num = (short)681246720;
								num = (short)507838464;
								if (num == 0)
								{
								}
								if (func == func2)
								{
									num = (short)848953345;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_06;
							}
							break;
						}
						case 1:
							goto IL_C2;
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						func2 = func;
						Func<string> value2 = (Func<string>)Delegate.Remove(func2, value);
						func = Interlocked.CompareExchange<Func<string>>(ref this.func_0, value2, func2);
						num = (short)1853554688;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_C2:
				num = (short)614465537;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00034DA0 File Offset: 0x00032FA0
		public void CheckOption()
		{
			short num = (short)771817477;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1354825729;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					if (!(this.func_0() == "5AC7A044-42BF-4BFA-9988-4B35A30D58EF"))
					{
						goto IL_112;
					}
					num = (short)1738518986;
					short num3 = num;
					num = (short)1436725706;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_135;
					default:
						num = (short)1872560128;
						if (num == 0)
						{
						}
						num = (short)625737732;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					if (this.func_0 != null)
					{
						num = (short)1674051584;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_11D;
				case 3:
					num = (short)923598850;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_123;
				}
				if (this.RunningMode == RunningModeOption.OnPNA)
				{
					goto IL_135;
				}
				num = (short)1652752387;
				num2 = (int)((IntPtr)num);
			}
			IL_112:
			throw new Exception("Cannot find AFR license!");
			IL_11D:
			ScpiAfr.CheckOption();
			return;
			IL_123:
			num = (short)594477057;
			if (num == 0)
			{
			}
			return;
			IL_135:
			num = (short)1288372224;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00034EEC File Offset: 0x000330EC
		private void method_2()
		{
			short num = (short)1601008858;
			short num2 = num;
			num = (short)398882010;
			switch (num2 == num)
			{
			default:
				num = (short)1182400513;
				if (num == 0)
				{
				}
				num = (short)2064908288;
				num = (short)1418067968;
				if (num == 0)
				{
				}
				this.ChannelNumber = 0;
				this.Worker = null;
				this.method_3();
				this.method_4();
				this.method_14();
				this.ResetDeembeddingSettings();
				return;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x00034F7C File Offset: 0x0003317C
		public bool Fencing
		{
			get
			{
				short num = (short)617480197;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 2:
						goto IL_123;
					case 1:
					{
						if (this.theInstalledAfrSupportContracts.Contains("AFR Config and 2X Thru for N Port"))
						{
							goto IL_34;
						}
						num = (short)1875922776;
						short num3 = num;
						num = (short)416894808;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_123;
						default:
							num = (short)1741619200;
							if (num == 0)
							{
							}
							num = (short)2293760;
							num = (short)338821124;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						num = (short)253231105;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						this.bool_0 = true;
						num = (short)1751449600;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.IsRunningOnPNA)
					{
						num = (short)798752771;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_34:
					num = (short)1796145153;
					if (num == 0)
					{
					}
					this.bool_0 = false;
					num = (short)151191554;
					num2 = (int)((IntPtr)num);
				}
				IL_123:
				return this.bool_0;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x000350B4 File Offset: 0x000332B4
		public bool IsSingleEnded1PortAFR
		{
			get
			{
				short num = (short)575471619;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1949167791;
						short num3 = num;
						num = (short)1910239407;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1811021824;
							if (num == 0)
							{
							}
							num = (short)1791426561;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						if (this.IsSingleEnded)
						{
							num = (short)339869698;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 2:
						goto IL_C0;
					case 3:
						goto IL_16;
					default:
						goto IL_16;
					}
					IL_21:
					num = (short)637796352;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16:
					if (this.IsOnlyOneFixture)
					{
						goto IL_21;
					}
					return false;
				}
				IL_C0:
				num = (short)707723265;
				if (num == 0)
				{
				}
				num = (short)1392443392;
				return true;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x000351A0 File Offset: 0x000333A0
		public bool IsDifferential1PortAFR
		{
			get
			{
				short num = (short)1650196483;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)2018040206;
						short num3 = num;
						num = (short)289397134;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1670774784;
							if (num == 0)
							{
							}
							num = (short)1701380097;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						if (this.IsDifferential)
						{
							num = (short)1470562306;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 2:
						goto IL_D1;
					case 3:
						goto IL_16;
					default:
						goto IL_16;
					}
					IL_32:
					num = (short)458227712;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16:
					num = (short)1017184257;
					if (num == 0)
					{
					}
					if (this.IsOnlyOneFixture)
					{
						goto IL_32;
					}
					return false;
				}
				IL_D1:
				num = (short)874840064;
				return true;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0003528C File Offset: 0x0003348C
		public bool IsSingleEnded2PortAFR
		{
			get
			{
				short num = (short)1759641603;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)317940185;
						short num3 = num;
						num = (short)1502503385;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1492910081;
							if (num == 0)
							{
							}
							num = (short)1192951808;
							if (num == 0)
							{
							}
							num = (short)133234689;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						if (this.IsSingleEnded)
						{
							num = (short)2082603010;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 2:
						goto IL_D4;
					case 3:
						goto IL_16;
					default:
						goto IL_16;
					}
					IL_21:
					num = (short)1971650560;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16:
					if (!this.IsOnlyOneFixture)
					{
						goto IL_21;
					}
					return false;
				}
				IL_D4:
				num = (short)1566900224;
				return true;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0003537C File Offset: 0x0003357C
		public bool IsDifferential2PortAFR
		{
			get
			{
				short num = (short)2100559875;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1617537767;
						short num3 = num;
						num = (short)1581230823;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1640824832;
							if (num == 0)
							{
							}
							num = (short)2130313216;
							num = (short)363200513;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						if (this.IsDifferential)
						{
							num = (short)242089986;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 2:
						goto IL_C9;
					case 3:
						goto IL_16;
					default:
						goto IL_16;
					}
					IL_21:
					num = (short)1406402560;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16:
					if (!this.IsOnlyOneFixture)
					{
						goto IL_21;
					}
					return false;
				}
				IL_C9:
				num = (short)359268353;
				if (num == 0)
				{
				}
				return true;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00035468 File Offset: 0x00033668
		public int NumOfFixturePorts
		{
			get
			{
				short num = (short)1889402883;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return 2;
					case 1:
						if (this.IsDifferential)
						{
							num = (short)857604098;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return 2;
					case 2:
						goto IL_CD;
					case 3:
						num = (short)1029701633;
						if (num == 0)
						{
						}
						break;
					}
					num = (short)410671781;
					short num3 = num;
					num = (short)123230885;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return 2;
					default:
						num = (short)1898840064;
						if (num == 0)
						{
						}
						if (this.IsSingleEnded)
						{
							num = (short)10944512;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)2015035393;
							num2 = (int)((IntPtr)num);
						}
						break;
					}
				}
				return 2;
				IL_CD:
				num = (short)2030370816;
				return 4;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060002BB RID: 699 RVA: 0x00035550 File Offset: 0x00033750
		// (set) Token: 0x060002BC RID: 700 RVA: 0x000355C0 File Offset: 0x000337C0
		public SignalingModes FixInputsOption
		{
			get
			{
				short num = (short)977626416;
				short num2 = num;
				num = (short)1661691184;
				switch (num2 == num)
				{
				default:
					num = (short)1052966913;
					if (num == 0)
					{
					}
					num = (short)1399717888;
					num = (short)106299392;
					if (num == 0)
					{
					}
					return this.signalingModes_0;
				}
			}
			set
			{
				short num = (short)600244226;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						for (;;)
						{
							num = (short)301071687;
							short num3 = num;
							num = (short)1753742663;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_77;
							}
						}
						IL_77:
						num = (short)360906752;
						if (num == 0)
						{
						}
						num = (short)1766981632;
						this.WorkerChanged();
						num = (short)425394177;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_BF;
					case 2:
						num = (short)426508289;
						if (num == 0)
						{
						}
						break;
					}
					if (this.signalingModes_0 == value)
					{
						break;
					}
					num = (short)1738604544;
					num2 = (int)((IntPtr)num);
				}
				IL_BF:
				this.signalingModes_0 = value;
				this.NotifyPropertyChanged("FixInputsOption");
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060002BD RID: 701 RVA: 0x000356A0 File Offset: 0x000338A0
		public bool IsSingleEnded
		{
			get
			{
				if (this.FixInputsOption == SignalingModes.SingleEnded)
				{
					short num = (short)1077273084;
					short num2 = num;
					num = (short)1318838780;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1699217409;
						if (num == 0)
						{
						}
						num = (short)846725120;
						if (num == 0)
						{
						}
						num = (short)840695808;
						break;
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060002BE RID: 702 RVA: 0x00035714 File Offset: 0x00033914
		public bool IsDifferential
		{
			get
			{
				if (this.FixInputsOption == SignalingModes.Differential)
				{
					short num = (short)883022181;
					short num2 = num;
					num = (short)497604965;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1503199233;
						if (num == 0)
						{
						}
						num = (short)1754136576;
						if (num == 0)
						{
						}
						num = (short)1395064832;
						break;
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0003578C File Offset: 0x0003398C
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x000357FC File Offset: 0x000339FC
		public FixturesNumberOption FixturesNumber
		{
			get
			{
				short num = (short)1736325870;
				short num2 = num;
				num = (short)1036663534;
				switch (num2 == num)
				{
				default:
					num = (short)1105199105;
					if (num == 0)
					{
					}
					num = (short)475398144;
					num = (short)983629824;
					if (num == 0)
					{
					}
					return this.fixturesNumberOption_0;
				}
			}
			set
			{
				short num = (short)668401666;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						for (;;)
						{
							num = (short)1694450085;
							short num3 = num;
							num = (short)1875788197;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_66;
							}
						}
						IL_66:
						num = (short)1948254208;
						if (num == 0)
						{
						}
						this.WorkerChanged();
						num = (short)773259264;
						num = (short)465502209;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_AE;
					}
					if (this.fixturesNumberOption_0 == value)
					{
						goto IL_BF;
					}
					num = (short)2024079360;
					num2 = (int)((IntPtr)num);
				}
				IL_AE:
				num = (short)670433281;
				if (num == 0)
				{
				}
				IL_BF:
				this.fixturesNumberOption_0 = value;
				this.NotifyPropertyChanged("FixturesNumber");
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x000358DC File Offset: 0x00033ADC
		public bool IsOnlyOneFixture
		{
			get
			{
				if (this.FixturesNumber == FixturesNumberOption.FixtureA)
				{
					short num = (short)1553268737;
					if (num == 0)
					{
					}
					num = (short)318244956;
					short num2 = num;
					num = (short)970590300;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1432420352;
						if (num == 0)
						{
						}
						num = (short)972423168;
						break;
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00035950 File Offset: 0x00033B50
		public int NumOfMeasurementPorts
		{
			get
			{
				short num = (short)1093074952;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (this.FixturesNumber != FixturesNumberOption.FixtureA)
						{
							num = (short)1648099332;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1251276991;
						short num3 = num;
						num = (short)118814911;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_DC;
						default:
							num = (short)113967104;
							if (num == 0)
							{
							}
							num = (short)821100546;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						return 1;
					case 2:
						return 2;
					case 3:
						return 2;
					case 4:
						if (this.FixturesNumber == FixturesNumberOption.FixtureAB)
						{
							goto IL_DC;
						}
						goto IL_196;
					case 5:
						if (this.FixturesNumber == FixturesNumberOption.FixtureAB)
						{
							num = (short)272498691;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_19D;
					case 6:
						num = (short)485359617;
						if (num == 0)
						{
						}
						if (this.FixturesNumber == FixturesNumberOption.FixtureA)
						{
							num = (short)1505361921;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)772931589;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						return 4;
					case 8:
						num = (short)1512701952;
						break;
					case 9:
						num = (short)2028404742;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.IsSingleEnded)
					{
						num = (short)1307246601;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)336199680;
					num2 = (int)((IntPtr)num);
					continue;
					IL_DC:
					num = (short)486735879;
					num2 = (int)((IntPtr)num);
				}
				return 1;
				IL_196:
				return this.SelectedDifferentialMultiPortsMeasurements;
				IL_19D:
				return this.SelectedSingleEndedMultiPortsMeasurements;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x00035B04 File Offset: 0x00033D04
		public bool IsMultiFixturesCharacterization
		{
			get
			{
				if (this.FixturesNumber == FixturesNumberOption.FixtureA1B16)
				{
					short num = (short)1238845619;
					short num2 = num;
					num = (short)2074626227;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1318060032;
						if (num == 0)
						{
						}
						break;
					}
					num = (short)1741684736;
					num = (short)523108353;
					if (num == 0)
					{
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00035B7C File Offset: 0x00033D7C
		public FixtureNames[] GetAllMeasuringFixturesNames()
		{
			short num;
			for (;;)
			{
				FixturesNumberOption fixturesNumber = this.FixturesNumber;
				num = (short)1660026884;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (!this.IsUseStdNPortsFixture)
						{
							goto IL_FA;
						}
						num = (short)2109973559;
						short num3 = num;
						num = (short)1575396407;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_106;
						default:
							num = (short)65339392;
							if (num == 0)
							{
							}
							num = (short)1376059395;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_106;
					case 2:
						num = (short)2017984513;
						if (num == 0)
						{
						}
						num = (short)1419902977;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_115;
					case 4:
						switch (fixturesNumber)
						{
						case FixturesNumberOption.FixtureA:
							goto IL_121;
						case FixturesNumberOption.FixtureAB:
							goto IL_128;
						case FixturesNumberOption.FixtureA1B16:
							num = (short)548798464;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1879965698;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_FA:
			return this.UseStdOpenShortFixtureA1B16.GetAllFixtureNames();
			IL_106:
			num = (short)594345984;
			throw new NotImplementedException();
			IL_115:
			return this.UseStdNPortsFixtureCollection.GetAllFixtureNames();
			IL_121:
			return new FixtureNames[1];
			IL_128:
			return new FixtureNames[]
			{
				FixtureNames.FixtureA,
				FixtureNames.FixtureB
			};
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x00035CBC File Offset: 0x00033EBC
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x00035D2C File Offset: 0x00033F2C
		public int SelectedSingleEndedMultiPortsMeasurements
		{
			get
			{
				short num = (short)1042823266;
				short num2 = num;
				num = (short)304822370;
				switch (num2 == num)
				{
				default:
					num = (short)273612801;
					if (num == 0)
					{
					}
					num = (short)975175680;
					num = (short)172425216;
					if (num == 0)
					{
					}
					return this.int_1;
				}
			}
			set
			{
				short num = (short)1579024386;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						for (;;)
						{
							num = (short)715232591;
							short num3 = num;
							num = (short)710317391;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_77;
							}
						}
						IL_77:
						num = (short)252051456;
						if (num == 0)
						{
						}
						num = (short)1572536320;
						this.WorkerChanged();
						num = (short)1431699457;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_BF;
					}
					num = (short)199229441;
					if (num == 0)
					{
					}
					if (this.int_1 == value)
					{
						break;
					}
					num = (short)1601634304;
					num2 = (int)((IntPtr)num);
				}
				IL_BF:
				this.int_1 = value;
				this.NotifyPropertyChanged("SelectedSingleEndedMultiPortsMeasurements");
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x00035E0C File Offset: 0x0003400C
		public ObservableCollection<int> SupportedSingleEndedMultiPortsMeasurements
		{
			get
			{
				short num = (short)415891457;
				if (num == 0)
				{
				}
				num = (short)2085162643;
				short num2 = num;
				num = (short)1823805075;
				switch (num2 == num)
				{
				default:
					num = (short)1937375232;
					num = (short)15204352;
					if (num == 0)
					{
					}
					return this.observableCollection_0;
				}
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00035E7C File Offset: 0x0003407C
		private void method_3()
		{
			short num = (short)352649221;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				case 2:
					num = (short)898367489;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					int num3;
					if (num3 <= this.int_0)
					{
						this.SupportedSingleEndedMultiPortsMeasurements.Add(num3);
						num3 += 2;
						num = (short)485621762;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1768702699;
					short num4 = num;
					num = (short)2065056491;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_119;
					default:
						num = (short)1614807040;
						if (num == 0)
						{
						}
						num = (short)1857748996;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 3:
					return;
				case 4:
					goto IL_119;
				}
				if (this.SupportedSingleEndedMultiPortsMeasurements.Count > 0)
				{
					num = (short)781713409;
					if (num == 0)
					{
					}
					num = (short)1928986627;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					int num3 = 4;
					num = (short)125829120;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_119:
			num = (short)1436352512;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x00035FAC File Offset: 0x000341AC
		// (set) Token: 0x060002CA RID: 714 RVA: 0x0003601C File Offset: 0x0003421C
		public int SelectedDifferentialMultiPortsMeasurements
		{
			get
			{
				short num = (short)1229709353;
				short num2 = num;
				num = (short)268296233;
				switch (num2 == num)
				{
				default:
					num = (short)216793089;
					if (num == 0)
					{
					}
					num = (short)946208768;
					num = (short)1504051200;
					if (num == 0)
					{
					}
					return this.int_2;
				}
			}
			set
			{
				short num = (short)398852098;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						for (;;)
						{
							num = (short)72351745;
							if (num != 0)
							{
							}
							num = (short)167237890;
							short num3 = num;
							num = (short)639490306;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							break;
						}
						IL_7B:
						num = (short)271908864;
						if (num == 0)
						{
						}
						num = (short)1445789696;
						this.WorkerChanged();
						num = (short)1919549441;
						num2 = (int)((IntPtr)num);
						continue;
						goto IL_7B;
					case 1:
						goto IL_C3;
					}
					if (this.int_2 == value)
					{
						break;
					}
					num = (short)134807552;
					num2 = (int)((IntPtr)num);
				}
				IL_C3:
				this.int_2 = value;
				this.NotifyPropertyChanged("SelectedDifferentialMultiPortsMeasurements");
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00036100 File Offset: 0x00034300
		public ObservableCollection<int> SupportedDifferentialMultiPortsMeasurements
		{
			get
			{
				short num = (short)1069364914;
				short num2 = num;
				num = (short)263927474;
				switch (num2 == num)
				{
				default:
					num = (short)784072705;
					if (num == 0)
					{
					}
					num = (short)953614336;
					num = (short)1371537408;
					if (num == 0)
					{
					}
					return this.observableCollection_1;
				}
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00036170 File Offset: 0x00034370
		private void method_4()
		{
			short num = (short)1427767301;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				case 2:
					num = (short)1009254401;
					if (num == 0)
					{
					}
					num = (short)1300824065;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					int num3;
					if (num3 <= this.int_0)
					{
						this.SupportedDifferentialMultiPortsMeasurements.Add(num3);
						num3 += 4;
						num = (short)1439956994;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)876761347;
					short num4 = num;
					num = (short)1035358467;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_119;
					default:
						num = (short)1081147392;
						if (num == 0)
						{
						}
						num = (short)746323972;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 3:
					return;
				case 4:
					goto IL_119;
				}
				if (this.SupportedDifferentialMultiPortsMeasurements.Count > 0)
				{
					num = (short)1722155011;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					int num3 = 8;
					num = (short)808976384;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_119:
			num = (short)2128019456;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002CD RID: 717 RVA: 0x000362A0 File Offset: 0x000344A0
		// (set) Token: 0x060002CE RID: 718 RVA: 0x00036310 File Offset: 0x00034510
		public CalibrationReferenceZ0Option CalRefZ0Option
		{
			get
			{
				short num = (short)379694132;
				short num2 = num;
				num = (short)1687530548;
				switch (num2 == num)
				{
				default:
					num = (short)1960771584;
					if (num == 0)
					{
					}
					num = (short)614858752;
					num = (short)723124225;
					if (num == 0)
					{
					}
					return this.calibrationReferenceZ0Option_0;
				}
			}
			set
			{
				short num = (short)1601961986;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						for (;;)
						{
							num = (short)1813016828;
							short num3 = num;
							num = (short)154956028;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_77;
							}
						}
						IL_77:
						num = (short)1746731008;
						if (num == 0)
						{
						}
						num = (short)619184128;
						this.WorkerChanged();
						num = (short)258867201;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_BF;
					case 2:
						num = (short)1327300609;
						if (num == 0)
						{
						}
						break;
					}
					if (this.calibrationReferenceZ0Option_0 == value)
					{
						break;
					}
					num = (short)764805120;
					num2 = (int)((IntPtr)num);
				}
				IL_BF:
				this.calibrationReferenceZ0Option_0 = value;
				this.NotifyPropertyChanged("CalRefZ0Option");
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002CF RID: 719 RVA: 0x000363F0 File Offset: 0x000345F0
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x00036460 File Offset: 0x00034660
		public double SystemZ0
		{
			get
			{
				short num = (short)558405061;
				short num2 = num;
				num = (short)1605932485;
				switch (num2 == num)
				{
				default:
					num = (short)854851585;
					if (num == 0)
					{
					}
					num = (short)447348736;
					num = (short)160104448;
					if (num == 0)
					{
					}
					return this.double_0;
				}
			}
			set
			{
				short num = (short)1369961029;
				short num2 = num;
				num = (short)1691742789;
				switch (num2 == num)
				{
				default:
					num = (short)1535180801;
					if (num == 0)
					{
					}
					num = (short)91619328;
					num = (short)1530462208;
					if (num == 0)
					{
					}
					this.double_0 = value;
					this.NotifyPropertyChanged("SystemZ0");
					return;
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x000364DC File Offset: 0x000346DC
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0003654C File Offset: 0x0003474C
		public double SpecifiedZ0
		{
			get
			{
				short num = (short)457743218;
				short num2 = num;
				num = (short)1772788594;
				switch (num2 == num)
				{
				default:
					num = (short)452067329;
					if (num == 0)
					{
					}
					num = (short)279511040;
					num = (short)1363148800;
					if (num == 0)
					{
					}
					return this.double_1;
				}
			}
			set
			{
				short num = (short)1861615618;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						for (;;)
						{
							num = (short)2043855420;
							short num3 = num;
							num = (short)1771946556;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_66;
							}
						}
						IL_66:
						num = (short)2039939073;
						if (num == 0)
						{
						}
						num = (short)1285685248;
						if (num == 0)
						{
						}
						num = (short)1115226112;
						this.WorkerChanged();
						num = (short)694747137;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_BF;
					}
					if (this.double_1 == value)
					{
						break;
					}
					num = (short)497352704;
					num2 = (int)((IntPtr)num);
				}
				IL_BF:
				this.double_1 = value;
				this.NotifyPropertyChanged("SpecifiedZ0");
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0003662C File Offset: 0x0003482C
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0003669C File Offset: 0x0003489C
		public bool DoSetSystemZ0ToCalRefZ0
		{
			get
			{
				short num = (short)25728040;
				short num2 = num;
				num = (short)902337576;
				switch (num2 == num)
				{
				default:
					num = (short)1956184065;
					if (num == 0)
					{
					}
					num = (short)470745088;
					num = (short)2021851136;
					if (num == 0)
					{
					}
					return this.bool_1;
				}
			}
			set
			{
				short num = (short)1155134315;
				short num2 = num;
				num = (short)541913963;
				switch (num2 == num)
				{
				default:
					num = (short)1505165312;
					if (num == 0)
					{
					}
					num = (short)994508800;
					num = (short)660996097;
					if (num == 0)
					{
					}
					this.bool_1 = value;
					this.NotifyPropertyChanged("DoSetSystemZ0ToCalRefZ0");
					return;
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x00036718 File Offset: 0x00034918
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x00036788 File Offset: 0x00034988
		public bool CorrectMatch
		{
			get
			{
				short num = (short)846386433;
				short num2 = num;
				num = (short)945607937;
				switch (num2 == num)
				{
				default:
					num = (short)1639448577;
					if (num == 0)
					{
					}
					num = (short)1175388160;
					num = (short)2034434048;
					if (num == 0)
					{
					}
					return this.bool_2;
				}
			}
			set
			{
				short num = (short)1740898305;
				if (num == 0)
				{
				}
				num = (short)2140078082;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						for (;;)
						{
							num = (short)966433284;
							short num3 = num;
							num = (short)847616516;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_77;
							}
						}
						IL_77:
						num = (short)858980352;
						if (num == 0)
						{
						}
						num = (short)905707520;
						this.CharSettingsChanged();
						num = (short)374603777;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_BF;
					}
					if (this.bool_2 == value)
					{
						break;
					}
					num = (short)1207828480;
					num2 = (int)((IntPtr)num);
				}
				IL_BF:
				this.bool_2 = value;
				this.NotifyPropertyChanged("CorrectMatch");
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x00036868 File Offset: 0x00034A68
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x000368D8 File Offset: 0x00034AD8
		public bool CorrectLength
		{
			get
			{
				short num = (short)1173381795;
				short num2 = num;
				num = (short)1933927075;
				switch (num2 == num)
				{
				default:
					num = (short)1721499648;
					if (num == 0)
					{
					}
					num = (short)2055471104;
					num = (short)682360833;
					if (num == 0)
					{
					}
					return this.bool_3;
				}
			}
			set
			{
				short num = (short)1101725698;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)102236161;
					if (num != 0)
					{
					}
					switch (num2)
					{
					case 0:
						for (;;)
						{
							num = (short)680845390;
							short num3 = num;
							num = (short)403497038;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_5B;
							}
						}
						IL_5B:
						num = (short)1027801088;
						if (num == 0)
						{
						}
						num = (short)270204928;
						this.WorkerChanged();
						num = (short)1114177537;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_C1;
					}
					if (this.bool_3 == value)
					{
						break;
					}
					num = (short)1012596736;
					num2 = (int)((IntPtr)num);
				}
				IL_C1:
				this.bool_3 = value;
				this.NotifyPropertyChanged("CorrectLength");
				this.method_5();
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x000369C0 File Offset: 0x00034BC0
		private void method_5()
		{
			short num = (short)172884185;
			short num2 = num;
			num = (short)1326252249;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)380043264;
				if (num == 0)
				{
				}
				num = (short)558694401;
				if (num == 0)
				{
				}
				if (this.CorrectLength)
				{
					num = (short)1667563520;
					this.UseOneGroupTHRUs = false;
					return;
				}
				break;
			}
			this.UseStdOpenFixtureB = false;
			this.UseStdShortFixtureB = false;
			this.UseOneGroupTHRUs = true;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00036A50 File Offset: 0x00034C50
		// (set) Token: 0x060002DB RID: 731 RVA: 0x00036AC0 File Offset: 0x00034CC0
		public bool IsBandLimitedDevice
		{
			get
			{
				short num = (short)584125846;
				short num2 = num;
				num = (short)938478998;
				switch (num2 == num)
				{
				default:
					num = (short)862715904;
					if (num == 0)
					{
					}
					num = (short)1314979841;
					if (num == 0)
					{
					}
					num = (short)1576337408;
					return this.bool_4;
				}
			}
			set
			{
				short num = (short)1377632256;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_38;
					case 1:
						goto IL_BC;
					case 2:
						num = (short)860422144;
						break;
					default:
						goto IL_38;
					}
					IL_1F:
					this.CharSettingsChanged();
					num = (short)211681281;
					num2 = (int)((IntPtr)num);
					continue;
					IL_38:
					num = (short)636009163;
					short num3 = num;
					num = (short)898415307;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1F;
					default:
						num = (short)1899560961;
						if (num == 0)
						{
						}
						num = (short)1163001856;
						if (num == 0)
						{
						}
						if (this.bool_4 == value)
						{
							goto IL_BC;
						}
						num = (short)1041104898;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_BC:
				this.bool_4 = value;
				this.NotifyPropertyChanged("IsBandLimitedDevice");
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002DC RID: 732 RVA: 0x00036B9C File Offset: 0x00034D9C
		// (set) Token: 0x060002DD RID: 733 RVA: 0x00036C0C File Offset: 0x00034E0C
		public bool GatingOnDutMeasurement
		{
			get
			{
				short num = (short)2078069607;
				short num2 = num;
				num = (short)2141246311;
				switch (num2 == num)
				{
				default:
					num = (short)1143078913;
					if (num == 0)
					{
					}
					num = (short)1732116480;
					if (num == 0)
					{
					}
					num = (short)791805952;
					return this.bool_5;
				}
			}
			set
			{
				short num = (short)1439825920;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_49;
					case 1:
						goto IL_B9;
					case 2:
						num = (short)83820545;
						if (num == 0)
						{
						}
						num = (short)1173159936;
						break;
					default:
						goto IL_49;
					}
					IL_30:
					this.WorkerChanged();
					num = (short)1864105985;
					num2 = (int)((IntPtr)num);
					continue;
					IL_49:
					num = (short)1912237990;
					short num3 = num;
					num = (short)1637642150;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_30;
					default:
						num = (short)1608318976;
						if (num == 0)
						{
						}
						if (this.bool_5 == value)
						{
							goto IL_B9;
						}
						num = (short)1346830338;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_B9:
				this.bool_5 = value;
				this.NotifyPropertyChanged("GatingOnDutMeasurement");
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002DE RID: 734 RVA: 0x00036CE4 File Offset: 0x00034EE4
		// (set) Token: 0x060002DF RID: 735 RVA: 0x00036D54 File Offset: 0x00034F54
		public bool UseOneGroupTHRUs
		{
			get
			{
				short num = (short)492444217;
				short num2 = num;
				num = (short)765467193;
				switch (num2 == num)
				{
				default:
					num = (short)231866369;
					if (num == 0)
					{
					}
					num = (short)219283456;
					if (num == 0)
					{
					}
					num = (short)395837440;
					return this.bool_6;
				}
			}
			set
			{
				short num = (short)626327552;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_38;
					case 1:
						goto IL_BC;
					case 2:
						num = (short)1335296000;
						break;
					default:
						goto IL_38;
					}
					IL_1F:
					this.WorkerChanged();
					num = (short)723517441;
					num2 = (int)((IntPtr)num);
					continue;
					IL_38:
					num = (short)499515393;
					if (num == 0)
					{
					}
					num = (short)372311572;
					short num3 = num;
					num = (short)1675363860;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1F;
					default:
						num = (short)396099584;
						if (num == 0)
						{
						}
						if (this.bool_6 == value)
						{
							goto IL_BC;
						}
						num = (short)1253441538;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_BC:
				this.bool_6 = value;
				this.NotifyPropertyChanged("UseOneGroupTHRUs");
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00036E30 File Offset: 0x00035030
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x00036EA0 File Offset: 0x000350A0
		public bool UseStd2XThru
		{
			get
			{
				short num = (short)1098411197;
				short num2 = num;
				num = (short)34434237;
				switch (num2 == num)
				{
				default:
					num = (short)878051328;
					if (num == 0)
					{
					}
					num = (short)1244397569;
					if (num == 0)
					{
					}
					num = (short)1446248448;
					return this.bool_7;
				}
			}
			set
			{
				short num = (short)1195769856;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_49;
					case 1:
						goto IL_B9;
					case 2:
						break;
					default:
						goto IL_49;
					}
					IL_16:
					num = (short)475529216;
					num = (short)1793392641;
					if (num == 0)
					{
					}
					this.WorkerChanged();
					num = (short)149422081;
					num2 = (int)((IntPtr)num);
					continue;
					IL_49:
					num = (short)976006075;
					short num3 = num;
					num = (short)250588091;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16;
					default:
						num = (short)1579220992;
						if (num == 0)
						{
						}
						if (this.bool_7 == value)
						{
							goto IL_B9;
						}
						num = (short)1617952770;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_B9:
				this.bool_7 = value;
				this.NotifyPropertyChanged("UseStd2XThru");
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00036F78 File Offset: 0x00035178
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x00036FE8 File Offset: 0x000351E8
		public bool UseStdSecond2XThru
		{
			get
			{
				short num = (short)1928349294;
				short num2 = num;
				num = (short)1253721710;
				switch (num2 == num)
				{
				default:
					num = (short)1019215873;
					if (num == 0)
					{
					}
					num = (short)545062912;
					if (num == 0)
					{
					}
					num = (short)1973354496;
					return this.bool_8;
				}
			}
			set
			{
				short num = (short)1888157696;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_35;
					case 1:
						goto IL_A5;
					case 2:
						break;
					default:
						goto IL_35;
					}
					IL_13:
					num = (short)291831808;
					this.WorkerChanged();
					num = (short)984219649;
					num2 = (int)((IntPtr)num);
					continue;
					IL_35:
					num = (short)1310216689;
					short num3 = num;
					num = (short)1450267121;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_13;
					default:
						num = (short)1907163136;
						if (num == 0)
						{
						}
						if (this.bool_8 == value)
						{
							goto IL_A5;
						}
						num = (short)1759248386;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_A5:
				num = (short)1207828481;
				if (num == 0)
				{
				}
				this.bool_8 = value;
				this.NotifyPropertyChanged("UseStdSecond2XThru");
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x000370C0 File Offset: 0x000352C0
		public bool UseStdFixturedDut
		{
			get
			{
				short num = (short)1580793856;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_79;
					case 1:
					{
						num = (short)26017793;
						if (num == 0)
						{
						}
						num = (short)112020556;
						short num3 = num;
						num = (short)313347148;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_16;
						}
						goto Block_2;
					}
					case 2:
						return true;
					case 3:
						break;
					default:
						goto IL_79;
					}
					IL_16:
					if (this.ThruTypeBetweenLeftRightFixtures == ThruTypesBetweenFixtures.UnknownThruUseDut)
					{
						num = (short)254541826;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
					IL_79:
					num = (short)1968701440;
					if (this.GatingOnDutMeasurement)
					{
						num = (short)1122828289;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1194459139;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_2:
				num = (short)1911488512;
				if (num == 0)
				{
				}
				return true;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x000371AC File Offset: 0x000353AC
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x0003721C File Offset: 0x0003541C
		public bool UseStdOpenFixtureA
		{
			get
			{
				short num = (short)2138439681;
				if (num == 0)
				{
				}
				num = (short)1406497575;
				short num2 = num;
				num = (short)516649767;
				switch (num2 == num)
				{
				default:
					num = (short)392560640;
					if (num == 0)
					{
					}
					num = (short)102563840;
					return this.bool_9;
				}
			}
			set
			{
				short num = (short)1860567040;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1414135809;
					if (num != 0)
					{
					}
					switch (num2)
					{
					default:
					{
						num = (short)1064905242;
						short num3 = num;
						num = (short)1095445018;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)836829184;
							if (num == 0)
							{
							}
							if (this.bool_9 != value)
							{
								num = (short)309854210;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_BF;
						}
						break;
					}
					case 1:
						goto IL_BF;
					case 2:
						num = (short)647823360;
						break;
					}
					this.WorkerChanged();
					num = (short)1595670529;
					num2 = (int)((IntPtr)num);
				}
				IL_BF:
				this.bool_9 = value;
				this.NotifyPropertyChanged("UseStdOpenFixtureA");
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x000372FC File Offset: 0x000354FC
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x0003736C File Offset: 0x0003556C
		public bool UseStdShortFixtureA
		{
			get
			{
				short num = (short)1095009845;
				short num2 = num;
				num = (short)530482741;
				switch (num2 == num)
				{
				default:
					num = (short)1462697985;
					if (num == 0)
					{
					}
					num = (short)2111963136;
					if (num == 0)
					{
					}
					num = (short)1303838720;
					return this.bool_10;
				}
			}
			set
			{
				short num = (short)654114816;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_38;
					case 1:
						goto IL_BC;
					case 2:
						num = (short)739049472;
						break;
					default:
						goto IL_38;
					}
					IL_1F:
					this.WorkerChanged();
					num = (short)1970339841;
					num2 = (int)((IntPtr)num);
					continue;
					IL_38:
					num = (short)1608494524;
					short num3 = num;
					num = (short)391884220;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1F;
					default:
						num = (short)880410625;
						if (num == 0)
						{
						}
						num = (short)166133760;
						if (num == 0)
						{
						}
						if (this.bool_10 == value)
						{
							goto IL_BC;
						}
						num = (short)1390804994;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_BC:
				this.bool_10 = value;
				this.NotifyPropertyChanged("UseStdShortFixtureA");
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00037448 File Offset: 0x00035648
		// (set) Token: 0x060002EA RID: 746 RVA: 0x000374B8 File Offset: 0x000356B8
		public bool UseStdOpenFixtureB
		{
			get
			{
				short num = (short)1739851112;
				short num2 = num;
				num = (short)1215497576;
				switch (num2 == num)
				{
				default:
					num = (short)237699072;
					if (num == 0)
					{
					}
					num = (short)1749876737;
					if (num == 0)
					{
					}
					num = (short)2135818240;
					return this.bool_11;
				}
			}
			set
			{
				short num = (short)1566179328;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_49;
					case 1:
						goto IL_B9;
					case 2:
						break;
					default:
						goto IL_49;
					}
					IL_16:
					num = (short)1477246976;
					num = (short)1675362305;
					if (num == 0)
					{
					}
					this.WorkerChanged();
					num = (short)1943732225;
					num2 = (int)((IntPtr)num);
					continue;
					IL_49:
					num = (short)158822111;
					short num3 = num;
					num = (short)2015653599;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16;
					default:
						num = (short)1850408960;
						if (num == 0)
						{
						}
						if (this.bool_11 == value)
						{
							goto IL_B9;
						}
						num = (short)1455816706;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_B9:
				this.bool_11 = value;
				this.NotifyPropertyChanged("UseStdOpenFixtureB");
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060002EB RID: 747 RVA: 0x00037590 File Offset: 0x00035790
		// (set) Token: 0x060002EC RID: 748 RVA: 0x00037600 File Offset: 0x00035800
		public bool UseStdShortFixtureB
		{
			get
			{
				short num = (short)1785331713;
				if (num == 0)
				{
				}
				num = (short)442143921;
				short num2 = num;
				num = (short)608933041;
				switch (num2 == num)
				{
				default:
					num = (short)549912576;
					if (num == 0)
					{
					}
					num = (short)739835904;
					return this.bool_12;
				}
			}
			set
			{
				short num = (short)2072051712;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_35;
					case 1:
						goto IL_A5;
					case 2:
						break;
					default:
						goto IL_35;
					}
					IL_13:
					num = (short)1173618688;
					this.WorkerChanged();
					num = (short)759037953;
					num2 = (int)((IntPtr)num);
					continue;
					IL_35:
					num = (short)533558869;
					short num3 = num;
					num = (short)633763413;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_13;
					default:
						num = (short)656343040;
						if (num == 0)
						{
						}
						if (this.bool_12 == value)
						{
							goto IL_B6;
						}
						num = (short)2137784322;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_A5:
				num = (short)505151489;
				if (num == 0)
				{
				}
				IL_B6:
				this.bool_12 = value;
				this.NotifyPropertyChanged("UseStdShortFixtureB");
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002ED RID: 749 RVA: 0x000376D8 File Offset: 0x000358D8
		public UseFixtureOpenShortStdCollection UseStdOpenShortFixtureA1B16
		{
			get
			{
				short num = (short)1821048832;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)827719681;
						if (num == 0)
						{
							goto IL_4F;
						}
						goto IL_4F;
					case 1:
						goto IL_BE;
					case 2:
						num = (short)996671488;
						break;
					default:
						goto IL_4F;
					}
					IL_1F:
					this.useFixtureOpenShortStdCollection_0 = new UseFixtureOpenShortStdCollection(this);
					num = (short)549322753;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4F:
					num = (short)1162394109;
					short num3 = num;
					num = (short)1777580541;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1F;
					default:
						num = (short)45350912;
						if (num == 0)
						{
						}
						if (this.useFixtureOpenShortStdCollection_0 != null)
						{
							goto IL_BE;
						}
						num = (short)1099563010;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_BE:
				return this.useFixtureOpenShortStdCollection_0;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060002EE RID: 750 RVA: 0x000377AC File Offset: 0x000359AC
		// (set) Token: 0x060002EF RID: 751 RVA: 0x0003781C File Offset: 0x00035A1C
		public bool IsUseStdNPortsFixture
		{
			get
			{
				short num = (short)1383630986;
				short num2 = num;
				num = (short)517441674;
				switch (num2 == num)
				{
				default:
					num = (short)1676869633;
					if (num == 0)
					{
					}
					num = (short)893386752;
					if (num == 0)
					{
					}
					num = (short)799277056;
					return this.bool_13;
				}
			}
			set
			{
				short num = (short)1907340708;
				short num2 = num;
				num = (short)738702756;
				switch (num2 == num)
				{
				default:
					num = (short)852230145;
					if (num == 0)
					{
					}
					num = (short)2128216064;
					if (num == 0)
					{
					}
					num = (short)239861760;
					this.bool_13 = value;
					return;
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0003788C File Offset: 0x00035A8C
		public UseFixtureNPortsStdCollection UseStdNPortsFixtureCollection
		{
			get
			{
				short num = (short)279576576;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_3E;
					case 1:
						goto IL_AD;
					case 2:
						break;
					default:
						goto IL_3E;
					}
					IL_16:
					num = (short)997261312;
					this.useFixtureNPortsStdCollection_0 = new UseFixtureNPortsStdCollection(this);
					num = (short)414449665;
					num2 = (int)((IntPtr)num);
					continue;
					IL_3E:
					num = (short)85342698;
					short num3 = num;
					num = (short)1859009002;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_16;
					default:
						num = (short)1465516032;
						if (num == 0)
						{
						}
						if (this.useFixtureNPortsStdCollection_0 != null)
						{
							goto IL_BE;
						}
						num = (short)1388249090;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_AD:
				num = (short)1312096257;
				if (num == 0)
				{
				}
				IL_BE:
				return this.useFixtureNPortsStdCollection_0;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00037960 File Offset: 0x00035B60
		public bool UseAnyReflectStd
		{
			get
			{
				short num = (short)1385758726;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return true;
					case 1:
						num = (short)230817792;
						if (!this.UseStdShortFixtureA)
						{
							num = (short)1747976200;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return true;
					case 2:
					{
						num = (short)166380767;
						short num3 = num;
						num = (short)1033356511;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1385234432;
							if (num == 0)
							{
							}
							num = (short)393281537;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						if (!this.UseStdOpenFixtureB)
						{
							num = (short)473825284;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return true;
					case 4:
						num = (short)19529729;
						if (num == 0)
						{
						}
						num = (short)1834811399;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (this.UseStdOpenShortFixtureA1B16.UsingAnyReflectStd)
						{
							num = (short)955056128;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 6:
						goto IL_60;
					case 7:
						break;
					case 8:
						num = (short)177799171;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						return true;
					default:
						goto IL_60;
					}
					if (this.UseStdShortFixtureB)
					{
						num = (short)570097673;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1394081797;
					num2 = (int)((IntPtr)num);
					continue;
					IL_60:
					if (this.UseStdOpenFixtureA)
					{
						return true;
					}
					num = (short)1086717954;
					num2 = (int)((IntPtr)num);
				}
				return true;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00037B08 File Offset: 0x00035D08
		public bool UseAnyStd
		{
			get
			{
				short num = (short)191889412;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return true;
					case 1:
					{
						num = (short)1490121451;
						short num3 = num;
						num = (short)699691755;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return true;
						default:
							num = (short)625344513;
							if (num == 0)
							{
							}
							num = (short)1654390784;
							if (num == 0)
							{
							}
							if (this.UseStdSecond2XThru)
							{
								num = (short)231407621;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1678508034;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						if (this.UseStdFixturedDut)
						{
							num = (short)799211520;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 3:
						return true;
					case 5:
						return true;
					case 6:
						goto IL_14E;
					case 7:
						if (this.UseStd2XThru)
						{
							num = (short)1754595334;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1890123777;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.UseAnyReflectStd)
					{
						num = (short)504758275;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1836384263;
						num2 = (int)((IntPtr)num);
					}
				}
				return true;
				IL_14E:
				num = (short)1126498304;
				return true;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00037C70 File Offset: 0x00035E70
		public bool Use_A_ReflectsOnly_B_isIdentical_with_A
		{
			get
			{
				short num = (short)1122238473;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.CorrectMatch)
						{
							num = (short)2097676290;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1430323208;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.UseStdShortFixtureA)
						{
							num = (short)1227096080;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 2:
						return false;
					case 3:
						num = (short)1499267073;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						return false;
					case 5:
						return false;
					case 6:
						return false;
					case 7:
						if (!this.UseStdShortFixtureB)
						{
							num = (short)105316365;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 8:
						if (this.CorrectLength)
						{
							num = (short)921174021;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)413007882;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						goto IL_13F;
					case 10:
						if (this.UseStd2XThru)
						{
							num = (short)1473249286;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1767833615;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						if (this.IsMultiFixturesCharacterization)
						{
							num = (short)1367408652;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)636510677;
						short num3 = num;
						num = (short)2100453845;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)335413248;
							if (num == 0)
							{
							}
							num = (short)1680670720;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 12:
						goto IL_27A;
					case 13:
						if (!this.UseStdOpenFixtureA)
						{
							num = (short)481034243;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return true;
					case 14:
						return false;
					case 15:
						num = (short)1345454081;
						if (num == 0)
						{
						}
						if (!this.UseStdOpenFixtureB)
						{
							num = (short)1051394065;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 16:
						return true;
					case 17:
						num = (short)137494535;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_13F;
					}
					num = (short)998440964;
					num2 = (int)((IntPtr)num);
					continue;
					IL_13F:
					if (this.IsOnlyOneFixture)
					{
						num = (short)1798504462;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)500432907;
						num2 = (int)((IntPtr)num);
					}
				}
				return false;
				IL_27A:
				num = (short)508952576;
				return false;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00037F08 File Offset: 0x00036108
		public bool IsFixtureAAprimeCase
		{
			get
			{
				short num = (short)1949696000;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_A7;
					case 1:
						num = (short)379977731;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)2024013825;
						if (num == 0)
						{
						}
						num = (short)66985919;
						short num3 = num;
						num = (short)595664831;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_81;
						}
						goto Block_2;
					}
					case 3:
						if (this.UseStd2XThru)
						{
							num = (short)2081554432;
							num = (short)1999765506;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					default:
						goto IL_A7;
					}
					IL_81:
					num = (short)45613057;
					num2 = (int)((IntPtr)num);
					continue;
					IL_A7:
					if (this.IsOnlyOneFixture)
					{
						goto IL_81;
					}
					return false;
				}
				Block_2:
				num = (short)597426176;
				if (num == 0)
				{
				}
				return true;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00037FF4 File Offset: 0x000361F4
		public bool IsOnePortCharacterization
		{
			get
			{
				short num = (short)440598528;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_96;
					case 1:
						num = (short)1919549443;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1399014716;
						short num3 = num;
						num = (short)2097431868;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_70;
						}
						goto Block_2;
					}
					case 3:
						num = (short)841875456;
						if (!this.UseStd2XThru)
						{
							num = (short)1077149698;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					default:
						goto IL_96;
					}
					IL_70:
					num = (short)1671364609;
					num2 = (int)((IntPtr)num);
					continue;
					IL_96:
					num = (short)1963196417;
					if (num == 0)
					{
					}
					if (this.UseAnyReflectStd)
					{
						goto IL_70;
					}
					return false;
				}
				Block_2:
				num = (short)647561216;
				if (num == 0)
				{
				}
				return true;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x000380E0 File Offset: 0x000362E0
		public bool IsTwoPortCharacterization
		{
			get
			{
				short num = (short)1533822850;
				short num2 = num;
				num = (short)1441941378;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)955514880;
					if (num == 0)
					{
					}
					if (!this.UseStd2XThru)
					{
						num = (short)2130247681;
						if (num == 0)
						{
						}
						num = (short)586743808;
						return false;
					}
					break;
				}
				return true;
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00038154 File Offset: 0x00036354
		public void InitializeStdOpenShortFixtureA1B16()
		{
			short num = (short)83427328;
			switch (num)
			{
			}
			List<FixtureNames>.Enumerator enumerator;
			for (;;)
			{
				int num2 = this.NumOfMeasurementPorts;
				num = (short)978255878;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					FixtureNames fixtureNames;
					List<FixtureNames> list;
					int num4;
					switch (num3)
					{
					case 0:
					{
						if (fixtureNames > FixtureNames.FixtureB32)
						{
							num = (short)1124139015;
							num3 = (int)((IntPtr)num);
							continue;
						}
						list.Add(fixtureNames);
						num4++;
						num = (short)1645833380;
						short num5 = num;
						num = (short)1590389924;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_F7;
						default:
							num = (short)2041184256;
							if (num == 0)
							{
							}
							num = (short)1220476931;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_87;
					case 2:
						num2 /= 2;
						goto IL_F7;
					case 3:
						if (num4 != num2)
						{
							num = (short)524222468;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_38;
					case 4:
						fixtureNames++;
						num = (short)266010625;
						if (num == 0)
						{
						}
						num = (short)952500232;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_1D6;
					case 6:
						if (this.IsDifferential)
						{
							num = (short)920780802;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_87;
					case 7:
						goto IL_38;
					case 8:
					case 9:
						num = (short)669581312;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_38:
					this.UseStdOpenShortFixtureA1B16.Reset(list.ToArray());
					enumerator = list.GetEnumerator();
					num = (short)48693253;
					num3 = (int)((IntPtr)num);
					continue;
					IL_87:
					num4 = 0;
					list = new List<FixtureNames>(num2);
					fixtureNames = FixtureNames.FixtureA1;
					num = (short)416350217;
					num3 = (int)((IntPtr)num);
					continue;
					IL_F7:
					num = (short)1693122560;
					num = (short)1263403009;
					num3 = (int)((IntPtr)num);
				}
			}
			IL_1D6:
			try
			{
				num = (short)1084096513;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_27B;
					case 3:
						num = (short)545325056;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)464977923;
							num3 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixName = enumerator.Current;
						this.UseStdOpenShortFixtureA1B16[fixName].UseOpenStd = true;
						num = (short)1654194178;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)21495812;
					num3 = (int)((IntPtr)num);
				}
				IL_27B:;
			}
			finally
			{
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x000383FC File Offset: 0x000365FC
		public void ResetSelectedStandards()
		{
			short num;
			try
			{
				for (;;)
				{
					this.bool_14 = true;
					this.NeedReCharacterize = true;
					this.GatingOnDutMeasurement = true;
					this.method_7();
					this.method_8();
					FixturesNumberOption fixturesNumber = this.FixturesNumber;
					num = (short)1048838147;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.CorrectLength)
							{
								num = (short)716308485;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.UseStd2XThru = true;
							num = (short)127664129;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
						{
							num = (short)760180312;
							short num3 = num;
							num = (short)760639064;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_BE;
							}
							goto Block_4;
						}
						case 2:
							goto IL_1FF;
						case 3:
							switch (fixturesNumber)
							{
							case FixturesNumberOption.FixtureA:
								goto IL_BE;
							case FixturesNumberOption.FixtureAB:
								num = (short)376635392;
								num2 = (int)((IntPtr)num);
								continue;
							case FixturesNumberOption.FixtureA1B16:
								num = (short)1549795335;
								num2 = (int)((IntPtr)num);
								continue;
							default:
								num = (short)908591112;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						case 4:
							goto IL_201;
						case 5:
							this.UseStd2XThru = true;
							this.UseStdSecond2XThru = true;
							num = (short)1964769282;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							this.InitializeStdOpenShortFixtureA1B16();
							num = (short)942735370;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							if (!this.IsUseStdNPortsFixture)
							{
								num = (short)452919302;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.method_6();
							num = (short)2137260043;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							num = (short)719847428;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							goto IL_207;
						case 10:
							goto IL_209;
						case 11:
							goto IL_20B;
						}
						break;
						IL_BE:
						this.UseStdOpenFixtureA = true;
						num = (short)1159987209;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_4:
				num = (short)1774780416;
				if (num == 0)
				{
				}
				num = (short)498008065;
				if (num == 0)
				{
				}
				IL_1FF:
				goto IL_215;
				IL_201:
				throw new NotImplementedException();
				IL_207:
				IL_209:
				IL_20B:;
			}
			finally
			{
				this.bool_14 = false;
			}
			IL_215:
			num = (short)423034880;
			this.ResetTimeDomainSettings();
			this.ValidateSelectedStandards();
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00038650 File Offset: 0x00036850
		private void method_6()
		{
			short num = (short)509542400;
			switch (num)
			{
			default:
			{
				num = (short)342228999;
				int num2 = (int)((IntPtr)num);
				List<FixtureNames> list;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_1E3;
					case 1:
					case 2:
						num = (short)303038473;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						return;
					case 4:
						num3 /= 2;
						goto IL_C7;
					case 5:
					{
						FixtureNames fixtureNames;
						fixtureNames++;
						num = (short)318701568;
						num = (short)1164312578;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						int num4;
						if (num4 != num3)
						{
							num = (short)860225541;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1E3;
					}
					case 7:
						goto IL_11C;
					case 8:
						break;
					case 9:
					{
						FixtureNames fixtureNames;
						if (fixtureNames > FixtureNames.FixtureB32)
						{
							num = (short)479723520;
							num2 = (int)((IntPtr)num);
							continue;
						}
						list.Add(fixtureNames);
						int num4;
						num4++;
						num = (short)593690630;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
						num = (short)1214119937;
						if (num == 0)
						{
						}
						if (this.IsDifferential)
						{
							num = (short)642056196;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					default:
						goto IL_11C;
					}
					num = (short)66819612;
					short num5 = num;
					num = (short)1543083548;
					switch ((num5 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_C7:
						num = (short)615645192;
						num2 = (int)((IntPtr)num);
						continue;
					default:
					{
						num = (short)228917248;
						if (num == 0)
						{
						}
						int num4 = 0;
						list = new List<FixtureNames>(num3);
						FixtureNames fixtureNames = FixtureNames.FixtureA1;
						num = (short)449576961;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					IL_11C:
					if (!this.IsUseStdNPortsFixture)
					{
						num = (short)254345219;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num3 = this.NumOfMeasurementPorts;
						num = (short)441712650;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_1E3:
				this.UseStdNPortsFixtureCollection.Reset(list.ToArray());
				return;
			}
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00038854 File Offset: 0x00036A54
		private void method_7()
		{
			short num = (short)1444872192;
			num = (short)1889953893;
			short num2 = num;
			num = (short)1754687589;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)1394868224;
				if (num == 0)
				{
				}
				bool flag = this.bool_14;
				try
				{
					num = (short)1026883585;
					if (num == 0)
					{
					}
					this.bool_14 = true;
					this.UseStd2XThru = false;
					this.UseStdSecond2XThru = false;
					this.ThruTypeBetweenLeftRightFixtures = ThruTypesBetweenFixtures.KnownThru;
					this.UserSetThruLengthBetweenLeftRightFixtures = 0.0;
					this.UseStdOpenFixtureA = false;
					this.UseStdShortFixtureA = false;
					this.UseStdOpenFixtureB = false;
					this.UseStdShortFixtureB = false;
					this.Worker = null;
				}
				finally
				{
					this.bool_14 = flag;
				}
				break;
			}
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0003892C File Offset: 0x00036B2C
		private void method_8()
		{
			short num = (short)2002583552;
			num = (short)2125570910;
			short num2 = num;
			num = (short)1794548574;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)1292632064;
				if (num == 0)
				{
				}
				bool flag = this.bool_14;
				try
				{
					this.bool_14 = true;
					this.UseStdOpenShortFixtureA1B16.Clear();
					this.UseStdNPortsFixtureCollection.Clear();
					this.Worker = null;
				}
				finally
				{
					this.bool_14 = flag;
				}
				break;
			}
			}
			num = (short)1756758017;
			if (num == 0)
			{
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x000389DC File Offset: 0x00036BDC
		public void ValidateSelectedStandards()
		{
			short num = (short)822738944;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
				{
					num = (short)707592192;
					num = (short)1141440513;
					if (num == 0)
					{
					}
					FixturesNumberOption fixturesNumber;
					switch (fixturesNumber)
					{
					case FixturesNumberOption.FixtureA:
						goto IL_D9;
					case FixturesNumberOption.FixtureAB:
						goto IL_E0;
					case FixturesNumberOption.FixtureA1B16:
						goto IL_E7;
					default:
						num = (short)1617494019;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
				{
					num = (short)931146444;
					short num3 = num;
					num = (short)1987324620;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_4C;
					}
					goto Block_1;
				}
				case 3:
					return;
				}
				IL_4C:
				if (this.bool_14)
				{
					num = (short)1136721922;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					FixturesNumberOption fixturesNumber = this.FixturesNumber;
					num = (short)1148846081;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			goto IL_EE;
			IL_D9:
			this.method_9();
			return;
			IL_E0:
			this.method_10();
			return;
			IL_E7:
			this.method_11();
			return;
			IL_EE:
			num = (short)2101018624;
			if (num == 0)
			{
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00038AEC File Offset: 0x00036CEC
		private void method_9()
		{
			short num = (short)1967325207;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_286;
				case 1:
					if (!this.UseAnyReflectStd)
					{
						num = (short)2021392387;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 2:
					this.UseStdSecond2XThru = false;
					num = (short)876544014;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					num = (short)1536294943;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (this.UseStd2XThru)
					{
						num = (short)1916272672;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_19C;
				case 5:
					this.UseStdOpenFixtureA = true;
					num = (short)2012020766;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					return;
				case 7:
					if (!this.UseStdShortFixtureA)
					{
						num = (short)122355720;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_19C;
				case 8:
					this.UseStdOpenFixtureA = true;
					num = (short)753074188;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					if (!this.UseStdOpenFixtureA)
					{
						num = (short)875757579;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_19C;
				case 10:
					this.UseStdOpenFixtureB = false;
					num = (short)142475281;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					num = (short)765001735;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
				case 13:
				case 22:
				case 24:
					goto IL_19C;
				case 14:
					goto IL_AF;
				case 15:
					return;
				case 16:
					num = (short)56885270;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					goto IL_100;
				case 18:
					this.UseStdOpenFixtureA = true;
					num = (short)1888223247;
					num2 = (int)((IntPtr)num);
					continue;
				case 19:
				{
					num = (short)581294723;
					short num3 = num;
					num = (short)1084152451;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_286;
					default:
						num = (short)1729167360;
						if (num == 0)
						{
						}
						if (!this.UseAnyStd)
						{
							num = (short)1103364101;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					break;
				}
				case 20:
					goto IL_20D;
				case 21:
					num = (short)219414528;
					if (this.UseStdShortFixtureB)
					{
						num = (short)1095172123;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_20D;
				case 23:
					goto IL_1B2;
				case 25:
				{
					ThruTypesBetweenFixtures thruTypeBetweenLeftRightFixtures;
					switch (thruTypeBetweenLeftRightFixtures)
					{
					case ThruTypesBetweenFixtures.KnownThru:
						this.UseStdOpenFixtureA = false;
						this.UseStdShortFixtureA = false;
						num = (short)1707737101;
						num2 = (int)((IntPtr)num);
						continue;
					case ThruTypesBetweenFixtures.UnknownThruUseReflects:
						num = (short)1782513673;
						num2 = (int)((IntPtr)num);
						continue;
					case ThruTypesBetweenFixtures.UnknownThruUseDut:
						this.UseStdOpenFixtureA = false;
						this.UseStdShortFixtureA = false;
						num = (short)109510680;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						num = (short)1767768080;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 26:
					if (this.UseStdOpenFixtureB)
					{
						num = (short)115277834;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_100;
				case 27:
					this.UseStdShortFixtureB = false;
					num = (short)53411860;
					num2 = (int)((IntPtr)num);
					continue;
				case 28:
					if (this.UseStdSecond2XThru)
					{
						num = (short)603062274;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_AF;
				case 29:
					num = (short)1257242625;
					if (num == 0)
					{
					}
					num = (short)676200448;
					num2 = (int)((IntPtr)num);
					continue;
				case 30:
					break;
				case 31:
					if (!this.UseStd2XThru)
					{
						num = (short)235012125;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 32:
				{
					ThruTypesBetweenFixtures thruTypeBetweenLeftRightFixtures = this.ThruTypeBetweenLeftRightFixtures;
					num = (short)2061631513;
					num2 = (int)((IntPtr)num);
					continue;
				}
				default:
					goto IL_1B2;
				}
				num = (short)441057284;
				num2 = (int)((IntPtr)num);
				continue;
				IL_AF:
				num = (short)996016154;
				num2 = (int)((IntPtr)num);
				continue;
				IL_100:
				num = (short)1450508309;
				num2 = (int)((IntPtr)num);
				continue;
				IL_19C:
				num = (short)383975425;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1B2:
				if (!this.IsOnlyOneFixture)
				{
					num = (short)711786502;
					num2 = (int)((IntPtr)num);
					continue;
				}
				num = (short)198705180;
				num2 = (int)((IntPtr)num);
				continue;
				IL_20D:
				num = (short)374800403;
				num2 = (int)((IntPtr)num);
				continue;
				IL_286:
				if (this.ThruTypeBetweenLeftRightFixtures != ThruTypesBetweenFixtures.KnownThru)
				{
					return;
				}
				num = (short)756023314;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00038F78 File Offset: 0x00037178
		private void method_10()
		{
			short num = (short)1494089770;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!this.UseStdShortFixtureA)
					{
						num = (short)1985609779;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_38F;
				case 1:
					goto IL_6F5;
				case 2:
					if (this.CorrectLength)
					{
						num = (short)1802960925;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 3:
					if (!this.CorrectMatch)
					{
						num = (short)348258313;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_342;
				case 4:
					num = (short)912130048;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					num = (short)1348075564;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
				case 41:
					goto IL_18A;
				case 7:
					num = (short)376504321;
					if (num == 0)
					{
					}
					if (!this.UseAnyReflectStd)
					{
						num = (short)178192422;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_234;
				case 8:
					if (!this.UseStdOpenFixtureA)
					{
						num = (short)1836253188;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_38F;
				case 9:
					num = (short)484704258;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					num = (short)1027473457;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					return;
				case 12:
					if (this.CorrectLength)
					{
						num = (short)1147666465;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_156;
				case 13:
					goto IL_712;
				case 14:
					if (this.UseStdShortFixtureB)
					{
						num = (short)75038752;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 15:
					num = (short)141099042;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
					num = (short)1012924416;
					this.UseStd2XThru = true;
					num = (short)1963261964;
					num2 = (int)((IntPtr)num);
					continue;
				case 17:
					goto IL_71A;
				case 18:
					if (!this.UseStdOpenFixtureA)
					{
						num = (short)735641645;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_18A;
				case 19:
					num = (short)1227685916;
					num2 = (int)((IntPtr)num);
					continue;
				case 20:
					num = (short)2116026392;
					num2 = (int)((IntPtr)num);
					continue;
				case 21:
					if (!this.UseStdShortFixtureB)
					{
						num = (short)1356791833;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 22:
					num = (short)422510610;
					num2 = (int)((IntPtr)num);
					continue;
				case 23:
					num = (short)117178375;
					num2 = (int)((IntPtr)num);
					continue;
				case 24:
				{
					num = (short)305609516;
					short num3 = num;
					num = (short)1684290348;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_30B;
					default:
						num = (short)347996160;
						if (num == 0)
						{
						}
						if (this.UseStdShortFixtureA)
						{
							num = (short)239599633;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_72A;
					}
					break;
				}
				case 25:
					goto IL_722;
				case 26:
					goto IL_38F;
				case 27:
					num = (short)1869217813;
					num2 = (int)((IntPtr)num);
					continue;
				case 28:
					if (!this.UseStdOpenFixtureA)
					{
						num = (short)865599508;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_72A;
				case 29:
					goto IL_342;
				case 30:
					if (!this.UseStdOpenFixtureB)
					{
						num = (short)590413834;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 31:
					if (this.CorrectLength)
					{
						goto IL_30B;
					}
					return;
				case 32:
					this.UseStdShortFixtureA = true;
					num = (short)1773207593;
					num2 = (int)((IntPtr)num);
					continue;
				case 33:
					this.UseStdSecond2XThru = true;
					num = (short)516554795;
					num2 = (int)((IntPtr)num);
					continue;
				case 34:
					if (!this.UseStdOpenFixtureB)
					{
						num = (short)371195931;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 35:
					return;
				case 36:
					if (!this.UseStdShortFixtureA)
					{
						num = (short)700186629;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_18A;
				case 37:
					num = (short)1809121294;
					num2 = (int)((IntPtr)num);
					continue;
				case 38:
					this.UseStd2XThru = true;
					this.UseStdSecond2XThru = true;
					num = (short)1544028199;
					num2 = (int)((IntPtr)num);
					continue;
				case 39:
					goto IL_234;
				case 40:
				{
					ThruTypesBetweenFixtures thruTypeBetweenLeftRightFixtures;
					switch (thruTypeBetweenLeftRightFixtures)
					{
					case ThruTypesBetweenFixtures.KnownThru:
						num = (short)831455280;
						num2 = (int)((IntPtr)num);
						continue;
					case ThruTypesBetweenFixtures.UnknownThruUseReflects:
						num = (short)513867784;
						num2 = (int)((IntPtr)num);
						continue;
					case ThruTypesBetweenFixtures.UnknownThruUseDut:
						this.UseStd2XThru = true;
						this.UseStdOpenFixtureA = false;
						this.UseStdShortFixtureA = false;
						this.UseStdOpenFixtureB = false;
						this.UseStdShortFixtureB = false;
						this.UseStdSecond2XThru = false;
						num = (short)487981067;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						num = (short)1250623523;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 42:
					goto IL_16C;
				case 43:
					goto IL_156;
				case 44:
					if (!this.UseStdOpenFixtureB)
					{
						num = (short)1889796133;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 45:
					num = (short)1365770276;
					num2 = (int)((IntPtr)num);
					continue;
				case 46:
				{
					if (!this.UseStd2XThru)
					{
						num = (short)1414922262;
						num2 = (int)((IntPtr)num);
						continue;
					}
					ThruTypesBetweenFixtures thruTypeBetweenLeftRightFixtures = this.ThruTypeBetweenLeftRightFixtures;
					num = (short)1742340136;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 47:
					if (this.UseStdSecond2XThru)
					{
						num = (short)1926496257;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)394199090;
					num2 = (int)((IntPtr)num);
					continue;
				case 48:
					if (this.CorrectLength)
					{
						num = (short)1060175895;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_733;
				case 49:
					if (!this.UseStdShortFixtureB)
					{
						num = (short)1631387667;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 50:
					if (!this.UseAnyReflectStd)
					{
						num = (short)767623181;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 51:
					this.UseStdOpenFixtureA = true;
					num = (short)418381850;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_16C;
				}
				this.UseStdOpenFixtureA = true;
				num = (short)312082438;
				num2 = (int)((IntPtr)num);
				continue;
				IL_156:
				num = (short)1032650798;
				num2 = (int)((IntPtr)num);
				continue;
				IL_16C:
				if (!this.UseAnyStd)
				{
					num = (short)410451984;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_156;
				IL_18A:
				num = (short)1356398595;
				num2 = (int)((IntPtr)num);
				continue;
				IL_234:
				num = (short)2087780399;
				num2 = (int)((IntPtr)num);
				continue;
				IL_30B:
				num = (short)686293007;
				num2 = (int)((IntPtr)num);
				continue;
				IL_342:
				num = (short)1828585502;
				num2 = (int)((IntPtr)num);
				continue;
				IL_38F:
				num = (short)1103364127;
				num2 = (int)((IntPtr)num);
			}
			IL_6F5:
			this.UseStdOpenFixtureA = false;
			this.UseStdShortFixtureA = false;
			this.UseStdOpenFixtureB = false;
			this.UseStdShortFixtureB = false;
			return;
			IL_712:
			this.UseStdOpenFixtureA = true;
			return;
			IL_71A:
			this.UseStdShortFixtureB = true;
			return;
			IL_722:
			this.UseStdOpenFixtureB = true;
			return;
			IL_72A:
			this.UseStdOpenFixtureB = true;
			return;
			IL_733:
			this.UseStdOpenFixtureA = false;
			this.UseStdShortFixtureA = false;
			this.UseStdOpenFixtureB = false;
			this.UseStdShortFixtureB = false;
			this.UseStdSecond2XThru = false;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x000396DC File Offset: 0x000378DC
		private void method_11()
		{
			short num = (short)1458569216;
			num = (short)1333908292;
			short num2 = num;
			num = (short)209113924;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)2004942849;
				if (num == 0)
				{
				}
				num = (short)234094592;
				if (num == 0)
				{
				}
				if (this.FixturesNumber == FixturesNumberOption.FixtureA1B16)
				{
					this.method_13();
					this.method_12();
					return;
				}
				break;
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00039760 File Offset: 0x00037960
		private void method_12()
		{
			short num = (short)1048313856;
			num = (short)1943848431;
			short num2 = num;
			num = (short)1193461231;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1500250112;
				if (num == 0)
				{
				}
				num = (short)1341390849;
				if (num == 0)
				{
				}
				if (this.IsUseStdNPortsFixture)
				{
					bool useStd2XThru = this.UseStd2XThru;
					bool useStdSecond2XThru = this.UseStdSecond2XThru;
					ThruTypesBetweenFixtures thruTypeBetweenLeftRightFixtures = this.ThruTypeBetweenLeftRightFixtures;
					double userSetThruLengthBetweenLeftRightFixtures = this.UserSetThruLengthBetweenLeftRightFixtures;
					this.method_7();
					this.UseStd2XThru = useStd2XThru;
					this.UseStdSecond2XThru = useStdSecond2XThru;
					this.ThruTypeBetweenLeftRightFixtures = thruTypeBetweenLeftRightFixtures;
					this.UserSetThruLengthBetweenLeftRightFixtures = userSetThruLengthBetweenLeftRightFixtures;
					return;
				}
				break;
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00039810 File Offset: 0x00037A10
		private void method_13()
		{
			short num = (short)1952710656;
			switch (num)
			{
			default:
			{
				num = (short)696254468;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					FixtureNames[] allMeasuringFixturesNames;
					switch (num2)
					{
					case 0:
					case 5:
						goto IL_15C;
					case 1:
						num = (short)2049703945;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						return;
					case 3:
						num = (short)1980497926;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_1B7;
					case 6:
					{
						num = (short)1966407680;
						UseFixtureOpenShortStd useFixtureOpenShortStd;
						if (!useFixtureOpenShortStd.UseShortStd)
						{
							num = (short)1012793352;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_15C;
					}
					case 7:
						return;
					case 8:
					{
						UseFixtureOpenShortStd useFixtureOpenShortStd;
						useFixtureOpenShortStd.UseOpenStd = true;
						num = (short)1094385669;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					{
						UseFixtureOpenShortStd useFixtureOpenShortStd;
						if (!useFixtureOpenShortStd.UseOpenStd)
						{
							num = (short)1837301763;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_15C;
					}
					case 10:
					case 12:
						num = (short)567869451;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
					{
						if (num3 >= allMeasuringFixturesNames.Length)
						{
							num = (short)539033607;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames fixName = allMeasuringFixturesNames[num3];
						UseFixtureOpenShortStd useFixtureOpenShortStd = this.UseStdOpenShortFixtureA1B16[fixName];
						num = (short)1868300301;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					{
						num = (short)140497646;
						short num4 = num;
						num = (short)394121966;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)1005584385;
							if (num == 0)
							{
							}
							num = (short)864354304;
							if (num == 0)
							{
							}
							UseFixtureOpenShortStd useFixtureOpenShortStd;
							if (useFixtureOpenShortStd.Use)
							{
								num = (short)1449525249;
								num2 = (int)((IntPtr)num);
								continue;
							}
							useFixtureOpenShortStd.UseOpenStd = false;
							useFixtureOpenShortStd.UseShortStd = false;
							num = (short)2000486400;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					default:
						goto IL_1B7;
					}
					IL_CA:
					num = (short)320602122;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1B7:
					if (this.IsUseStdNPortsFixture)
					{
						num = (short)1788411906;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.method_7();
					allMeasuringFixturesNames = this.GetAllMeasuringFixturesNames();
					num3 = 0;
					goto IL_CA;
					IL_15C:
					num3++;
					num = (short)1331298316;
					num2 = (int)((IntPtr)num);
				}
				return;
			}
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00039A70 File Offset: 0x00037C70
		// (set) Token: 0x06000303 RID: 771 RVA: 0x00039AE0 File Offset: 0x00037CE0
		public ThruTypesBetweenFixtures ThruTypeBetweenLeftRightFixtures
		{
			get
			{
				short num = (short)344850432;
				num = (short)937085429;
				short num2 = num;
				num = (short)1144310261;
				switch (num2 == num)
				{
				default:
					num = (short)1142095873;
					if (num == 0)
					{
					}
					num = (short)216596480;
					if (num == 0)
					{
					}
					return this.thruTypesBetweenFixtures_0;
				}
			}
			set
			{
				short num = (short)1471063368;
				short num2 = num;
				num = (short)1177724232;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_A3:
					num = (short)824311810;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1220345856;
					num = (short)634716161;
					if (num == 0)
					{
					}
					num = (short)2107441152;
					if (num == 0)
					{
					}
					num = (short)452722689;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_9D;
					case 2:
						goto IL_B6;
					}
					if (this.thruTypesBetweenFixtures_0 == value)
					{
						goto IL_B6;
					}
					num = (short)99221504;
					num3 = (int)((IntPtr)num);
				}
				IL_9D:
				this.WorkerChanged();
				goto IL_A3;
				IL_B6:
				this.thruTypesBetweenFixtures_0 = value;
				this.NotifyPropertyChanged("ThruTypeBetweenLeftRightFixtures");
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00039BB8 File Offset: 0x00037DB8
		// (set) Token: 0x06000305 RID: 773 RVA: 0x00039C28 File Offset: 0x00037E28
		public double UserSetThruLengthBetweenLeftRightFixtures
		{
			get
			{
				short num = (short)17039360;
				num = (short)1837065670;
				short num2 = num;
				num = (short)1260021190;
				switch (num2 == num)
				{
				default:
					num = (short)93585408;
					if (num == 0)
					{
					}
					num = (short)671744001;
					if (num == 0)
					{
					}
					return this.double_2;
				}
			}
			set
			{
				short num = (short)895557387;
				short num2 = num;
				num = (short)619192075;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_A3:
					num = (short)192086018;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)221708288;
					num = (short)47316993;
					if (num == 0)
					{
					}
					num = (short)606863360;
					if (num == 0)
					{
					}
					num = (short)1907818497;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_9D;
					case 2:
						goto IL_B6;
					}
					if (this.double_2 == value)
					{
						goto IL_B6;
					}
					num = (short)1180762112;
					num3 = (int)((IntPtr)num);
				}
				IL_9D:
				this.WorkerChanged();
				goto IL_A3;
				IL_B6:
				this.double_2 = value;
				this.NotifyPropertyChanged("UserSetThruLengthBetweenLeftRightFixtures");
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00039D00 File Offset: 0x00037F00
		public bool IsKnownThruBetweenLeftRightFixtures
		{
			get
			{
				short num = (short)1528168448;
				num = (short)1889487225;
				short num2 = num;
				num = (short)822954361;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)857079808;
					if (num == 0)
					{
					}
					num = (short)937558017;
					if (num == 0)
					{
					}
					if (this.ThruTypeBetweenLeftRightFixtures != ThruTypesBetweenFixtures.KnownThru)
					{
						return false;
					}
					break;
				}
				return true;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00039D74 File Offset: 0x00037F74
		public bool IsUserSetZeroThruBetweenLeftRightFixtures
		{
			get
			{
				short num = (short)1852375040;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1708949277;
						short num3 = num;
						num = (short)1908768541;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_D4;
						default:
							num = (short)1109590016;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					case 1:
						if (Math.Abs(this.UserSetThruLengthBetweenLeftRightFixtures) <= 5E-324)
						{
							num = (short)428474371;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D4;
					case 2:
						num = (short)1808793600;
						num = (short)1176567809;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						return true;
					}
					if (this.ThruTypeBetweenLeftRightFixtures != ThruTypesBetweenFixtures.KnownThru)
					{
						break;
					}
					num = (short)1140588546;
					num2 = (int)((IntPtr)num);
				}
				IL_D4:
				num = (short)1966997505;
				if (num == 0)
				{
				}
				return false;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00039E6C File Offset: 0x0003806C
		// (set) Token: 0x06000309 RID: 777 RVA: 0x00039F88 File Offset: 0x00038188
		public int ChannelNumber
		{
			get
			{
				short num = (short)581369856;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1543729495;
					short num3 = num;
					num = (short)1167028567;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_107;
					case 1:
						break;
					default:
						num = (short)332333056;
						break;
					}
					num = (short)599654400;
					if (num == 0)
					{
					}
					switch (num2)
					{
					default:
						if (this.int_3 >= 1)
						{
							goto IL_107;
						}
						num = (short)1943732227;
						num2 = (int)((IntPtr)num);
						break;
					case 1:
						num = (short)1055457281;
						if (num == 0)
						{
						}
						if (this.thePna == null)
						{
							goto IL_107;
						}
						num = (short)2004942852;
						num2 = (int)((IntPtr)num);
						break;
					case 2:
						goto IL_107;
					case 3:
						num = (short)673775617;
						num2 = (int)((IntPtr)num);
						break;
					case 4:
						this.int_3 = this.thePna.ActiveChannel;
						num = (short)1369309186;
						num2 = (int)((IntPtr)num);
						break;
					}
				}
				IL_107:
				return this.int_3;
			}
			private set
			{
				short num = (short)1022099456;
				num = (short)1020345351;
				short num2 = num;
				num = (short)690306055;
				switch (num2 == num)
				{
				default:
					num = (short)1922826240;
					if (num == 0)
					{
					}
					num = (short)1823408129;
					if (num == 0)
					{
					}
					this.int_3 = value;
					return;
				}
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00039FF8 File Offset: 0x000381F8
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0003A068 File Offset: 0x00038268
		public AFRWorker Worker
		{
			[CompilerGenerated]
			get
			{
				short num = (short)829751296;
				num = (short)531424876;
				short num2 = num;
				num = (short)1926948460;
				switch (num2 == num)
				{
				default:
					num = (short)1926758401;
					if (num == 0)
					{
					}
					num = (short)1421082624;
					if (num == 0)
					{
					}
					return this.afrworker_0;
				}
			}
			[CompilerGenerated]
			private set
			{
				short num = (short)551682048;
				num = (short)613477890;
				short num2 = num;
				num = (short)1175252482;
				switch (num2 == num)
				{
				default:
					num = (short)2019164160;
					if (num == 0)
					{
					}
					num = (short)1388838913;
					if (num == 0)
					{
					}
					this.afrworker_0 = value;
					return;
				}
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0003A0D8 File Offset: 0x000382D8
		public void CreateWorker()
		{
			short num = (short)868679680;
			switch (num)
			{
			default:
			{
				num = (short)391905339;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					List<Tuple<FixtureNames, StandardTypes>> list2;
					FixturesNumberOption fixturesNumber;
					List<Tuple<FixtureNames, StandardTypes>> list4;
					switch (num2)
					{
					case 0:
						if (!(this.Worker is AFRWorkerSE2Port))
						{
							num = (short)14417920;
							num = (short)1868169258;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_69;
					case 1:
					{
						if (this.IsUseStdNPortsFixture)
						{
							num = (short)1539964974;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UseFixtureOpenShortStdCollection useStdOpenShortFixtureA1B = this.UseStdOpenShortFixtureA1B16;
						List<Tuple<FixtureNames, StandardTypes>> list = new List<Tuple<FixtureNames, StandardTypes>>(useStdOpenShortFixtureA1B.Count);
						num3 = 0;
						num = (short)1101856791;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_359;
					case 3:
						list2.Add(new Tuple<FixtureNames, StandardTypes>(FixtureNames.FixtureA, StandardTypes.StdOpen));
						num = (short)713490436;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_912;
					case 5:
						if (this.UseStdOpenFixtureA)
						{
							num = (short)140771331;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_912;
					case 6:
					case 22:
					case 33:
					case 64:
						goto IL_B02;
					case 7:
						if (this.UseStdShortFixtureA)
						{
							num = (short)1404895241;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_214;
					case 8:
					case 44:
					case 55:
					case 61:
					case 67:
						goto IL_69;
					case 9:
						list2.Add(new Tuple<FixtureNames, StandardTypes>(FixtureNames.FixtureA, StandardTypes.StdShort));
						num = (short)576651316;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						return;
					case 11:
						goto IL_525;
					case 12:
						goto IL_ADF;
					case 13:
						this.Worker = new AFRWorkerSE1Port(this);
						num = (short)1447297032;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
					{
						List<Tuple<FixtureNames, StandardTypes>> list3;
						this.Worker.UseStds(list3.ToArray());
						num = (short)1526333446;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						if (this.IsSingleEnded)
						{
							num = (short)848363549;
							num2 = (int)((IntPtr)num);
							continue;
						}
						fixturesNumber = this.FixturesNumber;
						num = (short)1070727188;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						num = (short)1143210025;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
					case 31:
						num = (short)1957822494;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
					{
						UseFixtureOpenShortStdCollection useStdOpenShortFixtureA1B;
						if (num3 >= useStdOpenShortFixtureA1B.Count)
						{
							num = (short)1046151204;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UseFixtureOpenShortStd useFixtureOpenShortStd = useStdOpenShortFixtureA1B[num3];
						num = (short)30212133;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
						list4.Add(new Tuple<FixtureNames, StandardTypes>(FixtureNames.FixtureB, StandardTypes.StdOpen));
						num = (short)143589378;
						num2 = (int)((IntPtr)num);
						continue;
					case 20:
						switch (fixturesNumber)
						{
						case FixturesNumberOption.FixtureA:
							num = (short)1602486312;
							num2 = (int)((IntPtr)num);
							continue;
						case FixturesNumberOption.FixtureAB:
							num = (short)237109302;
							num2 = (int)((IntPtr)num);
							continue;
						case FixturesNumberOption.FixtureA1B16:
							num = (short)374931467;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)355008561;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 21:
					{
						List<Tuple<FixtureNames, StandardTypes>> list;
						UseFixtureOpenShortStd useFixtureOpenShortStd;
						list.Add(new Tuple<FixtureNames, StandardTypes>(useFixtureOpenShortStd.FixtureName, StandardTypes.StdOpen));
						num = (short)1035993113;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 23:
					case 34:
						num = (short)1061879826;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						this.Worker = new AFRWorkerDiff1Port(this);
						num = (short)873791555;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						goto IL_56C;
					case 26:
						goto IL_69E;
					case 27:
					{
						UseFixtureOpenShortStd useFixtureOpenShortStd;
						if (useFixtureOpenShortStd.UseShortStd)
						{
							num = (short)1260191789;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_387;
					}
					case 28:
						if (this.UseStdShortFixtureB)
						{
							num = (short)136249402;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_69E;
					case 29:
						fixturesNumber = this.FixturesNumber;
						num = (short)801046575;
						num2 = (int)((IntPtr)num);
						continue;
					case 30:
					{
						int num4;
						UseFixtureNPortsStdCollection useStdNPortsFixtureCollection;
						if (num4 >= useStdNPortsFixtureCollection.Count)
						{
							num = (short)369950734;
							num2 = (int)((IntPtr)num);
							continue;
						}
						UseFixtureNPortsStd useFixtureNPortsStd = useStdNPortsFixtureCollection[num4];
						List<Tuple<FixtureNames, StandardTypes>> list3;
						list3.Add(new Tuple<FixtureNames, StandardTypes>(useFixtureNPortsStd.FixtureName, useFixtureNPortsStd.stdType));
						num4++;
						num = (short)1258422303;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
						break;
					case 35:
						this.Worker = new AFRWorkerDiff2Port(this);
						num = (short)1245446205;
						num2 = (int)((IntPtr)num);
						continue;
					case 36:
					{
						List<Tuple<FixtureNames, StandardTypes>> list;
						this.Worker.UseStds(list.ToArray());
						num = (short)1176174614;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 37:
					{
						UseFixtureOpenShortStd useFixtureOpenShortStd;
						if (useFixtureOpenShortStd.UseOpenStd)
						{
							num = (short)813826069;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_56C;
					}
					case 38:
						goto IL_1D6;
					case 39:
					{
						num = (short)1137862177;
						short num5 = num;
						num = (short)1843488289;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_525;
						default:
							num = (short)633536512;
							if (num != 0)
							{
								goto IL_69;
							}
							goto IL_69;
						}
						break;
					}
					case 40:
						if (!(this.Worker is AFRWorkerDiff1Port))
						{
							num = (short)441450520;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_69;
					case 41:
						goto IL_AF6;
					case 42:
						this.Worker = new AFRWorkerSE2Port(this);
						num = (short)268894247;
						num2 = (int)((IntPtr)num);
						continue;
					case 43:
						list4.Add(new Tuple<FixtureNames, StandardTypes>(FixtureNames.FixtureA, StandardTypes.StdOpen));
						num = (short)1557725222;
						num2 = (int)((IntPtr)num);
						continue;
					case 45:
					{
						List<Tuple<FixtureNames, StandardTypes>> list;
						UseFixtureOpenShortStd useFixtureOpenShortStd;
						list.Add(new Tuple<FixtureNames, StandardTypes>(useFixtureOpenShortStd.FixtureName, StandardTypes.StdShort));
						num = (short)1857814576;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 46:
					{
						UseFixtureNPortsStdCollection useStdNPortsFixtureCollection = this.UseStdNPortsFixtureCollection;
						List<Tuple<FixtureNames, StandardTypes>> list3 = new List<Tuple<FixtureNames, StandardTypes>>(useStdNPortsFixtureCollection.Count);
						int num4 = 0;
						num = (short)1553006609;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 47:
						switch (fixturesNumber)
						{
						case FixturesNumberOption.FixtureA:
							num = (short)770506814;
							num2 = (int)((IntPtr)num);
							continue;
						case FixturesNumberOption.FixtureAB:
							num = (short)290652160;
							num2 = (int)((IntPtr)num);
							continue;
						case FixturesNumberOption.FixtureA1B16:
							num = (short)1435238457;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)1560019010;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 48:
						goto IL_387;
					case 49:
						num = (short)390529077;
						num2 = (int)((IntPtr)num);
						continue;
					case 50:
						if (this.UseStdOpenFixtureB)
						{
							num = (short)1757020179;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_359;
					case 51:
						switch (fixturesNumber)
						{
						case FixturesNumberOption.FixtureA:
							this.Worker.Std2XThru.SetUse(this.UseStd2XThru);
							this.Worker.StdFixturedDut.SetUse(this.UseStdFixturedDut);
							list2 = new List<Tuple<FixtureNames, StandardTypes>>();
							num = (short)1977876485;
							num2 = (int)((IntPtr)num);
							continue;
						case FixturesNumberOption.FixtureAB:
							this.Worker.Std2XThru.SetUse(this.UseStd2XThru);
							this.Worker.StdSecond2XThru.SetUse(this.UseStdSecond2XThru);
							this.Worker.StdFixturedDut.SetUse(this.UseStdFixturedDut);
							list4 = new List<Tuple<FixtureNames, StandardTypes>>();
							num = (short)1018822712;
							num2 = (int)((IntPtr)num);
							continue;
						case FixturesNumberOption.FixtureA1B16:
							this.Worker.StdFixturedDut.SetUse(this.UseStdFixturedDut);
							num = (short)500826113;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)527171600;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 52:
						goto IL_214;
					case 53:
						goto IL_AFC;
					case 54:
						if (!(this.Worker is AFRWorkerDiff2Port))
						{
							num = (short)1306329123;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_69;
					case 56:
						if (this.UseStdOpenFixtureA)
						{
							num = (short)964493355;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_1D6;
					case 57:
						if (!(this.Worker is Class8))
						{
							num = (short)366542913;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_69;
					case 58:
						list4.Add(new Tuple<FixtureNames, StandardTypes>(FixtureNames.FixtureB, StandardTypes.StdShort));
						num = (short)491847706;
						num2 = (int)((IntPtr)num);
						continue;
					case 59:
						goto IL_12F;
					case 60:
						list4.Add(new Tuple<FixtureNames, StandardTypes>(FixtureNames.FixtureA, StandardTypes.StdShort));
						num = (short)57933856;
						num2 = (int)((IntPtr)num);
						continue;
					case 62:
						if (!(this.Worker is AFRWorkerSE1Port))
						{
							num = (short)500039693;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_69;
					case 63:
						this.Worker = new Class7(this);
						num = (short)1671299127;
						num2 = (int)((IntPtr)num);
						continue;
					case 65:
						this.Worker = new Class8(this);
						num = (short)1328545836;
						num2 = (int)((IntPtr)num);
						continue;
					case 66:
						num = (short)873005068;
						num2 = (int)((IntPtr)num);
						continue;
					case 68:
						if (this.UseStdShortFixtureA)
						{
							num = (short)196935740;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					default:
						goto IL_12F;
					}
					num = (short)422838322;
					num2 = (int)((IntPtr)num);
					continue;
					IL_69:
					fixturesNumber = this.FixturesNumber;
					num = (short)77135923;
					num2 = (int)((IntPtr)num);
					continue;
					IL_12F:
					if (!this.NeedNewWorker)
					{
						num = (short)192348170;
						num2 = (int)((IntPtr)num);
						continue;
					}
					this.NeedNewWorker = false;
					num = (short)1632370703;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1D6:
					num = (short)1513160772;
					num2 = (int)((IntPtr)num);
					continue;
					IL_214:
					this.Worker.UseStds(list2.ToArray());
					num = (short)1206452288;
					num2 = (int)((IntPtr)num);
					continue;
					IL_359:
					num = (short)201523228;
					num2 = (int)((IntPtr)num);
					continue;
					IL_387:
					num3++;
					num = (short)309854242;
					num2 = (int)((IntPtr)num);
					continue;
					IL_56C:
					num = (short)1477836827;
					num2 = (int)((IntPtr)num);
					continue;
					IL_69E:
					this.Worker.UseStds(list4.ToArray());
					num = (short)579403809;
					num2 = (int)((IntPtr)num);
					continue;
					IL_912:
					num = (short)1700528135;
					num2 = (int)((IntPtr)num);
					continue;
					IL_525:
					if (this.Worker is Class7)
					{
						goto IL_69;
					}
					num = (short)2133983295;
					num2 = (int)((IntPtr)num);
				}
				return;
				IL_ADF:
				num = (short)854523905;
				if (num == 0)
				{
				}
				throw new NotImplementedException();
				IL_AF6:
				throw new NotImplementedException();
				IL_AFC:
				throw new NotImplementedException();
				IL_B02:
				FixtureNames[] allMeasuringFixturesNames = this.GetAllMeasuringFixturesNames();
				this.CalculatedFixtureChars.Init(allMeasuringFixturesNames);
				this.Worker.CalcFixtureCharsIfAllStandardsMeasured();
				return;
			}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0003AC08 File Offset: 0x00038E08
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0003AC78 File Offset: 0x00038E78
		public double CalculatedThruLengthBetweenLeftRightFixtures
		{
			get
			{
				short num = (short)1113325569;
				if (num == 0)
				{
				}
				num = (short)1694172498;
				short num2 = num;
				num = (short)824247634;
				switch (num2 == num)
				{
				default:
					num = (short)1312489472;
					break;
				case true:
					break;
				}
				num = (short)1187446784;
				if (num == 0)
				{
				}
				return this.double_3;
			}
			set
			{
				short num = (short)888930305;
				if (num == 0)
				{
				}
				num = (short)1961754624;
				num = (short)1621355597;
				short num2 = num;
				num = (short)763620429;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_A1:
					num = (short)896663553;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)260374528;
					if (num == 0)
					{
					}
					num = (short)1655898112;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					default:
						goto IL_98;
					case 1:
						this.CharSettingsChanged();
						num = (short)770834434;
						num3 = (int)((IntPtr)num);
						break;
					case 2:
						goto IL_B4;
					}
				}
				IL_98:
				if (this.double_3 != value)
				{
					goto IL_A1;
				}
				IL_B4:
				this.double_3 = value;
				this.NotifyPropertyChanged("CalculatedThruLengthBetweenLeftRightFixtures");
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0003AD4C File Offset: 0x00038F4C
		public void CalculatedThruLengthBetweenLeftRightFixturesChanged()
		{
			double num2;
			for (;;)
			{
				short num = (short)1337917441;
				if (num != 0)
				{
				}
				num2 = this.Calculated2XThruLength - this.CalculatedThruLengthBetweenLeftRightFixtures;
				num = (short)533200898;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this.CalculatedFixtureChars[FixtureNames.FixtureB].EditedFixtureLength = num2 - this.EditedFixtureALength;
						num = (short)1117716481;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						return;
					case 2:
					{
						if (this.CorrectLength)
						{
							num = (short)1084686340;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.CalculatedFixtureChars[FixtureNames.FixtureA].EditedFixtureLength = num2 * 0.5;
						num = (short)1282549329;
						short num4 = num;
						num = (short)1662068305;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1A6;
						default:
							num = (short)1529020416;
							if (num == 0)
							{
							}
							num = (short)1299972096;
							num = (short)1394016259;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						if (this.FixturesNumber != FixturesNumberOption.FixtureA)
						{
							num = (short)1717305344;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 4:
						this.CalculatedFixtureChars[FixtureNames.FixtureA].EditedFixtureLength = num2 * (this.EditedFixtureALength / (this.EditedFixtureALength + this.EditedFixtureBLength));
						num = (short)71172102;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_1A6;
					case 6:
						if (this.FixturesNumber != FixturesNumberOption.FixtureA)
						{
							num = (short)188481541;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					break;
				}
			}
			IL_1A6:
			this.CalculatedFixtureChars[FixtureNames.FixtureB].EditedFixtureLength = num2 - this.EditedFixtureALength;
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0003AF1C File Offset: 0x0003911C
		public bool IsZeroThruBetweenLeftRightFixtures
		{
			get
			{
				for (;;)
				{
					IL_00:
					short num = (short)1031602179;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = (short)1721237509;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							return true;
						case 2:
							if (Math.Abs(this.CalculatedThruLengthBetweenLeftRightFixtures) <= 5E-324)
							{
								num = (short)1037893633;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return false;
						case 4:
						{
							num = (short)1626931200;
							num = (short)570587214;
							short num3 = num;
							num = (short)228620366;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)272695297;
								if (num == 0)
								{
								}
								num = (short)122355712;
								if (num == 0)
								{
								}
								num = (short)445054978;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 5:
							if (Math.Abs(this.UserSetThruLengthBetweenLeftRightFixtures) <= 5E-324)
							{
								num = (short)1783431172;
								num2 = (int)((IntPtr)num);
								continue;
							}
							return false;
						}
						if (this.ThruTypeBetweenLeftRightFixtures != ThruTypesBetweenFixtures.KnownThru)
						{
							return false;
						}
						num = (short)896598016;
						num2 = (int)((IntPtr)num);
					}
				}
				return true;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0003B058 File Offset: 0x00039258
		public double EditedFixtureALength
		{
			get
			{
				while (this.CalculatedFixtureChars.Contains(FixtureNames.FixtureA))
				{
					short num = (short)196237297;
					short num2 = num;
					num = (short)1606113265;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					case 1:
						break;
					default:
						num = (short)1565065216;
						break;
					}
					num = (short)458424321;
					if (num == 0)
					{
					}
					num = (short)41549824;
					if (num == 0)
					{
					}
					return this.CalculatedFixtureChars[FixtureNames.FixtureA].EditedFixtureLength;
				}
				return 0.0;
			}
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0003B0EC File Offset: 0x000392EC
		public void CalculatedFixtureALengthChanged(FixtureNames fixName)
		{
			short num = (short)802422784;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_178;
				case 2:
					return;
				case 3:
				{
					if (!this.CorrectLength)
					{
						num = (short)818348039;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)790888449;
					if (num == 0)
					{
					}
					num = (short)1311080673;
					short num3 = num;
					num = (short)673677537;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)540737536;
						if (num == 0)
						{
						}
						num = (short)2023817217;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 4:
					num = (short)660013056;
					this.CalculatedFixtureChars[FixtureNames.FixtureB].EditedFixtureLength = this.EditedFixtureALength;
					num = (short)1674706952;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					if (!this.UseStd2XThru)
					{
						num = (short)538968066;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1561985027;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					return;
				case 7:
					if (!this.IsOnlyOneFixture)
					{
						num = (short)1281687556;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_1A0;
				case 8:
					goto IL_1A0;
				}
				if (fixName != FixtureNames.FixtureA)
				{
					num = (short)729350150;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1205731333;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_178:
			this.CalculatedFixtureChars[FixtureNames.FixtureB].EditedFixtureLength = this.Calculated2XThruLength - this.CalculatedThruLengthBetweenLeftRightFixtures - this.EditedFixtureALength;
			return;
			IL_1A0:
			this.CalculatedThruLengthBetweenLeftRightFixtures = this.Calculated2XThruLength - this.EditedFixtureALength * 2.0;
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0003B2B8 File Offset: 0x000394B8
		public double EditedFixtureBLength
		{
			get
			{
				while (this.CalculatedFixtureChars.Contains(FixtureNames.FixtureB))
				{
					short num = (short)312475649;
					if (num == 0)
					{
					}
					num = (short)1352925184;
					num = (short)1477971591;
					short num2 = num;
					num = (short)1725763207;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)54722560;
						if (num == 0)
						{
						}
						return this.CalculatedFixtureChars[FixtureNames.FixtureB].EditedFixtureLength;
					}
				}
				return 0.0;
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0003B34C File Offset: 0x0003954C
		public void CalculatedFixtureBLengthChanged(FixtureNames fixName)
		{
			short num = (short)171114499;
			int num2 = (int)((IntPtr)num);
			CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_B7;
				case 1:
					goto IL_10B;
				case 2:
					if (this.CorrectLength)
					{
						num = (short)496697345;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_126;
				case 4:
					goto IL_14D;
				case 5:
					if (!this.UseStd2XThru)
					{
						num = (short)1362755588;
						num2 = (int)((IntPtr)num);
						continue;
					}
					calculatedFixtureCharacteristics = this.CalculatedFixtureChars[FixtureNames.FixtureA];
					num = (short)1312161794;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (fixName != FixtureNames.FixtureB)
				{
					num = (short)1601306624;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)396886021;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_B7:
			num = (short)68550657;
			if (num == 0)
			{
			}
			num = (short)776535226;
			short num3 = num;
			num = (short)218102970;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_126:
				calculatedFixtureCharacteristics.EditedFixtureLength = this.EditedFixtureBLength;
				this.CalculatedThruLengthBetweenLeftRightFixtures = this.Calculated2XThruLength - this.EditedFixtureALength - this.EditedFixtureBLength;
				return;
			default:
				num = (short)251199488;
				if (num == 0)
				{
				}
				return;
			}
			IL_10B:
			calculatedFixtureCharacteristics.EditedFixtureLength = this.Calculated2XThruLength - this.CalculatedThruLengthBetweenLeftRightFixtures - this.EditedFixtureBLength;
			return;
			IL_14D:
			num = (short)1806237696;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0003B4B0 File Offset: 0x000396B0
		// (set) Token: 0x06000316 RID: 790 RVA: 0x0003B520 File Offset: 0x00039720
		public double Calculated2XThruLength
		{
			get
			{
				short num = (short)2022226019;
				short num2 = num;
				num = (short)1828829283;
				switch (num2 == num)
				{
				default:
					num = (short)1781923840;
					num = (short)73203712;
					if (num == 0)
					{
					}
					num = (short)473956353;
					if (num == 0)
					{
					}
					return this.double_4;
				}
			}
			set
			{
				short num = (short)1281680980;
				short num2 = num;
				num = (short)970581588;
				switch (num2 == num)
				{
				default:
					num = (short)585302016;
					num = (short)1836187648;
					if (num == 0)
					{
					}
					num = (short)160169985;
					if (num == 0)
					{
					}
					this.double_4 = value;
					this.NotifyPropertyChanged("Calculated2XThruLength");
					return;
				}
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0003B59C File Offset: 0x0003979C
		public void StandardsLengthCalculated()
		{
			short num = (short)359923713;
			int num2 = (int)((IntPtr)num);
			double editedFixtureALength;
			double calculatedThruLengthBetweenLeftRightFixtures;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					editedFixtureALength = this.EditedFixtureALength;
					calculatedThruLengthBetweenLeftRightFixtures = this.CalculatedThruLengthBetweenLeftRightFixtures;
					num = (short)1996750851;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
				{
					num = (short)2110007168;
					short num3 = num;
					num = (short)1092364160;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)612302848;
						if (num == 0)
						{
							goto IL_90;
						}
						goto IL_90;
					}
					break;
				}
				case 2:
					goto IL_F2;
				case 3:
					num = (short)132448257;
					if (num == 0)
					{
					}
					num = (short)2144337920;
					if (this.IsOnlyOneFixture)
					{
						num = (short)1585709058;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_FE;
				default:
					goto IL_90;
				}
				IL_98:
				num = (short)1732116480;
				num2 = (int)((IntPtr)num);
				continue;
				IL_90:
				if (this.UseStd2XThru)
				{
					goto IL_98;
				}
				break;
			}
			this.Calculated2XThruLength = 0.0;
			return;
			IL_F2:
			this.Calculated2XThruLength = editedFixtureALength + calculatedThruLengthBetweenLeftRightFixtures + editedFixtureALength;
			return;
			IL_FE:
			double editedFixtureBLength = this.EditedFixtureBLength;
			this.Calculated2XThruLength = editedFixtureALength + calculatedThruLengthBetweenLeftRightFixtures + editedFixtureBLength;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0003B6BC File Offset: 0x000398BC
		private void method_14()
		{
			for (;;)
			{
				this.CalculatedThruLengthBetweenLeftRightFixtures = 0.0;
				this.Calculated2XThruLength = 0.0;
				CalculatedFixtureCharacteristics[] array = this.CalculatedFixtureChars.ToArray();
				int num = 0;
				short num2 = (short)2030567425;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					num2 = (short)154494008;
					short num4 = num2;
					num2 = (short)551314488;
					switch ((num4 == num2) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_4F;
					default:
						goto IL_4F;
					}
					IL_06:
					if (num >= array.Length)
					{
						num2 = (short)382074883;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					array[num].ResetFixtureLength();
					num++;
					num2 = (short)679608321;
					if (num2 == 0)
					{
					}
					num2 = (short)272498690;
					num3 = (int)((IntPtr)num2);
					continue;
					IL_4F:
					num2 = (short)1154023424;
					if (num2 == 0)
					{
					}
					switch (num3)
					{
					case 0:
						goto IL_06;
					case 1:
						goto IL_81;
					case 2:
						num2 = (short)1309736960;
						goto IL_81;
					case 3:
						return;
					}
					break;
					IL_81:
					num2 = (short)1698299904;
					num3 = (int)((IntPtr)num2);
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0003B7D0 File Offset: 0x000399D0
		// (set) Token: 0x0600031A RID: 794 RVA: 0x0003B840 File Offset: 0x00039A40
		public string MeasurementsFileFolder
		{
			get
			{
				short num = (short)1564137929;
				short num2 = num;
				num = (short)710138313;
				switch (num2 == num)
				{
				default:
					num = (short)1752367104;
					num = (short)1285881856;
					if (num == 0)
					{
					}
					num = (short)603455489;
					if (num == 0)
					{
					}
					return this.string_4;
				}
			}
			set
			{
				short num = (short)2025317272;
				short num2 = num;
				num = (short)1389421464;
				switch (num2 == num)
				{
				default:
					num = (short)1413414912;
					num = (short)1281622017;
					if (num == 0)
					{
					}
					num = (short)27721728;
					if (num == 0)
					{
					}
					this.string_4 = value;
					this.NotifyPropertyChanged("MeasurementsFileFolder");
					return;
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0003B8BC File Offset: 0x00039ABC
		// (set) Token: 0x0600031C RID: 796 RVA: 0x0003B92C File Offset: 0x00039B2C
		public string MeasurementsFileBaseName
		{
			get
			{
				short num = (short)1216525871;
				short num2 = num;
				num = (short)2099689007;
				switch (num2 == num)
				{
				default:
					num = (short)703725568;
					num = (short)352387073;
					if (num == 0)
					{
					}
					num = (short)1501757440;
					if (num == 0)
					{
					}
					return this.string_5;
				}
			}
			set
			{
				short num = (short)1519061698;
				short num2 = num;
				num = (short)495258306;
				switch (num2 == num)
				{
				default:
					num = (short)405602304;
					num = (short)256311296;
					if (num == 0)
					{
					}
					num = (short)303104001;
					if (num == 0)
					{
					}
					this.string_5 = value;
					this.NotifyPropertyChanged("MeasurementsFileBaseName");
					return;
				}
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0003B9A8 File Offset: 0x00039BA8
		public string[] SaveMeasuredStandards()
		{
			short num = (short)1387200513;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (this.Worker != null)
					{
						goto IL_164;
					}
					num = (short)793020092;
					short num3 = num;
					num = (short)982550204;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_17C;
					default:
						num = (short)1117126657;
						if (num == 0)
						{
						}
						num = (short)1865547776;
						if (num == 0)
						{
						}
						num = (short)1202978816;
						num = (short)1209270276;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					if (string.IsNullOrWhiteSpace(this.MeasurementsFileBaseName))
					{
						num = (short)699727879;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1331625984;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_17C;
				case 4:
					goto IL_192;
				case 5:
					num = (short)907476998;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					if (!Directory.Exists(this.MeasurementsFileFolder))
					{
						num = (short)377028611;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)504627202;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					goto IL_187;
				}
				if (string.IsNullOrWhiteSpace(this.MeasurementsFileFolder))
				{
					goto IL_17C;
				}
				num = (short)1980104709;
				num2 = (int)((IntPtr)num);
			}
			IL_164:
			return this.Worker.SaveMeasuredStandards(this.MeasurementsFileFolder, this.MeasurementsFileBaseName);
			IL_17C:
			throw new Exception("Standard measurement directory does not exit.");
			IL_187:
			throw new Exception("Standard measurement file base name is empty.");
			IL_192:
			return new string[0];
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0003BB50 File Offset: 0x00039D50
		public string[] SaveMeasuredStandards_PeekFileNames()
		{
			short num = (short)1969422337;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (this.Worker != null)
					{
						goto IL_144;
					}
					num = (short)1583438697;
					short num3 = num;
					num = (short)614882153;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_15C;
					default:
						num = (short)1170866176;
						if (num == 0)
						{
						}
						num = (short)1256718340;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 2:
					if (string.IsNullOrWhiteSpace(this.MeasurementsFileBaseName))
					{
						num = (short)388825095;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1447231488;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					goto IL_15C;
				case 4:
					goto IL_183;
				case 5:
					num = (short)1904934918;
					num2 = (int)((IntPtr)num);
					continue;
				case 6:
					if (!Directory.Exists(this.MeasurementsFileFolder))
					{
						num = (short)2083848195;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2060779522;
					num2 = (int)((IntPtr)num);
					continue;
				case 7:
					goto IL_167;
				}
				if (string.IsNullOrWhiteSpace(this.MeasurementsFileFolder))
				{
					goto IL_15C;
				}
				num = (short)351272965;
				num2 = (int)((IntPtr)num);
			}
			IL_144:
			return this.Worker.SaveMeasuredStandards_PeekFileNames(this.MeasurementsFileFolder, this.MeasurementsFileBaseName);
			IL_15C:
			throw new Exception("Standard measurement directory does not exit.");
			IL_167:
			num = (short)968097793;
			if (num == 0)
			{
			}
			throw new Exception("Standard measurement file base name is empty.");
			IL_183:
			num = (short)1820655616;
			return new string[0];
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0003BCF0 File Offset: 0x00039EF0
		public bool AllStandardsMeasured
		{
			get
			{
				while (this.Worker == null)
				{
					short num = (short)1419694904;
					short num2 = num;
					num = (short)1584386872;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					case 1:
						break;
					default:
						num = (short)855375872;
						break;
					}
					num = (short)496631809;
					if (num == 0)
					{
					}
					num = (short)1513881600;
					if (num == 0)
					{
					}
					return false;
				}
				return this.Worker.HaveAllStdsLoadedOrMeasured();
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0003BD70 File Offset: 0x00039F70
		public CalculatedFixtureCharacteristicsCollection CalculatedFixtureChars
		{
			get
			{
				short num = (short)977324604;
				short num2 = num;
				num = (short)1109641788;
				switch (num2 == num)
				{
				default:
					num = (short)234749952;
					num = (short)1882849281;
					if (num == 0)
					{
					}
					num = (short)1105592320;
					if (num == 0)
					{
					}
					return this.calculatedFixtureCharacteristicsCollection_0;
				}
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0003BDE0 File Offset: 0x00039FE0
		public void ResetTimeDomainSettings()
		{
			short num = (short)1224383386;
			short num2 = num;
			num = (short)1853397914;
			switch (num2 == num)
			{
			default:
				num = (short)1660944384;
				num = (short)885391361;
				if (num == 0)
				{
				}
				num = (short)221184000;
				if (num == 0)
				{
				}
				TimeDomain.TDWinBeta = null;
				return;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0003BE54 File Offset: 0x0003A054
		// (set) Token: 0x06000323 RID: 803 RVA: 0x0003BEC4 File Offset: 0x0003A0C4
		public bool NeedReCharacterize
		{
			get
			{
				short num = (short)2065747649;
				short num2 = num;
				num = (short)646041281;
				switch (num2 == num)
				{
				default:
					num = (short)967049216;
					num = (short)1894383617;
					if (num == 0)
					{
					}
					num = (short)307101696;
					if (num == 0)
					{
					}
					return this.bool_15;
				}
			}
			set
			{
				short num = (short)1690084199;
				short num2 = num;
				num = (short)621257575;
				switch (num2 == num)
				{
				default:
					num = (short)886112256;
					num = (short)1864630272;
					if (num == 0)
					{
					}
					num = (short)252968961;
					if (num == 0)
					{
					}
					this.bool_15 = value;
					return;
				}
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0003BF34 File Offset: 0x0003A134
		public void CharSettingsChanged()
		{
			short num = (short)1579020295;
			short num2 = num;
			num = (short)1488449543;
			switch (num2 == num)
			{
			default:
				num = (short)1850933248;
				num = (short)1035862017;
				if (num == 0)
				{
				}
				num = (short)1769930752;
				if (num == 0)
				{
				}
				this.NeedReCharacterize = true;
				return;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0003BFA4 File Offset: 0x0003A1A4
		// (set) Token: 0x06000326 RID: 806 RVA: 0x0003C014 File Offset: 0x0003A214
		public bool NeedNewWorker
		{
			get
			{
				short num = (short)1724375874;
				short num2 = num;
				num = (short)1508631362;
				switch (num2 == num)
				{
				default:
					num = (short)513343488;
					num = (short)1515913216;
					if (num == 0)
					{
					}
					num = (short)587726849;
					if (num == 0)
					{
					}
					return this.bool_16;
				}
			}
			private set
			{
				short num = (short)1585119233;
				if (num == 0)
				{
				}
				num = (short)1828933598;
				short num2 = num;
				num = (short)1369526238;
				switch (num2 == num)
				{
				default:
					num = (short)1987313664;
					break;
				case true:
					break;
				}
				num = (short)1243086848;
				if (num == 0)
				{
				}
				this.bool_16 = value;
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0003C084 File Offset: 0x0003A284
		public void WorkerChanged()
		{
			short num = (short)264182494;
			short num2 = num;
			num = (short)1527913182;
			switch (num2 == num)
			{
			default:
				num = (short)1021968384;
				num = (short)2139619329;
				if (num == 0)
				{
				}
				num = (short)62259200;
				if (num == 0)
				{
				}
				this.NeedNewWorker = true;
				this.NeedReCharacterize = true;
				return;
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0003C0FC File Offset: 0x0003A2FC
		internal OnePortCharacterizationArgs method_15(FixtureNames fixtureNames_0)
		{
			short num = (short)1150877696;
			switch (num)
			{
			}
			double item;
			double[] freqs;
			GateTransformModeOption gatingTransformMode;
			double item2;
			double item3;
			double item4;
			double item5;
			double item6;
			for (;;)
			{
				CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = this.CalculatedFixtureChars[fixtureNames_0];
				double fixLenNs = calculatedFixtureCharacteristics.CalculatedFixturelength;
				num = (short)352124928;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (calculatedFixtureCharacteristics.FixtureLengthChanged)
						{
							num = (short)263520263;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_57;
					case 1:
						num = (short)771358720;
						if (calculatedFixtureCharacteristics.GateStopA11 > 0.0)
						{
							num = (short)1670184966;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 2:
						if (Math.Abs(calculatedFixtureCharacteristics.GateStopA11 - item) > 5E-324)
						{
							num = (short)1414922244;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_21;
					case 3:
						goto IL_57;
					case 4:
						goto IL_136;
					case 5:
						if (!calculatedFixtureCharacteristics.GatingChanged)
						{
							num = (short)1700265992;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_136;
					case 6:
						num = (short)2016935938;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						fixLenNs = calculatedFixtureCharacteristics.EditedFixtureLength;
						num = (short)997982211;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						num = (short)1757478913;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						goto IL_21;
					}
					break;
					IL_57:
					freqs = this.Worker.Freqs;
					gatingTransformMode = this.Worker.GatingTransformMode;
					Tuple<double, double> tuple = OnePortCharGateStartStop.Get_S11fix_Default(freqs, fixLenNs, gatingTransformMode);
					item2 = tuple.Item1;
					item = tuple.Item2;
					Tuple<double, double> tuple2 = OnePortCharGateStartStop.Get_S21fix_Default(freqs, fixLenNs, gatingTransformMode);
					item3 = tuple2.Item1;
					item4 = tuple2.Item2;
					Tuple<double, double> tuple3 = OnePortCharGateStartStop.Get_S22fix_Default(freqs, fixLenNs, gatingTransformMode);
					item5 = tuple3.Item1;
					item6 = tuple3.Item2;
					num = (short)1535639557;
					num2 = (int)((IntPtr)num);
					continue;
					IL_21:
					num = (short)1382513510;
					short num3 = num;
					num = (short)744520550;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_57;
					}
					goto Block_2;
					IL_136:
					Tuple<double, double> tuple4 = OnePortCharGateStartStop.Get_S11fix(calculatedFixtureCharacteristics.GateStopA11, fixLenNs);
					item2 = tuple4.Item1;
					item = tuple4.Item2;
					Tuple<double, double> tuple5 = OnePortCharGateStartStop.Get_S21fix(calculatedFixtureCharacteristics.GateStopA11, fixLenNs);
					item3 = tuple5.Item1;
					item4 = tuple5.Item2;
					num = (short)1479606281;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_2:
			num = (short)688324609;
			if (num == 0)
			{
			}
			num = (short)1318322176;
			if (num == 0)
			{
			}
			return new OnePortCharacterizationArgs
			{
				FreqsMHz = freqs,
				Gamma = 1.0,
				IsBandLimitDevice = this.IsBandLimitedDevice,
				GatingTransformMode = gatingTransformMode,
				GateS11Start = item2,
				GateS11Stop = item,
				GateS21Start = item3,
				GateS21Stop = item4,
				GateS22Start = item5,
				GateS22Stop = item6
			};
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0003C3E0 File Offset: 0x0003A5E0
		internal CharacterizeUsingThruArgs method_16()
		{
			CharacterizeUsingThruArgs characterizeUsingThruArgs;
			for (;;)
			{
				characterizeUsingThruArgs = new CharacterizeUsingThruArgs();
				characterizeUsingThruArgs.FreqsMHz = this.Worker.Freqs;
				characterizeUsingThruArgs.ThruLen = this.Worker.Measured2XThruLength;
				characterizeUsingThruArgs.FixALen = this.EditedFixtureALength;
				characterizeUsingThruArgs.FixAGate = this.method_17(FixtureNames.FixtureA);
				short num = (short)379584513;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)724956110;
					short num3 = num;
					num = (short)1019474894;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_61;
					default:
						goto IL_61;
					}
					IL_06:
					if (this.IsOnlyOneFixture)
					{
						num = (short)1731395584;
						num2 = (int)((IntPtr)num);
						continue;
					}
					characterizeUsingThruArgs.FixBLen = this.EditedFixtureBLength;
					characterizeUsingThruArgs.FixBGate = this.method_17(FixtureNames.FixtureB);
					num = (short)1369047041;
					if (num == 0)
					{
					}
					num = (short)1022754819;
					num2 = (int)((IntPtr)num);
					continue;
					IL_61:
					num = (short)1136132096;
					if (num == 0)
					{
					}
					switch (num2)
					{
					case 0:
						num = (short)1778384896;
						characterizeUsingThruArgs.FixBLen = characterizeUsingThruArgs.FixALen;
						characterizeUsingThruArgs.FixBGate = characterizeUsingThruArgs.FixAGate;
						num = (short)1553596418;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_06;
					case 2:
					case 3:
						goto IL_149;
					}
					break;
				}
			}
			IL_149:
			characterizeUsingThruArgs.CorrectMatch = this.CorrectMatch;
			characterizeUsingThruArgs.IsBandLimitedDevice = this.IsBandLimitedDevice;
			characterizeUsingThruArgs.GatingTransMode = this.Worker.GatingTransformMode;
			return characterizeUsingThruArgs;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0003C560 File Offset: 0x0003A760
		internal double method_17(FixtureNames fixtureNames_0)
		{
			double result;
			for (;;)
			{
				short num = (short)665845760;
				result = 0.0;
				num = (short)1260257281;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
					switch (num2)
					{
					case 0:
					case 4:
					case 6:
						goto IL_80;
					case 1:
						if (fixtureNames_0 != FixtureNames.FixtureA)
						{
							num = (short)1514930178;
							num2 = (int)((IntPtr)num);
							continue;
						}
						result = this.EditedFixtureALength;
						num = (short)1999634436;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)1576992773;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						num = (short)248971274;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						if (fixtureNames_0 != FixtureNames.FixtureB)
						{
							num = (short)1939013643;
							num2 = (int)((IntPtr)num);
							continue;
						}
						result = this.EditedFixtureBLength;
						num = (short)1043070977;
						if (num == 0)
						{
						}
						num = (short)480374909;
						short num3 = num;
						num = (short)1122168957;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_80;
						default:
							num = (short)371064832;
							if (num == 0)
							{
							}
							num = (short)1113587718;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 7:
						result = calculatedFixtureCharacteristics.GateStopA11 / 2.0;
						num = (short)1304690696;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						return result;
					case 9:
						if (calculatedFixtureCharacteristics != null)
						{
							num = (short)1615659011;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 10:
						if (calculatedFixtureCharacteristics.GatingChanged)
						{
							num = (short)1207042055;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return result;
					case 11:
						num = (short)777453568;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_80:
					calculatedFixtureCharacteristics = this.CalculatedFixtureChars[fixtureNames_0];
					num = (short)162660361;
					num2 = (int)((IntPtr)num);
				}
			}
			return result;
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0003C748 File Offset: 0x0003A948
		// (set) Token: 0x0600032C RID: 812 RVA: 0x0003C8A0 File Offset: 0x0003AAA0
		public double ZfixA
		{
			get
			{
				short num = (short)1798438915;
				int num2 = (int)((IntPtr)num);
				CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						calculatedFixtureCharacteristics = this.CalculatedFixtureChars[FixtureNames.FixtureA];
						num = (short)1679287224;
						short num3 = num;
						num = (short)18539448;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_119;
						default:
							num = (short)930545664;
							if (num == 0)
							{
							}
							num = (short)1623523333;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_10F;
					case 2:
						if (this.IsDifferential)
						{
							num = (short)1216348161;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_119;
					case 4:
						goto IL_13D;
					case 5:
						if (this.IsDifferential)
						{
							num = (short)1427832836;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_144;
					}
					if (this.CalculatedFixtureChars.Contains(FixtureNames.FixtureA))
					{
						num = (short)1221525504;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1667563522;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_10F:
				return 100.0;
				IL_119:
				num = (short)1272905728;
				num = (short)1558773761;
				if (num == 0)
				{
				}
				return 50.0;
				IL_13D:
				return calculatedFixtureCharacteristics.ZDiff;
				IL_144:
				return calculatedFixtureCharacteristics.ZSe;
			}
			set
			{
				for (;;)
				{
					CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = this.CalculatedFixtureChars[FixtureNames.FixtureA];
					short num = (short)398589953;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						num = (short)984768208;
						short num3 = num;
						num = (short)2045992656;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						case 1:
							goto IL_3B;
						default:
							goto IL_3B;
						}
						IL_06:
						if (this.IsDifferential)
						{
							num = (short)198705152;
							num2 = (int)((IntPtr)num);
							continue;
						}
						calculatedFixtureCharacteristics.ZSe = value;
						num = (short)396361731;
						num2 = (int)((IntPtr)num);
						continue;
						IL_3B:
						num = (short)306249729;
						if (num == 0)
						{
						}
						num = (short)289996800;
						if (num == 0)
						{
						}
						switch (num2)
						{
						case 0:
							num = (short)362545152;
							calculatedFixtureCharacteristics.ZDiff = value;
							num = (short)41549826;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_06;
						case 2:
						case 3:
							goto IL_EC;
						}
						break;
					}
				}
				IL_EC:
				this.NotifyPropertyChanged("ZfixA");
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0003C9A4 File Offset: 0x0003ABA4
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0003CA38 File Offset: 0x0003AC38
		public double ZfixAcomn
		{
			get
			{
				while (this.CalculatedFixtureChars.Contains(FixtureNames.FixtureA))
				{
					short num = (short)513343489;
					if (num == 0)
					{
					}
					num = (short)200146944;
					num = (short)1914722687;
					short num2 = num;
					num = (short)5921151;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)846200832;
						if (num == 0)
						{
						}
						return this.CalculatedFixtureChars[FixtureNames.FixtureA].Zcomn;
					}
				}
				return 25.0;
			}
			set
			{
				short num = (short)1636238978;
				short num2 = num;
				num = (short)306120322;
				switch (num2 == num)
				{
				default:
					num = (short)2137849856;
					num = (short)1356988417;
					if (num == 0)
					{
					}
					num = (short)1068236800;
					if (num == 0)
					{
					}
					this.CalculatedFixtureChars[FixtureNames.FixtureA].Zcomn = value;
					this.NotifyPropertyChanged("ZfixAcomn");
					return;
				}
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0003CAC0 File Offset: 0x0003ACC0
		// (set) Token: 0x06000330 RID: 816 RVA: 0x0003CC1C File Offset: 0x0003AE1C
		public double ZfixB
		{
			get
			{
				short num = (short)71892995;
				int num2 = (int)((IntPtr)num);
				CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						calculatedFixtureCharacteristics = this.CalculatedFixtureChars[FixtureNames.FixtureB];
						num = (short)1295018246;
						short num3 = num;
						num = (short)2016962822;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_12D;
						default:
							num = (short)813694977;
							if (num == 0)
							{
							}
							num = (short)1914503168;
							if (num == 0)
							{
							}
							num = (short)859766789;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						goto IL_123;
					case 2:
						if (this.IsDifferential)
						{
							num = (short)2053242881;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_12D;
					case 4:
						goto IL_137;
					case 5:
						if (this.IsDifferential)
						{
							num = (short)1647771652;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_147;
					}
					if (this.CalculatedFixtureChars.Contains(FixtureNames.FixtureB))
					{
						num = (short)431620096;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)766967810;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_123:
				return 100.0;
				IL_12D:
				return 50.0;
				IL_137:
				num = (short)1597046784;
				return calculatedFixtureCharacteristics.ZDiff;
				IL_147:
				return calculatedFixtureCharacteristics.ZSe;
			}
			set
			{
				short num = (short)66584578;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 3:
						break;
					case 1:
						return;
					case 2:
					{
						num = (short)987736526;
						short num3 = num;
						num = (short)1287760334;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)979238912;
							if (num == 0)
							{
								goto IL_108;
							}
							goto IL_108;
						}
						break;
					}
					case 4:
					{
						CalculatedFixtureCharacteristics calculatedFixtureCharacteristics = this.CalculatedFixtureChars[FixtureNames.FixtureB];
						num = (short)175898630;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
					{
						CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
						calculatedFixtureCharacteristics.ZDiff = value;
						num = (short)1171980288;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
					{
						num = (short)490274817;
						if (num == 0)
						{
						}
						if (this.IsDifferential)
						{
							num = (short)346488837;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1568014336;
						CalculatedFixtureCharacteristics calculatedFixtureCharacteristics;
						calculatedFixtureCharacteristics.ZSe = value;
						num = (short)2043936771;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_108;
					}
					this.NotifyPropertyChanged("ZfixB");
					num = (short)1729429505;
					num2 = (int)((IntPtr)num);
					continue;
					IL_108:
					if (!this.CalculatedFixtureChars.Contains(FixtureNames.FixtureB))
					{
						break;
					}
					num = (short)889913348;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0003CD74 File Offset: 0x0003AF74
		// (set) Token: 0x06000332 RID: 818 RVA: 0x0003CE08 File Offset: 0x0003B008
		public double ZfixBcomn
		{
			get
			{
				while (this.CalculatedFixtureChars.Contains(FixtureNames.FixtureB))
				{
					short num = (short)803750420;
					short num2 = num;
					num = (short)1475691028;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					case 1:
						break;
					default:
						num = (short)769720320;
						break;
					}
					num = (short)26869760;
					if (num == 0)
					{
					}
					num = (short)2028404737;
					if (num == 0)
					{
					}
					return this.CalculatedFixtureChars[FixtureNames.FixtureB].Zcomn;
				}
				return 25.0;
			}
			set
			{
				short num = (short)1835346703;
				short num2 = num;
				num = (short)1033972495;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_BF:
					num = (short)1872429057;
					num3 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_3A;
				default:
					num = (short)1284571136;
					goto IL_3A;
				}
				for (;;)
				{
					IL_8C:
					switch (num3)
					{
					case 0:
						goto IL_A0;
					case 1:
						this.CalculatedFixtureChars[FixtureNames.FixtureB].Zcomn = value;
						this.NotifyPropertyChanged("ZfixBcomn");
						num = (short)1364721666;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						return;
					}
					break;
				}
				goto IL_B1;
				IL_A0:
				num = (short)2051735553;
				if (num == 0)
				{
				}
				IL_B1:
				if (this.CalculatedFixtureChars.Contains(FixtureNames.FixtureB))
				{
					goto IL_BF;
				}
				return;
				IL_3A:
				num = (short)1456603136;
				if (num == 0)
				{
				}
				num = (short)1110769664;
				num3 = (int)((IntPtr)num);
				goto IL_8C;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0003CEE8 File Offset: 0x0003B0E8
		public bool ForceEqualZAZB
		{
			get
			{
				short num = (short)419233795;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (Math.Abs(this.CalculatedThruLengthBetweenLeftRightFixtures) > 5E-324)
						{
							goto IL_D4;
						}
						num = (short)1775358683;
						short num3 = num;
						num = (short)1350095579;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)390397952;
							if (num == 0)
							{
							}
							num = (short)1790181392;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						num = (short)1978990598;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						return false;
					case 3:
						goto IL_18C;
					case 4:
						if (this.UseStd2XThru)
						{
							num = (short)15990793;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D4;
					case 5:
						if (this.IsMultiFixturesCharacterization)
						{
							num = (short)638124034;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)75825156;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (!this.CorrectLength)
						{
							num = (short)385548303;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 7:
						goto IL_291;
					case 8:
						num = (short)428605453;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						num = (short)125960202;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						break;
					case 11:
						return true;
					case 12:
						if (!this.CorrectMatch)
						{
							num = (short)1549008897;
							if (num == 0)
							{
							}
							num = (short)1006632961;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 13:
						if (!this.UseStdSecond2XThru)
						{
							num = (short)1056899083;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					case 14:
						num = (short)1125122048;
						num2 = (int)((IntPtr)num);
						continue;
					case 15:
						num = (short)517341201;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						return true;
					case 17:
						if (!this.UseStd2XThru)
						{
							num = (short)317849608;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return false;
					default:
						goto IL_18C;
					}
					if (!this.UseStdSecond2XThru)
					{
						num = (short)362741774;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_D4:
					num = (short)1943535628;
					num2 = (int)((IntPtr)num);
					continue;
					IL_18C:
					if (this.IsOnlyOneFixture)
					{
						num = (short)2137980935;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)405340165;
						num2 = (int)((IntPtr)num);
					}
				}
				return false;
				IL_291:
				num = (short)428998656;
				return false;
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0003D198 File Offset: 0x0003B398
		public int[] GetDeembeddingPnaPorts()
		{
			short num;
			int[] result;
			try
			{
				num = (short)348651520;
				switch (num)
				{
				}
				for (;;)
				{
					List<int[]> list = new List<int[]>();
					num = (short)1586167812;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						int num4;
						int count;
						int[] array;
						List<int> list2;
						switch (num2)
						{
						case 0:
							try
							{
								num = (short)96665600;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 2:
									{
										int[] calibratedPortsOfChannel;
										if (calibratedPortsOfChannel != null)
										{
											num = (short)1798111239;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									}
									case 3:
										goto IL_65A;
									case 4:
									{
										List<DeembedChannel>.Enumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num = (short)1161232394;
											num2 = (int)((IntPtr)num);
											continue;
										}
										DeembedChannel deembedChannel = enumerator.Current;
										num = (short)266665992;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 5:
									{
										DeembedChannel deembedChannel;
										int[] calibratedPortsOfChannel = this.thePna.GetCalibratedPortsOfChannel(deembedChannel.ChanNum);
										num = (short)1377370114;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 6:
									{
										int[] calibratedPortsOfChannel;
										list.Add(calibratedPortsOfChannel);
										num = (short)1620770817;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 7:
										num = (short)1599799305;
										num2 = (int)((IntPtr)num);
										continue;
									case 8:
										if (this.thePna != null)
										{
											num = (short)256442373;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									case 9:
									{
										int[] calibratedPortsOfChannel;
										if (calibratedPortsOfChannel.Length != 0)
										{
											num = (short)1727266822;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									}
									case 10:
										num = (short)379518979;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)434503684;
									num2 = (int)((IntPtr)num);
								}
								IL_65A:;
							}
							finally
							{
								List<DeembedChannel>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							goto IL_66A;
						case 1:
							goto IL_4D4;
						case 2:
							try
							{
								num = (short)871628800;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									int[] ports;
									switch (num2)
									{
									case 0:
										goto IL_3AA;
									case 1:
									{
										num = (short)1797544354;
										short num3 = num;
										num = (short)728783266;
										switch ((num3 == num) ? 1 : 0)
										{
										case 0:
										case 2:
											break;
										default:
											num = (short)167772160;
											if (num != 0)
											{
												goto IL_3AA;
											}
											goto IL_3AA;
										}
										break;
									}
									case 2:
										if (ports == null)
										{
											num = (short)66322439;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_3EF;
									case 3:
										goto IL_4C1;
									case 4:
										if (this.thePna != null)
										{
											num = (short)1211891722;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_3AA;
									case 5:
										goto IL_3EF;
									case 6:
										num = (short)1607204867;
										num2 = (int)((IntPtr)num);
										continue;
									case 7:
										num = (short)1283981320;
										num2 = (int)((IntPtr)num);
										continue;
									case 8:
										if (ports.Length == 0)
										{
											goto IL_3AA;
										}
										break;
									case 9:
									{
										List<DeembedCalSetItem>.Enumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num = (short)590086150;
											num2 = (int)((IntPtr)num);
											continue;
										}
										DeembedCalSetItem deembedCalSetItem = enumerator2.Current;
										num = (short)163643396;
										num2 = (int)((IntPtr)num);
										continue;
									}
									case 10:
									{
										DeembedCalSetItem deembedCalSetItem;
										ports = deembedCalSetItem.Ports;
										num = (short)411959298;
										num2 = (int)((IntPtr)num);
										continue;
									}
									default:
										goto IL_3AA;
									}
									num = (short)513081349;
									num2 = (int)((IntPtr)num);
									continue;
									IL_3AA:
									num = (short)1479147529;
									num2 = (int)((IntPtr)num);
									continue;
									IL_3EF:
									list.Add(ports);
									num = (short)682622977;
									num2 = (int)((IntPtr)num);
								}
								IL_4C1:
								goto IL_66A;
							}
							finally
							{
								List<DeembedCalSetItem>.Enumerator enumerator2;
								((IDisposable)enumerator2).Dispose();
							}
							goto IL_4D4;
						case 3:
						{
							List<DeembedChannel>.Enumerator enumerator = this.GetChannelsTobeDeembedded().GetEnumerator();
							num = (short)652738560;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 4:
						{
							if (this.DeembedFromWhere == DeembedFromWhereOption.Channels)
							{
								num = (short)460259331;
								num2 = (int)((IntPtr)num);
								continue;
							}
							List<DeembedCalSetItem>.Enumerator enumerator2 = this.GetCalSetsTobeDeembedded().GetEnumerator();
							num = (short)1286078466;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 5:
							goto IL_6B0;
						case 6:
						case 9:
							num = (short)1159135242;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
						case 11:
							num = (short)1355153421;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							num = (short)1913192460;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
						{
							if (num4 >= count)
							{
								num = (short)1313472520;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int[] second = list[num4];
							array = array.Concat(second).ToArray<int>();
							num4++;
							num = (short)676462601;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 12:
						{
							array = array.Distinct<int>().OrderBy(new Func<int, int>(AutoFixtureRemoval.<>c.<>9.method_0)).ToArray<int>();
							list2 = new List<int>(array);
							int num5 = list2.Count - 1;
							num = (short)1657733127;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 13:
						{
							int num5;
							if (num5 < 0)
							{
								num = (short)650969089;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int value = list2[num5];
							List<int[]>.Enumerator enumerator3 = list.GetEnumerator();
							num = (short)1445986318;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 14:
						{
							int num5;
							try
							{
								num = (short)1705639938;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
									case 5:
										num = (short)776929281;
										num2 = (int)((IntPtr)num);
										continue;
									case 1:
										goto IL_13D;
									case 3:
										list2.RemoveAt(num5);
										num = (short)938344448;
										num2 = (int)((IntPtr)num);
										continue;
									case 4:
									{
										int value;
										List<int[]>.Enumerator enumerator3;
										if (!enumerator3.Current.Contains(value))
										{
											num = (short)2088042499;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									}
									case 6:
									{
										List<int[]>.Enumerator enumerator3;
										if (!enumerator3.MoveNext())
										{
											num = (short)1916665861;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)1011875844;
										num2 = (int)((IntPtr)num);
										continue;
									}
									}
									num = (short)932839430;
									num2 = (int)((IntPtr)num);
								}
								IL_13D:;
							}
							finally
							{
								List<int[]>.Enumerator enumerator3;
								((IDisposable)enumerator3).Dispose();
							}
							num5--;
							num = (short)57737217;
							if (num == 0)
							{
							}
							num = (short)2076639243;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
						IL_4D4:
						result = list2.ToArray();
						num = (short)48955397;
						num2 = (int)((IntPtr)num);
						continue;
						IL_66A:
						array = list[0];
						count = list.Count;
						num4 = 1;
						num = (short)124583942;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_6B0:;
			}
			catch
			{
				int num6 = this.NumOfMeasurementPorts;
				if (this.thePna != null)
				{
					num6 = this.thePna.NumberOfPort;
				}
				int[] array2 = new int[num6];
				for (int i = 0; i < num6; i++)
				{
					array2[i] = i + 1;
				}
				result = array2;
			}
			num = (short)1459683328;
			return result;
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0003D910 File Offset: 0x0003BB10
		// (set) Token: 0x06000336 RID: 822 RVA: 0x0003D980 File Offset: 0x0003BB80
		public DeembedPorts[] DeembedPortsConfig
		{
			[CompilerGenerated]
			get
			{
				short num = (short)2117414053;
				short num2 = num;
				num = (short)1125264549;
				switch (num2 == num)
				{
				default:
					num = (short)832831489;
					if (num == 0)
					{
					}
					num = (short)1827799040;
					num = (short)1769799680;
					if (num == 0)
					{
					}
					return this.deembedPorts_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)285791882;
				short num2 = num;
				num = (short)964941450;
				switch (num2 == num)
				{
				default:
					num = (short)777060352;
					if (num == 0)
					{
					}
					num = (short)55771136;
					num = (short)267714561;
					if (num == 0)
					{
					}
					this.deembedPorts_0 = value;
					return;
				}
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0003D9F0 File Offset: 0x0003BBF0
		// (set) Token: 0x06000338 RID: 824 RVA: 0x0003DA60 File Offset: 0x0003BC60
		public DeembedFromWhereOption DeembedFromWhere
		{
			get
			{
				short num = (short)2110586881;
				if (num == 0)
				{
				}
				num = (short)636161419;
				short num2 = num;
				num = (short)194448779;
				switch (num2 == num)
				{
				default:
					num = (short)469893120;
					num = (short)279773184;
					if (num == 0)
					{
					}
					return this.deembedFromWhereOption_0;
				}
			}
			set
			{
				short num = (short)1193798809;
				short num2 = num;
				num = (short)261024921;
				switch (num2 == num)
				{
				default:
					num = (short)1536294913;
					if (num == 0)
					{
					}
					num = (short)509018112;
					num = (short)1030225920;
					if (num == 0)
					{
					}
					this.deembedFromWhereOption_0 = value;
					this.NotifyPropertyChanged("DeembedFromWhere");
					return;
				}
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0003DADC File Offset: 0x0003BCDC
		public ObservableCollection<DeembedChannel> ExistingPnaChannels
		{
			get
			{
				short num = (short)1122607732;
				short num2 = num;
				num = (short)184394356;
				switch (num2 == num)
				{
				default:
					num = (short)115212289;
					if (num == 0)
					{
					}
					num = (short)666763264;
					num = (short)1813643264;
					if (num == 0)
					{
					}
					return this.observableCollection_2;
				}
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0003DB4C File Offset: 0x0003BD4C
		public ObservableCollection<DeembedCalSetItem> AppliedCalSets
		{
			get
			{
				short num = (short)1615675663;
				short num2 = num;
				num = (short)1668301071;
				switch (num2 == num)
				{
				default:
					num = (short)2079784960;
					if (num == 0)
					{
					}
					num = (short)1665073152;
					num = (short)2085289985;
					if (num == 0)
					{
					}
					return this.observableCollection_3;
				}
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600033B RID: 827 RVA: 0x0003DBBC File Offset: 0x0003BDBC
		// (remove) Token: 0x0600033C RID: 828 RVA: 0x0003DCA0 File Offset: 0x0003BEA0
		public event Action<GetOpenedPltsFilesEventArgs> CallbackGetOpenedPltsFiles
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					Action<GetOpenedPltsFilesEventArgs> action = this.action_1;
					short num = (short)296550402;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						Action<GetOpenedPltsFilesEventArgs> action2;
						switch (num2)
						{
						case 0:
							return;
						case 1:
						{
							num = (short)1827572732;
							short num3 = num;
							num = (short)1484688380;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								return;
							default:
								num = (short)1984823296;
								num = (short)1755381761;
								if (num == 0)
								{
								}
								num = (short)1625292800;
								if (num == 0)
								{
								}
								if (action == action2)
								{
									num = (short)1819803648;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_06;
							}
							break;
						}
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						action2 = action;
						Action<GetOpenedPltsFilesEventArgs> value2 = (Action<GetOpenedPltsFilesEventArgs>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<GetOpenedPltsFilesEventArgs>>(ref this.action_1, value2, action2);
						num = (short)990052353;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				for (;;)
				{
					short num = (short)837877761;
					if (num != 0)
					{
					}
					Action<GetOpenedPltsFilesEventArgs> action = this.action_1;
					num = (short)1630273538;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						Action<GetOpenedPltsFilesEventArgs> action2;
						switch (num2)
						{
						case 0:
							return;
						case 1:
						{
							num = (short)1142504307;
							short num3 = num;
							num = (short)190790515;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								return;
							case 1:
								break;
							default:
								num = (short)775421952;
								break;
							}
							num = (short)1935998976;
							if (num == 0)
							{
							}
							if (action == action2)
							{
								num = (short)728825856;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_23;
						}
						case 2:
							goto IL_23;
						}
						break;
						IL_23:
						action2 = action;
						Action<GetOpenedPltsFilesEventArgs> value2 = (Action<GetOpenedPltsFilesEventArgs>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<GetOpenedPltsFilesEventArgs>>(ref this.action_1, value2, action2);
						num = (short)450101249;
						num2 = (int)((IntPtr)num);
					}
				}
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0003DD8C File Offset: 0x0003BF8C
		public ObservableCollection<DeembedPltsFile> OpenedPltsFiles
		{
			get
			{
				short num = (short)769692490;
				short num2 = num;
				num = (short)630625098;
				switch (num2 == num)
				{
				default:
					num = (short)2005925889;
					if (num == 0)
					{
					}
					num = (short)765132800;
					num = (short)314769408;
					if (num == 0)
					{
					}
					return this.observableCollection_4;
				}
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600033E RID: 830 RVA: 0x0003DDFC File Offset: 0x0003BFFC
		// (remove) Token: 0x0600033F RID: 831 RVA: 0x0003DEE0 File Offset: 0x0003C0E0
		public event Action<string> ImportEnforcedFixtureDUTFile
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					Action<string> action = this.action_2;
					short num = (short)72417282;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						Action<string> action2;
						switch (num2)
						{
						case 0:
							return;
						case 1:
						{
							num = (short)858879066;
							short num3 = num;
							num = (short)1443329114;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								return;
							case 1:
								break;
							default:
								num = (short)901316608;
								break;
							}
							num = (short)1678442496;
							if (num == 0)
							{
							}
							if (action == action2)
							{
								num = (short)1038680064;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_06;
						}
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<string>>(ref this.action_2, value2, action2);
						num = (short)33554433;
						if (num == 0)
						{
						}
						num = (short)334233601;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				short num;
				for (;;)
				{
					Action<string> action = this.action_2;
					num = (short)374865922;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						Action<string> action2;
						switch (num2)
						{
						case 0:
							goto IL_C2;
						case 1:
						{
							num = (short)1899424411;
							short num3 = num;
							num = (short)319089307;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_C2;
							default:
								num = (short)66191360;
								num = (short)809041920;
								if (num == 0)
								{
								}
								if (action == action2)
								{
									num = (short)1635844096;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_06;
							}
							break;
						}
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<string>>(ref this.action_2, value2, action2);
						num = (short)453378049;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_C2:
				num = (short)1290797057;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0003DFC0 File Offset: 0x0003C1C0
		public void ImportFixtureDutFile(string fPath)
		{
			short num = (short)555548674;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_42;
				case 1:
					goto IL_7E;
				}
				num = (short)1195311105;
				if (num == 0)
				{
				}
				if (this.action_2 != null)
				{
					num = (short)795148289;
					num2 = (int)((IntPtr)num);
					continue;
				}
				goto IL_42;
				IL_7E:
				this.action_2(fPath);
				num = (short)250347520;
				num2 = (int)((IntPtr)num);
				continue;
				IL_42:
				num = (short)1323433984;
				num = (short)417849501;
				short num3 = num;
				num = (short)357163165;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_7E;
				}
				break;
			}
			num = (short)680984576;
			if (num == 0)
			{
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000341 RID: 833 RVA: 0x0003E090 File Offset: 0x0003C290
		// (remove) Token: 0x06000342 RID: 834 RVA: 0x0003E174 File Offset: 0x0003C374
		public event Action<GetPltsFileScpiEventArgs> CallbackGetDeembedPltsFileScpi
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					Action<GetPltsFileScpiEventArgs> action = this.action_3;
					short num = (short)1380319234;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						Action<GetPltsFileScpiEventArgs> action2;
						switch (num2)
						{
						case 0:
							return;
						case 1:
						{
							num = (short)1635586868;
							short num3 = num;
							num = (short)459215668;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								return;
							default:
								num = (short)643629056;
								num = (short)1220804609;
								if (num == 0)
								{
								}
								num = (short)1667497984;
								if (num == 0)
								{
								}
								if (action == action2)
								{
									num = (short)405274624;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_06;
							}
							break;
						}
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						action2 = action;
						Action<GetPltsFileScpiEventArgs> value2 = (Action<GetPltsFileScpiEventArgs>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<GetPltsFileScpiEventArgs>>(ref this.action_3, value2, action2);
						num = (short)525664257;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				for (;;)
				{
					Action<GetPltsFileScpiEventArgs> action = this.action_3;
					short num = (short)953942018;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						Action<GetPltsFileScpiEventArgs> action2;
						switch (num2)
						{
						case 0:
							return;
						case 1:
						{
							num = (short)976233414;
							short num3 = num;
							num = (short)1662526406;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								return;
							case 1:
								break;
							default:
								num = (short)102694912;
								break;
							}
							num = (short)1635844096;
							if (num == 0)
							{
							}
							if (action == action2)
							{
								num = (short)2079457280;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_06;
						}
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						action2 = action;
						Action<GetPltsFileScpiEventArgs> value2 = (Action<GetPltsFileScpiEventArgs>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<GetPltsFileScpiEventArgs>>(ref this.action_3, value2, action2);
						num = (short)1245708289;
						if (num == 0)
						{
						}
						num = (short)1959264257;
						num2 = (int)((IntPtr)num);
					}
				}
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0003E258 File Offset: 0x0003C458
		public DeembedPltsFile DeembedPltsFileScpi
		{
			get
			{
				short num = (short)1978452615;
				short num2 = num;
				num = (short)1768802951;
				switch (num2 == num)
				{
				default:
					num = (short)1208549377;
					if (num == 0)
					{
					}
					num = (short)465043456;
					num = (short)1131479040;
					if (num == 0)
					{
					}
					return this.deembedPltsFile_0;
				}
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0003E2C8 File Offset: 0x0003C4C8
		public void Get_Deembed_Targets()
		{
			short num = (short)735444992;
			switch (num)
			{
			}
			IEnumerator<DeembedCalSetItem> enumerator;
			for (;;)
			{
				this.Get_Deembed_Targets_PLTS();
				num = (short)1423048711;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					PnaCalSet[] array;
					PnaChannel[] channelsInformation;
					PnaChannel[] array2;
					DeembedChannel deembedChannel;
					PnaCalSet[] appliedCalSets;
					switch (num2)
					{
					case 0:
					{
						if (num3 >= array.Length)
						{
							num = (short)605945872;
							num2 = (int)((IntPtr)num);
							continue;
						}
						PnaCalSet pnaCalSet = array[num3];
						bool flag = true;
						enumerator = this.AppliedCalSets.GetEnumerator();
						num = (short)1160445961;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						channelsInformation = this.thePna.GetChannelsInformation();
						int num4 = 0;
						num = (short)1104871432;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						if (this.AppliedCalSets.Count == 1)
						{
							num = (short)350552076;
							num2 = (int)((IntPtr)num);
							continue;
						}
						enumerator = this.AppliedCalSets.GetEnumerator();
						num = (short)1135869955;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_664;
					case 4:
					case 26:
						num = (short)1080557589;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (this.AppliedCalSets.Count == 0)
						{
							num = (short)513736729;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 6:
						goto IL_225;
					case 7:
						if (this.thePna == null)
						{
							num = (short)1455095837;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.ExistingPnaChannels.Clear();
						num = (short)1806434319;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_4DD;
					case 9:
						try
						{
							num = (short)770310150;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_43E;
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)1353252864;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)1400845968;
									short num5 = num;
									num = (short)1746155152;
									switch ((num5 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_43E;
									default:
									{
										num = (short)1379401728;
										if (num == 0)
										{
										}
										DeembedCalSetItem deembedCalSetItem = enumerator.Current;
										num = (short)1508245506;
										num2 = (int)((IntPtr)num);
										continue;
									}
									}
									break;
								}
								case 2:
								{
									PnaCalSet pnaCalSet;
									DeembedCalSetItem deembedCalSetItem;
									if (deembedCalSetItem.Name == pnaCalSet.Name)
									{
										num = (short)1688993796;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 3:
									goto IL_478;
								case 4:
								{
									PnaCalSet pnaCalSet;
									DeembedCalSetItem deembedCalSetItem;
									deembedCalSetItem.AddChannelApplied(pnaCalSet.AppliedOnChannel);
									bool flag = false;
									num = (short)894107653;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 5:
									goto IL_47D;
								}
								num = (short)1793982465;
								num2 = (int)((IntPtr)num);
								continue;
								IL_43E:
								num = (short)1653538819;
								num2 = (int)((IntPtr)num);
							}
							IL_478:
							IL_47D:
							goto IL_630;
						}
						finally
						{
							num = (short)202244098;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_4DC;
								case 1:
									enumerator.Dispose();
									num = (short)1370423296;
									num2 = (int)((IntPtr)num);
									continue;
								}
								if (enumerator == null)
								{
									break;
								}
								num = (short)1318584321;
								num2 = (int)((IntPtr)num);
							}
							IL_4DC:;
						}
						goto IL_4DD;
						IL_630:
						num = (short)1689649172;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_131;
					case 11:
					case 27:
						num = (short)500629504;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						goto IL_7B3;
					case 13:
					{
						DeembedCalSetItem deembedCalSetItem2 = new DeembedCalSetItem();
						PnaCalSet pnaCalSet;
						deembedCalSetItem2.Name = pnaCalSet.Name;
						deembedCalSetItem2.Ports = pnaCalSet.Ports;
						deembedCalSetItem2.AddChannelApplied(pnaCalSet.AppliedOnChannel);
						this.AppliedCalSets.Add(deembedCalSetItem2);
						num = (short)707854342;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 14:
						goto IL_2CF;
					case 15:
						if (this.ExistingPnaChannels.Count == 0)
						{
							num = (short)1907884033;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_240;
					case 16:
						num = (short)1405157378;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
					{
						int num4 = channelsInformation.Length;
						num = (short)390397966;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						num = (short)756285463;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						goto IL_240;
					case 20:
					{
						bool flag;
						if (flag)
						{
							num = (short)1827078157;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_225;
					}
					case 21:
					{
						if (num3 >= array2.Length)
						{
							num = (short)623116307;
							num2 = (int)((IntPtr)num);
							continue;
						}
						PnaChannel pnaChannel = array2[num3];
						deembedChannel = new DeembedChannel();
						deembedChannel.ChanNum = pnaChannel.ChanNum;
						deembedChannel.MeasurementClass = pnaChannel.MeasurementClass;
						deembedChannel.IsFixturingOnWhenStarts = this.thePna.IsFixturingON(pnaChannel.ChanNum);
						num = (short)1945108504;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 22:
						if (appliedCalSets != null)
						{
							num = (short)1881604114;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_159;
					case 23:
						goto IL_159;
					case 24:
					{
						int num4;
						if (num4 == 1)
						{
							num = (short)881721372;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_131;
					}
					case 25:
						appliedCalSets = this.thePna.GetAppliedCalSets();
						num = (short)1210056726;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
						deembedChannel.Selected = true;
						num = (short)1758330890;
						num2 = (int)((IntPtr)num);
						continue;
					case 29:
						return;
					}
					break;
					IL_131:
					this.ExistingPnaChannels.Add(deembedChannel);
					num3++;
					num = (short)834863108;
					num2 = (int)((IntPtr)num);
					continue;
					IL_159:
					array = appliedCalSets;
					num3 = 0;
					num = (short)132251675;
					num2 = (int)((IntPtr)num);
					continue;
					IL_225:
					num3++;
					num = (short)288030731;
					num2 = (int)((IntPtr)num);
					continue;
					IL_240:
					this.AppliedCalSets.Clear();
					num = (short)1923678213;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2CF:
					array2 = channelsInformation;
					num3 = 0;
					num = (short)77332506;
					num2 = (int)((IntPtr)num);
					continue;
					IL_4DD:
					num = (short)227999745;
					if (num == 0)
					{
					}
					if (channelsInformation == null)
					{
						goto IL_2CF;
					}
					num = (short)388497425;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_664:
			num = (short)1846083584;
			try
			{
				num = (short)563216390;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)147390467;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1020788736;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DeembedCalSetItem deembedCalSetItem3 = enumerator.Current;
						num = (short)727121922;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						DeembedCalSetItem deembedCalSetItem3;
						if (deembedCalSetItem3.GetChannelsApplied().Contains(this.ChannelNumber))
						{
							num = (short)1836843012;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						goto IL_753;
					case 4:
					{
						DeembedCalSetItem deembedCalSetItem3;
						deembedCalSetItem3.Selected = true;
						num = (short)514981893;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 5:
						goto IL_755;
					}
					num = (short)2049376257;
					num2 = (int)((IntPtr)num);
				}
				IL_753:
				IL_755:;
			}
			finally
			{
				num = (short)1629224962;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_7B1;
					case 1:
						enumerator.Dispose();
						num = (short)1915748352;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num = (short)679411713;
					num2 = (int)((IntPtr)num);
				}
				IL_7B1:;
			}
			return;
			IL_7B3:
			this.AppliedCalSets[0].Selected = true;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0003EAD0 File Offset: 0x0003CCD0
		public void Get_Deembed_Targets_PLTS()
		{
			short num = (short)899481600;
			switch (num)
			{
			default:
			{
				num = (short)1372454956;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					DeembedPltsFile deembedPltsFile;
					int num10;
					switch (num2)
					{
					case 0:
					{
						int num3;
						DutTopology portsMapping;
						if (num3 > portsMapping.NumOfDutPorts)
						{
							num = (short)1740111934;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string temporaryFilePathOf;
						deembedPltsFile.SetFixtureFileNameOnPort(num3, temporaryFilePathOf);
						num3++;
						num3++;
						num = (short)1640235066;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						DutTopology portsMapping;
						int num4;
						if (num4 > portsMapping.NumOfDutPorts)
						{
							num = (short)362610730;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames[] allMeasuringFixturesNames;
						int num5;
						FixtureNames fixName = allMeasuringFixturesNames[num5];
						string temporaryFilePathOf2 = this.Worker.GetTemporaryFilePathOf(fixName, "");
						deembedPltsFile.SetFixtureFileNameOnPort(num4, temporaryFilePathOf2);
						num4++;
						num5++;
						num = (short)578420790;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						if (this.IsSingleEnded)
						{
							num = (short)1460994073;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num6 = 1;
						num = (short)1734869014;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						DutTopology portsMapping;
						int num6;
						if (num6 > portsMapping.NumOfDutPorts)
						{
							num = (short)827981881;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string temporaryFilePathOf;
						deembedPltsFile.SetFixtureFileNameOnPort(num6, temporaryFilePathOf);
						num6++;
						num6++;
						deembedPltsFile.SetFixtureFileNameOnPort(num6, temporaryFilePathOf);
						num6++;
						num6++;
						num = (short)1899233326;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						num = (short)295043100;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					{
						int num4 = 1;
						num = (short)265551904;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						return;
					case 7:
					{
						DutTopology portsMapping;
						int num7;
						if (num7 > portsMapping.NumOfDutPorts)
						{
							num = (short)1163853877;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string temporaryFilePathOf3;
						deembedPltsFile.SetFixtureFileNameOnPort(num7, temporaryFilePathOf3);
						num7++;
						string temporaryFilePathOf4;
						deembedPltsFile.SetFixtureFileNameOnPort(num7, temporaryFilePathOf4);
						num7++;
						deembedPltsFile.SetFixtureFileNameOnPort(num7, temporaryFilePathOf3);
						num7++;
						deembedPltsFile.SetFixtureFileNameOnPort(num7, temporaryFilePathOf4);
						num7++;
						num = (short)1689649152;
						num = (short)650313769;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						deembedPltsFile.Selected = true;
						num = (short)410845185;
						if (num == 0)
						{
						}
						num = (short)888995851;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						int num8 = 1;
						num = (short)1041629250;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						GetOpenedPltsFilesEventArgs getOpenedPltsFilesEventArgs;
						if (getOpenedPltsFilesEventArgs.Files == null)
						{
							num = (short)246677522;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num9 = getOpenedPltsFilesEventArgs.Files.Length;
						DeembedPltsFile[] files = getOpenedPltsFilesEventArgs.Files;
						num10 = 0;
						num = (short)957480990;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 11:
						goto IL_F6;
					case 12:
						num = (short)649068587;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					case 29:
						num = (short)1405550653;
						num2 = (int)((IntPtr)num);
						continue;
					case 14:
					{
						if (this.FixturesNumber == FixturesNumberOption.FixtureAB)
						{
							num = (short)1239351327;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string temporaryFilePathOf = this.Worker.GetTemporaryFilePathOf(FixtureNames.FixtureA, "");
						num = (short)1080033282;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						if (this.FixturesNumber == FixturesNumberOption.FixtureA1B16)
						{
							num = (short)1177944109;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)933036046;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
					case 17:
					case 28:
					case 47:
					case 49:
					case 57:
						num = (short)1974665279;
						num2 = (int)((IntPtr)num);
						continue;
					case 18:
						return;
					case 19:
					{
						FixtureNames[] allMeasuringFixturesNames;
						if (allMeasuringFixturesNames.Length == 0)
						{
							num = (short)1123811351;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GetOpenedPltsFilesEventArgs getOpenedPltsFilesEventArgs = new GetOpenedPltsFilesEventArgs();
						this.action_1(getOpenedPltsFilesEventArgs);
						num = (short)1951465482;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
					{
						DutTopology portsMapping;
						if (portsMapping.IsDifferentialOnePort)
						{
							num = (short)739901473;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2CD;
					}
					case 21:
					{
						if (this.IsSingleEnded)
						{
							num = (short)1481441289;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num7 = 1;
						num = (short)329646104;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 22:
					case 46:
						num = (short)335085571;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						return;
					case 24:
					case 41:
						num = (short)27525127;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
					{
						int num3 = 1;
						num = (short)2071986240;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 26:
					{
						DeembedPltsFile[] files;
						if (num10 >= files.Length)
						{
							num = (short)1966604348;
							num2 = (int)((IntPtr)num);
							continue;
						}
						deembedPltsFile = files[num10];
						num = (short)535822372;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						return;
					case 30:
					case 48:
						num = (short)1699086362;
						num2 = (int)((IntPtr)num);
						continue;
					case 31:
					{
						string temporaryFilePathOf3 = this.Worker.GetTemporaryFilePathOf(FixtureNames.FixtureA, "");
						string temporaryFilePathOf4 = this.Worker.GetTemporaryFilePathOf(FixtureNames.FixtureB, "");
						num = (short)1420099605;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 32:
					case 54:
						num = (short)209256449;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
						goto IL_AD;
					case 34:
						goto IL_2CD;
					case 35:
					{
						if (this.IsSingleEnded)
						{
							num = (short)689242117;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num11 = 1;
						num = (short)1757020173;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 36:
					{
						if (this.Worker == null)
						{
							num = (short)1946943515;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DutTopology portsMapping = deembedPltsFile.PortsMapping;
						num = (short)447938600;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 37:
					{
						DutTopology portsMapping;
						int num8;
						if (num8 > portsMapping.NumOfDutPorts)
						{
							num = (short)1574436923;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string temporaryFilePathOf3;
						deembedPltsFile.SetFixtureFileNameOnPort(num8, temporaryFilePathOf3);
						num8++;
						string temporaryFilePathOf4;
						deembedPltsFile.SetFixtureFileNameOnPort(num8, temporaryFilePathOf4);
						num8++;
						num = (short)838402104;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 38:
						return;
					case 39:
					{
						int num5 = 0;
						num = (short)1381957667;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 40:
					{
						DutTopology portsMapping;
						if (portsMapping != null)
						{
							num = (short)998899724;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2CD;
					}
					case 42:
						num = (short)94699567;
						num2 = (int)((IntPtr)num);
						continue;
					case 43:
						if (this.IsDifferential)
						{
							num = (short)1550057524;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_AD;
					case 44:
						goto IL_346;
					case 45:
						num = (short)563806259;
						num2 = (int)((IntPtr)num);
						continue;
					case 50:
						num = (short)1014497300;
						num2 = (int)((IntPtr)num);
						continue;
					case 51:
					{
						FixtureNames[] allMeasuringFixturesNames;
						if (deembedPltsFile.GetNumberOfNeededFixtures(this.FixInputsOption) == allMeasuringFixturesNames.Length)
						{
							num = (short)61014055;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2CD;
					}
					case 52:
						num = (short)69075009;
						num2 = (int)((IntPtr)num);
						continue;
					case 53:
						num = (short)1451622449;
						num2 = (int)((IntPtr)num);
						continue;
					case 55:
					{
						if (this.OpenedPltsFiles.Count > 0)
						{
							num = (short)1400111110;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames[] allMeasuringFixturesNames = this.GetAllMeasuringFixturesNames();
						num = (short)334102547;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 56:
						break;
					case 58:
					case 64:
						num = (short)1551433728;
						num2 = (int)((IntPtr)num);
						continue;
					case 59:
						num = (short)1731592209;
						num2 = (int)((IntPtr)num);
						continue;
					case 60:
						return;
					case 61:
					{
						DutTopology portsMapping;
						int num11;
						if (num11 > portsMapping.NumOfDutPorts)
						{
							num = (short)750977028;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames[] allMeasuringFixturesNames;
						int num5;
						FixtureNames fixName2 = allMeasuringFixturesNames[num5];
						string temporaryFilePathOf5 = this.Worker.GetTemporaryFilePathOf(fixName2, "");
						deembedPltsFile.SetFixtureFileNameOnPort(num11, temporaryFilePathOf5);
						num11++;
						num5++;
						FixtureNames fixName3 = allMeasuringFixturesNames[num5];
						string temporaryFilePathOf6 = this.Worker.GetTemporaryFilePathOf(fixName3, "");
						deembedPltsFile.SetFixtureFileNameOnPort(num11, temporaryFilePathOf6);
						num11++;
						deembedPltsFile.SetFixtureFileNameOnPort(num11, temporaryFilePathOf5);
						num11++;
						deembedPltsFile.SetFixtureFileNameOnPort(num11, temporaryFilePathOf6);
						num11++;
						num5++;
						num = (short)1864499229;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 62:
						num = (short)1595998224;
						num2 = (int)((IntPtr)num);
						continue;
					case 63:
					{
						int num9;
						if (num9 == 1)
						{
							num = (short)174456840;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F6;
					}
					case 65:
					{
						DutTopology portsMapping;
						if (portsMapping.NumOfDutPorts < 4)
						{
							num = (short)756875314;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_AD;
					}
					case 66:
					{
						num = (short)715671781;
						short num12 = num;
						num = (short)1832143077;
						switch ((num12 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							num = (short)1711013888;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					default:
						goto IL_346;
					}
					num = (short)2120351781;
					num2 = (int)((IntPtr)num);
					continue;
					IL_AD:
					num = (short)1355218959;
					num2 = (int)((IntPtr)num);
					continue;
					IL_F6:
					this.OpenedPltsFiles.Add(deembedPltsFile);
					num = (short)1574174754;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2CD:
					num10++;
					num = (short)58327088;
					num2 = (int)((IntPtr)num);
					continue;
					IL_346:
					if (this.action_1 == null)
					{
						num = (short)1895890982;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1462304823;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
			}
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0003F54C File Offset: 0x0003D74C
		public void Get_Deembed_Target_PLTS_SCPI(int fileIndex)
		{
			short num = (short)611450880;
			switch (num)
			{
			default:
			{
				num = (short)914358278;
				int num2 = (int)((IntPtr)num);
				DeembedPltsFile file;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
					{
						int num3;
						DutTopology portsMapping;
						if (num3 > portsMapping.NumOfDutPorts)
						{
							num = (short)1691353109;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string temporaryFilePathOf;
						file.SetFixtureFileNameOnPort(num3, temporaryFilePathOf);
						num3++;
						string temporaryFilePathOf2;
						file.SetFixtureFileNameOnPort(num3, temporaryFilePathOf2);
						num3++;
						file.SetFixtureFileNameOnPort(num3, temporaryFilePathOf);
						num3++;
						file.SetFixtureFileNameOnPort(num3, temporaryFilePathOf2);
						num3++;
						num = (short)1741094957;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						int num4 = 1;
						goto IL_678;
					}
					case 3:
						num = (short)1756692520;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						DutTopology portsMapping;
						if (portsMapping.NumOfDutPorts < 4)
						{
							num = (short)1559035931;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
					{
						if (this.Worker == null)
						{
							num = (short)92995592;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DutTopology portsMapping = file.PortsMapping;
						num = (short)497025077;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						goto IL_6E2;
					case 7:
					{
						if (this.IsSingleEnded)
						{
							num = (short)1011417090;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num3 = 1;
						num = (short)1289814038;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						return;
					case 9:
						return;
					case 10:
						return;
					case 11:
					{
						if (!this.IsSingleEnded)
						{
							int num5 = 1;
							num = (short)1316880419;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1546663497;
						short num6 = num;
						num = (short)1731999305;
						switch ((num6 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_678;
						default:
							num = (short)700186624;
							if (num == 0)
							{
							}
							num = (short)1887371283;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 12:
					case 35:
						num = (short)348651556;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
					case 29:
					case 32:
					case 40:
					case 48:
					case 52:
						goto IL_90B;
					case 14:
					{
						DutTopology portsMapping;
						int num7;
						if (num7 > portsMapping.NumOfDutPorts)
						{
							num = (short)376635444;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string temporaryFilePathOf3;
						file.SetFixtureFileNameOnPort(num7, temporaryFilePathOf3);
						num7++;
						num7++;
						file.SetFixtureFileNameOnPort(num7, temporaryFilePathOf3);
						num7++;
						num7++;
						num = (short)854392888;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						DutTopology portsMapping;
						int num4;
						if (num4 > portsMapping.NumOfDutPorts)
						{
							num = (short)965804048;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string temporaryFilePathOf;
						file.SetFixtureFileNameOnPort(num4, temporaryFilePathOf);
						num4++;
						string temporaryFilePathOf2;
						file.SetFixtureFileNameOnPort(num4, temporaryFilePathOf2);
						num4++;
						num = (short)1416953911;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						num = (short)843513885;
						num2 = (int)((IntPtr)num);
						continue;
					case 17:
					{
						if (this.IsSingleEnded)
						{
							num = (short)1496907804;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num7 = 1;
						num = (short)483459114;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 18:
					{
						FixtureNames[] allMeasuringFixturesNames;
						if (file.GetNumberOfNeededFixtures(this.FixInputsOption) != allMeasuringFixturesNames.Length)
						{
							num = (short)402784265;
							num2 = (int)((IntPtr)num);
							continue;
						}
						int num8 = 0;
						num = (short)2142175243;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 19:
					{
						int num9 = 1;
						num = (short)459145266;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 20:
						if (this.IsDifferential)
						{
							num = (short)1095106599;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 21:
						num = (short)1682636848;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
					case 45:
						num = (short)833814529;
						num2 = (int)((IntPtr)num);
						continue;
					case 23:
						num = (short)575602720;
						num2 = (int)((IntPtr)num);
						continue;
					case 24:
						num = (short)1231683597;
						num2 = (int)((IntPtr)num);
						continue;
					case 25:
						num = (short)57147410;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
					{
						string temporaryFilePathOf = this.Worker.GetTemporaryFilePathOf(FixtureNames.FixtureA, "");
						string temporaryFilePathOf2 = this.Worker.GetTemporaryFilePathOf(FixtureNames.FixtureB, "");
						num = (short)1896022023;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 27:
						num = (short)731316268;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
					{
						int num10 = 1;
						num = (short)683606050;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 30:
					{
						DutTopology portsMapping;
						int num10;
						if (num10 > portsMapping.NumOfDutPorts)
						{
							num = (short)1747189784;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string temporaryFilePathOf3;
						file.SetFixtureFileNameOnPort(num10, temporaryFilePathOf3);
						num10++;
						num10++;
						num = (short)132448293;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 31:
					case 55:
						num = (short)415957007;
						num2 = (int)((IntPtr)num);
						continue;
					case 33:
						return;
					case 34:
					case 37:
						num = (short)410058782;
						num2 = (int)((IntPtr)num);
						continue;
					case 36:
					{
						DutTopology portsMapping;
						int num5;
						if (num5 > portsMapping.NumOfDutPorts)
						{
							num = (short)2095316995;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames[] allMeasuringFixturesNames;
						int num8;
						FixtureNames fixName = allMeasuringFixturesNames[num8];
						string temporaryFilePathOf4 = this.Worker.GetTemporaryFilePathOf(fixName, "");
						file.SetFixtureFileNameOnPort(num5, temporaryFilePathOf4);
						num5++;
						num8++;
						FixtureNames fixName2 = allMeasuringFixturesNames[num8];
						string temporaryFilePathOf5 = this.Worker.GetTemporaryFilePathOf(fixName2, "");
						file.SetFixtureFileNameOnPort(num5, temporaryFilePathOf5);
						num5++;
						file.SetFixtureFileNameOnPort(num5, temporaryFilePathOf4);
						num5++;
						file.SetFixtureFileNameOnPort(num5, temporaryFilePathOf5);
						num5++;
						num8++;
						num = (short)925827084;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 38:
						if (this.FixturesNumber == FixturesNumberOption.FixtureA1B16)
						{
							num = (short)177668121;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1826291755;
						num2 = (int)((IntPtr)num);
						continue;
					case 39:
						num = (short)1231749124;
						num2 = (int)((IntPtr)num);
						continue;
					case 41:
					{
						num = (short)96600065;
						if (num == 0)
						{
						}
						FixtureNames[] allMeasuringFixturesNames;
						if (allMeasuringFixturesNames.Length == 0)
						{
							num = (short)77398016;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GetPltsFileScpiEventArgs getPltsFileScpiEventArgs = new GetPltsFileScpiEventArgs();
						getPltsFileScpiEventArgs.FileIndex = fileIndex;
						this.action_3(getPltsFileScpiEventArgs);
						num = (short)1054212150;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 42:
					case 56:
						num = (short)1565196302;
						num2 = (int)((IntPtr)num);
						continue;
					case 43:
					{
						if (this.FixturesNumber == FixturesNumberOption.FixtureAB)
						{
							num = (short)1057226778;
							num2 = (int)((IntPtr)num);
							continue;
						}
						string temporaryFilePathOf3 = this.Worker.GetTemporaryFilePathOf(FixtureNames.FixtureA, "");
						num = (short)245301265;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 44:
					{
						DutTopology portsMapping;
						if (!portsMapping.IsDifferentialOnePort)
						{
							num = (short)1773404211;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 46:
						return;
					case 47:
					{
						DutTopology portsMapping;
						int num9;
						if (num9 > portsMapping.NumOfDutPorts)
						{
							num = (short)896270359;
							num2 = (int)((IntPtr)num);
							continue;
						}
						FixtureNames[] allMeasuringFixturesNames;
						int num8;
						FixtureNames fixName3 = allMeasuringFixturesNames[num8];
						string temporaryFilePathOf6 = this.Worker.GetTemporaryFilePathOf(fixName3, "");
						file.SetFixtureFileNameOnPort(num9, temporaryFilePathOf6);
						num9++;
						num8++;
						num = (short)727318577;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 49:
					case 50:
						num = (short)223739951;
						num2 = (int)((IntPtr)num);
						continue;
					case 51:
						return;
					case 53:
					{
						DutTopology portsMapping;
						if (portsMapping == null)
						{
							num = (short)1237516298;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1532952596;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 54:
					{
						GetPltsFileScpiEventArgs getPltsFileScpiEventArgs;
						if (getPltsFileScpiEventArgs.File == null)
						{
							num = (short)22413345;
							num2 = (int)((IntPtr)num);
							continue;
						}
						file = getPltsFileScpiEventArgs.File;
						num = (short)1185742853;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_6E2;
					}
					num = (short)2039742502;
					num2 = (int)((IntPtr)num);
					continue;
					IL_678:
					num = (short)249561119;
					num2 = (int)((IntPtr)num);
					continue;
					IL_6E2:
					if (this.action_3 == null)
					{
						num = (short)906362926;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						FixtureNames[] allMeasuringFixturesNames = this.GetAllMeasuringFixturesNames();
						num = (short)69795840;
						num = (short)1143930921;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_90B:
				this.deembedPltsFile_0 = file;
				return;
			}
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0003FE6C File Offset: 0x0003E06C
		public void Update_Deembed_Targets()
		{
			short num = (short)408748032;
			switch (num)
			{
			default:
			{
				num = (short)1490878464;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1140916225;
					if (num != 0)
					{
					}
					switch (num2)
					{
					case 0:
					{
						num = (short)1873384715;
						short num3 = num;
						num = (short)1694668043;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_111;
						default:
							num = (short)486604800;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					case 1:
						goto IL_347;
					case 2:
						goto IL_2DA;
					case 3:
					{
						int num4;
						DeembedPltsFile[] files;
						if (num4 >= files.Length)
						{
							num = (short)2044854278;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DeembedPltsFile deembedPltsFile = files[num4];
						IEnumerator<DeembedPltsFile> enumerator = this.OpenedPltsFiles.GetEnumerator();
						num = (short)903741447;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_111;
					case 5:
					{
						if (this.OpenedPltsFiles.Count == 0)
						{
							num = (short)702218241;
							num2 = (int)((IntPtr)num);
							continue;
						}
						GetOpenedPltsFilesEventArgs getOpenedPltsFilesEventArgs = new GetOpenedPltsFilesEventArgs();
						this.action_1(getOpenedPltsFilesEventArgs);
						num = (short)579993610;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						return;
					case 7:
					{
						try
						{
							num = (short)1092747266;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num = (short)561053702;
									num2 = (int)((IntPtr)num);
									continue;
								case 3:
								{
									IEnumerator<DeembedPltsFile> enumerator;
									if (!enumerator.MoveNext())
									{
										num = (short)1449197568;
										num2 = (int)((IntPtr)num);
										continue;
									}
									DeembedPltsFile deembedPltsFile2 = enumerator.Current;
									num = (short)1712259076;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 4:
								{
									DeembedPltsFile deembedPltsFile;
									DeembedPltsFile deembedPltsFile2;
									if (deembedPltsFile.DocumentID == deembedPltsFile2.DocumentID)
									{
										num = (short)1715929093;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 5:
								{
									DeembedPltsFile deembedPltsFile;
									DeembedPltsFile deembedPltsFile2;
									deembedPltsFile2.IsApplied = deembedPltsFile.IsApplied;
									num = (short)2031222785;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 6:
									goto IL_25C;
								}
								num = (short)3997699;
								num2 = (int)((IntPtr)num);
							}
							IL_25C:;
						}
						finally
						{
							num = (short)2010316800;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								IEnumerator<DeembedPltsFile> enumerator;
								switch (num2)
								{
								case 1:
									enumerator.Dispose();
									num = (short)1425801218;
									num2 = (int)((IntPtr)num);
									continue;
								case 2:
									goto IL_2B8;
								}
								if (enumerator == null)
								{
									break;
								}
								num = (short)1739849729;
								num2 = (int)((IntPtr)num);
							}
							IL_2B8:;
						}
						int num4;
						num4++;
						num = (short)287309826;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
						num = (short)315293696;
						goto IL_2DA;
					case 9:
					{
						GetOpenedPltsFilesEventArgs getOpenedPltsFilesEventArgs;
						int num5 = getOpenedPltsFilesEventArgs.Files.Length;
						DeembedPltsFile[] files = getOpenedPltsFilesEventArgs.Files;
						int num4 = 0;
						num = (short)945815560;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 10:
					{
						GetOpenedPltsFilesEventArgs getOpenedPltsFilesEventArgs;
						if (getOpenedPltsFilesEventArgs.Files != null)
						{
							num = (short)1118371849;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					}
					if (this.action_1 != null)
					{
						num = (short)625934340;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
					IL_111:
					num = (short)1859190789;
					num2 = (int)((IntPtr)num);
					continue;
					IL_2DA:
					num = (short)241303555;
					num2 = (int)((IntPtr)num);
				}
				IL_347:
				this.Get_Deembed_Targets();
				return;
			}
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000401D8 File Offset: 0x0003E3D8
		public void ResetDeembeddingSettings()
		{
			short num = (short)186318849;
			if (num == 0)
			{
			}
			num = (short)61079552;
			num = (short)620234770;
			short num2 = num;
			num = (short)422840338;
			switch (num2 == num)
			{
			default:
				num = (short)943259648;
				if (num == 0)
				{
				}
				this.ExistingPnaChannels.Clear();
				this.AppliedCalSets.Clear();
				this.OpenedPltsFiles.Clear();
				this.DeembedPortsConfig = null;
				return;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0004026C File Offset: 0x0003E46C
		// (set) Token: 0x0600034A RID: 842 RVA: 0x000402DC File Offset: 0x0003E4DC
		public bool EnableExtrapolation
		{
			get
			{
				short num = (short)2074633731;
				short num2 = num;
				num = (short)1811834371;
				switch (num2 == num)
				{
				default:
					num = (short)1977745408;
					break;
				case true:
					break;
				}
				num = (short)1468203009;
				if (num == 0)
				{
				}
				num = (short)1554644992;
				if (num == 0)
				{
				}
				return this.bool_17;
			}
			set
			{
				short num = (short)1324192545;
				short num2 = num;
				num = (short)527012641;
				switch (num2 == num)
				{
				default:
					num = (short)2091778048;
					break;
				case true:
					break;
				}
				num = (short)1989804032;
				if (num == 0)
				{
				}
				num = (short)1875509249;
				if (num == 0)
				{
				}
				this.bool_17 = value;
				this.NotifyPropertyChanged("EnableExtrapolation");
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00040358 File Offset: 0x0003E558
		// (set) Token: 0x0600034C RID: 844 RVA: 0x000403C8 File Offset: 0x0003E5C8
		public bool CompensateForPower
		{
			get
			{
				short num = (short)1411123435;
				short num2 = num;
				num = (short)514853099;
				switch (num2 == num)
				{
				default:
					num = (short)674365440;
					break;
				case true:
					break;
				}
				num = (short)125894657;
				if (num == 0)
				{
				}
				num = (short)928251904;
				if (num == 0)
				{
				}
				return this.bool_18;
			}
			set
			{
				short num = (short)667797478;
				short num2 = num;
				num = (short)1699203046;
				switch (num2 == num)
				{
				default:
					num = (short)1499529216;
					break;
				case true:
					break;
				}
				num = (short)1764950016;
				if (num == 0)
				{
				}
				num = (short)552665089;
				if (num == 0)
				{
				}
				this.bool_18 = value;
				this.NotifyPropertyChanged("CompensateForPower");
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00040444 File Offset: 0x0003E644
		// (set) Token: 0x0600034E RID: 846 RVA: 0x000404B4 File Offset: 0x0003E6B4
		public bool NewCalSetForDeembeddingCalSets
		{
			get
			{
				short num = (short)870449819;
				short num2 = num;
				num = (short)1568539291;
				switch (num2 == num)
				{
				default:
					num = (short)1448148992;
					break;
				case true:
					break;
				}
				num = (short)2085027841;
				if (num == 0)
				{
				}
				num = (short)1946025984;
				if (num == 0)
				{
				}
				return this.bool_19;
			}
			set
			{
				short num = (short)2046216368;
				short num2 = num;
				num = (short)1107282096;
				switch (num2 == num)
				{
				default:
					num = (short)114950144;
					break;
				case true:
					break;
				}
				num = (short)1054408705;
				if (num == 0)
				{
				}
				num = (short)702873600;
				if (num == 0)
				{
				}
				this.bool_19 = value;
				this.NotifyPropertyChanged("NewCalSetForDeembeddingCalSets");
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600034F RID: 847 RVA: 0x00040530 File Offset: 0x0003E730
		// (set) Token: 0x06000350 RID: 848 RVA: 0x000405A0 File Offset: 0x0003E7A0
		public bool DeembedOtherCalSets
		{
			get
			{
				short num = (short)2056719032;
				short num2 = num;
				num = (short)1068042936;
				switch (num2 == num)
				{
				default:
					num = (short)665321472;
					break;
				case true:
					break;
				}
				num = (short)2094792705;
				if (num == 0)
				{
				}
				num = (short)1515716608;
				if (num == 0)
				{
				}
				return this.bool_20;
			}
			set
			{
				short num = (short)630182727;
				short num2 = num;
				num = (short)657380167;
				switch (num2 == num)
				{
				default:
					num = (short)1670053888;
					break;
				case true:
					break;
				}
				num = (short)148176896;
				if (num == 0)
				{
				}
				num = (short)1343029249;
				if (num == 0)
				{
				}
				this.bool_20 = value;
				this.NotifyPropertyChanged("DeembedOtherCalSets");
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0004061C File Offset: 0x0003E81C
		// (set) Token: 0x06000352 RID: 850 RVA: 0x0004068C File Offset: 0x0003E88C
		public DeembedCalSetItem[] OtherCalSetsToBeDeembedded
		{
			[CompilerGenerated]
			get
			{
				short num = (short)462518929;
				short num2 = num;
				num = (short)1958247057;
				switch (num2 == num)
				{
				default:
					num = (short)2109145088;
					break;
				case true:
					break;
				}
				num = (short)457703425;
				if (num == 0)
				{
				}
				num = (short)1268514816;
				if (num == 0)
				{
				}
				return this.deembedCalSetItem_0;
			}
			[CompilerGenerated]
			set
			{
				short num = (short)579603552;
				short num2 = num;
				num = (short)1075186784;
				switch (num2 == num)
				{
				default:
					num = (short)1635123200;
					break;
				case true:
					break;
				}
				num = (short)1837170688;
				if (num == 0)
				{
				}
				num = (short)1468792833;
				if (num == 0)
				{
				}
				this.deembedCalSetItem_0 = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000353 RID: 851 RVA: 0x000406FC File Offset: 0x0003E8FC
		// (set) Token: 0x06000354 RID: 852 RVA: 0x0004076C File Offset: 0x0003E96C
		public bool CorrectionApplied
		{
			get
			{
				short num = (short)1674313729;
				if (num == 0)
				{
				}
				num = (short)381485056;
				num = (short)1548077229;
				short num2 = num;
				num = (short)1945356461;
				switch (num2 == num)
				{
				default:
					num = (short)684195840;
					if (num == 0)
					{
					}
					return this.bool_21;
				}
			}
			set
			{
				short num = (short)575036332;
				short num2 = num;
				num = (short)1315003308;
				switch (num2 == num)
				{
				default:
					num = (short)719585280;
					break;
				case true:
					break;
				}
				num = (short)2090467329;
				if (num == 0)
				{
				}
				num = (short)911802368;
				if (num == 0)
				{
				}
				this.bool_21 = value;
				this.NotifyPropertyChanged("CorrectionApplied");
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000355 RID: 853 RVA: 0x000407E8 File Offset: 0x0003E9E8
		public bool CorrectionAppliedOnAllSelections
		{
			get
			{
				short num;
				for (;;)
				{
					IL_00:
					num = (short)640876544;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)1414660097;
							if (num == 0)
							{
							}
							num = (short)1016694926;
							short num3 = num;
							num = (short)197232782;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)1848442880;
								if (num == 0)
								{
								}
								break;
							}
							break;
						}
						case 1:
						{
							IEnumerator<DeembedPltsFile> enumerator = this.OpenedPltsFiles.GetEnumerator();
							num = (short)140312578;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							goto IL_BC;
						}
						if (this.DeembedFromWhere != DeembedFromWhereOption.PltsMeasurements)
						{
							goto IL_B5;
						}
						num = (short)1672413185;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_B5:
				return this.CorrectionApplied;
				IL_BC:
				try
				{
					num = (short)357564416;
					int num2 = (int)((IntPtr)num);
					bool result;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							num = (short)468385800;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						{
							DeembedPltsFile deembedPltsFile;
							if (!deembedPltsFile.IsApplied)
							{
								num = (short)48693251;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							result = false;
							num = (short)562888708;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_1BF;
						case 5:
						{
							IEnumerator<DeembedPltsFile> enumerator;
							if (!enumerator.MoveNext())
							{
								num = (short)391184385;
								num2 = (int)((IntPtr)num);
								continue;
							}
							DeembedPltsFile deembedPltsFile = enumerator.Current;
							num = (short)1110769670;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
						{
							DeembedPltsFile deembedPltsFile;
							if (deembedPltsFile.Selected)
							{
								num = (short)249626631;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 7:
							num = (short)1203961858;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							goto IL_1C1;
						}
						num = (short)1866203141;
						num2 = (int)((IntPtr)num);
					}
					IL_1BF:
					return result;
					IL_1C1:;
				}
				finally
				{
					num = (short)1150615552;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						IEnumerator<DeembedPltsFile> enumerator;
						switch (num2)
						{
						case 1:
							enumerator.Dispose();
							num = (short)218365954;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_217;
						}
						if (enumerator == null)
						{
							break;
						}
						num = (short)778305537;
						num2 = (int)((IntPtr)num);
					}
					IL_217:;
				}
				num = (short)70254592;
				return true;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00040A38 File Offset: 0x0003EC38
		public bool CorrectionAppliedOnAtLeastOneSelection
		{
			get
			{
				short num;
				for (;;)
				{
					IL_00:
					num = (short)204275712;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							num = (short)932936085;
							short num3 = num;
							num = (short)1938520469;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)5505024;
								if (num == 0)
								{
								}
								break;
							}
							break;
						}
						case 1:
						{
							num = (short)1875836928;
							IEnumerator<DeembedPltsFile> enumerator = this.OpenedPltsFiles.GetEnumerator();
							num = (short)1116471298;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 2:
							goto IL_B4;
						}
						if (this.DeembedFromWhere != DeembedFromWhereOption.PltsMeasurements)
						{
							goto IL_AD;
						}
						num = (short)2083782657;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_AD:
				return this.CorrectionApplied;
				IL_B4:
				num = (short)277413889;
				if (num == 0)
				{
				}
				try
				{
					num = (short)1398341632;
					int num2 = (int)((IntPtr)num);
					bool result;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							num = (short)1092419592;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						{
							DeembedPltsFile deembedPltsFile;
							if (deembedPltsFile.IsApplied)
							{
								num = (short)1994457091;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							result = true;
							num = (short)201195524;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_1C8;
						case 5:
						{
							IEnumerator<DeembedPltsFile> enumerator;
							if (!enumerator.MoveNext())
							{
								num = (short)1203044353;
								num2 = (int)((IntPtr)num);
								continue;
							}
							DeembedPltsFile deembedPltsFile = enumerator.Current;
							num = (short)794951686;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
						{
							DeembedPltsFile deembedPltsFile;
							if (deembedPltsFile.Selected)
							{
								num = (short)811597831;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 7:
							num = (short)869335042;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							goto IL_1CA;
						}
						num = (short)251461637;
						num2 = (int)((IntPtr)num);
					}
					IL_1C8:
					return result;
					IL_1CA:;
				}
				finally
				{
					num = (short)1609695232;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						IEnumerator<DeembedPltsFile> enumerator;
						switch (num2)
						{
						case 1:
							enumerator.Dispose();
							num = (short)1426718722;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_220;
						}
						if (enumerator == null)
						{
							break;
						}
						num = (short)487391233;
						num2 = (int)((IntPtr)num);
					}
					IL_220:;
				}
				return false;
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000357 RID: 855 RVA: 0x00040C88 File Offset: 0x0003EE88
		// (remove) Token: 0x06000358 RID: 856 RVA: 0x00040D68 File Offset: 0x0003EF68
		public event Action<DeembedPltsFileScpiEventArgs> CallbackDeembedPltsFileByScpi
		{
			[CompilerGenerated]
			add
			{
				short num = (short)1832452097;
				if (num == 0)
				{
				}
				num = (short)1599577495;
				short num2 = num;
				num = (short)783064471;
				Action<DeembedPltsFileScpiEventArgs> action2;
				Action<DeembedPltsFileScpiEventArgs> action;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_A3:
					action = action2;
					Action<DeembedPltsFileScpiEventArgs> value2 = (Action<DeembedPltsFileScpiEventArgs>)Delegate.Combine(action, value);
					action2 = Interlocked.CompareExchange<Action<DeembedPltsFileScpiEventArgs>>(ref this.action_4, value2, action);
					num = (short)302186497;
					num3 = (int)((IntPtr)num);
					break;
				}
				default:
					num = (short)2044133376;
					if (num != 0)
					{
						goto IL_80;
					}
					goto IL_80;
				}
				for (;;)
				{
					IL_55:
					switch (num3)
					{
					case 0:
						goto IL_A3;
					case 1:
						if (action2 == action)
						{
							num = (short)2088370178;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A3;
					case 2:
						return;
					}
					break;
				}
				IL_80:
				num = (short)537853952;
				action2 = this.action_4;
				num = (short)1532231680;
				num3 = (int)((IntPtr)num);
				goto IL_55;
			}
			[CompilerGenerated]
			remove
			{
				short num = (short)1216791824;
				short num2 = num;
				num = (short)1684784400;
				Action<DeembedPltsFileScpiEventArgs> action2;
				Action<DeembedPltsFileScpiEventArgs> action;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_A3:
					action = action2;
					Action<DeembedPltsFileScpiEventArgs> value2 = (Action<DeembedPltsFileScpiEventArgs>)Delegate.Remove(action, value);
					action2 = Interlocked.CompareExchange<Action<DeembedPltsFileScpiEventArgs>>(ref this.action_4, value2, action);
					num = (short)647364609;
					num3 = (int)((IntPtr)num);
					break;
				}
				default:
					num = (short)1962541056;
					if (num != 0)
					{
						goto IL_80;
					}
					goto IL_80;
				}
				for (;;)
				{
					IL_44:
					switch (num3)
					{
					case 0:
						goto IL_A3;
					case 1:
						num = (short)876150785;
						if (num == 0)
						{
						}
						if (action2 == action)
						{
							num = (short)1526530050;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_A3;
					case 2:
						return;
					}
					break;
				}
				IL_80:
				action2 = this.action_4;
				num = (short)42008576;
				num = (short)823787520;
				num3 = (int)((IntPtr)num);
				goto IL_44;
			}
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00040E4C File Offset: 0x0003F04C
		public void DoDeembedByScpi()
		{
			short num = (short)2068643840;
			switch (num)
			{
			}
			for (;;)
			{
				DeembedPltsFile deembedPltsFileScpi = this.DeembedPltsFileScpi;
				num = (short)317243701;
				short num2 = num;
				num = (short)1551876405;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_464:
					num = (short)791478281;
					num3 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_47B;
				default:
					goto IL_47B;
				}
				int num4;
				for (;;)
				{
					IL_3F7:
					DeembedPltsFileScpiEventArgs deembedPltsFileScpiEventArgs;
					switch (num3)
					{
					case 0:
						if (this.action_4 != null)
						{
							num = (short)1947271175;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 1:
					{
						UserSettingsTweaks tweaks;
						deembedPltsFileScpiEventArgs.AFRFinalGatingArg.m(tweaks.DUTFinalGate.FinalDutGatingDomainIndex == 0);
						deembedPltsFileScpiEventArgs.AFRFinalGatingArg.k(tweaks.DUTFinalGate.FinalDutGatingCoef);
						deembedPltsFileScpiEventArgs.AFRFinalGatingArg.n(tweaks.DUTFinalGate.FinalDutGatingOnlyRL);
						deembedPltsFileScpiEventArgs.AFRFinalGatingArg.l(tweaks.DUTFinalGate.FinalDutILFitting);
						num = (short)825688074;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						int num5;
						if (num4 > num5)
						{
							num = (short)888799238;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)818544653;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						if (deembedPltsFileScpiEventArgs.AFRFinalGatingArg.o())
						{
							num = (short)1451950088;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_51;
					case 4:
						deembedPltsFileScpiEventArgs.AFRFinalGatingArg.l(false);
						num = (short)1965031425;
						if (num == 0)
						{
						}
						num = (short)1912143888;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
					case 14:
						goto IL_460;
					case 6:
						num = (short)282787840;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						deembedPltsFileScpiEventArgs = new DeembedPltsFileScpiEventArgs();
						deembedPltsFileScpiEventArgs.File = deembedPltsFileScpi;
						UserSettingsTweaks tweaks = UserSettings.Instance.Tweaks;
						deembedPltsFileScpiEventArgs.ApplyFinalGating = tweaks.DUTFinalGate.FinalDutGating;
						num = (short)758251539;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						UserSettingsTweaks tweaks;
						deembedPltsFileScpiEventArgs.AFRFinalGatingArg.n(tweaks.DUTFinalGate.ILFitting.HighFreqs.Begin);
						deembedPltsFileScpiEventArgs.AFRFinalGatingArg.m(tweaks.DUTFinalGate.ILFitting.HighFreqs.End);
						deembedPltsFileScpiEventArgs.AFRFinalGatingArg.l(tweaks.DUTFinalGate.ILFitting.HighFreqs.MergePoint);
						deembedPltsFileScpiEventArgs.AFRFinalGatingArg.k(tweaks.DUTFinalGate.ILFitting.HighFreqs.MergeSpan);
						num = (short)210173972;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 9:
					case 23:
						num = (short)1778057218;
						num3 = (int)((IntPtr)num);
						continue;
					case 10:
					{
						UserSettingsTweaks tweaks;
						if (tweaks.DUTFinalGate.FinalDutGatingOnlyRL)
						{
							num = (short)521535492;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BB;
					}
					case 11:
					{
						int portIndex = (num4 + 1) / 2;
						this.DeembedPltsFileScpi.SetDeembedPortStateScpi(true, portIndex, true);
						num = (short)601620494;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						if (deembedPltsFileScpi == null)
						{
							num = (short)530120725;
							num3 = (int)((IntPtr)num);
							continue;
						}
						this.DeembedPltsFileScpi.InitDeembedPortStateScpi();
						int num5 = deembedPltsFileScpi.PortsMapping.NumOfDutPorts;
						num = (short)926482449;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 13:
					{
						if (num4 % 2 == 1)
						{
							num = (short)927858699;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int portIndex = num4 / 2;
						this.DeembedPltsFileScpi.SetDeembedPortStateScpi(false, portIndex, true);
						num = (short)1427177477;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						int num5;
						num5 /= 2;
						num = (short)1177223190;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 16:
						goto IL_BB;
					case 17:
						if (this.IsDifferential)
						{
							num = (short)469434383;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_38;
					case 18:
						return;
					case 19:
						if (deembedPltsFileScpiEventArgs.ApplyFinalGating)
						{
							num = (short)686620673;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_51;
					case 20:
						goto IL_51;
					case 21:
						goto IL_4DE;
					case 22:
						goto IL_38;
					}
					break;
					IL_38:
					num4 = 1;
					num = (short)1299447831;
					num3 = (int)((IntPtr)num);
					continue;
					IL_51:
					this.action_4(deembedPltsFileScpiEventArgs);
					this.CorrectionApplied = true;
					num = (short)1809711122;
					num3 = (int)((IntPtr)num);
					continue;
					IL_BB:
					num = (short)1157890048;
					num = (short)1341128707;
					num3 = (int)((IntPtr)num);
				}
				continue;
				IL_460:
				num4++;
				goto IL_464;
				IL_47B:
				num = (short)821297152;
				if (num == 0)
				{
				}
				num = (short)1396113420;
				num3 = (int)((IntPtr)num);
				goto IL_3F7;
			}
			return;
			IL_4DE:
			this.CorrectionApplied = false;
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600035A RID: 858 RVA: 0x00041340 File Offset: 0x0003F540
		// (remove) Token: 0x0600035B RID: 859 RVA: 0x00041424 File Offset: 0x0003F624
		public event Action<DeembedPltsFilesEventArgs> CallbackDeembedPltsFiles
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					Action<DeembedPltsFilesEventArgs> action = this.action_5;
					short num = (short)1079574530;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						IL_AB:
						Action<DeembedPltsFilesEventArgs> action2;
						switch (num2)
						{
						case 0:
							return;
						case 1:
							while (action == action2)
							{
								num = (short)306755277;
								short num3 = num;
								num = (short)252425933;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								}
								num = (short)340918272;
								if (num == 0)
								{
								}
								num = (short)12255233;
								if (num == 0)
								{
								}
								num = (short)1027407872;
								num = (short)239665152;
								num2 = (int)((IntPtr)num);
								goto IL_AB;
							}
							goto IL_06;
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						action2 = action;
						Action<DeembedPltsFilesEventArgs> value2 = (Action<DeembedPltsFilesEventArgs>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<DeembedPltsFilesEventArgs>>(ref this.action_5, value2, action2);
						num = (short)2076770305;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				for (;;)
				{
					Action<DeembedPltsFilesEventArgs> action = this.action_5;
					short num = (short)444923906;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						IL_AB:
						Action<DeembedPltsFilesEventArgs> action2;
						switch (num2)
						{
						case 0:
							return;
						case 1:
							while (action == action2)
							{
								num = (short)1887043585;
								if (num == 0)
								{
								}
								num = (short)2072530322;
								short num3 = num;
								num = (short)696798610;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								}
								num = (short)106758144;
								if (num == 0)
								{
								}
								num = (short)456458240;
								num = (short)617480192;
								num2 = (int)((IntPtr)num);
								goto IL_AB;
							}
							goto IL_06;
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						action2 = action;
						Action<DeembedPltsFilesEventArgs> value2 = (Action<DeembedPltsFilesEventArgs>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<DeembedPltsFilesEventArgs>>(ref this.action_5, value2, action2);
						num = (short)583335937;
						num2 = (int)((IntPtr)num);
					}
				}
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00041508 File Offset: 0x0003F708
		public void DoDeembed()
		{
			short num = (short)1370226688;
			switch (num)
			{
			default:
			{
				num = (short)883818509;
				int num2 = (int)((IntPtr)num);
				List<DeembedChannel>.Enumerator enumerator2;
				for (;;)
				{
					DeembedPltsFilesEventArgs deembedPltsFilesEventArgs;
					switch (num2)
					{
					case 0:
					{
						List<DeembedPltsFile> pltsFilesTobeDeembedded;
						if (pltsFilesTobeDeembedded.Count == 0)
						{
							num = (short)1384841234;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1491206168;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						if (this.DeembedFromWhere == DeembedFromWhereOption.Channels)
						{
							num = (short)1321009159;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)530448395;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						UserSettingsTweaks tweaks;
						deembedPltsFilesEventArgs.AFRFinalGatingArg.n(tweaks.DUTFinalGate.ILFitting.HighFreqs.Begin);
						deembedPltsFilesEventArgs.AFRFinalGatingArg.m(tweaks.DUTFinalGate.ILFitting.HighFreqs.End);
						deembedPltsFilesEventArgs.AFRFinalGatingArg.l(tweaks.DUTFinalGate.ILFitting.HighFreqs.MergePoint);
						deembedPltsFilesEventArgs.AFRFinalGatingArg.k(tweaks.DUTFinalGate.ILFitting.HighFreqs.MergeSpan);
						num = (short)1743257610;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
					{
						List<DeembedCalSetItem>.Enumerator enumerator;
						try
						{
							num = (short)1454637058;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_40C;
								case 3:
									num = (short)1910767617;
									num2 = (int)((IntPtr)num);
									continue;
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)1799749635;
										num2 = (int)((IntPtr)num);
										continue;
									}
									DeembedCalSetItem deembedCalSetItem = enumerator.Current;
									DeembedArgs deembedArgs = new DeembedArgs();
									deembedArgs.CalSetName = deembedCalSetItem.Name;
									deembedArgs.SaveAsANewCalSet = this.NewCalSetForDeembeddingCalSets;
									deembedArgs.NewCalSetName = deembedCalSetItem.NewName;
									deembedArgs.PortsConfig = this.DeembedPortsConfig;
									deembedArgs.CompensatePower = this.CompensateForPower;
									deembedArgs.EnableExtrapolation = this.EnableExtrapolation;
									this.Worker.DeembedCalSet(this.thePna, deembedArgs);
									num = (short)1584332800;
									num2 = (int)((IntPtr)num);
									continue;
								}
								}
								num = (short)326565892;
								num2 = (int)((IntPtr)num);
							}
							IL_40C:;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						List<DeembedCalSetItem> calSetsTobeDeembedded;
						enumerator = calSetsTobeDeembedded.GetEnumerator();
						num = (short)489357327;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_59F;
					case 5:
					{
						List<DeembedCalSetItem> calSetsTobeDeembedded = this.GetCalSetsTobeDeembedded();
						List<DeembedCalSetItem>.Enumerator enumerator = calSetsTobeDeembedded.GetEnumerator();
						num = (short)1476591619;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						if (this.DeembedFromWhere == DeembedFromWhereOption.PltsMeasurements)
						{
							num = (short)977600533;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)668270593;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						num = (short)537264128;
						num = (short)1665269761;
						if (num == 0)
						{
						}
						enumerator2 = this.GetChannelsTobeDeembedded().GetEnumerator();
						num = (short)225902596;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
					{
						deembedPltsFilesEventArgs = new DeembedPltsFilesEventArgs();
						List<DeembedPltsFile> pltsFilesTobeDeembedded;
						deembedPltsFilesEventArgs.Files = pltsFilesTobeDeembedded.ToArray();
						UserSettingsTweaks tweaks = UserSettings.Instance.Tweaks;
						deembedPltsFilesEventArgs.ApplyFinalGating = tweaks.DUTFinalGate.FinalDutGating;
						num = (short)1043988500;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						deembedPltsFilesEventArgs.AFRFinalGatingArg.l(false);
						num = (short)1546387473;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						goto IL_114;
					case 11:
						if (this.DeembedFromWhere == DeembedFromWhereOption.CalSets)
						{
							num = (short)1797652485;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BB9;
					case 12:
						goto IL_BB9;
					case 13:
						goto IL_1AE;
					case 14:
					{
						UserSettingsTweaks tweaks;
						deembedPltsFilesEventArgs.AFRFinalGatingArg.m(tweaks.DUTFinalGate.FinalDutGatingDomainIndex == 0);
						deembedPltsFilesEventArgs.AFRFinalGatingArg.k(tweaks.DUTFinalGate.FinalDutGatingCoef);
						deembedPltsFilesEventArgs.AFRFinalGatingArg.n(tweaks.DUTFinalGate.FinalDutGatingOnlyRL);
						deembedPltsFilesEventArgs.AFRFinalGatingArg.l(tweaks.DUTFinalGate.FinalDutILFitting);
						num = (short)194904087;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
						goto IL_968;
					case 16:
						goto IL_CD;
					case 17:
						break;
					case 18:
						return;
					case 19:
						if (deembedPltsFilesEventArgs.AFRFinalGatingArg.o())
						{
							num = (short)488701954;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_114;
					case 20:
						if (deembedPltsFilesEventArgs.ApplyFinalGating)
						{
							num = (short)1732313102;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_CD;
					case 21:
					{
						List<DeembedPltsFile> pltsFilesTobeDeembedded = this.GetPltsFilesTobeDeembedded();
						num = (short)780271616;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 22:
						goto IL_BB1;
					case 23:
					{
						UserSettingsTweaks tweaks;
						if (tweaks.DUTFinalGate.FinalDutGatingOnlyRL)
						{
							num = (short)954400777;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 24:
						if (this.action_5 != null)
						{
							num = (short)641007624;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BB9;
					default:
						goto IL_1AE;
					}
					num = (short)202047507;
					num2 = (int)((IntPtr)num);
					continue;
					IL_CD:
					this.action_5(deembedPltsFilesEventArgs);
					num = (short)1066401804;
					num2 = (int)((IntPtr)num);
					continue;
					IL_114:
					deembedPltsFilesEventArgs.AFRFinalGatingArg.k(this.IsBandLimitedDevice);
					num = (short)1887043600;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1AE:
					if (this.DeembedPortsConfig == null)
					{
						num = (short)1601634326;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1899036678;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_59F:
				try
				{
					num = (short)788529156;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						IL_909:
						DeembedArgs deembedArgs2;
						switch (num2)
						{
						case 0:
						{
							deembedArgs2 = new DeembedArgs();
							DeembedChannel deembedChannel;
							deembedArgs2.ChanNum = deembedChannel.ChanNum;
							deembedArgs2.PortsConfig = this.DeembedPortsConfig;
							deembedArgs2.CompensatePower = this.CompensateForPower;
							deembedArgs2.EnableExtrapolation = this.EnableExtrapolation;
							UserSettingsTweaks tweaks2 = UserSettings.Instance.Tweaks;
							deembedArgs2.ApplyFinalGating = tweaks2.DUTFinalGate.FinalDutGating;
							num = (short)537788426;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
						case 4:
							goto IL_605;
						case 2:
							goto IL_7BC;
						case 3:
						{
							if (!enumerator2.MoveNext())
							{
								num = (short)1062535183;
								num2 = (int)((IntPtr)num);
								continue;
							}
							DeembedChannel deembedChannel = enumerator2.Current;
							num = (short)1666121741;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 5:
						{
							UserSettingsTweaks tweaks2;
							deembedArgs2.AFRFinalGatingArg.m(tweaks2.DUTFinalGate.FinalDutGatingDomainIndex == 0);
							deembedArgs2.AFRFinalGatingArg.k(tweaks2.DUTFinalGate.FinalDutGatingCoef);
							deembedArgs2.AFRFinalGatingArg.n(tweaks2.DUTFinalGate.FinalDutGatingOnlyRL);
							deembedArgs2.AFRFinalGatingArg.l(tweaks2.DUTFinalGate.FinalDutILFitting);
							num = (short)279904265;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 6:
							while (deembedArgs2.AFRFinalGatingArg.o())
							{
								num = (short)971481651;
								short num3 = num;
								num = (short)1135256115;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								}
								num = (short)1700134912;
								if (num == 0)
								{
								}
								num = (short)1328480263;
								num2 = (int)((IntPtr)num);
								goto IL_909;
							}
							goto IL_7BC;
						case 7:
						{
							UserSettingsTweaks tweaks2;
							deembedArgs2.AFRFinalGatingArg.n(tweaks2.DUTFinalGate.ILFitting.HighFreqs.Begin);
							deembedArgs2.AFRFinalGatingArg.m(tweaks2.DUTFinalGate.ILFitting.HighFreqs.End);
							deembedArgs2.AFRFinalGatingArg.l(tweaks2.DUTFinalGate.ILFitting.HighFreqs.MergePoint);
							deembedArgs2.AFRFinalGatingArg.k(tweaks2.DUTFinalGate.ILFitting.HighFreqs.MergeSpan);
							num = (short)1161560066;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 8:
							goto IL_955;
						case 9:
						{
							UserSettingsTweaks tweaks2;
							if (tweaks2.DUTFinalGate.FinalDutGatingOnlyRL)
							{
								num = (short)307036171;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 10:
							if (deembedArgs2.ApplyFinalGating)
							{
								num = (short)1450704901;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_61C;
						case 11:
							deembedArgs2.AFRFinalGatingArg.l(false);
							num = (short)1578303502;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							goto IL_61C;
						case 13:
						{
							DeembedChannel deembedChannel;
							if (deembedChannel.Selected)
							{
								num = (short)1881931776;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_605;
						}
						case 14:
							break;
						case 15:
							num = (short)626655240;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							goto IL_605;
						}
						num = (short)1254424582;
						num2 = (int)((IntPtr)num);
						continue;
						IL_605:
						num = (short)142278659;
						num2 = (int)((IntPtr)num);
						continue;
						IL_61C:
						this.Worker.DeembedChannels(this.thePna, deembedArgs2);
						num = (short)1743388673;
						num2 = (int)((IntPtr)num);
						continue;
						IL_7BC:
						deembedArgs2.AFRFinalGatingArg.k(this.IsBandLimitedDevice);
						num = (short)1921253388;
						num2 = (int)((IntPtr)num);
					}
					IL_955:
					goto IL_BB9;
				}
				finally
				{
					((IDisposable)enumerator2).Dispose();
				}
				IL_968:
				try
				{
					num = (short)1661009925;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						int num4;
						switch (num2)
						{
						case 0:
						case 16:
						{
							int[] channelsApplied;
							int[] array = channelsApplied;
							num4 = 0;
							num = (short)1713897475;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							num = (short)1221066756;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
						case 5:
							goto IL_A47;
						case 3:
						case 13:
							num = (short)1898840078;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_BA0;
						case 6:
						{
							int num5;
							string csName;
							this.thePna.ApplyCalSet(num5, csName);
							num = (short)1534853132;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 7:
						{
							DeembedCalSetItem deembedCalSetItem2;
							string csName = deembedCalSetItem2.NewName;
							num = (short)1289289728;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 8:
						{
							string csName = string.Empty;
							num = (short)68157450;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 9:
						{
							List<DeembedCalSetItem>.Enumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num = (short)1404436481;
								num2 = (int)((IntPtr)num);
								continue;
							}
							DeembedCalSetItem deembedCalSetItem2 = enumerator.Current;
							int[] channelsApplied = deembedCalSetItem2.GetChannelsApplied();
							num = (short)626524171;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 10:
						{
							if (this.NewCalSetForDeembeddingCalSets)
							{
								num = (short)1259012103;
								num2 = (int)((IntPtr)num);
								continue;
							}
							DeembedCalSetItem deembedCalSetItem2;
							string csName = deembedCalSetItem2.Name;
							num = (short)864157712;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 11:
						{
							int[] channelsApplied;
							if (channelsApplied.Length != 0)
							{
								num = (short)1694564360;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_A47;
						}
						case 12:
							break;
						case 14:
						{
							int[] array;
							if (num4 >= array.Length)
							{
								num = (short)1985740802;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int num5 = array[num4];
							num = (short)590151695;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 15:
						{
							int num5;
							if (num5 >= 1)
							{
								num = (short)767361030;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						default:
							goto IL_A47;
						}
						num4++;
						num = (short)2040201229;
						num2 = (int)((IntPtr)num);
						continue;
						IL_A47:
						num = (short)1924661257;
						num2 = (int)((IntPtr)num);
					}
					IL_BA0:
					goto IL_BB9;
				}
				finally
				{
					List<DeembedCalSetItem>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return;
				IL_BB1:
				this.CorrectionApplied = false;
				return;
				IL_BB9:
				this.CorrectionApplied = true;
				return;
			}
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00042124 File Offset: 0x00040324
		public List<DeembedChannel> GetChannelsTobeDeembedded()
		{
			List<DeembedChannel> list = new List<DeembedChannel>();
			IEnumerator<DeembedChannel> enumerator = this.ExistingPnaChannels.GetEnumerator();
			short num;
			try
			{
				num = (short)650575876;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
					{
						DeembedChannel deembedChannel;
						list.Add(deembedChannel);
						num = (short)1560543232;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_128;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)395313157;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DeembedChannel deembedChannel = enumerator.Current;
						num = (short)1171899361;
						short num3 = num;
						num = (short)204653537;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1079508992;
							if (num == 0)
							{
							}
							num = (short)11665414;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 5:
						num = (short)706543618;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
					{
						DeembedChannel deembedChannel;
						if (deembedChannel.Selected)
						{
							num = (short)178913281;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					num = (short)1647771651;
					num2 = (int)((IntPtr)num);
				}
				IL_128:;
			}
			finally
			{
				num = (short)1892483074;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_18F;
					case 1:
						enumerator.Dispose();
						num = (short)1747714049;
						if (num == 0)
						{
						}
						num = (short)344522752;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num = (short)644677633;
					num2 = (int)((IntPtr)num);
				}
				IL_18F:;
			}
			num = (short)1359872000;
			return list;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000422E8 File Offset: 0x000404E8
		public List<DeembedCalSetItem> GetCalSetsTobeDeembedded()
		{
			short num = (short)892010496;
			switch (num)
			{
			}
			List<DeembedCalSetItem> list;
			for (;;)
			{
				list = new List<DeembedCalSetItem>();
				IEnumerator<DeembedCalSetItem> enumerator = this.AppliedCalSets.GetEnumerator();
				num = (short)1355743239;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
					case 8:
						num = (short)1712521217;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						DeembedCalSetItem[] otherCalSetsToBeDeembedded;
						if (num3 >= otherCalSetsToBeDeembedded.Length)
						{
							num = (short)477888513;
							if (num == 0)
							{
							}
							num = (short)2061959174;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DeembedCalSetItem item = otherCalSetsToBeDeembedded[num3];
						num = (short)1518469129;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
						goto IL_42;
					case 3:
					{
						num = (short)1890779136;
						DeembedCalSetItem[] otherCalSetsToBeDeembedded = this.OtherCalSetsToBeDeembedded;
						num3 = 0;
						num = (short)120520704;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						if (this.DeembedOtherCalSets)
						{
							num = (short)1639317507;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return list;
					case 5:
					{
						DeembedCalSetItem item;
						list.Add(item);
						num = (short)1838940162;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 6:
						return list;
					case 7:
						try
						{
							num = (short)222363654;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								num = (short)68345706;
								short num4 = num;
								num = (short)1067573098;
								switch ((num4 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_1D3;
								}
								num = (short)98369536;
								if (num == 0)
								{
								}
								switch (num2)
								{
								case 0:
								{
									DeembedCalSetItem deembedCalSetItem;
									if (!list.Contains(deembedCalSetItem))
									{
										num = (short)255393795;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)867303429;
										num2 = (int)((IntPtr)num);
										continue;
									}
									DeembedCalSetItem deembedCalSetItem = enumerator.Current;
									num = (short)218365954;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 2:
								{
									DeembedCalSetItem deembedCalSetItem;
									if (deembedCalSetItem.Selected)
									{
										num = (short)851247112;
										num2 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 3:
								{
									DeembedCalSetItem deembedCalSetItem;
									list.Add(deembedCalSetItem);
									num = (short)899088391;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 4:
									goto IL_1D3;
								case 5:
									num = (short)718077956;
									num2 = (int)((IntPtr)num);
									continue;
								case 8:
									num = (short)940965888;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)16252929;
								num2 = (int)((IntPtr)num);
							}
							IL_1D3:;
						}
						finally
						{
							num = (short)385679362;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_22D;
								case 1:
									enumerator.Dispose();
									num = (short)281870336;
									num2 = (int)((IntPtr)num);
									continue;
								}
								if (enumerator == null)
								{
									break;
								}
								num = (short)749535233;
								num2 = (int)((IntPtr)num);
							}
							IL_22D:;
						}
						num = (short)931201028;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						DeembedCalSetItem item;
						if (!list.Contains(item))
						{
							num = (short)937164805;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_42;
					}
					}
					break;
					IL_42:
					num3++;
					num = (short)1060372488;
					num2 = (int)((IntPtr)num);
				}
			}
			return list;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00042658 File Offset: 0x00040858
		public List<DeembedPltsFile> GetPltsFilesTobeDeembedded()
		{
			short num = (short)1310851072;
			switch (num)
			{
			}
			List<DeembedPltsFile> list;
			IEnumerator<DeembedPltsFile> enumerator;
			for (;;)
			{
				list = new List<DeembedPltsFile>();
				num = (short)1297154049;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1261830144;
						num = (short)1635385345;
						if (num == 0)
						{
						}
						IEnumerable<DeembedPltsFile> enumerable;
						enumerator = enumerable.GetEnumerator();
						num = (short)938082307;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						IEnumerable<DeembedPltsFile> enumerable = this.OpenedPltsFiles.Where(new Func<DeembedPltsFile, bool>(AutoFixtureRemoval.<>c.<>9.method_1));
						num = (short)414121986;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 2:
					{
						IEnumerable<DeembedPltsFile> enumerable;
						if (enumerable != null)
						{
							num = (short)779157504;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return list;
					}
					case 3:
						goto IL_DE;
					}
					break;
				}
			}
			IL_DE:
			try
			{
				num = (short)2123497474;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_1BC;
					case 2:
					{
						num = (short)1677649948;
						short num3 = num;
						num = (short)917891100;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1344929792;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					case 3:
						num = (short)383254529;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = (short)1727463427;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DeembedPltsFile item = enumerator.Current;
						list.Add(item);
						num = (short)2088632320;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)1424752644;
					num2 = (int)((IntPtr)num);
				}
				IL_1BC:;
			}
			finally
			{
				num = (short)758906882;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_216;
					case 1:
						enumerator.Dispose();
						num = (short)714932224;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num = (short)127270913;
					num2 = (int)((IntPtr)num);
				}
				IL_216:;
			}
			return list;
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000360 RID: 864 RVA: 0x00042890 File Offset: 0x00040A90
		// (remove) Token: 0x06000361 RID: 865 RVA: 0x00042978 File Offset: 0x00040B78
		public event Action<DeembedPltsFileScpiEventArgs> CallbackUndoDeembedPltsFileByScpi
		{
			[CompilerGenerated]
			add
			{
				short num = (short)11665409;
				if (num != 0)
				{
				}
				for (;;)
				{
					Action<DeembedPltsFileScpiEventArgs> action = this.action_6;
					num = (short)2047541250;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						IL_AD:
						Action<DeembedPltsFileScpiEventArgs> action2;
						switch (num2)
						{
						case 0:
							return;
						case 1:
							while (action == action2)
							{
								num = (short)268861299;
								short num3 = num;
								num = (short)1431011187;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								}
								num = (short)1701249024;
								if (num == 0)
								{
								}
								num = (short)607846400;
								num = (short)697040896;
								num2 = (int)((IntPtr)num);
								goto IL_AD;
							}
							goto IL_19;
						case 2:
							goto IL_19;
						}
						break;
						IL_19:
						action2 = action;
						Action<DeembedPltsFileScpiEventArgs> value2 = (Action<DeembedPltsFileScpiEventArgs>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<DeembedPltsFileScpiEventArgs>>(ref this.action_6, value2, action2);
						num = (short)1242955777;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				short num;
				for (;;)
				{
					Action<DeembedPltsFileScpiEventArgs> action = this.action_6;
					num = (short)268369922;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						IL_91:
						Action<DeembedPltsFileScpiEventArgs> action2;
						switch (num2)
						{
						case 0:
							goto IL_BD;
						case 1:
							while (action == action2)
							{
								num = (short)2058814945;
								short num3 = num;
								num = (short)293537249;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								}
								num = (short)258670592;
								if (num == 0)
								{
								}
								num = (short)527237120;
								num2 = (int)((IntPtr)num);
								goto IL_91;
							}
							goto IL_06;
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						action2 = action;
						Action<DeembedPltsFileScpiEventArgs> value2 = (Action<DeembedPltsFileScpiEventArgs>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<DeembedPltsFileScpiEventArgs>>(ref this.action_6, value2, action2);
						num = (short)619839489;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_BD:
				num = (short)1233715200;
				num = (short)1281753089;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00042A5C File Offset: 0x00040C5C
		public void UndoDeembedByScpi()
		{
			short num;
			for (;;)
			{
				this.CorrectionApplied = false;
				if (this.DeembedPltsFileScpi != null)
				{
					num = (short)1207042843;
					short num2 = num;
					num = (short)707003163;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				return;
			}
			num = (short)1576861696;
			num = (short)246218753;
			if (num == 0)
			{
			}
			num = (short)1298661376;
			if (num == 0)
			{
			}
			DeembedPltsFileScpiEventArgs deembedPltsFileScpiEventArgs = new DeembedPltsFileScpiEventArgs();
			deembedPltsFileScpiEventArgs.File = this.DeembedPltsFileScpi;
			this.action_6(deembedPltsFileScpiEventArgs);
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000363 RID: 867 RVA: 0x00042AF8 File Offset: 0x00040CF8
		// (remove) Token: 0x06000364 RID: 868 RVA: 0x00042BDC File Offset: 0x00040DDC
		public event Action<DeembedPltsFilesEventArgs> CallbackUndoDeembedPltsFiles
		{
			[CompilerGenerated]
			add
			{
				short num;
				for (;;)
				{
					Action<DeembedPltsFilesEventArgs> action = this.action_7;
					num = (short)1095106562;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						IL_91:
						Action<DeembedPltsFilesEventArgs> action2;
						switch (num2)
						{
						case 0:
							goto IL_BD;
						case 1:
							while (action == action2)
							{
								num = (short)726682523;
								short num3 = num;
								num = (short)158813083;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								}
								num = (short)1550188544;
								if (num == 0)
								{
								}
								num = (short)1196032000;
								num2 = (int)((IntPtr)num);
								goto IL_91;
							}
							goto IL_06;
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						action2 = action;
						Action<DeembedPltsFilesEventArgs> value2 = (Action<DeembedPltsFilesEventArgs>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<DeembedPltsFilesEventArgs>>(ref this.action_7, value2, action2);
						num = (short)1757675521;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_BD:
				num = (short)103743488;
				num = (short)2079850497;
				if (num == 0)
				{
				}
			}
			[CompilerGenerated]
			remove
			{
				for (;;)
				{
					Action<DeembedPltsFilesEventArgs> action = this.action_7;
					short num = (short)227475458;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						IL_B1:
						num = (short)2120089601;
						if (num != 0)
						{
						}
						Action<DeembedPltsFilesEventArgs> action2;
						switch (num2)
						{
						case 0:
							return;
						case 1:
							while (action == action2)
							{
								num = (short)1122776505;
								short num3 = num;
								num = (short)1203910073;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								}
								num = (short)1456209920;
								if (num == 0)
								{
								}
								num = (short)554893312;
								num = (short)1245642752;
								num2 = (int)((IntPtr)num);
								goto IL_B1;
							}
							goto IL_83;
						case 2:
							goto IL_83;
						}
						break;
						IL_83:
						action2 = action;
						Action<DeembedPltsFilesEventArgs> value2 = (Action<DeembedPltsFilesEventArgs>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<DeembedPltsFilesEventArgs>>(ref this.action_7, value2, action2);
						num = (short)1720909825;
						num2 = (int)((IntPtr)num);
					}
				}
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00042CD0 File Offset: 0x00040ED0
		public void UndoDeembed()
		{
			short num = (short)1413873664;
			switch (num)
			{
			}
			List<DeembedPltsFile> pltsFilesTobeDeembedded;
			for (;;)
			{
				this.CorrectionApplied = false;
				num = (short)237830154;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_216;
					case 2:
						if (this.DeembedFromWhere == DeembedFromWhereOption.Channels)
						{
							num = (short)992739340;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1051852801;
						if (num == 0)
						{
						}
						num = (short)691535877;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (this.action_7 != null)
						{
							num = (short)1189085190;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 4:
						pltsFilesTobeDeembedded = this.GetPltsFilesTobeDeembedded();
						num = (short)1557594120;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						if (this.DeembedFromWhere == DeembedFromWhereOption.CalSets)
						{
							num = (short)330104841;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 6:
						goto IL_3DF;
					case 7:
						return;
					case 8:
						if (pltsFilesTobeDeembedded.Count == 0)
						{
							num = (short)1372782599;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)770899971;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
					{
						num = (short)102054906;
						short num3 = num;
						num = (short)182991866;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_63;
						}
						goto Block_4;
					}
					case 10:
						num = (short)334430208;
						if (this.DeembedPortsConfig == null)
						{
							num = (short)1937768448;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)779419659;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (this.DeembedFromWhere == DeembedFromWhereOption.PltsMeasurements)
						{
							num = (short)1311113220;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_63;
					case 12:
					{
						IEnumerator<DeembedChannel> enumerator = this.ExistingPnaChannels.GetEnumerator();
						num = (short)256245761;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
					IL_63:
					num = (short)273154050;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_4:
			goto IL_3FE;
			IL_216:
			try
			{
				num = (short)759758854;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						IEnumerator<DeembedChannel> enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)11206659;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DeembedChannel deembedChannel = enumerator.Current;
						num = (short)1672478722;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						DeembedChannel deembedChannel;
						if (!deembedChannel.IsFixturingOnWhenStarts)
						{
							num = (short)1845755909;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
					{
						DeembedChannel deembedChannel;
						if (deembedChannel.Selected)
						{
							num = (short)2070675464;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						num = (short)851443716;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_383;
					case 5:
					{
						int chanNum;
						this.thePna.SetFixturingOFF(chanNum);
						num = (short)1228275719;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						DeembedChannel deembedChannel;
						int chanNum = deembedChannel.ChanNum;
						DeembedArgs deembedArgs = new DeembedArgs();
						deembedArgs.ChanNum = chanNum;
						deembedArgs.PortsConfig = this.DeembedPortsConfig;
						deembedArgs.CompensatePower = this.CompensateForPower;
						deembedArgs.EnableExtrapolation = this.EnableExtrapolation;
						this.Worker.UndoDeembedChannels(this.thePna, deembedArgs);
						num = (short)540278785;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)1265631232;
					num2 = (int)((IntPtr)num);
				}
				IL_383:;
			}
			finally
			{
				num = (short)1695940610;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					IEnumerator<DeembedChannel> enumerator;
					switch (num2)
					{
					case 0:
						goto IL_3DD;
					case 1:
						enumerator.Dispose();
						num = (short)1815609344;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num = (short)2103705601;
					num2 = (int)((IntPtr)num);
				}
				IL_3DD:;
			}
			return;
			IL_3DF:
			DeembedPltsFilesEventArgs deembedPltsFilesEventArgs = new DeembedPltsFilesEventArgs();
			deembedPltsFilesEventArgs.Files = pltsFilesTobeDeembedded.ToArray();
			this.action_7(deembedPltsFilesEventArgs);
			return;
			IL_3FE:
			num = (short)1268776960;
			if (num == 0)
			{
			}
			throw new Exception("Can NOT undo de-embedding Cal Set(s).");
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000366 RID: 870 RVA: 0x00043114 File Offset: 0x00041314
		// (remove) Token: 0x06000367 RID: 871 RVA: 0x000431F0 File Offset: 0x000413F0
		public event Action<SetPltsSystemZ0ScpiEventArgs> CallbackSetPltsSystemZ0ByScpi
		{
			[CompilerGenerated]
			add
			{
				short num = (short)997982208;
				num = (short)785199734;
				short num2 = num;
				num = (short)389100150;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)843513857;
					if (num == 0)
					{
					}
					num = (short)271319040;
					if (num != 0)
					{
					}
					for (;;)
					{
						Action<SetPltsSystemZ0ScpiEventArgs> action = this.action_8;
						num = (short)1633484801;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							Action<SetPltsSystemZ0ScpiEventArgs> action2;
							switch (num3)
							{
							case 0:
								return;
							case 1:
								goto IL_75;
							case 2:
								if (action == action2)
								{
									num = (short)1629356032;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_75;
							}
							break;
							IL_75:
							action2 = action;
							Action<SetPltsSystemZ0ScpiEventArgs> value2 = (Action<SetPltsSystemZ0ScpiEventArgs>)Delegate.Combine(action2, value);
							action = Interlocked.CompareExchange<Action<SetPltsSystemZ0ScpiEventArgs>>(ref this.action_8, value2, action2);
							num = (short)152829954;
							num3 = (int)((IntPtr)num);
						}
					}
					break;
				}
			}
			[CompilerGenerated]
			remove
			{
				short num = (short)1502674944;
				num = (short)1756520681;
				short num2 = num;
				num = (short)1412522217;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)936312832;
					if (num != 0)
					{
					}
					for (;;)
					{
						Action<SetPltsSystemZ0ScpiEventArgs> action = this.action_8;
						num = (short)241303553;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							Action<SetPltsSystemZ0ScpiEventArgs> action2;
							switch (num3)
							{
							case 0:
								return;
							case 1:
								goto IL_75;
							case 2:
								num = (short)992804865;
								if (num == 0)
								{
								}
								if (action == action2)
								{
									num = (short)1721106432;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_75;
							}
							break;
							IL_75:
							action2 = action;
							Action<SetPltsSystemZ0ScpiEventArgs> value2 = (Action<SetPltsSystemZ0ScpiEventArgs>)Delegate.Remove(action2, value);
							action = Interlocked.CompareExchange<Action<SetPltsSystemZ0ScpiEventArgs>>(ref this.action_8, value2, action2);
							num = (short)1398341634;
							num3 = (int)((IntPtr)num);
						}
					}
					break;
				}
			}
		}

		// Token: 0x06000368 RID: 872 RVA: 0x000432CC File Offset: 0x000414CC
		public void SetSystemZ0ToCalibrationReferenceZ0Scpi()
		{
			short num = (short)1173684228;
			int num2 = (int)((IntPtr)num);
			double double_;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1995374603;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					if (this.FixturesNumber == FixturesNumberOption.FixtureA)
					{
						num = (short)752943104;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1993867276;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return;
				case 3:
					if (this.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
					{
						num = (short)1941045266;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)169279489;
					if (num == 0)
					{
					}
					num = (short)1875771408;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_221;
				case 5:
				case 6:
				case 7:
				case 13:
				case 15:
					goto IL_32A;
				case 8:
					double_ = this.SpecifiedZ0;
					num = (short)19529733;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					return;
				case 10:
					double_ = (this.ZfixA + this.ZfixB) / 2.0;
					num = (short)1875050511;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					if (this.IsSingleEnded)
					{
						num = (short)329711630;
						num2 = (int)((IntPtr)num);
						continue;
					}
					double_ = (this.ZfixA / 2.0 + this.ZfixAcomn * 2.0) / 2.0;
					num = (short)2123038727;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					if (this.IsSingleEnded)
					{
						num = (short)2044461066;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2132213760;
					double_ = (this.ZfixA / 2.0 + this.ZfixAcomn * 2.0 + this.ZfixB / 2.0 + this.ZfixBcomn * 2.0) / 4.0;
					num = (short)566165510;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
					double_ = this.ZfixA;
					num = (short)1550057485;
					num2 = (int)((IntPtr)num);
					continue;
				case 16:
				{
					if (this.CalRefZ0Option != CalibrationReferenceZ0Option.SpecifiedZ0)
					{
						return;
					}
					num = (short)1609567179;
					short num3 = num;
					num = (short)1642138571;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)460193792;
						if (num == 0)
						{
						}
						num = (short)250675208;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 17:
					if (this.CalRefZ0Option == CalibrationReferenceZ0Option.SystemZ0)
					{
						num = (short)271384585;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 18:
					num = (short)454426625;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_221;
				}
				double_ = 50.0;
				num = (short)2018705411;
				num2 = (int)((IntPtr)num);
				continue;
				IL_221:
				if (!this.DoSetSystemZ0ToCalRefZ0)
				{
					num = (short)255197186;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1624440849;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_32A:
			this.method_18(double_);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0004360C File Offset: 0x0004180C
		public void Undo_SetSystemZ0ToCalibrationReferenceZ0Scpi()
		{
			short num;
			for (;;)
			{
				num = (short)775880705;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_86;
					case 1:
						num = (short)964100097;
						if (num == 0)
						{
						}
						break;
					case 2:
						return;
					case 3:
						if (this.CalRefZ0Option == CalibrationReferenceZ0Option.SystemZ0)
						{
							num = (short)649789440;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D3;
					}
					if (!this.DoSetSystemZ0ToCalRefZ0)
					{
						num = (short)1481244674;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)189005827;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_86:
				num = (short)1542559236;
				short num3 = num;
				num = (short)1537578500;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_B7;
				}
			}
			IL_B7:
			num = (short)327614464;
			if (num == 0)
			{
			}
			num = (short)1804861440;
			return;
			IL_D3:
			double systemZ = this.SystemZ0;
			this.method_18(systemZ);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x000436FC File Offset: 0x000418FC
		private void method_18(double double_5)
		{
			short num = (short)1781844680;
			short num2 = num;
			num = (short)906742472;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)1833304064;
				if (num == 0)
				{
				}
				num = (short)1019740162;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_F8;
					case 1:
						return;
					case 2:
						num = (short)1982267393;
						if (num == 0)
						{
						}
						break;
					case 3:
						num = (short)1896808452;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						if (this.action_8 != null)
						{
							num = (short)1931542528;
							num = (short)286654464;
							num3 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					if (this.DeembedFromWhere == DeembedFromWhereOption.PltsMeasurements)
					{
						num = (short)34275331;
						num3 = (int)((IntPtr)num);
					}
					else
					{
						this.thePna.SystemZ0 = double_5;
						num = (short)97452033;
						num3 = (int)((IntPtr)num);
					}
				}
				return;
			}
			}
			IL_F8:
			SetPltsSystemZ0ScpiEventArgs setPltsSystemZ0ScpiEventArgs = new SetPltsSystemZ0ScpiEventArgs();
			setPltsSystemZ0ScpiEventArgs.Double_0 = double_5;
			setPltsSystemZ0ScpiEventArgs.File = this.DeembedPltsFileScpi;
			this.action_8(setPltsSystemZ0ScpiEventArgs);
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x0600036B RID: 875 RVA: 0x00043828 File Offset: 0x00041A28
		// (remove) Token: 0x0600036C RID: 876 RVA: 0x00043904 File Offset: 0x00041B04
		public event Action<SetPltsSystemZ0EventArgs> CallbackSetPltsSystemZ0
		{
			[CompilerGenerated]
			add
			{
				short num = (short)2124808192;
				num = (short)1874260894;
				short num2 = num;
				num = (short)579072926;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)2056847360;
					if (num != 0)
					{
					}
					for (;;)
					{
						Action<SetPltsSystemZ0EventArgs> action = this.action_9;
						num = (short)348389377;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							Action<SetPltsSystemZ0EventArgs> action2;
							switch (num3)
							{
							case 0:
								return;
							case 1:
								goto IL_75;
							case 2:
								num = (short)779091969;
								if (num == 0)
								{
								}
								if (action == action2)
								{
									num = (short)1168244736;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_75;
							}
							break;
							IL_75:
							action2 = action;
							Action<SetPltsSystemZ0EventArgs> value2 = (Action<SetPltsSystemZ0EventArgs>)Delegate.Combine(action2, value);
							action = Interlocked.CompareExchange<Action<SetPltsSystemZ0EventArgs>>(ref this.action_9, value2, action2);
							num = (short)1195114498;
							num3 = (int)((IntPtr)num);
						}
					}
					break;
				}
			}
			[CompilerGenerated]
			remove
			{
				short num = (short)453181440;
				num = (short)1881840003;
				short num2 = num;
				num = (short)586586499;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1427243008;
					if (num != 0)
					{
					}
					for (;;)
					{
						num = (short)210436097;
						if (num != 0)
						{
						}
						Action<SetPltsSystemZ0EventArgs> action = this.action_9;
						num = (short)145096705;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							Action<SetPltsSystemZ0EventArgs> action2;
							switch (num3)
							{
							case 0:
								return;
							case 1:
								goto IL_7E;
							case 2:
								if (action == action2)
								{
									num = (short)6488064;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_7E;
							}
							break;
							IL_7E:
							action2 = action;
							Action<SetPltsSystemZ0EventArgs> value2 = (Action<SetPltsSystemZ0EventArgs>)Delegate.Remove(action2, value);
							action = Interlocked.CompareExchange<Action<SetPltsSystemZ0EventArgs>>(ref this.action_9, value2, action2);
							num = (short)1825112066;
							num3 = (int)((IntPtr)num);
						}
					}
					break;
				}
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x000439E8 File Offset: 0x00041BE8
		public void SetSystemZ0ToCalibrationReferenceZ0()
		{
			short num = (short)1379926020;
			int num2 = (int)((IntPtr)num);
			double double_;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1031405579;
					num2 = (int)((IntPtr)num);
					continue;
				case 1:
					if (this.FixturesNumber == FixturesNumberOption.FixtureA)
					{
						num = (short)607453184;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1906311180;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return;
				case 3:
					if (this.CalRefZ0Option == CalibrationReferenceZ0Option.MeasuredFixtureZ0)
					{
						num = (short)215547922;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)890372112;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					goto IL_221;
				case 5:
				case 6:
				case 7:
				case 13:
					goto IL_32A;
				case 8:
					double_ = this.SpecifiedZ0;
					num = (short)1150746629;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					return;
				case 10:
					double_ = (this.ZfixA + this.ZfixB) / 2.0;
					num = (short)1614348303;
					num2 = (int)((IntPtr)num);
					continue;
				case 11:
					if (this.IsSingleEnded)
					{
						num = (short)1426259982;
						num2 = (int)((IntPtr)num);
						continue;
					}
					double_ = (this.ZfixA / 2.0 + this.ZfixAcomn * 2.0) / 2.0;
					num = (short)66256903;
					num2 = (int)((IntPtr)num);
					continue;
				case 12:
					if (this.IsSingleEnded)
					{
						num = (short)1560608778;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1138294784;
					double_ = (this.ZfixA / 2.0 + this.ZfixAcomn * 2.0 + this.ZfixB / 2.0 + this.ZfixBcomn * 2.0) / 4.0;
					num = (short)700252166;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
					double_ = this.ZfixA;
					num = (short)1139736589;
					num2 = (int)((IntPtr)num);
					continue;
				case 15:
					goto IL_319;
				case 16:
				{
					if (this.CalRefZ0Option != CalibrationReferenceZ0Option.SpecifiedZ0)
					{
						return;
					}
					num = (short)586861982;
					short num3 = num;
					num = (short)1758842270;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)1357316096;
						if (num == 0)
						{
						}
						num = (short)367656968;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 17:
					if (this.CalRefZ0Option == CalibrationReferenceZ0Option.SystemZ0)
					{
						num = (short)342949897;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 18:
					num = (short)1383661569;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_221;
				}
				double_ = 50.0;
				num = (short)544407555;
				num2 = (int)((IntPtr)num);
				continue;
				IL_221:
				if (!this.DoSetSystemZ0ToCalRefZ0)
				{
					num = (short)1590624258;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)291504145;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_319:
			num = (short)1838743553;
			if (num == 0)
			{
			}
			IL_32A:
			this.method_19(double_);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00043D28 File Offset: 0x00041F28
		public void Undo_SetSystemZ0ToCalibrationReferenceZ0()
		{
			short num;
			for (;;)
			{
				num = (short)279773185;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_75;
					case 2:
						return;
					case 3:
						if (this.CalRefZ0Option == CalibrationReferenceZ0Option.SystemZ0)
						{
							num = (short)1587871744;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D3;
					}
					if (!this.DoSetSystemZ0ToCalRefZ0)
					{
						num = (short)1750925314;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)282525699;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_75:
				num = (short)1496139173;
				short num3 = num;
				num = (short)1786660261;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_A6;
				}
			}
			IL_A6:
			num = (short)1699217408;
			if (num == 0)
			{
			}
			num = (short)624033793;
			if (num == 0)
			{
			}
			num = (short)135659520;
			return;
			IL_D3:
			double systemZ = this.SystemZ0;
			this.method_19(systemZ);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00043E18 File Offset: 0x00042018
		private void method_19(double double_5)
		{
			short num = (short)298647552;
			switch (num)
			{
			default:
			{
				num = (short)3932162;
				int num2 = (int)((IntPtr)num);
				SetPltsSystemZ0EventArgs setPltsSystemZ0EventArgs;
				List<DeembedPltsFile> list;
				IEnumerator<DeembedPltsFile> enumerator;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.action_9 != null)
						{
							num = (short)257949701;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					case 1:
						goto IL_150;
					case 2:
						num = (short)1047003136;
						break;
					case 3:
						return;
					case 4:
						num = (short)470941696;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						num = (short)684785665;
						if (num == 0)
						{
						}
						for (;;)
						{
							setPltsSystemZ0EventArgs = new SetPltsSystemZ0EventArgs();
							setPltsSystemZ0EventArgs.Double_0 = double_5;
							list = new List<DeembedPltsFile>();
							enumerator = this.OpenedPltsFiles.GetEnumerator();
							num = (short)1681648126;
							short num3 = num;
							num = (short)596240894;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_94;
							}
						}
						IL_94:
						num = (short)127401984;
						if (num == 0)
						{
						}
						num = (short)925171713;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (this.DeembedFromWhere == DeembedFromWhereOption.PltsMeasurements)
					{
						num = (short)136052740;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						this.thePna.SystemZ0 = double_5;
						num = (short)314310659;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_150:
				try
				{
					num = (short)341639168;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 1:
							goto IL_268;
						case 2:
						{
							DeembedPltsFile deembedPltsFile;
							list.Add(deembedPltsFile);
							num = (short)1187053571;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 4:
						{
							DeembedPltsFile deembedPltsFile;
							if (deembedPltsFile.IsApplied)
							{
								num = (short)654311426;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 5:
							num = (short)914882564;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
						{
							if (!enumerator.MoveNext())
							{
								num = (short)1867120647;
								num2 = (int)((IntPtr)num);
								continue;
							}
							DeembedPltsFile deembedPltsFile = enumerator.Current;
							num = (short)1396834312;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 7:
							num = (short)429457409;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
						{
							DeembedPltsFile deembedPltsFile;
							if (deembedPltsFile.Selected)
							{
								num = (short)1687748613;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						num = (short)1270022150;
						num2 = (int)((IntPtr)num);
					}
					IL_268:;
				}
				finally
				{
					num = (short)1710292993;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_2C2;
						case 2:
							enumerator.Dispose();
							num = (short)1796866048;
							num2 = (int)((IntPtr)num);
							continue;
						}
						if (enumerator == null)
						{
							break;
						}
						num = (short)1239154690;
						num2 = (int)((IntPtr)num);
					}
					IL_2C2:;
				}
				setPltsSystemZ0EventArgs.Files = list.ToArray();
				this.action_9(setPltsSystemZ0EventArgs);
				return;
			}
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00044120 File Offset: 0x00042320
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00044190 File Offset: 0x00042390
		public DataFileTypes FixtureFileType
		{
			[DebuggerStepThrough]
			get
			{
				short num = (short)1805638084;
				short num2 = num;
				num = (short)1112398276;
				switch (num2 == num)
				{
				default:
					num = (short)1981808641;
					if (num == 0)
					{
					}
					num = (short)920059904;
					if (num == 0)
					{
					}
					num = (short)983760896;
					return this.dataFileTypes_0;
				}
			}
			set
			{
				short num = (short)646526551;
				short num2 = num;
				num = (short)1254766167;
				switch (num2 == num)
				{
				default:
					num = (short)1217003520;
					if (num == 0)
					{
					}
					num = (short)833093633;
					if (num == 0)
					{
					}
					num = (short)1920073728;
					this.dataFileTypes_0 = value;
					this.NotifyPropertyChanged("FixtureFileType");
					return;
				}
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0004420C File Offset: 0x0004240C
		// (set) Token: 0x06000373 RID: 883 RVA: 0x0004427C File Offset: 0x0004247C
		public bool Make4PortFixtureFrom2PortCharacterization
		{
			get
			{
				short num = (short)1582348468;
				short num2 = num;
				num = (short)906213556;
				switch (num2 == num)
				{
				default:
					num = (short)491323393;
					if (num == 0)
					{
					}
					num = (short)1955069952;
					if (num == 0)
					{
					}
					num = (short)1043595264;
					return this.bool_22;
				}
			}
			set
			{
				short num = (short)1044103393;
				short num2 = num;
				num = (short)119521505;
				switch (num2 == num)
				{
				default:
					num = (short)1027670017;
					if (num == 0)
					{
					}
					num = (short)1665204224;
					if (num == 0)
					{
					}
					num = (short)1418919936;
					this.bool_22 = value;
					this.NotifyPropertyChanged("Make4PortFixtureFrom2PortCharacterization");
					return;
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000374 RID: 884 RVA: 0x000442F8 File Offset: 0x000424F8
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00044368 File Offset: 0x00042568
		public FixtureFilePortOrientationOption FixtureFilePortOrientation
		{
			get
			{
				short num = (short)1140164329;
				short num2 = num;
				num = (short)1714325225;
				switch (num2 == num)
				{
				default:
					num = (short)952827905;
					if (num == 0)
					{
					}
					num = (short)2045509632;
					if (num == 0)
					{
					}
					num = (short)2034892800;
					return this.fixtureFilePortOrientationOption_0;
				}
			}
			set
			{
				short num = (short)533113773;
				short num2 = num;
				num = (short)446606253;
				switch (num2 == num)
				{
				default:
					num = (short)1381892097;
					if (num == 0)
					{
					}
					num = (short)2067333120;
					if (num == 0)
					{
					}
					num = (short)107479040;
					this.fixtureFilePortOrientationOption_0 = value;
					this.NotifyPropertyChanged("FixtureFilePortOrientation");
					return;
				}
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000376 RID: 886 RVA: 0x000443E4 File Offset: 0x000425E4
		public static string LocalAppDataFolder
		{
			get
			{
				short num = (short)1648164864;
				num = (short)1031405570;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					string path;
					switch (num2)
					{
					case 0:
					{
						IL_8A:
						num = (short)1160023790;
						short num3 = num;
						num = (short)510758638;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_BD;
						}
						goto Block_2;
					}
					case 1:
						Directory.CreateDirectory(path);
						num = (short)103940101;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_BD;
					case 3:
						if (!Directory.Exists(path))
						{
							num = (short)326303745;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 4:
						path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\Keysight\\Network Analyzer\\AFR";
						num = (short)1743912963;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
						break;
					default:
						goto IL_7E;
					}
					AutoFixtureRemoval.string_6 = path;
					num = (short)558432256;
					num2 = (int)((IntPtr)num);
					continue;
					IL_7E:
					if (!string.IsNullOrEmpty(AutoFixtureRemoval.string_6))
					{
						goto IL_8A;
					}
					num = (short)1040515076;
					num2 = (int)((IntPtr)num);
					continue;
					IL_BD:
					num = (short)1201078273;
					if (num != 0)
					{
						goto IL_7E;
					}
					goto IL_7E;
				}
				Block_2:
				num = (short)1905786880;
				if (num == 0)
				{
				}
				return AutoFixtureRemoval.string_6;
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00044528 File Offset: 0x00042728
		public string GetLocalDataFolder()
		{
			short num = (short)6182927;
			short num2 = num;
			num = (short)846813199;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_13A:
				num = (short)706674694;
				num3 = (int)((IntPtr)num);
				break;
			default:
				num = (short)258670592;
				if (num != 0)
				{
					goto IL_117;
				}
				goto IL_117;
			}
			string text;
			for (;;)
			{
				IL_4A:
				switch (num3)
				{
				case 0:
					goto IL_133;
				case 1:
					return text;
				case 2:
					num = (short)1280966657;
					if (num == 0)
					{
					}
					if (this.thePna == null)
					{
						num = (short)1519386625;
						num3 = (int)((IntPtr)num);
						continue;
					}
					text += "\\data_afr";
					num = (short)269418501;
					num3 = (int)((IntPtr)num);
					continue;
				case 3:
					if (this.IsRunningOnPLTS)
					{
						num = (short)1443495940;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)830013440;
					num = (short)1962475522;
					num3 = (int)((IntPtr)num);
					continue;
				case 4:
					return text;
				case 5:
					if (!Directory.Exists(text))
					{
						num = (short)1774977024;
						num3 = (int)((IntPtr)num);
						continue;
					}
					return text;
				case 6:
					return text;
				}
				break;
			}
			goto IL_117;
			IL_133:
			Directory.CreateDirectory(text);
			goto IL_13A;
			IL_117:
			text = AutoFixtureRemoval.LocalAppDataFolder;
			num = (short)124518403;
			num3 = (int)((IntPtr)num);
			goto IL_4A;
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0004468C File Offset: 0x0004288C
		// (set) Token: 0x06000379 RID: 889 RVA: 0x000446FC File Offset: 0x000428FC
		public string FixtureFileFolder
		{
			[DebuggerStepThrough]
			get
			{
				short num = (short)1608030622;
				short num2 = num;
				num = (short)1153341854;
				switch (num2 == num)
				{
				default:
					num = (short)328859649;
					if (num == 0)
					{
					}
					num = (short)190316544;
					if (num == 0)
					{
					}
					num = (short)639893504;
					return this.string_7;
				}
			}
			set
			{
				short num = (short)5932591;
				short num2 = num;
				num = (short)271156783;
				switch (num2 == num)
				{
				default:
					num = (short)470548480;
					if (num == 0)
					{
					}
					num = (short)1770913793;
					if (num == 0)
					{
					}
					num = (short)1538523136;
					this.string_7 = value;
					this.NotifyPropertyChanged("FixtureFileFolder");
					return;
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00044778 File Offset: 0x00042978
		// (set) Token: 0x0600037B RID: 891 RVA: 0x000447E8 File Offset: 0x000429E8
		public string FixtureFileBaseName
		{
			[DebuggerStepThrough]
			get
			{
				short num = (short)1375929719;
				short num2 = num;
				num = (short)1187644791;
				switch (num2 == num)
				{
				default:
					num = (short)849674241;
					if (num == 0)
					{
					}
					num = (short)281870336;
					if (num == 0)
					{
					}
					num = (short)1558052864;
					return this.string_8;
				}
			}
			set
			{
				short num = (short)1405842778;
				short num2 = num;
				num = (short)9205082;
				switch (num2 == num)
				{
				default:
					num = (short)184156160;
					if (num == 0)
					{
					}
					num = (short)1410924545;
					if (num == 0)
					{
					}
					num = (short)1242497024;
					this.string_8 = value;
					this.NotifyPropertyChanged("FixtureFileBaseName");
					return;
				}
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00044864 File Offset: 0x00042A64
		// (set) Token: 0x0600037D RID: 893 RVA: 0x000448D4 File Offset: 0x00042AD4
		public FDYDataFormats FixtureFileDataFmt
		{
			[DebuggerStepThrough]
			get
			{
				short num = (short)1152946711;
				short num2 = num;
				num = (short)856396311;
				switch (num2 == num)
				{
				default:
					num = (short)1563492353;
					if (num == 0)
					{
					}
					num = (short)998309888;
					if (num == 0)
					{
					}
					num = (short)81854464;
					return this.fdydataFormats_0;
				}
			}
			set
			{
				short num;
				for (;;)
				{
					IL_00:
					num = (short)873070593;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_B9;
						case 2:
						{
							this.fdydataFormats_0 = value;
							num = (short)1051060406;
							short num3 = num;
							num = (short)988932278;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)386990080;
								if (num == 0)
								{
								}
								num = (short)1015414784;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							goto IL_C2;
						}
						if (value <= FDYDataFormats.RI)
						{
							num = (short)1995374594;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							this.fdydataFormats_0 = FDYDataFormats.RI;
							num = (short)880410627;
							num2 = (int)((IntPtr)num);
						}
					}
				}
				IL_B9:
				num = (short)1814167552;
				IL_C2:
				num = (short)1821704193;
				if (num == 0)
				{
				}
				this.NotifyPropertyChanged("FixtureFileDataFmt");
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x000449C0 File Offset: 0x00042BC0
		public bool FixtureFilesExist()
		{
			short num = (short)691077120;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					return false;
				case 2:
					goto IL_229;
				case 3:
					if (this.Worker == null)
					{
						num = (short)287768581;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)2037579784;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					num = (short)456851466;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					return false;
				case 6:
				{
					if (string.IsNullOrWhiteSpace(this.FixtureFileBaseName))
					{
						num = (short)679870465;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1426453208;
					short num3 = num;
					num = (short)1020785368;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return false;
					default:
						num = (short)1979711488;
						if (num == 0)
						{
						}
						num = (short)926220291;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 7:
					return false;
				case 8:
					if (File.Exists(this.Worker.GetFixtureAFilePath(this.FixtureFileFolder, this.FixtureFileBaseName, this.FixtureFileType)))
					{
						num = (short)2118189065;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)291504141;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					return true;
				case 10:
					if (File.Exists(this.Worker.GetFixtureBFilePath(this.FixtureFileFolder, this.FixtureFileBaseName, this.FixtureFileType)))
					{
						num = (short)1609695243;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
				case 11:
					return true;
				case 12:
					if (!Directory.Exists(this.FixtureFileFolder))
					{
						num = (short)2009858055;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1023934470;
					num2 = (int)((IntPtr)num);
					continue;
				case 13:
					if (!this.IsOnlyOneFixture)
					{
						num = (short)1140654084;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return false;
				}
				if (string.IsNullOrWhiteSpace(this.FixtureFileFolder))
				{
					num = (short)1051066370;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1548091404;
					num2 = (int)((IntPtr)num);
				}
			}
			return false;
			IL_229:
			num = (short)1072431104;
			num = (short)1171980289;
			if (num == 0)
			{
			}
			return false;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00044C1C File Offset: 0x00042E1C
		public string[] SaveFixtureFiles()
		{
			short num = (short)194904065;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string[] array;
					if (array != null)
					{
						num = (short)695271438;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2C2;
				}
				case 1:
					goto IL_1CB;
				case 2:
				{
					num = (short)1284981809;
					short num3 = num;
					num = (short)496059441;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_13A;
					}
					goto Block_7;
				}
				case 3:
				{
					string[] array = (this.Worker as AFRSingleEndedWorker).SaveFixtureFiles_As4Ports(this.FixtureFileFolder, this.FixtureFileBaseName, this.FixtureFileType, this.FixtureFileDataFmt, this.FixtureFilePortOrientation);
					num = (short)80674816;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 4:
					if (this.Worker == null)
					{
						num = (short)1608056837;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				case 5:
					goto IL_28D;
				case 6:
					if (this.Worker is AFRSingleEndedWorker)
					{
						num = (short)528613379;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2C2;
				case 7:
					if (this.Make4PortFixtureFrom2PortCharacterization)
					{
						num = (short)1978925071;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2C2;
				case 8:
					if (string.IsNullOrWhiteSpace(this.FixtureFileBaseName))
					{
						num = (short)736821259;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)729153540;
					num2 = (int)((IntPtr)num);
					continue;
				case 9:
					if (!Directory.Exists(this.FixtureFileFolder))
					{
						num = (short)194904074;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)3276808;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					goto IL_298;
				case 11:
					goto IL_2B7;
				case 12:
					if (this.Worker != null)
					{
						num = (short)2012545037;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_2C2;
				case 13:
					num = (short)1405288454;
					num2 = (int)((IntPtr)num);
					continue;
				case 14:
				{
					string[] array;
					return array;
				}
				case 15:
					num = (short)269680652;
					num2 = (int)((IntPtr)num);
					continue;
				default:
					goto IL_1CB;
				}
				IL_13A:
				num = (short)2029780999;
				num2 = (int)((IntPtr)num);
				continue;
				IL_1CB:
				if (string.IsNullOrWhiteSpace(this.FixtureFileFolder))
				{
					num = (short)814481410;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1021247489;
					if (num == 0)
					{
					}
					num = (short)1835859977;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_7:
			num = (short)1530003456;
			if (num == 0)
			{
			}
			throw new Exception("Please select one folder first.");
			IL_28D:
			throw new Exception("There are no fixture files to export.");
			IL_298:
			num = (short)989003776;
			throw new Exception(string.Format("\"{0}\" does not exist, please select another folder", this.FixtureFileFolder));
			IL_2B7:
			throw new Exception("Please give a fixture file base name first.");
			IL_2C2:
			return this.Worker.SaveFixtureFiles(this.FixtureFileFolder, this.FixtureFileBaseName, this.FixtureFileType, this.FixtureFileDataFmt, this.FixtureFilePortOrientation);
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00044F18 File Offset: 0x00043118
		// (set) Token: 0x06000381 RID: 897 RVA: 0x00044F88 File Offset: 0x00043188
		public string VisaAddress
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1156810392;
				short num2 = num;
				num = (short)1327466136;
				switch (num2 == num)
				{
				default:
					num = (short)987758593;
					if (num == 0)
					{
					}
					num = (short)92143616;
					if (num == 0)
					{
					}
					num = (short)1543045120;
					return this.string_9;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)765307653;
				short num2 = num;
				num = (short)959621893;
				switch (num2 == num)
				{
				default:
					num = (short)318898177;
					if (num == 0)
					{
					}
					num = (short)1930887168;
					if (num == 0)
					{
					}
					num = (short)222363648;
					this.string_9 = value;
					return;
				}
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00044FF8 File Offset: 0x000431F8
		public void RefreshPLTSFiles()
		{
			short num = (short)1749584248;
			short num2 = num;
			num = (short)1913293176;
			switch (num2 == num)
			{
			default:
				num = (short)108593152;
				if (num == 0)
				{
				}
				num = (short)585170945;
				if (num == 0)
				{
				}
				num = (short)638779392;
				this.OpenedPltsFiles.Clear();
				this.Get_Deembed_Targets();
				return;
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00045074 File Offset: 0x00043274
		public void ReselectActivePLTSFile(int int_4)
		{
			short num = (short)1599733760;
			num = (short)748027904;
			switch (num)
			{
			}
			DeembedPltsFile deembedPltsFile;
			for (;;)
			{
				deembedPltsFile = null;
				int num2 = 0;
				IEnumerator<DeembedPltsFile> enumerator = this.OpenedPltsFiles.GetEnumerator();
				num = (short)504102916;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return;
					case 1:
						goto IL_2EC;
					case 2:
						if (deembedPltsFile.Selected)
						{
							num = (short)1863974912;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)2100559878;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
						enumerator = this.OpenedPltsFiles.GetEnumerator();
						num = (short)1685716997;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						try
						{
							num = (short)67289604;
							short num4 = num;
							num = (short)1249493508;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_1CF:
								num = (short)1569980419;
								num3 = (int)((IntPtr)num);
								break;
							default:
								num = (short)926547968;
								if (num == 0)
								{
								}
								num = (short)123273216;
								num3 = (int)((IntPtr)num);
								break;
							}
							for (;;)
							{
								switch (num3)
								{
								default:
									goto IL_1CF;
								case 1:
								{
									DeembedPltsFile deembedPltsFile2;
									deembedPltsFile = deembedPltsFile2;
									num = (short)498466825;
									num3 = (int)((IntPtr)num);
									continue;
								}
								case 2:
									goto IL_1E3;
								case 3:
								{
									if (!enumerator.MoveNext())
									{
										num = (short)123600900;
										num3 = (int)((IntPtr)num);
										continue;
									}
									DeembedPltsFile deembedPltsFile2 = enumerator.Current;
									num = (short)1711865862;
									num3 = (int)((IntPtr)num);
									continue;
								}
								case 4:
									num = (short)2055208962;
									num3 = (int)((IntPtr)num);
									continue;
								case 5:
								{
									DeembedPltsFile deembedPltsFile2;
									if (deembedPltsFile2.DocumentID == int_4)
									{
										num = (short)1266417665;
										num3 = (int)((IntPtr)num);
										continue;
									}
									goto IL_1CF;
								}
								case 6:
								{
									DeembedPltsFile deembedPltsFile2;
									if (deembedPltsFile2.Selected)
									{
										num = (short)1876295687;
										num3 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 7:
									num2++;
									num = (short)1512243208;
									num3 = (int)((IntPtr)num);
									continue;
								case 8:
									break;
								}
								num = (short)274595845;
								num3 = (int)((IntPtr)num);
							}
							IL_1E3:;
						}
						finally
						{
							num = (short)952303617;
							num3 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num3)
								{
								case 0:
									goto IL_23D;
								case 2:
									enumerator.Dispose();
									num = (short)1770782720;
									num3 = (int)((IntPtr)num);
									continue;
								}
								if (enumerator == null)
								{
									break;
								}
								num = (short)765067266;
								num3 = (int)((IntPtr)num);
							}
							IL_23D:;
						}
						num = (short)707592199;
						num3 = (int)((IntPtr)num);
						continue;
					case 5:
						goto IL_2FE;
					case 6:
						if (num2 == 1)
						{
							num = (short)572719107;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3ED;
					case 7:
						if (deembedPltsFile == null)
						{
							num = (short)587333633;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)188678146;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
			}
			return;
			IL_2EC:
			num = (short)837681153;
			if (num == 0)
			{
			}
			return;
			IL_2FE:
			try
			{
				num = (short)1359806466;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_392;
					case 1:
						num = (short)336330752;
						num3 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						IEnumerator<DeembedPltsFile> enumerator;
						if (!enumerator.MoveNext())
						{
							num = (short)2055733249;
							num3 = (int)((IntPtr)num);
							continue;
						}
						enumerator.Current.Selected = false;
						num = (short)1038286852;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)2001993731;
					num3 = (int)((IntPtr)num);
				}
				IL_392:;
			}
			finally
			{
				num = (short)1752301569;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					IEnumerator<DeembedPltsFile> enumerator;
					switch (num3)
					{
					case 0:
						goto IL_3EC;
					case 2:
						enumerator.Dispose();
						num = (short)1073479680;
						num3 = (int)((IntPtr)num);
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num = (short)1852440578;
					num3 = (int)((IntPtr)num);
				}
				IL_3EC:;
			}
			IL_3ED:
			deembedPltsFile.Selected = true;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x000454AC File Offset: 0x000436AC
		public void RemovePLTSFile(int int_4)
		{
			short num = (short)2120155136;
			int num2;
			for (;;)
			{
				num2 = this.OpenedPltsFiles.Count - 1;
				num = (short)1102512130;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (this.OpenedPltsFiles[num2].DocumentID == int_4)
						{
							num = (short)401211397;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num2--;
						num = (short)2052128772;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
					{
						num = (short)84279168;
						short num4 = num;
						num = (short)1220345728;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						goto Block_3;
					}
					case 2:
						num = (short)1029177345;
						if (num != 0)
						{
							goto IL_0E;
						}
						goto IL_0E;
					case 3:
						if (num2 < 0)
						{
							num = (short)2114060289;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1224146944;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_0E;
					case 5:
						goto IL_127;
					}
					break;
					IL_0E:
					num = (short)370278403;
					num3 = (int)((IntPtr)num);
				}
			}
			Block_3:
			num = (short)1491533824;
			if (num == 0)
			{
			}
			return;
			IL_127:
			this.OpenedPltsFiles.RemoveAt(num2);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000455EC File Offset: 0x000437EC
		// Note: this type is marked as 'beforefieldinit'.
		static AutoFixtureRemoval()
		{
			short num = (short)2099412244;
			short num2 = num;
			num = (short)1124171028;
			switch (num2 == num)
			{
			default:
				num = (short)1101922305;
				if (num == 0)
				{
				}
				num = (short)84279296;
				if (num == 0)
				{
				}
				num = (short)20054016;
				AutoFixtureRemoval._runningMode = RunningModeOption.OnPNA;
				AutoFixtureRemoval.string_6 = string.Empty;
				return;
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00045668 File Offset: 0x00043868
		[CompilerGenerated]
		private string method_20()
		{
			while (this.RunningMode != RunningModeOption.OnPNA)
			{
				short num = (short)235656447;
				short num2 = num;
				num = (short)751097087;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				num = (short)1992491008;
				if (num == 0)
				{
				}
				num = (short)1609367553;
				if (num == 0)
				{
				}
				num = (short)866189312;
				return "";
			}
			return this.theInstalledAfrOptions;
		}

		// Token: 0x04000083 RID: 131
		[CompilerGenerated]
		private PropertyChangedEventHandler propertyChangedEventHandler_0;

		// Token: 0x04000084 RID: 132
		[CompilerGenerated]
		private string string_0;

		// Token: 0x04000085 RID: 133
		[CompilerGenerated]
		private string string_1;

		// Token: 0x04000086 RID: 134
		private ScpiAfr scpiAfr_0;

		// Token: 0x04000087 RID: 135
		[CompilerGenerated]
		private WizardWindow wizardWindow_0;

		// Token: 0x04000088 RID: 136
		[CompilerGenerated]
		private long long_0;

		// Token: 0x04000089 RID: 137
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400008A RID: 138
		public static readonly RunningModeOption _runningMode;

		// Token: 0x0400008B RID: 139
		private PnaSession pnaSession_0;

		// Token: 0x0400008C RID: 140
		private string string_2;

		// Token: 0x0400008D RID: 141
		[CompilerGenerated]
		private Func<string> func_0;

		// Token: 0x0400008E RID: 142
		private const string string_3 = "AFR Config and 2X Thru for N Port";

		// Token: 0x0400008F RID: 143
		private bool bool_0;

		// Token: 0x04000090 RID: 144
		private SignalingModes signalingModes_0;

		// Token: 0x04000091 RID: 145
		private readonly int int_0 = 64;

		// Token: 0x04000092 RID: 146
		private FixturesNumberOption fixturesNumberOption_0 = FixturesNumberOption.FixtureAB;

		// Token: 0x04000093 RID: 147
		private int int_1 = 4;

		// Token: 0x04000094 RID: 148
		private ObservableCollection<int> observableCollection_0 = new ObservableCollection<int>();

		// Token: 0x04000095 RID: 149
		private int int_2 = 8;

		// Token: 0x04000096 RID: 150
		private ObservableCollection<int> observableCollection_1 = new ObservableCollection<int>();

		// Token: 0x04000097 RID: 151
		private CalibrationReferenceZ0Option calibrationReferenceZ0Option_0;

		// Token: 0x04000098 RID: 152
		private double double_0 = 50.0;

		// Token: 0x04000099 RID: 153
		private double double_1 = 50.0;

		// Token: 0x0400009A RID: 154
		private bool bool_1;

		// Token: 0x0400009B RID: 155
		private bool bool_2 = true;

		// Token: 0x0400009C RID: 156
		private bool bool_3;

		// Token: 0x0400009D RID: 157
		private bool bool_4;

		// Token: 0x0400009E RID: 158
		private bool bool_5 = true;

		// Token: 0x0400009F RID: 159
		public bool IsModeConversionV2 = true;

		// Token: 0x040000A0 RID: 160
		public bool IsCPPFineTuningImplemented = true;

		// Token: 0x040000A1 RID: 161
		private bool bool_6 = true;

		// Token: 0x040000A2 RID: 162
		private bool bool_7;

		// Token: 0x040000A3 RID: 163
		private bool bool_8;

		// Token: 0x040000A4 RID: 164
		private bool bool_9;

		// Token: 0x040000A5 RID: 165
		private bool bool_10;

		// Token: 0x040000A6 RID: 166
		private bool bool_11;

		// Token: 0x040000A7 RID: 167
		private bool bool_12;

		// Token: 0x040000A8 RID: 168
		private UseFixtureOpenShortStdCollection useFixtureOpenShortStdCollection_0;

		// Token: 0x040000A9 RID: 169
		private bool bool_13;

		// Token: 0x040000AA RID: 170
		private UseFixtureNPortsStdCollection useFixtureNPortsStdCollection_0;

		// Token: 0x040000AB RID: 171
		private bool bool_14;

		// Token: 0x040000AC RID: 172
		private ThruTypesBetweenFixtures thruTypesBetweenFixtures_0;

		// Token: 0x040000AD RID: 173
		private double double_2;

		// Token: 0x040000AE RID: 174
		private int int_3;

		// Token: 0x040000AF RID: 175
		[CompilerGenerated]
		private AFRWorker afrworker_0;

		// Token: 0x040000B0 RID: 176
		private double double_3;

		// Token: 0x040000B1 RID: 177
		private double double_4;

		// Token: 0x040000B2 RID: 178
		private string string_4 = Environment.GetFolderPath(Environment.SpecialFolder.Personal);

		// Token: 0x040000B3 RID: 179
		private string string_5 = "Measurement";

		// Token: 0x040000B4 RID: 180
		private readonly CalculatedFixtureCharacteristicsCollection calculatedFixtureCharacteristicsCollection_0;

		// Token: 0x040000B5 RID: 181
		private bool bool_15 = true;

		// Token: 0x040000B6 RID: 182
		private bool bool_16 = true;

		// Token: 0x040000B7 RID: 183
		[CompilerGenerated]
		private DeembedPorts[] deembedPorts_0;

		// Token: 0x040000B8 RID: 184
		private DeembedFromWhereOption deembedFromWhereOption_0 = DeembedFromWhereOption.Channels;

		// Token: 0x040000B9 RID: 185
		private ObservableCollection<DeembedChannel> observableCollection_2 = new ObservableCollection<DeembedChannel>();

		// Token: 0x040000BA RID: 186
		private ObservableCollection<DeembedCalSetItem> observableCollection_3 = new ObservableCollection<DeembedCalSetItem>();

		// Token: 0x040000BB RID: 187
		[CompilerGenerated]
		private Action<GetOpenedPltsFilesEventArgs> action_1;

		// Token: 0x040000BC RID: 188
		private ObservableCollection<DeembedPltsFile> observableCollection_4 = new ObservableCollection<DeembedPltsFile>();

		// Token: 0x040000BD RID: 189
		[CompilerGenerated]
		private Action<string> action_2;

		// Token: 0x040000BE RID: 190
		[CompilerGenerated]
		private Action<GetPltsFileScpiEventArgs> action_3;

		// Token: 0x040000BF RID: 191
		private DeembedPltsFile deembedPltsFile_0;

		// Token: 0x040000C0 RID: 192
		private bool bool_17;

		// Token: 0x040000C1 RID: 193
		private bool bool_18;

		// Token: 0x040000C2 RID: 194
		private bool bool_19;

		// Token: 0x040000C3 RID: 195
		private bool bool_20;

		// Token: 0x040000C4 RID: 196
		[CompilerGenerated]
		private DeembedCalSetItem[] deembedCalSetItem_0;

		// Token: 0x040000C5 RID: 197
		private bool bool_21;

		// Token: 0x040000C6 RID: 198
		[CompilerGenerated]
		private Action<DeembedPltsFileScpiEventArgs> action_4;

		// Token: 0x040000C7 RID: 199
		[CompilerGenerated]
		private Action<DeembedPltsFilesEventArgs> action_5;

		// Token: 0x040000C8 RID: 200
		[CompilerGenerated]
		private Action<DeembedPltsFileScpiEventArgs> action_6;

		// Token: 0x040000C9 RID: 201
		[CompilerGenerated]
		private Action<DeembedPltsFilesEventArgs> action_7;

		// Token: 0x040000CA RID: 202
		[CompilerGenerated]
		private Action<SetPltsSystemZ0ScpiEventArgs> action_8;

		// Token: 0x040000CB RID: 203
		[CompilerGenerated]
		private Action<SetPltsSystemZ0EventArgs> action_9;

		// Token: 0x040000CC RID: 204
		private DataFileTypes dataFileTypes_0 = DataFileTypes.TouchStone;

		// Token: 0x040000CD RID: 205
		private bool bool_22;

		// Token: 0x040000CE RID: 206
		private FixtureFilePortOrientationOption fixtureFilePortOrientationOption_0 = FixtureFilePortOrientationOption.PNA;

		// Token: 0x040000CF RID: 207
		private static string string_6;

		// Token: 0x040000D0 RID: 208
		private string string_7 = Environment.GetFolderPath(Environment.SpecialFolder.Personal);

		// Token: 0x040000D1 RID: 209
		private string string_8 = "Fixture";

		// Token: 0x040000D2 RID: 210
		private FDYDataFormats fdydataFormats_0 = FDYDataFormats.RI;

		// Token: 0x040000D3 RID: 211
		[CompilerGenerated]
		private string string_9;

		// Token: 0x02000020 RID: 32
		public class GatingOnDutMeasSuppressor
		{
			// Token: 0x06000387 RID: 903 RVA: 0x000022F9 File Offset: 0x000004F9
			public GatingOnDutMeasSuppressor(AutoFixtureRemoval autoFixtureRemoval_1)
			{
				this.autoFixtureRemoval_0 = autoFixtureRemoval_1;
				this.bool_0 = this.autoFixtureRemoval_0.GatingOnDutMeasurement;
			}

			// Token: 0x06000388 RID: 904 RVA: 0x000456EC File Offset: 0x000438EC
			public void Suppress()
			{
				short num = (short)1726256972;
				short num2 = num;
				num = (short)1385928524;
				switch (num2 == num)
				{
				default:
					num = (short)1635909633;
					if (num == 0)
					{
					}
					num = (short)755957760;
					if (num == 0)
					{
					}
					num = (short)625672192;
					this.autoFixtureRemoval_0.bool_5 = false;
					return;
				}
			}

			// Token: 0x06000389 RID: 905 RVA: 0x00045764 File Offset: 0x00043964
			public void Resume()
			{
				short num = (short)724584475;
				short num2 = num;
				num = (short)207112219;
				switch (num2 == num)
				{
				default:
					num = (short)510525440;
					break;
				case true:
					break;
				}
				num = (short)845021184;
				if (num == 0)
				{
				}
				num = (short)1845559297;
				if (num == 0)
				{
				}
				this.autoFixtureRemoval_0.bool_5 = this.bool_0;
			}

			// Token: 0x040000D4 RID: 212
			private AutoFixtureRemoval autoFixtureRemoval_0;

			// Token: 0x040000D5 RID: 213
			private bool bool_0;
		}
	}
}
