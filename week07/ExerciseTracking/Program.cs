using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running r1 = new Running("03 Nov 2022", 30, 3.0);
        activities.Add(r1);

        Cycling c1 = new Cycling("04 Nov 2022", 45, 12.0);
        activities.Add(c1);

        Swimming s1 = new Swimming("05 Nov 2022", 40, 20);
        activities.Add(s1);

        foreach (Activity a in activities)
        {
            Console.WriteLine(a.GetSummary());
        }
    }
}