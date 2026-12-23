using Griffins.WorkFlow;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 复合子机械模组执行对象
    /// </summary>
    internal class ImeCompositeSubMMExecutor : ISubMMCmdExecutor, ISubMMManualModeCmdExecutor, ISubMMAutoModeCmdExecutor, IImeCompositeSubMMWorkFlowExecCallBack
    {
        private ImeCompositeSubMMConfigData imeCompositeSubMMConfigData;
        private ImeCompositeCompIntfImplInfo imeCompositeCompIntfImplInfo;
        private ImeCompEventDefInfoList cabilityEventDefInfoes;
        private SubMMAlias compositeSubMMAlias;

        private ISubMMCmdExecutorCallBack callBack;

        /// <summary>
        /// 以复合子机械模组能力方法ID为主键的对应的复合子机械模组方法执行对象字典
        /// </summary>
        private Dictionary<string, ImeCompositeCompMethodExecutor> cabilityMethodExecutorDict;
        /// <summary>
        /// 以复合子机械模组普通方法ID为主键的对应的复合子机械模组方法执行对象字典
        /// </summary>
        private Dictionary<string, ImeCompositeCompMethodExecutor> normalMethodExecutorDict;

        /// <summary>
        /// 以子机械模组实例内部别名为主键的对应的复合子机械模组能力(普通)事件执行对象字典
        /// </summary>
        private Dictionary<InnerAlias, Dictionary<string, ImeCompositeCompSubCompEventExecutor>> eventExecutorDictDict;

        public ImeCompositeSubMMExecutor(ImeCompositeSubMMConfigData imeCompositeSubMMConfigData, SubMMAlias alias, string branchID)
        {
            this.imeCompositeSubMMConfigData = imeCompositeSubMMConfigData;
            this.compositeSubMMAlias = alias;
            this.cabilityEventDefInfoes = imeCompositeSubMMConfigData.IntfDefInfo.GetAllCabilityEventDefInfoes();
            this.imeCompositeCompIntfImplInfo = imeCompositeSubMMConfigData.IntfImplInfoes.Find(branchID);
            if (imeCompositeCompIntfImplInfo == null)
                throw new Exception($"不存在分支{branchID}对应的复合子机械模组接口实现信息");
        }

		#region IImeCompositeSubMMWorkFlowExecCallBack 接口实现

		/// <summary>
		/// 获取指定的子机械模组能力事件的定义信息
		/// </summary>
		/// <param name="innerAlias">机械模组实例别名</param>
		/// <param name="eventID">事件ID</param>
		/// <returns>指定的子机械模组能力事件的定义信息</returns>
		private ImeCompEventDefInfo getSubMM_BscEventDefInfo(InnerAlias innerAlias, string eventID)
        {
            SubMMAlias subMMAlias = MMRunMngMain.GetSubMMAlias(this.compositeSubMMAlias, innerAlias, out bool isSubMM);
            if (subMMAlias == SubMMAlias.Unknown)
                throw new Exception("不存在复合子机械模组内部别名对应的子机械模组实例");

            SubMMRunInfo subMMRunInfo = ImeMMRunInfoBuffer.GetSubMMRunInfo(subMMAlias);
            if (subMMRunInfo == null)
                throw new Exception("不存在子机械模组实例别名对应的子机械模组运行信息");
            if (!subMMRunInfo.HasCreated)
                throw new Exception("子机械模组实例别名对应的子机械模组运行实例还没有创建成功");
            return subMMRunInfo.GetCabilityEventDefInfo(eventID);

        }

		AutoResetEvent IWorkFlowCallBackBase.GetSyncObj(Guid syncObjID)
		{
			return SyncPoolManager.Instance.GetCurrentPool().GetSyncObj(syncObjID);
		}

		object IWorkFlowCallBackBase.ExecGenCommand(string cmdCategoryID, string cmdID, object cmdArgs, IWorkFlowActivityCallBack iWorkFlowActivityCallBack)
		{
			throw new NotImplementedException();
		}

        #endregion

		#region ISubMMCmdExecutor 接口实现

		/// <summary>
		/// 初始化前，让实现对象处理哪些初始化前需要做的事情
		/// 属性来源于子机械模组能力定义中的设备属性列表定义
		/// 属性值来源于设备模板中编辑
		/// </summary>
		/// <param name="devicePropValues">设备属性值列表</param>
		void ISubMMCmdExecutor.BeforeInit(GFBaseTypePropValueList devicePropValues) 
        {

		}

        /// <summary>
        /// 初始化（在创建子机械模组实例后首先调用）
        /// </summary>
        /// <param name="initCfgInfo">初始化参数，null表示缺省值</param>
        /// <param name="callBack">子机械模组（复合子机械模组）运行时回调接口</param>
        void ISubMMCmdExecutor.Init(byte[] initCfgInfo, ISubMMCmdExecutorCallBack callBack)
        {
            this.callBack = callBack;

            fillDict();
        }
        private void fillDict()
        {
            cabilityMethodExecutorDict = new Dictionary<string, ImeCompositeCompMethodExecutor>();
            foreach (var cabilityMethodImplInfo in imeCompositeCompIntfImplInfo.CabilityMethodImplInfoes)
            {
                ImeCompMethodDefInfo mmCabilityMethodDefInfo = imeCompositeSubMMConfigData.IntfDefInfo.CabilityMethodDefInfoes.Find(cabilityMethodImplInfo.MethodID);
                cabilityMethodExecutorDict[cabilityMethodImplInfo.MethodID] = new ImeCompositeCompMethodExecutor(this, mmCabilityMethodDefInfo, cabilityMethodImplInfo);
            }

            normalMethodExecutorDict = new Dictionary<string, ImeCompositeCompMethodExecutor>();
            foreach (var normalMethodImplInfo in imeCompositeCompIntfImplInfo.NormalMethodImplInfoes)
            {
                ImeCompMethodDefInfo mmNormalMethodDefInfo = imeCompositeSubMMConfigData.IntfDefInfo.NormalMethodDefInfoes.Find(normalMethodImplInfo.MethodID);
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
                    ImeCompEventDefInfo imeEventDefInfo = getSubMM_BscEventDefInfo(subCompEventExecInfo.InnerAlias, subCompEventExecInfo.SubMM_BscEventID);
                    if (imeEventDefInfo == null)
                        throw new Exception($"不存在指定的子机械模组{subCompEventExecInfo.InnerAlias}能力事件{subCompEventExecInfo.SubMM_BscEventID}的定义信息");
                    eventExecutorDict[subCompEventExecInfo.SubMM_BscEventID] = new ImeCompositeCompSubCompEventExecutor(this, subCompEventExecInfo.ExecDescData, imeEventDefInfo.EventParamDefInfoes);
                }
            }
        }

		/// <summary>
		/// 初始化后
		/// </summary>
		void ISubMMCmdExecutor.AfterInit()
		{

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

		ISubMMManualModeCmdExecutor ISubMMCmdExecutor.GetSubMMManualModeCmdExecutor()
		{
            return this;
		}

        ISubMMAutoModeCmdExecutor ISubMMCmdExecutor.GetSubMMAutoModeCmdExecutor()
        {
            return this;
        }

		#region ISubMMManualModeCmdExecutor 接口实现

		/// <summary>
		/// 执行配置时控制命令
		/// </summary>
		/// <param name="cmdID">命令ID</param>
		/// <param name="cmdParam">命令参数</param>
		/// <returns>命令执行结果</returns>
		GFBaseTypeParamValueList ISubMMManualModeCmdExecutor.ExecCtlCmd(string cmdID, GFBaseTypeParamValueList cmdParam) 
        {
            throw new NotImplementedException();
        }

		#endregion ISubMMManualModeCmdExecutor 接口实现

		#region ISubMMAutoModeCmdExecutor 接口实现

		/// <summary>
		/// 准备切换产品配方
		/// </summary>
		void ISubMMAutoModeCmdExecutor.BeforeSwitchPF()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 设置产品配方参数
        /// </summary>
        /// <param name="pfCfgInfo">配方参数，null表示缺省值</param>
        void ISubMMAutoModeCmdExecutor.SetPFCfgInfo(byte[] pfCfgInfo)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 执行运行时控制命令
        /// </summary>
        /// <param name="cmdID">命令ID</param>
        /// <param name="cmdParam">命令参数</param>
        /// <returns>命令执行结果</returns>
        GFBaseTypeParamValueList ISubMMAutoModeCmdExecutor.ExecRuntimeCtlCmd(string cmdID, GFBaseTypeParamValueList cmdParam)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 是否可以开始工作
        /// </summary>
        /// <param name="reasonMsg">不可以开始工作原因</param>
        /// <returns>True:可以开始工作，False:不可以开始工作</returns>
        bool ISubMMAutoModeCmdExecutor.CanStartWork(out string reasonMsg) 
        {
			throw new NotImplementedException();
		}

		/// <summary>
		/// 通知子机械模组开始工作
		/// </summary>
		void ISubMMAutoModeCmdExecutor.StartWork()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 通知子机械模组停止工作
        /// </summary>
        void ISubMMAutoModeCmdExecutor.StopWork()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 停止工作后执行
        /// </summary>
        void ISubMMAutoModeCmdExecutor.AfterStopWork()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 通知子机械模组暂停工作
        /// </summary>
        void ISubMMAutoModeCmdExecutor.Pause()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 通知子机械模组恢复工作
        /// </summary>
        void ISubMMAutoModeCmdExecutor.Resume()
        {
            throw new NotImplementedException();
        }

		/// <summary>
		/// 通知子机械模组紧急停止工作
		/// </summary>
		void ISubMMAutoModeCmdExecutor.EStop()
		{
			throw new NotImplementedException();
		}
		/// <summary>
		/// 通用普通事件
		/// </summary>
		public event ImeGenNormalEventHandler GenNormalEvent;
        /// <summary>
        /// 子机械模组能力事件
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
        GFBaseTypeParamValueList ISubMMAutoModeCmdExecutor.ExecMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (!normalMethodExecutorDict.ContainsKey(methodID))
                throw new Exception("该复合子机械模组不存在该普通方法");
            return normalMethodExecutorDict[methodID].ExecBeginMethod(param);

        }
        /// <summary>
        /// 异步执行方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        Task<GFBaseTypeParamValueList> ISubMMAutoModeCmdExecutor.AsynExecMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (!normalMethodExecutorDict.ContainsKey(methodID))
                throw new Exception("该复合子机械模组不存在该普通方法");
            return Task.Run(() =>
            {
                return normalMethodExecutorDict[methodID].ExecBeginMethod(param);
            });
        }
        /// <summary>
        /// 执行方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        GFParamValueList ISubMMAutoModeCmdExecutor.ExecMethod(string methodID, GFParamValueList param)
        {
            throw new NotSupportedException("复合子机械模组不支持使用GFParamValueList参数的方法");
        }
        /// <summary>
        /// 异步执行方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        Task<GFParamValueList> ISubMMAutoModeCmdExecutor.AsynExecMethod(string methodID, GFParamValueList param)
        {
            throw new NotSupportedException("复合子机械模组不支持使用GFParamValueList参数的方法");
        }
        /// <summary>
        /// 执行能力方法
        /// </summary>
        /// <param name="methodID">能力方法ID</param>
        /// <param name="param">能力方法参数</param>
        /// <returns>返回结果</returns>
        GFBaseTypeParamValueList ISubMMAutoModeCmdExecutor.ExecCabilityMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (!cabilityMethodExecutorDict.ContainsKey(methodID))
                throw new Exception("该复合子机械模组不存在该能力方法");
            return cabilityMethodExecutorDict[methodID].ExecBeginMethod(param);
        }
        /// <summary>
        /// 执行能力方法
        /// </summary>
        /// <param name="methodID">能力方法ID</param>
        /// <param name="param">能力方法参数</param>
        /// <returns>返回结果</returns>
        Task<GFBaseTypeParamValueList> ISubMMAutoModeCmdExecutor.AsynExecCabilityMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (!cabilityMethodExecutorDict.ContainsKey(methodID))
                throw new Exception("该复合子机械模组不存在该能力方法");
            return Task.Run(() =>
            {
                return cabilityMethodExecutorDict[methodID].ExecBeginMethod(param);
            });
        }

        /// <summary>
        /// 获取界面数据对象属性读写接口实例，如果不支持返回null
        /// </summary>
        /// <returns>界面数据对象属性读写接口实例</returns>
        ICompUIDataObjPropValRW ISubMMAutoModeCmdExecutor.GetUIDataObjPropValRW()
        {
            //不支持返回null
            return null;
        }

        /// <summary>
        /// 设置设备运行模式
        /// </summary>
        /// <param name="imeRunMode">设备运行模式</param>
        void ISubMMAutoModeCmdExecutor.SetRunMode(ImeRunMode imeRunMode) 
        {
            
        }

		void ISubMMAutoModeCmdExecutor.Avoidance(Vector3 position)
		{
			throw new NotImplementedException();
		}

		#endregion ISubMMAutoModeCmdExecutor 接口实现

		#endregion
	}


}
