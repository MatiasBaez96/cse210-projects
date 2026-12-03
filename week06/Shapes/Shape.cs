public class Shape
{
    private string _color;

    public Shape(string color){
        _color = color;
    }
    
    public virtual float GetArea()
    {
        return 0;
    }
    public string GetColor()
    {
        return _color;
    }
}