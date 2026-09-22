using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace PaoPao

{
    public class ModuleManager : MonoBehaviour
    {

        public List<IModule> Modules { get; private set; } = new List<IModule>();

        public static ModuleManager Instance { get; private set; }
        private void Awake()
        {
            Instance = this;
        }
        void Start()
        {
            try
            {
                // 获取当前程序集中所有实现IModule接口的类型
                var moduleTypes = GetAllModuleTypes();

                Debug.Log($"找到 {moduleTypes.Count} 个实现IModule接口的类");

                // 实例化所有模块并添加到列表中
                foreach (var moduleType in moduleTypes)
                {
                    try
                    {
                        // 创建模块实例
                        var moduleInstance = Activator.CreateInstance(moduleType) as IModule;
                        if (moduleInstance != null)
                        {
                            Modules.Add(moduleInstance);
                            Debug.Log($"成功加载模块: {moduleType.Name}");

                            // 调用模块的OnEnter方法
                            moduleInstance.OnEnter();
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"创建模块 {moduleType.Name} 实例失败: {ex.Message}");
                    }
                }

                Debug.Log($"总共加载了 {Modules.Count} 个模块");
            }
            catch (Exception ex)
            {
                Debug.LogError($"加载模块时发生错误: {ex.Message}");
            }
        }
        public T GetModule<T>() where T : class, IModule
        {
            foreach (var module in Modules)
            {
                if (module is T typedModule)
                {
                    return typedModule;
                }
            }
            return null;
        }
        /// <summary>
        /// 获取所有实现IModule接口的类型
        /// </summary>
        /// <returns></returns>
        private List<Type> GetAllModuleTypes()
        {
            var moduleTypes = new List<Type>();

            var assembly = this.GetType().Assembly;
            // 获取程序集中的所有类型
            var types = assembly.GetTypes();

            // 筛选出实现IModule接口的类
            var implementingTypes = types.Where(type =>
                typeof(IModule).IsAssignableFrom(type) &&
                !type.IsInterface &&
                !type.IsAbstract
            );
            moduleTypes.AddRange(implementingTypes);
            return moduleTypes;
        }
        // Update is called once per frame
        void Update()
        {
            // 调用所有模块的Update方法
            foreach (var module in Modules)
            {
                module?.OnUpdate();
            }
        }
        /// <summary>
        /// 清理所有模块
        /// </summary>
        private void OnDestroy()
        {
            foreach (var module in Modules)
            {
                try
                {
                    module?.OnExit();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"模块 {module.GetType().Name} 退出时发生错误: {ex.Message}");
                }
            }
        }
    }
}