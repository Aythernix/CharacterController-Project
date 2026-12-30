using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterContext))]
public class CharacterRoot : MonoBehaviour
{
    private CharacterContext _context;
    [SerializeField] private List<CharacterModule> _characterModuels;
    //[SerializeFiled] private List<CharacterAddons> _chracterAddons;

    private void Awake()
    {
        _context = GetComponent<CharacterContext>();
    }

    void initalizer()
    {
        // TODO initialse all moduels and their refrecnes
    }

    // TODO handle ticking for each moduel and addon
    // NOTE addons tick after moduels
    // TODO add option to disable ticking on a module and give priority
}
