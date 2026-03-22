using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace AFR.UI
{
	// Token: 0x020000F2 RID: 242
	[ComVisible(false)]
	public class DeembedCalSetItem : INotifyPropertyChanged
	{
		// Token: 0x14000023 RID: 35
		// (add) Token: 0x0600107E RID: 4222 RVA: 0x001169D4 File Offset: 0x00114BD4
		// (remove) Token: 0x0600107F RID: 4223 RVA: 0x00116AB0 File Offset: 0x00114CB0
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				short num = (short)455301747;
				short num2 = num;
				num = (short)1247369843;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)281149441;
					if (num == 0)
					{
					}
					num = (short)1589903360;
					if (num != 0)
					{
					}
					for (;;)
					{
						PropertyChangedEventHandler propertyChangedEventHandler = this.PropertyChanged;
						num = (short)1841758208;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							switch (num3)
							{
							case 0:
								goto IL_75;
							case 1:
								return;
							case 2:
								if (propertyChangedEventHandler == propertyChangedEventHandler2)
								{
									num = (short)1280770048;
									num = (short)879755265;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_75;
							}
							break;
							IL_75:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, value2, propertyChangedEventHandler2);
							num = (short)1882062850;
							num3 = (int)((IntPtr)num);
						}
					}
					break;
				}
			}
			[CompilerGenerated]
			remove
			{
				short num = (short)684627711;
				short num2 = num;
				num = (short)74946303;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)721944577;
					if (num == 0)
					{
					}
					num = (short)1737490432;
					if (num != 0)
					{
					}
					for (;;)
					{
						PropertyChangedEventHandler propertyChangedEventHandler = this.PropertyChanged;
						num = (short)684523520;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							switch (num3)
							{
							case 0:
								goto IL_75;
							case 1:
								return;
							case 2:
								if (propertyChangedEventHandler == propertyChangedEventHandler2)
								{
									num = (short)22216704;
									num = (short)981663745;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_75;
							}
							break;
							IL_75:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, value2, propertyChangedEventHandler2);
							num = (short)715980802;
							num3 = (int)((IntPtr)num);
						}
					}
					break;
				}
			}
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00116B8C File Offset: 0x00114D8C
		protected void NotifyPropertyChanged(string info)
		{
			short num = (short)2062440315;
			short num2 = num;
			num = (short)1515345787;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			case 1:
				break;
			default:
				num = (short)251592704;
				break;
			}
			num = (short)713621504;
			if (num == 0)
			{
			}
			num = (short)686882816;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 1:
					return;
				case 2:
					this.PropertyChanged(this, new PropertyChangedEventArgs(info));
					num = (short)1391525889;
					num3 = (int)((IntPtr)num);
					continue;
				}
				num = (short)762576897;
				if (num == 0)
				{
				}
				if (this.PropertyChanged == null)
				{
					break;
				}
				num = (short)1178402818;
				num3 = (int)((IntPtr)num);
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x00116C5C File Offset: 0x00114E5C
		// (set) Token: 0x06001082 RID: 4226 RVA: 0x00116CCC File Offset: 0x00114ECC
		public string Name
		{
			get
			{
				short num = (short)715390977;
				if (num == 0)
				{
				}
				num = (short)269792136;
				short num2 = num;
				num = (short)1422635912;
				switch (num2 == num)
				{
				default:
					num = (short)179634176;
					num = (short)39059456;
					if (num == 0)
					{
					}
					return this._name;
				}
			}
			set
			{
				short num = (short)505376537;
				short num2 = num;
				num = (short)277770009;
				switch (num2 == num)
				{
				default:
					num = (short)1721761792;
					if (num == 0)
					{
					}
					num = (short)340197376;
					num = (short)2142371841;
					if (num == 0)
					{
					}
					this._name = value;
					this.NotifyPropertyChanged("Name");
					return;
				}
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x00116D48 File Offset: 0x00114F48
		// (set) Token: 0x06001084 RID: 4228 RVA: 0x00116DB8 File Offset: 0x00114FB8
		public string NewName
		{
			get
			{
				short num = (short)70825110;
				short num2 = num;
				num = (short)1119532182;
				switch (num2 == num)
				{
				default:
					num = (short)1570701313;
					if (num == 0)
					{
					}
					num = (short)578093056;
					num = (short)912654336;
					if (num == 0)
					{
					}
					return this._newName;
				}
			}
			set
			{
				short num = (short)2062811136;
				num = (short)1867719329;
				short num2 = num;
				num = (short)295641761;
				switch (num2 == num)
				{
				default:
					num = (short)85065729;
					if (num == 0)
					{
					}
					num = (short)653721600;
					if (num == 0)
					{
					}
					this._newName = value;
					this.NotifyPropertyChanged("NewName");
					return;
				}
			}
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x00116E34 File Offset: 0x00115034
		public void AddChannelApplied(int chan)
		{
			short num = (short)976027649;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_D5;
				case 2:
					break;
				case 3:
					num = (short)1641086976;
					if (!this._channelsApplied.Contains(chan))
					{
						num = (short)1016528901;
						num2 = (int)((IntPtr)num);
						continue;
					}
					return;
				case 4:
					this._channelsApplied = new List<int>();
					num = (short)660668418;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
				{
					num = (short)795278451;
					short num3 = num;
					num = (short)297139315;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)514785280;
						if (num == 0)
						{
						}
						this._channelsApplied.Add(chan);
						num = (short)2126381056;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				default:
					goto IL_D5;
				}
				IL_C2:
				num = (short)2041577475;
				num2 = (int)((IntPtr)num);
				continue;
				IL_D5:
				if (this._channelsApplied != null)
				{
					goto IL_C2;
				}
				num = (short)1664548865;
				if (num == 0)
				{
				}
				num = (short)1025048580;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x00116F60 File Offset: 0x00115160
		public int[] GetChannelsApplied()
		{
			short num = (short)104857600;
			if (this._channelsApplied == null)
			{
				for (;;)
				{
					num = (short)1841187171;
					short num2 = num;
					num = (short)1064192355;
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
				num = (short)2122514433;
				if (num == 0)
				{
				}
				num = (short)1116930048;
				if (num == 0)
				{
				}
				return new int[0];
			}
			return this._channelsApplied.ToArray();
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x00116FE4 File Offset: 0x001151E4
		// (set) Token: 0x06001088 RID: 4232 RVA: 0x00117240 File Offset: 0x00115440
		public string ChannelsAppliedString
		{
			get
			{
				short num = (short)1232797696;
				switch (num)
				{
				default:
				{
					num = (short)808910849;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							string text = string.Empty;
							int count = this._channelsApplied.Count;
							int num3 = 0;
							num = (short)283443206;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 1:
							goto IL_1AB;
						case 2:
						case 11:
						{
							int num3;
							num3++;
							num = (short)1862795269;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 3:
							num = (short)114950153;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
						{
							num = (short)394547873;
							short num4 = num;
							num = (short)1782796961;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_79;
							}
							goto Block_3;
						}
						case 5:
						case 6:
							num = (short)290258954;
							num2 = (int)((IntPtr)num);
							continue;
						case 7:
						{
							int num5;
							string text = num5.ToString();
							num = (short)283115522;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 8:
						{
							int num3;
							if (num3 == 0)
							{
								num = (short)588775431;
								num2 = (int)((IntPtr)num);
								continue;
							}
							int num5;
							string text = text + "," + num5.ToString();
							num = (short)1093468171;
							num2 = (int)((IntPtr)num);
							continue;
						}
						case 9:
							if (this._channelsApplied != null)
							{
								num = (short)269746176;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_246;
						case 10:
						{
							num = (short)1727987712;
							int count;
							int num3;
							if (num3 < count)
							{
								num = (short)1068433409;
								if (num == 0)
								{
								}
								int num5 = this._channelsApplied[num3];
								num = (short)381353992;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 12:
						{
							string text;
							this._channelsAppliedString = text;
							num = (short)1702690820;
							num2 = (int)((IntPtr)num);
							continue;
						}
						default:
							goto IL_1AB;
						}
						IL_79:
						num = (short)276627468;
						num2 = (int)((IntPtr)num);
						continue;
						IL_1AB:
						if (!string.IsNullOrWhiteSpace(this._channelsAppliedString))
						{
							goto IL_246;
						}
						num = (short)2137260035;
						num2 = (int)((IntPtr)num);
					}
					Block_3:
					num = (short)1069416448;
					if (num == 0)
					{
					}
					IL_246:
					return this._channelsAppliedString;
				}
				}
			}
			set
			{
				short num = (short)1765539840;
				num = (short)993425183;
				short num2 = num;
				num = (short)1234401055;
				switch (num2 == num)
				{
				default:
					num = (short)43188224;
					if (num == 0)
					{
					}
					num = (short)983433217;
					if (num == 0)
					{
					}
					this._channelsAppliedString = value;
					this.NotifyPropertyChanged("ChannelsAppliedString");
					return;
				}
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x001172BC File Offset: 0x001154BC
		// (set) Token: 0x0600108A RID: 4234 RVA: 0x0011732C File Offset: 0x0011552C
		public int[] Ports
		{
			[CompilerGenerated]
			get
			{
				short num = (short)321323008;
				num = (short)1709507264;
				short num2 = num;
				num = (short)1754661568;
				switch (num2 == num)
				{
				default:
					num = (short)936771585;
					if (num == 0)
					{
					}
					num = (short)1994915840;
					if (num == 0)
					{
					}
					return this.<Ports>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)82640896;
				num = (short)216279278;
				short num2 = num;
				num = (short)153233646;
				switch (num2 == num)
				{
				default:
					num = (short)1855193089;
					if (num == 0)
					{
					}
					num = (short)1031208960;
					if (num == 0)
					{
					}
					this.<Ports>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x0011739C File Offset: 0x0011559C
		// (set) Token: 0x0600108C RID: 4236 RVA: 0x001175EC File Offset: 0x001157EC
		public string CalTypePorts
		{
			get
			{
				short num = (short)1421737985;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						num = (short)847446016;
						num = (short)846397441;
						if (num == 0)
						{
						}
						int num3 = this.Ports.Length;
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append(string.Format("{0}P/", num3));
						int num4 = 0;
						num = (short)57802758;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 1:
						goto IL_174;
					case 2:
					case 11:
					{
						int num4;
						num4++;
						num = (short)943194117;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						break;
					case 4:
					{
						num = (short)1289344126;
						short num5 = num;
						num = (short)2072827006;
						switch ((num5 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_161;
						}
						goto Block_4;
					}
					case 5:
					case 6:
						num = (short)737804298;
						num2 = (int)((IntPtr)num);
						continue;
					case 7:
					{
						StringBuilder stringBuilder;
						stringBuilder.Append(this.Ports[0]);
						num = (short)1666908162;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 8:
					{
						int num4;
						if (num4 == 0)
						{
							num = (short)951123975;
							num2 = (int)((IntPtr)num);
							continue;
						}
						StringBuilder stringBuilder;
						stringBuilder.Append(string.Format("-{0}", this.Ports[num4]));
						num = (short)1228406795;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 9:
						if (this.Ports != null)
						{
							num = (short)1711079424;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_23A;
					case 10:
					{
						int num3;
						int num4;
						if (num4 >= num3)
						{
							num = (short)1609039884;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)542638088;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 12:
					{
						StringBuilder stringBuilder;
						this._calTypePorts = stringBuilder.ToString();
						num = (short)468123652;
						num2 = (int)((IntPtr)num);
						continue;
					}
					default:
						goto IL_174;
					}
					IL_161:
					num = (short)1096089609;
					num2 = (int)((IntPtr)num);
					continue;
					IL_174:
					if (!string.IsNullOrWhiteSpace(this._calTypePorts))
					{
						goto IL_23A;
					}
					num = (short)828047363;
					num2 = (int)((IntPtr)num);
				}
				Block_4:
				num = (short)1937244160;
				if (num == 0)
				{
				}
				IL_23A:
				return this._calTypePorts;
			}
			set
			{
				short num = (short)2087714816;
				num = (short)230373138;
				short num2 = num;
				num = (short)1708078866;
				switch (num2 == num)
				{
				default:
					num = (short)1718091777;
					if (num == 0)
					{
					}
					num = (short)1100742656;
					if (num == 0)
					{
					}
					this._calTypePorts = value;
					this.NotifyPropertyChanged("CalTypePorts");
					return;
				}
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x00117668 File Offset: 0x00115868
		// (set) Token: 0x0600108E RID: 4238 RVA: 0x001176D8 File Offset: 0x001158D8
		public bool Selected
		{
			get
			{
				short num = (short)709885952;
				num = (short)1893284557;
				short num2 = num;
				num = (short)458373837;
				switch (num2 == num)
				{
				default:
					num = (short)1496317952;
					if (num == 0)
					{
					}
					num = (short)649658369;
					if (num == 0)
					{
					}
					return this._selected;
				}
			}
			set
			{
				short num = (short)118620160;
				num = (short)238110654;
				short num2 = num;
				num = (short)1972193214;
				switch (num2 == num)
				{
				default:
					num = (short)194641921;
					if (num == 0)
					{
					}
					num = (short)1995374592;
					if (num == 0)
					{
					}
					this._selected = value;
					this.NotifyPropertyChanged("Selected");
					return;
				}
			}
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x00117754 File Offset: 0x00115954
		public DeembedCalSetItem DeepClone()
		{
			short num = (short)789118976;
			num = (short)1882122328;
			short num2 = num;
			num = (short)1253304408;
			switch (num2 == num)
			{
			default:
				num = (short)2106589185;
				if (num == 0)
				{
				}
				num = (short)329056256;
				if (num == 0)
				{
				}
				return new DeembedCalSetItem
				{
					_name = this._name,
					_newName = this._newName,
					_calTypePorts = this._calTypePorts,
					_selected = this._selected
				};
			}
		}

		// Token: 0x040007D7 RID: 2007
		private string _name = string.Empty;

		// Token: 0x040007D8 RID: 2008
		private string _newName = string.Empty;

		// Token: 0x040007D9 RID: 2009
		private List<int> _channelsApplied;

		// Token: 0x040007DA RID: 2010
		public string _channelsAppliedString = string.Empty;

		// Token: 0x040007DC RID: 2012
		private string _calTypePorts = string.Empty;

		// Token: 0x040007DD RID: 2013
		private bool _selected;
	}
}
