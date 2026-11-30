namespace Alicia.Server.Game;

/// <summary>Original UI slots differ from Equip.partType and Item.showingType.</summary>
public static class EquipmentSlots
{
    public static bool IsCompatible(int partType, int slot) => partType switch
    {
        0 => slot == 1, // Body
        1 => slot == 0, // Hand
        2 => slot is 2 or 3, // EDC: either independent Kit slot
        _ => false
    };

    public static int DefaultForPart(int partType) => partType switch { 0 => 1, 1 => 0, 2 => 2, _ => -1 };
}
