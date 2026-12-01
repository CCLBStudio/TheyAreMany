using System;
using System.Text;

namespace Game.WWW
{
    [Serializable]
    public class GlobalGameStatsDto
    {
        public int enemyKilled;
        public int damageDealt;
        public int damageTaken;
        public int bulletsShot;

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Enemy Killed: {enemyKilled}");
            sb.AppendLine($"Damage Dealt: {damageDealt}");
            sb.AppendLine($"Damage Taken: {damageTaken}");
            sb.AppendLine($"Bullets Shot: {bulletsShot}");
            return sb.ToString();
        }
    }
}