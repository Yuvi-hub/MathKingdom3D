using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>Keyboard and on-screen controls use the same movement interface.</summary>
public static class Controls {
 public static Vector2 Touch; public static bool Jump;
 public static Vector2 Move {get {var k=Keyboard.current; if(k==null)return Touch; return Vector2.ClampMagnitude(Touch+new Vector2((k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0),(k.wKey.isPressed||k.upArrowKey.isPressed?1:0)-(k.sKey.isPressed||k.downArrowKey.isPressed?1:0)),1);}}
 public static bool TakeJump(){var k=Keyboard.current;bool j=Jump||(k!=null&&k.spaceKey.wasPressedThisFrame);Jump=false;return j;}
}
