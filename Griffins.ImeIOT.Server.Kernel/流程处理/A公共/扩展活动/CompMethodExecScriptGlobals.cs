using Griffins.WorkFlow;
using Griffins.WorkFlow.Forge.Abstractions;
using Griffins.WorkFlow.Forge.Operations;
using System;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 模组方法执行脚本全局对象
    /// </summary>
    public class CompMethodExecScriptGlobals : GenericWFGfScriptExectorGlobalsObj
    {
        private readonly ImeCompKind _compKind;
        private readonly string _alias;
        private readonly bool _isInner;
        private readonly bool _isAsync;
        private readonly ICompMethodExecCallBack _iCompMethodExecCallBack;

        /// <summary>
        /// 带工作流上下文构造
        /// </summary>
        /// <param name="compKind">组件类型</param>
        /// <param name="alias">实例别名</param>
        /// <param name="isInner">是否内部子模组</param>
        /// <param name="iCompMethodExecCallBack">组件执行回调</param>
        /// <param name="isAsync">是否异步执行</param>
        /// <param name="context">工作流上下文</param>
        public CompMethodExecScriptGlobals(ImeCompKind compKind,
            string alias,
            bool isInner,
            ICompMethodExecCallBack iCompMethodExecCallBack,
            bool isAsync,
            IWorkflowContext context)
            : base(context)
        {
            _compKind = compKind;
            _alias = alias;
            _isInner = isInner;
            _isAsync = isAsync;
            _iCompMethodExecCallBack = iCompMethodExecCallBack;
        }
        /// <summary>
        /// 组件方法执行回调接口
        /// </summary>
        public ICompMethodExecCallBack CallBack
        {
            get { return _iCompMethodExecCallBack; }
        }

        #region 执行机械模组方法

        /// <summary>
        /// 执行机械模组方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFBaseTypeParamValueList ExecMMMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (_compKind != ImeCompKind.MM)
                throw new Exception("缺省实例别名不是机械模组");
            return _iCompMethodExecCallBack.ExecMMMethod(new MMAlias(_alias), methodID, param);
        }
        /// <summary>
        /// 执行机械模组方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFParamValueList ExecMMMethod(string methodID, GFParamValueList param)
        {
            if (_compKind != ImeCompKind.MM)
                throw new Exception("缺省实例别名不是机械模组");
            return _iCompMethodExecCallBack.ExecMMMethod(new MMAlias(_alias), methodID, param);
        }
        /// <summary>
        /// 执行机械模组方法
        /// </summary>
        /// <param name="mmAlias">机械模组实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFBaseTypeParamValueList ExecMMMethod(string mmAlias, string methodID, GFBaseTypeParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecMMMethod(new MMAlias(mmAlias), methodID, param);
        }
        /// <summary>
        /// 执行机械模组方法
        /// </summary>
        /// <param name="mmAlias">机械模组实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFParamValueList ExecMMMethod(string mmAlias, string methodID, GFParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecMMMethod(new MMAlias(mmAlias), methodID, param);
        }
        /// <summary>
        /// 执行机械模组方法
        /// </summary>
        /// <param name="mmAlias">机械模组实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFBaseTypeParamValueList ExecMMMethod(MMAlias mmAlias, string methodID, GFBaseTypeParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecMMMethod(mmAlias, methodID, param);
        }
        /// <summary>
        /// 执行机械模组方法
        /// </summary>
        /// <param name="mmAlias">机械模组实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFParamValueList ExecMMMethod(MMAlias mmAlias, string methodID, GFParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecMMMethod(mmAlias, methodID, param);
        }
        /// <summary>
        /// 执行机械模组能力方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        public void ExecMMCabilityMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (_compKind != ImeCompKind.MM)
                throw new Exception("缺省模组种类不是机械模组");
            _iCompMethodExecCallBack.ExecMMCabilityMethod(new MMAlias(_alias), methodID, param);
        }

		/// <summary>
		/// 执行机械模组能力方法
		/// </summary>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		public GFBaseTypeParamValueList ExecMMCabilityMethodSync(string methodID, GFBaseTypeParamValueList param)
        {
            if (_compKind != ImeCompKind.MM)
                throw new Exception("缺省模组种类不是机械模组");
            return _iCompMethodExecCallBack.ExecMMCabilityMethodSync(new MMAlias(_alias), methodID, param);
        }

		/// <summary>
		/// 执行机械模组能力方法
		/// </summary>
		/// <param name="mmAlias">机械模组实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		public void ExecMMCabilityMethod(string mmAlias, string methodID, GFBaseTypeParamValueList param)
        {
            _iCompMethodExecCallBack.ExecMMCabilityMethod(new MMAlias(mmAlias), methodID, param);
        }

		/// <summary>
		/// 执行机械模组能力方法
		/// </summary>
		/// <param name="mmAlias">机械模组实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		public GFBaseTypeParamValueList ExecMMCabilityMethodSync(string mmAlias, string methodID, GFBaseTypeParamValueList param)
		{
			return _iCompMethodExecCallBack.ExecMMCabilityMethodSync(new MMAlias(mmAlias), methodID, param);
		}

		/// <summary>
		/// 执行机械模组能力方法
		/// </summary>
		/// <param name="mmAlias">机械模组实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		public void ExecMMCabilityMethod(MMAlias mmAlias, string methodID, GFBaseTypeParamValueList param)
        {
            _iCompMethodExecCallBack.ExecMMCabilityMethod(mmAlias, methodID, param);
        }

		/// <summary>
		/// 执行机械模组能力方法
		/// </summary>
		/// <param name="mmAlias">机械模组实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		public GFBaseTypeParamValueList ExecMMCabilityMethodSync(MMAlias mmAlias, string methodID, GFBaseTypeParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecMMCabilityMethodSync(mmAlias, methodID, param);
        }

		#endregion

		#region 执行子机械模组方法
		/// <summary>
		/// 执行子机械模组（复合子机械模组）方法
		/// </summary>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		public GFBaseTypeParamValueList ExecSubMMMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (_compKind != ImeCompKind.SubMM)
                throw new Exception("缺省实例别名不是子机械模组");
            if (_isInner)
                return _iCompMethodExecCallBack.ExecInnerSubMMMethod(new InnerAlias(_alias), methodID, param);
            else
                return _iCompMethodExecCallBack.ExecSubMMMethod(new SubMMAlias(_alias), methodID, param);
        }
        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFParamValueList ExecSubMMMethod(string methodID, GFParamValueList param)
        {
            if (_compKind != ImeCompKind.SubMM)
                throw new Exception("缺省实例别名不是子机械模组");
            if (_isInner)
                return _iCompMethodExecCallBack.ExecInnerSubMMMethod(new InnerAlias(_alias), methodID, param);
            else
                return _iCompMethodExecCallBack.ExecSubMMMethod(new SubMMAlias(_alias), methodID, param);
        }
        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFBaseTypeParamValueList ExecSubMMMethod(string subMMAlias, string methodID, GFBaseTypeParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecSubMMMethod(new SubMMAlias(subMMAlias), methodID, param);
        }
        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFParamValueList ExecSubMMMethod(string subMMAlias, string methodID, GFParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecSubMMMethod(new SubMMAlias(subMMAlias), methodID, param);
        }
        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFBaseTypeParamValueList ExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecSubMMMethod(subMMAlias, methodID, param);
        }

        /// <summary>
        /// 执行子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFParamValueList ExecSubMMMethod(SubMMAlias subMMAlias, string methodID, GFParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecSubMMMethod(subMMAlias, methodID, param);
        }

        /// <summary>
        /// 执行内部子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFBaseTypeParamValueList ExecInnerSubMMMethod(string innerAlias, string methodID, GFBaseTypeParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecInnerSubMMMethod(new InnerAlias(innerAlias), methodID, param);
        }

        /// <summary>
        /// 执行内部子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFParamValueList ExecInnerSubMMMethod(string innerAlias, string methodID, GFParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecInnerSubMMMethod(new InnerAlias(innerAlias), methodID, param);
        }

        /// <summary>
        /// 执行内部子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFBaseTypeParamValueList ExecInnerSubMMMethod(InnerAlias innerAlias, string methodID, GFBaseTypeParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecInnerSubMMMethod(innerAlias, methodID, param);
        }

        /// <summary>
        /// 执行内部子机械模组（复合子机械模组）方法
        /// </summary>
        /// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        /// <returns>返回结果</returns>
        public GFParamValueList ExecInnerSubMMMethod(InnerAlias innerAlias, string methodID, GFParamValueList param)
        {
            return _iCompMethodExecCallBack.ExecInnerSubMMMethod(innerAlias, methodID, param);
        }

        /// <summary>
        /// 执行子机械模组（复合子机械模组）能力方法
        /// </summary>
        /// <param name="methodID">方法ID</param>
        /// <param name="param">方法参数</param>
        public void ExecSubMMCabilityMethod(string methodID, GFBaseTypeParamValueList param)
        {
            if (_compKind != ImeCompKind.SubMM)
                throw new Exception("缺省实例别名不是子机械模组");
            if (_isInner)
            {
                _iCompMethodExecCallBack.ExecInnerSubMMCabilityMethod(new InnerAlias(_alias), methodID, param);
            }
            else
            {
                _iCompMethodExecCallBack.ExecSubMMCabilityMethod(new SubMMAlias(_alias), methodID, param);
            }
        }

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		public GFBaseTypeParamValueList ExecSubMMCabilityMethodSync(string methodID, GFBaseTypeParamValueList param)
		{
			if (_compKind != ImeCompKind.SubMM)
				throw new Exception("缺省实例别名不是子机械模组");
			if (_isInner)
			{
				return _iCompMethodExecCallBack.ExecInnerSubMMCabilityMethodSync(new InnerAlias(_alias), methodID, param);
			}
			else
			{
				return _iCompMethodExecCallBack.ExecSubMMCabilityMethodSync(new SubMMAlias(_alias), methodID, param);
			}
		}

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		public void ExecSubMMCabilityMethod(string subMMAlias, string methodID, GFBaseTypeParamValueList param)
        {
            _iCompMethodExecCallBack.ExecSubMMCabilityMethod(new SubMMAlias(subMMAlias), methodID, param);
        }

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		public GFBaseTypeParamValueList ExecSubMMCabilityMethodSync(string subMMAlias, string methodID, GFBaseTypeParamValueList param)
		{
			return _iCompMethodExecCallBack.ExecSubMMCabilityMethodSync(new SubMMAlias(subMMAlias), methodID, param);
		}

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		public void ExecSubMMCabilityMethod(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
        {
            _iCompMethodExecCallBack.ExecSubMMCabilityMethod(subMMAlias, methodID, param);
        }

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="subMMAlias">子机械模组（复合子机械模组）实例别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		public GFBaseTypeParamValueList ExecSubMMCabilityMethodSync(SubMMAlias subMMAlias, string methodID, GFBaseTypeParamValueList param)
		{
			return _iCompMethodExecCallBack.ExecSubMMCabilityMethodSync(subMMAlias, methodID, param);
		}

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		public void ExecInnerSubMMCabilityMethod(string innerAlias, string methodID, GFBaseTypeParamValueList param)
        {
            _iCompMethodExecCallBack.ExecInnerSubMMCabilityMethod(new InnerAlias(innerAlias), methodID, param);
        }

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		public GFBaseTypeParamValueList ExecInnerSubMMCabilityMethodSync(string innerAlias, string methodID, GFBaseTypeParamValueList param)
		{
			return _iCompMethodExecCallBack.ExecInnerSubMMCabilityMethodSync(new InnerAlias(innerAlias), methodID, param);
		}

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		public void ExecInnerSubMMCabilityMethod(InnerAlias innerAlias, string methodID, GFBaseTypeParamValueList param)
        {
            _iCompMethodExecCallBack.ExecInnerSubMMCabilityMethod(innerAlias, methodID, param);
        }

		/// <summary>
		/// 执行子机械模组（复合子机械模组）能力方法
		/// </summary>
		/// <param name="innerAlias">子机械模组（复合子机械模组）内部别名</param>
		/// <param name="methodID">方法ID</param>
		/// <param name="param">方法参数</param>
		/// <returns>返回结果</returns>
		public GFBaseTypeParamValueList ExecInnerSubMMCabilityMethodSync(InnerAlias innerAlias, string methodID, GFBaseTypeParamValueList param)
		{
			return _iCompMethodExecCallBack.ExecInnerSubMMCabilityMethodSync(innerAlias, methodID, param);
		}
		#endregion

	}
}
