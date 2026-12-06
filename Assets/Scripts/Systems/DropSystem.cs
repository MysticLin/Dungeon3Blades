using DungeonThreeBlades.Data;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Permissions;
using UnityEngine;
namespace DungeonThreeBlades.Systems
{
    public class DropSystem : MonoBehaviour
    {
        [SerializeField] private List<AccessoryData> accessoryPool=
            new List<AccessoryData>();
        [SerializeField] private GameConfig config;
        public List<AccessoryData> RollThree()
        {
            var result = new List<AccessoryData>();
            if (accessoryPool.Count == 0) return result;
            int wanted = Mathf.Min(3, accessoryPool.Count);
            int guard = 0;
            while (result.Count < wanted && guard++ < 30)
            {
                var rarity=config!=null?config.RollRarity():Rarity.Common;
                var pick = PickByRarity(rarity, result) ?? PickByRarity(null, result);
                if(pick!=null)result.Add(pick);
            }
            return result;
        }
        private AccessoryData PickByRarity(Rarity?rarity,List<AccessoryData> exclude)
        {
            var candidates = new List<AccessoryData>();
            foreach(var acc in accessoryPool)
            {
                if(acc==null||exclude.Contains(acc))continue;
                if (rarity.HasValue && acc.Rarity != rarity.Value) continue;
                candidates.Add(acc);
            }
            if (candidates.Count == 0) return null;
            return candidates[Random.Range(0, candidates.Count)];
        }
    }

}
