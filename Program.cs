
using System;
using AiResearchAgent.Data;
using AiResearchAgent.Agents;

namespace AiResearchAgent
{
    class Program
    {
        static void Main(string[] args)
        {
            ResearchPlanRepository.InitDb();
            var planner = new ResearchPlannerAgent();
            planner.Run();
        }
    }
}
