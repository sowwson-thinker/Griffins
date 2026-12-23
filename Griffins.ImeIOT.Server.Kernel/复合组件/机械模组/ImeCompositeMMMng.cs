namespace Griffins.ImeIOT.Server.Kernel
{
    /// <summary>
    /// 机械模组插件管理接口实现对象
    /// </summary>
    internal class ImeCompositeMMMng : IMachineModulesMng
    {
        private ImeCompositeMMConfigData imeCompMMConfigData;
        private string branchID;

        public ImeCompositeMMMng(ImeCompositeMMConfigData imeCompMMConfigData, string branchID)
        {
            this.imeCompMMConfigData = imeCompMMConfigData;
            this.branchID = branchID;
        }

        /// <summary>
        /// 机械模组名称
        /// </summary>
        string IMachineModulesMng.MMName
        {
            get { return imeCompMMConfigData.MMName; }
        }

        /// <summary>
        /// 创建机械模组能力定义接口实例
        /// </summary>
        /// <returns>机械模组能力定义接口实例</returns>
        IMachineModulesCabilityDef IMachineModulesMng.CretaeCabilityDef()
        {
            return new ImeCompositeMMCabilityDef(this.imeCompMMConfigData, this.branchID);
        }

        /// <summary>
        /// 创建机械模组命令执行对象接口实例
        /// </summary>
        /// <param name="alias">机械模组实例别名</param>
        /// <param name="factoryCfgInfo">机械模组出厂配置信息</param>
        /// <returns>机械模组命令执行对象接口实例</returns>
        IMMCmdExecutor IMachineModulesMng.CreateMMCmdExecutor(MMAlias alias, byte[] factoryCfgInfo)
        {
            return new ImeCompositeMMExecutor(this.imeCompMMConfigData, alias, this.branchID);
        }
    }
}
