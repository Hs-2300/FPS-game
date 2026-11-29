using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;
using Photon.Pun;
using Photon.Pun.UtilityScripts;

public class Explosive : MonoBehaviour
{
    [HideInInspector]
    public bool IsLocalExplosive = false;
    
    private bool alreadyExploded = false;

    [Header("Stats")]
    public float expliosionRadius = 5;
    public int damage = 30;

    [Header("Fire Settings")]
    public float fireForce;

    [Header("VFX")]
    public GameObject explosionVFX;

    private void Start()
    {
        GetComponent<Rigidbody>().AddForce(transform.forward * fireForce);
    }

    private void OnCollisionEnter(Collision other)
    {   
        //不允许在第三方玩家instantiate而且计分
        if (!IsLocalExplosive || alreadyExploded)//爆炸后不重复生成特效
        return;

        alreadyExploded = true;
        
        //碰撞的位置，生成一个所有房间玩家都能看到的爆炸特效
        PhotonNetwork.Instantiate(explosionVFX.name,transform.position,Quaternion.identity);

        //Explosive Function
        Explode();
    }

    void Explode()
    {
        foreach (var collider in Physics.OverlapSphere(transform.position,expliosionRadius))
        {
            // 只处理命中对象本身带有 Health 组件的情况。
            if (collider.transform.gameObject.GetComponent<Health>())
            {
                PhotonNetwork.LocalPlayer.AddScore(damage);
                if (damage >= collider.transform.gameObject.GetComponent<Health>().health)
                {
                    //kill
                    RoomManager.instance.kills ++;//increase kill by 1
                    RoomManager.instance.SetHashes();//sync
                    PhotonNetwork.LocalPlayer.AddScore(100);
                }
                // 对命中对象的 PhotonView 向所有客户端发送 TakeDamage RPC。
                collider.transform.gameObject.GetComponent<PhotonView>().RPC("TakeDamage",RpcTarget.All,damage);
            }
        }

        PhotonNetwork.Destroy(gameObject);
    }

}
