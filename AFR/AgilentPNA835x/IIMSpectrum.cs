using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000151 RID: 337
	[Guid("9918E46C-5B63-4A02-84DE-CAADFCE02AAD")]
	[TypeIdentifier]
	[CompilerGenerated]
	[ComImport]
	public interface IIMSpectrum
	{
		// Token: 0x060012AF RID: 4783
		void _VtblGap1_35();

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x060012B0 RID: 4784
		[DispId(19)]
		int DeviceInputPort { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x060012B1 RID: 4785
		[DispId(20)]
		int DeviceOutputPort { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
