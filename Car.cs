
internal class Car
{
    public string model;
    public int speed;
    public int maxSpeed;
    public Car(string model, int maxSpeed)
    {
        this.model = model;
        this.maxSpeed = maxSpeed;
        this.speed = 0;
    }
    public void Accelerate(int delta)
    {
        this.speed += delta;
        if (this.speed > this.maxSpeed)
            this.speed = this.maxSpeed;
    }
    public void Brake()
    {
        this.speed = 0;
    }
}

