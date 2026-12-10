using System;

abstract class Activity
{
    private string _name;
    private DateTime _date;
    protected double _durationMin;

    public Activity(string name, DateTime date, double durationMin)
    {
        _name = name;
        _date = date;
        _durationMin = durationMin;
    }

    public abstract double Distance();  

    public virtual double Speed()      
    {
        return Distance() / (_durationMin / 60);
    }

    public double Pace()              
    {
        return _durationMin / Distance();
    }

    public string Summary()
    {
       double distance = Math.Round(Distance(), 1);
       double speed = Math.Round(Speed(), 1);
       double pace = Math.Round(Pace(), 2);

       return _date.ToString("dd MMM yyyy") + " " + _name + " (" + _durationMin + " min): Distance " + distance + " km, Speed: " + speed + " kph, Pace: " + pace + " min per km";
    }
}