using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	internal class SubMachineModulesDefSvrCallBack : ISubMachineModulesDefSvrCallBack
	{
		private SubMMAlias subMMAlias;
		public SubMachineModulesDefSvrCallBack(SubMMAlias subMMAlias)
		{
			this.subMMAlias = subMMAlias;
		}
		///<summary>
		/// 子机械模组型号
		/// </summary>
		SubMMModel ISubMachineModulesDefSvrCallBack.SubMMModel
		{
			get
			{
				return ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_SubMMes()?.Find(this.subMMAlias)?.SubMMModel ?? SubMMModel.Unknown;
			}
		}
		/// <summary>
		/// 子机械模组实例别名
		/// </summary>
		SubMMAlias ISubMachineModulesDefSvrCallBack.Alias
		{
			get
			{
				return this.subMMAlias;
			}
		}
		/// <summary>
		/// 子机械模组实例名称
		/// </summary>
		string ISubMachineModulesDefSvrCallBack.InstanceName
		{
			get
			{
				return ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_SubMMes()?.Find(this.subMMAlias)?.InstanceName ?? string.Empty;
			}
		}
	}
}
