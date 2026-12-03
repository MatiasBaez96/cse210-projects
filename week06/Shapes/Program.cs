using System;

class Program
{
    static void Main(string[] args)
    {
       List<Shape> shapes = new();       
       
       Square square = new Square("Black", 25f);
       Circle circle = new Circle("Orange", 7f);
       Rectangle rectangle = new Rectangle("Green", 5f, 2f); 

       shapes.Add(square); 
       shapes.Add(circle); 
       shapes.Add(rectangle); 

       foreach(Shape shape in shapes)
       {
         Console.WriteLine("------");  
         string color = shape.GetColor();
         float area = shape.GetArea();
         Console.WriteLine($"The {color} shape has an area of {area}.");   
       }
    }
}