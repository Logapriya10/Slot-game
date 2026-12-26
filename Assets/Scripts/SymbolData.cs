using UnityEngine;

public enum SymbolType { Seven, Cherry, Bell, Bar }

[CreateAssetMenu(fileName = "NewSymbol", menuName = "SlotGame/Symbol Data")]
public class SymbolData : ScriptableObject
{
    public SymbolType symbolType;
    public Sprite icon;
    public int payoutMultiplier; 
}
