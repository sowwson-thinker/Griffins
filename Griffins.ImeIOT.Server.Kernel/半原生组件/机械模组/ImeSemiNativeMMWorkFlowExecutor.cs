using Griffins.WorkFlow;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;


namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 半原生机械模组执行对象
	/// </summary>
	internal class ImeSemiNativeMMWorkFlowExecutor : ICompMethodExecCallBack, IDisposable
	{
		private ImeSemiNativeMMConfigData imeSemiNativeMMConfigData;
		private ImeSemiNativeCompFlowImplInfo imeSemiNativeCompFlowImplInfo;
		private MMAlias mmAlias;

		/// <summary>
		/// 以流程ID为主键的对应的半原生组件流程执行对象字典
		/// </summary>
		private Dictionary<string, ImeCompFlowExecutor> flowExecutorDict;


		public ImeSemiNativeMMWorkFlowExecutor(MMNumber mmNumber, string branchID, MMAlias mmAlias)
		{
			this.imeSemiNativeMMConfigData = getImeSemiNativeMMConfigData(mmNumber);
			this.mmAlias = mmAlias;

			this.imeSemiNativeCompFlowImplInfo = imeSemiNativeMMConfigData.FlowImplInfoes.Find(branchID);
			if (imeSemiNativeCompFlowImplInfo == null)
				throw new Exception($"不存在版本{branchID}对应的半原生机械模组流程实现信息");

			fillDict();
		}

		private ImeSemiNativeMMConfigData getImeSemiNativeMMConfigData(MMNumber mmNumber)
		{
			var configData = ImeSemiNativeMMWorkFlowManager.GetImeSemiNativeMMConfigData(mmNumber);
			if (configData == null)
				throw new Exception($"不存在机械模组编号{mmNumber}对应的半原生机械模组配置数据");
			return configData;
		}

		private void fillDict()
		{
			flowExecutorDict = new Dictionary<string, ImeCompFlowExecutor>();
			foreach (var flowExecInfo in imeSemiNativeCompFlowImplInfo.FlowExecInfoes)
			{
				flowExecutorDict[flowExecInfo.FlowID] = new ImeCompFlowExecutor(ImeCompKind.MM, this.mmAlias.ToString(), this, flowExecInfo);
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
			return MMRunMngMain.ExecMMMethod(mmAlias, methodID, param);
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
			return MMRunMngMain.ExecMMMethod(mmAlias, methodID, param);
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
			MMRunMngMain.ExecMMCabilityMethod(mmAlias, methodID, param);
		}

		/// <summary>
		/// 执行机械模组能力方法
		/// </summary>
		/// <param name="mmAlias">机械模组实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		///  <returns>返回结果</returns>
		GFBaseTypeParamValueList ICompMethodExecCallBack.ExecMMCabilityMethodSync(MMAlias mmAlias, string methodID, GFBaseTypeParamValueList param)
		{
			return MMRunMngMain.ExecMMCabilityMethodSync(mmAlias, methodID, param);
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
			SubMMAlias subMMAlias = getSubMMAlias(innerAlias, out bool isSubMM);
			if (subMMAlias == SubMMAlias.Unknown)
				throw new Exception("不存在内部别名对应的子机械模组实例");
			return MMRunMngMain.ExecSubMMMethod(subMMAlias, methodID, param);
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
			SubMMAlias subMMAlias = getSubMMAlias(innerAlias, out bool isSubMM);
			if (subMMAlias == SubMMAlias.Unknown)
				throw new Exception("不存在内部别名对应的子机械模组实例");
			return MMRunMngMain.AsynExecSubMMMethod(subMMAlias, methodID, param);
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
			SubMMAlias subMMAlias = getSubMMAlias(innerAlias, out bool isSubMM);
			if (subMMAlias == SubMMAlias.Unknown)
				throw new Exception("不存在内部别名对应的子机械模组实例");
			return MMRunMngMain.ExecSubMMMethod(subMMAlias, methodID, param);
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
			SubMMAlias subMMAlias = getSubMMAlias(innerAlias, out bool isSubMM);
			if (subMMAlias == SubMMAlias.Unknown)
				throw new Exception("不存在内部别名对应的子机械模组实例");
			return MMRunMngMain.AsynExecSubMMMethod(subMMAlias, methodID, param);
		}

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		void ICompMethodExecCallBack.ExecInnerSubMMCabilityMethod(InnerAlias innerAlias, string methodID, GFBaseTypeParamValueList param)
		{
			SubMMAlias subMMAlias = getSubMMAlias(innerAlias, out bool isSubMM);
			if (subMMAlias == SubMMAlias.Unknown)
				throw new Exception("不存在内部别名对应的子机械模组实例");
			MMRunMngMain.ExecSubMMCabilityMethod(subMMAlias, methodID, param);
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
			SubMMAlias subMMAlias = getSubMMAlias(innerAlias, out bool isSubMM);
			if (subMMAlias == SubMMAlias.Unknown)
				throw new Exception("不存在内部别名对应的子机械模组实例");
			return MMRunMngMain.ExecSubMMCabilityMethodSync(subMMAlias, methodID, param);
		}
		#endregion


		private SubMMAlias getSubMMAlias(InnerAlias innerAlias, out bool isSubMM)
		{
			return MMRunMngMain.GetSubMMAlias(this.mmAlias, innerAlias, out isSubMM);
		}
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
