using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
/// <summary>Reloads the event configuration without restarting the level.</summary>
public class LiveConfig : MonoBehaviour {
 [System.Serializable] public class Data {public float moveSpeed=6;public string eventName="Courier Speed Weekend";}
 [SerializeField] float minSpeed=2,maxSpeed=12;
 public float Speed {get;private set;}=6; public string Status {get;private set;}="Ready"; public string Event {get;private set;}="Courier Speed Weekend";
 bool busy;
 public void Adjust(float delta)=>Speed=Mathf.Clamp(Speed+delta,minSpeed,maxSpeed);
 public void Reload(){if(!busy)StartCoroutine(Load());}
 IEnumerator Load(){busy=true;Status="Loading";string url=Application.streamingAssetsPath+"/liveops.json";if(!url.Contains("://"))url=new System.Uri(url).AbsoluteUri;
 using(var r=UnityWebRequest.Get(url)){yield return r.SendWebRequest();if(r.result!=UnityWebRequest.Result.Success)Status="Config unavailable";else {try{var d=JsonUtility.FromJson<Data>(r.downloadHandler.text);if(d==null||float.IsNaN(d.moveSpeed)||d.moveSpeed<minSpeed||d.moveSpeed>maxSpeed)Status="Invalid speed";else{Speed=d.moveSpeed;Event=d.eventName;Status="Loaded";}}catch(System.Exception){Status="Invalid JSON";}}}busy=false;}
}
