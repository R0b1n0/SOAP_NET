public class SpeedComp : Component
{
    private float baseSpeed;

    public SpeedComp(float baseSpeed)  
    {
        this.baseSpeed = baseSpeed; 
    }

    public float GetSpeed()
    {
        return baseSpeed;
    }
}
