using Griffins.Map;
using Griffins.PF;
using Griffins.PF.Server;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 设备配置数据数据管理对象
    /// </summary>
    public static class ImeConfigDataManager
    {
        /// <summary>
        ///  初始化
        /// </summary>
        public static void Init()
        {
            //订阅获取标准界面数据对象定义信息的交互信息
            ServerInfoProcessRegister.RegisterMutualInfoProcessDelegate(MutualInfo_GetUIDataObjKindInfoes.InfoKindID, doGetUIDataObjKindInfoes);
            //订阅执行获取界面数据对象实例信息的交互信息
            ServerInfoProcessRegister.RegisterMutualInfoProcessDelegate(MutualInfo_GetUIDataObjInstInfoes.InfoKindID, doGetUIDataObjInstInfoes);
            //订阅执行获取子界面数据对象项名称字典的交互信息
            ServerInfoProcessRegister.RegisterMutualInfoProcessDelegate(MutualInfo_GetSubUIProObjItemNamesInfoes.InfoKindID, doGetSubUIProObjItemNamesInfoes);
            readEletronicCfgData();
			readFactoryConfigData();
            readInitConfigData();
			readCalibrationConfigData();
		}

        /// <summary>
        /// 获取标准界面数据对象定义信息的交互信息
        /// </summary>
        /// <param name="infoKind"></param>
        /// <param name="info"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        private static MutualInfoResponseBase doGetUIDataObjKindInfoes(GriffinsInfoKindID infoKind, MutualInfoBase info, CancellationToken token)
        {
            if (ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData == null)
                throw new Exception("获取设备能力数据为空");
            var mutualInfo = (MutualInfo_GetUIDataObjKindInfoes)info;
            UIDataObjKindInfoList kindInfoes = getAllUIDataObjKindInfoes();
            return new MutualInfo_GetUIDataObjKindInfoes_Response(ImeIOTConst.SubSysID, kindInfoes);
        }

        #region  获取所有的界面数据对象种类信息列表
        /// <summary>
        /// 获取所有的界面数据对象种类信息列表
        /// </summary>
        /// <returns>所有的界面数据对象种类信息列表</returns>
        private static UIDataObjKindInfoList getAllUIDataObjKindInfoes()
        {
            var uiDataObjKindInfoes = new UIDataObjKindInfoList();
            //得到机械模组的界面数据对象种类信息
            uiDataObjKindInfoes.AddRange(getMMUIDataObjKindInfoes());
            //得到子机械模组的界面数据对象种类信息
            uiDataObjKindInfoes.AddRange(getSubMMUIDataObjKindInfoes());
            return uiDataObjKindInfoes;
        }

        private static UIDataObjKindInfoList getMMUIDataObjKindInfoes()
        {
            var uiDataObjKindInfoes = new UIDataObjKindInfoList();
            //根据设备能力数据得到所有的机械模组列表
            ImeCapabData_MMList imeCapabData_MMs = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_MMes();
            MMNumber[] allMMNumberes = imeCapabData_MMs.GetAllMMNumberes();
            foreach (var mmNumber in allMMNumberes)
            {
                IMachineModulesMng iMachineModulesMng = MachineModulesPluginManager.GetMachineModulesMng(mmNumber, out _);
                if (iMachineModulesMng == null)
                    throw new Exception("不存在机械模组编号对应的机械模组插件");
                IMachineModulesCabilityDef iMachineModulesCabilityDef = iMachineModulesMng.CretaeCabilityDef();
                if (iMachineModulesCabilityDef == null)
                    throw new Exception("不存在机械模组编号对应的机械模组能力定义接口");
                UIDataObjKindInfo uiDataObjKindInfo = new UIDataObjKindInfo
                {
                    ObjKind = ManagingPointKind.Parse(mmNumber.ToString()),
                    ObjKindName = iMachineModulesMng.MMName,
                    Category = ImeIOTConst.UIDataObjCategory_MM,
                    Props = new GFUIPropDefInfoList(),
                    Commands = null,
                };
                uiDataObjKindInfoes.Add(uiDataObjKindInfo);

                if (iMachineModulesCabilityDef.UICommands != null)
                    uiDataObjKindInfo.Commands = iMachineModulesCabilityDef.UICommands.ToGFMethodDefInfoes();

                foreach (var uiDataObjPropInfo in ImeUIDataObjPropertyIDConst.MMGenUIDataObjProps)
                    uiDataObjKindInfo.Props.Add(uiDataObjPropInfo);
                ImeCompPropDefInfoList uiDataObjProps = iMachineModulesCabilityDef.UIDataObjProps;
                if (uiDataObjProps != null)
                {
                    foreach (var uiDataObjPropInfo in uiDataObjProps)
                        uiDataObjKindInfo.Props.Add(uiDataObjPropInfo.ToUIDataObjPropDefInfo());
                }
            }
            return uiDataObjKindInfoes;
        }

        private static UIDataObjKindInfoList getSubMMUIDataObjKindInfoes()
        {
            var uiDataObjKindInfoes = new UIDataObjKindInfoList();
            //根据设备能力数据得到所有的子机械模组列表
            ImeCapabData_SubMMList imeCapabData_SubMMs = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_SubMMes();
            SubMMModel[] allSubMMModels = imeCapabData_SubMMs.GetAllSubMMModels();
            foreach (var subMMModel in allSubMMModels)
            {
				ISubMachineModulesDefMng iSubMachineModulesDefMng = SubMachineModulesDefPluginManager.GetSubMachineModulesDefMng(subMMModel, out _);
                if (iSubMachineModulesDefMng == null)
                    throw new Exception("不存在子机械模组型号对应的子机械模组插件");
                ISubMachineModulesCabilityDef iSubMachineModulesCabilityDef = iSubMachineModulesDefMng.CretaeCabilityDef();
                if (iSubMachineModulesCabilityDef == null)
                    throw new Exception("不存在子机械模组型号对应的子机械模组能力定义接口");
                UIDataObjKindInfo uiDataObjKindInfo = new UIDataObjKindInfo
                {
                    ObjKind = ManagingPointKind.Parse(subMMModel.ToString()),
                    ObjKindName = iSubMachineModulesDefMng.SubMMName,
                    Category = ImeIOTConst.UIDataObjCategory_SubMM,
                    Props = new GFUIPropDefInfoList(),
                    Commands = null,
                };
                uiDataObjKindInfoes.Add(uiDataObjKindInfo);

                if (iSubMachineModulesCabilityDef.UICommands != null)
                    uiDataObjKindInfo.Commands = iSubMachineModulesCabilityDef.UICommands.ToGFMethodDefInfoes();

                foreach (var uiDataObjPropInfo in ImeUIDataObjPropertyIDConst.SubMMGenUIDataObjProps)
                    uiDataObjKindInfo.Props.Add(uiDataObjPropInfo);
                ImeCompPropDefInfoList uiDataObjProps = iSubMachineModulesCabilityDef.UIDataObjProps;
                if (uiDataObjProps != null)
                {
                    foreach (var uiDataObjPropInfo in uiDataObjProps)
                        uiDataObjKindInfo.Props.Add(uiDataObjPropInfo.ToUIDataObjPropDefInfo());
                }
            }
            return uiDataObjKindInfoes;
        }

        #endregion

        /// <summary>
        /// 执行获取界面数据对象实例信息的交互信息
        /// </summary>
        /// <param name="infoKind"></param>
        /// <param name="info"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        private static MutualInfoResponseBase doGetUIDataObjInstInfoes(GriffinsInfoKindID infoKind, MutualInfoBase info, CancellationToken token)
        {
            if (ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData == null)
                throw new Exception("获取设备能力数据为空");
            var mutualInfo = (MutualInfo_GetUIDataObjInstInfoes)info;
            UIDataObjInstInfoList instInfoes = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllUIDataObjInstInfoes() ?? new UIDataObjInstInfoList();
            return new MutualInfo_GetUIDataObjInstInfoes_Response(ImeIOTConst.SubSysID, instInfoes);
        }

        /// <summary>
        /// 执行获取子界面数据对象项名称字典的交互信息
        /// </summary>
        /// <param name="infoKind"></param>
        /// <param name="info"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        private static MutualInfoResponseBase doGetSubUIProObjItemNamesInfoes(GriffinsInfoKindID infoKind, MutualInfoBase info, CancellationToken token)
        {
            if (ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData == null)
                throw new Exception("获取设备能力数据为空");
            var mutualInfo = (MutualInfo_GetSubUIProObjItemNamesInfoes)info;
            UIDataObjInstInfo uIDataObjInstInfo = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData.GetAllUIDataObjInstInfoes().Find(mutualInfo.Alias);
            if (uIDataObjInstInfo == null)
            {
                throw new Exception($"未找到实例别名为{mutualInfo.Alias}的界面数据实例信息");
            }
            ImeCapabData_MMList imeCapabData_MMs = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData.GetAllImeCapabData_MMes();
            ImeCapabData_MM imeCapabData_MM = imeCapabData_MMs.Find(MMAlias.Parse(mutualInfo.Alias));
            if (imeCapabData_MM != null)
            {
                IMachineModulesMng iMachineModulesMng = createMachineModulesMng(imeCapabData_MM, out _);
                IMachineModulesCabilityDef iMachineModulesCabilityDef = iMachineModulesMng.CretaeCabilityDef();
                IMachineModulesDefSvr iMachineModulesDefSvr = iMachineModulesCabilityDef.CreateIMachineModulesDefSvr(imeCapabData_MM.Alias, FactoryConfigData.GetMMCfgInfo(imeCapabData_MM.Alias));
                if (iMachineModulesDefSvr != null)
                {
                    MachineModulesDefSvrCallBack callBack = new MachineModulesDefSvrCallBack(imeCapabData_MM.Alias);
                    iMachineModulesDefSvr.Init(callBack);
                    Dictionary<string, string> itemNames = iMachineModulesDefSvr.GetSubUIProObjItemNames(mutualInfo.ObjInstPropPath);
                    return new MutualInfo_GetSubUIProObjItemNamesInfoes_Response(itemNames);
                }                
            }
            ImeCapabData_SubMMList imeCapabData_SubMMs = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData.GetAllImeCapabData_SubMMes();
            ImeCapabData_SubMM imeCapabData_SubMM = imeCapabData_SubMMs.Find(SubMMAlias.Parse(mutualInfo.Alias));
            if (imeCapabData_SubMM != null)
            {
				ISubMachineModulesDefMng iSubMachineModulesMng = createSubMachineModulesMng(imeCapabData_SubMM, out _);
                ISubMachineModulesCabilityDef iSubMachineModulesCabilityDef = iSubMachineModulesMng.CretaeCabilityDef();
                ISubMachineModulesDefSvr iSubMachineModulesDefSvr = iSubMachineModulesCabilityDef.CreateISubMachineModulesDefSvr(imeCapabData_SubMM.Alias, FactoryConfigData.GetSubMMCfgInfo(imeCapabData_SubMM.Alias), imeCapabData_SubMM.DevicePropValues);
                if (iSubMachineModulesDefSvr != null)
                {
                    SubMachineModulesDefSvrCallBack callBack = new SubMachineModulesDefSvrCallBack(imeCapabData_SubMM.Alias);
                    iSubMachineModulesDefSvr.Init(callBack);
                    Dictionary<string, string> itemNames = iSubMachineModulesDefSvr.GetSubUIProObjItemNames(mutualInfo.ObjInstPropPath);
                    return new MutualInfo_GetSubUIProObjItemNamesInfoes_Response(itemNames);
                }
            }
            return new MutualInfo_GetSubUIProObjItemNamesInfoes_Response(new Dictionary<string, string>());
        }

        private static IMachineModulesMng createMachineModulesMng(ImeCapabData_MM imeCapabData_MM, out CategoryID categoryID)
        {
            //复合机械模组只能在设备服务本地进程内执行，所以先判断是否为复合机械模组
            if (imeCapabData_MM.MMDevCategory == CompDevCategory.Composite)
            {
                var iMachineModulesMng = ImeCompositeMMManager.CreateMachineModulesMng(imeCapabData_MM.MMNumber, imeCapabData_MM.BranchID, out categoryID);
                if (iMachineModulesMng == null)
                    throw new GriffinsAppException(ImeIotExceptionErrorID.MMPluginNotExist, "不存在对应的复合机械模组");
                return iMachineModulesMng;
            }
            else
            {
                if (imeCapabData_MM.IsProxy)
                    return MachineModulesProxyManager.CreateMachineModulesRunTimeProxy(imeCapabData_MM.ProcessID, imeCapabData_MM.MMNumber, out categoryID);
                else
                {
                    var iMachineModulesMng = MachineModulesPluginManager.GetMachineModulesMng(imeCapabData_MM.MMNumber, out categoryID);
                    if (iMachineModulesMng == null)
                        throw new GriffinsAppException(ImeIotExceptionErrorID.MMPluginNotExist, "不存在对应的机械模组插件");
                    return iMachineModulesMng;
                }
            }
        }

        private static ISubMachineModulesDefMng createSubMachineModulesMng(ImeCapabData_SubMM imeCapabData_SubMM, out CategoryID categoryID)
        {
            //复合子机械模组只能在设备服务本地进程内执行，所以先判断是否为复合子机械模组
            if (imeCapabData_SubMM.SubMMDevCategory == CompDevCategory.Composite)
            {
                var iSubMachineModulesMng = ImeCompositeSubMMManager.CreateSubMMMng(imeCapabData_SubMM.SubMMModel, imeCapabData_SubMM.BranchID, out categoryID);
                if (iSubMachineModulesMng == null)
                    throw new GriffinsAppException(ImeIotExceptionErrorID.MMPluginNotExist, "不存在对应的复合子机械模组");
                return iSubMachineModulesMng;
            }

            if (imeCapabData_SubMM.IsProxy)
                return SubMachineModulesProxyManager.CreateSubMachineModulesMngProxy(imeCapabData_SubMM.ProcessID, imeCapabData_SubMM.SubMMModel, out categoryID);
            else
            {
                var iSubMachineModulesMng = SubMachineModulesDefPluginManager.GetSubMachineModulesDefMng(imeCapabData_SubMM.SubMMModel, out categoryID);
                if (iSubMachineModulesMng == null)
                    throw new GriffinsAppException(ImeIotExceptionErrorID.MMPluginNotExist, "不存在对应的子机械模组插件");
                return iSubMachineModulesMng;
            }
        }

        #region  智制设备管理点

        /// <summary>
        /// 智制设备管理点列表
        /// </summary>
        private static UIDataObjInstInfoList imeMngPointInfoes;
        /// <summary>
        /// 智制设备管理点列表
        /// </summary>
        public static UIDataObjInstInfoList ImeUIDataObjInstInfoes
        {
            get
            {
                return imeMngPointInfoes;
            }
        }
		#endregion

		#region  设备电气配置数据
		/// <summary>
		/// 设备电气配置数据
		/// </summary>
		private static EletronicCfgData eletronicCfgData;
		/// <summary>
		/// 设备电气配置数据
		/// </summary>
		public static EletronicCfgData EletronicCfgData
		{
			get
			{
				return eletronicCfgData;
			}
		}

		/// <summary>
		/// 设置设备电气配置数据
		/// </summary>
		/// <param name="_eletronicCfgData">设备电气配置数据</param>
		public static void SetEletronicCfgData(EletronicCfgData _eletronicCfgData)
		{
			if (_eletronicCfgData == null)
				return;
			eletronicCfgData = _eletronicCfgData;
			writeEletronicCfgData(_eletronicCfgData);
			DevControlCmdExecutorProxy.Dispose();
            DevControlCmdExecutorProxy.Init();
			//重新创建机械模组/子机械模组运行时实例，并初始化
			ImeMMRunInfoBuffer.Start(ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData, factoryConfigData, initConfigData, calibrationConfigData);
		}

		/// <summary>
		/// 是否存在电气配置数据
		/// </summary>
		/// <returns>True：存在，False：不存在</returns>
		public static bool IsExistsEletronicCfgData()
		{
			string fileName = getEletronicCfgDataFileName();
			if (!System.IO.File.Exists(fileName))
			{
				return false;
			}
			else
			{
				return true;
			}
		}

		private static void readEletronicCfgData()
		{
			eletronicCfgData = new EletronicCfgData();
			string fileName = getEletronicCfgDataFileName();
			if (!System.IO.File.Exists(fileName))
				return;
			eletronicCfgData.LoadFromFile(fileName);
		}
		private static void writeEletronicCfgData(EletronicCfgData eletronicCfgData)
		{
			string fileName = getEletronicCfgDataFileName();
			eletronicCfgData.SaveToFile(fileName);
		}

		private static string getEletronicCfgDataFileName()
		{
			string pluginPath = Path.Combine(GriffinsCfgManager.ExeDir, "ImeIOT", "Data");
			if (!Directory.Exists(pluginPath))
				Directory.CreateDirectory(pluginPath);
			return Path.Combine(pluginPath, "ElectricalCfg.Data");
		}

		#endregion

		#region  设备出厂配置数据
		/// <summary>
		/// 设备出厂配置数据
		/// </summary>
		private static ImeConfigData factoryConfigData;
        /// <summary>
        /// 设备出厂配置数据
        /// </summary>
        /// <returns></returns>
        public static ImeConfigData FactoryConfigData
        {
            get
            {
                return factoryConfigData;
            }
        }

        /// <summary>
        /// 设置设备出厂配置数据
        /// </summary>
        /// <param name="_factoryConfigData">设备出厂配置数据</param>
        public static void SetFactoryConfigData(ImeConfigData _factoryConfigData)
        {
            if (_factoryConfigData == null)
                return;
            checkFactoryConfigData(_factoryConfigData);
            factoryConfigData = _factoryConfigData;
            writeFactoryConfigData(_factoryConfigData);
            //重新创建机械模组/子机械模组运行时实例，并初始化
            ImeMMRunInfoBuffer.Start(ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData, factoryConfigData, initConfigData, calibrationConfigData);
        }

        /// <summary>
        /// 是否存在出厂配置数据
        /// </summary>
        /// <returns>True：存在，False：不存在</returns>
        public static bool IsExistsFactoryConfigData()
        {
            string fileName = getFactoryConfigDataFileName();
            if (!System.IO.File.Exists(fileName))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private static void checkFactoryConfigData(ImeConfigData _factoryConfigData)
        {
            if (_factoryConfigData.ImeModel != ImeIOTSvrConfigMng.ImeModel)
                throw new Exception("该设备出厂配置数据和本设备型号不一致");
            if (!_factoryConfigData.Check(out string errMsg))
                throw new Exception(errMsg);
        }

        private static void readFactoryConfigData()
        {
            factoryConfigData = new ImeConfigData();
            string fileName = getFactoryConfigDataFileName();
            if (!System.IO.File.Exists(fileName))
                return;
            factoryConfigData.LoadFromFile(fileName);
        }
        private static void writeFactoryConfigData(ImeConfigData factoryConfigData)
        {
            string fileName = getFactoryConfigDataFileName();
            factoryConfigData.SaveToFile(fileName);
        }

        private static string getFactoryConfigDataFileName()
        {
            string pluginPath = Path.Combine(GriffinsCfgManager.ExeDir, "ImeIOT", "Data");
            if (!Directory.Exists(pluginPath))
                Directory.CreateDirectory(pluginPath);
            return Path.Combine(pluginPath, "FactoryConfig.Data");
        }

        #endregion

        #region  设备初始化配置信息
        /// <summary>
        /// 设备初始化配置数据
        /// </summary>
        private static ImeConfigData initConfigData;
        /// <summary>
        /// 设备初始化配置信息
        /// </summary>
        /// <returns></returns>
        public static ImeConfigData InitConfigData
        {
            get
            {
                return initConfigData;
            }
        }

        /// <summary>
        /// 设置设备初始化配置数据
        /// </summary>
        /// <param name="_initConfigData">设备初始化配置数据</param>
        public static void SetInitConfigData(ImeConfigData _initConfigData)
        {
            if (_initConfigData == null)
                return;
            checkInitConfigData(_initConfigData);
            initConfigData = _initConfigData;
            writeInitConfigData(_initConfigData);
            //重新创建机械模组/子机械模组运行时实例，并初始化
            ImeMMRunInfoBuffer.Start(ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData, factoryConfigData, initConfigData, calibrationConfigData);
        }

        /// <summary>
        /// 是否存在初始化配置数据
        /// </summary>
        /// <returns>True：存在，False：不存在</returns>
        public static bool IsExistsInitConfigData()
        {
            string fileName = getInitConfigDataFileName();
            if (!System.IO.File.Exists(fileName))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private static void checkInitConfigData(ImeConfigData _initConfigData)
        {
            if (_initConfigData.ImeModel != ImeIOTSvrConfigMng.ImeModel)
                throw new Exception("该设备初始化配置数据和本设备型号不一致");
            if (!_initConfigData.Check(out string errMsg))
                throw new Exception(errMsg);
        }

        private static void readInitConfigData()
        {
            initConfigData = new ImeConfigData();
            string fileName = getInitConfigDataFileName();
            if (!System.IO.File.Exists(fileName))
                return;
            initConfigData.LoadFromFile(fileName);
        }

        private static void writeInitConfigData(ImeConfigData initConfigData)
        {
            string fileName = getInitConfigDataFileName();
            initConfigData.SaveToFile(fileName);
        }

        private static string getInitConfigDataFileName()
        {
            string pluginPath = Path.Combine(GriffinsCfgManager.ExeDir, "ImeIOT", "Data");
            if (!Directory.Exists(pluginPath))
                Directory.CreateDirectory(pluginPath);
            return Path.Combine(pluginPath, "InitConfig.Data");
        }

		#endregion

		#region  设备标定配置信息
		/// <summary>
		/// 设备标定配置数据
		/// </summary>
		private static ImeConfigData calibrationConfigData;
		/// <summary>
		/// 设备标定配置信息
		/// </summary>
		public static ImeConfigData CalibrationConfigData
		{
			get
			{
				return calibrationConfigData;
			}
		}

        /// <summary>
        /// 设置设备标定配置数据
        /// </summary>
        /// <param name="_calibrationConfigData">设备标定配置数据</param>
        public static void SetCalibrationConfigData(ImeConfigData _calibrationConfigData)
        {
            if (_calibrationConfigData == null)
                return;
            checkCalibrationConfigData(_calibrationConfigData);
            calibrationConfigData = _calibrationConfigData;
            writeCalibrationConfigData(_calibrationConfigData);
            //重新创建机械模组/子机械模组运行时实例，并初始化
            ImeMMRunInfoBuffer.Start(ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData, factoryConfigData, initConfigData, calibrationConfigData);
        }

		/// <summary>
		/// 是否存在标定配置数据
		/// </summary>
		/// <returns>True：存在，False：不存在</returns>
		public static bool IsExistsCalibrationConfigData()
		{
			string fileName = getCalibrationConfigDataFileName();
			if (!System.IO.File.Exists(fileName))
			{
				return false;
			}
			else
			{
				return true;
			}
		}

		private static void checkCalibrationConfigData(ImeConfigData _calibrationConfigData)
		{
			if (_calibrationConfigData.ImeModel != ImeIOTSvrConfigMng.ImeModel)
				throw new Exception("该设备初始化配置数据和本设备型号不一致");
			if (!_calibrationConfigData.Check(out string errMsg))
				throw new Exception(errMsg);
		}

		private static void readCalibrationConfigData()
		{
			calibrationConfigData = new ImeConfigData();
			string fileName = getCalibrationConfigDataFileName();
			if (!System.IO.File.Exists(fileName))
				return;
			calibrationConfigData.LoadFromFile(fileName);
		}
		private static void writeCalibrationConfigData(ImeConfigData _calibrationConfigData)
		{
			string fileName = getCalibrationConfigDataFileName();
			_calibrationConfigData.SaveToFile(fileName);
		}

		private static string getCalibrationConfigDataFileName()
		{
			string pluginPath = Path.Combine(GriffinsCfgManager.ExeDir, "ImeIOT", "Data");
			if (!Directory.Exists(pluginPath))
				Directory.CreateDirectory(pluginPath);
			return Path.Combine(pluginPath, "CalibrationConfig.Data");
		}

		#endregion

		#region  产品配方参数

		/// <summary>
		/// 获取当前设备中的所有产品配方列表
		/// </summary>
		/// <param name="mtNo">机台编号</param>
		/// <returns>当前设备中的所有产品配方列表</returns>
		public static FormulaNumber[] GetAllFormulaNumberes(int mtNo)
        {
            List<FormulaNumber> formulaNumberes = new List<FormulaNumber>();
            List<string> files = getAllPFConfigDataFileName();
            foreach (string fileName in files)
            {
                try
                {
                    var imePfConfigData = new ImePFConfigData();
                    imePfConfigData.LoadFromFile(fileName);
                    if (imePfConfigData.MTNo != mtNo)
                        continue;
                    formulaNumberes.Add(imePfConfigData.FormulaNumber);
                }
                catch
                {
                }
            }
            return formulaNumberes.ToArray();
        }

        /// <summary>
        /// 获取当前设备中的所有产品配方列表
        /// </summary>
        /// <param name="imeModel">智造设备型号</param>
        /// <returns>当前设备中的所有产品配方列表</returns>
        public static ImePFConfigData[] GetImePFConfigDatas(ImeModel imeModel)
        {
            List<ImePFConfigData> imePFConfigDatas = new List<ImePFConfigData>();
            List<string> files = getAllPFConfigDataFileName();
            foreach (string fileName in files)
            {
                try
                {
                    var imePfConfigData = new ImePFConfigData();
                    imePfConfigData.LoadFromFile(fileName);
                    if (imePfConfigData.ImeModel != imeModel)
                        continue;
                    imePFConfigDatas.Add(imePfConfigData);
                }
                catch
                {
                }
            }
            return imePFConfigDatas.ToArray();
        }

        /// <summary>
        ///  获取产品配方编号对应的智造产品配方参数
        /// </summary>
        /// <param name="formulaNumber">产品配方编号</param>
        /// <returns>产品配方编号对应的智造产品配方参数</returns>
        public static ImePFConfigData GetImePFConfigData(FormulaNumber formulaNumber)
        {
            string fileName = getPFConfigDataFileName(formulaNumber);
            if (!System.IO.File.Exists(fileName))
                throw new Exception("不存在产品配方编号对应的生产工艺配置信息文件");
            var imePfConfigData = new ImePFConfigData();
            imePfConfigData.LoadFromFile(fileName);
            return imePfConfigData;
        }

        /// <summary>
        /// 设置产品配方参数
        /// </summary>
        /// <param name="imePfConfigData">产品配方参数</param>
        public static void SetImePFConfigData(ImePFConfigData imePfConfigData)
        {
            if (imePfConfigData == null)
                return;
            checkImePFConfigData(imePfConfigData);
            string fileName = getPFConfigDataFileName(imePfConfigData.FormulaNumber);
            imePfConfigData.SaveToFile(fileName);
        }

        private static void checkImePFConfigData(ImePFConfigData imePfConfigData)
        {
            if (imePfConfigData.ImeModel != ImeIOTSvrConfigMng.ImeModel)
                throw new Exception("该产品配方参数和本设备型号不一致");
            if (!imePfConfigData.Check(out string errMsg))
                throw new Exception(errMsg);
        }

        /// <summary>
        /// 写指定产品配方编号和机械模组别名对应的机械模组配方参数
        /// </summary>
        /// <param name="formulaNumber">产品配方编号</param>
        /// <param name="alias">机械模组别名</param>
        /// <param name="pfCfgInfo">配方参数</param>
        public static void WriteMMPFCfgInfo(FormulaNumber formulaNumber, MMAlias alias, byte[] pfCfgInfo)
        {
            if (formulaNumber == FormulaNumber.Unknown)
                return;
            var imePfConfigData = GetImePFConfigData(formulaNumber);
            imePfConfigData.SetMMCfgInfo(alias, pfCfgInfo);
            SetImePFConfigData(imePfConfigData);
        }

        /// <summary>
        /// 写指定产品配方编号和子机械模组别名对应的子机械模组配方参数
        /// </summary>
        /// <param name="formulaNumber">产品配方编号</param>
        /// <param name="alias">子机械模组别名</param>
        /// <param name="pfCfgInfo">配方参数</param>
        public static void WriteSubMMPFCfgInfo(FormulaNumber formulaNumber, SubMMAlias alias, byte[] pfCfgInfo)
        {
            if (formulaNumber == FormulaNumber.Unknown)
                return;
            var imePfConfigData = GetImePFConfigData(formulaNumber);
            imePfConfigData.SetSubMMCfgInfo(alias, pfCfgInfo);
            SetImePFConfigData(imePfConfigData);
        }

        private static string getPFConfigDataFileName(FormulaNumber formulaNumber)
        {
            string pluginPath = Path.Combine(GriffinsCfgManager.ExeDir, "ImeIOT", "Data", "PFCfg");
            if (!Directory.Exists(pluginPath))
                Directory.CreateDirectory(pluginPath);
            return Path.Combine(pluginPath, $"PFCfg_{formulaNumber.ToString()}.Data");
        }

        private static List<string> getAllPFConfigDataFileName()
        {
            string pluginPath = Path.Combine(GriffinsCfgManager.ExeDir, "ImeIOT", "Data", "PFCfg");
            if (!Directory.Exists(pluginPath))
                Directory.CreateDirectory(pluginPath);
            List<string> tmpFiles = new List<string>();
            getFilesOf(pluginPath, "PFCfg_*.Data", tmpFiles);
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

        #endregion

        #region 获取组件定义信息列表

        /// <summary>
        /// 获取组件定义信息列表
        /// </summary>
        /// <param name="imeModel"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static ImeCompDefInfoList GetImeCompDefInfoes(ImeModel imeModel)
        {
            if (ImeIOTSvrConfigMng.ImeModel != imeModel)
            {
                throw new Exception("指定设备型号与本设备型号不一致");
            }
            ImeCompDefInfoList imeCompDefInfos = new ImeCompDefInfoList();
            ImeCapabData_MMList imeCapabData_MMs = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_MMes() ?? new ImeCapabData_MMList();
            List<MMNumber> mmNumbers = new List<MMNumber>();
            foreach (ImeCapabData_MM imeCapabData_MM in imeCapabData_MMs)
            {
                if (mmNumbers.Contains(imeCapabData_MM.MMNumber))
                {
                    continue;
                }
                mmNumbers.Add(imeCapabData_MM.MMNumber);
                var iMachineModulesMng = createMachineModulesMng(imeCapabData_MM, out CategoryID categoryID);
                var iMachineModulesCabilityDef = iMachineModulesMng.CretaeCabilityDef();
                ImeCompDefInfo imeCompDefInfo = new ImeCompDefInfo()
                {
                    CompID = CompID.Parse(imeCapabData_MM.MMNumber.ToString()),
                    CategoryID = categoryID,
                    Methods = iMachineModulesCabilityDef.Methods ?? new ImeCompMethodDefInfoList(),
                    Events = iMachineModulesCabilityDef.Events ?? new ImeCompEventDefInfoList()
                };
                if (imeCompDefInfo.Methods.Count > 0)
                {
                    imeCompDefInfo.Events.AddRange(imeCompDefInfo.Methods.GetFinishedEventDefInfoes());
                }
                imeCompDefInfos.Add(imeCompDefInfo);
            }
            ImeCapabData_SubMMList imeCapabData_SubMMs = ImeIOTKernel.IImeIOTKernelCallBack.ImeCapabilityData?.GetAllImeCapabData_SubMMes() ?? new ImeCapabData_SubMMList();
            List<SubMMModel> subMMModels = new List<SubMMModel>();
            foreach (ImeCapabData_SubMM imeCapabData_SubMM in imeCapabData_SubMMs)
            {
                if (subMMModels.Contains(imeCapabData_SubMM.SubMMModel))
                {
                    continue;
                }
                subMMModels.Add(imeCapabData_SubMM.SubMMModel);
                var iSubMachineModulesMng = createSubMachineModulesMng(imeCapabData_SubMM, out CategoryID categoryID);
                var iSubMachineModulesCabilityDef = iSubMachineModulesMng.CretaeCabilityDef();
                ImeCompDefInfo imeCompDefInfo = new ImeCompDefInfo()
                {
                    CompID = CompID.Parse(imeCapabData_SubMM.SubMMModel.ToString()),
                    CategoryID = categoryID,
                    Methods = iSubMachineModulesCabilityDef.Methods ?? new ImeCompMethodDefInfoList(),
                    Events = iSubMachineModulesCabilityDef.Events ?? new ImeCompEventDefInfoList()
                };
                if (imeCompDefInfo.Methods.Count > 0)
                {
                    imeCompDefInfo.Events.AddRange(imeCompDefInfo.Methods.GetFinishedEventDefInfoes());
                }
                imeCompDefInfos.Add(imeCompDefInfo);
            }
            return imeCompDefInfos;
        }

        #endregion
    }
}
