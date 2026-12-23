using GF_Gereric;
using Griffins.PF;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Griffins.ImeIOT.Server.Kernel
{
	/// <summary>
	/// 检测标定任务结果缓存
	/// </summary>
	public class InspCalibJobResultCache
	{
		/// <summary>
		/// 标定项结果缓存 key=SubMMAlias+Alias value=标定结果Data
		/// </summary>
		private static Lazy<ConcurrentDictionary<string, byte[]>> _calibResultCache
			= new(() => new ConcurrentDictionary<string, byte[]>());

		/// <summary>
		/// 检测项结果缓存 key=SubMMAlias+Alias value=检测结果Data
		/// </summary>
		private static Lazy<ConcurrentDictionary<string, string>> _inspResultCache
			= new(() => new ConcurrentDictionary<string, string>());

		/// <summary>
		/// 标定缓存是否已从磁盘加载 保证只加载一次
		/// </summary>
		private static volatile bool _calibCacheLoaded = false;
		/// <summary>
		/// 检测缓存是否已从磁盘加载 保证只加载一次
		/// </summary>
		private static volatile bool _inspCacheLoaded = false;
		/// <summary>
		/// 缓存从文件加载锁
		/// </summary>
		private static readonly object _loadLock = new();


		/// <summary>
		/// 通过子机械模组别名+标定项别名获取标定结果Data
		/// </summary>
		/// <param name="subMMAlias">子机械模组别名</param>
		/// <param name="alias">标定项别名</param>
		/// <returns>标定结果Data 未找到返回null</returns>
		public static byte[]? GetCalibrationItemResult(SubMMAlias subMMAlias, CalibrationAlias alias)
		{
			_ensureCalibCacheLoaded();
			string key = buildCalibKey(subMMAlias, alias);
			if (_calibResultCache.Value.TryGetValue(key, out byte[]? data))
				return data;
			return null;
		}

		/// <summary>
		/// 通过子机械模组别名+检测项别名获取检测结果Data
		/// </summary>
		/// <param name="subMMAlias">子机械模组别名</param>
		/// <param name="alias">检测项别名</param>
		/// <returns>检测结果Data 未找到返回null</returns>
		public static string? GetInspectionItemResult(SubMMAlias subMMAlias, InspectionAlias alias)
		{
			_ensureInspCacheLoaded();
			string key = buildInspKey(subMMAlias, alias);
			if (_inspResultCache.Value.TryGetValue(key, out string? data))
				return data;
			return null;
		}

		/// <summary>
		/// 设置检测标定任务执行结果 拆分标定/检测项分别写入缓存和磁盘
		/// </summary>
		/// <param name="inspCalibJobResult">检测标定任务执行结果</param>
		public static void SetInspCalibJobResult(InspCalibJobResult inspCalibJobResult)
		{
			if (inspCalibJobResult?.ItemResultBases == null)
				return;

			bool calibDirty = false;
			bool inspDirty = false;
			foreach (var itemResult in inspCalibJobResult.ItemResultBases)
			{
				if (itemResult is CalibItemResult calibItemResult)
				{
					string key = buildCalibKey(calibItemResult.SubMMAlias, calibItemResult.Alias);
					_calibResultCache.Value.AddOrUpdate(key,
						addValueFactory: _ => calibItemResult.Data,
						updateValueFactory: (_, _) => calibItemResult.Data);
					calibDirty = true;
				}
				else if (itemResult is InspItemResult inspItemResult)
				{
					string key = buildInspKey(inspItemResult.SubMMAlias, inspItemResult.Alias);
					_inspResultCache.Value.AddOrUpdate(key,
						addValueFactory: _ => inspItemResult.Data,
						updateValueFactory: (_, _) => inspItemResult.Data);
					inspDirty = true;
				}
			}

			if (calibDirty)
				saveCalibCacheToFile();
			if (inspDirty)
				saveInspCacheToFile();
		}


		/// <summary>
		/// 确保标定缓存已从磁盘文件加载 只加载一次
		/// </summary>
		private static void _ensureCalibCacheLoaded()
		{
			if (_calibCacheLoaded)
				return;
			lock (_loadLock)
			{
				if (_calibCacheLoaded)
					return;
				_calibCacheLoaded = true;
				string file = getCalibCacheFileName();
				if (!File.Exists(file))
					return;
				try
				{
					var dict = new Dictionary<string, byte[]>();
					JsonObjConvert.PopulateObjectFromFile(file, dict);
					foreach (var kv in dict)
						_calibResultCache.Value.TryAdd(kv.Key, kv.Value);
				}
				catch
				{
					// 文件损坏跳过 保留空缓存
				}
			}
		}

		/// <summary>
		/// 确保检测缓存已从磁盘文件加载 只加载一次
		/// </summary>
		private static void _ensureInspCacheLoaded()
		{
			if (_inspCacheLoaded)
				return;
			lock (_loadLock)
			{
				if (_inspCacheLoaded)
					return;
				_inspCacheLoaded = true;
				string file = getInspCacheFileName();
				if (!File.Exists(file))
					return;
				try
				{
					var dict = new Dictionary<string, string>();
					JsonObjConvert.PopulateObjectFromFile(file, dict);
					foreach (var kv in dict)
						_inspResultCache.Value.TryAdd(kv.Key, kv.Value);
				}
				catch
				{
					// 文件损坏跳过 保留空缓存
				}
			}
		}

		/// <summary>
		/// 将标定缓存写入磁盘
		/// </summary>
		private static void saveCalibCacheToFile()
		{
			string file = getCalibCacheFileName();
			JsonObjConvert.WriteToJSonFile(_calibResultCache.Value.ToDictionary(kv => kv.Key, kv => kv.Value), file);
		}

		/// <summary>
		/// 将检测缓存写入磁盘
		/// </summary>
		private static void saveInspCacheToFile()
		{
			string file = getInspCacheFileName();
			JsonObjConvert.WriteToJSonFile(_inspResultCache.Value.ToDictionary(kv => kv.Key, kv => kv.Value), file);
		}

		/// <summary>
		/// 生成标定结果缓存key
		/// </summary>
		private static string buildCalibKey(SubMMAlias subMMAlias, CalibrationAlias alias)
		{
			return $"{subMMAlias}_{alias}";
		}

		/// <summary>
		/// 生成检测结果缓存key
		/// </summary>
		private static string buildInspKey(SubMMAlias subMMAlias, InspectionAlias alias)
		{
			return $"{subMMAlias}_{alias}";
		}

		/// <summary>
		/// 获取InspCalib结果文件所在目录
		/// </summary>
		private static string getInspCalibDir()
		{
			string dir = Path.Combine(GriffinsCfgManager.ExeDir, "ImeIOT", "Data", "InspCalib");
			if (!Directory.Exists(dir))
				Directory.CreateDirectory(dir);
			return dir;
		}

		/// <summary>
		/// 标定缓存文件路径 所有标定项结果存一个文件
		/// </summary>
		private static string getCalibCacheFileName()
		{
			return Path.Combine(getInspCalibDir(), "CalibrationItems.Data");
		}

		/// <summary>
		/// 检测缓存文件路径 所有检测项结果存一个文件
		/// </summary>
		private static string getInspCacheFileName()
		{
			return Path.Combine(getInspCalibDir(), "InspectionItems.Data");
		}
	}
}
