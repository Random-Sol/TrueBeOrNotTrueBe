using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIStateMessageBox : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI TextMessage;

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Open(string _Message = "")
    {
        gameObject.SetActive(true);
        TextMessage.text = _Message;
    }
}
