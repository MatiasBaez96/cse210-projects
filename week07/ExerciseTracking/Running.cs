class Running : Activity
{
    private double _distance;   

    public Running(DateTime date, double durationMin, double distanceKm)
        : base("Running", date, durationMin)
    {
        _distance = distanceKm;
    }

    public override double Distance()
    {
        return _distance;
    }
}