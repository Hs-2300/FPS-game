using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using WebSocketSharp;
using Photon.Pun;
using UnityEngine.UI;

public class Gamechat : MonoBehaviour
{
    public TextMeshProUGUI chatText;
    public TMP_InputField inputField;
    
    [HideInInspector]
    public static bool isInputFiledToggled;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y) && !isInputFiledToggled)
        {
            isInputFiledToggled = true;
            inputField.Select();
            inputField.ActivateInputField();

            Debug.Log(message:"Toggle on");
        }

        if (Input.GetKeyDown(KeyCode.Escape) && isInputFiledToggled)
        {
            if (isInputFiledToggled)
            {
                isInputFiledToggled = false;
                UnityEngine .EventSystems.EventSystem.current.SetSelectedGameObject(null);

                Debug.Log(message:"Toggle off");
            }
        }

        //sending mesage
        if (Input.GetKeyDown(KeyCode.Return) 
        || (Input.GetKeyDown(KeyCode.KeypadEnter)) 
        && isInputFiledToggled 
        && !inputField.text.IsNullOrEmpty())
        {
            //sending message
            string messageToSend = $"{PhotonNetwork.LocalPlayer.NickName}:{inputField.text}";
            GetComponent<PhotonView>().RPC(methodName:"SendChatMessage",RpcTarget.All,messageToSend);

            inputField.text = "";
            
            isInputFiledToggled = false;
            UnityEngine .EventSystems.EventSystem.current.SetSelectedGameObject(null);
            Debug.Log(message:"Mesage Sent");
            
        }

    }

    [PunRPC]
    public void SendChatMessage(string _message)
    {
        chatText.text = chatText.text + "\n" + _message;//换行
    }

}
