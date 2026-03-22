using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200015E RID: 350
	[CompilerGenerated]
	[Guid("D3C96BEE-781B-11D2-BA62-0060B0EB18C8")]
	[TypeIdentifier]
	[ComImport]
	public interface IScpiStringParser
	{
		// Token: 0x060012E6 RID: 4838
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Parse([MarshalAs(UnmanagedType.BStr)] [In] string SCPI_Command);
	}
}
