using System.Collections.Generic;
using UnityEngine;

public class CloseButton : MonoBehaviour
{
    [SerializeField] private List<GameObject> allOffUi = new List<GameObject>();

    public void OnClickClose()
    {
        print("hej");
        foreach (GameObject obj in allOffUi)
        {
            print("foreach" + obj.name);
            if (obj != null)
            {
                print("stänger " + obj.name);
                obj.SetActive(false);
            }
        }
    }
}