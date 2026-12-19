namespace Game.Utils;

public static class NumberUtils
{
    public static float GetPercentageOfFloat(byte percentage, float of)
    {
        return ((float)percentage * of) / 100.0f;
    }
}