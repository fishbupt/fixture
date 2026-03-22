using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x020000A9 RID: 169
	[ComVisible(false)]
	public class GateInformation
	{
		// Token: 0x06000BC6 RID: 3014 RVA: 0x000BFA98 File Offset: 0x000BDC98
		public GateInformation()
		{
			this.gateIndex = 0;
			this.start = 0.0;
			this.stop = 0.0;
			this.bAll = false;
			this.bNotch = true;
			this.bGatingTimeSpecifiedInOneWay = false;
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x000BFAE8 File Offset: 0x000BDCE8
		public GateInformation(GateInformation other)
		{
			this.gateIndex = other.gateIndex;
			this.start = other.start;
			this.stop = other.stop;
			this.bAll = other.bAll;
			this.bNotch = other.bNotch;
			this.bGatingTimeSpecifiedInOneWay = other.bGatingTimeSpecifiedInOneWay;
		}

		// Token: 0x04000463 RID: 1123
		public int gateIndex;

		// Token: 0x04000464 RID: 1124
		public double start;

		// Token: 0x04000465 RID: 1125
		public double stop;

		// Token: 0x04000466 RID: 1126
		public bool bAll;

		// Token: 0x04000467 RID: 1127
		public bool bNotch;

		// Token: 0x04000468 RID: 1128
		public bool bGatingTimeSpecifiedInOneWay;
	}
}
