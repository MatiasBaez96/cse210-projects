class Cycling : Activity
{
    private double _speed;   

    public Cycling(DateTime date, double durationMin, double speedKph)
        : base("Cycling", date, durationMin)
    {
        _speed = speedKph;
    }

    public override double Speed()
    {
        return _speed;
    }

    public override double Distance()
    {
        return _speed * _durationMin / 60;
    }
}
