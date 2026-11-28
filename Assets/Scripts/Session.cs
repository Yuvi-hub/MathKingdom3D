using UnityEngine;
/// <summary>Owns score, countdown and explicit game states.</summary>
public class Session : MonoBehaviour {
 public enum Phase { Menu, Playing, Won, Lost }
 public Phase State {get; private set;}
 public int Sum {get; private set;} public int Target {get; private set;}
 public float Remaining {get; private set;} public string Message {get; private set;}
 public void Begin(int target,float seconds) {Target=target; Sum=0; Remaining=seconds; State=Phase.Playing; Message="";}
 public void Menu(){State=Phase.Menu;}
 public void Collect(int n){if(State==Phase.Playing) Sum+=n;}
 public void Gate(){if(State!=Phase.Playing)return; if(NumberRules.Matches(Sum,Target)){State=Phase.Won;Message="Gate restored!";}else Fail("Wrong sum. Try a different combination.");}
 public void Fail(string reason){if(State==Phase.Playing){State=Phase.Lost;Message=reason;}}
 public void Tick(float dt){if(State!=Phase.Playing)return; Remaining=Mathf.Max(0,Remaining-dt);if(Remaining<=0)Fail("The storm closed the gate.");}
 void Update()=>Tick(Time.deltaTime);
}
