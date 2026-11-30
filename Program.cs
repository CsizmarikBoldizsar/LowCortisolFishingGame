using System.Diagnostics;
using System.Drawing;
using System.Text;

namespace fih
{
	class Fish
	{
		public string Image;
		public string Name;
		public float Price;
		public ConsoleColor Color;
		public Fish(string image, string name, float price, ConsoleColor color)
		{
			Image = image;
			Name = name;
			Color = color;
			Price = price;
        }
		public void Draw()
		{
			Console.ForegroundColor = Color;
			Console.Write($"{Image} : |{Name}| : {Price}$");
		}

	}


    public enum Season
    {
        Spring,
		Summer,
		Fall,
		Winter,
    }

    public static class Time
	{
        public static string[] MoonPhases = ["🌑", "🌒", "🌓", "🌔", "🌕", "🌖", "🌗", "🌘"];
        public static int Moon = 0;
        public static Season Season = Season.Spring;
        public static int Day = 1;
        public static int Hour = 6;
        public static int Minute = 0;


		static string DD(int n)
		{
			return $"{(n >= 10 ? n : $"0{n}")}";
		}

        new public static string ToString()
        {
			string str = $"{Season} {DD(Day)} {DD(Hour)}:{DD(Minute)}";

            if (Hour > 4)
			{
                str += "🌅";
                if (Hour > 8)
				{
                    str += "☀️";
                    if (Hour > 16)
					{
						str += "🌅";
						if (Hour > 20)
						{
							str += MoonPhases[Moon];
						}
					}
				}
			}




			return str + "⏐";
        }

	}

	class Game
	{



	}
	

	internal class Program
	{
		public static ConsoleKey? key = null;


		public static void Write(string s, ConsoleColor c = ConsoleColor.White)
		{
            Console.ForegroundColor = c;
            Console.Write(s);
            Console.ForegroundColor = ConsoleColor.White;
        }


        public static void Draw()
		{
			Console.Clear();
			Console.ForegroundColor = ConsoleColor.White;
			Write("....", ConsoleColor.Gray);
			Write("100$", ConsoleColor.DarkGreen);
			Write("⏐");
			Write(Time.ToString());

			Write("23°☀", ConsoleColor.Yellow);

			Console.WriteLine("\n▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔▔");
            new Fish("<0OO><I", "Cod", 12, ConsoleColor.Yellow).Draw();


        }

        static void Main(string[] args)
		{
            Console.OutputEncoding = Encoding.UTF8;

            int i = 0;


			Task.Run(() =>
			{
			   while (true) key = Console.ReadKey(false).Key;
			});






			
			while (true) {
				
				if (key != null) 
				{ 
					Draw();
					key = null;
				}
			}

		}
	}
}
