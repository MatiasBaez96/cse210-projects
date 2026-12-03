public class Square: Shape
{  
    private float _side;
    public Square(string color, float side): base(color) {
        _side = side;
   }  

   public override float GetArea()
   {
    //calculate area
    return _side * 2;
   }
}
