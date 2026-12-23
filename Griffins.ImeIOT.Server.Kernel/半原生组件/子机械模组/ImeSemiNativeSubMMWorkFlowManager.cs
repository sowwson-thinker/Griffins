using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Griffins.PF;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 半原生子机械模组工作流管理对象
    /// </summary>
    internal static class ImeSemiNativeSubMMWorkFlowManager
    {
        /// <summary>
        /// 所有的复合机械模组运行时信息列表
        /// </summary>
        private static SubMMWorkFlowInfoList allSubMMWorkFlowInfoes = new SubMMWorkFlowInfoList();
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
			//string filePath = Path.Combine(GriffinsCfgManager.ExeDir, "ImeIOT", "SemiSubMM");
			string filePath = Path.Combine(dirInfo.Parent.FullName, "Share", "ImeIOT", "SemiSubMM");

            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);
            List<string> files = getFiles(filePath);
            foreach (string filename in files)
            {
                try
                {
                    ImeSemiNativeSubMMConfigData configData = new ImeSemiNativeSubMMConfigData();
                    configData.LoadFromFile(filename);
                    SubMMWorkFlowInfo compMMInfo = new SubMMWorkFlowInfo(configData, filename);
                    allSubMMWorkFlowInfoes.Add(compMMInfo);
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
            getFilesOf(filePath, "*.SemiSubMM", tmpFiles);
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
        /// 获取子机械模组型号对应的半原生机械模组配置数据
        /// </summary>
        /// <param name="subMMModel">子机械模组型号</param>
        /// <returns>子机械模组型号对应的半原生机械模组配置数据</returns>
        public static ImeSemiNativeSubMMConfigData GetImeSemiNativeSubMMConfigData(SubMMModel subMMModel)
        {
            SubMMWorkFlowInfo compMMInfo = allSubMMWorkFlowInfoes.Find(subMMModel);
            if (compMMInfo == null)
                return null;
            return compMMInfo.ConfigData;
        }

        /// <summary>
        /// 获取子机械模组型号对应的复合组件实现分支ID列表
        /// </summary>
        /// <param name="subMMModel">子机械模组型号</param>
        /// <returns>子机械模组型号对应的复合组件实现分支ID列表</returns>
        public static string[] GetBranchIDs(SubMMModel subMMModel)
        {
            SubMMWorkFlowInfo compMMInfo = allSubMMWorkFlowInfoes.Find(subMMModel);
            if (compMMInfo == null)
                return null;
            return compMMInfo.BranchIDs;
        }

        /// <summary>
        ///  获取所有的复合机械模组列表
        /// </summary>
        /// <returns>所有的复合机械模组列表</returns>
        public static SubMMModel[] GetAllSubMMModels()
        {
            List<SubMMModel> mmNumberes = new List<SubMMModel>();
            foreach (var item in allSubMMWorkFlowInfoes)
            {
                mmNumberes.Add(item.SubMMModel);
            }
            return mmNumberes.ToArray();
        }


        #region 内部类型

        /// <summary>
        /// 半原生子机械模组工作流信息
        /// </summary>
        private class SubMMWorkFlowInfo
        {
            /// <summary>
            /// 创建 SubMMWorkFlowInfo 新实例
            /// </summary>
            /// <param name="configData">半原生机械模组配置数据</param>
            /// <param name="filename">文件名和路径</param>
            public SubMMWorkFlowInfo(ImeSemiNativeSubMMConfigData configData, string filename)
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
            /// 半原生子机械模组配置数据
            /// </summary>
            public ImeSemiNativeSubMMConfigData ConfigData { get; }

            ///<summary>
            /// 子机械模组型号
            /// </summary>
            public SubMMModel SubMMModel
            {
                get { return ConfigData.SubMMModel; }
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
        /// 半原生子机械模组工作流信息列表
        /// </summary>
        private class SubMMWorkFlowInfoList : List<SubMMWorkFlowInfo>
        {
            /// <summary>
            /// 查找子机械模组型号对应的半原生子机械模组工作流信息
            /// </summary>
            /// <param name="subMMModel">查找的子机械模组型号</param>
            /// <returns>子机械模组型号对应的半原生子机械模组工作流信息</returns>
            public SubMMWorkFlowInfo Find(SubMMModel subMMModel)
            {
                foreach (SubMMWorkFlowInfo item in this)
                {
                    if (item.SubMMModel == subMMModel)
                        return item;
                }
                return null;
            }

            /// <summary>
            /// 按子机械模组型号进行排序
            /// </summary>
            public void SortBySubMMModel()
            {
                base.Sort(CompareBySubMMModel);
            }

            private static int CompareBySubMMModel(SubMMWorkFlowInfo x, SubMMWorkFlowInfo y)
            {
                return string.Compare(x.SubMMModel.ToString(), y.SubMMModel.ToString());
            }

        }
        #endregion
    }
}
