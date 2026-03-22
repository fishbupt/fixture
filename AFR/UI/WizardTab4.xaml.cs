using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace AFR.UI
{
	// Token: 0x020000F0 RID: 240
	[ComVisible(false)]
	public partial class WizardTab4 : UserControl, IStyleConnector
	{
		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x00112160 File Offset: 0x00110360
		private WizardWindow theWindow
		{
			get
			{
				short num = (short)1081398524;
				short num2 = num;
				num = (short)1004197116;
				int num3;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_9C:
					this._window = (Window.GetWindow(this) as WizardWindow);
					num = (short)240189441;
					num3 = (int)((IntPtr)num);
					break;
				default:
					num = (short)1963196416;
					if (num == 0)
					{
					}
					num = (short)2062417920;
					num = (short)1421737986;
					num3 = (int)((IntPtr)num);
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_9C;
					case 1:
						goto IL_C0;
					case 2:
						num = (short)1337262081;
						if (num == 0)
						{
						}
						break;
					}
					if (this._window != null)
					{
						break;
					}
					num = (short)1031274496;
					num3 = (int)((IntPtr)num);
				}
				IL_C0:
				return this._window;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x00112234 File Offset: 0x00110434
		private AutoFixtureRemoval theAFR
		{
			get
			{
				short num = (short)432126160;
				short num2 = num;
				num = (short)1477884112;
				switch (num2 == num)
				{
				default:
					num = (short)261750785;
					if (num == 0)
					{
					}
					num = (short)2047541248;
					if (num == 0)
					{
					}
					num = (short)1067450368;
					return this.theWindow.theAFR;
				}
			}
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0000291C File Offset: 0x00000B1C
		public WizardTab4()
		{
			this.InitializeComponent();
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x001122A8 File Offset: 0x001104A8
		public void Selected()
		{
			for (;;)
			{
				this.GetDataGridsBindingData();
				short num = (short)505675780;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					case 9:
					case 13:
						goto IL_06;
					case 1:
						num = (short)112525320;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						if (UserSettings.Instance.Tweaks.EnableUserPreset)
						{
							goto IL_260;
						}
						num = (short)1546285557;
						short num3 = num;
						num = (short)1023373813;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_E3;
						default:
							num = (short)849084416;
							if (num == 0)
							{
							}
							num = (short)1463943168;
							num = (short)704315395;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 3:
						this.LoadPreviousSettings();
						num = (short)700055564;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						num = (short)1549664257;
						if (num == 0)
						{
						}
						if (!this.HasBeenSelectedOnce)
						{
							num = (short)282329089;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_06;
					case 5:
						num = (short)11599879;
						num2 = (int)((IntPtr)num);
						continue;
					case 6:
						this.theAFR.DeembedFromWhere = DeembedFromWhereOption.PltsMeasurements;
						this.HasBeenSelectedOnce = true;
						num = (short)843907081;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
						if (this.theAFR.OpenedPltsFiles.Count > 0)
						{
							num = (short)166592518;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E3;
					case 8:
						if (this.theAFR.IsRunningOnPLTS)
						{
							num = (short)1837498373;
							num2 = (int)((IntPtr)num);
							continue;
						}
						this.theAFR.DeembedFromWhere = DeembedFromWhereOption.Channels;
						this.HasBeenSelectedOnce = true;
						num = (short)680263693;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						this.theAFR.DeembedFromWhere = DeembedFromWhereOption.Channels;
						this.HasBeenSelectedOnce = true;
						num = (short)183369728;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						if (this.theAFR.ExistingPnaChannels.Count > 0)
						{
							num = (short)862846986;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_06;
					case 12:
						goto IL_260;
					}
					break;
					IL_06:
					num = (short)1608122370;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E3:
					num = (short)2055012363;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_260:
			this.UpdateCmdUI();
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x0011251C File Offset: 0x0011071C
		public void Deselected()
		{
			short num = (short)417923393;
			short num2 = num;
			num = (short)1752498497;
			switch (num2 == num)
			{
			default:
				num = (short)61014017;
				if (num == 0)
				{
				}
				num = (short)42205184;
				if (num == 0)
				{
				}
				num = (short)983629824;
				return;
			}
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x00112588 File Offset: 0x00110788
		public void GoingForward()
		{
			short num = (short)361284965;
			short num2 = num;
			num = (short)310691173;
			switch (num2 == num)
			{
			default:
				num = (short)1493106689;
				if (num == 0)
				{
				}
				num = (short)1118240768;
				if (num == 0)
				{
				}
				num = (short)1740636160;
				return;
			}
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x001125F4 File Offset: 0x001107F4
		public void Closing()
		{
			short num = (short)1611867745;
			short num2 = num;
			num = (short)1519855201;
			switch (num2 == num)
			{
			default:
				num = (short)1090846721;
				if (num == 0)
				{
				}
				num = (short)822345728;
				if (num == 0)
				{
				}
				num = (short)1730215936;
				this.SaveSettings();
				return;
			}
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x00112664 File Offset: 0x00110864
		public void WindowSizeChanged()
		{
			short num = (short)539688961;
			if (num == 0)
			{
			}
			if (base.IsInitialized)
			{
				num = (short)1278017536;
				num = (short)866100403;
				short num2 = num;
				num = (short)1955570867;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)1472069632;
					if (num == 0)
					{
					}
					this.UpdateCmdUI_Button_Correction();
					return;
				}
			}
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x001126DC File Offset: 0x001108DC
		private void LoadPreviousSettings()
		{
			short num = (short)376700930;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_5C;
				case 1:
					goto IL_6E;
				}
				if (this.previousSettingsLoaded)
				{
					num = (short)1604780032;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1546715136;
					num = (short)2025062401;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_5C:
			num = (short)1327955969;
			if (num == 0)
			{
			}
			return;
			IL_6E:
			try
			{
				num = (short)1264779268;
				num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_167;
					case 1:
					case 2:
						num = (short)1822228480;
						num2 = (int)((IntPtr)num);
						continue;
					case 3:
					{
						UserSettingsRemoveFixture removeFixture = UserSettings.Instance.RemoveFixture;
						this.expanderAdvancedSettings.IsExpanded = removeFixture.AdvancedSettingsExpanded;
						num = (short)255721474;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					for (;;)
					{
						num = (short)1112947931;
						short num3 = num;
						num = (short)1845443803;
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
					num = (short)1945174016;
					if (num == 0)
					{
					}
					if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
					{
						num = (short)1678245891;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						this.expanderAdvancedSettings.IsExpanded = false;
						num = (short)1502412801;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_167:;
			}
			catch
			{
			}
			finally
			{
				this.previousSettingsLoaded = true;
			}
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x0011287C File Offset: 0x00110A7C
		private void SaveSettings()
		{
			short num;
			try
			{
				num = (short)333185024;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)2104322808;
					short num3 = num;
					num = (short)912943864;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_32;
					default:
						goto IL_32;
					}
					IL_16:
					UserSettings instance;
					instance.Flush();
					num = (short)398393349;
					num2 = (int)((IntPtr)num);
					continue;
					IL_32:
					num = (short)1614938112;
					if (num == 0)
					{
					}
					switch (num2)
					{
					default:
						if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
						{
							num = (short)1437794312;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E3;
					case 1:
					{
						bool flag;
						if (flag)
						{
							num = (short)1735000071;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_E3;
					}
					case 2:
						break;
					case 3:
					{
						UserSettingsRemoveFixture removeFixture;
						if (this.expanderAdvancedSettings.IsExpanded != removeFixture.AdvancedSettingsExpanded)
						{
							num = (short)789905414;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 4:
						goto IL_172;
					case 5:
						goto IL_E3;
					case 6:
					{
						UserSettingsRemoveFixture removeFixture;
						removeFixture.AdvancedSettingsExpanded = this.expanderAdvancedSettings.IsExpanded;
						bool flag = true;
						num = (short)917307394;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						goto IL_16;
					case 8:
					{
						instance = UserSettings.Instance;
						UserSettingsRemoveFixture removeFixture = instance.RemoveFixture;
						bool flag = false;
						num = (short)288489475;
						num2 = (int)((IntPtr)num);
						continue;
					}
					}
					num = (short)341180417;
					num2 = (int)((IntPtr)num);
					continue;
					IL_E3:
					num = (short)1628897284;
					num2 = (int)((IntPtr)num);
				}
				IL_172:;
			}
			catch
			{
			}
			num = (short)1325727745;
			if (num == 0)
			{
			}
			num = (short)1264975872;
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x00112A38 File Offset: 0x00110C38
		private void UpdateCmdUI()
		{
			short num = (short)1909325828;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_A3;
				case 1:
					return;
				case 2:
					if (this.reenter_UpdateCmdUI)
					{
						num = (short)1436090369;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)918487040;
					num = (short)1194131456;
					num2 = (int)((IntPtr)num);
					continue;
				case 3:
					return;
				case 4:
					num = (short)1945763841;
					if (num == 0)
					{
					}
					break;
				}
				if (!base.IsInitialized)
				{
					num = (short)1498480643;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1834876930;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_A3:
			try
			{
				for (;;)
				{
					this.reenter_UpdateCmdUI = true;
					this.OutputError(string.Empty);
					this.UpdateCmdUI_DeembeddingConfig();
					this.UpdateCmdUI_Deembedding_DataGrids_and_AdvancedSettings();
					this.UpdateCmdUI_Button_Correction();
					num = (short)764346371;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_189;
						case 1:
							goto IL_CA;
						case 2:
						{
							num = (short)959004088;
							short num3 = num;
							num = (short)998915512;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_AA;
							default:
								num = (short)87293952;
								if (num == 0)
								{
								}
								this.radioButtonDeembedFromPLTSMeasurements.Visibility = Visibility.Collapsed;
								num = (short)984154113;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							goto IL_AA;
						}
						break;
						IL_AA:
						if (this.theAFR.IsRunningOnPNA)
						{
							num = (short)1538785282;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IL_CA:
						num = (short)790495232;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_189:;
			}
			finally
			{
				this.reenter_UpdateCmdUI = false;
			}
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x00112BEC File Offset: 0x00110DEC
		private void OutputError(string errInfo)
		{
			short num = (short)1524236291;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_A8;
				case 1:
					while (!string.IsNullOrWhiteSpace(errInfo))
					{
						num = (short)182595077;
						short num3 = num;
						num = (short)763309573;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						goto Block_2;
					}
					num = (short)1318256640;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return;
				}
				if (!base.IsInitialized)
				{
					num = (short)1402077186;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1855127553;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_2:
			goto IL_CF;
			IL_A8:
			num = (short)471728129;
			if (num == 0)
			{
			}
			num = (short)853082112;
			this.textblockError.Visibility = Visibility.Collapsed;
			return;
			IL_CF:
			num = (short)1804926976;
			if (num == 0)
			{
			}
			this.textblockError.Visibility = Visibility.Visible;
			this.textblockError.Text = errInfo;
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x00112CF4 File Offset: 0x00110EF4
		private void UpdateCmdUI_DeembeddingConfig()
		{
			short num = (short)711786496;
			switch (num)
			{
			default:
			{
				num = (short)1675493379;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_C6;
					case 2:
						return;
					case 4:
						if (this.reenter_UpdateCmdUI_DeembeddingConfig)
						{
							num = (short)1954676738;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)219611136;
						num = (short)1857159169;
						if (num == 0)
						{
						}
						num = (short)2095775745;
						num2 = (int)((IntPtr)num);
						continue;
					}
					if (!base.IsInitialized)
					{
						num = (short)773586944;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1111031812;
						num2 = (int)((IntPtr)num);
					}
				}
				return;
				IL_C6:
				try
				{
					for (;;)
					{
						this.reenter_UpdateCmdUI_DeembeddingConfig = true;
						num = (short)1643905031;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num2)
							{
							case 0:
							case 2:
							case 10:
								num = (short)1691615236;
								num2 = (int)((IntPtr)num);
								continue;
							case 1:
							{
								DeembedPltsFile deembedPltsFile;
								if (deembedPltsFile == null)
								{
									num = (short)2050097160;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_45D;
							}
							case 3:
								try
								{
									num = (short)1612840964;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_402;
										case 1:
										{
											DeembedPltsFile deembedPltsFile2;
											DeembedPltsFile deembedPltsFile = deembedPltsFile2;
											num = (short)1331494918;
											num2 = (int)((IntPtr)num);
											continue;
										}
										case 2:
										case 6:
											num = (short)939655168;
											num2 = (int)((IntPtr)num);
											continue;
										case 3:
										{
											IEnumerator<DeembedPltsFile> enumerator;
											if (enumerator.MoveNext())
											{
												DeembedPltsFile deembedPltsFile2 = enumerator.Current;
												num = (short)775159813;
												num2 = (int)((IntPtr)num);
												continue;
											}
											num = (short)1701108374;
											short num3 = num;
											num = (short)1306450582;
											switch ((num3 == num) ? 1 : 0)
											{
											case 0:
											case 2:
												break;
											default:
												num = (short)828964864;
												if (num == 0)
												{
												}
												num = (short)323551234;
												num2 = (int)((IntPtr)num);
												continue;
											}
											break;
										}
										case 4:
											goto IL_336;
										case 5:
										{
											DeembedPltsFile deembedPltsFile2;
											if (!deembedPltsFile2.Selected)
											{
												goto IL_336;
											}
											break;
										}
										default:
											goto IL_336;
										}
										num = (short)2118385665;
										num2 = (int)((IntPtr)num);
										continue;
										IL_336:
										num = (short)585826307;
										num2 = (int)((IntPtr)num);
									}
									IL_402:;
								}
								finally
								{
									num = (short)1590951937;
									num2 = (int)((IntPtr)num);
									for (;;)
									{
										IEnumerator<DeembedPltsFile> enumerator;
										switch (num2)
										{
										case 0:
											goto IL_45C;
										case 2:
											enumerator.Dispose();
											num = (short)244842496;
											num2 = (int)((IntPtr)num);
											continue;
										}
										if (enumerator == null)
										{
											break;
										}
										num = (short)945225730;
										num2 = (int)((IntPtr)num);
									}
									IL_45C:;
								}
								goto IL_45D;
							case 4:
								goto IL_4D4;
							case 5:
								this.illusDeembedPLTS.Visibility = Visibility.Hidden;
								this.OutputError("No PLTS measurement opened, or DUT ports number does not equal fixtures number.");
								num = (short)1330249728;
								num2 = (int)((IntPtr)num);
								continue;
							case 6:
							{
								DeembedPltsFile deembedPltsFile;
								if (deembedPltsFile == null)
								{
									num = (short)1034682373;
									num2 = (int)((IntPtr)num);
									continue;
								}
								this.illusDeembedPLTS.Visibility = Visibility.Visible;
								this.illusDeembedPLTS.IsSingleEnded = this.theAFR.IsSingleEnded;
								this.illusDeembedPLTS.IsOnePort = this.theAFR.IsOnlyOneFixture;
								this.illusDeembedPLTS.CorrectMatch = this.theAFR.CorrectMatch;
								this.illusDeembedPLTS.CorrectLength = this.theAFR.CorrectLength;
								this.illusDeembedPLTS.Fixtures = this.theAFR.GetAllMeasuringFixturesNames();
								this.illusDeembedPLTS.PLTSFile = deembedPltsFile;
								this.illusDeembedPLTS.theAFR = this.theAFR;
								this.illusDeembedPLTS.Update();
								num = (short)1422000138;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 7:
								if (this.theAFR.DeembedFromWhere == DeembedFromWhereOption.PltsMeasurements)
								{
									num = (short)1328087049;
									num2 = (int)((IntPtr)num);
									continue;
								}
								this.illusDeembed.Visibility = Visibility.Visible;
								this.illusDeembedPLTS.Visibility = Visibility.Collapsed;
								this.illusDeembed.theAFR = this.theAFR;
								this._previousDeembeddingPortsMapping = this.illusDeembed.GetDeembedPortsConfig();
								this.illusDeembed.Fixtures = this.theAFR.GetAllMeasuringFixturesNames();
								this.illusDeembed.PreviousDeembeddingPortsMapping = this._previousDeembeddingPortsMapping;
								this.illusDeembed.Update();
								num = (short)1373437954;
								num2 = (int)((IntPtr)num);
								continue;
							case 8:
							{
								IEnumerator<DeembedPltsFile> enumerator = this.theAFR.OpenedPltsFiles.GetEnumerator();
								num = (short)1844576259;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 9:
							{
								this.illusDeembed.Visibility = Visibility.Collapsed;
								DeembedPltsFile deembedPltsFile = this.dataGridPLTSMeasurements.SelectedItem as DeembedPltsFile;
								num = (short)861601793;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
							IL_45D:
							num = (short)929103878;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_4D4:;
				}
				catch (Exception ex)
				{
					this.OutputError(ex.Message);
				}
				finally
				{
					this.reenter_UpdateCmdUI_DeembeddingConfig = false;
				}
				return;
			}
			}
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x0011323C File Offset: 0x0011143C
		private void UpdateCmdUI_Deembedding_DataGrids_and_AdvancedSettings()
		{
			short num = (short)1022296067;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_E9;
				case 2:
					return;
				case 4:
					if (this.reenter_UpdateCmdUI_Deembedding_DataGrids_and_AdvancedSettings)
					{
						num = (short)552066327;
						short num3 = num;
						num = (short)2141707543;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1467613185;
							if (num == 0)
							{
							}
							num = (short)357498880;
							if (num == 0)
							{
							}
							num = (short)1271398402;
							num2 = (int)((IntPtr)num);
							continue;
						}
					}
					num = (short)1698037761;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)1620574208;
					num = (short)346030080;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)157089796;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_E9:
			try
			{
				for (;;)
				{
					this.reenter_UpdateCmdUI_Deembedding_DataGrids_and_AdvancedSettings = true;
					num = (short)25231379;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (!this.theAFR.DeembedOtherCalSets)
							{
								num = (short)1765015556;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1FB;
						case 1:
						case 6:
						case 15:
						case 20:
							num = (short)358350858;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							if (this.theAFR.IsDifferential)
							{
								num = (short)147587094;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.radioButtonDeembedFromCalSets.Visibility = Visibility.Visible;
							num = (short)1377435656;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							if (this.theAFR.DeembedFromWhere != DeembedFromWhereOption.Channels)
							{
								num = (short)1956904965;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_19F;
						case 4:
							this.checkboxDeembedOtherCalSets.IsChecked = new bool?(false);
							num = (short)545128464;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							this.radioButtonDeembedFromChannels.IsChecked = new bool?(true);
							num = (short)420675602;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							this.dataGridChannels.Visibility = Visibility.Visible;
							this.dataGridCalSets.Visibility = Visibility.Collapsed;
							this.checkboxPromptNewCalSetName.Visibility = Visibility.Collapsed;
							this.checkboxDeembedOtherCalSets.Visibility = Visibility.Collapsed;
							num = (short)83492884;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							if (this.theAFR.DeembedFromWhere == DeembedFromWhereOption.Channels)
							{
								num = (short)674365447;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.dataGridChannels.Visibility = Visibility.Collapsed;
							this.dataGridCalSets.Visibility = Visibility.Visible;
							this.checkboxPromptNewCalSetName.Visibility = Visibility.Visible;
							this.checkboxDeembedOtherCalSets.Visibility = Visibility.Visible;
							num = (short)2049507329;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
							if (this.theAFR.IsDifferential)
							{
								num = (short)939589646;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_1D9;
						case 10:
							goto IL_4FA;
						case 11:
							this.groupboxSelectDeembedding.Header = "Select PLTS measurement(s) to be corrected";
							this.dataGridChannels.Visibility = Visibility.Collapsed;
							this.dataGridCalSets.Visibility = Visibility.Collapsed;
							this.dataGridPLTSMeasurements.Visibility = Visibility.Visible;
							num = (short)1927413769;
							num2 = (int)((IntPtr)num);
							continue;
						case 12:
							if (this.theAFR.NewCalSetForDeembeddingCalSets)
							{
								num = (short)1902116877;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_106;
						case 13:
							this.checkboxDeembedOtherCalSets.IsChecked = new bool?(false);
							num = (short)794689557;
							num2 = (int)((IntPtr)num);
							continue;
						case 14:
							this.radioButtonDeembedFromCalSets.Visibility = Visibility.Collapsed;
							num = (short)1494482961;
							num2 = (int)((IntPtr)num);
							continue;
						case 16:
							goto IL_1FB;
						case 17:
							goto IL_1D9;
						case 18:
							goto IL_19F;
						case 19:
							if (this.theAFR.DeembedFromWhere == DeembedFromWhereOption.PltsMeasurements)
							{
								num = (short)921174027;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.groupboxSelectDeembedding.Header = "Select channels to be corrected";
							this.dataGridPLTSMeasurements.Visibility = Visibility.Collapsed;
							this.expanderAdvancedSettings.Visibility = Visibility.Visible;
							num = (short)1383661570;
							num2 = (int)((IntPtr)num);
							continue;
						case 21:
							goto IL_106;
						case 22:
							num = (short)590741507;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_106:
						this.checkboxPromptNewCalSetName.Visibility = Visibility.Collapsed;
						num = (short)1270349824;
						num2 = (int)((IntPtr)num);
						continue;
						IL_19F:
						this.radioButtonDeembedFromCalSets.Visibility = Visibility.Collapsed;
						this.dataGridChannels.Visibility = Visibility.Visible;
						this.dataGridCalSets.Visibility = Visibility.Collapsed;
						num = (short)1607467020;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1D9:
						this.expanderAdvancedSettings.Visibility = Visibility.Collapsed;
						num = (short)427622406;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1FB:
						this.checkboxDeembedOtherCalSets.Visibility = Visibility.Collapsed;
						num = (short)1173815311;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_4FA:;
			}
			catch (Exception ex)
			{
				this.OutputError(ex.Message);
			}
			finally
			{
				this.reenter_UpdateCmdUI_Deembedding_DataGrids_and_AdvancedSettings = false;
			}
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x00113794 File Offset: 0x00111994
		private void GetDataGridsBindingData()
		{
			short num;
			try
			{
				num = (short)2043630398;
				short num2 = num;
				num = (short)437146430;
				switch (num2 == num)
				{
				default:
					num = (short)827392000;
					if (num == 0)
					{
					}
					this.theAFR.Get_Deembed_Targets();
					break;
				}
			}
			catch (Exception ex)
			{
				this.OutputError(ex.Message);
			}
			num = (short)369557504;
			num = (short)1742274561;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x0011382C File Offset: 0x00111A2C
		private void UpdateDataGridsBindingData()
		{
			short num;
			try
			{
				num = (short)196072165;
				short num2 = num;
				num = (short)488821477;
				switch (num2 == num)
				{
				default:
					num = (short)1627979777;
					if (num == 0)
					{
					}
					num = (short)214302720;
					if (num == 0)
					{
					}
					this.theAFR.Update_Deembed_Targets();
					break;
				}
			}
			catch (Exception ex)
			{
				this.OutputError(ex.Message);
			}
			num = (short)176226304;
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x001138C4 File Offset: 0x00111AC4
		public void UpdateCmdUI_Button_Correction()
		{
			short num = (short)312410115;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_E9;
				case 2:
					return;
				case 4:
					num = (short)1750204417;
					if (num == 0)
					{
					}
					if (this.reenter_UpdateCmdUI_Button_Correction)
					{
						num = (short)1525053276;
						short num3 = num;
						num = (short)529430364;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1782382592;
							if (num == 0)
							{
							}
							num = (short)990707714;
							num2 = (int)((IntPtr)num);
							continue;
						}
					}
					num = (short)1566048257;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)683147264;
					num = (short)696975360;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1337065476;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_E9:
			try
			{
				for (;;)
				{
					this.reenter_UpdateCmdUI_Button_Correction = true;
					num = (short)1249640466;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						case 12:
						case 21:
							num = (short)2110193684;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							this.buttonUndoCorrection.IsEnabled = false;
							num = (short)1507349;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							this.gridApplyUndo.Visibility = Visibility.Visible;
							num = (short)1122762755;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							if (this.theAFR.CorrectionApplied)
							{
								num = (short)565575685;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.buttonApplyCorrection2.Visibility = Visibility.Visible;
							this.buttonUndoCorrection2.Visibility = Visibility.Hidden;
							num = (short)2089222158;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							this.buttonUndoCorrection.IsEnabled = true;
							num = (short)899809280;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							this.buttonApplyCorrection2.Visibility = Visibility.Hidden;
							this.buttonUndoCorrection2.Visibility = Visibility.Visible;
							num = (short)1505099787;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							if (this.theAFR.CorrectionAppliedOnAtLeastOneSelection)
							{
								num = (short)484835332;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.buttonUndoCorrection.IsEnabled = false;
							num = (short)1607860236;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							if (this.theAFR.DeembedFromWhere == DeembedFromWhereOption.CalSets)
							{
								num = (short)2108686337;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)1995177990;
							num2 = (int)((IntPtr)num);
							continue;
						case 8:
							this.buttonUndoCorrection2.IsEnabled = false;
							num = (short)34930707;
							num2 = (int)((IntPtr)num);
							continue;
						case 9:
						case 16:
							num = (short)1834549255;
							num2 = (int)((IntPtr)num);
							continue;
						case 10:
							this.buttonApplyCorrection.Content = "Correction is Applied";
							this.buttonApplyCorrection.Foreground = Brushes.Green;
							num = (short)1754791945;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
						case 14:
							num = (short)1457324049;
							num2 = (int)((IntPtr)num);
							continue;
						case 13:
							goto IL_445;
						case 15:
							goto IL_447;
						case 17:
							if (this.theAFR.DeembedFromWhere == DeembedFromWhereOption.CalSets)
							{
								num = (short)1537081352;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.buttonUndoCorrection2.IsEnabled = true;
							num = (short)970981389;
							num2 = (int)((IntPtr)num);
							continue;
						case 18:
							if (this.theAFR.CorrectionAppliedOnAllSelections)
							{
								num = (short)1049034762;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.buttonApplyCorrection.Content = "Apply Correction";
							this.buttonApplyCorrection.Foreground = Brushes.Black;
							num = (short)378601488;
							num2 = (int)((IntPtr)num);
							continue;
						case 19:
							goto IL_449;
						case 20:
							if (this.theWindow.Height < 250.0)
							{
								num = (short)62586882;
								num2 = (int)((IntPtr)num);
								continue;
							}
							this.gridApplyUndo.Visibility = Visibility.Collapsed;
							num = (short)1624834063;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
				}
				IL_445:
				IL_447:
				IL_449:;
			}
			finally
			{
				this.reenter_UpdateCmdUI_Button_Correction = false;
			}
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x00113D44 File Offset: 0x00111F44
		private void DataGridPLTSMeasurements_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			short num = (short)625737731;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_DF;
				case 2:
					goto IL_F8;
				case 4:
					if (this._ignoringUIEvents)
					{
						num = (short)522411716;
						short num3 = num;
						num = (short)1459576516;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)58195968;
							if (num == 0)
							{
							}
							num = (short)768147458;
							num2 = (int)((IntPtr)num);
							continue;
						}
					}
					else
					{
						bool ignoringUIEvents = this._ignoringUIEvents;
					}
					num = (short)142934017;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)284033024;
					num = (short)1652883456;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)2081423364;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_DF:
			try
			{
				this._ignoringUIEvents = true;
				this.UpdateCmdUI_DeembeddingConfig();
			}
			finally
			{
				bool ignoringUIEvents;
				this._ignoringUIEvents = ignoringUIEvents;
			}
			return;
			IL_F8:
			num = (short)838139905;
			if (num == 0)
			{
			}
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x00113E6C File Offset: 0x0011206C
		private void RadioButton_DeembedFromPltsMeasurements_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1938489347;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_DF;
				case 2:
					goto IL_F8;
				case 4:
					if (this._ignoringUIEvents)
					{
						num = (short)1112056151;
						short num3 = num;
						num = (short)770941271;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1832189952;
							if (num == 0)
							{
							}
							num = (short)1613430786;
							num2 = (int)((IntPtr)num);
							continue;
						}
					}
					else
					{
						bool ignoringUIEvents = this._ignoringUIEvents;
					}
					num = (short)1133182977;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)753729536;
					num = (short)1477902336;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1933574148;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_DF:
			try
			{
				this._ignoringUIEvents = true;
				this.UpdateCmdUI();
			}
			finally
			{
				bool ignoringUIEvents;
				this._ignoringUIEvents = ignoringUIEvents;
			}
			return;
			IL_F8:
			num = (short)810090497;
			if (num == 0)
			{
			}
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x00113F94 File Offset: 0x00112194
		private void RadioButton_DeembedFromChannels_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1630404611;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_DF;
				case 2:
					return;
				case 4:
					if (this._ignoringUIEvents)
					{
						num = (short)1950767142;
						short num3 = num;
						num = (short)1595693094;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)709033984;
							if (num == 0)
							{
							}
							num = (short)946143234;
							num2 = (int)((IntPtr)num);
							continue;
						}
					}
					else
					{
						bool ignoringUIEvents = this._ignoringUIEvents;
					}
					num = (short)1766981632;
					num = (short)239861761;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)479199232;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1610350596;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_DF:
			try
			{
				num = (short)1885077505;
				if (num == 0)
				{
				}
				this._ignoringUIEvents = true;
				this.UpdateCmdUI();
			}
			finally
			{
				bool ignoringUIEvents;
				this._ignoringUIEvents = ignoringUIEvents;
			}
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x001140BC File Offset: 0x001122BC
		private void RadioButton_DeembedFromCalSets_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)1572339715;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_F0;
				case 2:
					return;
				case 4:
					if (this._ignoringUIEvents)
					{
						num = (short)1020622888;
						short num3 = num;
						num = (short)1229092904;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1975058432;
							if (num == 0)
							{
							}
							num = (short)1412497409;
							if (num == 0)
							{
							}
							num = (short)865730562;
							num2 = (int)((IntPtr)num);
							continue;
						}
					}
					else
					{
						bool ignoringUIEvents = this._ignoringUIEvents;
					}
					num = (short)1152319489;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)1187905536;
					num = (short)1045168128;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1497890820;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_F0:
			try
			{
				this._ignoringUIEvents = true;
				this.UpdateCmdUI();
			}
			finally
			{
				bool ignoringUIEvents;
				this._ignoringUIEvents = ignoringUIEvents;
			}
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x001141E4 File Offset: 0x001123E4
		private void CheckBox_DeembeddingTargets_Checked(object sender, RoutedEventArgs e)
		{
			short num = (short)575930371;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_F0;
				case 2:
					return;
				case 4:
					if (this._ignoringUIEvents)
					{
						num = (short)769762098;
						short num3 = num;
						num = (short)1138795314;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)1758396417;
							if (num == 0)
							{
							}
							num = (short)1237647360;
							if (num == 0)
							{
							}
							num = (short)2110914562;
							num2 = (int)((IntPtr)num);
							continue;
						}
					}
					else
					{
						bool ignoringUIEvents = this._ignoringUIEvents;
					}
					num = (short)1376321537;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)249757696;
					num = (short)259457024;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)201588740;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_F0:
			try
			{
				for (;;)
				{
					this._ignoringUIEvents = true;
					this.OutputError(string.Empty);
					this.UpdateCmdUI_DeembeddingConfig();
					this.UpdateDataGridsBindingData();
					num = (short)1875836930;
					num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.theAFR.CorrectionApplied = false;
							num = (short)506134531;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							goto IL_191;
						case 2:
							if (this.theAFR.DeembedFromWhere != DeembedFromWhereOption.PltsMeasurements)
							{
								num = (short)1269104640;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_F4;
						case 3:
							goto IL_F4;
						}
						break;
						IL_F4:
						this.UpdateCmdUI_Button_Correction();
						num = (short)2046492673;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_191:;
			}
			finally
			{
				bool ignoringUIEvents;
				this._ignoringUIEvents = ignoringUIEvents;
			}
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x001143A0 File Offset: 0x001125A0
		private void CheckBox_DeembeddingTargets_Unchecked(object sender, RoutedEventArgs e)
		{
			short num = (short)468451331;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_DF;
				case 2:
					return;
				case 4:
					if (this._ignoringUIEvents)
					{
						num = (short)1422429081;
						short num3 = num;
						num = (short)530221977;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							num = (short)287637504;
							if (num == 0)
							{
							}
							num = (short)2002583554;
							num2 = (int)((IntPtr)num);
							continue;
						}
					}
					else
					{
						bool ignoringUIEvents = this._ignoringUIEvents;
					}
					num = (short)585957377;
					num2 = (int)((IntPtr)num);
					continue;
				}
				if (!base.IsInitialized)
				{
					num = (short)372441088;
					num = (short)1562836992;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1887830020;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_DF:
			num = (short)2034106369;
			if (num == 0)
			{
			}
			try
			{
				this._ignoringUIEvents = true;
				this.OutputError(string.Empty);
				this.UpdateCmdUI_DeembeddingConfig();
				this.UpdateDataGridsBindingData();
				this.UpdateCmdUI_Button_Correction();
			}
			finally
			{
				bool ignoringUIEvents;
				this._ignoringUIEvents = ignoringUIEvents;
			}
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x001144E0 File Offset: 0x001126E0
		private void ApplyCorrection_Click(object sender, RoutedEventArgs e)
		{
			short num;
			try
			{
				num = (short)1522008064;
				switch (num)
				{
				default:
				{
					num = (short)1550843935;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						bool flag2;
						List<DeembedPorts> deembedPortsConfig;
						List<DeembedPorts>.Enumerator enumerator;
						switch (num2)
						{
						case 0:
							num = (short)1690238985;
							num2 = (int)((IntPtr)num);
							continue;
						case 1:
							if (this.theAFR.NeedReCharacterize)
							{
								num = (short)438632456;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)780468241;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							MessageBoxEx.Show(this.theWindow, "No channel selected, please select one first!", "Remove Fixtures", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
							num = (short)720830471;
							num2 = (int)((IntPtr)num);
							continue;
						case 3:
							num = (short)530251777;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							goto IL_727;
						case 5:
							if (this.theAFR.DeembedFromWhere == DeembedFromWhereOption.CalSets)
							{
								num = (short)1404633104;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)849805326;
							num2 = (int)((IntPtr)num);
							continue;
						case 6:
							MessageBoxEx.Show(this.theWindow, "No ports selected to be corrected, please select one first!", "Remove Fixtures", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
							num = (short)659881999;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
							goto IL_729;
						case 8:
							goto IL_24B;
						case 9:
							if (this.theAFR.GetChannelsTobeDeembedded().Count == 0)
							{
								num = (short)2064318466;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						case 10:
							MessageBoxEx.Show(this.theWindow, "No cal set selected, please select one first!", "Remove Fixtures", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
							num = (short)1419116566;
							num2 = (int)((IntPtr)num);
							continue;
						case 11:
							if (this.theAFR.DeembedFromWhere == DeembedFromWhereOption.Channels)
							{
								num = (short)1280507937;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_26D;
						case 12:
							if (this.theAFR.NewCalSetForDeembeddingCalSets)
							{
								num = (short)904069139;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						case 13:
						{
							bool? flag;
							if (flag != null)
							{
								num = (short)817889305;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_28F;
						}
						case 14:
							if (this.theAFR.DeembedFromWhere == DeembedFromWhereOption.Channels)
							{
								num = (short)1513422848;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						case 15:
							goto IL_72B;
						case 16:
						{
							List<DeembedCalSetItem> calSetsTobeDeembedded = this.theAFR.GetCalSetsTobeDeembedded();
							num = (short)22085659;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 17:
							if (this.theAFR.DeembedFromWhere == DeembedFromWhereOption.PltsMeasurements)
							{
								num = (short)537526295;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)250478597;
							num2 = (int)((IntPtr)num);
							continue;
						case 18:
							if (!flag2)
							{
								num = (short)301662214;
								num2 = (int)((IntPtr)num);
								continue;
							}
							base.Cursor = Cursors.Wait;
							this.theAFR.DeembedPortsConfig = deembedPortsConfig.ToArray();
							num = (short)1496907787;
							num2 = (int)((IntPtr)num);
							continue;
						case 19:
						{
							base.Cursor = Cursors.Wait;
							PnaCalSet[] calSets = this.theAFR.thePna.GetCalSets();
							List<DeembedCalSetItem> calSetsTobeDeembedded;
							bool? flag = new WndNewNameOfDeembeddedCalSet(calSetsTobeDeembedded.ToArray(), calSets)
							{
								Owner = this.theWindow
							}.ShowDialog();
							num = (short)865730573;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 20:
							goto IL_72D;
						case 21:
							MessageBoxEx.Show(this.theWindow, "No PLTS measurements selected, please select one first!", "Remove Fixtures", MessageBoxButton.OK, MessageBoxImage.Asterisk, -1.0, -1.0);
							num = (short)1761411098;
							num2 = (int)((IntPtr)num);
							continue;
						case 22:
							goto IL_72F;
						case 23:
							num = (short)1864957986;
							num2 = (int)((IntPtr)num);
							continue;
						case 24:
							goto IL_731;
						case 25:
							num = (short)386138140;
							num2 = (int)((IntPtr)num);
							continue;
						case 26:
							goto IL_733;
						case 27:
						{
							List<DeembedCalSetItem> calSetsTobeDeembedded;
							if (calSetsTobeDeembedded.Count == 0)
							{
								num = (short)840433674;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)171507724;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 28:
						{
							bool? flag;
							if (!flag.Value)
							{
								num = (short)1570766877;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 29:
							goto IL_28F;
						case 30:
							goto IL_26D;
						case 31:
							goto IL_227;
						case 32:
							try
							{
								num = (short)579338246;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									DeembedPorts deembedPorts;
									switch (num2)
									{
									case 0:
										goto IL_200;
									case 1:
									case 3:
										num = (short)67829760;
										num2 = (int)((IntPtr)num);
										continue;
									case 2:
										if (deembedPorts.Enable2)
										{
											num = (short)38207496;
											num2 = (int)((IntPtr)num);
											continue;
										}
										goto IL_139;
									case 4:
										num = (short)127598594;
										num2 = (int)((IntPtr)num);
										continue;
									case 5:
										if (!enumerator.MoveNext())
										{
											num = (short)1390280705;
											num2 = (int)((IntPtr)num);
											continue;
										}
										deembedPorts = enumerator.Current;
										num = (short)1037828103;
										num2 = (int)((IntPtr)num);
										continue;
									case 6:
										goto IL_139;
									case 7:
										goto IL_BE;
									case 8:
										break;
									default:
										goto IL_139;
									}
									IL_C7:
									flag2 = true;
									num = (short)434791983;
									short num3 = num;
									num = (short)260204079;
									switch ((num3 == num) ? 1 : 0)
									{
									case 0:
									case 2:
										IL_BE:
										if (deembedPorts.Enable1)
										{
											goto IL_C7;
										}
										num = (short)1780416516;
										num2 = (int)((IntPtr)num);
										continue;
									default:
										num = (short)2108293120;
										if (num == 0)
										{
										}
										num = (short)1661534211;
										num2 = (int)((IntPtr)num);
										continue;
									}
									IL_139:
									num = (short)1720123397;
									num2 = (int)((IntPtr)num);
								}
								IL_200:;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							num = (short)2105606162;
							num2 = (int)((IntPtr)num);
							continue;
						case 33:
							this.theAFR.UndoDeembed();
							num = (short)1928527902;
							num2 = (int)((IntPtr)num);
							continue;
						case 34:
							if (this.theAFR.GetPltsFilesTobeDeembedded().Count == 0)
							{
								num = (short)1755316245;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						default:
							goto IL_227;
						}
						deembedPortsConfig = this.GetDeembedPortsConfig();
						flag2 = false;
						enumerator = deembedPortsConfig.GetEnumerator();
						num = (short)1743716384;
						num2 = (int)((IntPtr)num);
						continue;
						IL_227:
						if (this.theAFR.Worker != null)
						{
							num = (short)11534339;
							num2 = (int)((IntPtr)num);
							continue;
						}
						IL_24B:
						this.OutputError("Fixture characterization not done yet.");
						num = (short)1790574612;
						num2 = (int)((IntPtr)num);
						continue;
						IL_26D:
						this.theAFR.DoDeembed();
						num = (short)457965592;
						num2 = (int)((IntPtr)num);
						continue;
						IL_28F:
						num = (short)920584196;
						num2 = (int)((IntPtr)num);
					}
					IL_727:
					IL_729:
					IL_72B:
					IL_72D:
					IL_72F:
					goto IL_785;
					IL_731:
					break;
					IL_733:
					goto IL_785;
				}
				}
			}
			catch (Exception ex)
			{
				this.OutputError(ex.Message);
			}
			finally
			{
				base.Cursor = Cursors.Arrow;
				this.UpdateDataGridsBindingData();
				this.UpdateCmdUI_Button_Correction();
			}
			num = (short)311885824;
			try
			{
				this.theAFR.SetSystemZ0ToCalibrationReferenceZ0();
			}
			catch (Exception ex2)
			{
				this.OutputError(ex2.Message);
			}
			IL_785:
			num = (short)152109057;
			if (num == 0)
			{
			}
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x00114CE8 File Offset: 0x00112EE8
		private void UndoCorrection_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				base.Cursor = Cursors.Wait;
				List<DeembedPorts> deembedPortsConfig = this.GetDeembedPortsConfig();
				this.theAFR.DeembedPortsConfig = deembedPortsConfig.ToArray();
				this.theAFR.UndoDeembed();
			}
			catch (Exception ex)
			{
				this.OutputError(ex.Message);
			}
			finally
			{
				this.UpdateDataGridsBindingData();
				this.UpdateCmdUI_Button_Correction();
				base.Cursor = Cursors.Arrow;
			}
			try
			{
				IL_57:
				this.theAFR.Undo_SetSystemZ0ToCalibrationReferenceZ0();
			}
			catch (Exception ex2)
			{
				this.OutputError(ex2.Message);
			}
			short num = (short)560726016;
			num = (short)846133973;
			short num2 = num;
			num = (short)376634069;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_57;
			}
			num = (short)2053111809;
			if (num == 0)
			{
			}
			num = (short)59768832;
			if (num == 0)
			{
			}
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x00114DF4 File Offset: 0x00112FF4
		private List<DeembedPorts> GetDeembedPortsConfig()
		{
			short num = (short)600309376;
			short num2 = num;
			num = (short)225836672;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)2048327681;
				if (num == 0)
				{
				}
				num = (short)1297285120;
				if (num == 0)
				{
				}
				if (this.theAFR.DeembedFromWhere != DeembedFromWhereOption.PltsMeasurements)
				{
					return this.illusDeembed.GetDeembedPortsConfig();
				}
				num = (short)924975104;
				break;
			}
			return this.illusDeembedPLTS.GetDeembedPortsConfig();
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x00114E84 File Offset: 0x00113084
		private void Button_BrowseOtherCalSets_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)306053120;
			switch (num)
			{
			default:
			{
				num = (short)771031041;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_C1;
					case 2:
						goto IL_CB;
					case 3:
						if (this.theAFR.NumOfFixturePorts > 2)
						{
							num = (short)2111569920;
							num2 = (int)((IntPtr)num);
							continue;
						}
						base.Cursor = Cursors.Wait;
						num = (short)1284177922;
						num2 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_30A;
					}
					if (this.theAFR.thePna == null)
					{
						num = (short)1426915332;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						num = (short)1002176515;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_C1:
				num = (short)1579352064;
				return;
				IL_CB:
				try
				{
					for (;;)
					{
						WndBrowseCalSet wndBrowseCalSet = new WndBrowseCalSet(this.theAFR.thePna.GetNotAppliedCalSets());
						wndBrowseCalSet.Owner = Window.GetWindow(this);
						bool? flag = wndBrowseCalSet.ShowDialog();
						num = (short)1226702848;
						num2 = (int)((IntPtr)num);
						for (;;)
						{
							StringBuilder stringBuilder;
							DeembedCalSetItem[] selectedCalSets;
							switch (num2)
							{
							case 0:
								num = (short)1235550209;
								if (num == 0)
								{
								}
								if (flag.GetValueOrDefault())
								{
									num = (short)411500551;
									num2 = (int)((IntPtr)num);
									continue;
								}
								goto IL_170;
							case 1:
								goto IL_1F0;
							case 2:
								goto IL_2FB;
							case 3:
							case 6:
								num = (short)1011679242;
								num2 = (int)((IntPtr)num);
								continue;
							case 4:
								this.textboxOtherCalSets.Text = stringBuilder.ToString();
								this.theAFR.OtherCalSetsToBeDeembedded = selectedCalSets;
								num = (short)153813000;
								num2 = (int)((IntPtr)num);
								continue;
							case 5:
							case 9:
							{
								int num3;
								num3++;
								num = (short)499646467;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 7:
							{
								num = (short)1447140470;
								short num4 = num;
								num = (short)964467830;
								switch ((num4 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_1F0;
								default:
								{
									num = (short)453771264;
									if (num == 0)
									{
									}
									selectedCalSets = wndBrowseCalSet.GetSelectedCalSets();
									stringBuilder = new StringBuilder();
									int num3 = 0;
									num = (short)1656291334;
									num2 = (int)((IntPtr)num);
									continue;
								}
								}
								break;
							}
							case 8:
								goto IL_170;
							case 10:
							{
								int num3;
								if (num3 >= selectedCalSets.Length)
								{
									num = (short)794034180;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)65142795;
								num2 = (int)((IntPtr)num);
								continue;
							}
							case 11:
							{
								int num3;
								if (num3 == 0)
								{
									num = (short)359006209;
									num2 = (int)((IntPtr)num);
									continue;
								}
								stringBuilder.Append(string.Format("; {0}", selectedCalSets[num3].Name));
								num = (short)449183749;
								num2 = (int)((IntPtr)num);
								continue;
							}
							}
							break;
							IL_170:
							num = (short)1965817858;
							num2 = (int)((IntPtr)num);
							continue;
							IL_1F0:
							stringBuilder.Append(selectedCalSets[0].Name);
							num = (short)1364000777;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_2FB:;
				}
				finally
				{
					base.Cursor = Cursors.Arrow;
				}
				return;
				IL_30A:
				this.OutputError("No VNA connected.");
				return;
			}
			}
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x001151C4 File Offset: 0x001133C4
		private void ButtonBack_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)906842595;
			short num2 = num;
			num = (short)306467299;
			switch (num2 == num)
			{
			default:
				num = (short)1053491201;
				if (num == 0)
				{
				}
				num = (short)550240256;
				num = (short)568393728;
				if (num == 0)
				{
				}
				this.theWindow.ButtonBack_Click(sender, e);
				return;
			}
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x0011523C File Offset: 0x0011343C
		private void ButtonNext_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)822439329;
			short num2 = num;
			num = (short)1913154977;
			switch (num2 == num)
			{
			default:
				num = (short)824311808;
				if (num == 0)
				{
				}
				num = (short)1987248128;
				num = (short)1257439233;
				if (num == 0)
				{
				}
				this.theWindow.ButtonNext_Click(sender, e);
				return;
			}
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x001152B4 File Offset: 0x001134B4
		private void ButtonExit_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)896860686;
			short num2 = num;
			num = (short)668402190;
			switch (num2 == num)
			{
			default:
				num = (short)1391263745;
				if (num == 0)
				{
				}
				num = (short)1524957184;
				num = (short)1098579968;
				if (num == 0)
				{
				}
				this.theWindow.ButtonExit_Click(sender, e);
				return;
			}
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x0011532C File Offset: 0x0011352C
		private void Button_Help_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)1933901825;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.theAFR.RunningMode == RunningModeOption.OnPLTS)
					{
						num = (short)1873870849;
						if (num == 0)
						{
						}
						num = (short)1818034178;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 2:
				{
					num = (short)261038905;
					short num3 = num;
					num = (short)1894130489;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)948305920;
						if (num == 0)
						{
						}
						this.theWindow.Button_Help_Click(504);
						num = (short)178061315;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 3:
					goto IL_FA;
				case 4:
					goto IL_104;
				}
				if (this.theAFR.RunningMode == RunningModeOption.OnPNA)
				{
					num = (short)258867204;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)1419837440;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_FA:
			num = (short)676462592;
			return;
			IL_104:
			this.theWindow.Button_Help_Click(428);
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x00115450 File Offset: 0x00113650
		public void SaveUserPresetSettings()
		{
			short num;
			for (;;)
			{
				UserPresetRemoveFixture removeFixture = AFRUserPreset.Instance.RemoveFixture;
				num = (short)188416023;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool? isChecked;
					switch (num2)
					{
					case 0:
					{
						removeFixture.CorrectionMethod = PresetCorrectionMethod.PLTSMeas;
						bool flag = true;
						num = (short)1599733798;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						num = (short)916783133;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						UserPresetRemoveFixture userPresetRemoveFixture = removeFixture;
						isChecked = this.checkboxCompensatePwr.IsChecked;
						bool compensatePower;
						if (isChecked == null)
						{
							compensatePower = false;
						}
						else
						{
							isChecked = this.checkboxCompensatePwr.IsChecked;
							compensatePower = isChecked.Value;
						}
						userPresetRemoveFixture.CompensatePower = compensatePower;
						bool flag = true;
						num = (short)1950351376;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						return;
					case 4:
						if (isChecked != null)
						{
							num = (short)1473183765;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_184;
					case 5:
						goto IL_8E;
					case 6:
						goto IL_184;
					case 7:
					{
						bool flag;
						if (flag)
						{
							num = (short)2040725529;
							num2 = (int)((IntPtr)num);
							continue;
						}
						return;
					}
					case 8:
					{
						UserPresetRemoveFixture userPresetRemoveFixture2 = removeFixture;
						isChecked = this.checkboxDeembedOtherCalSets.IsChecked;
						bool applyToOtherCalset;
						if (isChecked == null)
						{
							applyToOtherCalset = false;
						}
						else
						{
							isChecked = this.checkboxDeembedOtherCalSets.IsChecked;
							applyToOtherCalset = isChecked.Value;
						}
						userPresetRemoveFixture2.ApplyToOtherCalset = applyToOtherCalset;
						bool flag = true;
						num = (short)1046806565;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						num = (short)796327938;
						num2 = (int)((IntPtr)num);
						continue;
					case 10:
						num = (short)483786765;
						num2 = (int)((IntPtr)num);
						continue;
					case 11:
						goto IL_6E4;
					case 12:
						num = (short)985137160;
						num2 = (int)((IntPtr)num);
						continue;
					case 13:
						if (removeFixture.CorrectionMethod != PresetCorrectionMethod.Calset)
						{
							num = (short)880214044;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8E;
					case 14:
					{
						UserPresetRemoveFixture userPresetRemoveFixture3 = removeFixture;
						isChecked = this.checkboxEnableExtrapolation.IsChecked;
						bool enableExtrapolation;
						if (isChecked == null)
						{
							enableExtrapolation = false;
						}
						else
						{
							isChecked = this.checkboxEnableExtrapolation.IsChecked;
							enableExtrapolation = isChecked.Value;
						}
						userPresetRemoveFixture3.EnableExtrapolation = enableExtrapolation;
						bool flag = true;
						num = (short)1645608990;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 15:
					{
						bool promptForCalset = removeFixture.PromptForCalset;
						isChecked = this.checkboxPromptNewCalSetName.IsChecked;
						if (!(promptForCalset == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)720568356;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_306;
					}
					case 16:
						goto IL_24C;
					case 17:
						if (removeFixture.CorrectionMethod != PresetCorrectionMethod.Channel)
						{
							num = (short)117833748;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_184;
					case 18:
						num = (short)1806172177;
						num2 = (int)((IntPtr)num);
						continue;
					case 19:
						if (isChecked != null)
						{
							num = (short)848298011;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_10B;
					case 20:
					{
						removeFixture.CorrectionMethod = PresetCorrectionMethod.Channel;
						bool flag = true;
						num = (short)2136866822;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 21:
						isChecked = this.radioButtonDeembedFromChannels.IsChecked;
						num = (short)820052002;
						num2 = (int)((IntPtr)num);
						continue;
					case 22:
					{
						bool applyToOtherCalset2 = removeFixture.ApplyToOtherCalset;
						isChecked = this.checkboxDeembedOtherCalSets.IsChecked;
						if (!(applyToOtherCalset2 == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)806879244;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_78;
					}
					case 23:
					{
						if (removeFixture == null)
						{
							num = (short)1968701443;
							num2 = (int)((IntPtr)num);
							continue;
						}
						bool flag = false;
						isChecked = this.radioButtonDeembedFromPLTSMeasurements.IsChecked;
						num = (short)1851457555;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 24:
						goto IL_306;
					case 25:
						AFRUserPreset.Instance.Flush();
						num = (short)283836427;
						num2 = (int)((IntPtr)num);
						continue;
					case 26:
						if (isChecked.Value)
						{
							num = (short)726007809;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_10B;
					case 27:
						isChecked = this.radioButtonDeembedFromPLTSMeasurements.IsChecked;
						num = (short)1832452122;
						num2 = (int)((IntPtr)num);
						continue;
					case 28:
					{
						removeFixture.CorrectionMethod = PresetCorrectionMethod.Calset;
						bool flag = true;
						num = (short)640876549;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 29:
						if (removeFixture.CorrectionMethod != PresetCorrectionMethod.PLTSMeas)
						{
							num = (short)281804800;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_10B;
					case 30:
						goto IL_DF;
					case 31:
					{
						bool compensatePower2 = removeFixture.CompensatePower;
						isChecked = this.checkboxCompensatePwr.IsChecked;
						if (!(compensatePower2 == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)674430985;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_24C;
					}
					case 32:
					{
						UserPresetRemoveFixture userPresetRemoveFixture4 = removeFixture;
						isChecked = this.checkboxPromptNewCalSetName.IsChecked;
						bool promptForCalset2;
						if (isChecked == null)
						{
							promptForCalset2 = false;
						}
						else
						{
							isChecked = this.checkboxPromptNewCalSetName.IsChecked;
							promptForCalset2 = isChecked.Value;
						}
						userPresetRemoveFixture4.PromptForCalset = promptForCalset2;
						bool flag = true;
						num = (short)1794768920;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 33:
						isChecked = this.radioButtonDeembedFromCalSets.IsChecked;
						num = (short)539885603;
						num2 = (int)((IntPtr)num);
						continue;
					case 34:
						if (isChecked.Value)
						{
							num = (short)1210253330;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_184;
					case 35:
						if (isChecked.Value)
						{
							num = (short)1875247114;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_8E;
					case 36:
						num = (short)342753312;
						num2 = (int)((IntPtr)num);
						continue;
					case 37:
						goto IL_78;
					case 38:
						goto IL_10B;
					case 39:
						num = (short)1226244110;
						num2 = (int)((IntPtr)num);
						continue;
					case 40:
					{
						bool enableExtrapolation2 = removeFixture.EnableExtrapolation;
						isChecked = this.checkboxEnableExtrapolation.IsChecked;
						if (!(enableExtrapolation2 == isChecked.GetValueOrDefault() & isChecked != null))
						{
							num = (short)622067751;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_DF;
					}
					case 41:
					{
						if (isChecked == null)
						{
							goto IL_8E;
						}
						num = (short)1256871263;
						short num3 = num;
						num = (short)1162761567;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_78;
						default:
							num = (short)1548746753;
							if (num == 0)
							{
							}
							num = (short)1589248000;
							if (num == 0)
							{
							}
							num = (short)1871183905;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					}
					break;
					IL_78:
					num = (short)1974534151;
					num2 = (int)((IntPtr)num);
					continue;
					IL_8E:
					num = (short)1915551784;
					num2 = (int)((IntPtr)num);
					continue;
					IL_DF:
					num = (short)44236831;
					num2 = (int)((IntPtr)num);
					continue;
					IL_10B:
					isChecked = this.radioButtonDeembedFromChannels.IsChecked;
					num = (short)64028676;
					num2 = (int)((IntPtr)num);
					continue;
					IL_184:
					isChecked = this.radioButtonDeembedFromCalSets.IsChecked;
					num = (short)2044985385;
					num2 = (int)((IntPtr)num);
					continue;
					IL_24C:
					num = (short)2113863695;
					num2 = (int)((IntPtr)num);
					continue;
					IL_306:
					num = (short)1973157910;
					num2 = (int)((IntPtr)num);
				}
			}
			return;
			IL_6E4:
			num = (short)78839808;
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x00115B4C File Offset: 0x00113D4C
		public void LoadUserPresetSettings()
		{
			short num = (short)700841984;
			int num2 = (int)((IntPtr)num);
			UserPresetRemoveFixture removeFixture;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_18E;
				case 1:
					goto IL_1F9;
				case 2:
					goto IL_20B;
				case 3:
					if (removeFixture.CorrectionMethod == PresetCorrectionMethod.Channel)
					{
						num = (short)965935110;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1679884298;
					num2 = (int)((IntPtr)num);
					continue;
				case 4:
					if (removeFixture == null)
					{
						num = (short)593756162;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)555417608;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
					return;
				case 6:
					goto IL_21D;
				case 7:
					return;
				case 8:
				{
					if (removeFixture.CorrectionMethod == PresetCorrectionMethod.PLTSMeas)
					{
						num = (short)806617089;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1410086909;
					short num3 = num;
					num = (short)1402550269;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)638255104;
						if (num == 0)
						{
						}
						num = (short)418578435;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 9:
					num = (short)1782448128;
					this.radioButtonDeembedFromCalSets.IsChecked = new bool?(true);
					this.checkboxEnableExtrapolation.IsChecked = new bool?(removeFixture.EnableExtrapolation);
					this.checkboxCompensatePwr.IsChecked = new bool?(removeFixture.CompensatePower);
					this.checkboxPromptNewCalSetName.IsChecked = new bool?(removeFixture.PromptForCalset);
					this.checkboxDeembedOtherCalSets.IsChecked = new bool?(removeFixture.ApplyToOtherCalset);
					num = (short)1207173125;
					num2 = (int)((IntPtr)num);
					continue;
				case 10:
					if (removeFixture.CorrectionMethod != PresetCorrectionMethod.Calset)
					{
						return;
					}
					break;
				default:
					goto IL_18E;
				}
				num = (short)791740425;
				num2 = (int)((IntPtr)num);
				continue;
				IL_18E:
				if (!base.IsInitialized)
				{
					num = (short)1859125255;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					removeFixture = AFRUserPreset.Instance.RemoveFixture;
					num = (short)1244921860;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_1F9:
			this.radioButtonDeembedFromPLTSMeasurements.IsChecked = new bool?(true);
			return;
			IL_20B:
			num = (short)1552089089;
			if (num == 0)
			{
			}
			return;
			IL_21D:
			this.radioButtonDeembedFromChannels.IsChecked = new bool?(true);
			this.checkboxEnableExtrapolation.IsChecked = new bool?(removeFixture.EnableExtrapolation);
			this.checkboxCompensatePwr.IsChecked = new bool?(removeFixture.CompensatePower);
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x00116240 File Offset: 0x00114440
		[DebuggerNonUserCode]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		void IStyleConnector.Connect(int connectionId, object target)
		{
			short num = (short)1075784472;
			short num2 = num;
			num = (short)1925393176;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)167051265;
				if (num == 0)
				{
				}
				num = (short)431685632;
				if (num == 0)
				{
				}
				num = (short)985726976;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 1:
						return;
					case 2:
						return;
					}
					num = (short)1768947712;
					switch (connectionId)
					{
					case 5:
						goto IL_F4;
					case 6:
					case 8:
						return;
					case 7:
						goto IL_123;
					case 9:
						((CheckBox)target).Checked += this.CheckBox_DeembeddingTargets_Checked;
						((CheckBox)target).Unchecked += this.CheckBox_DeembeddingTargets_Unchecked;
						num = (short)1842937857;
						num3 = (int)((IntPtr)num);
						break;
					default:
						num = (short)1906900994;
						num3 = (int)((IntPtr)num);
						break;
					}
				}
				IL_F4:
				((CheckBox)target).Checked += this.CheckBox_DeembeddingTargets_Checked;
				((CheckBox)target).Unchecked += this.CheckBox_DeembeddingTargets_Unchecked;
				return;
				IL_123:
				((CheckBox)target).Checked += this.CheckBox_DeembeddingTargets_Checked;
				((CheckBox)target).Unchecked += this.CheckBox_DeembeddingTargets_Unchecked;
				return;
			}
			}
		}

		// Token: 0x040007B2 RID: 1970
		private WizardWindow _window;

		// Token: 0x040007B3 RID: 1971
		private bool HasBeenSelectedOnce;

		// Token: 0x040007B4 RID: 1972
		private bool previousSettingsLoaded;

		// Token: 0x040007B5 RID: 1973
		private bool reenter_UpdateCmdUI;

		// Token: 0x040007B6 RID: 1974
		private List<DeembedPorts> _previousDeembeddingPortsMapping;

		// Token: 0x040007B7 RID: 1975
		private bool reenter_UpdateCmdUI_DeembeddingConfig;

		// Token: 0x040007B8 RID: 1976
		private bool reenter_UpdateCmdUI_Deembedding_DataGrids_and_AdvancedSettings;

		// Token: 0x040007B9 RID: 1977
		private bool reenter_UpdateCmdUI_Button_Correction;

		// Token: 0x040007BA RID: 1978
		private bool _ignoringUIEvents;
	}
}
