using Griffins.ApplicServ.NorthIntf;
using Griffins.Map;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    internal abstract class ImeCmdExecutorCallBack : IImeCmdExecutorCallBack
    {
        /// <summary>
        /// 创建机械模组进程调用对象接口实例
        /// </summary>
        /// <param name="serverKindID">服务种类标识</param>
        /// <param name="serverID">服务对象标识</param>
        /// <returns>机械模组进程调用对象接口实例</returns>
        ISvrObjCallForMMProcessClient IImeCmdExecutorCallBack.CreateSvrObjCallForMMProcess(ServerKindID serverKindID, ServerObjectID serverID)
        {
            return new SvrObjCallForMMProcessClient(serverKindID, serverID);
        }
        /// <summary>
        ///  创建变量值读写接口实例
        /// </summary>
        /// <returns>变量值读写接口实例</returns>
        IVarValueRW IImeCmdExecutorCallBack.CreateVarValueRW()
        {
            return new VarValueRW();
        }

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
        ImeDialogResult IImeCmdExecutorCallBack.ShowMessageBox(string text, string caption, ImeMessageBoxButtons buttons, ImeMessageBoxIcon icon, int maxWaitingTime)
        {
            return ClientShowDlgManager.ShowMessageBox(text, caption, buttons, icon, maxWaitingTime);
        }
		/// <summary>
		/// 服务端通知客户端服务端弹出一个指定控制面板窗口，方法执行时先阻塞服务端程序流程的执行，直到收到客户端窗口关闭消息才返回。
		/// </summary>
		/// <param name="viewID">控制面板界面ID</param>
		/// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
		/// <param name="cancellationToken">取消Token</param>
		void IImeCmdExecutorCallBack.ShowControlPanel(string viewID, int maxWaitingTime, CancellationToken cancellationToken = default)
        {
            _ShowControlPanel(viewID, maxWaitingTime, cancellationToken);
        }

        /// <summary>
        /// 服务端通知客户端服务端弹出一个指定控制面板窗口，方法执行时直接发送到客户端，不会阻塞。
        /// </summary>
        /// <param name="viewID">控制面板界面ID</param>
        void IImeCmdExecutorCallBack.ShowControlPanelAsync(string viewID)
        {
            _ShowControlPanelAsync(viewID);
        }

		/// <summary>
		/// 显示页面窗口
		/// </summary>
		/// <param name="pageAlias">页面编号</param>
		void IImeCmdExecutorCallBack.ShowPageWindow(string pageAlias)
        {
            INorthCall iNorthCall = NorthCallFactory.CreateNorthCall();
            ISendInfoToMapTml iSendInfoToMapTml = iNorthCall.CreateSendInfoToMapTml();
            InformInfo_ShowPageWindowInfo informInfo = new InformInfo_ShowPageWindowInfo(pageAlias);
            iSendInfoToMapTml.AsynSendToAllMapTml(InformInfo_ShowPageWindowInfo.InfoKindID, "", informInfo.ToJson());
        }

        /// <summary>
        /// 获取同步对象ID对应的自动重置事件
        /// </summary>
        /// <param name="syncObjID">同步对象ID</param>
        /// <returns>自动重置事件</returns>
        AutoResetEvent IImeCmdExecutorCallBack.GetSyncObj(Guid syncObjID)
        {
            return SyncPoolManager.Instance.GetCurrentPool().GetSyncObj(syncObjID);
        }

		/// <summary>
		/// 服务端通知客户端服务端弹出一个指定控制面板窗口，方法执行时先阻塞服务端程序流程的执行，直到收到客户端窗口关闭消息才返回。
		/// </summary>
		/// <param name="viewID">控制面板界面ID</param>
		/// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
		/// <param name="cancellationToken">取消Token</param>
		protected abstract void _ShowControlPanel(string viewID, int maxWaitingTime, CancellationToken cancellationToken = default);

        /// <summary>
        /// 服务端通知客户端服务端弹出一个指定控制面板窗口，法执行时直接发送到客户端，不会阻塞。
        /// </summary>
        /// <param name="viewID">控制面板界面ID</param>
        protected abstract void _ShowControlPanelAsync(string viewID);
	}
}
