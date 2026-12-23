using Griffins.ImeIOT.Generic;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 设备控制指令执行代理
	/// </summary>
	internal static class DevControlCmdExecutorProxy
	{
		/// <summary>
		/// 以设备控制模块实例ID为键，设备控制指令执行接口为值的字典
		/// </summary>
		private static ConcurrentDictionary<string, IDevControlCmdExecutor> _devControlCmdExecutorDict = new ConcurrentDictionary<string, IDevControlCmdExecutor>();

		/// <summary>
		/// 位置变化事件
		/// </summary>
		public static event EventHandler<LogicAxisesPositionChangedEventArgs> PositionChanged;

		/// <summary>
		/// 初始化
		/// </summary>
		internal static void Init()
		{
			_devControlCmdExecutorDict.Clear();
			EletronicCfgData? eletronicCfgData = ImeConfigDataManager.EletronicCfgData;
			if (eletronicCfgData == null)
			{
				return;
			}
			if (eletronicCfgData.DevCtlModuleCfgInfos == null || eletronicCfgData.DevCtlModuleCfgInfos.Count == 0)
			{
				return;
			}
			foreach (DevCtlModuleCfgInfo devCtlModuleCfgInfo in eletronicCfgData.DevCtlModuleCfgInfos)
			{
				switch (devCtlModuleCfgInfo.DevControlModuleType)
				{
					case DevControlModuleType.VirtualRTOS:
						{
							IDevControlModuleMng virtualRTOSDevControlModuleMng = new VirtualRTOSDevControlModuleMng();
							IDevControlCmdExecutor devControlCmdExecutor = virtualRTOSDevControlModuleMng.CreateDevControlCmdExecutor();
							devControlCmdExecutor.PositionChanged += devControlCmdExecutor_PositionChanged;
							var callBack = new VirtualRTOSDevControlCmdExecutorCallBack();
							devControlCmdExecutor.Init(devCtlModuleCfgInfo.CfgInfo, callBack);
							_devControlCmdExecutorDict.TryAdd(devCtlModuleCfgInfo.DevCtlModuleInstID, devControlCmdExecutor);
						}
						break;
					case DevControlModuleType.RTOS:
						{
							IDevControlModuleMng rTOSDevControlModuleMng = new RTOSDevControlModuleMng();
							IDevControlCmdExecutor iDevControlCmdExecutor = rTOSDevControlModuleMng.CreateDevControlCmdExecutor();
							iDevControlCmdExecutor.PositionChanged += devControlCmdExecutor_PositionChanged;
							var callBack = new RTOSDevControlCmdExecutorCallBack();
							iDevControlCmdExecutor.Init(devCtlModuleCfgInfo.CfgInfo, callBack);
							_devControlCmdExecutorDict.TryAdd(devCtlModuleCfgInfo.DevCtlModuleInstID, iDevControlCmdExecutor);
						}
						break;
					case DevControlModuleType.SmartDevCtlModule:
						{
							IDevControlModuleMng smartDevCtlModuleDevControlModuleMng = new SmartDevCtlModuleDevControlModuleMng();
							IDevControlCmdExecutor iDevControlCmdExecutor = smartDevCtlModuleDevControlModuleMng.CreateDevControlCmdExecutor();
							iDevControlCmdExecutor.PositionChanged += devControlCmdExecutor_PositionChanged;
							var callBack = new SmartDevCtlModuleCmdExecutorCallBack();
							iDevControlCmdExecutor.Init(devCtlModuleCfgInfo.CfgInfo, callBack);
							_devControlCmdExecutorDict.TryAdd(devCtlModuleCfgInfo.DevCtlModuleInstID, iDevControlCmdExecutor);
						}
						break;
				}
			}
		}

		/// <summary>
		///	释放 
		/// </summary>
		internal static void Dispose()
		{
			foreach (IDevControlCmdExecutor iDevControlCmdExecutor in _devControlCmdExecutorDict.Values)
			{
				iDevControlCmdExecutor.PositionChanged -= devControlCmdExecutor_PositionChanged;
				if (iDevControlCmdExecutor is IDisposable iDisposable)
				{
					iDisposable.Dispose();
				}
			}
			_devControlCmdExecutorDict.Clear();
		}

		private static void devControlCmdExecutor_PositionChanged(object sender, LogicAxisesPositionChangedEventArgs e)
		{
			TrajectoryCollisionCheckersMng.ReportPosition(e.NewPosition);
			PositionChanged?.Invoke(sender, e);
		}

		/// <summary>
		/// 执行设备控制指令
		/// </summary>
		/// <param name="subMMAlias">执行指令的子机械模组实例别名</param>
		/// <param name="devCtlModuleInstID">设备控制模块实例ID</param>
		/// <param name="cmdID">指令ID</param>
		/// <param name="cmdParam">指令参数</param>
		/// <param name="maxWaitTime">最长等待时间(单位毫秒)</param>
		/// <returns>指令响应</returns>
		public static DevControlCmd_Response_Base ExecDevCtlCmd(SubMMAlias subMMAlias, string devCtlModuleInstID, string cmdID, DevControlCmd_Param_Base cmdParam, int maxWaitTime)
		{
			if (!_devControlCmdExecutorDict.TryGetValue(devCtlModuleInstID, out IDevControlCmdExecutor iDevControlCmdExecutor))
				throw new Exception($"未找到设备控制模块实例ID{devCtlModuleInstID}的实例信息");
			IDevControlCmdCheckCollision iDevControlCmdCheckCollision= iDevControlCmdExecutor.CreateDevControlCmdCollision(cmdID, cmdParam);
			//如果运行轨迹存在碰撞，则会等待其他部件移动到安全位置或者超时抛异常
			TrajectoryCollisionCheckersMng.TrajectoryCollisionCheck(subMMAlias, iDevControlCmdCheckCollision, maxWaitTime);
			IDevControlCmdBase iDevControlCmdBase = iDevControlCmdExecutor.CreateDevControlCmd(cmdID, cmdParam);
			return iDevControlCmdBase.ExecCmd();
		}

		/// <summary>
		/// 执行设备调试指令
		/// </summary>
		/// <param name="devCtlModuleInstID">设备控制模块实例ID</param>
		/// <param name="cmdID">命令ID</param>
		/// <param name="cmdParam">命令参数</param>
		/// <param name="maxWaitTime">最长等待时间(单位毫秒)</param>
		/// <returns>命令响应</returns>
		public static GFBaseTypeParamValueList ExecDevDebugCmd(string devCtlModuleInstID, string cmdID, GFBaseTypeParamValueList cmdParam, int maxWaitTime)
		{
			if (!_devControlCmdExecutorDict.TryGetValue(devCtlModuleInstID, out IDevControlCmdExecutor iDevControlCmdExecutor))
				throw new Exception($"未找到设备控制模块实例ID{devCtlModuleInstID}的实例信息");
			IDevDebugCmd iDevDebugCmd = iDevControlCmdExecutor.CreateDevDebugCmd(cmdID, cmdParam);
			IDevDebugCmdCheckCollision iDevDebugCmdCheckCollision = iDevControlCmdExecutor.CreateDevDebugCmdCheckCollision(cmdID, cmdParam);
			//如果运行轨迹存在碰撞，则会等待其他部件移动到安全位置或者超时抛异常
			TrajectoryCollisionCheckersMng.TrajectoryCollisionCheck(iDevDebugCmdCheckCollision, maxWaitTime);
			GFBaseTypeParamValueList gFBaseTypeParamValueList = iDevDebugCmd.ExecCmd();
			return gFBaseTypeParamValueList;
		}
	}
}
