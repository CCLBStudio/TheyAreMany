using System;
using CCLBStudio.StringIds;

namespace CCLBStudio.SmartWaves
{
    [Serializable]
    public class EnemyId : StringId
    {
        public static readonly EnemyId Skeleton = new("Skeleton");

        public EnemyId() { }
        public EnemyId(string id) : base(id) { }
    }
}