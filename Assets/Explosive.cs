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

    // void Explode()
    // {
    //     foreach (var collider in Physics.OverlapSphere(transform.position,expliosionRadius))
    //     {
    //         // 只处理命中对象本身带有 Health 组件的情况。
    //         if (collider.transform.gameObject.GetComponent<Health>())
    //         {
    //             PhotonNetwork.LocalPlayer.AddScore(damage);
    //             if (damage >= collider.transform.gameObject.GetComponent<Health>().health)
    //             {
    //                 //kill
    //                 RoomManager.instance.kills ++;//increase kill by 1
    //                 RoomManager.instance.SetHashes();//sync
    //                 PhotonNetwork.LocalPlayer.AddScore(100);
    //             }
    //             // 对命中对象的 PhotonView 向所有客户端发送 TakeDamage RPC。
    //             collider.transform.gameObject.GetComponent<PhotonView>().RPC("TakeDamage",RpcTarget.All,damage);
    //         }
    //     }

    //     PhotonNetwork.Destroy(gameObject);
    // }
    void Explode()
    {
        // OverlapSphere 返回 Collider。同一个角色可能有多个 Collider，
        // 因此不能按 Collider 次数结算，而要按角色唯一的 Health 组件结算。
        HashSet<Health> damagedTargets = new HashSet<Health>();

        foreach (var collider in Physics.OverlapSphere(transform.position, expliosionRadius))
        {
            // 使用 InParent 是为了兼容 Collider 位于角色子物体上的情况。
            // 如果只用 collider.gameObject.GetComponent<Health>()，以后调整 Prefab 层级后会漏伤害。
            Health targetHealth = collider.GetComponentInParent<Health>();
            if (targetHealth == null)
                continue;

            // HashSet.Add 仅在第一次加入时返回 true；同一角色的第二个 Collider 会在这里被跳过。
            if (!damagedTargets.Add(targetHealth))
                continue;

            // 计分和伤害必须位于去重之后，否则伤害虽然去重，分数仍可能重复累计。
            PhotonNetwork.LocalPlayer.AddScore(damage);
            if (damage >= targetHealth.health)
            {
                RoomManager.instance.kills++;
                RoomManager.instance.SetHashes();
                PhotonNetwork.LocalPlayer.AddScore(100);
            }

            // PhotonView 应从 Health 所在对象取得，而不是从本次命中的 Collider 子物体取得。
            PhotonView targetView = targetHealth.GetComponent<PhotonView>();
            if (targetView != null)
                targetView.RPC("TakeDamage", RpcTarget.All, damage);
        }

        // 只有 owner 会进入 Explode，因此它有权销毁自己通过 PhotonNetwork.Instantiate 创建的弹体。
        PhotonNetwork.Destroy(gameObject);
    }

}
