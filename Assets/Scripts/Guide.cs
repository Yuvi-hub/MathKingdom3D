using UnityEngine;
using System.Collections.Generic;
/// <summary>Guide spirit finite state machine follows BFS waypoints, then celebrates.</summary>
public class Guide : MonoBehaviour {public enum Mode{Waiting,Following,Arrived}public Mode State{get;private set;}public List<Vector3> Route=new List<Vector3>();[SerializeField] float speed=3;int index;void Update(){if(State==Mode.Waiting&&Route.Count>0)State=Mode.Following;if(State!=Mode.Following)return;transform.position=Vector3.MoveTowards(transform.position,Route[index],speed*Time.deltaTime);if(Vector3.Distance(transform.position,Route[index])<.05f&&++index>=Route.Count)State=Mode.Arrived;}}
