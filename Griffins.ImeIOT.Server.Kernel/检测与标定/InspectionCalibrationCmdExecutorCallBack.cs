using Griffins.ImeIOT.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	internal class InspectionCalibrationCmdExecutorCallBack : IInspectionCalibrationCmdExecutorCallBack
	{
		private SubMMModel subMMModel;

		private SubMMAlias alias;

		private string instanceName;
		public InspectionCalibrationCmdExecutorCallBack(SubMMModel subMMModel, SubMMAlias subMMAlias, string instanceName) 
		{
			this.subMMModel = subMMModel;
			this.alias = subMMAlias;
			this.instanceName = instanceName;
		}

		///<summary>
		/// 子机械模组型号
		/// </summary>
		SubMMModel IInspectionCalibrationCmdExecutorCallBack.SubMMModel
		{
			get { return this.subMMModel; }
		}
		/// <summary>
		/// 子机械模组实例别名
		/// </summary>
		SubMMAlias IInspectionCalibrationCmdExecutorCallBack.Alias
		{
			get { return this.alias; }
		}
		/// <summary>
		/// 子机械模组实例名称
		/// </summary>
		string IInspectionCalibrationCmdExecutorCallBack.InstanceName
		{
			get { return this.instanceName; }
		}

		/// <summary>
		/// 服务端通知客户端服务端弹出一个指定检测标定控制面板窗口，方法执行时先阻塞服务端程序流程的执行，直到收到客户端窗口关闭消息才返回。
		/// </summary>
		/// <param name="viewID">控制面板界面ID</param>
		/// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
		/// <param name="cancellationToken">取消Token</param>
		void IInspectionCalibrationCmdExecutorCallBack.ShowInspCalibControlPanel(string viewID, int maxWaitingTime, CancellationToken cancellationToken = default)
		{
			ClientShowDlgManager.ShowControlPanel_SubMM(viewID, this.subMMModel, this.alias, this.instanceName, true, maxWaitingTime, cancellationToken);
		}
		/// <summary>
		/// 服务端通知客户端服务端弹出一个指定检测标定控制面板窗口，方法执行时直接发送到客户端，不会阻塞。
		/// </summary>
		/// <param name="viewID">控制面板界面ID</param>
		void IInspectionCalibrationCmdExecutorCallBack.ShowInspCalibControlPanelAsync(string viewID)
		{
			ClientShowDlgManager.ShowControlPanel_SubMMAsync(viewID, this.subMMModel, this.alias, this.instanceName, true);
		}

		/// <summary>
		/// 执行设备控制指令
		/// </summary>
		/// <param name="devCtlModuleInstID">设备控制模块实例ID</param>
		/// <param name="cmdID">指令ID</param>
		/// <param name="cmdParam">指令参数</param>
		/// <param name="maxWaitTime">最长等待时间(单位毫秒)</param>
		/// <returns>指令响应</returns>
		DevControlCmd_Response_Base IInspectionCalibrationCmdExecutorCallBack.ExecDevCtlCmd(string devCtlModuleInstID, string cmdID, DevControlCmd_Param_Base cmdParam, int maxWaitTime) 
		{
			return DevControlCmdExecutorProxy.ExecDevCtlCmd(this.alias, devCtlModuleInstID, cmdID, cmdParam, maxWaitTime);
		}
	}
}
