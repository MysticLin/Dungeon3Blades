using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
namespace DungeonThreeBlades.Systems
{
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private Transform poolRoot;

        private readonly List<GameObject> _items=new List<GameObject> ();
        public GameObject Get()
        {
            foreach(var item in _items)
            {
                if (!item.activeSelf)
                {
                    item.SetActive(true);
                    return item;
                }
            }
            var go = Instantiate(prefab, poolRoot != null ? poolRoot : transform);
            _items.Add(go); 
            return go;
        }
        public void DeactivateAll()
        {
            foreach(var item in _items)item.SetActive(false);
        }
    }
}

