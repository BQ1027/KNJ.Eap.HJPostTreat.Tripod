using System;

namespace KNJ.Eap.HJPostTreat.Tripod.ViewModels.Common
{
    /// <summary>
    /// ViewModel定位器 - 用于依赖注入和ViewModel实例管理
    /// 提供单例模式的ViewModel访问
    /// </summary>
    public class ViewModelLocator
    {
        // 单例实例存储
        private static MainWindowViewModel? _mainWindowViewModel;
        
        // 线程安全锁
        private static readonly object _lock = new();

        /// <summary>
        /// 无参构造函数 - XAML资源实例化需要
        /// </summary>
        public ViewModelLocator()
        {
        }

        /// <summary>
        /// 获取MainWindowViewModel的单例实例
        /// 使用双重检查锁定确保线程安全
        /// </summary>
        public MainWindowViewModel MainWindowViewModel
        {
            get
            {
                if (_mainWindowViewModel == null)
                {
                    lock (_lock)
                    {
                        if (_mainWindowViewModel == null)
                        {
                            _mainWindowViewModel = new MainWindowViewModel();
                        }
                    }
                }
                return _mainWindowViewModel;
            }
        }
    }
}
