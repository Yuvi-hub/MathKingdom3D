using System.Collections.Generic;
/// <summary>Pure arithmetic rules shared by the gate and level validation.</summary>
public static class NumberRules {
 public static bool Matches(int sum,int target) => sum == target;
 public static bool Solvable(int[] values,int target) {
  var sums=new HashSet<int>{0};
  foreach(int v in values) { var next=new HashSet<int>(sums); foreach(int s in sums) next.Add(s+v); sums=next; }
  return sums.Contains(target);
 }
}
