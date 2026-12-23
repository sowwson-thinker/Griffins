using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 设备工作状态扩展类
	/// </summary>
	public static class ImeWorkStatusExtensions
	{
		/// <summary>
		/// 根据老的工作状态，确定设置新的工作状态后的当前工作状态
		/// </summary>
		/// <param name="oldWorkStatus">老的工作状态</param>
		/// <param name="newWorkStatus">新的工作状态</param>
		/// <returns>当前工作状态</returns>
		public static ImeWorkStatus GetCurSetWorkStatus(this ImeWorkStatus oldWorkStatus, ImeWorkStatus newWorkStatus)
		{
			switch (oldWorkStatus)
			{
				case ImeWorkStatus.Unknown:
					return newWorkStatus;
				case ImeWorkStatus.Creating:
					return newWorkStatus;
				case ImeWorkStatus.Initing:
					return newWorkStatus;
				case ImeWorkStatus.Working:
					return newWorkStatus;
				case ImeWorkStatus.Stoping:
					return newWorkStatus;
				case ImeWorkStatus.Stop:
					if (newWorkStatus == ImeWorkStatus.Pause) //在停止状态，不可设置为暂停状态
						return ImeWorkStatus.Stop;
					else if (newWorkStatus == ImeWorkStatus.Stoping) //在停止状态，不可设置为正在停止状态
						return ImeWorkStatus.Stop;
					else
						return newWorkStatus;
				case ImeWorkStatus.Pause:
					return newWorkStatus;
				case ImeWorkStatus.Fail:
					return newWorkStatus;
				default:
					return newWorkStatus;
			}
		}
	}
}
