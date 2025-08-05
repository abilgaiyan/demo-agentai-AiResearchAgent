
using System.Collections.Generic;

namespace AiResearchAgent.Tools
{
    public abstract class ToolBase
    {
        public string Name { get; }
        public string Description { get; }
        public Dictionary<string, string> Parameters { get; }

        public ToolBase(string name, string description, Dictionary<string, string> parameters)
        {
            Name = name;
            Description = description;
            Parameters = parameters;
        }

        public abstract string Execute(string argumentsJson);
    }
}
