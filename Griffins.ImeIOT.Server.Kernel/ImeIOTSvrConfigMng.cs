using GF_Gereric;
using Griffins;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 智制设备物联网中台服务配置信息管理对象
    /// </summary>
    internal static class ImeIOTSvrConfigMng
    {
        /// <summary>
        ///  测试设备设备型号
        /// </summary>
        private static readonly ImeModel _testImeModel = new ImeModel("TestImeModel");

        static ImeIOTSvrConfigMng()
        {
            AppCfgManager.OnConfigChanged += AppCfgManager_OnConfigChanged;
        }
        private static ImeIOTSvrConfig config = null;
        /// <summary>
        /// 配置信息
        /// </summary>
        public static ImeIOTSvrConfig Config
        {
            get
            {
                if (config == null)
                {
                    config = new ImeIOTSvrConfig();
                }
                return config;
            }
        }

        private static ImeModel imeModel = ImeModel.Unknown;
        /// <summary>
        /// 设备型号
        /// </summary>
        public static ImeModel ImeModel
        {
            get
            {
                if (imeModel == ImeModel.Unknown)
                    imeModel = ImeModel.Parse(AppFactoryCfgManager.XmlInfo.ReadString("ImeModel", _testImeModel.ToString()));
                return imeModel;
            }
        }

        private static void AppCfgManager_OnConfigChanged(object sender, System.IO.FileSystemEventArgs e)
        {
            config = null;
            bool writeDegbug = Config.WriteDebug;
            ImeMMProcessCommSvrMain.SetWriteDebugLog(writeDegbug);
        }
    }

    /// <summary>
    ///  智制设备物联网中台服务配置信息
    /// </summary>
    internal class ImeIOTSvrConfig
    {
        private const int defaultMaxProxyTcpCliCount = 50;
        private const int defaultProxyHTTPPort = 8898;
        private const int defaultProxyTCPIPPort = 8899;

        public ImeIOTSvrConfig()
        {
            setDefaultValues();
            loadIni();
        }

        /// <summary>
        /// 最多支持的代理TCPIP客户端连接数量
        /// </summary>
        public int MaxProxyTcpCliCount { get; private set; }
        /// <summary>
        /// 代理接口Http协议的端口
        /// </summary>
        public int ProxyHTTPPort { get; private set; }
        /// <summary>
        /// 代理接口Tcpip协议的端口
        /// </summary>
        public int ProxyTCPIPPort { get; private set; }
        /// <summary>
        /// 写调试状态信息
        /// </summary>
        public bool WriteDebug { get; private set; }

		private void loadIni()
        {
            try
            {
                MaxProxyTcpCliCount = AppCfgManager.XmlInfo.ReadInt32("MaxProxyTcpCliCount", defaultMaxProxyTcpCliCount);
                ProxyHTTPPort = AppCfgManager.XmlInfo.ReadInt32("ProxyHTTPPort", defaultProxyHTTPPort);
                ProxyTCPIPPort = AppCfgManager.XmlInfo.ReadInt32("ProxyTCPIPPort", defaultProxyTCPIPPort);
                WriteDebug = AppCfgManager.XmlInfo.ReadBoolean("WriteDebug", false);
			}
            catch
            {
                setDefaultValues();
                save();
            }
        }

        private void setDefaultValues()
        {
            MaxProxyTcpCliCount = defaultMaxProxyTcpCliCount;
            ProxyHTTPPort = defaultProxyHTTPPort;
            ProxyTCPIPPort = defaultProxyTCPIPPort;
            WriteDebug = false;
        }

        private void save()
        {
            AppCfgManager.XmlInfo.Write("MaxProxyTcpCliCount", MaxProxyTcpCliCount);
            AppCfgManager.XmlInfo.Write("ProxyHTTPPort", ProxyHTTPPort);
            AppCfgManager.XmlInfo.Write("ProxyTCPIPPort", ProxyTCPIPPort);

            AppCfgManager.XmlInfo.Write("WriteDebug", WriteDebug);
            AppCfgManager.Save();
        }
    }
}
