using UnityEngine;

/// <summary>Stub — contract design is pending. Holds cost only for now.</summary>
[CreateAssetMenu(fileName = "NewContract", menuName = "RoguePOE/Contract")]
public class ContractSO : ScriptableObject
{
    public string contractName;
    [TextArea] public string description;
    public int cost;
}
