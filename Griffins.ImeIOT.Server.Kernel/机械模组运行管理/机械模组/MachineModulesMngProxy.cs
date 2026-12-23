using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 机械模组运行时代理对象
    /// </summary>
    internal class MachineModulesMngProxy : IMachineModulesMng
    {
        private string processID;
        private MMBaseInfo mmProcessMMInfo;
        public MachineModulesMngProxy(string processID, MMBaseInfo mmProcessMMInfo)
        {
            this.processID = processID;
            this.mmProcessMMInfo = mmProcessMMInfo;
        }

        /// <summary>
        /// 机械模组名称
        /// </summary>
        string IMachineModulesMng.MMName
        {
            get { return mmProcessMMInfo.MMName; }
        }
        /// <summary>
        /// 创建机械模组能力定义接口实例
        /// </summary>
        /// <returns>机械模组能力定义接口实例</returns>
        IMachineModulesCabilityDef IMachineModulesMng.CretaeCabilityDef()
        {
            return new MachineModulesCabilityDefProxy(this.processID, this.mmProcessMMInfo);
        }

        /// <summary>
        /// 创建机械模组命令执行对象接口实例
        /// </summary>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="factoryCfgInfo">机械模组出厂配置信息</param>
        /// <returns>机械模组命令执行对象接口实例</returns>
        IMMCmdExecutor IMachineModulesMng.CreateMMCmdExecutor(MMAlias alias, byte[] factoryCfgInfo)
        {
            return MMCmdExecutorProxyMng.CreateMMCmdExecutor(processID, mmProcessMMInfo, alias, factoryCfgInfo);
        }

        /// <summary>
        /// 分类ID
        /// </summary>
        public CategoryID CategoryID
        {
            get
            {
                CategoryID categoryID = MachineModulesProxyCommand_Server.GetMMCategoryID(this.processID, mmProcessMMInfo.MMNumber);
                return categoryID;
            }
        }
        #region  MMCmdExecutorProxy 客户端调用方法实现

        public static void GenNormalEvent(MMAlias alias, int eventID, GFBaseTypeParamValueList eventParam)
        {
            var cmdExector = MMCmdExecutorProxyMng.GetMMCmdExecutorProxy(alias);
            if (cmdExector == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组命令执行对象代理实例");
            cmdExector.DoGenNormalEvent(eventID, eventParam);
        }

        public static void CabilityEvent(MMAlias alias, string eventID, GFBaseTypeParamValueList eventParam)
        {
            var cmdExector = MMCmdExecutorProxyMng.GetMMCmdExecutorProxy(alias);
            if (cmdExector == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组命令执行对象代理实例");
            cmdExector.DoCabilityEvent(eventID, eventParam);
        }

        public static void AlarmEvent(MMAlias alias, int eventID, int alarmKind, DateTime raiseTime)
        {
            var cmdExector = MMCmdExecutorProxyMng.GetMMCmdExecutorProxy(alias);
            if (cmdExector == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组命令执行对象代理实例");
            cmdExector.DoAlarmEvent(eventID, alarmKind, raiseTime);
        }

        public static void UIDataObjPropValChangedEvent(MMAlias alias, ObjInstPropPath objInstPropPath, GriffinsBaseValue value, DateTime raiseTime)
        {
            var cmdExector = MMCmdExecutorProxyMng.GetMMCmdExecutorProxy(alias);
            if (cmdExector == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组命令执行对象代理实例");
            cmdExector.UIDataObjPropValRW.DoUIDataObjPropValChangedEvent(objInstPropPath, value, raiseTime);
        }

        public static IMMCmdExecutorCallBack GetMMCmdExecutorCallBack(MMAlias alias)
        {
            var cmdExector = MMCmdExecutorProxyMng.GetMMCmdExecutorProxy(alias);
            if (cmdExector == null)
                throw new Exception("不存在机械模组实例别名对应的机械模组命令执行对象代理实例");
            return cmdExector.CallBack;
        }

        #region  MMCmdExecutorProxy实例管理对象

        private static class MMCmdExecutorProxyMng
        {
            private static ConcurrentDictionary<MMAlias, MMCmdExecutorProxy> alias_CmdExectorDict = new ConcurrentDictionary<MMAlias, MMCmdExecutorProxy>();

            public static MMCmdExecutorProxy CreateMMCmdExecutor(string processID, MMBaseInfo mmProcessMMInfo, MMAlias alias, byte[] factoryCfgInfo)
            {
                var cmdExector = new MMCmdExecutorProxy(processID, mmProcessMMInfo, alias, factoryCfgInfo);
                alias_CmdExectorDict[alias] = cmdExector;
                return cmdExector;
            }


            public static MMCmdExecutorProxy GetMMCmdExecutorProxy(MMAlias alias)
            {
                if (!alias_CmdExectorDict.ContainsKey(alias))
                    return null;
                var cmdExector = alias_CmdExectorDict[alias];
                cmdExector.LastUsesTime = DateTime.Now;
                return cmdExector;
            }
        }
        #endregion

        #endregion

        #region  内部类型

        /// <summary>
        ///  机械模组能力定义接口代理
        /// </summary>
        private class MachineModulesCabilityDefProxy : IMachineModulesCabilityDef
        {
            private string processID;
            private MMBaseInfo mmProcessMMInfo;
            public MachineModulesCabilityDefProxy(string processID, MMBaseInfo mmProcessMMInfo)
            {
                this.processID = processID;
                this.mmProcessMMInfo = mmProcessMMInfo;
            }


            private CompContainSubMMDataList mmCabilitySubMMData = null;
            /// <summary>
            ///  机械模组包含的子机械模组能力数据列表
            /// </summary>
            CompContainSubMMDataList IMachineModulesCabilityDef.SubMMs
            {
                get
                {
                    if (mmCabilitySubMMData == null)
                        getMMCabilitySubMMDatas();
                    return mmCabilitySubMMData;
                }
            }
            private void getMMCabilitySubMMDatas()
            {
                this.mmCabilitySubMMData = MachineModulesProxyCommand_Server.GetMMCabilitySubMMDatas(processID, mmProcessMMInfo.MMNumber);
            }

            private ImeCompEventDefInfoList mmCabilityEventes = null;
            /// <summary>
            ///  机械模组的机械模组能力事件列表
            /// </summary>
            ImeCompEventDefInfoList IMachineModulesCabilityDef.Events
            {
                get
                {
                    if (mmCabilityEventes == null)
                        getImeCabilityEventes();
                    return mmCabilityEventes;
                }
            }

            private void getImeCabilityEventes()
            {
                this.mmCabilityEventes = MachineModulesProxyCommand_Server.GetImeCabilityEventes(processID, mmProcessMMInfo.MMNumber);
            }


            private ImeCompMethodDefInfoList mmCabilityMethods = null;
            /// <summary>
            ///  机械模组的机械模组能力方法列表
            /// </summary>
            ImeCompMethodDefInfoList IMachineModulesCabilityDef.Methods
            {
                get
                {
                    if (mmCabilityMethods == null)
                        getMMCabilityMethods();
                    return mmCabilityMethods;
                }
            }

            private void getMMCabilityMethods()
            {
                this.mmCabilityMethods = MachineModulesProxyCommand_Server.GetMMCabilityMethods(processID, mmProcessMMInfo.MMNumber);
            }

            private ImeCompPropDefInfoList uiDataObjProps = null;
            /// <summary>
            /// 机械模组界面数据对象属性定义信息列表，如果不支持返回null
            /// </summary>
            ImeCompPropDefInfoList IMachineModulesCabilityDef.UIDataObjProps
            {
                get
                {
                    if (uiDataObjProps == null)
                        getUIDataObjProps();
                    return uiDataObjProps;
                }
            }
            private void getUIDataObjProps()
            {
                this.uiDataObjProps = MachineModulesProxyCommand_Server.GetUIDataObjProps(processID, mmProcessMMInfo.MMNumber);
            }

            private ImeCompMethodDefInfoList uiCommands = null;
            /// <summary>
            ///   机械模组界面数据对象命令定义信息列表，如果不支持返回null
            /// </summary>
            ImeCompMethodDefInfoList IMachineModulesCabilityDef.UICommands
            {
                get
                {
                    if (uiCommands == null)
                        getMMUICommands();
                    return uiCommands;
                }
            }

            private void getMMUICommands()
            {
                this.uiCommands = MachineModulesProxyCommand_Server.GetUICommands(processID, mmProcessMMInfo.MMNumber);
            }

            /// <summary>
            /// 创建机械模组定义信息服务接口实例
            /// </summary>
            /// <param name="alias">机械模组实例别名</param>
            /// <param name="factoryCfgInfo">出厂配置信息</param>
            /// <returns>机械模组定义信息服务接口实例</returns>
            IMachineModulesDefSvr IMachineModulesCabilityDef.CreateIMachineModulesDefSvr(MMAlias alias, byte[] factoryCfgInfo)
            {
                return new MachineModulesDefSvrProxy(processID, this.mmProcessMMInfo, alias, factoryCfgInfo);
            }

            internal class MachineModulesDefSvrProxy : IMachineModulesDefSvr
            {
                private string processID;
                private MMBaseInfo baseInfo;
                private MMAlias mMAlias;
                private byte[] factoryCfgInfo;
                private IMachineModulesDefSvrCallBack callBack;

                public MachineModulesDefSvrProxy(string processID, MMBaseInfo baseInfo, MMAlias mMAlias, byte[] factoryCfgInfo)
                {
                    this.processID = processID;
                    this.baseInfo = baseInfo;
                    this.mMAlias = mMAlias;
                    this.factoryCfgInfo = factoryCfgInfo;
                }

                #region ISubMachineModulesDefSvr 接口成员
                void IMachineModulesDefSvr.Init(IMachineModulesDefSvrCallBack callBack)
                {
                    this.callBack = callBack;
                    string instanceName = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_MMes()?.Find(this.mMAlias)?.InstanceName ?? string.Empty;
                    MachineModulesProxyCommand_Server.MMDefSvr_Init(processID, this.baseInfo.MMNumber, this.mMAlias, instanceName, factoryCfgInfo);
                }

                Dictionary<string, string> IMachineModulesDefSvr.GetSubUIProObjItemNames(ObjInstPropPath objInstPropPath)
                {
                    return MachineModulesProxyCommand_Server.GetSubUIProObjItemNames(processID, this.mMAlias, objInstPropPath);
                }
                #endregion
            }
        }

        /// <summary>
        ///  机械模组命令执行对象接口代理
        /// </summary>
        private class MMCmdExecutorProxy : IMMCmdExecutor, IMMManualModeCmdExecutor, IMMAutoModeCmdExecutor
        {
            private Dictionary<InnerAlias, UsesSubMMData> usesSubMMDataDict;
            private string processID;
            private MMBaseInfo mmProcessMMInfo;
            private MMAlias alias;
			private byte[] factoryCfgInfo;

            private IMMCmdExecutorCallBack callBack;

            public MMCmdExecutorProxy(string processID, MMBaseInfo mmProcessMMInfo, MMAlias alias, byte[] factoryCfgInfo)
            {
                this.processID = processID;
                this.mmProcessMMInfo = mmProcessMMInfo;
                this.alias = alias;
                this.factoryCfgInfo = factoryCfgInfo;
                this.LastUsesTime = DateTime.Now;
                this.callBack = null;
                fillInnerAliasDict();
            }
            private void fillInnerAliasDict()
            {
                usesSubMMDataDict = new Dictionary<InnerAlias, UsesSubMMData>();
                ImeCapabData_MM imeCapabData_MM = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_MMes()?.Find(this.alias);
                if (imeCapabData_MM == null)
                    return;

                if (imeCapabData_MM.UsesSubMMs != null)
                    foreach (var usesSubMMData in imeCapabData_MM.UsesSubMMs)
                        usesSubMMDataDict[usesSubMMData.InnerAlias] = usesSubMMData;
            }

            /// <summary>
            ///  最后使用时间
            /// </summary>
            internal DateTime LastUsesTime { get; set; }

            internal IMMCmdExecutorCallBack CallBack
            {
                get { return callBack; }
            }

            #region IMMCmdExecutor 接口实现

            /// <summary>
            /// 初始化前，让实现对象处理哪些初始化前需要做的事情
            /// </summary>
            void IMMCmdExecutor.BeforeInit()
            {
                MachineModulesProxyCommand_Server.MMCmdExec_BeforeInit(this.processID, this.mmProcessMMInfo.MMNumber, this.alias);
            }
            /// <summary>
            /// 初始化（在创建机械模组实例后首先调用）
            /// </summary>
            /// <param name="initCfgInfo">初始化参数，null表示缺省值</param>
            /// <param name="callBack">机械模组运行时回调接口</param>
            void IMMCmdExecutor.Init(byte[] initCfgInfo, IMMCmdExecutorCallBack callBack)
            {
                this.callBack = callBack;
                UsesSubMMDataList usesSubMMs = new UsesSubMMDataList();
                var imeCapabData_MM = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_MMes()?.Find(this.alias);
                if (imeCapabData_MM != null)
                {
                    usesSubMMs = imeCapabData_MM.UsesSubMMs;
                }
                string instanceName = callBack.InstanceName;
                MachineModulesProxyCommand_Server.MMCmdExec_Init(this.processID, this.mmProcessMMInfo.MMNumber, this.alias, instanceName, usesSubMMs, initCfgInfo, this.factoryCfgInfo);
            }

            /// <summary>
            /// 初始化后
            /// </summary>
            void IMMCmdExecutor.AfterInit()
            {
                MachineModulesProxyCommand_Server.MMCmdExec_AfterInit(this.processID, this.mmProcessMMInfo.MMNumber, this.alias);
            }

            /// <summary>
            /// 反初始化
            /// </summary>
            void IDisposable.Dispose()
            {
                MachineModulesProxyCommand_Server.MMCmdExec_UnInit(this.processID, this.mmProcessMMInfo.MMNumber, this.alias);
            }

            IMMManualModeCmdExecutor IMMCmdExecutor.GetMMManualModeCmdExecutor()
            {
                return this;
            }

            IMMAutoModeCmdExecutor IMMCmdExecutor.GetMMAutoModeCmdExecutor()
            {
                return this;
            }

            #endregion

            #region IMMManualModeCmdExecutor 接口实现

            /// <summary>
            /// 执行配置时控制命令
            /// </summary>
            /// <param name="cmdID">命令ID</param>
            /// <param name="cmdParam">命令参数</param>
            /// <returns>命令执行结果</returns>
            GFBaseTypeParamValueList IMMManualModeCmdExecutor.ExecCtlCmd(string cmdID, GFBaseTypeParamValueList cmdParam)
            {
                return MachineModulesProxyCommand_Server.ExecMMConfigCtlCmd(processID, alias, cmdID, cmdParam);
            }

            #endregion

            #region IMMAutoModeCmdExecutor 接口实现

            /// <summary>
            /// 准备切换产品配方
            /// </summary>
            void IMMAutoModeCmdExecutor.BeforeSwitchPF()
            {
                MachineModulesProxyCommand_Server.MMCmdExec_BeforeSwitchPF(this.processID, this.alias);
            }
            /// <summary>
            /// 设置产品配方参数
            /// </summary>
            /// <param name="pfCfgInfo">配方参数，null表示缺省值</param>
            void IMMAutoModeCmdExecutor.SetPFCfgInfo(byte[] pfCfgInfo)
            {
                MachineModulesProxyCommand_Server.MMCmdExec_SetPFCfgInfo(this.processID, this.alias, pfCfgInfo);
            }

            /// <summary>
            /// 是否可以开始工作
            /// </summary>
            /// <param name="reasonMsg">不可以开始工作原因</param>
            /// <returns>True:可以开始工作，False:不可以开始工作</returns>
            bool IMMAutoModeCmdExecutor.CanStartWork(out string reasonMsg)
            {
                return MachineModulesProxyCommand_Server.MMCmdExec_CanStartWork(this.processID, this.alias, out reasonMsg);
            }

            /// <summary>
            /// 通知机械模组开始工作
            /// </summary>
            void IMMAutoModeCmdExecutor.StartWork()
            {
                MachineModulesProxyCommand_Server.MMCmdExec_StartWork(this.processID, this.alias);
            }
            /// <summary>
            /// 通知机械模组停止工作
            /// </summary>
            void IMMAutoModeCmdExecutor.StopWork()
            {
                MachineModulesProxyCommand_Server.MMCmdExec_StopWork(this.processID, this.alias);
            }
            /// <summary>
            /// 停止工作后执行
            /// </summary>
            void IMMAutoModeCmdExecutor.AfterStopWork()
            {
                MachineModulesProxyCommand_Server.MMCmdExec_AfterStopWork(this.processID, this.alias);
            }
            /// <summary>
            /// 通知机械模组暂停工作
            /// </summary>
            void IMMAutoModeCmdExecutor.Pause()
            {
                MachineModulesProxyCommand_Server.MMCmdExec_Pause(this.processID, this.alias);
            }
            /// <summary>
            /// 通知机械模组恢复工作
            /// </summary>
            void IMMAutoModeCmdExecutor.Resume()
            {
                MachineModulesProxyCommand_Server.MMCmdExec_Resume(this.processID, this.alias);
            }

			/// <summary>
			/// 通知机械模组紧急停止
			/// </summary>
			void IMMAutoModeCmdExecutor.EStop()
			{
				MachineModulesProxyCommand_Server.MMCmdExec_EStop(this.processID, this.alias);
			}
			/// <summary>
			/// 接收到机械模组事件
			/// </summary>
			public event ImeGenNormalEventHandler GenNormalEvent;
            internal void DoGenNormalEvent(int eventID, GFBaseTypeParamValueList eventParam)
            {
                if (GenNormalEvent != null)
                    GenNormalEvent(this, new ImeGenNormalEventArgs(eventID, eventParam));
            }
            /// <summary>
            /// 接收到机械模组事件
            /// </summary>
            public event ImeCabilityEventHandler CabilityEvent;
            internal void DoCabilityEvent(string eventID, GFBaseTypeParamValueList eventParam)
            {
                if (CabilityEvent != null)
                    CabilityEvent(this, new ImeCabilityEventArgs(eventID, eventParam));
            }

            /// <summary>
            /// 告警事件
            /// </summary>
            public event ImeAlarmEventHandler AlarmEvent;
            internal void DoAlarmEvent(int eventID, int alarmKind, DateTime raiseTime)
            {
                if (AlarmEvent != null)
                    AlarmEvent(this, new ImeAlarmEventArgs(eventID, alarmKind, raiseTime));
            }

            /// <summary>
            /// 执行方法
            /// </summary>
            /// <param name="methodID">方法ID</param>
            /// <param name="param">方法参数</param>
            /// <returns>错误码（0：成功， 其它：错误）</returns>
            GFBaseTypeParamValueList IMMAutoModeCmdExecutor.ExecMethod(string methodID, GFBaseTypeParamValueList param)
            {
                return MachineModulesProxyCommand_Server.MMCmdExec_ExecMethod(this.processID, this.alias, methodID, param);
            }

            /// <summary>
            /// 执行方法
            /// </summary>
            /// <param name="methodID">方法ID</param>
            /// <param name="param">方法参数</param>
            /// <returns>返回结果</returns>
            GFParamValueList IMMAutoModeCmdExecutor.ExecMethod(string methodID, GFParamValueList param)
            {
                throw new NotSupportedException("不支持使用GFParamValueList参数值机械模组方法的跨进程执行");
            }

            /// <summary>
            /// 执行能力方法
            /// </summary>
            /// <param name="methodID">能力方法ID</param>
            /// <param name="param">能力方法参数</param>
            /// <returns>错误码（0：成功， 其它：错误）</returns>
            GFBaseTypeParamValueList IMMAutoModeCmdExecutor.ExecCabilityMethod(string methodID, GFBaseTypeParamValueList param)
            {
                return MachineModulesProxyCommand_Server.MMCmdExec_ExecCabilityMethod(this.processID, this.alias, methodID, param);
            }


            /// <summary>
            ///  执行接收到所属的子机械模组事件
            /// </summary>
            /// <param name="innerAlias">子机械模组内部别名</param>
            /// <param name="eventID">事件ID</param>
            /// <param name="eventParam">事件参数（和事件ID对应的Json字符串）</param>
            void IMMAutoModeCmdExecutor.ExecSubMMEvent(InnerAlias innerAlias, int eventID, GFBaseTypeParamValueList eventParam)
            {
                if (!usesSubMMDataDict.ContainsKey(innerAlias))
                    throw new Exception("该机械模组不存在指定内部别名对应的子机械模组（复合子机械模组）");
                MachineModulesProxyCommand_Server.MMCmdExec_ExecSubMMEvent(this.processID, this.alias, innerAlias, usesSubMMDataDict[innerAlias].SubMMAlias, eventID, eventParam);
            }


            /// <summary>
            ///  执行接收到所属的子机械模组能力事件
            /// </summary>
            /// <param name="innerAlias">子机械模组内部别名</param>
            /// <param name="eventID">能力事件ID</param>
            /// <param name="eventParam">能力事件参数（和能力事件ID对应的Json字符串）</param>
            void IMMAutoModeCmdExecutor.ExecSubMMCabilityEvent(InnerAlias innerAlias, string eventID, GFBaseTypeParamValueList eventParam)
            {
                if (!usesSubMMDataDict.ContainsKey(innerAlias))
                    throw new Exception("该机械模组不存在指定内部别名对应的子机械模组（复合子机械模组）");
                MachineModulesProxyCommand_Server.MMCmdExec_ExecSubMMCabilityEvent(this.processID, this.alias, innerAlias, usesSubMMDataDict[innerAlias].SubMMAlias, eventID, eventParam);
            }

            /// <summary>
            /// 执行运行时控制命令
            /// </summary>
            /// <param name="cmdID">命令ID</param>
            /// <param name="cmdParam">命令参数</param>
            /// <returns>命令执行结果</returns>
            GFBaseTypeParamValueList IMMAutoModeCmdExecutor.ExecRuntimeCtlCmd(string cmdID, GFBaseTypeParamValueList cmdParam)
            {
                return MachineModulesProxyCommand_Server.MMCmdExec_ExecRuntimeCtlCmd(this.processID, this.alias, cmdID, cmdParam);
            }

            private CompUIDataObjPropValRW uiDataObjPropValRW = null;
            internal CompUIDataObjPropValRW UIDataObjPropValRW
            {
                get
                {
                    if (uiDataObjPropValRW == null)
                        uiDataObjPropValRW = new CompUIDataObjPropValRW(this.processID, this.mmProcessMMInfo, this.alias);
                    return uiDataObjPropValRW;
                }
            }

            /// <summary>
            /// 获取界面数据对象属性读写接口实例，如果不支持返回null
            /// </summary>
            /// <returns>界面数据对象属性读写接口实例</returns>
            ICompUIDataObjPropValRW IMMAutoModeCmdExecutor.GetUIDataObjPropValRW()
            {
                return UIDataObjPropValRW;
            }

            /// <summary>
            /// 设置设备运行模式
            /// </summary>
            /// <param name="imeRunMode">设备运行模式</param>
            void IMMAutoModeCmdExecutor.SetRunMode(ImeRunMode imeRunMode)
            {
                MachineModulesProxyCommand_Server.MMCmdExec_SetRunMode(this.processID, this.alias, imeRunMode);
            }

            #endregion

            #region 内部类型

            internal class CompUIDataObjPropValRW : ICompUIDataObjPropValRW
            {
                private string processID;
                private MMBaseInfo mmProcessMMInfo;
                private MMAlias alias;
                public CompUIDataObjPropValRW(string processID, MMBaseInfo mmProcessMMInfo, MMAlias alias)
                {
                    this.processID = processID;
                    this.mmProcessMMInfo = mmProcessMMInfo;
                    this.alias = alias;
                }

                /// <summary>
                ///  执行界面数据对象命令
                /// </summary>
                /// <param name="cmdID">命令ID</param>
                /// <param name="cmdParam">命令参数</param>
                /// <returns>命令返回值</returns>
                GFBaseTypeParamValueList ICompUIDataObjPropValRW.ExecUIDataObjCommand(string cmdID, GFBaseTypeParamValueList cmdParam)
                {
                    return MachineModulesProxyCommand_Server.MMCmdExec_ExecUIDataObjCommand(this.processID, this.alias, cmdID, cmdParam);
                }

                /// <summary>
                ///  设置界面数据对象属性值
                /// </summary>
                /// <param name="objInstPropPath">属性路径值ID</param>
                /// <param name="value">属性值</param>
                void ICompUIDataObjPropValRW.SetUIDataObjPropPathValue(ObjInstPropPath objInstPropPath, GriffinsBaseValue value)
                {
                    MachineModulesProxyCommand_Server.MMCmdExec_SetUIDataObjPropPathValue(this.processID, this.alias, objInstPropPath, value);
                }
                /// <summary>
                ///  设置一组界面数据对象属性路径值
                /// </summary>
                /// <param name="values">属性路径值列表</param>
                void ICompUIDataObjPropValRW.SetUIDataObjPropPathValues(GFBaseTypeObjPropPathValueList values)
                {
                    MachineModulesProxyCommand_Server.MMCmdExec_SetUIDataObjPropPathValues(this.processID, this.alias, values);
                }
                /// <summary>
                ///  获取界面数据对象属性路径值
                /// </summary>
                /// <param name="objInstPropPath">属性路径值ID</param>
                /// <returns>属性路径值</returns>
                GriffinsBaseValue ICompUIDataObjPropValRW.GetUIDataObjPropPathValue(ObjInstPropPath objInstPropPath)
                {
                    return MachineModulesProxyCommand_Server.MMCmdExec_GetUIDataObjPropPathValue(this.processID, this.alias, objInstPropPath);
                }
                /// <summary>
                ///  获取一组界面数据对象属性路径值
                /// </summary>
                /// <param name="objInstPropPaths">属性路径值ID列表</param>
                /// <returns>属性路径值列表</returns>
                GFBaseTypeObjPropPathValueList ICompUIDataObjPropValRW.GetUIDataObjPropPathValues(ObjInstPropPath[] objInstPropPaths)
                {
                    return MachineModulesProxyCommand_Server.MMCmdExec_GetUIDataObjPropPathValues(this.processID, this.alias, objInstPropPaths);
                }
                /// <summary>
                ///  获取所有界面数据对象属性路径值
                /// </summary>
                /// <returns>所有界面数据对象属性路径值列表</returns>
                GFBaseTypeObjPropPathValueList ICompUIDataObjPropValRW.GetAllUIDataObjPropPathValues()
                {
                    return MachineModulesProxyCommand_Server.MMCmdExec_GetAllUIDataObjPropPathValues(this.processID, this.alias);
                }

                /// <summary>
                /// 界面数据对象属性值改变事件
                /// </summary>
                public event ImePropValChangedEventHandler UIDataObjPropValChangedEvent;
                internal void DoUIDataObjPropValChangedEvent(ObjInstPropPath objInstPropPath, GriffinsBaseValue value, DateTime raiseTime)
                {
                    if (UIDataObjPropValChangedEvent != null)
                        UIDataObjPropValChangedEvent(this, new ImePropValChangedEventArgs(objInstPropPath, value, raiseTime));
                }
            }

            #endregion
        }

        #endregion
    }
}
