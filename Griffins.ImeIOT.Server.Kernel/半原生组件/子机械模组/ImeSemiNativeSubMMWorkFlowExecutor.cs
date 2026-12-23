using Griffins.WorkFlow;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 半原生子机械模组工作流执行对象
    /// </summary>
    internal class ImeSemiNativeSubMMWorkFlowExecutor : ICompMethodExecCallBack,IDisposable
	{
        private ImeSemiNativeSubMMConfigData imeSemiNativeSubMMConfigData;
        private ImeSemiNativeCompFlowImplInfo imeSemiNativeCompFlowImplInfo;
        private SubMMAlias alias;

        /// <summary>
        /// 以流程ID为主键的对应的半原生组件流程执行对象字典
        /// </summary>
        private Dictionary<string, ImeCompFlowExecutor> flowExecutorDict;


		public ImeSemiNativeSubMMWorkFlowExecutor(SubMMModel subMMModel, string branchID, SubMMAlias alias)
		{
			this.imeSemiNativeSubMMConfigData = getImeSemiNativeSubMMConfigData(subMMModel);
			this.alias = alias;

			this.imeSemiNativeCompFlowImplInfo = imeSemiNativeSubMMConfigData.FlowImplInfoes.Find(branchID);
			if (imeSemiNativeCompFlowImplInfo == null)
				throw new Exception($"不存在版本{branchID}对应的半原生机械模组流程实现信息");
			fillDict();
		}

        private ImeSemiNativeSubMMConfigData getImeSemiNativeSubMMConfigData(SubMMModel subMMModel)
        {
            var configData = ImeSemiNativeSubMMWorkFlowManager.GetImeSemiNativeSubMMConfigData(subMMModel);
            if (configData == null)
                throw new Exception($"不存在子机械模组型号{subMMModel}对应的半原生子机械模组配置数据");
            return configData;
        }

		private void fillDict()
		{
			flowExecutorDict = new Dictionary<string, ImeCompFlowExecutor>();
			foreach (var flowExecInfo in imeSemiNativeCompFlowImplInfo.FlowExecInfoes)
			{
				flowExecutorDict[flowExecInfo.FlowID] = new ImeCompFlowExecutor(ImeCompKind.SubMM, this.alias.ToString(), this, flowExecInfo);
			}
		}

        /// <summary>
        /// 异步执行工作流
        /// </summary>
        /// <param name="flowID">工作流ID</param>
        /// <param name="param">输入参数</param>
        /// <returns>返回结果</returns>
        public Task<GFBaseTypeParamValueList> AsynRun(string flowID, GFBaseTypeParamValueList param)
        {
            if (flowExecutorDict.ContainsKey(flowID))
                return flowExecutorDict[flowID].AsyncRun(param);
            throw new Exception("不存在工作流ID对应的工作流");
        }

        /// <summary>
        /// 执行工作流
        /// </summary>
        /// <param name="flowID">工作流ID</param>
        /// <param name="param">输入参数</param>
        /// <returns>返回结果</returns>
        public GFBaseTypeParamValueList Run(string flowID, GFBaseTypeParamValueList param)
        {
            if (flowExecutorDict.ContainsKey(flowID))
                return flowExecutorDict[flowID].Run(param);
            throw new Exception("不存在工作流ID对应的工作流");
        }

		/// <summary>
		/// 释放
		/// </summary>
		public void Dispose() 
		{
			foreach (ImeCompFlowExecutor imeCompFlowExecutor in flowExecutorDict.Values) 
			{
				imeCompFlowExecutor.Dispose();
			}
			flowExecutorDict.Clear();
		}

		#region ICompMethodExecCallBack 接口成员

		#region  机械模组 

		/// <summary>
		/// 执行机械模组方法
		/// </summary>
		/// <param name="mmAlias">机械模组实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		///  <returns>返回结果</returns>
		GFBaseTypeParamValueList ICompMethodExecCallBack.ExecMMMethod(MMAlias mmAlias, string methodID, GFBaseTypeParamValueList param)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// 执行机械模组方法
		/// </summary>
		/// <param name="mmAlias">机械模组实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		///  <returns>返回结果</returns>
		GFParamValueList ICompMethodExecCallBack.ExecMMMethod(MMAlias mmAlias, string methodID, GFParamValueList param)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// 执行机械模组能力方法
		/// </summary>
		/// <param name="mmAlias">机械模组实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>错误码（0：成功， 其它：错误）</returns>
		void ICompMethodExecCallBack.ExecMMCabilityMethod(MMAlias mmAlias, string methodID, GFBaseTypeParamValueList param)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// 执行机械模组能力方法
		/// </summary>
		/// <param name="mmAlias">机械模组实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>错误码（0：成功， 其它：错误）</returns>
		GFBaseTypeParamValueList ICompMethodExecCallBack.ExecMMCabilityMethodSync(MMAlias mmAlias, string methodID, GFBaseTypeParamValueList param)
		{
			throw new NotSupportedException();
		}

		#endregion

		#region  子机械模组（复合子机械模组）

		/// <summary>
		/// 执行子机械模组（复合子机械模组）方法
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		GFBaseTypeParamValueList ICompMethodExecCallBack.ExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
		{
			return MMRunMngMain.ExecSubMMMethod(subMMAlias, methodID, param);
		}

		/// <summary>
		/// 异步执行子机械模组（复合子机械模组）方法
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		Task<GFBaseTypeParamValueList> ICompMethodExecCallBack.AsynExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
		{
			return MMRunMngMain.AsynExecSubMMMethod(subMMAlias, methodID, param);
		}

		/// <summary>
		/// 执行子机械模组（复合子机械模组）方法
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		GFParamValueList ICompMethodExecCallBack.ExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFParamValueList param)
		{
			return MMRunMngMain.ExecSubMMMethod(subMMAlias, methodID, param);
		}

		/// <summary>
		/// 异步执行子机械模组（复合子机械模组）方法
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		Task<GFParamValueList> ICompMethodExecCallBack.AsynExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFParamValueList param)
		{
			return MMRunMngMain.AsynExecSubMMMethod(subMMAlias, methodID, param);
		}

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		void ICompMethodExecCallBack.ExecSubMMCabilityMethod(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
		{
			MMRunMngMain.ExecSubMMCabilityMethod(subMMAlias, methodID, param);
		}

		/// <summary>
		/// 同步执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		GFBaseTypeParamValueList ICompMethodExecCallBack.ExecSubMMCabilityMethodSync(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
		{
			return MMRunMngMain.ExecSubMMCabilityMethodSync(subMMAlias, methodID, param);
		}

		/// <summary>
		/// 执行内部子机械模组（复合子机械模组）方法
		/// </summary>
		/// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		GFBaseTypeParamValueList ICompMethodExecCallBack.ExecInnerSubMMMethod(InnerAlias innerAlias, string methodID, GFBaseTypeParamValueList param)
		{
			throw new NotSupportedException();
		}
		/// <summary>
		/// 异步执行内部子机械模组（复合子机械模组）方法
		/// </summary>
		/// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		Task<GFBaseTypeParamValueList> ICompMethodExecCallBack.AsynExecInnerSubMMMethod(InnerAlias innerAlias, string methodID, GFBaseTypeParamValueList param)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// 执行内部子机械模组（复合子机械模组）方法
		/// </summary>
		/// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		GFParamValueList ICompMethodExecCallBack.ExecInnerSubMMMethod(InnerAlias innerAlias, string methodID, GFParamValueList param)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// 异步执行内部子机械模组（复合子机械模组）方法
		/// </summary>
		/// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		Task<GFParamValueList> ICompMethodExecCallBack.AsynExecInnerSubMMMethod(InnerAlias innerAlias, string methodID, GFParamValueList param)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		void ICompMethodExecCallBack.ExecInnerSubMMCabilityMethod(InnerAlias innerAlias, string methodID, GFBaseTypeParamValueList param)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// 同步执行内部子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		GFBaseTypeParamValueList ICompMethodExecCallBack.ExecInnerSubMMCabilityMethodSync(InnerAlias innerAlias, string methodID, GFBaseTypeParamValueList param)
		{
			throw new NotSupportedException();
		}
		#endregion
		
		#endregion

		#region IWorkFlowCallBackBase 接口成员

		AutoResetEvent IWorkFlowCallBackBase.GetSyncObj(Guid syncObjID)
		{
			return SyncPoolManager.Instance.GetCurrentPool().GetSyncObj(syncObjID);
		}

		object IWorkFlowCallBackBase.ExecGenCommand(string cmdCategoryID, string cmdID, object cmdArgs, IWorkFlowActivityCallBack iWorkFlowActivityCallBack)
		{
			throw new NotImplementedException();
		}
		#endregion 
	}
}
