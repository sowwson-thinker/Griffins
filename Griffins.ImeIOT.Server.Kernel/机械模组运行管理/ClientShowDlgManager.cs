using Griffins.ApplicServ.NorthIntf;
using Griffins.Map;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 服务端通知客户端显示对话框管理对象
	/// </summary>
	public static class ClientShowDlgManager
	{
		/// <summary>
		/// 机械模组显示控制面板对象缓存字典
		/// </summary>
		private static ConcurrentDictionary<Guid, MMShowControlPanelObj> mmShowControlPanelDict = new ConcurrentDictionary<Guid, MMShowControlPanelObj>();
		/// <summary>
		/// 子机械模组显示控制面板对象缓存字典
		/// </summary>
		private static ConcurrentDictionary<Guid, SubMMShowControlPanelObj> subMMShowControlPanelDict = new ConcurrentDictionary<Guid, SubMMShowControlPanelObj>();

		/// <summary>
		/// 服务端通知客户端服务端弹出一个人机交互消息窗口，方法参数包括提示信息、标题、按钮类型、提示图标类型，超时时间，返回值为按钮ID，
		/// 方法执行时先阻塞服务端程序流程的执行，把参数推送给客户端，直到收到客户端返回值或超时时才返回。
		/// </summary>
		/// <param name="text">要在消息框中显示的文本</param>
		/// <param name="caption">要在消息框的标题栏中显示的文本</param>
		/// <param name="buttons">在消息框中显示哪些按钮</param>
		/// <param name="icon">在消息框中显示哪个图标</param>
		/// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
		/// <returns>ImeDialogResult值之一，表示按了那个按钮</returns>
		public static ImeDialogResult ShowMessageBox(string text, string caption, ImeMessageBoxButtons buttons, ImeMessageBoxIcon icon, int maxWaitingTime)
		{
			SvrMapCallSvrProvider svrMapCallSvrProvider = new SvrMapCallSvrProvider();
			IMessageBoxMng iMessageBoxMng = svrMapCallSvrProvider.GetMessageBoxMng();
			return iMessageBoxMng.ShowMessageBox(MapMonitorKind.Unknown, text, caption, buttons, icon, maxWaitingTime);
		}

		/// <summary>
		/// 服务端通知客户端服务端弹出一个指定控制面板窗口，方法执行时先阻塞服务端程序流程的执行，直到收到客户端窗口关闭消息才返回。
		/// </summary>
		/// <param name="viewID">控制面板界面ID</param>
		/// <param name="mmNumber">机械模组编号</param>
		/// <param name="alias">机械模组实例别名</param>
		/// <param name="instanceName">机械模组实例名称</param>
		/// <param name="maxWaitingTime">等待超时时间</param>
		/// <param name="cancellationToken">取消Toke</param>
		public static void ShowControlPanel_MM(string viewID, MMNumber mmNumber, MMAlias alias, string instanceName, int maxWaitingTime, CancellationToken cancellationToken = default)
		{
			MMShowControlPanelObj mMShowControlPanelObj = new MMShowControlPanelObj(mmNumber, alias, instanceName, viewID);
			mmShowControlPanelDict.TryAdd(mMShowControlPanelObj.UniqueID, mMShowControlPanelObj);
			try
			{
				mMShowControlPanelObj.Send(maxWaitingTime, cancellationToken);
			}
			finally
			{
				mmShowControlPanelDict.TryRemove(mMShowControlPanelObj.UniqueID, out _);
			}
		}

		/// <summary>
		/// 服务端通知客户端服务端弹出一个指定控制面板窗口，方法执行时直接发送到客户端，不会阻塞。
		/// </summary>
		/// <param name="viewID">控制面板界面ID</param>
		/// <param name="mmNumber">机械模组编号</param>
		/// <param name="alias">机械模组实例别名</param>
		/// <param name="instanceName">机械模组实例名称</param>
		public static void ShowControlPanel_MMAsync(string viewID, MMNumber mmNumber, MMAlias alias, string instanceName)
		{
			INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
			ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
			InformInfo_MMShowControlPanelInfo info = new InformInfo_MMShowControlPanelInfo(Guid.NewGuid(), alias, instanceName, mmNumber, viewID);
			iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_MMShowControlPanelInfo.InfoKindID, "", info.ToJson());
		}

		/// <summary>
		/// 服务端通知客户端服务端弹出一个指定控制面板窗口，方法执行时先阻塞服务端程序流程的执行，直到收到客户端窗口关闭消息才返回。
		/// </summary>
		/// <param name="viewID">控制面板界面ID</param>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <param name="alias">机械模组实例别名</param>
		/// <param name="instanceName">子机械模组实例名称</param>
		/// <param name="inspCalib">是否是检测标定控制面板，True：是 False：不是</param>
		/// <param name="maxWaitingTime">等待超时时间</param>
		/// <param name="cancellationToken">取消Toke</param>
		public static void ShowControlPanel_SubMM(string viewID, SubMMModel subMMModel, SubMMAlias alias, string instanceName, bool inspCalib, int maxWaitingTime, CancellationToken cancellationToken = default)
		{
			SubMMShowControlPanelObj subMMShowControlPanelObj = new SubMMShowControlPanelObj(subMMModel, alias, instanceName, viewID, inspCalib);
			subMMShowControlPanelDict.TryAdd(subMMShowControlPanelObj.UniqueID, subMMShowControlPanelObj);
			try
			{
				subMMShowControlPanelObj.Send(maxWaitingTime, cancellationToken);
			}
			finally
			{
				subMMShowControlPanelDict.TryRemove(subMMShowControlPanelObj.UniqueID, out _);
			}
		}

		/// <summary>
		/// 服务端通知客户端服务端弹出一个指定控制面板窗口，方法执行时直接发送到客户端，不会阻塞。
		/// </summary>
		/// <param name="viewID">控制面板界面ID</param>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <param name="alias">机械模组实例别名</param>
		/// <param name="instanceName">子机械模组实例名称</param>
		/// <param name="inspCalib">是否是检测标定控制面板，True：是 False：不是</param>
		public static void ShowControlPanel_SubMMAsync(string viewID, SubMMModel subMMModel, SubMMAlias alias, string instanceName, bool inspCalib)
		{
			INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
			ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
			InformInfo_SubMMShowControlPanelInfo info = new InformInfo_SubMMShowControlPanelInfo(Guid.NewGuid(), alias, instanceName, subMMModel, viewID, inspCalib);
			iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_SubMMShowControlPanelInfo.InfoKindID, "", info.ToJson());
		}

		/// <summary>
		/// 接收到关闭控制面板
		/// </summary>
		/// <param name="uniqueID">唯一ID</param>
		public static void DoReceiveCloseControlPanel_MM(Guid uniqueID)
		{
			if (mmShowControlPanelDict.TryGetValue(uniqueID, out MMShowControlPanelObj mMShowControlPanelObj))
			{
				mMShowControlPanelObj.DoReceiveCloseControlPanel();
			}
		}

		/// <summary>
		/// 接收到关闭控制面板
		/// </summary>
		/// <param name="uniqueID">唯一ID</param>
		public static void DoReceiveCloseControlPanel_SubMM(Guid uniqueID)
		{
			if (subMMShowControlPanelDict.TryGetValue(uniqueID, out SubMMShowControlPanelObj subMMShowControlPanelObj))
			{
				subMMShowControlPanelObj.DoReceiveCloseControlPanel();
			}
		}

		#region 内部类型

		/// <summary>
		/// 机械模组显示控制面板对象
		/// </summary>
		private class MMShowControlPanelObj
		{
			/// <summary>
			/// 机械模组编号
			/// </summary>
			private MMNumber mmNumber;
			/// <summary>
			/// 机械模组实例别名
			/// </summary>
			private MMAlias alias;
			/// <summary>
			/// 机械模组实例名称
			/// </summary>
			private string instanceName;
			/// <summary>
			/// 控制面板ID
			/// </summary>
			private string controlPanelID;
			/// <summary>
			/// 唯一ID
			/// </summary>
			private Guid uniqueID;
			/// <summary>
			/// 唯一ID
			/// 模组发送弹出控制面板信息会阻塞，直到收到关闭控制面板命令才会继续执行
			/// </summary>
			public Guid UniqueID
			{
				get { return uniqueID; }
			}

			/// <summary>
			/// 信号灯
			/// </summary>
			private AutoResetEvent autoResetEvent;

			public MMShowControlPanelObj(MMNumber mmNumber, MMAlias alias, string instanceName, string controlPanelID)
			{
				this.mmNumber = mmNumber;
				this.alias = alias;
				this.instanceName = instanceName;
				this.controlPanelID = controlPanelID;
				this.uniqueID = Guid.NewGuid();
				autoResetEvent = new AutoResetEvent(false);
			}

			/// <summary>
			/// 发送机械模组显示控制面板信息
			/// </summary>
			public void Send(int maxWaitingTime, CancellationToken cancellationToken = default)
			{
				INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
				ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
				InformInfo_MMShowControlPanelInfo info = new InformInfo_MMShowControlPanelInfo(this.uniqueID, alias, instanceName, mmNumber, controlPanelID);
				iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_MMShowControlPanelInfo.InfoKindID, "", info.ToJson());
				// 防止上一次超时/取消后遗留的 Set 信号导致本次立即误返回
				autoResetEvent.Reset();
				// 同时等待：关闭面板信号 + 取消信号
				WaitHandle[] handles = cancellationToken.CanBeCanceled
					? new WaitHandle[] { autoResetEvent, cancellationToken.WaitHandle }
					: new WaitHandle[] { autoResetEvent };
				int index = WaitHandle.WaitAny(handles, maxWaitingTime);
				switch (index)
				{
					case 0: // 收到关闭控制面板命令
						return;
					case 1: // 取消
						throw new OperationCanceledException(cancellationToken);
					default: // WaitTimeout，超时
						throw new TimeoutException("等待超时");
				}
			}

			/// <summary>
			/// 处理接收到关闭控制面板
			/// </summary>
			public void DoReceiveCloseControlPanel()
			{
				autoResetEvent.Set();
			}
		}

		/// <summary>
		/// 子机械模组显示控制面板对象
		/// </summary>
		private class SubMMShowControlPanelObj
		{
			/// <summary>
			/// 子机械模组实例别名
			/// </summary>
			private SubMMAlias subMMAlias;
			/// <summary>
			/// 子机械模组实例名称
			/// </summary>
			private string instanceName;
			/// <summary>
			/// 子机械模组型号
			/// </summary>
			private SubMMModel subMMModel;
			/// <summary>
			/// 控制面板ID
			/// </summary>
			private string controlPanelID;
			/// <summary>
			/// 唯一ID
			/// </summary>
			private Guid uniqueID;
			/// <summary>
			/// 唯一ID
			/// 模组发送弹出控制面板信息会阻塞，直到收到关闭控制面板命令才会继续执行
			/// </summary>
			public Guid UniqueID
			{
				get { return uniqueID; }
			}
			/// <summary>
			/// 是否是检测标定控制面板，True：是 False：不是
			/// </summary>
			private bool inspCalib;

			/// <summary>
			/// 信号灯
			/// </summary>
			private AutoResetEvent autoResetEvent;

			public SubMMShowControlPanelObj(SubMMModel subMMModel, SubMMAlias subMMAlias, string instanceName, string controlPanelID, bool inspCalib)
			{
				this.subMMModel = subMMModel;
				this.subMMAlias = subMMAlias;
				this.instanceName = instanceName;
				this.controlPanelID = controlPanelID;
				this.uniqueID = Guid.NewGuid();
				this.inspCalib = inspCalib; this.
				autoResetEvent = new AutoResetEvent(false);
			}

			/// <summary>
			/// 发送子机械模组显示控制面板信息
			/// </summary>
			public void Send(int maxWaitingTime, CancellationToken cancellationToken = default)
			{
				INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
				ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
				InformInfo_SubMMShowControlPanelInfo info = new InformInfo_SubMMShowControlPanelInfo(this.uniqueID, subMMAlias, instanceName, subMMModel, controlPanelID, inspCalib);
				iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_SubMMShowControlPanelInfo.InfoKindID, "", info.ToJson());
				// 防止上一次超时/取消后遗留的 Set 信号导致本次立即误返回
				autoResetEvent.Reset();
				// 同时等待：关闭面板信号 + 取消信号
				WaitHandle[] handles = cancellationToken.CanBeCanceled
					? new WaitHandle[] { autoResetEvent, cancellationToken.WaitHandle }
					: new WaitHandle[] { autoResetEvent };
				int index = WaitHandle.WaitAny(handles, maxWaitingTime);
				switch (index)
				{
					case 0: // 收到关闭控制面板命令
						return;
					case 1: // 取消
						throw new OperationCanceledException(cancellationToken);
					default: // WaitTimeout，超时
						throw new TimeoutException("等待超时");
				}
			}

			/// <summary>
			/// 处理接收到关闭控制面板
			/// </summary>
			public void DoReceiveCloseControlPanel()
			{
				autoResetEvent.Set();
			}
		}
		#endregion
	}
}
