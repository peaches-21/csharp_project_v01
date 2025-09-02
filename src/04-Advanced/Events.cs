// ---------------------------------------------
// Topic: Events (Publisher/Subscriber)
// ---------------------------------------------
using System;

namespace RefactoredProject.Advanced
{
    public class Clock
    {
        public event EventHandler? Tick;

        public void TriggerTick()
        {
            Tick?.Invoke(this, EventArgs.Empty);
        }
    }

    public static class EventsDemo
    {
        public static void Demo()
        {
            var clock = new Clock();
            clock.Tick += (s, e) => Console.WriteLine("Tick received!");
            clock.TriggerTick();
        }
    }
}
