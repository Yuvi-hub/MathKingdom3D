using UnityEngine;
/// <summary>Detects player proximity to numbers and the gate.</summary>
public class Pickup3D : MonoBehaviour {public Session Game;public Transform Player;public int Value;public bool Gate;[SerializeField] float radius=1.2f;void Update(){if(!Player||Game.State!=Session.Phase.Playing||Vector3.Distance(Player.position,transform.position)>radius)return;if(Gate)Game.Gate();else{Game.Collect(Value);gameObject.SetActive(false);}}}
