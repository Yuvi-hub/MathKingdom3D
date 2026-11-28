using UnityEngine;
/// <summary>Menu, contextual instructions, feedback and touch controls.</summary>
public class KingdomHUD : MonoBehaviour {
 public GameBootstrap World; public Session Game; public LiveConfig Live;
 GUIStyle heading,body; bool ops;
 void OnGUI(){float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-960*scale)/2,(Screen.height-540*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));
 heading=new GUIStyle(GUI.skin.label){fontSize=27,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};body=new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true};
 if(Game.State==Session.Phase.Menu){GUI.Box(new Rect(220,65,520,410),"");GUI.Label(new Rect(240,85,480,55),World.Title,heading);GUI.Label(new Rect(260,145,440,80),"The Number Storm scattered the ancient seals. Help the Courier restore the gates by collecting the exact sum.",body);for(int i=0;i<World.LevelCount;i++)if(GUI.Button(new Rect(300,235+i*48,360,40),World.LevelName(i)))World.Open(i);return;}
 GUI.Box(new Rect(12,12,580,92),"");GUI.Label(new Rect(24,17,550,34),World.LevelName(World.Index)+"  |  Sum "+Game.Sum+" / "+Game.Target+"  |  "+Mathf.CeilToInt(Game.Remaining)+" s",body);GUI.Label(new Rect(24,50,550,48),World.Hint,body);
 if(GUI.Button(new Rect(750,12,95,32),"Menu")){World.Menu();return;}if(GUI.Button(new Rect(850,12,98,32),"Retry")){World.Open(World.Index);return;}
 if(GUI.Button(new Rect(750,50,198,30),"Live Ops"))ops=!ops;
 if(ops){GUI.Box(new Rect(690,85,258,145),"");GUI.Label(new Rect(700,90,240,42),Live.Event+" | "+Live.Speed.ToString("0.0"),body);if(GUI.Button(new Rect(700,137,112,28),"Slower (-)"))Live.Adjust(-1);if(GUI.Button(new Rect(825,137,112,28),"Faster (+)"))Live.Adjust(1);if(GUI.Button(new Rect(700,170,237,28),"Reload Config"))Live.Reload();GUI.Label(new Rect(700,200,237,25),Live.Status);}
 if(Game.State!=Session.Phase.Playing){GUI.Box(new Rect(240,190,480,155),"");GUI.Label(new Rect(255,205,450,65),Game.Message,heading);if(GUI.Button(new Rect(270,285,200,38),"Retry")){World.Open(World.Index);return;}if(GUI.Button(new Rect(490,285,200,38),"Level menu"))World.Menu();return;}
 bool left=GUI.RepeatButton(new Rect(15,460,75,65),"LEFT"),right=GUI.RepeatButton(new Rect(95,460,75,65),"RIGHT");bool up=GUI.RepeatButton(new Rect(180,460,75,65),"UP"),down=GUI.RepeatButton(new Rect(260,460,75,65),"DOWN");if(Event.current.type==EventType.Repaint||Event.current.type==EventType.MouseUp)Controls.Touch=new Vector2((right?1:0)-(left?1:0),(up?1:0)-(down?1:0));if(GUI.Button(new Rect(830,460,115,65),"JUMP"))Controls.Jump=true;
 }
}
