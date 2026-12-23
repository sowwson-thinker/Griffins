using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	internal class MachineModulesDefSvrCallBack : IMachineModulesDefSvrCallBack
	{
		private MMAlias mMAlias;
		public MachineModulesDefSvrCallBack(MMAlias mMAlias)
		{
			this.mMAlias = mMAlias;
		}
		///<summary>
		/// 机械模组型号
		/// </summary>
		MMNumber IMachineModulesDefSvrCallBack.MMNumber
		{
			get
			{
				return ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_MMes()?.Find(this.mMAlias)?.MMNumber ?? MMNumber.Unknown;
			}
		}
		/// <summary>
		/// 机械模组实例别名
		/// </summary>
		MMAlias IMachineModulesDefSvrCallBack.Alias
		{
			get
			{
				return this.mMAlias;
			}
		}
		/// <summary>
		/// 机械模组实例名称
		/// </summary>
		string IMachineModulesDefSvrCallBack.InstanceName
		{
			get
			{
				return ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_MMes()?.Find(this.mMAlias)?.InstanceName ?? string.Empty;
			}
		}

		/// <summary>
		/// 获取子机械模组实例名称
		/// </summary>
		/// <param name="innerAlias">子机械模组内部别名</param>
		/// <returns>子机械模组实例名称</returns>
		string IMachineModulesDefSvrCallBack.GetSubMMInstanceName(InnerAlias innerAlias)
		{
			SubMMAlias subMMAlias = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_MMes()?.Find(this.mMAlias)?.UsesSubMMs?.Find(innerAlias)?.SubMMAlias ?? SubMMAlias.Unknown;
			if (subMMAlias != SubMMAlias.Unknown)
			{
				return ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_SubMMes()?.Find(subMMAlias)?.InstanceName ?? string.Empty;
			}
			return string.Empty;
		}
	}
}
