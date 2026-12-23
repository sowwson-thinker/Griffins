using System;


namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 复合子机械模组管理对象接口实现对象
    /// </summary>
    internal class ImeCompSubMMMng : ISubMachineModulesDefMng
    {
        private ImeCompositeSubMMConfigData imeCompSubMMConfigData;
        private string branchID;

        public ImeCompSubMMMng(ImeCompositeSubMMConfigData imeCompSubMMConfigData, string branchID)
        {
            this.imeCompSubMMConfigData = imeCompSubMMConfigData;
            this.branchID = branchID;
        }

        /// <summary>
        /// 子机械模组名称
        /// </summary>
        string ISubMachineModulesDefMng.SubMMName
        {
            get { return imeCompSubMMConfigData.SubMMName; }
        }

        /// <summary>
        /// 创建机械模组能力定义接口实例
        /// </summary>
        /// <returns>机械模组能力定义接口实例</returns>
        ISubMachineModulesCabilityDef ISubMachineModulesDefMng.CretaeCabilityDef()
        {
            return new ImeCompositeSubMMCabilityDef(this.imeCompSubMMConfigData, this.branchID);
        }        
    }

    internal class ImeCompSubMachineModulesObjMng : ISubMachineModulesObjMng
    {
        private ImeCompositeSubMMConfigData imeCompSubMMConfigData;
        private string branchID;
        public ImeCompSubMachineModulesObjMng(ImeCompositeSubMMConfigData imeCompSubMMConfigData, string branchID)
        {
            this.imeCompSubMMConfigData = imeCompSubMMConfigData;
            this.branchID = branchID;
        }

        string ISubMachineModulesObjMng.SubMMObjName
        {
            get { return string.Empty; }
        }
    }

    internal class ImeCompSubMachineModulesObjCmdExecutorMng : ISubMachineModulesObjCmdExecutorMng
    {
        private ImeCompositeSubMMConfigData imeCompSubMMConfigData;
        private string branchID;
        public ImeCompSubMachineModulesObjCmdExecutorMng(ImeCompositeSubMMConfigData imeCompSubMMConfigData, string branchID)
        {
            this.imeCompSubMMConfigData = imeCompSubMMConfigData;
            this.branchID = branchID;
        }

        ISubMMCmdExecutor ISubMachineModulesObjCmdExecutorMng.CreateSubMMCmdExecutor(SubMMAlias alias, byte[] factoryCfgInfo)
        {
            return new ImeCompositeSubMMExecutor(this.imeCompSubMMConfigData, alias, this.branchID);
        }
    }
}
