using UnityEngine;

public static class StoreColor
{
    public static Color resourceIron = new (
        (float)0xcb / (float)0xff,
        (float)0xe6 / (float)0xff,
        (float)0xef / (float)0xff
    );

    public static Color resourceGold = new (
        (float)0xef / (float)0xff,
        (float)0xc4 / (float)0xff,
        (float)0x63 / (float)0xff
    );

    public static Color resourceUltranium = new (
        (float)0xdc / (float)0xff,
        (float)0x4c / (float)0xff,
        (float)0xe9 / (float)0xff
    );

    public static Color teamPlayer = Color.white;
    public static Color teamEnemy = new(
        (float)0xff / (float)0xff,
        (float)0x68 / (float)0xff,
        (float)0x5a / (float)0xff
    );
}
