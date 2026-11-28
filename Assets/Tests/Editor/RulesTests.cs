using NUnit.Framework;using UnityEngine;
public class RulesTests {
 [Test] public void ExactSum(){Assert.IsTrue(NumberRules.Matches(10,10));Assert.IsFalse(NumberRules.Matches(11,10));}
 [Test] public void Subset(){Assert.IsTrue(NumberRules.Solvable(new[]{2,3,5,7,8},10));Assert.IsFalse(NumberRules.Solvable(new[]{2,4},5));}
 [Test] public void SessionTransitions(){var o=new GameObject();try{var s=o.AddComponent<Session>();s.Begin(10,30);s.Collect(3);s.Collect(7);s.Gate();Assert.AreEqual(Session.Phase.Won,s.State);s.Begin(10,1);s.Tick(2);Assert.AreEqual(Session.Phase.Lost,s.State);s.Begin(10,30);s.Gate();Assert.AreEqual(Session.Phase.Lost,s.State);}finally{Object.DestroyImmediate(o);}}
 [Test] public void ShortestPath(){var b=new bool[3,3];b[1,0]=true;var path=GridPath.Find(b,Vector2Int.zero,new Vector2Int(2,0));Assert.AreEqual(5,path.Count);b[0,1]=true;Assert.IsEmpty(GridPath.Find(b,Vector2Int.zero,new Vector2Int(2,0)));}
}
