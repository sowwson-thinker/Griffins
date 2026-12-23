using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.IO;
using Griffins.PF;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 复合机械模组管理对象
    /// </summary>
    internal static class ImeCompositeMMManager
    {
        /// <summary>
        /// 所有的复合机械模组运行时信息列表
        /// </summary>
        private static CompMMInfoList allCompMMInfoes = new CompMMInfoList();
        /// <summary>
        /// 初始化
        /// </summary>
        internal static void Init()
        {
            loadCompMMs();
        }

        /// <summary>
        /// 加载复合机械模组
        /// </summary>
        private static void loadCompMMs()
        {
            DirectoryInfo dirInfo = new DirectoryInfo(GriffinsCfgManager.ExeDir);
            DirectoryInfo parentDirInfo = dirInfo.Parent;
            string filePath = Path.Combine(parentDirInfo.FullName, "Share", "ImeIOT", "CompMM");
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);
            List<string> files = getFiles(filePath);
            foreach (string filename in files)
            {
                try
                {
                    ImeCompositeMMConfigData compMMConfigData = new ImeCompositeMMConfigData();
                    compMMConfigData.LoadFromFile(filename);
                    CompMMInfo compMMInfo = new CompMMInfo(compMMConfigData, filename);
                    allCompMMInfoes.Add(compMMInfo);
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
            getFilesOf(filePath, "*.CompMM", tmpFiles);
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
        /// 创建机械模组编号对应的机械模组运行时接口实例
        /// </summary>
        /// <param name="mmNumber">机械模组编号</param>
        /// <param name="branchID">复合组件实现分支ID</param>
        /// <param name="categoryID">分类ID</param>
        /// <returns>机械模组编号对应的机械模组运行时接口实例</returns>
        public static IMachineModulesMng CreateMachineModulesMng(MMNumber mmNumber, string branchID, out CategoryID categoryID)
        {
            categoryID = CategoryID.Unknown;
            CompMMInfo compMMInfo = allCompMMInfoes.Find(mmNumber);
            if (compMMInfo == null)
                return null;
            categoryID = compMMInfo.CategoryID;
            return compMMInfo.CreateRunTime(branchID);
        }

        /// <summary>
        /// 获取机械模组编号对应的复合组件实现分支ID列表
        /// </summary>
        /// <param name="mmNumber">机械模组编号</param>
        /// <returns>机械模组编号对应的复合组件实现分支ID列表</returns>
        public static string[] GetBranchIDs(MMNumber mmNumber)
        {
            CompMMInfo compMMInfo = allCompMMInfoes.Find(mmNumber);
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
            foreach (var item in allCompMMInfoes)
            {
                mmNumberes.Add(item.MMNumber);
            }
            return mmNumberes.ToArray();
        }


        #region 内部类型

        /// <summary>
        /// 复合机械模组信息
        /// </summary>
        private class CompMMInfo
        {
            /// <summary>
            /// 创建 CompMMInfo 新实例
            /// </summary>
            /// <param name="configData">复合机械模组配置数据</param>
            /// <param name="filename">文件名和路径</param>
            public CompMMInfo(ImeCompositeMMConfigData configData, string filename)
            {
                this.ConfigData = configData;
                this.Filename = filename;
                this.BranchIDs = new string[configData.IntfImplInfoes.Count];
                for (int i = 0; i < configData.IntfImplInfoes.Count; i++)
                {
                    this.BranchIDs[i] = configData.IntfImplInfoes[i].BranchID;
                }
            }

            /// <summary>
            /// 复合机械模组配置数据
            /// </summary>
            public ImeCompositeMMConfigData ConfigData { get; }

            ///<summary>
            /// 机械模组编号
            /// </summary>
            public MMNumber MMNumber
            {
                get { return ConfigData.MMNumber; }
            }

            /// <summary>
            /// 机械模组名称
            /// </summary>
            public string MMName
            {
                get { return ConfigData.MMName; }
            }

            /// <summary>
            /// 分类ID
            /// </summary>
            public CategoryID CategoryID
            {
                get { return ConfigData.CategoryID; }
            }

            /// <summary>
            /// 分支ID列表
            /// </summary>
            public string[] BranchIDs { get; }
            /// <summary>
            /// 插件文件名和路径
            /// </summary>
            public string Filename { get; }

            /// <summary>
            /// 创建指定复合组件实现分支ID的机械模组运行时接口实例
            /// </summary>
            /// <param name="branchID">复合组件实现分支ID</param>
            /// <returns>指定复合组件实现分支ID的机械模组运行时接口实例</returns>
            public IMachineModulesMng CreateRunTime(string branchID)
            {
                ImeCompositeCompIntfImplInfo compMMIntfImplInfo = ConfigData.IntfImplInfoes.Find(branchID);
                if (compMMIntfImplInfo == null)
                    throw new Exception($"不存在指定版本{branchID}对应的复合机械模组接口实现信息");
                return new ImeCompositeMMMng(ConfigData, branchID);
            }
        }

        /// <summary>
        /// 复合机械模组信息列表
        /// </summary>
        private class CompMMInfoList : List<CompMMInfo>
        {
            /// <summary>
            /// 查找机械模组编号对应的复合机械模组信息
            /// </summary>
            /// <param name="mmNumber">查找的机械模组编号</param>
            /// <returns>机械模组编号对应的复合机械模组信息</returns>
            public CompMMInfo Find(MMNumber mmNumber)
            {
                foreach (CompMMInfo mmDriverInfo in this)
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

            private static int CompareByMMNumber(CompMMInfo x, CompMMInfo y)
            {
                return string.Compare(x.MMNumber.ToString(), y.MMNumber.ToString());
            }

        }
        #endregion
    }
}
