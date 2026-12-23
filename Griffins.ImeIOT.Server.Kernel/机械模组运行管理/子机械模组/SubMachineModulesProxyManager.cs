using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 子机械模组代理管理对象
    /// </summary>
    internal static class SubMachineModulesProxyManager
    {
		/// <summary>
		/// 创建子机械模组插件定义管理代理对象
		/// </summary>
		/// <param name="processID">机械模组进程ID</param>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <param name="categoryID">分类ID</param>
		/// <returns>子机械模组插件定义管理代理对象</returns>
		public static ISubMachineModulesDefMng CreateSubMachineModulesMngProxy(string processID, SubMMModel subMMModel, out CategoryID categoryID)
        {
            var mmProcessSubMMInfo = getSubMMProcessMMInfo_RunTime(processID, subMMModel);
            var subMachineModulesMngProxy = new SubMachineModulesMngProxy(processID, mmProcessSubMMInfo);
            categoryID = subMachineModulesMngProxy.CategoryID;
            return subMachineModulesMngProxy;
        }

		/// <summary>
		/// 创建子机械模组对象命令执行管理代理对象
		/// </summary>
		/// <param name="processID">机械模组进程ID</param>
		/// <param name="subMMModel">子机械模组型号</param>		
		/// <returns>子机械模组对象命令执行管理代理对象</returns>
		public static ISubMachineModulesObjCmdExecutorMng CreateSubMachineModulesObjCmdExecutorMng(string processID, SubMMModel subMMModel)
		{
			var mmProcessSubMMInfo = getSubMMProcessMMInfo_RunTime(processID, subMMModel);
			var subMachineModulesObjCmdExecutorMngProxy = new SubMachineModulesObjCmdExecutorMngProxy(processID, mmProcessSubMMInfo);
			return subMachineModulesObjCmdExecutorMngProxy;
		}

		/// <summary>
		/// 创建子机械模组对象命令执行管理代理对象
		/// </summary>
		/// <param name="processID">机械模组进程ID</param>
		/// <param name="subMMModel">子机械模组型号</param>		
		/// <returns>子机械模组对象命令执行管理代理对象</returns>
		public static IInspectionCalibrationParamCollectObjMng CreateInspectionCalibrationParamCollectObjMng(string processID, SubMMModel subMMModel)
		{
			return null;
		}

		/// <summary>
		/// 获取子机械模组实现对象信息列表
		/// </summary>
		/// <param name="processID">机械模组进程ID</param>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <returns>子机械模组实现对象信息列表</returns>
		public static SubMMObjInfoList GetSubMMObjInfos(string processID, SubMMModel subMMModel)
		{
			return SubMachineModulesProxyCommand_Server.GetSubMMObjInfos(processID, subMMModel);
		}


		private static SubMMBaseInfo getSubMMProcessMMInfo_RunTime(string processID, SubMMModel subMMModel)
        {
            SubMMBaseInfo mmProcessMMInfo = ImeMMProcessDataBuffer_RunTime.GetMMProcessSubMMInfo(processID, subMMModel);
            if (mmProcessMMInfo == null)
                mmProcessMMInfo = new SubMMBaseInfo(subMMModel, string.Format($"子机械模组{subMMModel.ToString()}"));
            return mmProcessMMInfo;
        }
    }
}
