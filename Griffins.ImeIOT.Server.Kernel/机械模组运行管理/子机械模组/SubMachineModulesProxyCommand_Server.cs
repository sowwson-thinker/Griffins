using GF_Gereric;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 子机械模组代理通讯命令【服务端】
    /// </summary>
    internal static class SubMachineModulesProxyCommand_Server
    {
        public static bool IsMe(string funcCategoryID)
        {
            return string.Compare(funcCategoryID, CommCmd_SubMM.FuncCategoryID, true) == 0;
        }

        #region  【客户端→服务端】

        /// <summary>
        /// 【客户端→服务端】执行普通命令
        /// </summary>
        /// <param name="functionID">功能标识（大小写无关的字符串，去前后空字符，最长32个字符）</param>
        /// <param name="cmdInfo">命令内容（XML的字符串表示，结构和命令ID相关联）</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>执行结果（JSON的字符串表示，结构和命令ID相关联）</returns>
        public static string ExecNormalCommand(string functionID, string cmdInfo, int maxWaitingTime)
        {
            switch (functionID)
            {
                case CommCmd_SubMM.FuncID_SubMMCmdExec_GenNormalEvent:
                    return subMMCmdExec_GenNormalEvent(cmdInfo);
                case CommCmd_SubMM.FuncID_SubMMCmdExec_CabilityEvent:
                    return subMMCmdExec_CabilityEvent(cmdInfo);
                case CommCmd_SubMM.FuncID_SubMMCmdExec_AlarmEvent:
                    return subMMCmdExec_AlarmEvent(cmdInfo);
                case CommCmd_SubMM.FuncID_SubMMCmdExec_UIDataObjPropValChangedEvent:
                    return subMMCmdExec_UIDataObjPropValChangedEvent(cmdInfo);
                case CommCmd_SubMM.FuncID_SubMMCmdExec_ExecSubMMMethod:
                    return subMMCmdExec_ExecSubMMMethod(cmdInfo);
                default:
                    throw new Exception("不认识的子机械模组代理通讯命令");
            }
        }


        /// <summary>
        /// 【客户端→服务端】执行大数据参数命令
        /// </summary>
        /// <param name="functionID">功能ID</param>
        /// <param name="cmdInfo">功能参数</param>
        /// <param name="bigData">大数据</param>
        /// <param name="responseData">功能执行返回值，一般是JSON表示的一个结构数据</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>大数据返回结果</returns>
        public static byte[] ExecBigDataCommand(string functionID, string cmdInfo, byte[] bigData, out string responseData, int maxWaitingTime)
        {
            switch (functionID)
            {
                case CommCmd_SubMM.FuncID_SubMMCmdExec_GetFactoryCfgInfo:
                    return subMMCmdExec_GetFactoryCfgInfo(cmdInfo, bigData, out responseData);
                case CommCmd_SubMM.FuncID_SubMMCmdExec_WritePFCfgInfo:
                    return subMMCmdExec_WritePFCfgInfo(cmdInfo, bigData, out responseData);
                default:
                    throw new Exception("不认识的子机械模组代理通讯命令");
            }
        }

        #endregion

        #region  【服务端→客户端】

        #region  获取子机械模组分类ID

        /// <summary>
        ///  获取子机械模组分类ID
        /// </summary>
        /// <param name="processID">zi机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组型号</param>
        /// <returns>分类ID</returns>
        public static CategoryID GetSubMMCategoryID(string processID, SubMMModel subMMModel)
        {
            var param = new CommCmd_SubMM.GetSubMMCategoryID_Param()
            {
                SubMMModel = subMMModel,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.GetSubMMCategoryID_Param, CommCmd_SubMM.GetSubMMCategoryID_Response>(processID, CommCmd_MM.FuncID_GetMMCategoryID, param);
            return response.CategoryID;
        }

        #endregion

        #region  子机械模组能力定义接口

        /// <summary>
        ///  获取子机械模组的能力事件列表
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组型号</param>
        /// <returns>子机械模组的能力事件列表</returns>
        public static ImeCompEventDefInfoList GetImeCabilityEventes(string processID, SubMMModel subMMModel)
        {
            var param = new CommCmd_SubMM.GetImeCabilityEventes_Param()
            {
                SubMMModel = subMMModel,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.GetImeCabilityEventes_Param, CommCmd_SubMM.GetImeCabilityEventes_Response>(processID, CommCmd_SubMM.FuncID_GetImeCabilityEventes, param);
            return response.Data;
        }

        /// <summary>
        /// 获取子机械模组的能力方法列表
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组型号</param>
        /// <returns>子机械模组的能力方法列表</returns>
        public static ImeCompMethodDefInfoList GetSubMMCabilityMethods(string processID, SubMMModel subMMModel)
        {
            var param = new CommCmd_SubMM.GetSubMMCabilityMethods_Param()
            {
                SubMMModel = subMMModel,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.GetSubMMCabilityMethods_Param, CommCmd_SubMM.GetSubMMCabilityMethods_Response>(processID, CommCmd_SubMM.FuncID_GetSubMMCabilityMethods, param);
            return response.Data;
        }

        /// <summary>
        /// 获取子机械模组界面数据对象属性定义信息列表
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组型号</param>
        /// <returns>子机械模组界面数据对象属性定义信息列表</returns>
        public static ImeCompPropDefInfoList GetUIDataObjProps(string processID, SubMMModel subMMModel)
        {
            var param = new CommCmd_SubMM.GetUIDataObjProps_Param()
            {
                SubMMModel = subMMModel,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.GetUIDataObjProps_Param, CommCmd_SubMM.GetUIDataObjProps_Response>(processID, CommCmd_SubMM.FuncID_GetUIDataObjProps, param);
            return response.Data;
        }

        /// <summary>
        /// 获取子机械模组界面数据对象命令定义信息列表
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组型号</param>
        /// <returns>子机械模组界面数据对象命令定义信息列表</returns>
        public static ImeCompMethodDefInfoList GetUICommands(string processID, SubMMModel subMMModel)
        {
            var param = new CommCmd_SubMM.GetUICommands_Param()
            {
                SubMMModel = subMMModel,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.GetUICommands_Param, CommCmd_SubMM.GetUICommands_Response>(processID, CommCmd_SubMM.FuncID_GetUICommands, param);
            return response.Data;
        }

        /// <summary>
        /// 获取子机械模组设备属性定义信息列表
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组型号</param>
        /// <returns>设备属性列表</returns>
        public static DevicePropertyInfoList GetDeviceProps(string processID, SubMMModel subMMModel)
        {
            var param = new CommCmd_SubMM.GetDeviceProps_Param()
            {
                SubMMModel = subMMModel,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.GetDeviceProps_Param, CommCmd_SubMM.GetDeviceProps_Response>(processID, CommCmd_SubMM.FuncID_GetDeviceProps, param);
            return response.Data;
        }

        #endregion

        #region 获取子机械模组实例对象列表

        /// <summary>
        /// 获取子机械模组实例对象列表
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组型号</param>
        /// <returns>子机械模组界面数据对象属性定义信息列表</returns>
        public static SubMMObjInfoList GetSubMMObjInfos(string processID, SubMMModel subMMModel)
        {
            var param = new CommCmd_SubMM.GetSubMMObjInfos_Param()
            {
                SubMMModel = subMMModel,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.GetSubMMObjInfos_Param, CommCmd_SubMM.GetSubMMObjInfos_Response>(processID, CommCmd_SubMM.FuncID_GetSubMMObjInfos, param);
            return response.Data;
        }

        #endregion

        #region  设计时（电气）控制接口

        /// <summary>
        /// 执行运行时（电气）控制命令
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="cmdID">命令ID</param>
        /// <param name="cmdParam">命令参数</param>
        ///  <returns>命令执行结果</returns>
        public static GFBaseTypeParamValueList ExecConfigCtlCmd(string processID, SubMMAlias alias, Guid subMMObjID, string cmdID, GFBaseTypeParamValueList cmdParam)
        {
            var param = new CommCmd_SubMM.ExecConfigCtlCmd_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                CmdID = cmdID,
                CmdParam = cmdParam
            };
            var response = execSvrCbCommand<CommCmd_SubMM.ExecConfigCtlCmd_Param, CommCmd_SubMM.ExecConfigCtlCmd_Response>
                (processID, CommCmd_SubMM.FuncID_ExecConfigCtlCmd, param);
            return response.Result;
        }

        #endregion

        #region 子机械模组定义信息服务接口


        /// <summary>
        /// 初始化子机械模组定义信息服务接口实例
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组型号</param>
        /// <param name="subMMAlias">子机械模组型号实例别名</param>
        /// <param name="instanceName">子机械模组实例名称</param>	
        /// <param name="factoryCfgInfo">出厂配置信息</param>	
        /// <param name="devicePropValues">设备属性值列表</param>	
        /// <returns></returns>
        public static void SubMMDefSvr_Init(string processID, SubMMModel subMMModel, SubMMAlias subMMAlias, string instanceName, byte[] factoryCfgInfo, GFBaseTypePropValueList devicePropValues)
        {
            var param = new CommCmd_SubMM.SubMMDefSvr_Init_Param()
            {
                Alias = subMMAlias,
                SubMMModel = subMMModel,
                InstanceName = instanceName,
                FactoryCfgInfo = factoryCfgInfo,
                DevicePropValues = devicePropValues
            };
            execSvrCbBigDataCommand<CommCmd_SubMM.SubMMDefSvr_Init_Param, CommCmd_SubMM.SubMMDefSvr_Init_Response>(processID, CommCmd_SubMM.FuncID_SubMMDefSvr_Init, param, factoryCfgInfo, out CommCmd_SubMM.SubMMDefSvr_Init_Response response);
        }

        /// <summary>
        /// 获取子界面数据对象项名称字典
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="subMMAlias">子机械模组型号实例别名</param>
        /// <param name="objInstPropPath">界面数据对象属性路径</param>	
        /// <returns>子界面数据对象项名称字典</returns>
        public static Dictionary<string, string> GetSubUIProObjItemNames(string processID, SubMMAlias subMMAlias, ObjInstPropPath objInstPropPath)
        {
            var param = new CommCmd_SubMM.SubMMDefSvr_GetSubUIProObjItemNames_Param()
            {
                Alias = subMMAlias,
                ObjInstPropPath = objInstPropPath,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMDefSvr_GetSubUIProObjItemNames_Param, CommCmd_SubMM.SubMMDefSvr_GetSubUIProObjItemNames_Response>(processID, CommCmd_SubMM.FuncID_SubMMDefSvr_GetSubUIProObjItemNames, param);
            return response.Data;
        }

        #endregion

        #region  子机械模组命令执行对象接口

        #region  【服务端→客户端】

        /// <summary>
        /// 初始化前
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组编号</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="devicePropValues">设备属性值列表</param>
        public static void SubMMCmdExec_BeforeInit(string processID, SubMMModel subMMModel, SubMMAlias alias, Guid subMMObjID, GFBaseTypePropValueList devicePropValues)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_BeforeInit_Param()
            {
                SubMMModel = subMMModel,
                Alias = alias,
                SubMMObjID = subMMObjID,
                DevicePropValues = devicePropValues
            };
            execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_BeforeInit_Param, CommCmd_SubMM.SubMMCmdExec_BeforeInit_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_BeforeInit, param);
        }

        /// <summary>
        /// 打开通过命令方式的子机械模组配方参数配置接口实例
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组编号</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="initCfgInfo">初始化参数，null表示缺省值</param>
        /// <param name="factoryCfgInfo">出厂参数，null表示缺省值</param>
        public static void SubMMCmdExec_Init(string processID, SubMMModel subMMModel, SubMMAlias alias, Guid subMMObjID, byte[] initCfgInfo, byte[] factoryCfgInfo)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_Init_Param()
            {
                SubMMModel = subMMModel,
                Alias = alias,
                SubMMObjID = subMMObjID,
                FactoryCfgInfo = factoryCfgInfo
            };
            execSvrCbBigDataCommand<CommCmd_SubMM.SubMMCmdExec_Init_Param, CommCmd_SubMM.SubMMCmdExec_Init_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_Init, param, initCfgInfo, out CommCmd_SubMM.SubMMCmdExec_Init_Response response);
        }

        /// <summary>
        /// 初始化后
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组编号</param>
        /// <param name="alias">子机械模组实例别名</param>
        public static void SubMMCmdExec_AfterInit(string processID, SubMMModel subMMModel, SubMMAlias alias)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_AfterInit_Param()
            {
                SubMMModel = subMMModel,
                Alias = alias,
            };
            execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_AfterInit_Param, CommCmd_SubMM.SubMMCmdExec_AfterInit_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_AfterInit, param);
        }

        /// <summary>
        /// 反初始化
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="subMMModel">子机械模组编号</param>
        /// <param name="alias">子机械模组实例别名</param>
        public static void SubMMCmdExec_UnInit(string processID, SubMMModel subMMModel, SubMMAlias alias)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_UnInit_Param()
            {
                SubMMModel = subMMModel,
                Alias = alias,
            };
            execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_UnInit_Param, CommCmd_SubMM.SubMMCmdExec_UnInit_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_UnInit, param);
        }

        /// <summary>
        /// 准备切换产品配方
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        public static void SubMMCmdExec_BeforeSwitchPF(string processID, SubMMAlias alias, Guid subMMObjID)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_BeforeSwitchPF_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_BeforeSwitchPF_Param, CommCmd_SubMM.SubMMCmdExec_BeforeSwitchPF_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_BeforeSwitchPF, param);
        }

        /// <summary>
        /// 设置产品配方参数
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="pfCfgInfo">配方参数，null表示缺省值</param>
        public static void SubMMCmdExec_SetPFCfgInfo(string processID, SubMMAlias alias, Guid subMMObjID, byte[] pfCfgInfo)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_SetPFCfgInfo_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
            };
            execSvrCbBigDataCommand<CommCmd_SubMM.SubMMCmdExec_SetPFCfgInfo_Param, CommCmd_SubMM.SubMMCmdExec_SetPFCfgInfo_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_SetPFCfgInfo, param, pfCfgInfo, out CommCmd_SubMM.SubMMCmdExec_SetPFCfgInfo_Response response);
        }

        /// <summary>
        /// 执行运行时控制命令
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="cmdID">命令ID</param>
        /// <param name="cmdParam">命令参数</param>
        /// <returns>命令执行结果</returns>
        public static GFBaseTypeParamValueList SubMMCmdExec_ExecRuntimeCtlCmd(string processID, SubMMAlias alias, Guid subMMObjID, string cmdID, GFBaseTypeParamValueList cmdParam)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_ExecRuntimeCtlCmd_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                CmdID = cmdID,
                CmdParam = cmdParam
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_ExecRuntimeCtlCmd_Param, CommCmd_SubMM.SubMMCmdExec_ExecRuntimeCtlCmd_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_ExecRuntimeCtlCmd, param);
            return response.Result;
        }

        /// <summary>
        /// 询问子机械模组是否可以开始工作
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="reasonMsg">不可工作原因</param>
        /// <returns>True:可以开始工作,False:不可以开始工作</returns>
        public static bool SubMMCmdExec_CanStartWork(string processID, SubMMAlias alias, Guid subMMObjID, out string reasonMsg)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_CanStartWork_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_CanStartWork_Param, CommCmd_SubMM.SubMMCmdExec_CanStartWork_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_CanStartWork, param);
            reasonMsg = response.ReasonMsg;
            return response.Result;
        }

        /// <summary>
        /// 通知子机械模组开始工作
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        public static void SubMMCmdExec_StartWork(string processID, SubMMAlias alias, Guid subMMObjID)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_StartWork_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_StartWork_Param, CommCmd_SubMM.SubMMCmdExec_StartWork_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_StartWork, param);
        }

        /// <summary>
        /// 通知子机械模组停止工作
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        public static void SubMMCmdExec_StopWork(string processID, SubMMAlias alias, Guid subMMObjID)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_StopWork_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_StopWork_Param, CommCmd_SubMM.SubMMCmdExec_StopWork_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_StopWork, param);
        }

        /// <summary>
        /// 停止工作后执行
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        public static void SubMMCmdExec_AfterStopWork(string processID, SubMMAlias alias, Guid subMMObjID)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_AfterStopWork_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_AfterStopWork_Param, CommCmd_SubMM.SubMMCmdExec_AfterStopWork_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_AfterStopWork, param);
        }

        /// <summary>
        /// 通知子机械模组暂停工作
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        public static void SubMMCmdExec_Pause(string processID, SubMMAlias alias, Guid subMMObjID)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_Pause_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_Pause_Param, CommCmd_SubMM.SubMMCmdExec_Pause_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_Pause, param);
        }

        /// <summary>
        /// 通知子机械模组恢复工作
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        public static void SubMMCmdExec_Resume(string processID, SubMMAlias alias, Guid subMMObjID)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_Resume_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_Resume_Param, CommCmd_SubMM.SubMMCmdExec_Resume_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_Resume, param);
        }

		/// <summary>
		/// 通知子机械模组紧急停止
		/// </summary>
		/// <param name="processID">子机械模组进程ID</param>
		/// <param name="alias">子机械模组实例别名</param>
		/// <param name="subMMObjID">子机械模组实现对象ID</param>
		public static void SubMMCmdExec_EStop(string processID, SubMMAlias alias, Guid subMMObjID)
		{
			var param = new CommCmd_SubMM.SubMMCmdExec_EStop_Param()
			{
				Alias = alias,
				SubMMObjID = subMMObjID
			};
			var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_EStop_Param, CommCmd_SubMM.SubMMCmdExec_EStop_Response>
				(processID, CommCmd_SubMM.FuncID_SubMMCmdExec_EStop, param);
		}

		/// <summary>
		/// 执行命令
		/// </summary>
		/// <param name="processID">子机械模组进程ID</param>
		/// <param name="alias">子机械模组实例别名</param>
		/// <param name="subMMObjID">子机械模组实现对象ID</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="methodParam">方法参数</param>
		/// <returns>错误码（0：成功， 其它：错误）</returns>
		public static GFBaseTypeParamValueList SubMMCmdExec_ExecMethod(string processID, SubMMAlias alias, Guid subMMObjID, string methodID, GFBaseTypeParamValueList methodParam)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_ExecMethod_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                MethodID = methodID,
                MethodParam = methodParam,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_ExecMethod_Param, CommCmd_SubMM.SubMMCmdExec_ExecMethod_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_ExecMethod, param);
            if (response.Success)
                return response.Result;
            throw new GriffinsImeIOTException(response.ErrCode, response.ErrorMessage);
        }

        /// <summary>
        /// 执行命令
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="methodParam">方法参数</param>
        /// <returns>错误码（0：成功， 其它：错误）</returns>
        public static GFBaseTypeParamValueList SubMMCmdExec_ExecCabilityMethod(string processID, SubMMAlias alias, Guid subMMObjID, string methodID, GFBaseTypeParamValueList methodParam)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_ExecCabilityMethod_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                MethodID = methodID,
                MethodParam = methodParam,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_ExecCabilityMethod_Param, CommCmd_SubMM.SubMMCmdExec_ExecCabilityMethod_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_ExecCabilityMethod, param);
            if (response.Success)
                return response.Result;
            throw new GriffinsImeIOTException(response.ErrCode, response.ErrorMessage);
        }

        /// <summary>
        /// 设置设备运行模式
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="alias">子机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="imeRunMode">设备运行模式</param>
        public static void SubMMCmdExec_SetRunMode(string processID, SubMMAlias alias, Guid subMMObjID, ImeRunMode imeRunMode)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_SetImeRunMode_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                ImeRunMode = imeRunMode
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_SetImeRunMode_Param, CommCmd_SubMM.SubMMCmdExec_SetImeRunMode_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_SetImeRunMode, param);
        }

        #region ICompUIDataObjPropValRW接口

        /// <summary>
        /// 设置界面数据对象属性值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="propertyID">属性值ID</param>
        /// <param name="value">属性值</param>
        public static void SubMMCmdExec_SetUIDataObjPropValue(string processID, SubMMAlias alias, Guid subMMObjID, MPPropertyID propertyID, GriffinsBaseValue value)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropValue_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                PropertyID = propertyID,
                Value = value
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropValue_Param, CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropValue_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_SetUIDataObjPropValue, param);
        }

        /// <summary>
        /// 设置一组界面数据对象属性值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="values">属性值值列表</param>
        public static void SubMMCmdExec_SetUIDataObjPropValues(string processID, SubMMAlias alias, Guid subMMObjID, GFBaseTypePropValueList values)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropValues_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                Values = values
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropValues_Param, CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropValues_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_SetUIDataObjPropValues, param);
        }

        /// <summary>
        /// 获取界面数据对象属性值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="propertyID">属性值ID</param>
        /// <returns>属性值</returns>
        public static GriffinsBaseValue SubMMCmdExec_GetUIDataObjPropValue(string processID, SubMMAlias alias, Guid subMMObjID, MPPropertyID propertyID)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropValue_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                PropertyID = propertyID,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropValue_Param, CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropValue_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_GetUIDataObjPropValue, param);
            return response.Value;
        }

        /// <summary>
        /// 获取一组界面数据对象属性值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="propertyIDs">属性值ID列表</param>
        /// <returns>属性值列表</returns>
        public static GFBaseTypePropValueList SubMMCmdExec_GetUIDataObjPropValues(string processID, SubMMAlias alias, Guid subMMObjID, MPPropertyID[] propertyIDs)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropValues_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                PropertyIDs = propertyIDs,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropValues_Param, CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropValues_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_GetUIDataObjPropValues, param);
            return response.Values;
        }

        /// <summary>
        /// 获取所有界面数据对象属性值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <returns>属性值列表</returns>
        public static GFBaseTypePropValueList SubMMCmdExec_GetAllUIDataObjPropValues(string processID, SubMMAlias alias, Guid subMMObjID)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_GetAllUIDataObjPropValues_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_GetAllUIDataObjPropValues_Param, CommCmd_SubMM.SubMMCmdExec_GetAllUIDataObjPropValues_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_GetAllUIDataObjPropValues, param);
            return response.Values;
        }

        /// <summary>
        /// 获取所有界面数据对象属性值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="cmdID">命令ID</param>
        /// <param name="cmdParam">命令参数</param>
        /// <returns>命令返回值</returns>
        public static GFBaseTypeParamValueList SubMMCmdExec_ExecUIDataObjCommand(string processID, SubMMAlias alias, Guid subMMObjID, string cmdID, GFBaseTypeParamValueList cmdParam)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_ExecUIDataObjCommand_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                CmdID = cmdID,
                CmdParam = cmdParam
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_ExecUIDataObjCommand_Param, CommCmd_SubMM.SubMMCmdExec_ExecUIDataObjCommand_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_ExecUIDataObjCommand, param);
            return response.RetVal;
        }

        /// <summary>
        /// 设置界面数据对象属性路径值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="objInstPropPath">属性路径值ID</param>
        /// <param name="value">属性值</param>
        public static void SubMMCmdExec_SetUIDataObjPropPathValue(string processID, SubMMAlias alias, Guid subMMObjID, ObjInstPropPath objInstPropPath, GriffinsBaseValue value)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropPathValue_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                ObjInstPropPath = objInstPropPath,
                Value = value
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropPathValue_Param, CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropPathValue_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_SetUIDataObjPropPathValue, param);
        }

        /// <summary>
        /// 设置一组界面数据对象属性路径值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="values">属性路径值值列表</param>
        public static void SubMMCmdExec_SetUIDataObjPropPathValues(string processID, SubMMAlias alias, Guid subMMObjID, GFBaseTypeObjPropPathValueList values)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropPathValues_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                Values = values
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropPathValues_Param, CommCmd_SubMM.SubMMCmdExec_SetUIDataObjPropPathValues_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_SetUIDataObjPropValues, param);
        }

        /// <summary>
        /// 获取界面数据对象属性路径值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="bbjInstPropPath">属性路径值ID</param>
        /// <returns>属性路径值</returns>
        public static GriffinsBaseValue SubMMCmdExec_GetUIDataObjPropPathValue(string processID, SubMMAlias alias, Guid subMMObjID, ObjInstPropPath bbjInstPropPath)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropPathValue_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                ObjInstPropPath = bbjInstPropPath,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropPathValue_Param, CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropPathValue_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_GetUIDataObjPropPathValue, param);
            return response.Value;
        }

        /// <summary>
        /// 获取一组界面数据对象属性路径值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <param name="objInstPropPaths">属性值路径ID列表</param>
        /// <returns>属性路径值列表</returns>
        public static GFBaseTypeObjPropPathValueList SubMMCmdExec_GetUIDataObjPropPathValues(string processID, SubMMAlias alias, Guid subMMObjID, ObjInstPropPath[] objInstPropPaths)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropPathValues_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID,
                ObjInstPropPaths = objInstPropPaths,
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropPathValues_Param, CommCmd_SubMM.SubMMCmdExec_GetUIDataObjPropPathValues_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_GetUIDataObjPropPathValues, param);
            return response.Values;
        }

        /// <summary>
        /// 获取所有界面数据对象属性路径值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="subMMObjID">子机械模组实现对象ID</param>
        /// <returns>属性路径值列表</returns>
        public static GFBaseTypeObjPropPathValueList SubMMCmdExec_GetAllUIDataObjPropPathValues(string processID, SubMMAlias alias, Guid subMMObjID)
        {
            var param = new CommCmd_SubMM.SubMMCmdExec_GetAllUIDataObjPropPathValues_Param()
            {
                Alias = alias,
                SubMMObjID = subMMObjID
            };
            var response = execSvrCbCommand<CommCmd_SubMM.SubMMCmdExec_GetAllUIDataObjPropPathValues_Param, CommCmd_SubMM.SubMMCmdExec_GetAllUIDataObjPropPathValues_Response>
                (processID, CommCmd_SubMM.FuncID_SubMMCmdExec_GetAllUIDataObjPropPathValues, param);
            return response.Values;
        }
        #endregion

        #endregion

        #region  【客户端→服务端】
        /// <summary>
        /// 接收到子机械模组事件
        /// </summary>
        /// <param name="cmdInfo"></param>
        /// <returns></returns>
        private static string subMMCmdExec_GenNormalEvent(string cmdInfo)
        {
            var response = new CommCmd_SubMM.SubMMCmdExec_GenNormalEvent_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_SubMM.SubMMCmdExec_GenNormalEvent_Param>(cmdInfo);
				SubMachineModulesObjCmdExecutorMngProxy.GenNormalEvent(param.Alias, param.EventKind, param.EventParam);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.ErrorMessage = ex.Message;
            }
            return JsonObjConvert.ToJSon(response);
        }

        /// <summary>
        /// 子机械模组能力事件
        /// </summary>
        /// <param name="cmdInfo"></param>
        /// <returns></returns>
        private static string subMMCmdExec_CabilityEvent(string cmdInfo)
        {
            var response = new CommCmd_SubMM.SubMMCmdExec_CabilityEvent_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_SubMM.SubMMCmdExec_CabilityEvent_Param>(cmdInfo);
				SubMachineModulesObjCmdExecutorMngProxy.CabilityEvent(param.Alias, param.EventID, param.EventParam);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.ErrorMessage = ex.Message;
            }
            return JsonObjConvert.ToJSon(response);
        }

        /// <summary>
        /// 告警事件
        /// </summary>
        /// <param name="cmdInfo"></param>
        /// <returns></returns>
        private static string subMMCmdExec_AlarmEvent(string cmdInfo)
        {
            var response = new CommCmd_SubMM.SubMMCmdExec_AlarmEvent_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_SubMM.SubMMCmdExec_AlarmEvent_Param>(cmdInfo);
				SubMachineModulesObjCmdExecutorMngProxy.AlarmEvent(param.Alias, param.EventID, param.AlarmKind, param.RaiseTime);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.ErrorMessage = ex.Message;
            }
            return JsonObjConvert.ToJSon(response);
        }

        /// <summary>
        /// 界面数据对象属性值改变事件
        /// </summary>
        /// <param name="cmdInfo"></param>
        /// <returns></returns>
        private static string subMMCmdExec_UIDataObjPropValChangedEvent(string cmdInfo)
        {
            var response = new CommCmd_SubMM.SubMMCmdExec_UIDataObjPropValChangedEvent_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_SubMM.SubMMCmdExec_UIDataObjPropValChangedEvent_Param>(cmdInfo);
				SubMachineModulesObjCmdExecutorMngProxy.UIDataObjPropValChangedEvent(param.Alias, param.ObjInstPropPath, param.Value, param.RaiseTime);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.ErrorMessage = ex.Message;
            }
            return JsonObjConvert.ToJSon(response);
        }

        /// <summary>
        /// 获取出厂配置参数
        /// </summary>
        /// <param name="cmdInfo">功能参数</param>
        /// <param name="bigData">大数据</param>
        /// <param name="responseData">功能执行返回值，一般是JSON表示的一个结构数据</param>
        /// <returns>出厂配置参数，null表示缺省值</returns>
        private static byte[] subMMCmdExec_GetFactoryCfgInfo(string cmdInfo, byte[] bigData, out string responseData)
        {
            byte[] retData = null;
            var response = new CommCmd_SubMM.SubMMCmdExec_GetFactoryCfgInfo_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_SubMM.SubMMCmdExec_GetFactoryCfgInfo_Param>(cmdInfo);
                ISubMMCmdExecutorCallBack callBack = SubMachineModulesObjCmdExecutorMngProxy.GetSubMMCmdExecutorCallBack(param.Alias);
                retData = callBack.GetFactoryCfgInfo();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.ErrorMessage = ex.Message;
            }
            responseData = JsonObjConvert.ToJSon(response);
            return retData;
        }

        /// <summary>
        /// 写当前配方参数
        /// </summary>
        /// <param name="cmdInfo">功能参数</param>
        /// <param name="bigData">大数据</param>
        /// <param name="responseData">功能执行返回值，一般是JSON表示的一个结构数据</param>
        /// <returns>出厂配置参数，null表示缺省值</returns>
        private static byte[] subMMCmdExec_WritePFCfgInfo(string cmdInfo, byte[] bigData, out string responseData)
        {
            var response = new CommCmd_SubMM.SubMMCmdExec_WritePFCfgInfo_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_SubMM.SubMMCmdExec_WritePFCfgInfo_Param>(cmdInfo);
                ISubMMCmdExecutorCallBack callBack = SubMachineModulesObjCmdExecutorMngProxy.GetSubMMCmdExecutorCallBack(param.Alias);
                callBack.WritePFCfgInfo(bigData);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.ErrorMessage = ex.Message;
            }
            responseData = JsonObjConvert.ToJSon(response);
            return null;
        }

        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="cmdInfo"></param>
        /// <returns></returns>
        private static string subMMCmdExec_ExecSubMMMethod(string cmdInfo)
        {
            var response = new CommCmd_SubMM.SubMMCmdExec_ExecSubMMMethod_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_SubMM.SubMMCmdExec_ExecSubMMMethod_Param>(cmdInfo);
                ISubMMCmdExecutorCallBack callBack = SubMachineModulesObjCmdExecutorMngProxy.GetSubMMCmdExecutorCallBack(param.Alias);
                response.Result = callBack.ExecSubMMMethod(param.Alias, param.MethodID, param.MethodParam);
                response.ErrCode = GriffinsImeIOTException.ErrCode_Success;
                response.Success = true;
            }
            catch (GriffinsImeIOTException ex1)
            {
                response.Success = false;
                response.ErrCode = ex1.ErrCode;
                response.ErrorMessage = ex1.Message;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.ErrCode = GriffinsImeIOTException.ErrCode_Other;
                response.ErrorMessage = ex.Message;
            }
            return JsonObjConvert.ToJSon(response);
        }

        #endregion

        #endregion

        #region  公共方法
        /// <summary>
        /// 【服务端→客户端】执行回调普通命令
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="functionID">功能ID</param>
        /// <param name="param">参数</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>响应数据</returns>
        private static cmdAnsT execSvrCbCommand<cmdAskT, cmdAnsT>(string processID, string functionID, cmdAskT param, int maxWaitingTime = Timeout.Infinite)
            where cmdAskT : Cmd_Param_Base, new()
            where cmdAnsT : Cmd_Response_Base, new()
        {
            string resp = ImeMMProcessCmdExector_Svr.ExecSvrCbCommand(processID, CommCmd_SubMM.FuncCategoryID, functionID, JsonObjConvert.ToJSon(param), maxWaitingTime);
            var response = JsonObjConvert.FromJSon<cmdAnsT>(resp);
            if (!response.Success)
                throw new Exception(response.ErrorMessage);
            return response;
        }

        /// <summary>
        /// 【服务端→客户端】执行回调大数据命令
        /// </summary>
        /// <param name="processID">子机械模组进程ID</param>
        /// <param name="functionID">功能ID（大小写无关的字符串，去前后空字符）</param>
        /// <param name="param">功能参数（JSON的字符串表示，结构和功能ID相关联）</param>
        /// <param name="bigData">大数据</param>
        /// <param name="response">功能执行返回值，一般是JSON表示的一个结构数据</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>大数据返回结果</returns>
        private static byte[] execSvrCbBigDataCommand<cmdAskT, cmdAnsT>(string processID, string functionID, cmdAskT param, byte[] bigData, out cmdAnsT response, int maxWaitingTime = Timeout.Infinite)
            where cmdAskT : Cmd_Param_Base, new()
            where cmdAnsT : Cmd_Response_Base, new()
        {
            byte[] retData = ImeMMProcessCmdExector_Svr.ExecSvrCbBigDataCommand(processID, CommCmd_SubMM.FuncCategoryID, functionID, JsonObjConvert.ToJSon(param), bigData, out string responseData, maxWaitingTime);
            response = JsonObjConvert.FromJSon<cmdAnsT>(responseData);
            if (!response.Success)
                throw new Exception(response.ErrorMessage);
            return retData;
        }



        #endregion

        #endregion
    }
}
