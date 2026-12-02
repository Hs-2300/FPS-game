using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine.SceneManagement;

public class RoomList : MonoBehaviourPunCallbacks

{
    public static RoomList Instance;

    public GameObject roomManagerGameObject;
    public RoomManager RoomManager;
    
    [HeaderAttribute("UI")]
    public Transform roomListParent;
    public GameObject roomListPrefab;

    private List <RoomInfo> cachedRoomList = new List<RoomInfo>();
    
    public void ChangeRoomToCreateName(string _roomName)
    {
        RoomManager.roomNameToJoin = _roomName;
    }

    private void Awake()
    {
        Instance = this;
    }
    
    // Start is called before the first frame update
    IEnumerator Start()
    {
        //Precautions
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.Disconnect();
        }
        yield return new WaitUntil(() => !PhotonNetwork.IsConnected);
        
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        base.OnConnectedToMaster();

        PhotonNetwork.JoinLobby();
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        if (cachedRoomList.Count <= 0)
        {
            cachedRoomList = roomList;
        }
        else
        {
            foreach (var room in roomList)
            {
                for (int i = 0; i<cachedRoomList.Count;i++)
                {
                    if (cachedRoomList[i].Name == room.Name)
                    {
                        List<RoomInfo> newList = cachedRoomList;

                        if (room.RemovedFromList)
                        {
                            newList.Remove(newList[i]);
                        }
                        else
                        {
                            newList[i] = room;
                        }

                        cachedRoomList = newList;
                    }
                }
            }
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        foreach(Transform roomItem in roomListParent)
        {
            Destroy(roomItem.gameObject);
        }

        foreach(var room in cachedRoomList)
        {
            GameObject roomItem =Instantiate(roomListPrefab,roomListParent);

            roomItem.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = room.Name;
            roomItem.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = room.PlayerCount + "/16";

            roomItem.GetComponent<RoomItemButton>().roomName = room.Name;
        }
    }

    public void JoinRoomByName(string _name, int sceneIndex)
    {
        RoomManager.roomNameToJoin =_name;
        roomManagerGameObject.SetActive(true);
    }

    public void JoinRoomByName(string roomName)
    {
        JoinRoomByName(roomName, SceneManager.GetActiveScene().buildIndex);
    }
}
