using Griffins.ImeIOT.Generic.MotionCalc;
using Griffins.ImeIOT.Inspection.Calibration;
using Griffins.PF;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 检测标定管理对象
	/// </summary>
	internal static class InspCalibManager
	{
		/// <summary>
		/// 初始化
		/// </summary>
		internal static void Init() 
		{
			inspCalibInit();
			calibrationCalculationInit();
			motionCalculatorInit();
		}

		/// <summary>
		/// 检测标定类型插件初始化
		/// </summary>
		private static void inspCalibInit()
		{
			DirectoryInfo dirInfo = new DirectoryInfo(GriffinsCfgManager.ExeDir);
			DirectoryInfo parentDirInfo = dirInfo.Parent;
			string pluginPath = Path.Combine(parentDirInfo.FullName, "Share", "ImeIOT");
			if (!Directory.Exists(pluginPath))
				Directory.CreateDirectory(pluginPath);
			InspCalibMain.Init(pluginPath);
		}

		/// <summary>
		/// 通用标定补偿计算插件初始化
		/// </summary>
		private static void calibrationCalculationInit()
		{
			DirectoryInfo dirInfo = new DirectoryInfo(GriffinsCfgManager.ExeDir);
			DirectoryInfo parentDirInfo = dirInfo.Parent;
			string pluginPath = Path.Combine(parentDirInfo.FullName, "Share", "ImeIOT", "GeneralCalCompCalc");
			if (!Directory.Exists(pluginPath))
				Directory.CreateDirectory(pluginPath);
			GeneralCalCompCalcPluginManager.Init(pluginPath);
		}

		/// <summary>
		/// 计算插件初始化
		/// </summary>
		private static void motionCalculatorInit()
		{
			DirectoryInfo dirInfo = new DirectoryInfo(GriffinsCfgManager.ExeDir);
			DirectoryInfo parentDirInfo = dirInfo.Parent;
			string pluginPath = Path.Combine(parentDirInfo.FullName, "Share", "ImeIOT", "MotionCalculator");
			if (!Directory.Exists(pluginPath))
				Directory.CreateDirectory(pluginPath);
			GeneralCalCompCalcPluginManager.Init(pluginPath);
		}
	}
}
