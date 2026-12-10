class Swimming : Activity
{
    private int _laps;

    public Swimming(DateTime date, double durationMin, int numLaps)
        : base("Swimming", date, durationMin)
    {
        _laps = numLaps;
    }

    public override double Distance()
    {
        double lapLengthKm = 0.05;  
        return _laps * lapLengthKm;
    }
}