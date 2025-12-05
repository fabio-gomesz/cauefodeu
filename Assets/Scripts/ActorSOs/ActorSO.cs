using UnityEngine;

[CreateAssetMenu(fileName = "ActorSO", menuName = "Dialogue/Actor")]
public class ActorSO : ScriptableObject
{
    public string actorName;
    public Sprite portrait;
}