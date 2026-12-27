using System.Runtime.CompilerServices;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Buffs.Components;

namespace DCE.Modules.MechAscension.Components
{
    // 保持旧版 ComponentRuntime<TEntity,T> 的 Setup 类型匹配。
    // 对于可重建的缓存，不访问原版 Data，避免创建可序列化的 m_Data。
    public abstract class CachedFactComponent<T> : UnitFactComponentDelegate<T> where T : class, new()
    {
        private static readonly ConditionalWeakTable<object, T> Cache = new ConditionalWeakTable<object, T>();
        protected T State => Cache.GetOrCreateValue(Runtime);

        protected override void OnPostLoad()
        {
            base.OnPostLoad();
            ClearData();
        }
    }

    public abstract class CachedBuffComponent<T> : UnitBuffComponentDelegate<T> where T : class, new()
    {
        private static readonly ConditionalWeakTable<object, T> Cache = new ConditionalWeakTable<object, T>();
        protected T State => Cache.GetOrCreateValue(Runtime);

        protected override void OnPostLoad()
        {
            base.OnPostLoad();
            ClearData();
        }
    }
}
