using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Threading;

namespace AFR.UI
{
	// Token: 0x020000F7 RID: 247
	[ComVisible(false)]
	public partial class WndBatchedAFR : Window
	{
		// Token: 0x060010CB RID: 4299 RVA: 0x0011D404 File Offset: 0x0011B604
		public WndBatchedAFR()
		{
			this.InitializeComponent();
			base.DataContext = this.theBatchedAFR;
			this.theBatchedAFR.Load_BatchedFiles();
			this.listboxOutput.ItemsSource = this.OutputMessages;
		}

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x060010CC RID: 4300 RVA: 0x0011D49C File Offset: 0x0011B69C
		// (remove) Token: 0x060010CD RID: 4301 RVA: 0x0011D580 File Offset: 0x0011B780
		public event Func<string> CallbackPLTSOPT
		{
			[CompilerGenerated]
			add
			{
				short num = (short)49115808;
				short num2 = num;
				num = (short)1886614176;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_C2:
					num = (short)93716482;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1320157185;
					if (num == 0)
					{
					}
					num = (short)1043333120;
					if (num != 0)
					{
						goto IL_A8;
					}
					goto IL_A8;
				}
				Func<string> func;
				for (;;)
				{
					IL_55:
					Func<string> func2;
					switch (num3)
					{
					case 0:
						num = (short)991100928;
						if (func == func2)
						{
							goto Block_3;
						}
						goto IL_69;
					case 1:
						goto IL_69;
					case 2:
						return;
					}
					break;
					IL_69:
					func2 = func;
					Func<string> value2 = (Func<string>)Delegate.Combine(func2, value);
					func = Interlocked.CompareExchange<Func<string>>(ref this.CallbackPLTSOPT, value2, func2);
					num = (short)550305792;
					num3 = (int)((IntPtr)num);
				}
				goto IL_A8;
				Block_3:
				goto IL_C2;
				IL_A8:
				func = this.CallbackPLTSOPT;
				num = (short)254541825;
				num3 = (int)((IntPtr)num);
				goto IL_55;
			}
			[CompilerGenerated]
			remove
			{
				short num = (short)1970292249;
				short num2 = num;
				num = (short)1657226777;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_B9:
					num = (short)495910912;
					num = (short)1591345153;
					if (num != 0)
					{
					}
					num = (short)1109262338;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)833290240;
					if (num != 0)
					{
						goto IL_9F;
					}
					goto IL_9F;
				}
				Func<string> func;
				for (;;)
				{
					IL_55:
					Func<string> func2;
					switch (num3)
					{
					case 0:
						if (func == func2)
						{
							goto Block_3;
						}
						goto IL_69;
					case 1:
						goto IL_69;
					case 2:
						return;
					}
					break;
					IL_69:
					func2 = func;
					Func<string> value2 = (Func<string>)Delegate.Remove(func2, value);
					func = Interlocked.CompareExchange<Func<string>>(ref this.CallbackPLTSOPT, value2, func2);
					num = (short)868024320;
					num3 = (int)((IntPtr)num);
				}
				goto IL_9F;
				Block_3:
				goto IL_B9;
				IL_9F:
				func = this.CallbackPLTSOPT;
				num = (short)532414465;
				num3 = (int)((IntPtr)num);
				goto IL_55;
			}
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0011D668 File Offset: 0x0011B868
		private void CheckOption()
		{
			for (;;)
			{
				IL_00:
				short num = (short)19988481;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.CallbackPLTSOPT() == "5AC7A044-42BF-4BFA-9988-4B35A30D58EF")
						{
							num = (short)1358823427;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E0;
					case 1:
						num = (short)6488064;
						break;
					case 2:
					{
						num = (short)2071744640;
						short num3 = num;
						num = (short)1152209024;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1843068928;
							if (num == 0)
							{
							}
							num = (short)1126301697;
							if (num == 0)
							{
							}
							num = (short)963444736;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						return;
					}
					if (this.CallbackPLTSOPT == null)
					{
						goto IL_E0;
					}
					num = (short)940507138;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_E0:
			throw new Exception("Cannot find AFR license!");
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x0011D760 File Offset: 0x0011B960
		public void SetOwnerWindow(long hwnd)
		{
			short num;
			for (;;)
			{
				IL_00:
				num = (short)988217344;
				num = (short)416940033;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)1693347248;
						short num3 = num;
						num = (short)425029040;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1280901120;
							if (num == 0)
							{
							}
							new WindowInteropHelper(this).Owner = new IntPtr(hwnd);
							num = (short)718340098;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						goto IL_BC;
					}
					if (hwnd <= 0L)
					{
						return;
					}
					num = (short)1506476032;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_BC:
			num = (short)975896577;
			if (num == 0)
			{
			}
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x0011D83C File Offset: 0x0011BA3C
		private void Window_Closing(object sender, CancelEventArgs e)
		{
			for (;;)
			{
				IL_00:
				short num = (short)217972736;
				num = (short)1337655297;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)850251606;
						short num3 = num;
						num = (short)293457750;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1989607424;
							if (num == 0)
							{
							}
							num = (short)747241473;
							if (num == 0)
							{
							}
							this.OutputMessages.Insert(0, " ");
							this.OutputMessages.Insert(0, "Batched AFR is running, please abort it or wait it finishes.");
							e.Cancel = true;
							num = (short)366084098;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						return;
					}
					if (!this.RunningMission)
					{
						return;
					}
					num = (short)1680474112;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x0011D930 File Offset: 0x0011BB30
		private void Button_Cfg_Click(object sender, RoutedEventArgs e)
		{
			short num;
			for (;;)
			{
				num = (short)1708392448;
				num = (short)1350434817;
				if (num == 0)
				{
				}
				if (!this.RunningMission)
				{
					goto IL_87;
				}
				num = (short)531485004;
				short num2 = num;
				num = (short)1671418188;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_53;
				}
			}
			IL_53:
			num = (short)900071424;
			if (num == 0)
			{
			}
			this.OutputMessages.Insert(0, " ");
			this.OutputMessages.Insert(0, "Batched AFR is running, to change configure, please click Abort button first.");
			return;
			IL_87:
			this.groupboxCfgFiles.Visibility = Visibility.Visible;
			this.groupboxRun.Visibility = Visibility.Hidden;
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x0011D9DC File Offset: 0x0011BBDC
		private void UpdateGUI_CfgFiles()
		{
			short num;
			for (;;)
			{
				num = (short)166264832;
				if (base.IsInitialized)
				{
					goto IL_65;
				}
				num = (short)1648684367;
				short num2 = num;
				num = (short)1717103951;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_42;
				}
			}
			IL_42:
			num = (short)1544028161;
			if (num == 0)
			{
			}
			num = (short)1014956032;
			if (num == 0)
			{
			}
			return;
			IL_65:
			this.textbox2xThruFilePath.Text = this._filepath2xthru;
			this.textboxFixturedDutFilePath.Text = this._filepathfixturedut;
			this.textboxAFRedDutFilePath.Text = this._filepathafredut;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x0011DA84 File Offset: 0x0011BC84
		private void Browse_2XThru_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					string initialDir = "";
					num = (short)1441797;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						string text;
						switch (num2)
						{
						case 0:
							goto IL_3F;
						case 1:
							goto IL_CA;
						case 2:
							initialDir = Path.GetDirectoryName(this._filepath2xthru);
							num = (short)2056585216;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_142;
						case 4:
						{
							if (string.IsNullOrWhiteSpace(text))
							{
								goto IL_06;
							}
							num = (short)1662536720;
							short num3 = num;
							num = (short)554257424;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_CA;
							default:
								num = (short)1714356224;
								if (num == 0)
								{
								}
								num = (short)947650561;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 5:
							if (!string.IsNullOrWhiteSpace(this._filepath2xthru))
							{
								num = (short)650051586;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_3F;
						case 6:
							goto IL_06;
						}
						break;
						IL_06:
						num = (short)385548291;
						num2 = (int)((IntPtr)num);
						continue;
						IL_3F:
						text = this.OpenFile("Select 2X Thru", "*.s4p", this._fileFilter, initialDir);
						num = (short)1859125252;
						num2 = (int)((IntPtr)num);
						continue;
						IL_CA:
						this._filepath2xthru = text;
						this.UpdateGUI_CfgFiles();
						num = (short)1300037638;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_142:;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show(ex.Message);
			}
			num = (short)2002911233;
			if (num == 0)
			{
			}
			num = (short)1534197760;
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0011DC18 File Offset: 0x0011BE18
		private void Textbox_Thru_Drop(object sender, System.Windows.DragEventArgs e)
		{
			for (;;)
			{
				short num = (short)1082951885;
				short num2 = num;
				num = (short)78153933;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_4D;
				default:
					num = (short)1394868224;
					goto IL_4D;
				}
				int num3;
				string[] array;
				for (;;)
				{
					IL_39:
					switch (num3)
					{
					case 0:
						this._filepath2xthru = array[0];
						num = (short)243335169;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_D7;
					case 2:
						if (array != null)
						{
							num = (short)1591476224;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D7;
					}
					break;
				}
				continue;
				IL_4D:
				num = (short)209453056;
				if (num == 0)
				{
				}
				num = (short)352321537;
				if (num == 0)
				{
				}
				array = (e.Data.GetData(System.Windows.DataFormats.FileDrop, true) as string[]);
				num = (short)1271726082;
				num3 = (int)((IntPtr)num);
				goto IL_39;
			}
			IL_D7:
			this.UpdateGUI_CfgFiles();
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x0011DD04 File Offset: 0x0011BF04
		private void Textbox_Thru_LostFocus(object sender, RoutedEventArgs e)
		{
			short num = (short)1301151747;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)1896153089;
					if (num == 0)
					{
					}
					if (this._filepath2xthru != this.textbox2xThruFilePath.Text)
					{
						goto IL_92;
					}
					return;
				case 1:
					return;
				case 2:
					this._filepath2xthru = this.textbox2xThruFilePath.Text;
					this.UpdateGUI_CfgFiles();
					num = (short)1645871105;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return;
				}
				num = (short)902935979;
				short num3 = num;
				num = (short)1876276651;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_92:
					num = (short)2120548354;
					num2 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1045561344;
					if (num == 0)
					{
					}
					if (!base.IsInitialized)
					{
						num = (short)715522052;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)170721280;
						num = (short)1977221120;
						num2 = (int)((IntPtr)num);
					}
					break;
				}
			}
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0011DE2C File Offset: 0x0011C02C
		private void Browse_FixturedDut_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					string initialDir = "";
					num = (short)586481669;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						string text;
						switch (num2)
						{
						case 0:
							goto IL_3F;
						case 1:
							goto IL_DB;
						case 2:
							initialDir = Path.GetDirectoryName(this._filepathfixturedut);
							num = (short)653656064;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_153;
						case 4:
						{
							if (string.IsNullOrWhiteSpace(text))
							{
								goto IL_06;
							}
							num = (short)1552482305;
							if (num == 0)
							{
							}
							num = (short)382185134;
							short num3 = num;
							num = (short)557166254;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_DB;
							default:
								num = (short)1684733952;
								if (num == 0)
								{
								}
								num = (short)2057240577;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 5:
							if (!string.IsNullOrWhiteSpace(this._filepathfixturedut))
							{
								num = (short)1443299330;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_3F;
						case 6:
							goto IL_06;
						}
						break;
						IL_06:
						num = (short)790102019;
						num2 = (int)((IntPtr)num);
						continue;
						IL_3F:
						text = this.OpenFile("Select Fixtured DUT", "*.s4p", this._fileFilter, initialDir);
						num = (short)1333329924;
						num2 = (int)((IntPtr)num);
						continue;
						IL_DB:
						this._filepathfixturedut = text;
						this.UpdateGUI_CfgFiles();
						num = (short)1346961414;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_153:;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show(ex.Message);
			}
			num = (short)173277184;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0011DFC0 File Offset: 0x0011C1C0
		private void Textbox_Dut_Drop(object sender, System.Windows.DragEventArgs e)
		{
			for (;;)
			{
				short num = (short)981767846;
				short num2 = num;
				num = (short)1480234662;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_5E;
				default:
					num = (short)835911680;
					goto IL_5E;
				}
				int num3;
				string[] array;
				for (;;)
				{
					IL_4A:
					switch (num3)
					{
					case 0:
						this._filepathfixturedut = array[0];
						num = (short)2118451201;
						if (num == 0)
						{
						}
						num = (short)1700265985;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_D7;
					case 2:
						if (array != null)
						{
							num = (short)693239808;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D7;
					}
					break;
				}
				continue;
				IL_5E:
				num = (short)1764425728;
				if (num == 0)
				{
				}
				array = (e.Data.GetData(System.Windows.DataFormats.FileDrop, true) as string[]);
				num = (short)1876754434;
				num3 = (int)((IntPtr)num);
				goto IL_4A;
			}
			IL_D7:
			this.UpdateGUI_CfgFiles();
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0011E0AC File Offset: 0x0011C2AC
		private void Textbox_Dut_LostFocus(object sender, RoutedEventArgs e)
		{
			short num = (short)1931935747;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this._filepathfixturedut != this.textboxFixturedDutFilePath.Text)
					{
						goto IL_97;
					}
					return;
				case 1:
					goto IL_10D;
				case 2:
					this._filepathfixturedut = this.textboxFixturedDutFilePath.Text;
					this.UpdateGUI_CfgFiles();
					num = (short)1836384257;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return;
				}
				num = (short)1346412666;
				short num3 = num;
				num = (short)1650630778;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_97:
					num = (short)709885954;
					num2 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1646264320;
					if (num == 0)
					{
					}
					num = (short)1557266433;
					if (num == 0)
					{
					}
					if (!base.IsInitialized)
					{
						num = (short)1442709508;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1991507968;
						num2 = (int)((IntPtr)num);
					}
					break;
				}
			}
			IL_10D:
			num = (short)1736900608;
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0011E1D0 File Offset: 0x0011C3D0
		private void Browse_AFRedDut_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)1907818496;
				switch (num)
				{
				}
				for (;;)
				{
					string defaultName = "DUT_AFRed";
					string text = "*.s4p";
					string filter = "AFRed DUT (*.s4p)|*.s4p";
					num = (short)2095906824;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						string initialDir;
						string text2;
						switch (num2)
						{
						case 0:
							defaultName = Path.GetFileNameWithoutExtension(this._filepathfixturedut) + "_AFRed";
							text = "*" + Path.GetExtension(this._filepathfixturedut);
							filter = string.Format("AFRed DUT ({0})|{0}", text);
							num = (short)1402208263;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							initialDir = Path.GetDirectoryName(this._filepathafredut);
							num = (short)415039494;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							if (!string.IsNullOrWhiteSpace(this._filepathafredut))
							{
								goto IL_C9;
							}
							goto IL_E0;
						case 3:
							if (!string.IsNullOrWhiteSpace(text2))
							{
								num = (short)370999305;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_108;
						case 4:
							goto IL_108;
						case 5:
							goto IL_20D;
						case 6:
							goto IL_E0;
						case 7:
							goto IL_6A;
						case 8:
							if (!string.IsNullOrWhiteSpace(this._filepathfixturedut))
							{
								num = (short)484442112;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_6A;
						case 9:
							this._filepathafredut = text2;
							this.UpdateGUI_CfgFiles();
							num = (short)267255812;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_6A:
						initialDir = "";
						num = (short)674278928;
						short num3 = num;
						num = (short)1202630160;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_C9:
							num = (short)248774657;
							num2 = (int)((IntPtr)num);
							continue;
						default:
							num = (short)359399424;
							if (num == 0)
							{
							}
							num = (short)874905602;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IL_E0:
						text2 = this.SaveFile("Save Interpolated Data to a File", defaultName, text, filter, initialDir);
						num = (short)840040451;
						num2 = (int)((IntPtr)num);
						continue;
						IL_108:
						num = (short)872415237;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_20D:;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show(ex.Message);
			}
			num = (short)270073857;
			if (num == 0)
			{
			}
			num = (short)1255800832;
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0011E430 File Offset: 0x0011C630
		private void Textbox_Afredut_Drop(object sender, System.Windows.DragEventArgs e)
		{
			for (;;)
			{
				short num = (short)1990631814;
				short num2 = num;
				num = (short)361472390;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_4D;
				default:
					num = (short)1712062464;
					goto IL_4D;
				}
				int num3;
				string[] array;
				for (;;)
				{
					IL_39:
					switch (num3)
					{
					case 0:
						this._filepathafredut = array[0];
						num = (short)172425217;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_D7;
					case 2:
						if (array != null)
						{
							num = (short)791478272;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_D7;
					}
					break;
				}
				continue;
				IL_4D:
				num = (short)299696128;
				if (num == 0)
				{
				}
				num = (short)2019164161;
				if (num == 0)
				{
				}
				array = (e.Data.GetData(System.Windows.DataFormats.FileDrop, true) as string[]);
				num = (short)541851650;
				num3 = (int)((IntPtr)num);
				goto IL_39;
			}
			IL_D7:
			this.UpdateGUI_CfgFiles();
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0011E51C File Offset: 0x0011C71C
		private void Textbox_Afredut_LostFocus(object sender, RoutedEventArgs e)
		{
			short num = (short)1516830723;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this._filepathafredut != this.textboxAFRedDutFilePath.Text)
					{
						goto IL_97;
					}
					return;
				case 1:
					goto IL_10D;
				case 2:
					this._filepathafredut = this.textboxAFRedDutFilePath.Text;
					this.UpdateGUI_CfgFiles();
					num = (short)1291649025;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					return;
				}
				num = (short)1985347585;
				if (num == 0)
				{
				}
				num = (short)721347597;
				short num3 = num;
				num = (short)2121655309;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_97:
					num = (short)554106882;
					num2 = (int)((IntPtr)num);
					break;
				default:
					num = (short)918749184;
					if (num == 0)
					{
					}
					if (!base.IsInitialized)
					{
						num = (short)2110783492;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1168310272;
						num2 = (int)((IntPtr)num);
					}
					break;
				}
			}
			IL_10D:
			num = (short)1456799744;
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0011E640 File Offset: 0x0011C840
		public string OpenFile(string title, string defaultExt, string filter, string initialDir = "")
		{
			short num = (short)1482620928;
			switch (num)
			{
			default:
			{
				num = (short)1748107273;
				int num2 = (int)((IntPtr)num);
				OpenFileDialog openFileDialog;
				for (;;)
				{
					int num4;
					int filterIndex;
					string[] array;
					switch (num2)
					{
					case 0:
					{
						num = (short)1071470785;
						short num3 = num;
						num = (short)740579521;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_208;
						default:
							num = (short)982188032;
							if (num == 0)
							{
							}
							filter = "All Files (*.*)|*.*";
							num = (short)1557397518;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						filterIndex = num4 / 2 + 1;
						num = (short)1349189642;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						if (num4 >= array.Length)
						{
							num = (short)1056768020;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1229586436;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (string.IsNullOrWhiteSpace(initialDir))
						{
							num = (short)283901959;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_16C;
					case 4:
						if (array[num4].Contains(defaultExt))
						{
							goto IL_208;
						}
						num4++;
						num = (short)111149067;
						num2 = (int)((IntPtr)num);
						continue;
					case 5:
					case 11:
						num = (short)1107558402;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						if (string.IsNullOrWhiteSpace(filter))
						{
							num = (short)431423488;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_115;
					case 7:
						initialDir = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
						num = (short)1178402828;
						num2 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_FE;
					case 9:
						goto IL_19A;
					case 10:
					case 20:
						openFileDialog = new OpenFileDialog();
						openFileDialog.CheckFileExists = true;
						openFileDialog.CheckPathExists = true;
						openFileDialog.Title = title;
						openFileDialog.InitialDirectory = initialDir;
						openFileDialog.Filter = filter;
						openFileDialog.FilterIndex = filterIndex;
						num = (short)749142029;
						num2 = (int)((IntPtr)num);
						continue;
					case 12:
						goto IL_16C;
					case 13:
						if (openFileDialog.ShowDialog(this.GetWin32Window()) == System.Windows.Forms.DialogResult.OK)
						{
							num = (short)971833359;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_363;
					case 14:
						goto IL_115;
					case 15:
						goto IL_372;
					case 16:
						if (string.IsNullOrWhiteSpace(defaultExt))
						{
							num = (short)449904658;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_FE;
					case 17:
						break;
					case 18:
						defaultExt = "*.*";
						num = (short)1024065544;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						num = (short)268828673;
						if (num == 0)
						{
						}
						title = "Open File";
						num = (short)182190097;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_19A;
					}
					IL_C8:
					num = (short)1856045059;
					num2 = (int)((IntPtr)num);
					continue;
					IL_19A:
					if (string.IsNullOrWhiteSpace(title))
					{
						num = (short)1002307603;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_C8;
					IL_FE:
					num = (short)1472004102;
					num2 = (int)((IntPtr)num);
					continue;
					IL_115:
					filterIndex = 0;
					array = filter.Split(new char[]
					{
						'|'
					}, StringSplitOptions.RemoveEmptyEntries);
					num4 = 0;
					num = (short)483131397;
					num2 = (int)((IntPtr)num);
					continue;
					IL_16C:
					num = (short)150798352;
					num2 = (int)((IntPtr)num);
					continue;
					IL_208:
					num = (short)1301020673;
					num2 = (int)((IntPtr)num);
				}
				IL_363:
				num = (short)1677983744;
				return string.Empty;
				IL_372:
				return openFileDialog.FileName;
			}
			}
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x0011E9C8 File Offset: 0x0011CBC8
		public string SaveFile(string title, string defaultName, string defaultExt, string filter, string initialDir = "")
		{
			SaveFileDialog saveFileDialog;
			for (;;)
			{
				IL_00:
				short num = (short)424280069;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						filter = "All Files (*.*)|*.*";
						num = (short)1538457611;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						initialDir = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
						num = (short)15532041;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						defaultName = "fixturedut";
						num = (short)1541210122;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						if (string.IsNullOrWhiteSpace(defaultExt))
						{
							num = (short)122814480;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 4:
						goto IL_1E2;
					case 5:
						goto IL_1C7;
					case 6:
						if (string.IsNullOrWhiteSpace(defaultName))
						{
							num = (short)1860435970;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DD;
					case 7:
						if (string.IsNullOrWhiteSpace(initialDir))
						{
							num = (short)435093505;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_14F;
					case 8:
						if (string.IsNullOrWhiteSpace(filter))
						{
							num = (short)146145280;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8E;
					case 9:
						num = (short)208732161;
						if (num == 0)
						{
							goto IL_14F;
						}
						goto IL_14F;
					case 10:
						goto IL_DD;
					case 11:
						goto IL_8E;
					case 12:
						if (saveFileDialog.ShowDialog(this.GetWin32Window()) == System.Windows.Forms.DialogResult.OK)
						{
							num = (short)58261518;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2AF;
					case 13:
						break;
					case 14:
						goto IL_2B5;
					case 15:
						title = "Save File";
						num = (short)1165426692;
						num2 = (int)((IntPtr)num);
						continue;
					case 16:
						defaultExt = "*.*";
						num = (short)895221773;
						num2 = (int)((IntPtr)num);
						continue;
					default:
						goto IL_1C7;
					}
					num = (short)255328264;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8E:
					saveFileDialog = new SaveFileDialog();
					saveFileDialog.CheckPathExists = true;
					saveFileDialog.Title = title;
					saveFileDialog.InitialDirectory = initialDir;
					saveFileDialog.DefaultExt = defaultExt;
					saveFileDialog.Filter = filter;
					saveFileDialog.FileName = defaultName;
					saveFileDialog.OverwritePrompt = false;
					num = (short)158203916;
					num2 = (int)((IntPtr)num);
					continue;
					IL_DD:
					num = (short)1973741422;
					short num3 = num;
					num = (short)1332537198;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00;
					default:
						num = (short)417660928;
						if (num == 0)
						{
						}
						num = (short)1772814336;
						num = (short)1114112003;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_14F:
					num = (short)1888092166;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1C7:
					if (string.IsNullOrWhiteSpace(title))
					{
						num = (short)1830354959;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_1E2:
					num = (short)2029518855;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_2AF:
			return string.Empty;
			IL_2B5:
			return saveFileDialog.FileName;
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0011EC90 File Offset: 0x0011CE90
		private void Button_Cfg_Add_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)2060845065;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (!File.Exists(this._filepathfixturedut))
						{
							num = (short)1652293642;
							num2 = (int)((IntPtr)num);
							continue;
						}
						BatchedAFRCfg batchedAFRCfg = new BatchedAFRCfg();
						batchedAFRCfg.FilepathThru = this._filepath2xthru;
						batchedAFRCfg.FilepathDut = this._filepathfixturedut;
						batchedAFRCfg.FilepathAfredut = this._filepathafredut;
						this.theBatchedAFR.Add_BatchedFiles(batchedAFRCfg);
						num = (short)1273102340;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
					{
						num = (short)751188955;
						short num3 = num;
						num = (short)1921399771;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_5A;
						default:
							num = (short)1576730624;
							if (num == 0)
							{
							}
							num = (short)131989507;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						goto IL_1E3;
					case 3:
						if (!File.Exists(this._filepath2xthru))
						{
							num = (short)1962082309;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1074987014;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_1E5;
					case 5:
						goto IL_5A;
					case 6:
						if (!string.IsNullOrWhiteSpace(this._filepathfixturedut))
						{
							num = (short)404357128;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 7:
						goto IL_1E7;
					case 8:
						num = (short)1281097728;
						num2 = (int)((IntPtr)num);
						continue;
					case 9:
						goto IL_37;
					case 10:
						break;
					default:
						goto IL_37;
					}
					System.Windows.MessageBox.Show("Fixtured DUT File does not exit.");
					num = (short)443351047;
					num2 = (int)((IntPtr)num);
					continue;
					IL_37:
					if (!string.IsNullOrWhiteSpace(this._filepath2xthru))
					{
						num = (short)812908545;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_5A:
					System.Windows.MessageBox.Show("2X Thru File does not exit.");
					num = (short)1288437762;
					num2 = (int)((IntPtr)num);
				}
				IL_1E3:
				IL_1E5:
				IL_1E7:;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show(ex.Message);
			}
			num = (short)243138561;
			if (num == 0)
			{
			}
			num = (short)88801280;
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0011EECC File Offset: 0x0011D0CC
		private void Button_Cfg_Remove_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				for (;;)
				{
					BatchedAFRCfg batchedAFRCfg = this.listboxExistingCfgs.SelectedItem as BatchedAFRCfg;
					num = (short)1605238786;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_3B;
						case 1:
						{
							num = (short)1375035601;
							short num3 = num;
							num = (short)1785422033;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_3B;
							}
							goto Block_3;
						}
						case 2:
							if (batchedAFRCfg != null)
							{
								num = (short)1398996995;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_3B;
						case 3:
							this.theBatchedAFR.Remove_BatchedFiles(batchedAFRCfg);
							num = (short)1184432128;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_3B:
						num = (short)1282211841;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_3:
				num = (short)2110652416;
				if (num == 0)
				{
				}
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show(ex.Message);
			}
			num = (short)1147273217;
			if (num == 0)
			{
			}
			num = (short)223608832;
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0011EFE0 File Offset: 0x0011D1E0
		private void Button_Cfg_Clear_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)1832517637;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_135;
					case 1:
						num = (short)727121926;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						num = (short)881590272;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_137;
					case 4:
						if (System.Windows.MessageBox.Show("Are you sure you want to delete all configurations?", "Delete All Configurations", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
						{
							num = (short)1499922433;
							if (num == 0)
							{
							}
							num = (short)1865875457;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.theBatchedAFR.Clear_BatchedFiles();
						num = (short)1991901187;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						goto IL_139;
					}
					num = (short)103733610;
					short num3 = num;
					num = (short)24107370;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_139;
					default:
						num = (short)1339490304;
						if (num == 0)
						{
						}
						if (this.theBatchedAFR.BatchedCfgs.Count == 0)
						{
							num = (short)887554050;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)1506607108;
							num2 = (int)((IntPtr)num);
						}
						break;
					}
				}
				IL_135:
				IL_137:
				IL_139:;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show(ex.Message);
			}
			num = (short)1301348352;
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0011F15C File Offset: 0x0011D35C
		private void Textbox_FilePath_PreviewDragOver(object sender, System.Windows.DragEventArgs e)
		{
			short num = (short)946536449;
			if (num == 0)
			{
			}
			num = (short)48715019;
			short num2 = num;
			num = (short)1401967883;
			switch (num2 == num)
			{
			default:
				num = (short)433455104;
				num = (short)1805385728;
				if (num == 0)
				{
				}
				e.Handled = true;
				return;
			}
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0011F1CC File Offset: 0x0011D3CC
		private void Textbox_FilePath_PreviewDragEnter(object sender, System.Windows.DragEventArgs e)
		{
			if (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop))
			{
				short num = (short)2083787180;
				short num2 = num;
				num = (short)1494094252;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1498349569;
					if (num == 0)
					{
					}
					num = (short)1951989760;
					if (num == 0)
					{
					}
					num = (short)1821769728;
					e.Effects = System.Windows.DragDropEffects.Copy;
					return;
				}
			}
			e.Effects = System.Windows.DragDropEffects.None;
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0011F258 File Offset: 0x0011D458
		private void Button_Run_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1359740929;
			if (num == 0)
			{
			}
			num = (short)706674690;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_7C;
				case 1:
					goto IL_9F;
				}
				if (this.RunningMission)
				{
					num = (short)418316288;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					this.groupboxCfgFiles.Visibility = Visibility.Hidden;
					this.groupboxRun.Visibility = Visibility.Visible;
					num = (short)2063794177;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_7C:
			this.OutputMessages.Insert(0, " ");
			this.OutputMessages.Insert(0, "Batched AFR is already running.");
			return;
			IL_9F:
			try
			{
				num = (short)1197473797;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.OutputMessages.Insert(0, " ");
						this.OutputMessages.Insert(0, "There is no AFR configure files.");
						this.theBatchedAFR.MissionAbort = true;
						num = (short)1504313348;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						if (this.theBatchedAFR.BatchedCfgs.Count < 1)
						{
							num = (short)463011840;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.OutputMessages.Insert(0, " ");
						this.OutputMessages.Insert(0, "Batched AFR has been started.");
						this.theBatchedAFR.MissionAbort = false;
						base.Dispatcher.BeginInvoke(DispatcherPriority.SystemIdle, new Action(delegate()
						{
							short num4 = (short)1151683744;
							short num5 = num4;
							num4 = (short)112872608;
							switch (num5 == num4)
							{
							default:
								num4 = (short)585236481;
								if (num4 == 0)
								{
								}
								num4 = (short)1848836096;
								num4 = (short)1630273536;
								if (num4 == 0)
								{
								}
								this.Run_Parallel();
								return;
							}
						}));
						num = (short)126156803;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						this.OutputMessages.Clear();
						num = (short)589889542;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
						goto IL_242;
					case 4:
						goto IL_240;
					case 5:
						goto IL_10E;
					case 6:
						break;
					default:
						goto IL_10E;
					}
					IL_B6:
					num = (short)1308677927;
					short num3 = num;
					num = (short)2016663335;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_242;
					default:
						num = (short)2057240576;
						if (num == 0)
						{
						}
						num = (short)856227841;
						num2 = (int)((IntPtr)num);
						continue;
					}
					IL_10E:
					if (this.OutputMessages.Count <= 2014)
					{
						goto IL_B6;
					}
					num = (short)946208770;
					num2 = (int)((IntPtr)num);
				}
				IL_240:
				IL_242:;
			}
			catch (Exception ex)
			{
				this.OutputMessages.Add(ex.Message);
			}
			num = (short)351862784;
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0011F4E4 File Offset: 0x0011D6E4
		private void Button_Abort_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)272790002;
				short num2 = num;
				num = (short)1880388082;
				switch (num2 == num)
				{
				default:
					num = (short)409731073;
					if (num == 0)
					{
					}
					num = (short)623837184;
					if (num == 0)
					{
					}
					this.OutputMessages.Insert(0, " ");
					this.OutputMessages.Insert(0, "Batched AFR has been aborted.");
					this.theBatchedAFR.MissionAbort = true;
					break;
				}
			}
			catch (Exception ex)
			{
				this.OutputMessages.Add(ex.Message);
			}
			num = (short)1762983936;
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0011F5A4 File Offset: 0x0011D7A4
		private void Run_Parallel()
		{
			short num = (short)1588461568;
			switch (num)
			{
			}
			for (;;)
			{
				num = (short)2088932605;
				short num2 = num;
				num = (short)1434293501;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_157:
					num = (short)69730308;
					num3 = (int)((IntPtr)num);
					break;
				case 1:
					goto IL_16B;
				default:
					goto IL_16B;
				}
				int num4;
				object locker;
				bool flag;
				for (;;)
				{
					IL_F1:
					switch (num3)
					{
					case 0:
					{
						int count;
						if (num4 >= count)
						{
							num = (short)1041301505;
							if (num == 0)
							{
							}
							num = (short)227278850;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_111;
					}
					case 1:
					case 4:
						num = (short)1914699776;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_1D5;
					case 3:
					{
						try
						{
							Monitor.Enter(locker, ref flag);
							this._finishedTasksCnt = 0;
						}
						finally
						{
							num = (short)371458050;
							num3 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num3)
								{
								case 0:
									Monitor.Exit(locker);
									num = (short)290586625;
									num3 = (int)((IntPtr)num);
									continue;
								case 1:
									goto IL_A2;
								}
								if (!flag)
								{
									break;
								}
								num = (short)1566769152;
								num3 = (int)((IntPtr)num);
							}
							IL_A2:;
						}
						int count = this.theBatchedAFR.BatchedCfgs.Count;
						num4 = 0;
						num = (short)518520833;
						num3 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				continue;
				IL_111:
				Task.Factory.StartNew<string>(new Func<object, string>(this.Do_Task), num4).ContinueWith(delegate(Task<string> antecedent)
				{
					short num5 = (short)774176396;
					short num6 = num5;
					num5 = (short)610074252;
					switch (num6 == num5)
					{
					default:
						num5 = (short)2133393409;
						if (num5 == 0)
						{
						}
						num5 = (short)841285632;
						num5 = (short)1770192896;
						if (num5 == 0)
						{
						}
						this.Do_Task_Wrapup(antecedent);
						return;
					}
				}, default(CancellationToken), TaskContinuationOptions.OnlyOnRanToCompletion, TaskScheduler.FromCurrentSynchronizationContext());
				num4++;
				goto IL_157;
				IL_16B:
				num = (short)1078657024;
				if (num == 0)
				{
				}
				this.CheckOption();
				locker = this._locker;
				flag = false;
				num = (short)1829896195;
				num3 = (int)((IntPtr)num);
				goto IL_F1;
			}
			IL_1D5:
			num = (short)1486880768;
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0011F7A0 File Offset: 0x0011D9A0
		private string Do_Task(object state)
		{
			short num = (short)1565653447;
			short num2 = num;
			num = (short)944830919;
			switch (num2 == num)
			{
			default:
			{
				num = (short)2063073281;
				if (num == 0)
				{
				}
				num = (short)731119616;
				num = (short)463667200;
				if (num == 0)
				{
				}
				int index = (int)state;
				BatchedAFRCfg batchedAFRCfg = this.theBatchedAFR.BatchedCfgs[index];
				this.CheckOption();
				this.theBatchedAFR.Do_AFR(batchedAFRCfg);
				return batchedAFRCfg.FilepathAfredut;
			}
			}
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0011F83C File Offset: 0x0011DA3C
		private void Do_Task_Wrapup(Task<string> antecedent)
		{
			short num = (short)1527644160;
			switch (num)
			{
			default:
			{
				num = (short)1527578624;
				object locker = this._locker;
				bool flag = false;
				try
				{
					for (;;)
					{
						Monitor.Enter(locker, ref flag);
						this._finishedTasksCnt++;
						int count = this.theBatchedAFR.BatchedCfgs.Count;
						num = (short)743505927;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								this._finishedTasksCnt = -1;
								num = (short)2104885254;
								num2 = (int)((IntPtr)num);
								continue;
							case 1:
								this.OutputMessages.Insert(0, " ");
								this.OutputMessages.Insert(0, antecedent.Result);
								this.OutputMessages.Insert(0, string.Format("Progress: {0} / {1},     {2}", this._finishedTasksCnt, count, DateTime.Now.ToLongTimeString()));
								num = (short)1957363720;
								num2 = (int)((IntPtr)num);
								continue;
							case 2:
								goto IL_22B;
							case 3:
								goto IL_7F;
							case 4:
								this.OutputMessages.Insert(0, "Batched AFR succeeded.");
								num = (short)1603600387;
								num2 = (int)((IntPtr)num);
								continue;
							case 5:
								if (this._finishedTasksCnt >= count)
								{
									num = (short)654966784;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_E2;
							case 6:
								num = (short)1113980929;
								if (num == 0)
								{
									goto IL_E2;
								}
								goto IL_E2;
							case 7:
								if (!this.theBatchedAFR.MissionAbort)
								{
									num = (short)548405249;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_7F;
							case 8:
							{
								num = (short)121603354;
								short num3 = num;
								num = (short)2034140442;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									num = (short)755957760;
									if (num == 0)
									{
									}
									if (this._finishedTasksCnt < count)
									{
										goto IL_7F;
									}
									break;
								}
								num = (short)1193345028;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
							IL_7F:
							num = (short)900661253;
							num2 = (int)((IntPtr)num);
							continue;
							IL_E2:
							num = (short)123076610;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_22B:;
				}
				finally
				{
					num = (short)23068674;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							Monitor.Exit(locker);
							num = (short)108462081;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_285;
						}
						if (!flag)
						{
							break;
						}
						num = (short)1409548288;
						num2 = (int)((IntPtr)num);
					}
					IL_285:;
				}
				return;
			}
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x0011FAEC File Offset: 0x0011DCEC
		private bool RunningMission
		{
			get
			{
				object locker = this._locker;
				bool flag = false;
				short num;
				try
				{
					bool result;
					for (;;)
					{
						Monitor.Enter(locker, ref flag);
						num = (short)1481662774;
						short num2 = num;
						num = (short)1469276470;
						switch ((num2 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_125;
						}
						num = (short)861011968;
						if (num == 0)
						{
						}
						num = (short)1765015556;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num3)
							{
							case 0:
								result = true;
								num = (short)1617035267;
								num3 = (int)((IntPtr)num);
								continue;
							case 1:
								goto IL_125;
							case 2:
								if (this._finishedTasksCnt <= this.theBatchedAFR.BatchedCfgs.Count)
								{
									num = (short)779091968;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_65;
							case 3:
								goto IL_112;
							case 4:
								if (this._finishedTasksCnt >= 0)
								{
									num = (short)643432453;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_65;
							case 5:
								num = (short)2043019266;
								num3 = (int)((IntPtr)num);
								continue;
							}
							break;
							IL_65:
							num = (short)1723203585;
							num3 = (int)((IntPtr)num);
						}
					}
					IL_112:
					num = (short)1863319553;
					if (num == 0)
					{
					}
					return result;
					IL_125:;
				}
				finally
				{
					num = (short)170000386;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
							Monitor.Exit(locker);
							num = (short)1510670337;
							num3 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_17B;
						}
						if (!flag)
						{
							break;
						}
						num = (short)171507712;
						num3 = (int)((IntPtr)num);
					}
					IL_17B:;
				}
				num = (short)326762496;
				return false;
			}
		}

		// Token: 0x04000800 RID: 2048
		private readonly BatchedDiff2PortAFR theBatchedAFR = new BatchedDiff2PortAFR();

		// Token: 0x04000802 RID: 2050
		private string _fileFilter = "S4P Files (*.s4p)|*.s4p";

		// Token: 0x04000803 RID: 2051
		private string _filepath2xthru = string.Empty;

		// Token: 0x04000804 RID: 2052
		private string _filepathfixturedut = string.Empty;

		// Token: 0x04000805 RID: 2053
		private string _filepathafredut = string.Empty;

		// Token: 0x04000806 RID: 2054
		private ObservableCollection<string> OutputMessages = new ObservableCollection<string>();

		// Token: 0x04000807 RID: 2055
		private object _locker = new object();

		// Token: 0x04000808 RID: 2056
		private int _finishedTasksCnt = -1;
	}
}
