[System.Serializable]
public class SideObstaclePattern
{
    public string patternName;
    public float moveSpeed;
    public float curveIntensity;
    public float spawnRate; // How often to spawn (lower = more frequent)
    public int maxSimultaneous; // Max obstacles at once
    public bool useRandomImage;
    public int specificImageIndex; // Which player image to use (0, 1, or 2)

    public SideObstaclePattern(string name, float speed, float curve, float rate, int maxSim, bool randomImg = true, int imgIndex = 0)
    {
        patternName = name;
        moveSpeed = speed;
        curveIntensity = curve;
        spawnRate = rate;
        maxSimultaneous = maxSim;
        useRandomImage = randomImg;
        specificImageIndex = imgIndex;
    }
}