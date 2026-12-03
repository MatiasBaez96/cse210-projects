public class Circle: Shape
{
    private float _radio;
    public Circle(string color, float radio): base(color) {
        _radio = radio;
    } 
    public override float GetArea()
    {
      return (float)Math.PI * _radio * _radio;
    }
}