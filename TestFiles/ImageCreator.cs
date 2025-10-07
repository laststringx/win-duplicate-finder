using System.Drawing;
using System.Drawing.Imaging;

namespace ImageCreator
{
    class Program
    {
        static void Main(string[] args)
        {
            CreateTestImage("test_image1.png", "Test Image 1", Color.LightBlue, Color.Red);
            CreateTestImage("test_image2.png", "Test Image 2", Color.LightGreen, Color.Blue);
            
            // Copy the first image to create a duplicate
            File.Copy("test_image1.png", "test_image1_duplicate.png", true);
            File.Copy("test_image1.png", "test_image1_copy.png", true);
            
            Console.WriteLine("Test images created successfully!");
        }
        
        static void CreateTestImage(string fileName, string text, Color background, Color rectangleColor)
        {
            using var bitmap = new Bitmap(200, 200);
            using var graphics = Graphics.FromImage(bitmap);
            
            graphics.Clear(background);
            graphics.DrawString(text, SystemFonts.DefaultFont, Brushes.Black, 10, 10);
            graphics.DrawRectangle(new Pen(rectangleColor, 2), 50, 50, 100, 100);
            graphics.FillEllipse(new SolidBrush(rectangleColor), 75, 75, 50, 50);
            
            bitmap.Save(fileName, ImageFormat.Png);
        }
    }
}