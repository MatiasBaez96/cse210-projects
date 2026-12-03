public class Rectangle: Shape
{
    private float _length;
    private float _width;
    public Rectangle(string color, float length, float height): base(color) {
        _length = length;
        _width = height;
    } 
    public override float GetArea()
    {
        return _length * _width;
    } 
}