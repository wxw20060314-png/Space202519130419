using System.Collections.Generic;

namespace myscripts.ui
{
    /// <summary>仅保存注册表容器；注册和查找逻辑仍由 UIRegistry 负责。</summary>
    public class UIObjectStore
    {
        public readonly Dictionary<string, MoveObject> Objects =
            new Dictionary<string, MoveObject>();
    }
}
