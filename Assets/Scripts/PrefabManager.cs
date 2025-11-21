using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabManager : MonoBehaviour
{
    [SerializeField] private Item[] _items = null;
    [SerializeField] private Character[] _characters = null;

    private static PrefabManager _singleton = null;
    public static PrefabManager singleton
    {
        get
        {
            if (_singleton == null)
            {
                _singleton = FindFirstObjectByType<PrefabManager>();
            }
            return _singleton;
        }
    }


    public Character GetCharacterPrefab(string id)
    {
        if (_items != null)
        {
            for (int i = 0; i < _characters.Length; i++)
            {
                if (_characters[i].id != null && _characters[i].id == id)
                {
                    return _characters[i];
                }
            }
        }
        return null;
    }

    public Item GetItemPrefab(string id)
    {
        if (_items != null)
        {
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i].id != null && _items[i].id == id)
                {
                    return _items[i];
                }
            }
        }
        return null;
    }



}
