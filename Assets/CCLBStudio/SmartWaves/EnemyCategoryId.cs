using System;
using CCLBStudio.StringIds;

namespace CCLBStudio.SmartWaves
{
    [Serializable]
    public class EnemyCategoryId : StringId
    {
        public static readonly EnemyCategoryId Grounded = new("Grounded");
        public static readonly EnemyCategoryId Flying = new("Flying");
        
        public EnemyCategoryId() { }
        public EnemyCategoryId(string id) : base(id) { }
    }
}