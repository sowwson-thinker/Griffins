using Griffins.Commu;
using Griffins.Commu.Generic;
using Griffins.PF;
using Griffins.PF.Server;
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
    ///  机械模组进程服务端通讯命令执行对象
    /// </summary>
    internal static class ImeMMProcessCmdExector_Svr
    {
        private static _ImeMMProcessCmdExector_Svr cmdExector;
        static ImeMMProcessCmdExector_Svr()
        {
            cmdExector = new _ImeMMProcessCmdExector_Svr();
        }

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            _ImeMMProcessCmdExector_Svr.AddHttpPacketType_Svr(ImeMMProcessCommSvrMain.CommCmdExecManager);
            ImeMMProcessCommSvrMain.CommCmdExecManager.AddOnReceiveAskPacketDele(cmdExector.OnReceiveAskPacket);
            cmdExector.SetCallBackDele(ImeMMProcessCommSvrMain.CommCmdExecManager.ServerCallBackClient); //设置服务端发送回调数据包给客户端委托
            cmdExector.SetCallBackPacketKind_UrlDele(ImeMMProcessCommSvrMain.CommCmdExecManager.SetCallBackPacketKind_Url);//设置设置进程ID对应的回调的HTTP服务URL列表委托
            if (_ServerStaticInfo.CheckHasConfiged())
                cmdExector.SetCbCmdUrlInfoes(getCbCmdUrlInfoFromDB());//从数据库中读取回调URL设置到服务端通讯命令执行管理对象实例
        }

        /// <summary>
        /// 【服务端→客户端】执行回调普通命令
        /// </summary>
        /// <param name="processID">进程ID</param>
        /// <param name="funcCategoryID">功能分类ID</param>
        /// <param name="functionID">功能ID</param>
        /// <param name="param">参数</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>响应数据</returns>
        public static string ExecSvrCbCommand(string processID, string funcCategoryID, string functionID, string param, int maxWaitingTime)
        {
            int count = 1000;
            CommuException tmpErr = null;
            for (int i = 0; i < count; i++)
            {
                try
                {
                    return cmdExector.ExecSvrCbCommand(processID, funcCategoryID, functionID, param, maxWaitingTime);
                }
                catch (Exception err)
                {
                    tmpErr = new CommuException(CommuExceptionErrorID.CommError, err.Message, err);
                    if (i < count - 1)
                    {
                        if ((err is CommuException) && ((err as CommuException).ErrorID == CommuExceptionErrorID.LinkIDNotExist))
                            break;
                        LogFileWiteManager.WriteErrorLog(err);
                    }
                }
            }
            throw tmpErr;
        }

        /// <summary>
        /// 【服务端→客户端】执行回调大数据命令
        /// </summary>
        /// <param name="processID">进程ID</param>
        /// <param name="funcCategoryID">功能分类ID（大小写无关的字符串，去前后空字符）</param>
        /// <param name="functionID">功能ID（大小写无关的字符串，去前后空字符）</param>
        /// <param name="param">功能参数（JSON的字符串表示，结构和功能ID相关联）</param>
        /// <param name="bigData">大数据</param>
        /// <param name="responseData">功能执行返回值，一般是JSON表示的一个结构数据</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>大数据返回结果</returns>
        public static byte[] ExecSvrCbBigDataCommand(string processID, string funcCategoryID, string functionID, string param, byte[] bigData, out string responseData, int maxWaitingTime)
        {
            int count = 1000;
            CommuException tmpErr = null;
            for (int i = 0; i < count; i++)
            {
                try
                {
                    return cmdExector.ExecSvrCbBigDataCommand(processID, funcCategoryID, functionID, param, bigData, out responseData, maxWaitingTime);
                }
                catch (Exception err)
                {
                    tmpErr = new CommuException(CommuExceptionErrorID.CommError, err.Message, err);
                    if (i < count - 1)
                    {
                        if ((err is CommuException) && ((err as CommuException).ErrorID == CommuExceptionErrorID.LinkIDNotExist))
                            break; 
                        LogFileWiteManager.WriteErrorLog(err);
                    }
                }
            }
            throw tmpErr;
        }

        /// <summary>
        /// 执行无需访问凭证普通命令
        /// </summary>
        /// <param name="funcCategoryID">功能分类ID（大小写无关的字符串，去前后空字符，最长32个字符）</param>
        /// <param name="functionID">功能标识（大小写无关的字符串，去前后空字符，最长32个字符）</param>
        /// <param name="cmdInfo">命令内容（XML的字符串表示，结构和命令ID相关联）</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>执行结果（JSON的字符串表示，结构和命令ID相关联）</returns>
        private static string execNoTokenCommand(string funcCategoryID, string functionID, string cmdInfo, int maxWaitingTime)
        {
            if (MachineModulesProxyCommand_Server.IsMe(funcCategoryID))
                return MachineModulesProxyCommand_Server.ExecNormalCommand(functionID, cmdInfo, maxWaitingTime);
            if (SubMachineModulesProxyCommand_Server.IsMe(funcCategoryID))
                return SubMachineModulesProxyCommand_Server.ExecNormalCommand(functionID, cmdInfo, maxWaitingTime);

            if (CallForMMProcessCommand_Server.IsMe(funcCategoryID))
                return CallForMMProcessCommand_Server.ExecNormalCommand(functionID, cmdInfo, maxWaitingTime);
            throw new Exception("不认识的功能分类ID");
        }

        /// <summary>
        /// 执行无需访问凭证大数据参数命令
        /// </summary>
        /// <param name="funcCategoryID">功能分类ID</param>
        /// <param name="functionID">功能ID</param>
        /// <param name="param">参数</param>
        /// <param name="bigData">大数据</param>
        /// <param name="responseData">功能执行返回值，一般是JSON表示的一个结构数据</param>
        /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
        /// <returns>大数据返回结果</returns>
        private static byte[] execNoTokenBigDataCommand(string funcCategoryID, string functionID, string param, byte[] bigData, out string responseData, int maxWaitingTime)
        {
            if (MachineModulesProxyCommand_Server.IsMe(funcCategoryID))
                return MachineModulesProxyCommand_Server.ExecBigDataCommand(functionID, param, bigData, out responseData, maxWaitingTime);
            if (SubMachineModulesProxyCommand_Server.IsMe(funcCategoryID))
                return SubMachineModulesProxyCommand_Server.ExecBigDataCommand(functionID, param, bigData, out responseData, maxWaitingTime);
       
            if (CallForMMProcessCommand_Server.IsMe(funcCategoryID))
                return CallForMMProcessCommand_Server.ExecBigDataCommand(functionID, param, bigData, out responseData, maxWaitingTime);
            throw new Exception("不认识的功能分类ID");
        }

        /// <summary>
        /// 修改进程ID对应的回调的HTTP服务URL
        /// </summary>
        ///<param name="processID">进程ID</param>
        ///<param name="cmdURL">普通回调命令的URL</param>
        ///<param name="bigDataCmdURL">大数据回调命令的URL</param>
        private static void updateCallBackUrl(string processID, string cmdURL, string bigDataCmdURL)
        {
            var mmProcessUrlBufInfo = new MMProcessUrlBufInfo()
            {
                ProcessID = processID,  
                IsHttp = true,
                CmdURL = cmdURL,
                BigDataCmdURL = bigDataCmdURL,
                UpdateTime = DateTime.Now,
            };
            ImeIOTKernel.IImeIOTKernelCallBack.IImeMMProcessData.UpdateMMProcessUrlBufInfo(mmProcessUrlBufInfo);
        }

        private static CbCmdUrlInfoList getCbCmdUrlInfoFromDB()
        {
            MMProcessUrlBufInfoList mmProcessUrlBufInfoes= ImeIOTKernel.IImeIOTKernelCallBack.IImeMMProcessData.ReadMMProcessUrlBufInfos();
            var cbCmdUrlInfoes = new CbCmdUrlInfoList();
            foreach (MMProcessUrlBufInfo item in mmProcessUrlBufInfoes)
            {
                if (!item.IsHttp)
                    continue;
                var cbCmdUrlInfo = new CbCmdUrlInfo()
                {
                    RouteID = item.ProcessID,
                    CmdURL = item.CmdURL,
                    BigDataCmdURL = item.BigDataCmdURL,
                };
                cbCmdUrlInfoes.Add(cbCmdUrlInfo);
            }

            return cbCmdUrlInfoes;
        }

        /// <summary>
        ///  获取指定应用的通讯方式
        /// </summary>
        /// <param name="processID">进程ID</param>
        /// <returns>是否为Http，true：是，false：否</returns>
        private static bool getIsHttp(string processID)
        {
            if (isHttpDict.ContainsKey(processID))
                return isHttpDict[processID];

            bool isHttp = ImeIOTKernel.IImeIOTKernelCallBack.IImeMMProcessData.GetMMProcessIsHttp(processID);            
            isHttpDict[processID] = isHttp;
            return isHttp;
        }

        private static ConcurrentDictionary<string, bool> isHttpDict = new ConcurrentDictionary<string, bool>();

        #region 通讯执行对象

        private class _ImeMMProcessCmdExector_Svr
             : CmdExector_SvrBase, IGenCli2SvrNoTokenCmdExector_SvrCallBack, IGenSvr2CliNoTokenCmdExector_SvrCallBack
        {

            /// <summary>
            /// 添加Http包种类对应的处理对象类型【服务端通讯命令执行管理对象使用】
            /// </summary>
            /// <param name="iServerAddHttpPacketType">服务端添加Http包种类对应的处理对象类型接口</param>
            public static void AddHttpPacketType_Svr(IServerAddHttpPacketType iServerAddHttpPacketType)
            {
                //无需访问凭证命令
                PacketCreater.AddHttpPacketType_Svr<ImeProxyNormalCmdAskPacket, ImeProxyNormalCmdAnswerPacket,
                                                ImeProxyBigDataCmdAskPacket, ImeProxyBigDataCmdAnswerPacket>(iServerAddHttpPacketType);
                //通用服务端回调客户端命令
                PacketCreater.AddHttpPacketType_NoTokenSvr<SetImeProxyCbUrlAskPacket, SetImeProxyCbUrlAnswerPacket,
                                         ImeProxyCbCmdAskPacket, ImeProxyCbCmdAnswerPacket,
                                         ImeProxyCbBigDataCmdAskPacket, ImeProxyCbBigDataCmdAnswerPacket
                                         >(iServerAddHttpPacketType);
            }
            private GenCli2SvrNoTokenCmdExector_Svr<ImeProxyNormalCmdAskPacket, ImeProxyNormalCmdAnswerPacket,
                                                ImeProxyBigDataCmdAskPacket, ImeProxyBigDataCmdAnswerPacket> noTokenCmd;
            private GenSvr2CliNoTokenCmdExector_Svr<SetImeProxyCbUrlAskPacket, SetImeProxyCbUrlAnswerPacket,
                                    ImeProxyCbCmdAskPacket, ImeProxyCbCmdAnswerPacket,
                                    ImeProxyCbBigDataCmdAskPacket, ImeProxyCbBigDataCmdAnswerPacket> cbCmd;


            /// <summary>
            /// 创建 ImeProxyCmdExector_Svr 新实例
            /// </summary>
            public _ImeMMProcessCmdExector_Svr() : base(null)
            {
                noTokenCmd = new GenCli2SvrNoTokenCmdExector_Svr<ImeProxyNormalCmdAskPacket, ImeProxyNormalCmdAnswerPacket,
                                                 ImeProxyBigDataCmdAskPacket, ImeProxyBigDataCmdAnswerPacket>(this);
                cbCmd = new GenSvr2CliNoTokenCmdExector_Svr<SetImeProxyCbUrlAskPacket, SetImeProxyCbUrlAnswerPacket,
                                    ImeProxyCbCmdAskPacket, ImeProxyCbCmdAnswerPacket,
                                    ImeProxyCbBigDataCmdAskPacket, ImeProxyCbBigDataCmdAnswerPacket>(this);
            }
            #region IGenCli2SvrNoTokenCmdExector_SvrCallBack 接口实现

            /// <summary>
            /// 执行无需访问凭证普通命令
            /// </summary>
            /// <param name="funcCategoryID">使功能分类ID（大小写无关的字符串，去前后空字符，最长32个字符）</param>
            /// <param name="functionID">功能标识（大小写无关的字符串，去前后空字符，最长32个字符）</param>
            /// <param name="cmdInfo">命令内容（XML的字符串表示，结构和命令ID相关联）</param>
            /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
            /// <returns>执行结果（JSON的字符串表示，结构和命令ID相关联）</returns>
            string IGenCli2SvrNoTokenCmdExector_SvrCallBack.ExecNoTokenCommand(string funcCategoryID, string functionID, string cmdInfo, int maxWaitingTime)
            {
                return execNoTokenCommand(funcCategoryID, functionID, cmdInfo, maxWaitingTime);
            }
            /// <summary>
            /// 执行无需访问凭证大数据参数命令
            /// </summary>
            /// <param name="funcCategoryID">功能分类ID</param>
            /// <param name="functionID">功能ID</param>
            /// <param name="param">参数</param>
            /// <param name="bigData">大数据</param>
            /// <param name="responseData">功能执行返回值，一般是JSON表示的一个结构数据</param>
            /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
            /// <returns>大数据返回结果</returns>
            byte[] IGenCli2SvrNoTokenCmdExector_SvrCallBack.ExecNoTokenBigDataCommand(string funcCategoryID, string functionID, string param, byte[] bigData, out string responseData, int maxWaitingTime)
            {
                return execNoTokenBigDataCommand(funcCategoryID, functionID, param, bigData, out responseData, maxWaitingTime);
            }

            #endregion

            #region IGenSvr2CliNoTokenCmdExector_SvrCallBack 接口实现

           
            /// <summary>
            /// 修改进程ID对应的回调的HTTP服务URL
            /// </summary>
            ///<param name="processID">进程ID</param>
            ///<param name="cmdURL">普通回调命令的URL</param>
            ///<param name="bigDataCmdURL">大数据回调命令的URL</param>
            void IGenSvr2CliNoTokenCmdExector_SvrCallBack.UpdateTpOnRampCallBackUrl(string processID, string cmdURL, string bigDataCmdURL)
            {
                updateCallBackUrl(processID, cmdURL, bigDataCmdURL);
            }
           

            /// <summary>
            ///  获取指定应用的通讯方式
            /// </summary>
            /// <param name="processID">进程ID</param>
            /// <returns>是否为Http，true：是，false：否</returns>
            bool IGenSvr2CliNoTokenCmdExector_SvrCallBack.GetIsHttp(string processID)
            {
                return getIsHttp(processID);
            }

            #endregion

            /// <summary>
            /// 收到请求包
            /// </summary>
            /// <param name="isHTTP">是否使用HTTP协议</param>
            /// <param name="askPacket">请求包</param>
            /// <param name="sendPacketDele">使用接收的数据包相同的通道发送数据包回调委托</param>
            /// <returns>是否已经处理，true：已经处理，false:未处理</returns>
            public override bool OnReceiveAskPacket(bool isHTTP, AskPacketBase askPacket, DelegateSendAnsPacket sendPacketDele)
            {
                if (noTokenCmd.OnReceiveAskPacket(isHTTP, askPacket, sendPacketDele))
                    return true;
                return false;
            }

            /// <summary>
            /// 设置服务端回调客户端命令Url
            /// </summary>
            public void SetCbCmdUrlInfoes(CbCmdUrlInfoList cbCmdUrlInfoes)
            {
                cbCmd.SetCbCmdUrlInfoes(cbCmdUrlInfoes);
            }

            /// <summary>
            /// 【服务端→客户端】执行回调普通命令
            /// </summary>
            /// <param name="processID">进程ID</param>
            /// <param name="funcCategoryID">功能分类ID</param>
            /// <param name="functionID">功能ID</param>
            /// <param name="param">参数</param>
            /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
            /// <returns>响应数据</returns>
            public string ExecSvrCbCommand(string processID, string funcCategoryID, string functionID, string param, int maxWaitingTime)
            {
                return cbCmd.ExecSvrCbCommand(processID, funcCategoryID, functionID, param, maxWaitingTime);
            }

            /// <summary>
            /// 【服务端→客户端】执行回调大数据命令
            /// </summary>
            /// <param name="processID">进程ID</param>
            /// <param name="funcCategoryID">功能分类ID（大小写无关的字符串，去前后空字符）</param>
            /// <param name="functionID">功能ID（大小写无关的字符串，去前后空字符）</param>
            /// <param name="param">功能参数（JSON的字符串表示，结构和功能ID相关联）</param>
            /// <param name="bigData">大数据</param>
            /// <param name="responseData">功能执行返回值，一般是JSON表示的一个结构数据</param>
            /// <param name="maxWaitingTime">最长等待时间（毫秒），Timeout.Infinite（-1）表示一直等待</param>
            /// <returns>大数据返回结果</returns>
            public byte[] ExecSvrCbBigDataCommand(string processID, string funcCategoryID, string functionID, string param, byte[] bigData, out string responseData, int maxWaitingTime)
            {
                return cbCmd.ExecSvrCbBigDataCommand(processID, funcCategoryID, functionID, param, bigData, out responseData, maxWaitingTime);
            }
        }

        #endregion
    }
}
