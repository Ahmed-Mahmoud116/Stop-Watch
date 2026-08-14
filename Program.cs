namespace Stop_watch
{
    public class MyStopWatch
    {
        private int _state = 0;
        private DateTime _first;
        private DateTime _next;

        public void StartTheWatch()
        {
            if(_state == 0)
            {
                _first = DateTime.Now;
                _state = 1;

            }


            else
            {
               throw new ArgumentException();
            }
        }

        public void StopTheWatch()
        {
            if ((_state == 1))
            {
                _next = DateTime.Now;
                _state = 2;
            }
            else
            {
                throw new ArgumentException();
            }
          
        }

        public TimeSpan ShowDuration()
        {
            if(_state != 2)
               throw new ArgumentException();
            return _next - _first;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MyStopWatch watch = new MyStopWatch();

            Console.WriteLine("To start press 0");
            Console.WriteLine("To end press 1");
            Console.WriteLine("To show interval press 2");
            Console.WriteLine("To exit press 3");

            while (true)
            {
                int menu = Convert.ToInt32(Console.ReadLine());

                switch (menu)
                {
                    case 0:
                        watch.StartTheWatch();
                        break;

                    case 1:
                        watch.StopTheWatch();
                        break;

                    case 2:
                        Console.WriteLine(watch.ShowDuration());
                        break;

                    case 3:
                        return;
                }
            }
        }
    }
}