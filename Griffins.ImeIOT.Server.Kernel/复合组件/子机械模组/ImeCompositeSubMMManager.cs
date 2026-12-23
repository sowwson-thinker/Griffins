using System;
using System.Collections.Generic;
using System.IO;
using Griffins.PF;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 复合子机械模组管理对象
    /// </summary>
    internal static class ImeCompositeSubMMManager
    {
        /// <summary>
        /// 所有的复合子机械模组运行时信息列表
        /// </summary>
        private static CompositeSubMMInfoList allCompSubMMInfoes = new CompositeSubMMInfoList();
        /// <summary>
        /// 初始化
        /// </summary>
        internal static void Init()
        {
            loadCompSubMMs();
        }

        /// <summary>
        /// 加载复合子机械模组
        /// </summary>
        private static void loadCompSubMMs()
        {
            DirectoryInfo dirInfo = new DirectoryInfo(GriffinsCfgManager.ExeDir);
            DirectoryInfo parentDirInfo = dirInfo.Parent;
            string filePath = Path.Combine(parentDirInfo.FullName, "Share", "ImeIOT", "CompSubMM");
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);
            List<string> files = getFiles(filePath);
            foreach (string filename in files)
            {
                try
                {
                    ImeCompositeSubMMConfigData compSubMMConfigData = new ImeCompositeSubMMConfigData();
                    compSubMMConfigData.LoadFromFile(filename);
                    CompositeSubMMInfo compSubMMInfo = new CompositeSubMMInfo(compSubMMConfigData, filename);
                    allCompSubMMInfoes.Add(compSubMMInfo);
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
            getFilesOf(filePath, "*.CompSubMM", tmpFiles);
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
		/// 创建子机械模组型号对应的子机械模组定义接口实例
		/// </summary>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <param name="branchID">复合子机械模组实现分支ID</param>
		/// <param name="categoryID">分类ID</param>
		/// <returns>子机械模组型号对应的子机械模组定义接口实例</returns>
		public static ISubMachineModulesDefMng CreateSubMMMng(SubMMModel subMMModel, string branchID, out CategoryID categoryID)
        {
            categoryID = CategoryID.Unknown;
            CompositeSubMMInfo compSubMMInfo = allCompSubMMInfoes.Find(subMMModel);
            if (compSubMMInfo == null)
                return null;
            categoryID = compSubMMInfo.CategoryID;
            return compSubMMInfo.CreateSubMMMng(branchID);
        }

		/// <summary>
		/// 创建指定复合子机械模组实现分支ID的子机械模组对象接口实例
		/// </summary>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <param name="branchID">复合子机械模组实现分支ID</param>
		/// <returns>指定复合子机械模组实现分支ID的子机械模组对象接口实例</returns>
		public static ISubMachineModulesObjMng CreateSubMachineModulesObjMng(SubMMModel subMMModel, string branchID)
		{
			CompositeSubMMInfo compSubMMInfo = allCompSubMMInfoes.Find(subMMModel);
			if (compSubMMInfo == null)
				return null;
			return compSubMMInfo.CreateSubMachineModulesObjMng(branchID);
		}

		/// <summary>
		/// 创建指定复合子机械模组实现分支ID的子机械模组对象命令执行管理接口实例
		/// </summary>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <param name="branchID">复合子机械模组实现分支ID</param>
		/// <returns>指定复合子机械模组实现分支ID的子机械模组对象命令执行管理接口实例</returns>
		public static ISubMachineModulesObjCmdExecutorMng CreateSubMachineModulesObjCmdExecutorMng(SubMMModel subMMModel, string branchID)
		{
			CompositeSubMMInfo compSubMMInfo = allCompSubMMInfoes.Find(subMMModel);
			if (compSubMMInfo == null)
				return null;
			return compSubMMInfo.CreateSubMachineModulesObjCmdExecutorMng(branchID);
		}

		/// <summary>
		/// 创建指定复合子机械模组实现分支ID的子机械模组对象命令执行管理接口实例
		/// </summary>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <param name="branchID">复合子机械模组实现分支ID</param>
		/// <returns>指定复合子机械模组实现分支ID的子机械模组对象命令执行管理接口实例</returns>
		public static IInspectionCalibrationParamCollectObjMng CreateInspectionCalibrationParamCollectObjMng(SubMMModel subMMModel, string branchID)
		{
			CompositeSubMMInfo compSubMMInfo = allCompSubMMInfoes.Find(subMMModel);
			if (compSubMMInfo == null)
				return null;
			return compSubMMInfo.CreateInspectionCalibrationParamCollectObjMng(branchID);
		}

		/// <summary>
		/// 获取子机械模组型号对应的复合子机械模组实现分支ID列表
		/// </summary>
		/// <param name="subMMModel">子机械模组型号</param>
		/// <returns>子机械模组型号对应的复合子机械模组实现分支ID列表</returns>
		public static string[] GetBranchIDs(SubMMModel subMMModel)
        {
            CompositeSubMMInfo compSubMMInfo = allCompSubMMInfoes.Find(subMMModel);
            if (compSubMMInfo == null)
                return null;
            return compSubMMInfo.BranchIDs;
        }

        /// <summary>
        ///  获取所有的复合子机械模组列表
        /// </summary>
        /// <returns>所有的复合子机械模组列表</returns>
        public static SubMMModel[] GetAllCompSubMMs()
        {
            List<SubMMModel> subMMModeles = new List<SubMMModel>();
            foreach (var item in allCompSubMMInfoes)
            {
                subMMModeles.Add(item.SubMMModel);
            }
            return subMMModeles.ToArray();
        }


        #region 内部类型

        /// <summary>
        /// 复合子机械模组信息
        /// </summary>
        private class CompositeSubMMInfo
        {
            /// <summary>
            /// 创建 CompositeSubMMInfo 新实例
            /// </summary>
            /// <param name="configData">复合子机械模组配置数据</param>
            /// <param name="filename">文件名和路径</param>
            public CompositeSubMMInfo(ImeCompositeSubMMConfigData configData, string filename)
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
            /// 复合子机械模组配置数据
            /// </summary>
            public ImeCompositeSubMMConfigData ConfigData { get; }

            ///<summary>
            /// 子机械模组型号
            /// </summary>
            public SubMMModel SubMMModel
            {
                get { return ConfigData.SubMMModel; }
            }

            /// <summary>
            /// 子机械模组名称
            /// </summary>
            public string SubMMName
            {
                get { return ConfigData.SubMMName; }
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
            /// 分类ID
            /// </summary>
            public CategoryID CategoryID
            {
                get { return ConfigData.CategoryID; }
            }

			/// <summary>
			/// 创建指定复合子机械模组实现分支ID的子机械模组定义接口实例
			/// </summary>
			/// <param name="branchID">复合子机械模组实现分支ID</param>
			/// <returns>指定复合子机械模组实现分支ID的子机械模组定义接口实例</returns>
			public ISubMachineModulesDefMng CreateSubMMMng(string branchID)
            {
                ImeCompositeCompIntfImplInfo compMMIntfImplInfo = ConfigData.IntfImplInfoes.Find(branchID);
                if (compMMIntfImplInfo == null)
                    throw new Exception($"不存在指定版本{branchID}对应的复合子机械模组接口实现信息");
                return new ImeCompSubMMMng(ConfigData, branchID);
            }

			/// <summary>
			/// 创建指定复合子机械模组实现分支ID的子机械模组对象接口实例
			/// </summary>
			/// <param name="branchID">复合子机械模组实现分支ID</param>
			/// <returns>指定复合子机械模组实现分支ID的子机械模组对象接口实例</returns>
			public ISubMachineModulesObjMng CreateSubMachineModulesObjMng(string branchID)
			{
				ImeCompositeCompIntfImplInfo compMMIntfImplInfo = ConfigData.IntfImplInfoes.Find(branchID);
				if (compMMIntfImplInfo == null)
					throw new Exception($"不存在指定版本{branchID}对应的复合子机械模组接口实现信息");
				return new ImeCompSubMachineModulesObjMng(ConfigData, branchID);
			}

			/// <summary>
			/// 创建指定复合子机械模组实现分支ID的子机械模组对象命令执行管理接口实例
			/// </summary>
			/// <param name="branchID">复合子机械模组实现分支ID</param>
			/// <returns>指定复合子机械模组实现分支ID的子机械模组对象命令执行管理接口实例</returns>
			public ISubMachineModulesObjCmdExecutorMng CreateSubMachineModulesObjCmdExecutorMng(string branchID)
			{
				ImeCompositeCompIntfImplInfo compMMIntfImplInfo = ConfigData.IntfImplInfoes.Find(branchID);
				if (compMMIntfImplInfo == null)
					throw new Exception($"不存在指定版本{branchID}对应的复合子机械模组接口实现信息");
				return new ImeCompSubMachineModulesObjCmdExecutorMng(ConfigData, branchID);
			}

			/// <summary>
			/// 创建指定复合子机械模组实现分支ID的子机械模组对象命令执行管理接口实例
			/// </summary>
			/// <param name="branchID">复合子机械模组实现分支ID</param>
			/// <returns>指定复合子机械模组实现分支ID的子机械模组对象命令执行管理接口实例</returns>
			public IInspectionCalibrationParamCollectObjMng CreateInspectionCalibrationParamCollectObjMng(string branchID)
			{
				ImeCompositeCompIntfImplInfo compMMIntfImplInfo = ConfigData.IntfImplInfoes.Find(branchID);
				if (compMMIntfImplInfo == null)
					throw new Exception($"不存在指定版本{branchID}对应的复合子机械模组接口实现信息");
                throw new NotSupportedException();
			}
		}

        /// <summary>
        /// 复合子机械模组信息列表
        /// </summary>
        private class CompositeSubMMInfoList : List<CompositeSubMMInfo>
        {
            /// <summary>
            /// 查找子机械模组型号对应的复合子机械模组信息
            /// </summary>
            /// <param name="subMMModel">查找的子机械模组型号</param>
            /// <returns>子机械模组型号对应的复合子机械模组信息</returns>
            public CompositeSubMMInfo Find(SubMMModel subMMModel)
            {
                foreach (CompositeSubMMInfo compSubMMInfo in this)
                {
                    if (compSubMMInfo.SubMMModel == subMMModel)
                        return compSubMMInfo;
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

            private static int CompareBySubMMModel(CompositeSubMMInfo x, CompositeSubMMInfo y)
            {
                return string.Compare(x.SubMMModel.ToString(), y.SubMMModel.ToString());
            }

        }
        #endregion
    }
}
