using UnityEngine;

public static class StoreTexture
{
    public static Texture2D missing = Resources.Load<Texture2D>("Textures/unknown");

    public static Texture2D resourceIron = Resources.Load<Texture2D>("Textures/resource-iron");
    public static Texture2D resourceGold = Resources.Load<Texture2D>("Textures/resource-gold");
    public static Texture2D resourceUltranium = Resources.Load<Texture2D>("Textures/resource-ultranium");

    public static Texture2D resourceIconIron = Resources.Load<Texture2D>("Textures/icon-iron");
    public static Texture2D resourceIconGold = Resources.Load<Texture2D>("Textures/icon-gold");
    public static Texture2D resourceIconUltranium = Resources.Load<Texture2D>("Textures/icon-ultranium");
}
