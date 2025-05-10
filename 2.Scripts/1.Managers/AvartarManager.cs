using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvartarManager : MonoBehaviour
{
    public GameObject AvatarModel;
    public Transform WeaponHolder;
    public LayerMask AvartarLayer;
    private Dictionary<eWEAPONTYPE, GameObject> AvartarWeapons;


    private void Awake()
    {
        if (Shared.AvartartManager == null)
            Shared.AvartartManager = this;

        AvartarWeapons = new Dictionary<eWEAPONTYPE, GameObject>();
    }

    public void SyncWeaponWithPlayer(eWEAPONTYPE weaponType, GameObject playerWeapon)
    {
        foreach (var weapon in AvartarWeapons.Values)
        {
            if (weapon != null)
            {
                weapon.SetActive(false);
            }
        }

        if (playerWeapon != null)
        {
            if (!AvartarWeapons.ContainsKey(weaponType))
            {
                GameObject avatarWeapon = Instantiate(playerWeapon, WeaponHolder);

                AvartarWeapons[weaponType] = avatarWeapon;
            }
            else
            {
                AvartarWeapons[weaponType].SetActive(true);
            }
        }
    }
}