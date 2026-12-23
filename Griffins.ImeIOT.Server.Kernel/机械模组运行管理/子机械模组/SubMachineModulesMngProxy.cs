using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 子机械模组插件定义管理代理对象
    /// </summary>
    internal class SubMachineModulesMngProxy : ISubMachineModulesDefMng
	{
        private string processID;
        private SubMMBaseInfo baseInfo;
        public SubMachineModulesMngProxy(string processID, SubMMBaseInfo baseInfo)
        {
            this.processID = processID;
            this.baseInfo = baseInfo;
        }

        /// <summary>
        /// 子机械模组名称
        /// </summary>
        string ISubMachineModulesDefMng.SubMMName
        {
            get { return baseInfo.SubMMName; }
        }

        /// <summary>
        /// 创建子机械模组能力定义接口实例
        /// </summary>
        /// <returns>子机械模组能力定义接口实例</returns>
        ISubMachineModulesCabilityDef ISubMachineModulesDefMng.CretaeCabilityDef()
        {
            return new SubMachineModulesCabilityDefProxy(this.processID, this.baseInfo);
        }

        /// <summary>
        /// 分类ID
        /// </summary>
        public CategoryID CategoryID
        {
            get
            {
                CategoryID categoryID = SubMachineModulesProxyCommand_Server.GetSubMMCategoryID(processID, baseInfo.SubMMModel);
                return categoryID;
            }
        }

        #region  内部类型

        /// <summary>
        ///  子机械模组能力定义接口代理
        /// </summary>
        private class SubMachineModulesCabilityDefProxy : ISubMachineModulesCabilityDef
        {
            private string processID;
            private SubMMBaseInfo baseInfo;
            public SubMachineModulesCabilityDefProxy(string processID, SubMMBaseInfo baseInfo)
            {
                this.processID = processID;
                this.baseInfo = baseInfo;
            }


            private ImeCompEventDefInfoList cabilityEventes = null;
            /// <summary>
            ///  子机械模组的能力事件列表
            /// </summary>
            ImeCompEventDefInfoList ISubMachineModulesCabilityDef.Events
            {
                get
                {
                    if (cabilityEventes == null)
                        getImeCabilityEventes();
                    return cabilityEventes;
                }
            }

            private void getImeCabilityEventes()
            {
                this.cabilityEventes = SubMachineModulesProxyCommand_Server.GetImeCabilityEventes(processID, baseInfo.SubMMModel);
            }


            private ImeCompMethodDefInfoList cabilityMethods = null;
            /// <summary>
            ///  子机械模组的能力方法列表
            /// </summary>
            ImeCompMethodDefInfoList ISubMachineModulesCabilityDef.Methods
            {
                get
                {
                    if (cabilityMethods == null)
                        getSubMMCabilityMethods();
                    return cabilityMethods;
                }
            }

            private void getSubMMCabilityMethods()
            {
                this.cabilityMethods = SubMachineModulesProxyCommand_Server.GetSubMMCabilityMethods(processID, baseInfo.SubMMModel);
            }

            private ImeCompPropDefInfoList uiDataObjProps = null;
            /// <summary>
            /// 子机械模组界面数据对象属性定义信息列表，如果不支持返回null
            /// </summary>
            ImeCompPropDefInfoList ISubMachineModulesCabilityDef.UIDataObjProps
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
                this.uiDataObjProps = SubMachineModulesProxyCommand_Server.GetUIDataObjProps(processID, baseInfo.SubMMModel);
            }

            private ImeCompMethodDefInfoList uiCommands = null;
            /// <summary>
            /// 子机械模组界面数据对象命令定义信息列表，如果不支持返回null
            /// </summary>
            ImeCompMethodDefInfoList ISubMachineModulesCabilityDef.UICommands
            {
                get
                {
                    if (uiCommands == null)
                        getSubMMUICommands();
                    return uiCommands;
                }
            }

            private void getSubMMUICommands()
            {
                this.uiCommands = SubMachineModulesProxyCommand_Server.GetUICommands(processID, baseInfo.SubMMModel);
            }

            private DevicePropertyInfoList deviceProps = null;
            /// <summary>
            /// 设备属性列表，提供给设备模板定义时使用
            /// </summary>
            DevicePropertyInfoList ISubMachineModulesCabilityDef.DeviceProps
            {
                get
                {
                    if (deviceProps == null)
                        getDeviceProps();
                    return deviceProps;
                }
            }

            private void getDeviceProps()
            {
                this.deviceProps = SubMachineModulesProxyCommand_Server.GetDeviceProps(processID, baseInfo.SubMMModel);
            }

            /// <summary>
            /// 创建子机械模组定义信息服务接口实例
            /// </summary>
            /// <param name="alias">子机械模组实例别名</param>
            /// <param name="factoryCfgInfo">出厂配置信息</param>
            /// <param name="devicePropValues">设备属性值列表</param>
            /// <returns>子机械模组定义信息服务接口实例</returns>
            ISubMachineModulesDefSvr ISubMachineModulesCabilityDef.CreateISubMachineModulesDefSvr(SubMMAlias alias, byte[] factoryCfgInfo, GFBaseTypePropValueList devicePropValues)
            {
                return new SubMachineModulesDefSvrProxy(processID, this.baseInfo, alias, factoryCfgInfo, devicePropValues);
            }

            internal class SubMachineModulesDefSvrProxy : ISubMachineModulesDefSvr
            {
                private string processID;
                private SubMMBaseInfo baseInfo;
                private SubMMAlias subMMAlias;
                private byte[] factoryCfgInfo;
                private GFBaseTypePropValueList devicePropValues;
                private ISubMachineModulesDefSvrCallBack callBack;

                public SubMachineModulesDefSvrProxy(string processID, SubMMBaseInfo baseInfo, SubMMAlias subMMAlias, byte[] factoryCfgInfo, GFBaseTypePropValueList devicePropValues)
                {
                    this.processID = processID;
                    this.baseInfo = baseInfo;
                    this.subMMAlias = subMMAlias;
                    this.factoryCfgInfo = factoryCfgInfo;
                    this.devicePropValues = devicePropValues;
                }

                #region ISubMachineModulesDefSvr 接口成员
                void ISubMachineModulesDefSvr.Init(ISubMachineModulesDefSvrCallBack callBack)
                {
                    this.callBack = callBack;
                    string instanceName = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_SubMMes()?.Find(this.subMMAlias)?.InstanceName;
                    SubMachineModulesProxyCommand_Server.SubMMDefSvr_Init(processID, this.baseInfo.SubMMModel, this.subMMAlias, instanceName, factoryCfgInfo, devicePropValues);
                }

                Dictionary<string, string> ISubMachineModulesDefSvr.GetSubUIProObjItemNames(ObjInstPropPath objInstPropPath)
                {
                    return SubMachineModulesProxyCommand_Server.GetSubUIProObjItemNames(processID, this.subMMAlias, objInstPropPath);
                }
                #endregion
            }
        }
        #endregion
    }

	/// <summary>
	/// 子机械模组对象管理代理对象
	/// </summary>
	internal class SubMachineModulesObjMngProxy : ISubMachineModulesObjMng
	{
		private string processID;
		private SubMMBaseInfo baseInfo;
		public SubMachineModulesObjMngProxy(string processID, SubMMBaseInfo baseInfo)
		{
			this.processID = processID;
			this.baseInfo = baseInfo;
		}

		/// <summary>
		/// 子机械模组实现对象名称
		/// </summary>
		string ISubMachineModulesObjMng.SubMMObjName 
		{
			get { return string.Empty; }
		}				
	}

    internal class SubMachineModulesObjCmdExecutorMngProxy : ISubMachineModulesObjCmdExecutorMng 
    {
		private string processID;
		private SubMMBaseInfo baseInfo;
		public SubMachineModulesObjCmdExecutorMngProxy(string processID, SubMMBaseInfo baseInfo)
		{
			this.processID = processID;
			this.baseInfo = baseInfo;
		}

		ISubMMCmdExecutor ISubMachineModulesObjCmdExecutorMng.CreateSubMMCmdExecutor(SubMMAlias alias, byte[] factoryCfgInfo)
		{
			return SubMMCmdExecutorProxyMng.CreateSubMMCmdExecutor(processID, baseInfo, alias, Guid.Empty, factoryCfgInfo);
		}

		#region  SubMMCmdExecutorProxy 客户端调用方法实现

		public static void GenNormalEvent(SubMMAlias alias, int eventKind, GFBaseTypeParamValueList eventParam)
		{
			var cmdExector = SubMMCmdExecutorProxyMng.GetSubMMCmdExecutorProxy(alias);
			if (cmdExector == null)
				throw new Exception("不存在子机械模组实例别名对应的子机械模组命令执行对象代理实例");
			cmdExector.DoGenNormalEvent(eventKind, eventParam);
		}

		public static void CabilityEvent(SubMMAlias alias, string eventID, GFBaseTypeParamValueList eventParam)
		{
			var cmdExector = SubMMCmdExecutorProxyMng.GetSubMMCmdExecutorProxy(alias);
			if (cmdExector == null)
				throw new Exception("不存在子机械模组实例别名对应的子机械模组命令执行对象代理实例");
			cmdExector.DoCabilityEvent(eventID, eventParam);
		}

		public static void AlarmEvent(SubMMAlias alias, int eventID, int alarmKind, DateTime raiseTime)
		{
			var cmdExector = SubMMCmdExecutorProxyMng.GetSubMMCmdExecutorProxy(alias);
			if (cmdExector == null)
				throw new Exception("不存在子机械模组实例别名对应的子机械模组命令执行对象代理实例");
			cmdExector.DoAlarmEvent(eventID, alarmKind, raiseTime);
		}

		public static void UIDataObjPropValChangedEvent(SubMMAlias alias, ObjInstPropPath objInstPropPath, GriffinsBaseValue value, DateTime raiseTime)
		{
			var cmdExector = SubMMCmdExecutorProxyMng.GetSubMMCmdExecutorProxy(alias);
			if (cmdExector == null)
				throw new Exception("不存在子机械模组实例别名对应的子机械模组命令执行对象代理实例");
			cmdExector.UIDataObjPropValRW.DoUIDataObjPropValChangedEvent(objInstPropPath, value, raiseTime);
		}

		public static ISubMMCmdExecutorCallBack GetSubMMCmdExecutorCallBack(SubMMAlias alias)
		{
			var cmdExector = SubMMCmdExecutorProxyMng.GetSubMMCmdExecutorProxy(alias);
			if (cmdExector == null)
				throw new Exception("不存在子机械模组实例别名对应的子机械模组命令执行对象代理实例");
			return cmdExector.CallBack;
		}

		#region  SubMMCmdExecutorProxy实例管理对象

		private static class SubMMCmdExecutorProxyMng
		{
			private static ConcurrentDictionary<SubMMAlias, SubMMCmdExecutorProxy> alias_CmdExectorDict = new ConcurrentDictionary<SubMMAlias, SubMMCmdExecutorProxy>();

			public static SubMMCmdExecutorProxy CreateSubMMCmdExecutor(string processID, SubMMBaseInfo mmProcessSubMMInfo, SubMMAlias alias, Guid subMMObjID, byte[] factoryCfgInfo)
			{
				var cmdExector = new SubMMCmdExecutorProxy(processID, mmProcessSubMMInfo, alias, subMMObjID, factoryCfgInfo);
				alias_CmdExectorDict.TryAdd(alias, cmdExector);
				return cmdExector;
			}

			public static SubMMCmdExecutorProxy GetSubMMCmdExecutorProxy(SubMMAlias alias)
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
		///  子机械模组命令执行对象接口代理
		/// </summary>
		private class SubMMCmdExecutorProxy : ISubMMCmdExecutor, ISubMMManualModeCmdExecutor, ISubMMAutoModeCmdExecutor
		{
			private bool opened;
			private string processID;
			private SubMMBaseInfo baseInfo;
			private SubMMAlias alias;
			private Guid subMMObjID;
			private byte[] factoryCfgInfo;
			private ISubMMCmdExecutorCallBack callBack;
			/// <summary>
			/// 代理对象实例句柄
			/// </summary>
			private Guid handle;

			public SubMMCmdExecutorProxy(string processID, SubMMBaseInfo baseInfo, SubMMAlias alias, Guid subMMObjID, byte[] factoryCfgInfo)
			{
				opened = false;
				this.processID = processID;
				this.baseInfo = baseInfo;
				this.alias = alias;
				this.subMMObjID = subMMObjID;
				this.factoryCfgInfo = factoryCfgInfo;
				this.LastUsesTime = DateTime.Now;
				this.callBack = null;
			}

			/// <summary>
			///  最后使用时间
			/// </summary>
			internal DateTime LastUsesTime { get; set; }

			internal ISubMMCmdExecutorCallBack CallBack
			{
				get { return callBack; }
			}

			#region  ISubMMCmdExecutor 接口实现
			/// <summary>
			/// 初始化前，让实现对象处理哪些初始化前需要做的事情
			/// 属性来源于子机械模组能力定义中的设备属性列表定义
			/// 属性值来源于设备模板中编辑
			/// </summary>
			/// <param name="devicePropValues">设备属性值列表</param>
			void ISubMMCmdExecutor.BeforeInit(GFBaseTypePropValueList devicePropValues)
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_BeforeInit(this.processID, this.baseInfo.SubMMModel, this.alias, this.subMMObjID, devicePropValues);
			}

			/// <summary>
			/// 初始化（在创建子机械模组实例后首先调用）
			/// </summary>
			/// <param name="initCfgInfo">初始化参数，null表示缺省值</param>
			/// <param name="callBack">子机械模组运行时回调接口</param>
			void ISubMMCmdExecutor.Init(byte[] initCfgInfo, ISubMMCmdExecutorCallBack callBack)
			{
				this.callBack = callBack;
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_Init(this.processID, this.baseInfo.SubMMModel, this.alias, this.subMMObjID, initCfgInfo, this.factoryCfgInfo);
			}

			/// <summary>
			/// 初始化后
			/// </summary>
			void ISubMMCmdExecutor.AfterInit()
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_AfterInit(this.processID, this.baseInfo.SubMMModel, this.alias);
			}

			/// <summary>
			/// 反初始化
			/// </summary>
			void IDisposable.Dispose()
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_UnInit(this.processID, this.baseInfo.SubMMModel, this.alias);
			}

			ISubMMManualModeCmdExecutor ISubMMCmdExecutor.GetSubMMManualModeCmdExecutor()
			{
				return this;
			}

			ISubMMAutoModeCmdExecutor ISubMMCmdExecutor.GetSubMMAutoModeCmdExecutor()
			{
				return this;
			}

			#endregion

			#region ISubMMManualModeCmdExecutor 接口实现

			/// <summary>
			/// 执行配置时控制命令
			/// </summary>
			/// <param name="cmdID">命令ID</param>
			/// <param name="cmdParam">命令参数</param>
			/// <returns>命令执行结果</returns>
			GFBaseTypeParamValueList ISubMMManualModeCmdExecutor.ExecCtlCmd(string cmdID, GFBaseTypeParamValueList cmdParam)
			{
				return SubMachineModulesProxyCommand_Server.ExecConfigCtlCmd(processID, this.alias, this.subMMObjID, cmdID, cmdParam);
			}

			#endregion

			#region ISubMMAutoModeCmdExecutor 接口实现
			/// <summary>
			/// 准备切换产品配方
			/// </summary>
			void ISubMMAutoModeCmdExecutor.BeforeSwitchPF()
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_BeforeSwitchPF(this.processID, this.alias, this.subMMObjID);
			}
			/// <summary>
			/// 设置产品配方参数
			/// </summary>
			/// <param name="pfCfgInfo">配方参数，null表示缺省值</param>
			void ISubMMAutoModeCmdExecutor.SetPFCfgInfo(byte[] pfCfgInfo)
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_SetPFCfgInfo(this.processID, this.alias, this.subMMObjID, pfCfgInfo);
			}
			/// <summary>
			/// 执行运行时控制命令
			/// </summary>
			/// <param name="cmdID">命令ID</param>
			/// <param name="cmdParam">命令参数</param>
			/// <returns>命令执行结果</returns>
			GFBaseTypeParamValueList ISubMMAutoModeCmdExecutor.ExecRuntimeCtlCmd(string cmdID, GFBaseTypeParamValueList cmdParam)
			{
				return SubMachineModulesProxyCommand_Server.SubMMCmdExec_ExecRuntimeCtlCmd(this.processID, this.alias, this.subMMObjID, cmdID, cmdParam);
			}

			/// <summary>
			/// 是否可以开始工作
			/// </summary>
			/// <param name="reasonMsg">不可以开始工作原因</param>
			/// <returns>True:可以开始工作，False:不可以开始工作</returns>
			bool ISubMMAutoModeCmdExecutor.CanStartWork(out string reasonMsg)
			{
				return SubMachineModulesProxyCommand_Server.SubMMCmdExec_CanStartWork(this.processID, this.alias, this.subMMObjID, out reasonMsg);
			}

			/// <summary>
			/// 通知子机械模组开始工作
			/// </summary>
			void ISubMMAutoModeCmdExecutor.StartWork()
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_StartWork(this.processID, this.alias, this.subMMObjID);
			}
			/// <summary>
			/// 通知子机械模组停止工作
			/// </summary>
			void ISubMMAutoModeCmdExecutor.StopWork()
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_StopWork(this.processID, this.alias, this.subMMObjID);
			}
			/// <summary>
			/// 停止工作后执行
			/// </summary>
			void ISubMMAutoModeCmdExecutor.AfterStopWork()
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_AfterStopWork(this.processID, this.alias, this.subMMObjID);
			}
			/// <summary>
			/// 通知子机械模组暂停工作
			/// </summary>
			void ISubMMAutoModeCmdExecutor.Pause()
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_Pause(this.processID, this.alias, this.subMMObjID);
			}
			/// <summary>
			/// 通知子机械模组恢复工作
			/// </summary>
			void ISubMMAutoModeCmdExecutor.Resume()
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_Resume(this.processID, this.alias, this.subMMObjID);
			}

			/// <summary>
			/// 通知机械模组紧急停止工作
			/// </summary>
			void ISubMMAutoModeCmdExecutor.EStop()
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_EStop(this.processID, this.alias, this.subMMObjID);
			}
			/// <summary>
			/// 接收到子机械模组事件
			/// </summary>
			public event ImeGenNormalEventHandler GenNormalEvent;
			internal void DoGenNormalEvent(int eventKind, GFBaseTypeParamValueList eventParam)
			{
				if (GenNormalEvent != null)
					GenNormalEvent(this, new ImeGenNormalEventArgs(eventKind, eventParam));
			}
			/// <summary>
			/// 子机械模组能力事件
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
			/// 执行命令
			/// </summary>
			/// <param name="methodID">方法ID</param>
			/// <param name="param">方法参数</param>
			/// <returns>返回结果</returns>
			GFBaseTypeParamValueList ISubMMAutoModeCmdExecutor.ExecMethod(string methodID, GFBaseTypeParamValueList param)
			{
				return SubMachineModulesProxyCommand_Server.SubMMCmdExec_ExecMethod(this.processID, this.alias, this.subMMObjID, methodID, param);
			}
			/// <summary>
			/// 异步执行方法
			/// </summary>
			/// <param name="methodID">方法ID</param>
			/// <param name="param">方法参数</param>
			/// <returns>返回结果</returns>
			Task<GFBaseTypeParamValueList> ISubMMAutoModeCmdExecutor.AsynExecMethod(string methodID, GFBaseTypeParamValueList param)
			{
				throw new Exception("不支持子机械模组异步方法的跨进程执行");
			}
			/// <summary>
			/// 执行方法
			/// </summary>
			/// <param name="methodID">方法ID</param>
			/// <param name="param">方法参数</param>
			/// <returns>返回结果</returns>
			GFParamValueList ISubMMAutoModeCmdExecutor.ExecMethod(string methodID, GFParamValueList param)
			{
				throw new Exception("不支持使用GFParamValueList参数值子机械模组方法的跨进程执行");
			}
			/// <summary>
			/// 异步执行方法
			/// </summary>
			/// <param name="methodID">方法ID</param>
			/// <param name="param">方法参数</param>
			/// <returns>返回结果</returns>
			Task<GFParamValueList> ISubMMAutoModeCmdExecutor.AsynExecMethod(string methodID, GFParamValueList param)
			{
				throw new Exception("不支持子机械模组异步方法的跨进程执行");
			}
			/// <summary>
			/// 执行能力方法
			/// </summary>
			/// <param name="methodID">能力方法ID</param>
			/// <param name="param">能力方法参数</param>
			/// <returns>返回结果</returns>
			GFBaseTypeParamValueList ISubMMAutoModeCmdExecutor.ExecCabilityMethod(string methodID, GFBaseTypeParamValueList param)
			{
				return SubMachineModulesProxyCommand_Server.SubMMCmdExec_ExecCabilityMethod(this.processID, this.alias, this.subMMObjID, methodID, param);
			}
			/// <summary>
			/// 异步执行能力方法
			/// </summary>
			/// <param name="methodID">能力方法ID</param>
			/// <param name="param">能力方法参数</param>
			/// <returns>返回结果</returns>
			Task<GFBaseTypeParamValueList> ISubMMAutoModeCmdExecutor.AsynExecCabilityMethod(string methodID, GFBaseTypeParamValueList param)
			{
				throw new Exception("不支持子机械模组异步能力方法的跨进程执行");
			}


			private CompUIDataObjPropValRW uiDataObjPropValRW = null;
			internal CompUIDataObjPropValRW UIDataObjPropValRW
			{
				get
				{
					if (uiDataObjPropValRW == null)
						uiDataObjPropValRW = new CompUIDataObjPropValRW(processID, baseInfo, alias, subMMObjID);
					return uiDataObjPropValRW;
				}
			}
			/// <summary>
			/// 获取界面数据对象属性读写接口实例，如果不支持返回null
			/// </summary>
			/// <returns>界面数据对象属性读写接口实例</returns>
			ICompUIDataObjPropValRW ISubMMAutoModeCmdExecutor.GetUIDataObjPropValRW()
			{
				return UIDataObjPropValRW;
			}

			/// <summary>
			/// 设置设备运行模式
			/// </summary>
			/// <param name="imeRunMode">设备运行模式</param>
			void ISubMMAutoModeCmdExecutor.SetRunMode(ImeRunMode imeRunMode)
			{
				SubMachineModulesProxyCommand_Server.SubMMCmdExec_SetRunMode(this.processID, this.alias, this.subMMObjID, imeRunMode);
			}

			void ISubMMAutoModeCmdExecutor.Avoidance(Vector3 position)
			{
				throw new NotImplementedException();
			}

			#endregion

			#region 内部类型

			internal class CompUIDataObjPropValRW : ICompUIDataObjPropValRW
			{
				private string processID;
				private SubMMBaseInfo baseInfo;
				private SubMMAlias alias;
				private Guid subMMObjID;
				public CompUIDataObjPropValRW(string processID, SubMMBaseInfo baseInfo, SubMMAlias alias, Guid subMMObjID)
				{
					this.processID = processID;
					this.baseInfo = baseInfo;
					this.alias = alias;
					this.subMMObjID = subMMObjID;
				}

				/// <summary>
				///  执行界面数据对象命令
				/// </summary>
				/// <param name="cmdID">命令ID</param>
				/// <param name="cmdParam">命令参数</param>
				/// <returns>命令返回值</returns>
				GFBaseTypeParamValueList ICompUIDataObjPropValRW.ExecUIDataObjCommand(string cmdID, GFBaseTypeParamValueList cmdParam)
				{
					return SubMachineModulesProxyCommand_Server.SubMMCmdExec_ExecUIDataObjCommand(this.processID, this.alias, this.subMMObjID, cmdID, cmdParam);
				}

				/// <summary>
				///  设置界面数据对象属性值
				/// </summary>
				/// <param name="objInstPropPath">属性路径值ID</param>
				/// <param name="value">属性值</param>
				void ICompUIDataObjPropValRW.SetUIDataObjPropPathValue(ObjInstPropPath objInstPropPath, GriffinsBaseValue value)
				{
					SubMachineModulesProxyCommand_Server.SubMMCmdExec_SetUIDataObjPropPathValue(this.processID, this.alias, this.subMMObjID, objInstPropPath, value);
				}
				/// <summary>
				///  设置一组界面数据对象属性路径值
				/// </summary>
				/// <param name="values">属性路径值列表</param>
				void ICompUIDataObjPropValRW.SetUIDataObjPropPathValues(GFBaseTypeObjPropPathValueList values)
				{
					SubMachineModulesProxyCommand_Server.SubMMCmdExec_SetUIDataObjPropPathValues(this.processID, this.alias, this.subMMObjID, values);
				}
				/// <summary>
				///  获取界面数据对象属性路径值
				/// </summary>
				/// <param name="objInstPropPath">属性路径值ID</param>
				/// <returns>属性路径值</returns>
				GriffinsBaseValue ICompUIDataObjPropValRW.GetUIDataObjPropPathValue(ObjInstPropPath objInstPropPath)
				{
					return SubMachineModulesProxyCommand_Server.SubMMCmdExec_GetUIDataObjPropPathValue(this.processID, this.alias, this.subMMObjID, objInstPropPath);
				}
				/// <summary>
				///  获取一组界面数据对象属性路径值
				/// </summary>
				/// <param name="objInstPropPaths">属性路径值ID列表</param>
				/// <returns>属性路径值列表</returns>
				GFBaseTypeObjPropPathValueList ICompUIDataObjPropValRW.GetUIDataObjPropPathValues(ObjInstPropPath[] objInstPropPaths)
				{
					return SubMachineModulesProxyCommand_Server.SubMMCmdExec_GetUIDataObjPropPathValues(this.processID, this.alias, this.subMMObjID, objInstPropPaths);
				}
				/// <summary>
				///  获取所有界面数据对象属性路径值
				/// </summary>
				/// <returns>所有界面数据对象属性路径值列表</returns>
				GFBaseTypeObjPropPathValueList ICompUIDataObjPropValRW.GetAllUIDataObjPropPathValues()
				{
					return SubMachineModulesProxyCommand_Server.SubMMCmdExec_GetAllUIDataObjPropPathValues(this.processID, this.alias, this.subMMObjID);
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
