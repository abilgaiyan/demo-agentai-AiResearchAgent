
using System;
using AiResearchAgent.Tools;

namespace AiResearchAgent.Agents
{
    public class ResearchPlannerAgent : AgentBase
    {
        public ResearchPlannerAgent()
        {
            RegisterTool(new StoreResearchPlanTool());
            RegisterTool(new GetResearchPlansTool());
            RegisterTool(new DeleteResearchPlanTool());
        }

        public override void Run()
        {
            Console.WriteLine("Hi! Please describe today's research task:");
            while (true)
            {
                var input = Console.ReadLine();
                if (input == "exit")
                    break;

                Console.WriteLine($"[You said]: {input}");
                // Simulate tool call or OpenAI function call...
            }
        }
    }
}
