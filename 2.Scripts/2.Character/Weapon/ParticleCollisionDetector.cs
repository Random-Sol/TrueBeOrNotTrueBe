using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleCollisionDetector : MonoBehaviour
{
    private WeaponEffectController WeaponController;

    public void Start()
    {
        WeaponController = Shared.SharedIngameManager.AIPlayerObj.gameObject.GetComponentInChildren<WeaponEffectController>();
    }

    private void OnParticleCollision(GameObject _Other)
    {
        Debug.Log(_Other);
        if (WeaponController != null)
        {
            WeaponController.HandleParticleCollision(_Other);
        }
    }
}
