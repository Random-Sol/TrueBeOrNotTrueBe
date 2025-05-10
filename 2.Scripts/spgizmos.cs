using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spgizmos : MonoBehaviour
{
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(this.transform.position, 5f);
    }
}
