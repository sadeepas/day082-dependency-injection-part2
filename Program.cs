using System;
using System.Collections.Generic;
using System.Linq;

namespace DailyPublisher.Day082
{
    // C#: IoC Container & Service Lifetimes (Day 82)
    // Category: .NET Core & Clean Architecture | Difficulty: Advanced

    public record ExecutionRecord(int Id, string Topic, DateTime Timestamp);

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C#: IoC Container & Service Lifetimes (Day 82) ===");
            var records = new List<ExecutionRecord>
            {
                new(1, "C#: IoC Container & Service Lifetimes (Day 82)", DateTime.UtcNow),
                new(2, "Optimized Pipeline Execution", DateTime.UtcNow)
            };

            foreach (var rec in records)
            {
                Console.WriteLine($"* [{rec.Id}] {rec.Topic} (UTC: {rec.Timestamp})");
            }
        }
    }
}
