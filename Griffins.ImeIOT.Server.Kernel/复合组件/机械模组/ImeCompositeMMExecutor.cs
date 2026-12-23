using Griffins.WorkFlow;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 复合机械模组执行对象
    /// </summary>
    internal class ImeCompositeMMExecutor :IMMCmdExecutor, IMMManualModeCmdExecutor, IMMAutoModeCmdExecutor, IImeCompositeMMWorkFlowExecCallBack
    {
        private ImeCompositeMMConfigData imeCompositeMMConfigData;
        private ImeCompositeCompIntfImplInfo imeCompositeCompIntfImplInfo;
        private ImeCompEventDefInfoList cabilityEventDefInfoes;
        private MMAlias mmAlias;

        private IMMCmdExecutorCallBack callBack;

        /// <summary>
        /// 以复合机械模组能力方法ID为主键的对应的复合机械模组方法执行对象字典
        /// </summary>
        private Dictionary<string, ImeCompositeCompMethodExecutor> cabilityMethodExecutorDict;
        /// <summary>
        /// 以复合机械模组普通方法ID为主键的对应的复合机械模组方法执行对象字典
        /// </summary>
        private Dictionary<string, ImeCompositeCompMethodExecutor> normalMethodExecutorDict;

        /// <summary>
        /// 以子机械模组实例内部别名为主键的对应的复合机械模组能力(普通)事件执行对象字典
        /// </summary>
        private Dictionary<InnerAlias, Dictionary<string, ImeCompositeCompSubCompEventExecutor>> eventExecutorDictDict;

        public ImeCompositeMMExecutor(ImeCompositeMMConfigData imeCompositeMMConfigData, MMAlias alias, string branchID)
        {
            this.imeCompositeMMConfigData = imeCompositeMMConfigData;
            this.mmAlias = alias;
            this.cabilityEventDefInfoes = imeCompositeMMConfigData.IntfDefInfo.GetAllCabilityEventDefInfoes();
            this.imeCompositeCompIntfImplInfo = imeCompositeMMConfigData.IntfImplInfoes.Find(branchID);
            if (imeCompositeCompIntfImplInfo == null)
                throw new Exception($"不存在版本{branchID}对应的复合机械模组接口实现信息");
        }

		#region IImeCompositeMMWorkFlowExecCallBack 接口实现

		AutoResetEvent IWorkFlowCallBackBase.GetSyncObj(Guid syncObjID)
		{
			return SyncPoolManager.Instance.GetCurrentPool().GetSyncObj(syncObjID);
		}

		object IWorkFlowCallBackBase.ExecGenCommand(string cmdCategoryID, string cmdID, object cmdArgs, IWorkFlowActivityCallBack iWorkFlowActivityCallBack)
		{
			throw new NotImplementedException();
		}

		#endregion

		/// <summary>
		/// 获取指定的子机械模组能力事件的定义信息
		/// </summary>
		/// <param name="innerAlias">机械模组实例别名</param>
		/// <param name="eventID">事件ID</param>
		/// <returns>指定的子机械模组能力事件的定义信息</returns>
		private ImeCompEventDefInfo getSubMMEventDefInfo(InnerAlias innerAlias, string eventID)
        {
            SubMMAlias subMMAlias = MMRunMngMain.GetSubMMAlias(mmAlias, innerAlias, out bool isSubMM);
            if (subMMAlias == SubMMAlias.Unknown)
                throw new Exception("不存在复合机械模组内部别名对应的子机械模组实例");

            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
            if (!subMMRunInfo.HasCreated)
                throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
            return subMMRunInfo.GetCabilityEventDefInfo(eventID);
        }

        #region IMMCmdExecutor 接口实现
        /// <summary>
        /// 初始化前，让实现对象处理哪些初始化前需要做的事情
        /// </summary>
        void IMMCmdExecutor.BeforeInit()
        {

        }
		/// <summary>
		/// 初始化（在创建机械模组实例后首先调用）
		/// </summary>
		/// <param name="initCfgInfo">初始化参数，null表示缺省值</param>
		/// <param name="callBack">机械模组运行时回调接口</param>
		void IMMCmdExecutor.Init(byte[] initCfgInfo, IMMCmdExecutorCallBack callBack)
        {
            this.callBack = callBack;
            fillDict();
        }
        private void fillDict()
        {
            cabilityMethodExecutorDict = new Dictionary<string, ImeCompositeCompMethodExecutor>();
            foreach (var cabilityMethodImplInfo in imeCompositeCompIntfImplInfo.CabilityMethodImplInfoes)
            {
                ImeCompMethodDefInfo mmCabilityMethodDefInfo = imeCompositeMMConfigData.IntfDefInfo.CabilityMethodDefInfoes.Find(cabilityMethodImplInfo.MethodID);
                cabilityMethodExecutorDict[cabilityMethodImplInfo.MethodID] = new ImeCompositeCompMethodExecutor(this, mmCabilityMethodDefInfo, cabilityMethodImplInfo);
            }

            normalMethodExecutorDict = new Dictionary<string, ImeCompositeCompMethodExecutor>();
            foreach (var normalMethodImplInfo in imeCompositeCompIntfImplInfo.NormalMethodImplInfoes)
            {
                ImeCompMethodDefInfo mmNormalMethodDefInfo = imeCompositeMMConfigData.IntfDefInfo.NormalMethodDefInfoes.Find(normalMethodImplInfo.MethodID);
                cabilityMethodExecutorDict[normalMethodImplInfo.MethodID] = new ImeCompositeCompMethodExecutor(this, mmNormalMethodDefInfo, normalMethodImplInfo);
            }

            eventExecutorDictDict = new Dictionary<InnerAlias, Dictionary<string, ImeCompositeCompSubCompEventExecutor>>();
            if (this.imeCompositeCompIntfImplInfo.SubCompEventExecInfoes != null)
            {
                foreach (var subCompEventExecInfo in this.imeCompositeCompIntfImplInfo.SubCompEventExecInfoes)
                {
                    Dictionary<string, ImeCompositeCompSubCompEventExecutor> eventExecutorDict;
                    if (eventExecutorDictDict.ContainsKey(subCompEventExecInfo.InnerAlias))
                        eventExecutorDict = eventExecutorDictDict[subCompEventExecInfo.InnerAlias];
                    else
                    {
                        eventExecutorDict = new Dictionary<string, ImeCompositeCompSubCompEventExecutor>();
                        eventExecutorDictDict[subCompEventExecInfo.InnerAlias] = eventExecutorDict;
                    }
                    ImeCompEventDefInfo imeEventDefInfo = getSubMMEventDefInfo(subCompEventExecInfo.InnerAlias, subCompEventExecInfo.SubMM_BscEventID);
                    if (imeEventDefInfo == null)
                        throw new Exception($"不存在指定的子机械模组{subCompEventExecInfo.InnerAlias}能力事件{subCompEventExecInfo.SubMM_BscEventID}的定义信息");
                    eventExecutorDict[subCompEventExecInfo.SubMM_BscEventID] = new ImeCompositeCompSubCompEventExecutor(this, subCompEventExecInfo.ExecDescData, imeEventDefInfo.EventParamDefInfoes);
                }
            }
        }

        /// <summary>
        /// 反初始化
        /// </summary>
        void IDisposable.Dispose()
        {
            if (cabilityMethodExecutorDict != null)
            {
                foreach (var executor in cabilityMethodExecutorDict.Values)
                {
                    executor.Dispose();
                }
                cabilityMethodExecutorDict.Clear();
            }
            if (normalMethodExecutorDict != null)
            {
                foreach (var executor in normalMethodExecutorDict.Values)
                {
                    executor.Dispose();
                }
                normalMethodExecutorDict.Clear();
            }
            if (eventExecutorDictDict != null && eventExecutorDictDict.Values != null)
            {
                foreach (var executors in eventExecutorDictDict.Values)
                {
                    foreach (var executor in executors.Values)
                    {
                        executor.Dispose();
                    }
                }
                eventExecutorDictDict.Clear();
            }
        }

		/// <summary>
		/// 初始化后
		/// </summary>
		void IMMCmdExecutor.AfterInit()
		{

		}

		IMMManualModeCmdExecutor IMMCmdExecutor.GetMMManualModeCmdExecutor()
		{
            return this;
		}

		IMMAutoModeCmdExecutor IMMCmdExecutor.GetMMAutoModeCmdExecutor()
		{
			return this;
		}

		#region IMMManualModeCmdExecutor 接口实现

		/// <summary>                      
		/// 执行配置时控制命令
		/// </summary>
		/// <param name="cmdID">命令ID</param>
		/// <param name="cmdParam">命令参数</param>
		/// <returns>命令执行结果</returns>
		GFBaseTypeParamValueList IMMManualModeCmdExecutor.ExecCtlCmd(string cmdID, GFBaseTypeParamValueList cmdParam) 
        {
			throw new NotSupportedException();
		}

		#endregion IMMManualModeCmdExecutor 接口实现

		#region IMMAutoModeCmdExecutor 接口实现

		/// <summary>
		/// 准备切换产品配方
		/// </summary>
		void IMMAutoModeCmdExecutor.BeforeSwitchPF()
        {
        }
        /// <summary>
        /// 设置产品配方参数
        /// </summary>
        /// <param name="pfCfgInfo">配方参数，null表示缺省值</param>
        void IMMAutoModeCmdExecutor.SetPFCfgInfo(byte[] pfCfgInfo)
        {
            //复合机械模组不支持该接口，所以忽略
        }

        /// <summary>
        /// 是否可以开始工作
        /// </summary>
        /// <param name="reasonMsg">不可以开始工作原因</param>
        /// <returns>True:可以开始工作，False:不可以开始工作</returns>
        bool IMMAutoModeCmdExecutor.CanStartWork(out string reasonMsg) 
        {
            reasonMsg = string.Empty;
			return true;
        }

		/// <summary>
		/// 通知机械模组开始工作
		/// </summary>
		void IMMAutoModeCmdExecutor.StartWork()
        {
        }
        /// <summary>
        /// 通知机械模组停止工作
        /// </summary>
        void IMMAutoModeCmdExecutor.StopWork()
        {
        }
        /// <summary>
        /// 停止工作后执行
        /// </summary>
        void IMMAutoModeCmdExecutor.AfterStopWork()
        {
        }
        /// <summary>
        /// 通知机械模组暂停工作
        /// </summary>
        void IMMAutoModeCmdExecutor.Pause()
        {
        }
        /// <summary>
        /// 通知机械模组恢复工作
        /// </summary>
        void IMMAutoModeCmdExecutor.Resume()
        {
        }

		/// <summary>
		/// 通知机械模组紧急停止工作
		/// </summary>
		void IMMAutoModeCmdExecutor.EStop()
		{
			
		}
		/// <summary>
		/// 接收到机械模组事件
		/// </summary>
		public event ImeGenNormalEventHandler GenNormalEvent;
        /// <summary>
        /// 机械模组能力事件
        /// </summary>
        public event ImeCabilityEventHandler CabilityEvent;
        /// <summary>
        /// 告警事件
        /// </summary>
        public event ImeAlarmEventHandler AlarmEvent;
        /// <summary>
        /// 执行方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        GFBaseTypeParamValueList IMMAutoModeCmdExecutor.ExecMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (!normalMethodExecutorDict.ContainsKey(methodID))
                throw new Exception("该复合机械模组不存在该普通方法");
            return normalMethodExecutorDict[methodID].ExecBeginMethod(param);
        }

        /// <summary>
        /// 执行方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        GFParamValueList IMMAutoModeCmdExecutor.ExecMethod(string methodID, GFParamValueList param)
        {
            throw new NotSupportedException("复合机械模组不支持使用GFParamValueList参数的方法");
        }

        /// <summary>
        /// 执行能力方法
        /// </summary>
        /// <param name="methodID">能力方法ID</param>
        /// <param name="param">能力方法参数</param>
        /// <returns>返回结果</returns>
        GFBaseTypeParamValueList IMMAutoModeCmdExecutor.ExecCabilityMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (!cabilityMethodExecutorDict.ContainsKey(methodID))
                throw new Exception("该复合机械模组不存在该能力方法");
            return cabilityMethodExecutorDict[methodID].ExecBeginMethod(param);
        }

        /// <summary>
        ///  执行接收到所属的子机械模组事件
        /// </summary>
        /// <param name="innerAlias">子机械模组内部别名</param>
        /// <param name="eventID">事件ID</param>
        /// <param name="eventParam">事件参数（和事件ID对应的Json字符串）</param>
        void IMMAutoModeCmdExecutor.ExecSubMMEvent(InnerAlias innerAlias, int eventID, GFBaseTypeParamValueList eventParam)
        {
            //复合机械模组不处理任何子机械模组的普通事件
        }
       
        /// <summary>
        ///  执行接收到所属的子机械模组能力事件
        /// </summary>
        /// <param name="innerAlias">子机械模组内部别名</param>
        /// <param name="eventID">能力事件ID</param>
        /// <param name="eventParam">能力事件参数（和能力事件ID对应的Json字符串）</param>
        void IMMAutoModeCmdExecutor.ExecSubMMCabilityEvent(InnerAlias innerAlias, string eventID, GFBaseTypeParamValueList eventParam)
        {
            if (eventExecutorDictDict.ContainsKey(innerAlias))
            {
                if (eventExecutorDictDict[innerAlias].ContainsKey(eventID))
                    eventExecutorDictDict[innerAlias][eventID].AsynExec(eventParam);
            }
        }


        /// <summary>
        /// 执行运行时控制命令
        /// </summary>
        /// <param name="cmdID">命令ID</param>
        /// <param name="cmdParam">命令参数</param>
        /// <returns>命令执行结果</returns>
        GFBaseTypeParamValueList IMMAutoModeCmdExecutor.ExecRuntimeCtlCmd(string cmdID, GFBaseTypeParamValueList cmdParam)
        {
            //复合机械模组不支持该接口，所以忽略
            return null;
        }

        /// <summary>
        /// 获取界面数据对象属性读写接口实例，如果不支持返回null
        /// </summary>
        /// <returns>界面数据对象属性读写接口实例</returns>
        ICompUIDataObjPropValRW IMMAutoModeCmdExecutor.GetUIDataObjPropValRW()
        {
            //不支持返回null
            return null;
        }

        /// <summary>
        /// 设置设备运行模式
        /// </summary>
        /// <param name="imeRunMode">设备运行模式</param>
        void IMMAutoModeCmdExecutor.SetRunMode(ImeRunMode imeRunMode) 
        {
        
        }
		#endregion IMMAutoModeCmdExecutor 接口实现

		#endregion
	}


}
