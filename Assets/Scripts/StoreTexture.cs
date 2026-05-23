using UnityEngine;

public static class StoreTexture
{
    public static Texture2D missing = Resources.Load<Texture2D>("Textures/unknown");

    public static Texture2D resourceIron = Resources.Load<Texture2D>("Textures/Resources/resource-iron");
    public static Texture2D resourceGold = Resources.Load<Texture2D>("Textures/Resources/resource-gold");
    public static Texture2D resourceUltranium = Resources.Load<Texture2D>("Textures/Resources/resource-ultranium");

    public static Texture2D resourceIconIron = Resources.Load<Texture2D>("Textures/Icons/Resources/icon-iron");
    public static Texture2D resourceIconGold = Resources.Load<Texture2D>("Textures/Icons/Resources/icon-gold");
    public static Texture2D resourceIconUltranium = Resources.Load<Texture2D>("Textures/Icons/Resources/icon-ultranium");
}
