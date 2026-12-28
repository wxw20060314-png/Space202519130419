using System;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;

public class SpaceShipController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private List<GameObject> detlist = new List<GameObject>();
    private List<GameObject> sourcelist = new List<GameObject>();
    private List<GameObject> partlist = new List<GameObject>();
    public static bool isChoosen { get; private set; } = false;
    void Start()
    {
        for (int i = 0; i < 36; i++)
        {
            GameObject object1 = transform.GetChild(i).gameObject;
            if (object1.name.Substring(0, 5).Equals("Dest_"))
            {
                detlist.Add(object1);
            }
            else if (object1.name.Substring(0, 5).Equals("Sourc"))
            {
                sourcelist.Add(object1);
            }
            else
            {
                partlist.Add(object1);
            }
        }
        Debug.Log(detlist.Count);
        Debug.Log(sourcelist.Count);
        Debug.Log(partlist.Count);
    }

    public void Extract()
    {
        isChoosen = true;
        Debug.Log(partlist.Count);
        foreach (GameObject det in partlist)
        {
            GameObject object1 = GetPoint(detlist,det.name);
            if (object1 == null)
            {
                Debug.Log("there is a nullable object " + det.name);
            }
            Debug.Log("WXW");
            iTween.MoveTo(det, iTween.Hash(
                "position", object1.transform.position,
                "time", 1f,
                "easetype", iTween.EaseType.linear
            ));
            
        }
    }

    public void ReBack()
    {
        isChoosen = false;
        foreach (GameObject det in partlist)
        {
            GameObject object1 = GetPoint(sourcelist,det.name);
            if (object1 == null)
            {
                Debug.Log("there is a nullable object " + det.name);
            }
            Debug.Log("WXW");
            iTween.MoveTo(det, iTween.Hash(
                "position", object1.transform.position,
                "time", 1f,
                "easetype", iTween.EaseType.linear
            ));
            
        }
    }

    [CanBeNull]
    private GameObject GetPoint(List<GameObject> list,string partName)
    {
        GameObject point = null;
        foreach (GameObject det in list)
        {
            if (det.name.Contains(partName))
            {
                return det;
                break;
            }
        }
        return  null;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
