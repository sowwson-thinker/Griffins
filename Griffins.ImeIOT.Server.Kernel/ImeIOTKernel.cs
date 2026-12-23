using Griffins.ImeIOT.Generic.DevCtlCmd;
using Griffins.ImeIOT.Generic.MotionControl;
using Griffins.ImeIOT.Generic.Vision;
using System;
using System.Collections.Generic;
using System.IO;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 智造设备IOT核心主对象
	/// </summary>
	public static class ImeIOTKernel
	{
		/// <summary>
		/// 注册机械模组插件类型
		/// </summary>
		/// <typeparam name="TIMachineModulesPlugin">机械模组插件类型</typeparam>
		/// <param name="categoryID">机械模组分类ID</param>
		/// <param name="mMNumber">机械模组编号</param>
		public static void RegisterMMplugin<TIMachineModulesPlugin>(CategoryID categoryID, MMNumber mMNumber)
			where TIMachineModulesPlugin : IMachineModulesPlugin, new()
		{
			MachineModulesPluginManager.Register(categoryID, mMNumber, typeof(TIMachineModulesPlugin));
		}

		/// <summary>
		/// 配置的制造设备型号
		/// </summary>
		public static ImeModel ImeModel
		{
			get
			{
				return ImeIOTSvrConfigMng.ImeModel;
			}
		}
		/// <summary>
		/// 智造设备IOT核心主对象回调接口
		/// </summary>
		internal static IImeIOTKernelCallBack IImeIOTKernelCallBack { get; private set; }

		/// <summary>
		///  初始化
		/// </summary>
		/// <param name="iImeIOTKernelCallBack">智造设备IOT核心主对象回调接口</param>
		public static void Init(IImeIOTKernelCallBack iImeIOTKernelCallBack)
		{
			ArgumentNullException.ThrowIfNull(iImeIOTKernelCallBack);
			IImeIOTKernelCallBack = iImeIOTKernelCallBack;
			IImeIOTKernelCallBack.AfterImeCapabilityDataChanged += afterImeCapabilityDataChanged;
			ImeConfigDataManager.Init();
			DevControlCmdExecutorProxy.Init();
			MMRunMngMain.Init();
			ImeCompositeMMManager.Init();
			ImeSemiNativeMMWorkFlowManager.Init();
			ImeCompositeSubMMManager.Init();
			ImeSemiNativeSubMMWorkFlowManager.Init();
			ImeRunModeMng.Init();
			InspCalibManager.Init();
			initPlugins();
		}

		/// <summary>
		/// 开始
		/// </summary>
		public static void Start()
		{
			MMRunMngMain.Start();
		}

		/// <summary>
		/// 释放
		/// </summary>
		public static void Dispose()
		{
			MMRunMngMain.Dispose();
		}

		private static void afterImeCapabilityDataChanged(object sender, EventArgs e)
		{
			MMRunMngMain.ImeCapabilityDataChanged();
		}

		private static void initPlugins()
		{
			string dllDirectory = Path.GetDirectoryName(AppContext.BaseDirectory);
			dllDirectory = Path.GetDirectoryName(dllDirectory);
			string motionControlPluginPath = Path.Combine(dllDirectory, "Share", "ImeIOT", "MotionControl");
			string visionPluginPath = Path.Combine(dllDirectory, "Share", "ImeIOT", "Vision");
			string devControlCmdPluginPath = Path.Combine(dllDirectory, "Share", "ImeIOT", "DevControlCmd");
			// 初始化运控卡插件管理器
			MotionControlPluginMng.Init(motionControlPluginPath);
			// 初始化视觉插件管理器
			VisionPluginManager.Init(visionPluginPath);
			//设备控制指令插件加载
			DevControlCmdPluginMng.Init(devControlCmdPluginPath);
		}
	}

	/// <summary>
	/// 智造设备IOT核心主对象回调接口
	/// </summary>
	public interface IImeIOTKernelCallBack
	{
		/// <summary>
		/// 设备能力数据
		/// </summary>
		ImeCapabilityData ImeCapabilityData { get; }
		/// <summary>
		/// 获取标定项基本信息
		/// </summary>
		/// <param name="subMMAlias">子机械模组实例别名</param>
		/// <param name="alias">项目项</param>
		/// <returns>标定项基本信息</returns>
		CalibrationItemBase GetCalibrationItemBase(SubMMAlias subMMAlias, CalibrationAlias alias);
		/// <summary>
		/// 机械模组进程数据接口
		/// </summary>
		IImeMMProcessData IImeMMProcessData {  get; }
		/// <summary>
		/// 服务代理接口
		/// </summary>
		IServiceProvider IServiceProvider {  get; }
		/// <summary>
		/// 获取机台当前配方编号
		/// </summary>
		/// <param name="mtNo">机台编号</param>
		/// <returns>当前配方编号</returns>
		FormulaNumber GetCurFormulaNumber(int mtNo);
		/// <summary>
		/// 机械模组、子机械模组初始化完毕
		/// </summary>
		void AfterAllInitFinished();
		/// <summary>
		/// 设备能力数据变化后事件
		/// </summary>
		event EventHandler AfterImeCapabilityDataChanged;
	}

	/// <summary>
	/// 机械模组进程数据接口
	/// </summary>
	public interface IImeMMProcessData 
	{
		/// <summary>
		/// 刷新指定进程ID的机械模组进程数据
		/// </summary>
		/// <param name="processID">进程ID</param>
		/// <param name="imeMMProcessData">机械模组进程数据</param>
		void RefreshImeMMProcessData(string processID, ImeMMProcessData imeMMProcessData);
		/// <summary>
		/// 刷新所有机械模组进程数据
		/// </summary>
		/// <param name="allMMProcessIDs">进程ID列表</param>
		/// <param name="runtimeDict">进程ID对应的机械模组进程数据字典</param>
		void RefreshImeAllMMProcessData(string[] allMMProcessIDs, Dictionary<string, ImeMMProcessData> runtimeDict);
		/// <summary>
		/// 读取机械模组进程数据
		/// </summary>
		/// <param name="processSubMMDict">子机械模组进程数据</param>
		/// <returns>机械模组进程数据</returns>
		Dictionary<string, MMBaseInfoList> ReadImeMMProcessData(out Dictionary<string, SubMMBaseInfoList> processSubMMDict);
		/// <summary>
		/// 读取机械模组进程回调URL缓存信息列表
		/// </summary>
		/// <returns>机械模组进程回调URL缓存信息列表</returns>
		MMProcessUrlBufInfoList ReadMMProcessUrlBufInfos();
		/// <summary>
		/// 获取指定应用的通讯方式
		/// </summary>
		/// <param name="processID">进程ID</param>
		/// <returns>是否为Http，true：是，false：否</returns>
		bool GetMMProcessIsHttp(string processID);
		/// <summary>
		/// 写进程ID对应的回调的HTTP服务URL
		/// </summary>
		/// <param name="mMProcessUrlBufInfo">机械模组进程回调URL缓存信息</param>
		void UpdateMMProcessUrlBufInfo(MMProcessUrlBufInfo mMProcessUrlBufInfo);
	}

	/// <summary>
	/// 服务代理接口
	/// </summary>
	public interface IServiceProvider 
	{
		/// <summary>
		/// 取服务端激活模式服务实例
		/// </summary>
		/// <param name="serverKindID">服务种类标识</param>
		/// <param name="serverID">服务对象标识</param>
		/// <returns>服务ID对应的服务实例</returns>
		object GetDataSvr(ServerKindID serverKindID, ServerObjectID serverID);
		/// <summary>
		/// 读应变量信息
		/// </summary>
		/// <param name="varID">变量ID</param>
		/// <returns>变量ID对应的变量信息</returns>
		byte[] ReadVar(string varID);
		/// <summary>
		/// 写变量信息
		/// </summary>
		/// <param name="varID">变量ID</param>
		/// <param name="value">变量ID对应的变量信息</param>
		void WriteVar(string varID, byte[] value);
	}
}
