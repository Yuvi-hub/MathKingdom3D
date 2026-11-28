using UnityEngine;
/// <summary>Animates a visual marker without changing its collider.</summary>
public class Pulse : MonoBehaviour { [SerializeField] float amplitude=.15f,frequency=3; Vector3 initial;void Start()=>initial=transform.localPosition;void Update()=>transform.localPosition=initial+Vector3.up*(Mathf.Sin(Time.time*frequency)*amplitude); }
