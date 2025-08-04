using WebApplication1.Interfaces;

namespace WebApplication1.Services
{
    public class GreetingService : IGreetingService
    {
        List<int> myList = new List<int>();
        public string GetGreeting()
        {
            myList.Add(1);
            return $"Count of list :: {myList.Count.ToString()}";            
        }
    }
}
