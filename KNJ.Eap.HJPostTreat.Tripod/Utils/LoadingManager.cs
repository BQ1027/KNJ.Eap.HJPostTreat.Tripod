using KNJ.Eap.HJPostTreat.Tripod.Views;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace KNJ.Eap.HJPostTreat.Tripod.Utils
{
    /// <summary>
    /// 全局 Loading 管理器 - 可在任何地方调用
    /// <para>提供全局的加载动画窗口管理功能，支持同步和异步操作</para>
    /// <para>Loading 窗口运行在独立的 UI 线程中，不会被主线程阻塞</para>
    /// </summary>
    /// <remarks>
    /// <para><b>基础用法:</b></para>
    /// <code>
    /// // 手动控制
    /// LoadingManager.Show("正在加载数据...");
    /// // 执行耗时操作
    /// await Task.Delay(3000);
    /// LoadingManager.Close();
    /// </code>
    /// 
    /// <para><b>自动管理(推荐):</b></para>
    /// <code>
    /// // 异步操作
    /// await LoadingManager.ExecuteWithLoadingAsync(async () =>
    /// {
    ///     await LoadDataAsync();
    /// }, "正在加载数据...");
    /// 
    /// // 同步操作
    /// LoadingManager.ExecuteWithLoading(() =>
    /// {
    ///     ProcessData();
    /// }, "正在处理数据...");
    /// </code>
    /// 
    /// <para><b>带返回值:</b></para>
    /// <code>
    /// // 异步带返回值
    /// var result = await LoadingManager.ExecuteWithLoadingAsync(async () =>
    /// {
    ///     return await FetchDataAsync();
    /// }, "正在获取数据...");
    /// 
    /// // 同步带返回值
    /// var data = LoadingManager.ExecuteWithLoading(() =>
    /// {
    ///     return GetData();
    /// }, "正在查询...");
    /// </code>
    /// 
    /// <para><b>动态更新消息:</b></para>
    /// <code>
    /// LoadingManager.Show("开始处理...");
    /// LoadingManager.UpdateMessage("步骤 1/3: 加载配置");
    /// await LoadConfigAsync();
    /// LoadingManager.UpdateMessage("步骤 2/3: 连接数据库");
    /// await ConnectDatabaseAsync();
    /// LoadingManager.UpdateMessage("步骤 3/3: 完成");
    /// LoadingManager.Close();
    /// </code>
    /// 
    /// <para><b>在 ViewModel 中使用:</b></para>
    /// <code>
    /// public async Task LoadDevicesAsync()
    /// {
    ///     await LoadingManager.ExecuteWithLoadingAsync(async () =>
    ///     {
    ///         var devices = await _deviceService.GetAllAsync();
    ///         Devices = new ObservableCollection&lt;Device&gt;(devices);
    ///     }, "正在加载设备列表...");
    /// }
    /// </code>
    /// 
    /// <para><b>在按钮事件中使用:</b></para>
    /// <code>
    /// private async void BtnSave_Click(object sender, RoutedEventArgs e)
    /// {
    ///     try
    ///     {
    ///         await LoadingManager.ExecuteWithLoadingAsync(async () =>
    ///         {
    ///             await SaveDataAsync();
    ///         }, "正在保存数据...");
    ///         
    ///         MessageBox.Show("保存成功!");
    ///     }
    ///     catch (Exception ex)
    ///     {
    ///         MessageBox.Show($"保存失败: {ex.Message}");
    ///     }
    /// }
    /// </code>
    /// 
    /// <para><b>注意事项:</b></para>
    /// <list type="bullet">
    /// <item><description>Loading 窗口运行在独立线程，主线程阻塞不影响动画</description></item>
    /// <item><description>自动管理方法会在操作完成或异常时自动关闭 Loading</description></item>
    /// <item><description>手动控制时务必在 finally 块中调用 Close()</description></item>
    /// <item><description>线程安全，多个调用会自动排队</description></item>
    /// <item><description>异常会自动传播，需要在调用处处理</description></item>
    /// </list>
    /// </remarks>
    public static class LoadingManager
    {
        private static Thread _loadingThread;
        private static LoadingWindow _loadingWindow;
        private static readonly object _lock = new object();


        /// <summary>
        /// 显示 Loading 窗口
        /// </summary>
        /// <param name="message">显示的消息，默认为"加载中..."</param>
        /// <remarks>
        /// <para>此方法会创建一个独立的 UI 线程来运行 Loading 窗口</para>
        /// <para>如果已有 Loading 窗口正在显示，会先关闭再打开新的</para>
        /// <para>建议使用 ExecuteWithLoadingAsync 等自动管理方法，避免忘记关闭</para>
        /// </remarks>
        /// <example>
        /// <code>
        /// // 基础用法
        /// LoadingManager.Show("正在加载数据...");
        /// try
        /// {
        ///     // 执行耗时操作
        ///     await DoSomethingAsync();
        /// }
        /// finally
        /// {
        ///     LoadingManager.Close();
        /// }
        /// </code>
        /// </example>
        public static void Show(string message = "加载中...")
        {
            lock (_lock)
            {
                try
                {
                    // 如果已有 Loading 窗口,先关闭
                    Close();

                    // 创建独立的 STA 线程来运行 Loading 窗口
                    _loadingThread = new Thread(() =>
                    {
                        try
                        {
                            _loadingWindow = new LoadingWindow();
                            _loadingWindow.SetMessage(message);

                            // 窗口关闭时终止消息循环
                            _loadingWindow.Closed += (s, e) =>
                                System.Windows.Threading.Dispatcher.CurrentDispatcher.InvokeShutdown();

                            _loadingWindow.Show();

                            // 启动独立的消息循环
                            System.Windows.Threading.Dispatcher.Run();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"❌ Loading 窗口线程异常: {ex.Message}");
                        }
                    });

                    _loadingThread.SetApartmentState(ApartmentState.STA);
                    _loadingThread.IsBackground = true;
                    _loadingThread.Start();

                    // 等待窗口完全显示
                    Thread.Sleep(150);

                    Console.WriteLine($"✅ Loading 已显示: {message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ 显示 Loading 失败: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 更新 Loading 消息
        /// </summary>
        /// <param name="message">新的消息内容</param>
        /// <remarks>
        /// <para>用于在长时间操作中动态更新进度信息</para>
        /// <para>如果 Loading 窗口未显示，此方法不会有任何效果</para>
        /// </remarks>
        /// <example>
        /// <code>
        /// LoadingManager.Show("开始处理...");
        /// 
        /// LoadingManager.UpdateMessage("步骤 1/3: 验证数据");
        /// await ValidateDataAsync();
        /// 
        /// LoadingManager.UpdateMessage("步骤 2/3: 保存到数据库");
        /// await SaveToDbAsync();
        /// 
        /// LoadingManager.UpdateMessage("步骤 3/3: 完成");
        /// await Task.Delay(500);
        /// 
        /// LoadingManager.Close();
        /// </code>
        /// </example>
        public static void UpdateMessage(string message)
        {
            try
            {
                _loadingWindow?.SetMessage(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 更新 Loading 消息失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 关闭 Loading 窗口
        /// </summary>
        /// <remarks>
        /// <para>关闭当前显示的 Loading 窗口并终止其线程</para>
        /// <para>如果窗口未显示，调用此方法不会有任何效果</para>
        /// <para>线程安全，可以从任何线程调用</para>
        /// <para>最多等待 2 秒让线程正常结束，超时会强制中断</para>
        /// </remarks>
        /// <example>
        /// <code>
        /// try
        /// {
        ///     LoadingManager.Show("处理中...");
        ///     ProcessData();
        /// }
        /// finally
        /// {
        ///     LoadingManager.Close(); // 确保关闭
        /// }
        /// </code>
        /// </example>
        public static void Close()
        {
            lock (_lock)
            {
                try
                {
                    if (_loadingWindow != null)
                    {
                        // 在 Loading 窗口的线程中关闭窗口
                        _loadingWindow.Dispatcher.InvokeAsync(() =>
                        {
                            _loadingWindow.Close();
                        });

                        // 等待线程结束
                        if (_loadingThread != null && _loadingThread.IsAlive)
                        {
                            if (!_loadingThread.Join(2000))
                            {
                                try
                                {
                                    _loadingThread.Interrupt();
                                }
                                catch { }
                            }
                        }

                        _loadingWindow = null;
                        _loadingThread = null;

                        Console.WriteLine("✅ Loading 已关闭");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ 关闭 Loading 失败: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 执行带 Loading 的异步操作(推荐使用)
        /// </summary>
        /// <param name="action">要执行的异步操作</param>
        /// <param name="message">Loading 消息，默认为"处理中..."</param>
        /// <returns>异步任务</returns>
        /// <remarks>
        /// <para>自动管理 Loading 窗口的显示和关闭</para>
        /// <para>操作完成或发生异常时都会自动关闭 Loading</para>
        /// <para>异常会向上传播，需要在调用处处理</para>
        /// </remarks>
        /// <example>
        /// <code>
        /// // 基础用法
        /// await LoadingManager.ExecuteWithLoadingAsync(async () =>
        /// {
        ///     await LoadDataAsync();
        ///     await ProcessDataAsync();
        /// }, "正在处理数据...");
        /// 
        /// // 在按钮事件中
        /// private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        /// {
        ///     try
        ///     {
        ///         await LoadingManager.ExecuteWithLoadingAsync(async () =>
        ///         {
        ///             var data = await _service.GetDataAsync();
        ///             DataGrid.ItemsSource = data;
        ///         }, "正在刷新数据...");
        ///     }
        ///     catch (Exception ex)
        ///     {
        ///         MessageBox.Show($"刷新失败: {ex.Message}");
        ///     }
        /// }
        /// </code>
        /// </example>
        /// <exception cref="Exception">操作执行过程中的任何异常都会向上传播</exception>
        public static async Task ExecuteWithLoadingAsync(Func<Task> action, string message = "处理中...")
        {
            try
            {
                Show(message);
                await Task.Delay(100); // 确保 Loading 显示
                await action();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 执行操作失败: {ex.Message}");
                throw;
            }
            finally
            {
                Close();
            }
        }

        /// <summary>
        /// 执行带 Loading 的同步操作
        /// </summary>
        /// <param name="action">要执行的同步操作</param>
        /// <param name="message">Loading 消息，默认为"处理中..."</param>
        /// <remarks>
        /// <para>适用于不支持异步的旧代码或纯计算操作</para>
        /// <para>自动管理 Loading 窗口的显示和关闭</para>
        /// <para>对于耗时操作，建议使用异步版本</para>
        /// </remarks>
        /// <example>
        /// <code>
        /// // 同步操作
        /// LoadingManager.ExecuteWithLoading(() =>
        /// {
        ///     // 执行同步操作
        ///     ProcessData();
        ///     SaveToFile();
        /// }, "正在处理文件...");
        /// 
        /// // 在旧的同步代码中使用
        /// private void BtnProcess_Click(object sender, RoutedEventArgs e)
        /// {
        ///     LoadingManager.ExecuteWithLoading(() =>
        ///     {
        ///         LegacySynchronousMethod();
        ///     }, "正在处理...");
        /// }
        /// </code>
        /// </example>
        /// <exception cref="Exception">操作执行过程中的任何异常都会向上传播</exception>
        public static void ExecuteWithLoading(Action action, string message = "处理中...")
        {
            try
            {
                Show(message);
                Thread.Sleep(100); // 确保 Loading 显示
                action();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 执行操作失败: {ex.Message}");
                throw;
            }
            finally
            {
                Close();
            }
        }

        /// <summary>
        /// 执行带 Loading 和返回值的异步操作(推荐使用)
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="action">要执行的异步操作</param>
        /// <param name="message">Loading 消息，默认为"处理中..."</param>
        /// <returns>操作的返回值</returns>
        /// <remarks>
        /// <para>自动管理 Loading 窗口的显示和关闭</para>
        /// <para>适用于需要获取结果的异步操作</para>
        /// <para>操作完成或发生异常时都会自动关闭 Loading</para>
        /// </remarks>
        /// <example>
        /// <code>
        /// // 查询数据
        /// var devices = await LoadingManager.ExecuteWithLoadingAsync(async () =>
        /// {
        ///     return await _deviceService.GetAllAsync();
        /// }, "正在查询设备列表...");
        /// 
        /// // 复杂操作
        /// var result = await LoadingManager.ExecuteWithLoadingAsync(async () =>
        /// {
        ///     var data = await FetchDataAsync();
        ///     var processed = ProcessData(data);
        ///     return new Result { Success = true, Data = processed };
        /// }, "正在处理数据...");
        /// 
        /// if (result.Success)
        /// {
        ///     MessageBox.Show("处理成功!");
        /// }
        /// </code>
        /// </example>
        /// <exception cref="Exception">操作执行过程中的任何异常都会向上传播</exception>
        public static async Task<T> ExecuteWithLoadingAsync<T>(Func<Task<T>> action, string message = "处理中...")
        {
            try
            {
                Show(message);
                await Task.Delay(100);
                return await action();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 执行操作失败: {ex.Message}");
                throw;
            }
            finally
            {
                Close();
            }
        }

        /// <summary>
        /// 执行带 Loading 和返回值的同步操作
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="action">要执行的同步操作</param>
        /// <param name="message">Loading 消息，默认为"处理中..."</param>
        /// <returns>操作的返回值</returns>
        /// <remarks>
        /// <para>适用于需要获取结果的同步操作</para>
        /// <para>自动管理 Loading 窗口的显示和关闭</para>
        /// <para>对于耗时操作，建议使用异步版本</para>
        /// </remarks>
        /// <example>
        /// <code>
        /// // 同步查询
        /// var count = LoadingManager.ExecuteWithLoading(() =>
        /// {
        ///     using var context = new AppDbContext();
        ///     return context.Devices.Count();
        /// }, "正在统计数据...");
        /// 
        /// // 计算操作
        /// var result = LoadingManager.ExecuteWithLoading(() =>
        /// {
        ///     return PerformComplexCalculation();
        /// }, "正在计算...");
        /// </code>
        /// </example>
        /// <exception cref="Exception">操作执行过程中的任何异常都会向上传播</exception>
        public static T ExecuteWithLoading<T>(Func<T> action, string message = "处理中...")
        {
            try
            {
                Show(message);
                Thread.Sleep(100);
                return action();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 执行操作失败: {ex.Message}");
                throw;
            }
            finally
            {
                Close();
            }
        }
    }
}