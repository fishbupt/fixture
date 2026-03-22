using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x020000A3 RID: 163
	[ComVisible(false)]
	public enum TimeDomainWindowType
	{
		// Token: 0x0400044D RID: 1101
		Exponential,
		// Token: 0x0400044E RID: 1102
		Kaiser,
		// Token: 0x0400044F RID: 1103
		Gaussian,
		// Token: 0x04000450 RID: 1104
		Chebyshev,
		// Token: 0x04000451 RID: 1105
		Hanning,
		// Token: 0x04000452 RID: 1106
		Hamming,
		// Token: 0x04000453 RID: 1107
		Blackman
	}
}
