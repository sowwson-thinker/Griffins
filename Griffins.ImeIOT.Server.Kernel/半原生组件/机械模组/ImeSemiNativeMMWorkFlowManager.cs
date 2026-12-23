using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.IO;
using Griffins.PF;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 半原生机械模组工作流管理对象
    /// </summary>
    internal static class ImeSemiNativeMMWorkFlowManager
    {
        /// <summary>
        /// 所有的复合机械模组运行时信息列表
        /// </summary>
        private static MMWorkFlowInfoList allMMWorkFlowInfoes = new MMWorkFlowInfoList();
        /// <summary>
        /// 初始化
        /// </summary>
        internal static void Init()
        {
            loadSemiNativeMMWorkFlows();
        }

        /// <summary>
        /// 加载复合机械模组
        /// </summary>
        private static void loadSemiNativeMMWorkFlows()
        {
			DirectoryInfo dirInfo = new DirectoryInfo(GriffinsCfgManager.ExeDir);
			DirectoryInfo parentDirInfo = dirInfo.Parent;
			string filePath = Path.Combine(dirInfo.Parent.FullName,"Share", "ImeIOT", "SemiMM");
			if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);
            List<string> files = getFiles(filePath);
            foreach (string filename in files)
            {
                try
                {
                    ImeSemiNativeMMConfigData configData = new ImeSemiNativeMMConfigData();
                    configData.LoadFromFile(filename);
                    MMWorkFlowInfo compMMInfo = new MMWorkFlowInfo(configData, filename);
                    allMMWorkFlowInfoes.Add(compMMInfo);
                }
                catch (Exception e)
                {
                    LogFileWiteManager.WriteErrorLog(e, $"文件{filename}加载失败");
                }
            }
        }

        private static List<string> getFiles(string filePath)
        {
            List<string> tmpFiles = new List<string>();
            getFilesOf(filePath, "*.SemiMM", tmpFiles);
            return tmpFiles;
        }

        private static void getFilesOf(string path, string searchPattern, List<string> tmpFiles)
        {
            if (!Directory.Exists(path))
                return;
            string[] files = Directory.GetFiles(path, searchPattern);
            foreach (string file in files)
                tmpFiles.Add(file);
            string[] dirs = Directory.GetDirectories(path);
            foreach (string dir in dirs)
            {
                getFilesOf(dir, searchPattern, tmpFiles);
            }
        }

        /// <summary>
        /// 获取机械模组编号对应的半原生机械模组配置数据
        /// </summary>
        /// <param name="mmNumber">机械模组编号</param>
        /// <returns>机械模组编号对应的半原生机械模组配置数据</returns>
        public static ImeSemiNativeMMConfigData GetImeSemiNativeMMConfigData(MMNumber mmNumber)
        {
            MMWorkFlowInfo compMMInfo = allMMWorkFlowInfoes.Find(mmNumber);
            if (compMMInfo == null)
                return null;
            return compMMInfo.ConfigData;
        }

        /// <summary>
        /// 获取机械模组编号对应的复合组件实现分支ID列表
        /// </summary>
        /// <param name="mmNumber">机械模组编号</param>
        /// <returns>机械模组编号对应的复合组件实现分支ID列表</returns>
        public static string[] GetBranchIDs(MMNumber mmNumber)
        {
            MMWorkFlowInfo compMMInfo = allMMWorkFlowInfoes.Find(mmNumber);
            if (compMMInfo == null)
                return null;
            return compMMInfo.BranchIDs;
        }

        /// <summary>
        ///  获取所有的复合机械模组列表
        /// </summary>
        /// <returns>所有的复合机械模组列表</returns>
        public static MMNumber[] GetAllCompMMs()
        {
            List<MMNumber> mmNumberes = new List<MMNumber>();
            foreach (var item in allMMWorkFlowInfoes)
            {
                mmNumberes.Add(item.MMNumber);
            }
            return mmNumberes.ToArray();
        }


        #region 内部类型

        /// <summary>
        /// 半原生机械模组工作流信息
        /// </summary>
        private class MMWorkFlowInfo
        {
            /// <summary>
            /// 创建 CompMMInfo 新实例
            /// </summary>
            /// <param name="configData">半原生机械模组配置数据</param>
            /// <param name="filename">文件名和路径</param>
            public MMWorkFlowInfo(ImeSemiNativeMMConfigData configData, string filename)
            {
                this.ConfigData = configData;
                this.Filename = filename;
                this.BranchIDs = new string[configData.FlowImplInfoes.Count];
                for (int i = 0; i < configData.FlowImplInfoes.Count; i++)
                {
                    this.BranchIDs[i] = configData.FlowImplInfoes[i].BranchID;
                }
            }

            /// <summary>
            /// 半原生机械模组配置数据
            /// </summary>
            public ImeSemiNativeMMConfigData ConfigData { get; }

            ///<summary>
            /// 机械模组编号
            /// </summary>
            public MMNumber MMNumber
            {
                get { return ConfigData.MMNumber; }
            }
            
            /// <summary>
            /// 分支ID列表
            /// </summary>
            public string[] BranchIDs { get; }
            /// <summary>
            /// 插件文件名和路径
            /// </summary>
            public string Filename { get; }
        }

        /// <summary>
        /// 半原生机械模组工作流信息列表
        /// </summary>
        private class MMWorkFlowInfoList : List<MMWorkFlowInfo>
        {
            /// <summary>
            /// 查找机械模组编号对应的复合机械模组信息
            /// </summary>
            /// <param name="mmNumber">查找的机械模组编号</param>
            /// <returns>机械模组编号对应的复合机械模组信息</returns>
            public MMWorkFlowInfo Find(MMNumber mmNumber)
            {
                foreach (MMWorkFlowInfo mmDriverInfo in this)
                {
                    if (mmDriverInfo.MMNumber == mmNumber)
                        return mmDriverInfo;
                }
                return null;
            }

            /// <summary>
            /// 按机械模组编号进行排序
            /// </summary>
            public void SortByMMNumber()
            {
                base.Sort(CompareByMMNumber);
            }

            private static int CompareByMMNumber(MMWorkFlowInfo x, MMWorkFlowInfo y)
            {
                return string.Compare(x.MMNumber.ToString(), y.MMNumber.ToString());
            }

        }
        #endregion
    }
}
