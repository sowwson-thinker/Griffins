using GF_Gereric;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 机械模组代理通讯命令【服务端】
    /// </summary>
    internal static class MachineModulesProxyCommand_Server
    {
        public static bool IsMe(string funcCategoryID)
        {
            return string.Compare(funcCategoryID, CommCmd_MM.FuncCategoryID, true) == 0;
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
                case CommCmd_MM.FuncID_MMCmdExec_GenNormalEvent:
                    return mmCmdExec_GenNormalEvent(cmdInfo);
                case CommCmd_MM.FuncID_MMCmdExec_CabilityEvent:
                    return mmCmdExec_CabilityEvent(cmdInfo);
                case CommCmd_MM.FuncID_MMCmdExec_AlarmEvent:
                    return mmCmdExec_AlarmEvent(cmdInfo);
                case CommCmd_MM.FuncID_MMCmdExec_UIDataObjPropValChangedEvent:
                    return mmCmdExec_UIDataObjPropValChangedEvent(cmdInfo);
                case CommCmd_MM.FuncID_MMCmdExec_ExecSubMMMethod:
                    return mmCmdExec_ExecSubMMMethod(cmdInfo);
                case CommCmd_MM.FuncID_MMCmdExec_ExecSubMMCabilityMethod:
                    return mmCmdExec_ExecSubMMCabilityMethod(cmdInfo);
                default:
                    throw new Exception("不认识的机械模组代理通讯命令");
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
                case CommCmd_MM.FuncID_MMCmdExec_GetFactoryCfgInfo:
                    return mmCmdExec_GetFactoryCfgInfo(cmdInfo, bigData, out responseData);
                case CommCmd_MM.FuncID_MMCmdExec_WritePFCfgInfo:
                    return mmCmdExec_WritePFCfgInfo(cmdInfo, bigData, out responseData);
                default:
                    throw new Exception("不认识的机械模组代理通讯命令");
            }
        }

        #endregion


        #region  【服务端→客户端】

        #region  获取机械模组分类ID

        /// <summary>
        ///  获取机械模组分类ID
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <returns>分类ID</returns>
        public static CategoryID GetMMCategoryID(string processID, MMNumber mmNumber)
        {
            var param = new CommCmd_MM.GetMMCategoryID_Param()
            {
                MMNumber = mmNumber,
            };
            var response = execSvrCbCommand<CommCmd_MM.GetMMCategoryID_Param, CommCmd_MM.GetMMCategoryID_Response>(processID, CommCmd_MM.FuncID_GetMMCategoryID, param);
            return response.CategoryID;
        }

        #endregion

        #region  机械模组能力定义接口

        /// <summary>
        ///  获取机械模组包含的子机械模组能力数据列表
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <returns>机械模组包含的子机械模组能力数据列表</returns>
        public static CompContainSubMMDataList GetMMCabilitySubMMDatas(string processID, MMNumber mmNumber)
        {
            var param = new CommCmd_MM.GetMMCabilitySubMMDatas_Param()
            {
                MMNumber = mmNumber,
            };
            var response = execSvrCbCommand<CommCmd_MM.GetMMCabilitySubMMDatas_Param, CommCmd_MM.GetMMCabilitySubMMDatas_Response>(processID, CommCmd_MM.FuncID_GetMMCabilitySubMMDatas, param);
            return response.Data;
        }

        /// <summary>
        ///  获取机械模组的机械模组能力事件列表
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <returns>机械模组的机械模组能力事件列表</returns>
        public static ImeCompEventDefInfoList GetImeCabilityEventes(string processID, MMNumber mmNumber)
        {
            var param = new CommCmd_MM.GetImeCabilityEventes_Param()
            {
                MMNumber = mmNumber,
            };
            var response = execSvrCbCommand<CommCmd_MM.GetImeCabilityEventes_Param, CommCmd_MM.GetImeCabilityEventes_Response>(processID, CommCmd_MM.FuncID_GetImeCabilityEventes, param);
            return response.Data;
        }

        /// <summary>
        /// 获取机械模组的机械模组能力方法列表
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <returns>机械模组的机械模组能力方法列表</returns>
        public static ImeCompMethodDefInfoList GetMMCabilityMethods(string processID, MMNumber mmNumber)
        {
            var param = new CommCmd_MM.GetMMCabilityMethods_Param()
            {
                MMNumber = mmNumber,
            };
            var response = execSvrCbCommand<CommCmd_MM.GetMMCabilityMethods_Param, CommCmd_MM.GetMMCabilityMethods_Response>(processID, CommCmd_MM.FuncID_GetMMCabilityMethods, param);
            return response.Data;
        }

        /// <summary>
        /// 获取机械模组界面数据对象属性定义信息列表
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <returns>机械模组界面数据对象属性定义信息列表</returns>
        public static ImeCompPropDefInfoList GetUIDataObjProps(string processID, MMNumber mmNumber)
        {
            var param = new CommCmd_MM.GetUIDataObjProps_Param()
            {
                MMNumber = mmNumber,
            };
            var response = execSvrCbCommand<CommCmd_MM.GetUIDataObjProps_Param, CommCmd_MM.GetUIDataObjProps_Response>(processID, CommCmd_MM.FuncID_GetUIDataObjProps, param);
            return response.Data;
        }

        /// <summary>
        /// 获取机械模组界面数据对象命令定义信息列表
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <returns>机械模组界面数据对象命令定义信息列表</returns>
        public static ImeCompMethodDefInfoList GetUICommands(string processID, MMNumber mmNumber)
        {
            var param = new CommCmd_MM.GetUICommands_Param()
            {
                MMNumber = mmNumber,
            };
            var response = execSvrCbCommand<CommCmd_MM.GetUICommands_Param, CommCmd_MM.GetUICommands_Response>(processID, CommCmd_MM.FuncID_GetUICommands, param);
            return response.Data;
        }

        #endregion

        #region  机械模组配置接口

        /// <summary>
        /// 执行配置时控制命令
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="cmdID">命令ID</param>
        /// <param name="cmdParam">命令参数</param>
        ///  <returns>命令执行结果</returns>
        public static GFBaseTypeParamValueList ExecMMConfigCtlCmd(string processID, MMAlias alias, string cmdID, GFBaseTypeParamValueList cmdParam)
        {
            var param = new CommCmd_MM.ExecMMConfigCtlCmd_Param()
            {
                Alias = alias,
                CmdID = cmdID,
                CmdParam = cmdParam
            };
            var response = execSvrCbCommand<CommCmd_MM.ExecMMConfigCtlCmd_Param, CommCmd_MM.ExecMMConfigCtlCmd_Response>
                (processID, CommCmd_MM.FuncID_ExecMMConfigCtlCmd, param);
            return response.Result;
        }

        #endregion

        #region  机械模组命令执行对象接口

        #region  【服务端→客户端】

        /// <summary>
        /// 初始化前
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <param name="alias">机械模组实例别名</param>
        public static void MMCmdExec_BeforeInit(string processID, MMNumber mmNumber, MMAlias alias)
        {
            var param = new CommCmd_MM.MMCmdExec_BeforeInit_Param()
            {
                MMNumber = mmNumber,
                Alias = alias,
            };
            execSvrCbCommand<CommCmd_MM.MMCmdExec_BeforeInit_Param, CommCmd_MM.MMCmdExec_BeforeInit_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_BeforeInit, param);
        }

        /// <summary>
        /// 打开通过命令方式的机械模组配方参数配置接口实例
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="instanceName">机械模组实例名称</param>
        /// <param name="usesSubMMs">机械模组包含的子机械模组实例别名列表</param>
        /// <param name="initCfgInfo">初始化参数，null表示缺省值</param>
        /// <param name="factoryCfgInfo">出厂参数，null表示缺省值</param>
        public static void MMCmdExec_Init(string processID, MMNumber mmNumber, MMAlias alias, string instanceName, UsesSubMMDataList usesSubMMs, byte[] initCfgInfo, byte[] factoryCfgInfo)
        {
            var param = new CommCmd_MM.MMCmdExec_Init_Param()
            {
                MMNumber = mmNumber,
                Alias = alias,
                InstanceName = instanceName,
                FactoryCfgInfo = factoryCfgInfo,
                UsesSubMMs = usesSubMMs,
            };
            execSvrCbBigDataCommand<CommCmd_MM.MMCmdExec_Init_Param, CommCmd_MM.MMCmdExec_Init_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_Init, param, initCfgInfo, out CommCmd_MM.MMCmdExec_Init_Response response);
        }

        /// <summary>
        /// 初始化后
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <param name="alias">机械模组实例别名</param>
        public static void MMCmdExec_AfterInit(string processID, MMNumber mmNumber, MMAlias alias)
        {
            var param = new CommCmd_MM.MMCmdExec_AfterInit_Param()
            {
                MMNumber = mmNumber,
                Alias = alias,
            };
            execSvrCbCommand<CommCmd_MM.MMCmdExec_AfterInit_Param, CommCmd_MM.MMCmdExec_AfterInit_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_AfterInit, param);
        }

        /// <summary>
        /// 反初始化
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mmNumber">机械模组编号</param>
        /// <param name="alias">机械模组实例别名</param>
        public static void MMCmdExec_UnInit(string processID, MMNumber mmNumber, MMAlias alias)
        {
            var param = new CommCmd_MM.MMCmdExec_UnInit_Param()
            {
                MMNumber = mmNumber,
                Alias = alias,
            };
            execSvrCbCommand<CommCmd_MM.MMCmdExec_UnInit_Param, CommCmd_MM.MMCmdExec_UnInit_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_UnInit, param);
        }

        /// <summary>
        /// 准备切换产品配方
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        public static void MMCmdExec_BeforeSwitchPF(string processID, MMAlias alias)
        {
            var param = new CommCmd_MM.MMCmdExec_BeforeSwitchPF_Param()
            {
                Alias = alias,
            };
            execSvrCbCommand<CommCmd_MM.MMCmdExec_BeforeSwitchPF_Param, CommCmd_MM.MMCmdExec_BeforeSwitchPF_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_BeforeSwitchPF, param);
        }

        /// <summary>
        /// 设置产品配方参数
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="pfCfgInfo">配方参数，null表示缺省值</param>
        public static void MMCmdExec_SetPFCfgInfo(string processID, MMAlias alias, byte[] pfCfgInfo)
        {
            var param = new CommCmd_MM.MMCmdExec_SetPFCfgInfo_Param()
            {
                Alias = alias,
            };
            execSvrCbBigDataCommand<CommCmd_MM.MMCmdExec_SetPFCfgInfo_Param, CommCmd_MM.MMCmdExec_SetPFCfgInfo_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_SetPFCfgInfo, param, pfCfgInfo, out CommCmd_MM.MMCmdExec_SetPFCfgInfo_Response response);
        }

        /// <summary>
        /// 询问机械模组是否可以开始工作
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="reasonMsg">不可以开始工作原因</param>
        /// <returns>True:可以开始工作,False:不可以开始工作</returns>
        public static bool MMCmdExec_CanStartWork(string processID, MMAlias alias, out string reasonMsg)
        {
            var param = new CommCmd_MM.MMCmdExec_CanStartWork_Param()
            {
                Alias = alias,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_CanStartWork_Param, CommCmd_MM.MMCmdExec_CanStartWork_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_CanStartWork, param);
            reasonMsg = response.ReasonMsg;
            return response.Result;
        }

        /// <summary>
        /// 通知机械模组开始工作
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        public static void MMCmdExec_StartWork(string processID, MMAlias alias)
        {
            var param = new CommCmd_MM.MMCmdExec_StartWork_Param()
            {
                Alias = alias,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_StartWork_Param, CommCmd_MM.MMCmdExec_StartWork_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_StartWork, param);
        }

        /// <summary>
        /// 通知机械模组停止工作
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        public static void MMCmdExec_StopWork(string processID, MMAlias alias)
        {
            var param = new CommCmd_MM.MMCmdExec_StopWork_Param()
            {
                Alias = alias,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_StopWork_Param, CommCmd_MM.MMCmdExec_StopWork_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_StopWork, param);
        }

        /// <summary>
        /// 停止工作后执行
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        public static void MMCmdExec_AfterStopWork(string processID, MMAlias alias)
        {
            var param = new CommCmd_MM.MMCmdExec_AfterStopWork_Param()
            {
                Alias = alias,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_AfterStopWork_Param, CommCmd_MM.MMCmdExec_AfterStopWork_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_AfterStopWork, param);
        }

        /// <summary>
        /// 通知机械模组暂停工作
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        public static void MMCmdExec_Pause(string processID, MMAlias alias)
        {
            var param = new CommCmd_MM.MMCmdExec_Pause_Param()
            {
                Alias = alias,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_Pause_Param, CommCmd_MM.MMCmdExec_Pause_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_Pause, param);
        }

        /// <summary>
        /// 通知机械模组恢复工作
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        public static void MMCmdExec_Resume(string processID, MMAlias alias)
        {
            var param = new CommCmd_MM.MMCmdExec_Resume_Param()
            {
                Alias = alias,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_Resume_Param, CommCmd_MM.MMCmdExec_Resume_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_Resume, param);
        }

		/// <summary>
		/// 通知机械模组紧急停止
		/// </summary>
		/// <param name="processID">机械模组进程ID</param>
		/// <param name="alias">机械模组实例别名</param>
		public static void MMCmdExec_EStop(string processID, MMAlias alias)
		{
			var param = new CommCmd_MM.MMCmdExec_EStop_Param()
			{
				Alias = alias,
			};
			var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_EStop_Param, CommCmd_MM.MMCmdExec_EStop_Response>
				(processID, CommCmd_MM.FuncID_MMCmdExec_EStop, param);
		}

		/// <summary>
		/// 执行方法
		/// </summary>
		/// <param name="processID">机械模组进程ID</param>
		/// <param name="alias">机械模组实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="methodParam">方法参数</param>
		///  /// <returns>返回结果</returns>
		public static GFBaseTypeParamValueList MMCmdExec_ExecMethod(string processID, MMAlias alias, string methodID, GFBaseTypeParamValueList methodParam)
        {
            var param = new CommCmd_MM.MMCmdExec_ExecMethod_Param()
            {
                Alias = alias,
                MethodID = methodID,
                Param = methodParam,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_ExecMethod_Param, CommCmd_MM.MMCmdExec_ExecMethod_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_ExecMethod, param);
            if (response.Success)
                return response.Result;
            else
            {
                throw new GriffinsImeIOTException(response.ErrCode, response.ErrorMessage);
            }
        }

        /// <summary>
        /// 执行能力方法
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="methodID">能力方法ID</param>
        /// <param name="methodParam">能力方法参数</param>
        ///  /// <returns>返回结果</returns>
        public static GFBaseTypeParamValueList MMCmdExec_ExecCabilityMethod(string processID, MMAlias alias, string methodID, GFBaseTypeParamValueList methodParam)
        {
            var param = new CommCmd_MM.MMCmdExec_ExecCabilityMethod_Param()
            {
                Alias = alias,
                MethodID = methodID,
                Param = methodParam,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_ExecCabilityMethod_Param, CommCmd_MM.MMCmdExec_ExecCabilityMethod_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_ExecCabilityMethod, param);
            if (response.Success)
                return response.Result;
            else
            {
                throw new GriffinsImeIOTException(response.ErrCode, response.ErrorMessage);
            }
        }



        /// <summary>
        /// 执行接收到所属的子机械模组事件
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="innerAlias">子机械模组（复合子机械模组）实例内部别名</param>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="eventID">事件ID</param>
        /// <param name="eventParam">事件参数（和事件ID对应的Json字符串）</param>
        public static void MMCmdExec_ExecSubMMEvent(string processID, MMAlias alias, InnerAlias innerAlias, SubMMAlias subMMAlias, int eventID, GFBaseTypeParamValueList eventParam)
        {
            var param = new CommCmd_MM.MMCmdExec_ExecSubMMEvent_Param()
            {
                Alias = alias,
                InnerAlias = innerAlias,
                SubMMAlias = subMMAlias,
                EventID = eventID,
                EventParam = eventParam
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_ExecSubMMEvent_Param, CommCmd_MM.MMCmdExec_ExecSubMMEvent_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_ExecSubMMEvent, param);
        }


        /// <summary>
        /// 执行接收到所属的子机械模组能力事件
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="innerAlias">子机械模组（复合子机械模组）实例内部别名</param>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="eventID">能力事件ID</param>
        /// <param name="eventParam">能力事件参数（和能力事件ID对应的Json字符串）</param>
        public static void MMCmdExec_ExecSubMMCabilityEvent(string processID, MMAlias alias, InnerAlias innerAlias, SubMMAlias subMMAlias, string eventID, GFBaseTypeParamValueList eventParam)
        {
            var param = new CommCmd_MM.MMCmdExec_ExecSubMMCabilityEvent_Param()
            {
                Alias = alias,
                InnerAlias = innerAlias,
                SubMMAlias = subMMAlias,
                EventID = eventID,
                EventParam = eventParam
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_ExecSubMMCabilityEvent_Param, CommCmd_MM.MMCmdExec_ExecSubMMCabilityEvent_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_ExecSubMMCabilityEvent, param);
        }

        /// <summary>
        /// 执行运行时控制命令
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="cmdID">命令ID</param>
        /// <param name="cmdParam">命令参数</param>
        /// <returns>命令执行结果</returns>
        public static GFBaseTypeParamValueList MMCmdExec_ExecRuntimeCtlCmd(string processID, MMAlias alias, string cmdID, GFBaseTypeParamValueList cmdParam)
        {
            var param = new CommCmd_MM.MMCmdExec_ExecRuntimeCtlCmd_Param()
            {
                Alias = alias,
                CmdID = cmdID,
                CmdParam = cmdParam
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_ExecRuntimeCtlCmd_Param, CommCmd_MM.MMCmdExec_ExecRuntimeCtlCmd_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_ExecRuntimeCtlCmd, param);
            return response.Result;
        }

        #region ICompUIDataObjPropValRW接口

        /// <summary>
        /// 设置界面数据对象属性值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="propertyID">属性值ID</param>
        /// <param name="value">属性值</param>
        public static void MMCmdExec_SetUIDataObjPropValue(string processID, MMAlias alias, MPPropertyID propertyID, GriffinsBaseValue value)
        {
            var param = new CommCmd_MM.MMCmdExec_SetUIDataObjPropValue_Param()
            {
                Alias = alias,
                PropertyID = propertyID,
                Value = value
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_SetUIDataObjPropValue_Param, CommCmd_MM.MMCmdExec_SetUIDataObjPropValue_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_SetUIDataObjPropValue, param);
        }

        /// <summary>
        /// 设置一组界面数据对象属性值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="propertyID">属性值ID</param>
        /// <param name="value">属性值</param>
        public static void MMCmdExec_SetUIDataObjPropValues(string processID, MMAlias alias, GFBaseTypePropValueList values)
        {
            var param = new CommCmd_MM.MMCmdExec_SetUIDataObjPropValues_Param()
            {
                Alias = alias,
                Values = values
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_SetUIDataObjPropValues_Param, CommCmd_MM.MMCmdExec_SetUIDataObjPropValues_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_SetUIDataObjPropValues, param);
        }

        /// <summary>
        /// 获取界面数据对象属性值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="propertyID">属性值ID</param>
        /// <returns>属性值</returns>
        public static GriffinsBaseValue MMCmdExec_GetUIDataObjPropValue(string processID, MMAlias alias, MPPropertyID propertyID)
        {
            var param = new CommCmd_MM.MMCmdExec_GetUIDataObjPropValue_Param()
            {
                Alias = alias,
                PropertyID = propertyID,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_GetUIDataObjPropValue_Param, CommCmd_MM.MMCmdExec_GetUIDataObjPropValue_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_GetUIDataObjPropValue, param);
            return response.Value;
        }

        /// <summary>
        /// 获取一组界面数据对象属性值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="propertyID">属性值ID</param>
        /// <returns>属性值列表</returns>
        public static GFBaseTypePropValueList MMCmdExec_GetUIDataObjPropValues(string processID, MMAlias alias, MPPropertyID[] propertyIDs)
        {
            var param = new CommCmd_MM.MMCmdExec_GetUIDataObjPropValues_Param()
            {
                Alias = alias,
                PropertyIDs = propertyIDs,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_GetUIDataObjPropValues_Param, CommCmd_MM.MMCmdExec_GetUIDataObjPropValues_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_GetUIDataObjPropValues, param);
            return response.Values;
        }

        /// <summary>
        /// 获取所有界面数据对象属性值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <returns>属性值列表</returns>
        public static GFBaseTypePropValueList MMCmdExec_GetAllUIDataObjPropValues(string processID, MMAlias alias)
        {
            var param = new CommCmd_MM.MMCmdExec_GetAllUIDataObjPropValues_Param()
            {
                Alias = alias,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_GetAllUIDataObjPropValues_Param, CommCmd_MM.MMCmdExec_GetAllUIDataObjPropValues_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_GetAllUIDataObjPropValues, param);
            return response.Values;
        }

        /// <summary>
        /// 执行界面数据对象命令
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="cmdID">命令ID</param>
        /// <param name="cmdParam">命令参数</param>
        /// <returns>命令返回值</returns>
        public static GFBaseTypeParamValueList MMCmdExec_ExecUIDataObjCommand(string processID, MMAlias alias, string cmdID, GFBaseTypeParamValueList cmdParam)
        {
            var param = new CommCmd_MM.MMCmdExec_ExecUIDataObjCommand_Param()
            {
                Alias = alias,
                CmdID = cmdID,
                CmdParam = cmdParam
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_ExecUIDataObjCommand_Param, CommCmd_MM.MMCmdExec_ExecUIDataObjCommand_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_ExecUIDataObjCommand, param);
            return response.RetVal;
        }

        /// <summary>
        /// 设置界面数据对象属性路径值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="objInstPropPath">属性值路径ID</param>
        /// <param name="value">属性路径值</param>
        public static void MMCmdExec_SetUIDataObjPropPathValue(string processID, MMAlias alias, ObjInstPropPath objInstPropPath, GriffinsBaseValue value)
        {
            var param = new CommCmd_MM.MMCmdExec_SetUIDataObjPropPathValue_Param()
            {
                Alias = alias,
                ObjInstPropPath = objInstPropPath,
                Value = value
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_SetUIDataObjPropPathValue_Param, CommCmd_MM.MMCmdExec_SetUIDataObjPropPathValue_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_SetUIDataObjPropPathValue, param);
        }

        /// <summary>
        /// 设置一组界面数据对象属性路径值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="values">属性路径值ID</param>
        public static void MMCmdExec_SetUIDataObjPropPathValues(string processID, MMAlias alias, GFBaseTypeObjPropPathValueList values)
        {
            var param = new CommCmd_MM.MMCmdExec_SetUIDataObjPropPathValues_Param()
            {
                Alias = alias,
                Values = values
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_SetUIDataObjPropPathValues_Param, CommCmd_MM.MMCmdExec_SetUIDataObjPropPathValues_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_SetUIDataObjPropPathValues, param);
        }

        /// <summary>
        /// 获取界面数据对象属性路径值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="objInstPropPath">属性路径值ID</param>
        /// <returns>属性路径值</returns>
        public static GriffinsBaseValue MMCmdExec_GetUIDataObjPropPathValue(string processID, MMAlias alias, ObjInstPropPath objInstPropPath)
        {
            var param = new CommCmd_MM.MMCmdExec_GetUIDataObjPropPathValue_Param()
            {
                Alias = alias,
                ObjInstPropPath = objInstPropPath,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_GetUIDataObjPropPathValue_Param, CommCmd_MM.MMCmdExec_GetUIDataObjPropPathValue_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_GetUIDataObjPropPathValue, param);
            return response.Value;
        }

        /// <summary>
        /// 获取一组界面数据对象属性路径值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="objInstPropPaths">属性值路径ID</param>
        /// <returns>属性路径值列表</returns>
        public static GFBaseTypeObjPropPathValueList MMCmdExec_GetUIDataObjPropPathValues(string processID, MMAlias alias, ObjInstPropPath[] objInstPropPaths)
        {
            var param = new CommCmd_MM.MMCmdExec_GetUIDataObjPropPathValues_Param()
            {
                Alias = alias,
                ObjInstPropPaths = objInstPropPaths,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_GetUIDataObjPropPathValues_Param, CommCmd_MM.MMCmdExec_GetUIDataObjPropPathValues_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_GetUIDataObjPropPathValues, param);
            return response.Values;
        }

        /// <summary>
        /// 获取所有界面数据对象属性路径值
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <returns>属性路径值列表</returns>
        public static GFBaseTypeObjPropPathValueList MMCmdExec_GetAllUIDataObjPropPathValues(string processID, MMAlias alias)
        {
            var param = new CommCmd_MM.MMCmdExec_GetAllUIDataObjPropPathValues_Param()
            {
                Alias = alias,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_GetAllUIDataObjPropPathValues_Param, CommCmd_MM.MMCmdExec_GetAllUIDataObjPropPathValues_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_GetAllUIDataObjPropPathValues, param);
            return response.Values;
        }
        #endregion

        /// <summary>
        /// 设置设备运行模式
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="imeRunMode">设备运行模式</param>
        public static void MMCmdExec_SetRunMode(string processID, MMAlias alias, ImeRunMode imeRunMode)
        {
            var param = new CommCmd_MM.MMCmdExec_SetRunMode_Param()
            {
                Alias = alias,
                ImeRunMode = imeRunMode
            };
            var response = execSvrCbCommand<CommCmd_MM.MMCmdExec_SetRunMode_Param, CommCmd_MM.MMCmdExec_SetRunMode_Response>
                (processID, CommCmd_MM.FuncID_MMCmdExec_SetRunMode, param);
        }

        #endregion

        #region  【客户端→服务端】
        /// <summary>
        /// 接收到机械模组事件
        /// </summary>
        /// <param name="cmdInfo"></param>
        /// <returns></returns>
        private static string mmCmdExec_GenNormalEvent(string cmdInfo)
        {
            var response = new CommCmd_MM.MMCmdExec_GenNormalEvent_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_MM.MMCmdExec_GenNormalEvent_Param>(cmdInfo);
                MachineModulesMngProxy.GenNormalEvent(param.Alias, param.EventKind, param.EventParam);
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
        /// 机械模组能力事件
        /// </summary>
        /// <param name="cmdInfo"></param>
        /// <returns></returns>
        private static string mmCmdExec_CabilityEvent(string cmdInfo)
        {
            var response = new CommCmd_MM.MMCmdExec_CabilityEvent_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_MM.MMCmdExec_CabilityEvent_Param>(cmdInfo);
                MachineModulesMngProxy.CabilityEvent(param.Alias, param.EventID, param.EventParam);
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
        /// 接收到机械模组事件
        /// </summary>
        /// <param name="cmdInfo"></param>
        /// <returns></returns>
        private static string mmCmdExec_AlarmEvent(string cmdInfo)
        {
            var response = new CommCmd_MM.MMCmdExec_AlarmEvent_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_MM.MMCmdExec_AlarmEvent_Param>(cmdInfo);
                MachineModulesMngProxy.AlarmEvent(param.Alias, param.EventID, param.AlarmKind, param.RaiseTime);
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
        /// 接收到机械模组事件
        /// </summary>
        /// <param name="cmdInfo"></param>
        /// <returns></returns>
        private static string mmCmdExec_UIDataObjPropValChangedEvent(string cmdInfo)
        {
            var response = new CommCmd_MM.MMCmdExec_UIDataObjPropValChangedEvent_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_MM.MMCmdExec_UIDataObjPropValChangedEvent_Param>(cmdInfo);
                MachineModulesMngProxy.UIDataObjPropValChangedEvent(param.Alias, param.ObjInstPropPath, param.Value, param.RaiseTime);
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
        private static byte[] mmCmdExec_GetFactoryCfgInfo(string cmdInfo, byte[] bigData, out string responseData)
        {
            byte[] retData = null;
            var response = new CommCmd_MM.MMCmdExec_GetFactoryCfgInfo_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_MM.MMCmdExec_GetFactoryCfgInfo_Param>(cmdInfo);
                IMMCmdExecutorCallBack callBack = MachineModulesMngProxy.GetMMCmdExecutorCallBack(param.Alias);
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
        private static byte[] mmCmdExec_WritePFCfgInfo(string cmdInfo, byte[] bigData, out string responseData)
        {
            var response = new CommCmd_MM.MMCmdExec_WritePFCfgInfo_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_MM.MMCmdExec_WritePFCfgInfo_Param>(cmdInfo);
                IMMCmdExecutorCallBack callBack = MachineModulesMngProxy.GetMMCmdExecutorCallBack(param.Alias);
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
        /// 执行子机械模组（复合子机械模组）普通方法
        /// </summary>
        /// <param name="cmdInfo"></param>
        /// <returns></returns>
        private static string mmCmdExec_ExecSubMMMethod(string cmdInfo)
        {
            var response = new CommCmd_MM.MMCmdExec_ExecSubMMMethod_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_MM.MMCmdExec_ExecSubMMMethod_Param>(cmdInfo);
                IMMCmdExecutorCallBack callBack = MachineModulesMngProxy.GetMMCmdExecutorCallBack(param.Alias);
                response.Result = callBack.ExecSubMMMethod(param.InnerAlias, param.MethodID, param.Param);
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

        /// <summary>
        /// 执行子机械模组（复合子机械模组）能力方法
        /// </summary>
        /// <param name="cmdInfo"></param>
        /// <returns></returns>
        private static string mmCmdExec_ExecSubMMCabilityMethod(string cmdInfo)
        {
            var response = new CommCmd_MM.MMCmdExec_ExecSubMMCabilityMethod_Response();
            try
            {
                var param = JsonObjConvert.FromJSon<CommCmd_MM.MMCmdExec_ExecSubMMCabilityMethod_Param>(cmdInfo);
                IMMCmdExecutorCallBack callBack = MachineModulesMngProxy.GetMMCmdExecutorCallBack(param.Alias);
                callBack.ExecSubMMCabilityMethod(param.InnerAlias, param.MethodID, param.MethodParam);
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

        #region 机械模组定义信息服务接口

        /// <summary>
        /// 初始化机械模组定义信息服务接口实例
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mMNumber">机械模组编号</param>
        /// <param name="mMAlias">机械模组型号实例别名</param>
        /// <param name="instanceName">子机械模组实例名称</param>	
        /// <param name="factoryCfgInfo">出厂配置信息</param>	
        public static void MMDefSvr_Init(string processID, MMNumber mMNumber, MMAlias mMAlias, string instanceName, byte[] factoryCfgInfo)
        {
            var param = new CommCmd_MM.MMDefSvr_Init_Param()
            {
                Alias = mMAlias,
                MMNumber = mMNumber,
                InstanceName = instanceName,
                FactoryCfgInfo = factoryCfgInfo,
            };
            execSvrCbBigDataCommand<CommCmd_MM.MMDefSvr_Init_Param, CommCmd_MM.MMDefSvr_Init_Response>(processID, CommCmd_MM.FuncID_MMDefSvr_Init, param, factoryCfgInfo, out CommCmd_MM.MMDefSvr_Init_Response response);
        }

        /// <summary>
        /// 获取子界面数据对象项名称字典
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="mMAlias">机械模组实例别名</param>
        /// <param name="objInstPropPath">界面数据对象属性路径</param>
        /// <returns>子界面数据对象项名称字典</returns>
        public static Dictionary<string, string> GetSubUIProObjItemNames(string processID, MMAlias mMAlias, ObjInstPropPath objInstPropPath)
        {
            var param = new CommCmd_MM.MMDefSvr_GetSubUIProObjItemNames_Param()
            {
                Alias = mMAlias,
                ObjInstPropPath = objInstPropPath,
            };
            var response = execSvrCbCommand<CommCmd_MM.MMDefSvr_GetSubUIProObjItemNames_Param, CommCmd_MM.MMDefSvr_GetSubUIProObjItemNames_Response>(processID, CommCmd_MM.FuncID_MMDefSvr_GetSubUIProObjItemNames, param);
            return response.Data;
        }

        #endregion

        #region  公共方法
        /// <summary>
        /// 【服务端→客户端】执行回调普通命令
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
        /// <param name="functionID">功能ID</param>
        /// <param name="param">参数</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>响应数据</returns>
        private static cmdAnsT execSvrCbCommand<cmdAskT, cmdAnsT>(string processID, string functionID, cmdAskT param, int maxWaitingTime = Timeout.Infinite)
            where cmdAskT : Cmd_Param_Base, new()
            where cmdAnsT : Cmd_Response_Base, new()
        {
            string resp = ImeMMProcessCmdExector_Svr.ExecSvrCbCommand(processID, CommCmd_MM.FuncCategoryID, functionID, JsonObjConvert.ToJSon(param), maxWaitingTime);
            var response = JsonObjConvert.FromJSon<cmdAnsT>(resp);
            if (!response.Success)
                throw new Exception(response.ErrorMessage);
            return response;
        }

        /// <summary>
        /// 【服务端→客户端】执行回调大数据命令
        /// </summary>
        /// <param name="processID">机械模组进程ID</param>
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
            byte[] retData = ImeMMProcessCmdExector_Svr.ExecSvrCbBigDataCommand(processID, CommCmd_MM.FuncCategoryID, functionID, JsonObjConvert.ToJSon(param), bigData, out string responseData, maxWaitingTime);
            response = JsonObjConvert.FromJSon<cmdAnsT>(responseData);
            if (!response.Success)
                throw new Exception(response.ErrorMessage);
            return retData;
        }



        #endregion

        #endregion
    }
}
