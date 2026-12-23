using Griffins.WorkFlow;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 组件方法执行回调接口
    /// </summary>
    public class CompMethodExecCallBack: ICompMethodExecCallBack
    {
        /// <summary>
        ///  处理流程种类
        /// </summary>
        private ImeFlowKind flowKind;

        /// <summary>
        /// 模组实例别名
        /// </summary>
        private string alias;

		/// <summary>
		/// 创建 CompMethodExecCallBack 新实例
		/// </summary>
		/// <param name="flowKind">处理流程种类</param>
		/// <param name="alias">模组实例别名</param>

		public CompMethodExecCallBack(ImeFlowKind flowKind, string alias = null)
        {
            this.flowKind = flowKind;
            this.alias = alias;
        }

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
            if (flowKind == ImeFlowKind.ReturnToOriginal) 
            {
				return MMRunMngMain.ExecMMMethod(mmAlias, methodID, param);
			}
            if (flowKind != ImeFlowKind.ControlFlow)
                throw new Exception("不是设备控制流程中不可调用机械模组方法");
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
			if (flowKind == ImeFlowKind.ReturnToOriginal)
			{
				return MMRunMngMain.ExecMMMethod(mmAlias, methodID, param);
			}
			if (flowKind != ImeFlowKind.ControlFlow)
                throw new Exception("不是设备控制流程中不可调用机械模组方法");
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
			if (flowKind != ImeFlowKind.ControlFlow)
                throw new Exception("不是设备控制流程中不可调用机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可同步调用机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可直接调用子机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可直接调用子机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可直接调用子机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可直接调用子机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可直接调用子机械模组方法");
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
			if (flowKind == ImeFlowKind.ControlFlow)
				throw new Exception("设备控制流程中不可直接调用子机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可直接调用子机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可直接调用子机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可直接调用子机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可直接调用子机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可直接调用子机械模组方法");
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
            if (flowKind == ImeFlowKind.ControlFlow)
                throw new Exception("设备控制流程中不可直接调用子机械模组方法");
            SubMMAlias subMMAlias = getSubMMAlias(innerAlias, out bool isSubMM);
            if (subMMAlias == SubMMAlias.Unknown)
                throw new Exception("不存在内部别名对应的子机械模组实例");
            return MMRunMngMain.ExecSubMMCabilityMethodSync(subMMAlias, methodID, param);
        }
		#endregion

		private SubMMAlias getSubMMAlias(InnerAlias innerAlias, out bool isSubMM)
        {
            switch(this.flowKind)
            {
                case ImeFlowKind.ControlFlow:
                    return MMRunMngMain.GetSubMMAlias(new MMAlias(this.alias), innerAlias, out isSubMM);
                case ImeFlowKind.SemiNativeMM:
                case ImeFlowKind.CompositeMM:
                case ImeFlowKind.SemiNativeSubMM:
                case ImeFlowKind.CompositeSubMM:
                    return MMRunMngMain.GetSubMMAlias(new SubMMAlias(this.alias), innerAlias, out isSubMM);
                default:
                    isSubMM = false;
                    return SubMMAlias.Unknown;
            }
        }

		AutoResetEvent IWorkFlowCallBackBase.GetSyncObj(Guid syncObjID)
		{
			return SyncPoolManager.Instance.GetCurrentPool().GetSyncObj(syncObjID);
		}

		object IWorkFlowCallBackBase.ExecGenCommand(string cmdCategoryID, string cmdID, object cmdArgs, IWorkFlowActivityCallBack iWorkFlowActivityCallBack)
		{
			throw new NotImplementedException();
		}
	}
}
