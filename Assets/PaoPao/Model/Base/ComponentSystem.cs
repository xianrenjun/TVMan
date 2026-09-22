using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;


namespace PaoPao
{
    public interface IAwake<A>
    {
        void Awake(A a);
    }
    public interface IAwake<A, B>
    {
        void Awake(A a, B b);
    }
    public interface IAwake<A, B, C>
    {
        void Awake(A a, B b, C c);
    }
    public interface IAwake<A, B, C, D>
    {
        void Awake(A a, B b, C c, D d);
    }
    public interface ILoad
    {
        void Run(object o);
    }


    public class ComponentSystem : IDisposable
    {
        private static ComponentSystem instance;

        public static ComponentSystem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ComponentSystem();
                }

                return instance;
            }
        }

        private readonly Dictionary<string, Assembly> assemblies = new Dictionary<string, Assembly>();

        private readonly Dictionary<string, Type> allTypes = new Dictionary<string, Type>();

        private readonly UnOrderMultiMap<Type, Type> types = new UnOrderMultiMap<Type, Type>();

        private readonly Dictionary<Type, List<object>> allEvents = new Dictionary<Type, List<object>>();

        private readonly Dictionary<long, Entity> allEntities = new Dictionary<long, Entity>();


        Dictionary<Type, object> awakeSystems = new Dictionary<Type, object>();
        Dictionary<Type, object> loadSystems = new Dictionary<Type, object>();

        private Queue<long> loaders = new Queue<long>();
        private Queue<long> loaders2 = new Queue<long>();

        private ComponentSystem()
        {
        }
        public void Add(Assembly assembly)
        {
            var asmtypes = assembly.GetTypes();
            foreach (Type type in asmtypes)
            {
                // 检查类型是否实现了IAwake<T>接口
                var interfaces = type.GetInterfaces();
                foreach (var interfaceType in interfaces)
                {
                    // 检查是否是泛型接口且是IAwake<T>
                    if (interfaceType.IsGenericType && interfaceType.Name.StartsWith("IAwake`"))
                    {
                        // 获取泛型参数T的类型
                        var genericArgument = interfaceType.GetGenericArguments()[0];

                        // 确保类型不是抽象类且有无参构造函数
                        if (!type.IsAbstract && !type.IsInterface)
                        {
                            try
                            {
                                // 实例化该类型
                                var awakeInstance = Activator.CreateInstance(type);

                                awakeSystems[genericArgument] = awakeInstance;

                                Log.Debug($"注册IAwake系统: {type.Name} -> {genericArgument.Name}");
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"实例化IAwake系统失败: {type.Name}, 错误: {ex.Message}");
                            }
                        }
                        break; // 找到一个IAwake<T>接口就够了
                    }
                    else if (interfaceType.IsGenericType && interfaceType.Name.StartsWith("ILoad`"))
                    {
                        // 获取泛型参数T的类型
                        var genericArgument = interfaceType.GetGenericArguments()[0];

                        // 确保类型不是抽象类且有无参构造函数
                        if (!type.IsAbstract && !type.IsInterface)
                        {
                            try
                            {
                                // 实例化该类型
                                var loadInstance = Activator.CreateInstance(type);

                                loadSystems[genericArgument] = loadInstance;

                                Log.Debug($"注册ILoad系统: {type.Name} -> {genericArgument.Name}");
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"实例化ILoad系统失败: {type.Name}, 错误: {ex.Message}");
                            }
                        }
                        break; // 找到一个ILoad<T>接口就够了
                    }
                }
            }


            this.assemblies[$"{assembly.GetName().Name}.dll"] = assembly;

            Dictionary<string, Type> dictionary = new Dictionary<string, Type>();

            foreach (Assembly ass in this.assemblies.Values)
            {
                foreach (Type type in ass.GetTypes())
                {
                    dictionary[type.FullName] = type;
                }
            }

            this.Add(dictionary);
        }
        private List<Type> GetBaseAttributes()
        {
            List<Type> attributeTypes = new List<Type>();
            foreach (var kv in this.allTypes)
            {
                Type type = kv.Value;
                if (type.IsAbstract)
                {
                    continue;
                }

                if (type.IsSubclassOf(typeof(BaseAttribute)))
                {
                    attributeTypes.Add(type);
                }
            }

            return attributeTypes;
        }
        public void Add(Dictionary<string, Type> addTypes)
        {
            this.allTypes.Clear();
            foreach (var kv in addTypes)
            {
                this.allTypes[kv.Key] = kv.Value;
            }


            this.types.Clear();
            List<Type> baseAttributeTypes = GetBaseAttributes();
            foreach (Type baseAttributeType in baseAttributeTypes)
            {
                foreach (var kv in this.allTypes)
                {
                    Type type = kv.Value;
                    if (type.IsAbstract)
                    {
                        continue;
                    }

                    object[] objects = type.GetCustomAttributes(baseAttributeType, true);
                    if (objects.Length == 0)
                    {
                        continue;
                    }

                    this.types.Add(baseAttributeType, type);
                }
            }

            this.allEvents.Clear();
            foreach (Type type in types[typeof(EventAttribute)])
            {
                IEvent iEvent = Activator.CreateInstance(type) as IEvent;
                if (iEvent != null)
                {
                    Type eventType = iEvent.GetEventType();
                    if (!this.allEvents.ContainsKey(eventType))
                    {
                        this.allEvents.Add(eventType, new List<object>());
                    }

                    this.allEvents[eventType].Add(iEvent);
                }
            }
        }
        public void Awake<A>(A behaviour) where A : MonoBehaviour
        {
            if (awakeSystems.TryGetValue(behaviour.GetType(), out object awakeInstance))
            {
                if (awakeInstance is IAwake<A> typedAwake)
                {
                    typedAwake.Awake(behaviour);
                }
            }
        }
        public void Awake<A, B>(A behaviour, B b) where A : MonoBehaviour
        {
            if (awakeSystems.TryGetValue(behaviour.GetType(), out object awakeInstance))
            {
                if (awakeInstance is IAwake<A, B> typedAwake)
                {
                    typedAwake.Awake(behaviour, b);
                }
            }
        }
        public void Awake<A, B, C>(A behaviour, B b, C c) where A : MonoBehaviour
        {
            if (awakeSystems.TryGetValue(behaviour.GetType(), out object awakeInstance))
            {
                if (awakeInstance is IAwake<A, B, C> typedAwake)
                {
                    typedAwake.Awake(behaviour, b, c);
                }
            }
        }
        public void Awake<A, B, C, D>(A behaviour, B b, C c, D d) where A : MonoBehaviour
        {
            if (awakeSystems.TryGetValue(behaviour.GetType(), out object awakeInstance))
            {
                if (awakeInstance is IAwake<A, B, C, D> typedAwake)
                {
                    typedAwake.Awake(behaviour, b, c, d);
                }
            }
        }


        public void Load()
        {
            while (this.loaders.Count > 0)
            {
                long instanceId = this.loaders.Dequeue();
                Entity component;
                if (!this.allEntities.TryGetValue(instanceId, out component))
                {
                    continue;
                }
                if (component == null)
                {
                    continue;
                }
                this.loaders2.Enqueue(instanceId);

                foreach (var item in loadSystems)
                {
                    if (item.Value is ILoad typedLoad)
                    {
                        try
                        {
                            typedLoad.Run(component);
                        }
                        catch (Exception e)
                        {
                            Log.Error(e);
                        }
                    }
                }
            }

            ObjectHelper.Swap(ref this.loaders, ref this.loaders2);
        }

        // ILRuntime消除GC使用，服务端不需要用这个
        public void PublishClass<T>(T a)
        {
            List<object> iEvents;
            if (!this.allEvents.TryGetValue(a.GetType(), out iEvents))
            {
                return;
            }

            for (int i = 0; i < iEvents.Count; ++i)
            {
                object obj = iEvents[i];
                IEventClass aEvent = (IEventClass)obj;
                aEvent.Handle(a);
            }
        }

        public void Dispose()
        {
            instance = null;
        }
    }
}


