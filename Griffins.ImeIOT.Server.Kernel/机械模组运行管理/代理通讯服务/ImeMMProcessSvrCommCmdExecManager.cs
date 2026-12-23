using Griffins.Commu;
using Griffins.Commu.Generic;
using Griffins.Commu.Generic.TCPIP;
using Griffins.PF;
using Griffins.PFMng;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 机械模组进程服务端通讯命令执行管理对象
    /// </summary>
    internal class ImeMMProcessSvrCommCmdExecManager : SvrCommCmdExecManagerBase
    {
        public ImeMMProcessSvrCommCmdExecManager()
            : base(true, true, ImeIOTSvrConfigMng.Config.MaxProxyTcpCliCount, 1024, 5 * 60, false)
        {
        }

        /// <summary>
        /// 启动
        /// </summary>
        public void Start()
        {
            base.StartTcpipServer(new IPEndPoint(IPAddress.Any, ImeIOTSvrConfigMng.Config.ProxyTCPIPPort));
            base.StartHttpServer(ImeIOTSvrConfigMng.Config.ProxyHTTPPort);
        }

        /// <summary>
        /// 停止
        /// </summary>
        public void Stop()
        {
            base.StopTcpipServer();
            base.StopHttpServer();
        }

        /// <summary>
        /// 机械模组进程长连接到智制设备物联网中台服务的链路秘钥
        /// </summary>
        internal const string LinkSecret_ImeIOT = "6A0BF3E8";

        /// <summary>
        /// TCPIP长连接检查进程ID和秘钥是否正确时调用
        /// </summary>
        /// <param name="token">TCPIP服务异步套接字操作关联的用户或应用程序对象</param>
        /// <param name="linkID">进程ID</param>
        /// <param name="linkSecret">链路秘钥</param>
        /// <param name="errorMessage">返回的错误信息</param>
        /// <returns>正确：返回AnsPacketBase.ErrorCode_SUCCESS，错误：其它值</returns>
        protected override string _OnTcpipCheckLinkID_Secret(TcpipSvrAsyncUserToken token, string linkID, string linkSecret, out string errorMessage)
        {
            if (string.Compare(LinkSecret_ImeIOT, linkSecret, true) != 0)
            {
                //链路秘钥不正确
                errorMessage = "非法的链路秘钥";
                return CommCmdErrorCodeConst.InvalidLinkIDSecret;
            }
            // 获取设备包含的所有械模组进程
            string[] allMMProcessIDs = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllMMProcessID() ?? new string[0];
            bool isValid = false;
            foreach (var mmProcessID in allMMProcessIDs)
            {
                if (string.Compare(mmProcessID, linkID, true) == 0)
                {
                    isValid = true;
                    break;
                }
            }
            if (!isValid)
            {
                // 非法的进程ID
                errorMessage = "非法的进程ID";
                return CommCmdErrorCodeConst.NeedMoreLicense;
            }
            errorMessage = null;
            return CommCmdErrorCodeConst.SUCCESS;
        }

        /// <summary>
        ///  在TCPIP客户端连接时调用
        /// </summary>
        /// <param name="token">TCPIP服务异步套接字操作关联的用户或应用程序对象</param>
        protected override void _OnTcpipClientConnected(TcpipSvrAsyncUserToken token)
        {
            if (string.IsNullOrEmpty(token.LinkID))
                return;
            Task.Run(() =>
            {
                MMRunMngMain.RefreshImeMMProcessData(token.LinkID);
            });
        }

        /// <summary>
        /// 写调试日志
        /// </summary>
        /// <param name="linkID">进程ID</param>
        /// <param name="message">日志信息</param>
        protected override void _WriteDebugLog(string linkID, string message)
        {
            LogFileWiteManager.WriteDebugLog(linkID, message);
        }

        /// <summary>
        /// 服务端发送回调数据包给客户端
        /// </summary>
        /// <param name="processID">进程ID，可以是应用ID、第三方接出系统APPID、上级平台应用ID</param>
        /// <param name="isHTTP">是否使用HTTP协议</param>
        /// <param name="askPacket">请求包</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>应答数据包</returns>
        public AnsPacketBase ServerCallBackClient(string processID, bool isHTTP, AskPacketBase askPacket, int maxWaitingTime)
        {
            ExecCommandState execCommandState = new ExecCommandState();
            execCommandState.LinkID = processID;
            execCommandState.IsHTTP = isHTTP;
            CommuException tmpErr = null;
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    return _ExecToCliCmd(execCommandState, askPacket, maxWaitingTime);
                }
                catch (CommuException err)
                {
                    if (err.ErrorID == CommuExceptionErrorID.LinkIDNotExist)
                        throw;
                    tmpErr = err;
                    if (i < 2)
                        LogFileWiteManager.WriteErrorLog(err);
                }
            }
            throw tmpErr;
        }

        /// <summary>
        /// 字节流转换为通讯数据包
        /// </summary>
        /// <param name="token">TCPIP服务异步套接字操作关联的用户或应用程序对象</param>
        /// <param name="buff">通讯数据包字节流</param>
        /// <returns></returns>
        protected sealed override PacketBase _BytesToPacket(TcpipSvrAsyncUserToken token, byte[] buff)
        {
            return ImeProxyPacketConvert.BytesToPacket(buff);
        }

        /// <summary>
        ///通讯数据包转换为字节流
        /// </summary>
        /// <param name="token">TCPIP服务异步套接字操作关联的用户或应用程序对象</param>
        /// <param name="packet">通讯数据包</param>
        /// <returns>通讯数据包转换为的字节流</returns>
        protected sealed override byte[] _PacketToBytes(TcpipSvrAsyncUserToken token, PacketBase packet)
        {
            return ImeProxyPacketConvert.PacketToBytes(packet);
        }

        /// <summary>
        /// 获取指定数据包的日志显示信息
        /// </summary>
        /// <param name="aPacket">数据包</param>
        /// <returns>指定数据包的日志显示信息</returns>
        protected sealed override string _GetPacketDebugLogDispStr(PacketBase aPacket)
        {
            return ImeProxyPacketDisp.GetDispInfoStr(aPacket);
        }


        /// <summary>
        /// 创建异步套接字操作关联的用户或应用程序对象
        /// </summary>
        /// <returns>异步套接字操作关联的用户或应用程序对象</returns>
        protected override TcpipSvrAsyncUserToken _OnCreateAsyncUserToken()
        {
            var userToken = new SvrAsyncUserToken();
            return userToken;
        }

        #region 内部类型

        private class ExecCommandState : ExecCommandStateBase
        {
        }

        private class SvrAsyncUserToken : TcpipSvrAsyncUserToken
        {
        }

        #endregion
    }
}
