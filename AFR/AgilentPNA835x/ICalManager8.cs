using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000131 RID: 305
	[Guid("56A5FEA0-088E-41D6-B769-0A27085B7C8C")]
	[CompilerGenerated]
	[TypeIdentifier]
	[ComImport]
	public interface ICalManager8 : ICalManager7
	{
		// Token: 0x06001258 RID: 4696
		void _VtblGap1_1();

		// Token: 0x06001259 RID: 4697
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteCalSet([MarshalAs(UnmanagedType.BStr)] [In] string calsetGUID);

		// Token: 0x0600125A RID: 4698
		void _VtblGap2_17();

		// Token: 0x0600125B RID: 4699
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deembed([MarshalAs(UnmanagedType.BStr)] [In] string baseCsetName, [MarshalAs(UnmanagedType.BStr)] [In] string destCsetName, [MarshalAs(UnmanagedType.BStr)] [In] string s2pFileName, [In] int portNumber, [In] bool bCompensatePwr, [In] bool bExtrapolate);
	}
}
